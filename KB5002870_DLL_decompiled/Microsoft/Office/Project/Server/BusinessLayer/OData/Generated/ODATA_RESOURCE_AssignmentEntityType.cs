using System;
using System.Collections.Generic;
using System.Data.Services.Providers;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_AssignmentEntityType : EntityTypeBase
{
	public override SQMDP? SqmDpCount => SQMDP.DATAID_PROJECT_ODATA_ASSIGNMENT_ENTITY_COUNT_SERVER;

	public override SQMDP? SqmDpSelect => SQMDP.DATAID_PROJECT_ODATA_ASSIGNMENT_ENTITY_SELECT_COUNT_SERVER;

	public override SQMDP? SqmDpFilter => SQMDP.DATAID_PROJECT_ODATA_ASSIGNMENT_ENTITY_FILTER_COUNT_SERVER;

	internal ODATA_RESOURCE_AssignmentEntityType(IDataServiceMetadataProvider provider, IODataContext context, string namespaceName, string name)
		: base(provider, context, (ResourceTypeKind)0, namespaceName, name, isAbstract: false)
	{
	}

	protected override IEnumerable<ResourceProperty> LoadStaticPrimitivePropertiesDeclaredOnThisType()
	{
		IOdataResourceManager resourceMngr = OdataResourceManager.Instance;
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), typeof(Guid), isKey: true);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentId", context.LanguageCulture), typeof(Guid), isKey: true);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentActualCost", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentActualFinishDate", context.LanguageCulture), typeof(DateTime?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentActualOvertimeCost", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentActualOvertimeWork", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentActualRegularCost", context.LanguageCulture), typeof(decimal), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentActualRegularWork", context.LanguageCulture), typeof(decimal), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentActualStartDate", context.LanguageCulture), typeof(DateTime?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentActualWork", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentACWP", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentAllUpdatesApplied", context.LanguageCulture), typeof(bool?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentBCWP", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentBCWS", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentBookingDescription", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentBookingId", context.LanguageCulture), typeof(int), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentBookingName", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentBudgetCost", context.LanguageCulture), typeof(decimal), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentBudgetMaterialWork", context.LanguageCulture), typeof(decimal), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentBudgetWork", context.LanguageCulture), typeof(decimal), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentCost", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentCostVariance", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentCreatedDate", context.LanguageCulture), typeof(DateTime), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentCreatedRevisionCounter", context.LanguageCulture), typeof(int), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentCV", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentDelay", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentFinishDate", context.LanguageCulture), typeof(DateTime?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentFinishVariance", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentIsOverallocated", context.LanguageCulture), typeof(bool), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentIsPublished", context.LanguageCulture), typeof(bool), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentMaterialActualWork", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentMaterialWork", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentModifiedDate", context.LanguageCulture), typeof(DateTime), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentModifiedRevisionCounter", context.LanguageCulture), typeof(int), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentOvertimeCost", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentOvertimeWork", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentPeakUnits", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentPercentWorkCompleted", context.LanguageCulture), typeof(short?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentRegularCost", context.LanguageCulture), typeof(decimal), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentRegularWork", context.LanguageCulture), typeof(decimal), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentRemainingCost", context.LanguageCulture), typeof(decimal), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentRemainingOvertimeCost", context.LanguageCulture), typeof(decimal), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentRemainingOvertimeWork", context.LanguageCulture), typeof(decimal), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentRemainingRegularCost", context.LanguageCulture), typeof(decimal), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentRemainingRegularWork", context.LanguageCulture), typeof(decimal), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentRemainingWork", context.LanguageCulture), typeof(decimal), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentResourcePlanWork", context.LanguageCulture), typeof(decimal), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentResourceType", context.LanguageCulture), typeof(short?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentStartDate", context.LanguageCulture), typeof(DateTime?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentStartVariance", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentSV", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentType", context.LanguageCulture), typeof(int), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentUpdatesAppliedDate", context.LanguageCulture), typeof(DateTime?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentVAC", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentWork", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentWorkVariance", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_IsPublic", context.LanguageCulture), typeof(bool), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ResourceId", context.LanguageCulture), typeof(Guid), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ResourceName", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TaskId", context.LanguageCulture), typeof(Guid), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TaskIsActive", context.LanguageCulture), typeof(bool), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TaskName", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetClassId", context.LanguageCulture), typeof(Guid?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TypeDescription", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TypeName", context.LanguageCulture), typeof(string), isKey: false);
	}

	protected override IEnumerable<ResourceProperty> LoadNavigationalPropertiesDeclaredOnThisType()
	{
		IOdataResourceManager resourceMngr = OdataResourceManager.Instance;
		yield return CreateReferenceProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_Baseline", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentBaseline", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Assignment", context.LanguageCulture));
		yield return CreateForeignKeyProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Assignments", context.LanguageCulture));
		yield return CreateForeignKeyProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_Resource", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Resource", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Assignments", context.LanguageCulture));
		yield return CreateForeignKeyProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_Task", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Task", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Assignments", context.LanguageCulture));
		yield return CreateReferenceProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimephasedData", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentTimephasedData", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Assignment", context.LanguageCulture));
	}

	protected override ICustomFieldData GetCustomFieldDataIfHasCustomField()
	{
		if (!context.CustomFieldDataFactory.TryGetCustomFieldData(new Guid("bed1fdb9-6d08-4197-8bc2-9b6d6aa1d1ca"), out var customFieldData))
		{
			return null;
		}
		return customFieldData;
	}
}
