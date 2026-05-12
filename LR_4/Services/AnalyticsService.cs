using LR_4.Data;
using LR_4.Models;
using Microsoft.EntityFrameworkCore;

namespace LR_4.Services
{
    public class AnalyticsService
    {
        private readonly AppDbContext _db;

        public AnalyticsService(AppDbContext db)
        {
            _db = db;
        }
        public async Task<ProjectAnalysis> AnalyzeProject(int projectId)
        {
            var project = await _db.Projects
                .Include(p => p.Stages)
                .FirstOrDefaultAsync(p => p.Id == projectId);

            if (project == null)
                return new ProjectAnalysis { ProjectId = projectId, Summary = "Проект не найден" };

            var analysis = new ProjectAnalysis
            {
                ProjectId = project.Id,
                ProjectName = project.Name,
                TotalStages = project.Stages.Count,
                CompletedStages = project.Stages.Count(s => s.Status == ProjectStage.StageStatus.Completed),
                OverdueStages = project.Stages.Count(s => s.Status == ProjectStage.StageStatus.Overdue),
                InProgressStages = project.Stages.Count(s => s.Status == ProjectStage.StageStatus.InProgress),
                NotStartedStages = project.Stages.Count(s => s.Status == ProjectStage.StageStatus.NotStarted),
                Warnings = new List<Warning>()
            };

            if (analysis.TotalStages > 0)
                analysis.ProgressPercent = (int)((analysis.CompletedStages + analysis.OverdueStages) * 100.0 / analysis.TotalStages);

            if (project.DateEnd < DateTime.Today && project.Status != Project.ProjectStatus.Completed)
            {
                var daysOverdue = (DateTime.Today - project.DateEnd).Days;
                analysis.Warnings.Add(new Warning
                {
                    Level = "critical",
                    Message = $"Проект просрочен на {daysOverdue} дн. Плановое окончание: {project.DateEnd:dd.MM.yyyy}."
                });
            }

            var daysLeft = (project.DateEnd - DateTime.Today).Days;
            if (daysLeft > 0 && daysLeft <= 14 && analysis.ProgressPercent < 70)
            {
                analysis.Warnings.Add(new Warning
                {
                    Level = "warning",
                    Message = $"До окончания проекта {daysLeft} дн., но завершено только {analysis.ProgressPercent}% этапов. Высокий риск срыва сроков."
                });
            }

            foreach (var stage in project.Stages)
            {
                if (stage.DateEnd < DateTime.Today
                    && stage.Status != ProjectStage.StageStatus.Completed
                    && stage.Status != ProjectStage.StageStatus.Overdue)
                {
                    var stageDaysOverdue = (DateTime.Today - stage.DateEnd).Days;
                    analysis.Warnings.Add(new Warning
                    {
                        Level = "critical",
                        Message = $"Этап \"{stage.Name}\" просрочен на {stageDaysOverdue} дн. и до сих пор не завершён."
                    });
                }

                if (stage.Status == ProjectStage.StageStatus.Overdue && stage.ActualEndDate.HasValue)
                {
                    var delay = (stage.ActualEndDate.Value - stage.DateEnd).Days;
                    analysis.Warnings.Add(new Warning
                    {
                        Level = "info",
                        Message = $"Этап \"{stage.Name}\" завершён с опозданием на {delay} дн."
                    });
                }

                if (stage.AssignedUserId == null && stage.Status == ProjectStage.StageStatus.NotStarted)
                {
                    analysis.Warnings.Add(new Warning
                    {
                        Level = "warning",
                        Message = $"Этап \"{stage.Name}\" не назначен ни одному исполнителю."
                    });
                }
            }

            if (analysis.OverdueStages > 0)
            {
                var estimatedOverrun = project.Budget * 0.05 * analysis.OverdueStages;
                analysis.Warnings.Add(new Warning
                {
                    Level = "warning",
                    Message = $"Из-за {analysis.OverdueStages} просроченных этапов возможен перерасход бюджета ~{estimatedOverrun:N0} ₽."
                });
            }

            if (analysis.Warnings.Count == 0)
            {
                analysis.Summary = "Проект идёт по плану. Отклонений не обнаружено.";
                analysis.RiskLevel = "low";
            }
            else if (analysis.Warnings.Any(w => w.Level == "critical"))
            {
                analysis.Summary = $"Обнаружены критические отклонения. Найдено предупреждений: {analysis.Warnings.Count}.";
                analysis.RiskLevel = "high";
            }
            else
            {
                analysis.Summary = $"Есть незначительные отклонения. Предупреждений: {analysis.Warnings.Count}.";
                analysis.RiskLevel = "medium";
            }

            return analysis;
        }

        public async Task<List<ProjectAnalysis>> AnalyzeAll()
        {
            var projectIds = await _db.Projects.Select(p => p.Id).ToListAsync();
            var results = new List<ProjectAnalysis>();
            foreach (var id in projectIds)
                results.Add(await AnalyzeProject(id));
            return results;
        }
    }

    public class ProjectAnalysis
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = "";
        public int TotalStages { get; set; }
        public int CompletedStages { get; set; }
        public int OverdueStages { get; set; }
        public int InProgressStages { get; set; }
        public int NotStartedStages { get; set; }
        public int ProgressPercent { get; set; }
        public string RiskLevel { get; set; } = "low";
        public string Summary { get; set; } = "";
        public List<Warning> Warnings { get; set; } = new();
    }

    public class Warning
    {
        public string Level { get; set; } = "info";
        public string Message { get; set; } = "";
    }
}