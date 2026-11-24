using System;
using System.Collections.Generic;
using System.Text;

namespace EPPMS.Infrastructure.Data
{
    public static class StoredProcedureNames
    {
        public static class Lookup
        {
            public const string ActionType = "dbo.EPPMS_usp_ActionType_Get";
            public const string Complexity = "dbo.EPPMS_usp_Complexity_Get";
            public const string CurrentHealth = "dbo.EPPMS_usp_CurrentHealth_Get";
            public const string Priority = "dbo.EPPMS_usp_Priority_Get";
            public const string ReleaseStatus = "dbo.EPPMS_usp_ReleaseStatus_Get";
            public const string RequestType = "dbo.EPPMS_usp_RequestType_Get";
            public const string Severity = "dbo.EPPMS_usp_Severity_Get";
            public const string Status = "dbo.EPPMS_usp_Status_Get";
            public const string TechnologyArea = "dbo.EPPMS_usp_TechnologyArea_Get";
            public const string TestingStatus = "dbo.EPPMS_usp_TestingStatus_Get";
            public const string Type = "dbo.EPPMS_usp_Type_Get";
            public const string Application = "dbo.EPPMS_usp_Application_GetLookup";
            public const string Feature = "dbo.EPPMS_usp_Feature_GetLookup";
            public const string TechnicalModule = "dbo.EPPMS_usp_TechnicalModule_GetLookup";
            public const string Bug = "dbo.EPPMS_usp_Bug_GetLookup";
            public const string ApprovalStatus = "dbo.EPPMS_usp_Approval_Status_Get";
            public const string FeatureByAppId = "EPPMS_usp_Feature_ByAppId_GetLookup";
            public const string TechnicalModuleByAppId = "EPPMS_usp_TechnicalModule_ByAppId_GetLookup";
        }
        public static class User
        {
            public const string Get = "dbo.EPPMS_usp_User_Get";
            public const string GetByMSID = "dbo.EPPMS_usp_User_GetByMSID";
            public const string Upsert = "dbo.EPPMS_usp_User_Upsert";
            public const string Update = "dbo.EPPMS_usp_User_Update";
            public const string Delete = "dbo.EPPMS_usp_User_Delete";
        }

        public static class Application
        {
            public const string Create = "dbo.EPPMS_usp_Application_Create";
            public const string Get = "dbo.EPPMS_usp_Application_Get";
            public const string GetById = "dbo.EPPMS_usp_Application_GetById";
            public const string Update = "dbo.EPPMS_usp_Application_Update";
            public const string Delete = "dbo.EPPMS_usp_Application_Delete";
        }

        public static class Feature
        {
            public const string Create = "dbo.EPPMS_usp_Feature_Create";
            public const string Get = "dbo.EPPMS_usp_Feature_Get";
            public const string GetById = "dbo.EPPMS_usp_Feature_GetById";
            public const string Update = "dbo.EPPMS_usp_Feature_Update";
            public const string Delete = "dbo.EPPMS_usp_Feature_Delete";
        }

        public static class TechnicalModule
        {
            public const string Create = "dbo.EPPMS_usp_TechnicalModule_Create";
            public const string Get = "dbo.EPPMS_usp_TechnicalModule_Get";
            public const string GetById = "dbo.EPPMS_usp_TechnicalModule_GetById";
            public const string Update = "dbo.EPPMS_usp_TechnicalModule_Update";
            public const string Delete = "dbo.EPPMS_usp_TechnicalModule_Delete";
        }

        public static class Task
        {
            public const string Get = "dbo.EPPMS_usp_Task_Get";
            public const string GetById = "dbo.EPPMS_usp_Task_GetById";
            public const string Create = "dbo.EPPMS_usp_Task_Create";
            public const string Update = "dbo.EPPMS_usp_Task_Update";
            public const string Delete = "dbo.EPPMS_usp_Task_Delete";
            public const string UpdateDetails = "EPPMS_usp_TaskDetails_Update";
            public const string GetEditDetails = "EPPMS_usp_Task_GetForEdit";
        }

        public static class Bug
        {
            public const string Create = "dbo.EPPMS_usp_Bug_Create";
            public const string Get = "dbo.EPPMS_usp_Bug_Get";
            public const string GetById = "dbo.EPPMS_usp_Bug_GetById";
            public const string Update = "dbo.EPPMS_usp_Bug_Update";
            public const string Delete = "dbo.EPPMS_usp_Bug_Delete";
        }

        public static class OngoingTask
        {
            public const string Create = "dbo.EPPMS_usp_OngoingTask_Create";
            public const string Get = "dbo.EPPMS_usp_OngoingTask_Get";
            public const string GetById = "dbo.EPPMS_usp_OngoingTask_GetById";
            public const string Update = "dbo.EPPMS_usp_OngoingTask_Update";
            public const string Delete = "dbo.EPPMS_usp_OngoingTask_Delete";
        }
        public static class Dashboard
        {
            public const string Get = "dbo.EPPMS_usp_Dashboard_Get";
        }
    }
}
