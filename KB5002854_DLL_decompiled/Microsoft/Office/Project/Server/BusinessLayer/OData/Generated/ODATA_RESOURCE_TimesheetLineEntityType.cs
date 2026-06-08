using System;
using System.Collections.Generic;
using System.Data.Services.Providers;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_TimesheetLineEntityType : EntityTypeBase
{
	public override SQMDP? SqmDpCount => SQMDP.DATAID_PROJECT_ODATA_TIMESHEETLINE_ENTITY_COUNT_SERVER;

	public override SQMDP? SqmDpSelect => SQMDP.DATAID_PROJECT_ODATA_TIMESHEETLINE_ENTITY_SELECT_COUNT_SERVER;

	public override SQMDP? SqmDpFilter => SQMDP.DATAID_PROJECT_ODATA_TIMESHEETLINE_ENTITY_FILTER_COUNT_SERVER;

	internal ODATA_RESOURCE_TimesheetLineEntityType(IDataServiceMetadataProvider provider, IODataContext context, string namespaceName, string name)
		: base(provider, context, (ResourceTypeKind)0, namespaceName, name, isAbstract: false)
	{
	}

	protected override IEnumerable<ResourceProperty> LoadStaticPrimitivePropertiesDeclaredOnThisType()
	{
		IOdataResourceManager resourceMngr = OdataResourceManager.Instance;
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetLineId", context.LanguageCulture), typeof(Guid), isKey: true);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ActualOvertimeWorkBillable", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ActualOvertimeWorkNonBillable", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ActualWorkBillable", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ActualWorkNonBillable", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentId", context.LanguageCulture), typeof(Guid), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_CreatedDate", context.LanguageCulture), typeof(DateTime?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_LastSavedWork", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_LCID", context.LanguageCulture), typeof(int), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ModifiedDate", context.LanguageCulture), typeof(DateTime?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_PeriodEndDate", context.LanguageCulture), typeof(DateTime), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_PeriodStartDate", context.LanguageCulture), typeof(DateTime), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_PlannedWork", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), typeof(Guid), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TaskHierarchy", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TaskId", context.LanguageCulture), typeof(Guid), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TaskName", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetApproverResourceId", context.LanguageCulture), typeof(Guid?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetApproverResourceName", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetClassDescription", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetClassId", context.LanguageCulture), typeof(Guid), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetClassName", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetClassType", context.LanguageCulture), typeof(byte), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetId", context.LanguageCulture), typeof(Guid), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetLineComment", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetLineStatus", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetLineStatusId", context.LanguageCulture), typeof(byte?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetName", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetOwner", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetOwnerId", context.LanguageCulture), typeof(Guid), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetPeriodId", context.LanguageCulture), typeof(Guid), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetPeriodName", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetPeriodStatus", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetPeriodStatusId", context.LanguageCulture), typeof(byte), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetStatus", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetStatusId", context.LanguageCulture), typeof(byte), isKey: false);
	}

	protected override IEnumerable<ResourceProperty> LoadNavigationalPropertiesDeclaredOnThisType()
	{
		IOdataResourceManager resourceMngr = OdataResourceManager.Instance;
		yield return CreateReferenceProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_Actuals", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetLineActualData", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetLine", context.LanguageCulture));
		yield return CreateForeignKeyProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ApproverResource", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Resource", context.LanguageCulture), null);
		yield return CreateForeignKeyProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_Timesheet", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Timesheet", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Lines", context.LanguageCulture));
		yield return CreateForeignKeyProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetClass", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetClass", context.LanguageCulture), null);
	}

	protected override ICustomFieldData GetCustomFieldDataIfHasCustomField()
	{
		if (!context.CustomFieldDataFactory.TryGetCustomFieldData(new Guid("bcc4636c-a59f-42c5-9da0-bf081b7cc2dc"), out var customFieldData))
		{
			return null;
		}
		return customFieldData;
	}
}
