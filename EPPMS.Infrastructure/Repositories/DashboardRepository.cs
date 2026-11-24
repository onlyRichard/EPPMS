using EPPMS.Application.DTOs.Dashboard;
using EPPMS.Application.Interfaces.Data;
using EPPMS.Application.Interfaces.Repositories;
using EPPMS.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EPPMS.Infrastructure.Repositories
{
    public sealed class DashboardRepository : BaseRepository, IDashboardRepository
    {
        public DashboardRepository(
            ISqlConnectionFactory connectionFactory)
            : base(connectionFactory)
        {
        }

        #region Queries

        public async Task<DashboardDTO> GetDashboardAsync(
            CancellationToken cancellationToken)
        {
            await using SqlConnection connection =
                await CreateConnectionAsync();

            await using SqlCommand command =
                new(
                    StoredProcedureNames.Dashboard.Get,
                    connection);

            command.CommandType = CommandType.StoredProcedure;

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            DashboardDTO dashboard = new();


            // ================================================================
            // RESULT SET 1
            // Dashboard KPI Totals
            // ================================================================

            if (await reader.ReadAsync(cancellationToken))
            {
                dashboard.TotalApplications =
                    reader.GetInt32(
                        reader.GetOrdinal("TotalApplications"));

                dashboard.TotalFeaturesEpics =
                    reader.GetInt32(
                        reader.GetOrdinal("TotalFeaturesEpics"));

                dashboard.TotalTechnicalModules =
                    reader.GetInt32(
                        reader.GetOrdinal("TotalTechnicalModules"));

                dashboard.TotalTasks =
                    reader.GetInt32(
                        reader.GetOrdinal("TotalTasks"));

                dashboard.TotalBugsEnhancements =
                    reader.GetInt32(
                        reader.GetOrdinal("TotalBugsEnhancements"));

                dashboard.TotalWorkItems =
                    reader.GetInt32(
                        reader.GetOrdinal("TotalWorkItems"));

                dashboard.AsOfDate =
                    reader.GetDateTime(
                        reader.GetOrdinal("AsOfDate"));
            }


            // ================================================================
            // RESULT SET 2
            // Overall Status Distribution
            // ================================================================

            if (await reader.NextResultAsync(cancellationToken))
            {
                if (await reader.ReadAsync(cancellationToken))
                {
                    dashboard.OverallStatus =
                        new DashboardStatusDTO
                        {
                            Pipeline =
                                reader.GetInt32(
                                    reader.GetOrdinal("Pipeline")),

                            InProgress =
                                reader.GetInt32(
                                    reader.GetOrdinal("InProgress")),

                            Completed =
                                reader.GetInt32(
                                    reader.GetOrdinal("Completed")),

                            Cancelled =
                                reader.GetInt32(
                                    reader.GetOrdinal("Cancelled")),

                            UAT =
                                reader.GetInt32(
                                    reader.GetOrdinal("UAT"))
                        };
                }
            }


            // ================================================================
            // RESULT SET 3
            // Grand Totals by Work-Item Type
            // ================================================================

            if (await reader.NextResultAsync(cancellationToken))
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    string workItemType =
                        reader.GetString(
                            reader.GetOrdinal("WorkItemType"));

                    int pipeline =
                        reader.GetInt32(
                            reader.GetOrdinal("Pipeline"));

                    int inProgress =
                        reader.GetInt32(
                            reader.GetOrdinal("InProgress"));

                    int completed =
                        reader.GetInt32(
                            reader.GetOrdinal("Completed"));

                    int cancelled =
                        reader.GetInt32(
                            reader.GetOrdinal("Cancelled"));

                    int uat =
                        reader.GetInt32(
                            reader.GetOrdinal("UAT"));

                    int total =
                        reader.GetInt32(
                            reader.GetOrdinal("Total"));


                    switch (workItemType)
                    {
                        case "FeaturesEpics":

                            dashboard.Totals.FeaturesEpics =
                                new DashboardStatusTotalDTO
                                {
                                    Pipeline = pipeline,
                                    InProgress = inProgress,
                                    Completed = completed,
                                    Cancelled = cancelled,
                                    Total = total
                                };

                            break;


                        case "TechnicalModules":

                            dashboard.Totals.TechnicalModules =
                                new DashboardStatusTotalDTO
                                {
                                    Pipeline = pipeline,
                                    InProgress = inProgress,
                                    Completed = completed,
                                    Cancelled = cancelled,
                                    Total = total
                                };

                            break;


                        case "Tasks":

                            dashboard.Totals.Tasks =
                                new DashboardStatusTotalDTO
                                {
                                    Pipeline = pipeline,
                                    InProgress = inProgress,
                                    Completed = completed,
                                    Cancelled = cancelled,
                                    Total = total
                                };

                            break;


                        case "BugsEnhancements":

                            dashboard.Totals.BugsEnhancements =
                                new DashboardBugTotalDTO
                                {
                                    Pipeline = pipeline,
                                    InProgress = inProgress,
                                    Completed = completed,
                                    Cancelled = cancelled,
                                    UAT = uat,
                                    Total = total
                                };

                            break;
                    }
                }
            }


            // ================================================================
            // RESULT SET 4
            // Project Lookup
            // ================================================================

            List<DashboardProjectLookupDTO> projects = [];

            if (await reader.NextResultAsync(cancellationToken))
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    projects.Add(
                        new DashboardProjectLookupDTO
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            Name = reader.GetString(reader.GetOrdinal("Name"))
                        });
                }
            }

            dashboard.Projects = projects;


            // ================================================================
            // RESULT SET 5
            // Project Breakdown
            // ================================================================

            Dictionary<int, DashboardProjectBreakdownDTO> projectBreakdown =
                projects.ToDictionary(project => project.Id, project => new DashboardProjectBreakdownDTO                    {
                        ProjectId = project.Id,
                        ProjectName = project.Name,
                        Applications = new DashboardApplicationTotalDTO
                            {
                                Total = 1
                            },
                        FeaturesEpics = new DashboardStatusTotalDTO(),
                        TechnicalModules = new DashboardStatusTotalDTO(),
                        Tasks = new DashboardStatusTotalDTO(),
                        BugsEnhancements =  new DashboardBugStatusDTO(),
                        TotalItems = 0
                    });


            if (await reader.NextResultAsync(cancellationToken))
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    int projectId = reader.GetInt32(reader.GetOrdinal("ProjectId"));
                    string projectName = reader.GetString(reader.GetOrdinal("ProjectName"));
                    if (!projectBreakdown.TryGetValue(projectId, out DashboardProjectBreakdownDTO? breakdown))
                    {
                        breakdown =  new DashboardProjectBreakdownDTO
                            {
                                ProjectId = projectId,
                                ProjectName = projectName,
                                Applications = new DashboardApplicationTotalDTO
                                    {
                                        Total = 1
                                    }
                            };
                        projectBreakdown.Add(projectId, breakdown);
                    }


                    // --------------------------------------------------------
                    // Features & Epics
                    // --------------------------------------------------------

                    breakdown.FeaturesEpics = new DashboardStatusTotalDTO
                        {
                            Pipeline = reader.GetInt32(reader.GetOrdinal("FeaturesEpicsPipeline")),
                            InProgress = reader.GetInt32(reader.GetOrdinal("FeaturesEpicsInProgress")),
                            Completed = reader.GetInt32(reader.GetOrdinal("FeaturesEpicsCompleted")),
                            Cancelled = reader.GetInt32(reader.GetOrdinal("FeaturesEpicsCancelled")),
                            Total = reader.GetInt32(reader.GetOrdinal("FeaturesEpicsTotal"))
                        };


                    // --------------------------------------------------------
                    // Technical Modules
                    // --------------------------------------------------------

                    breakdown.TechnicalModules =
                        new DashboardStatusTotalDTO
                        {
                            Pipeline =
                                reader.GetInt32(
                                    reader.GetOrdinal(
                                        "TechnicalModulesPipeline")),

                            InProgress =
                                reader.GetInt32(
                                    reader.GetOrdinal(
                                        "TechnicalModulesInProgress")),

                            Completed =
                                reader.GetInt32(
                                    reader.GetOrdinal(
                                        "TechnicalModulesCompleted")),

                            Cancelled =
                                reader.GetInt32(
                                    reader.GetOrdinal(
                                        "TechnicalModulesCancelled")),

                            Total =
                                reader.GetInt32(
                                    reader.GetOrdinal(
                                        "TechnicalModulesTotal"))
                        };


                    // --------------------------------------------------------
                    // Tasks
                    // --------------------------------------------------------

                    breakdown.Tasks =
                        new DashboardStatusTotalDTO
                        {
                            Pipeline =
                                reader.GetInt32(
                                    reader.GetOrdinal(
                                        "TasksPipeline")),

                            InProgress =
                                reader.GetInt32(
                                    reader.GetOrdinal(
                                        "TasksInProgress")),

                            Completed =
                                reader.GetInt32(
                                    reader.GetOrdinal(
                                        "TasksCompleted")),

                            Cancelled =
                                reader.GetInt32(
                                    reader.GetOrdinal(
                                        "TasksCancelled")),

                            Total =
                                reader.GetInt32(
                                    reader.GetOrdinal(
                                        "TasksTotal"))
                        };


                    // --------------------------------------------------------
                    // Bugs & Enhancements
                    // --------------------------------------------------------

                    breakdown.BugsEnhancements =
                        new DashboardBugStatusDTO
                        {
                            Pipeline =
                                reader.GetInt32(
                                    reader.GetOrdinal(
                                        "BugsPipeline")),

                            InProgress =
                                reader.GetInt32(
                                    reader.GetOrdinal(
                                        "BugsInProgress")),

                            Completed =
                                reader.GetInt32(
                                    reader.GetOrdinal(
                                        "BugsCompleted")),

                            Cancelled =
                                reader.GetInt32(
                                    reader.GetOrdinal(
                                        "BugsCancelled")),

                            UAT =
                                reader.GetInt32(
                                    reader.GetOrdinal(
                                        "BugsUAT")),

                            Total =
                                reader.GetInt32(
                                    reader.GetOrdinal(
                                        "BugsTotal"))
                        };


                    // --------------------------------------------------------
                    // Total Work Items for this Project
                    //
                    // Applications are NOT included.
                    // --------------------------------------------------------

                    breakdown.TotalItems =
                        breakdown.FeaturesEpics.Total
                        + breakdown.TechnicalModules.Total
                        + breakdown.Tasks.Total
                        + breakdown.BugsEnhancements.Total;
                }
            }

            dashboard.ProjectBreakdown =
                projectBreakdown.Values
                    .OrderBy(project => project.ProjectName)
                    .ToList();

            return dashboard;
        }

        #endregion
    }
}