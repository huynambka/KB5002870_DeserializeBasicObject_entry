using System;
using System.Collections.Generic;
using System.Data.Services.Providers;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_AssignmentBaselineTimephasedDataEntityType : EntityTypeBase
{
	public override SQMDP? SqmDpCount => SQMDP.DATAID_PROJECT_ODATA_ASSIGNMENTBASELINETIMEPHASEDDATA_ENTITY_COUNT_SERVER;

	public override SQMDP? SqmDpSelect => SQMDP.DATAID_PROJECT_ODATA_ASSIGNMENTBASELINETIMEPHASEDDATA_ENTITY_SELECT_COUNT_SERVER;

	public override SQMDP? SqmDpFilter => SQMDP.DATAID_PROJECT_ODATA_ASSIGNMENTBASELINETIMEPHASEDDATA_ENTITY_FILTER_COUNT_SERVER;

	internal ODATA_RESOURCE_AssignmentBaselineTimephasedDataEntityType(IDataServiceMetadataProvider provider, IODataContext context, string namespaceName, string name)
		: base(provider, context, (ResourceTypeKind)0, namespaceName, name, isAbstract: false)
	{
	}

	protected override IEnumerable<ResourceProperty> LoadStaticPrimitivePropertiesDeclaredOnThisType()
	{
		IOdataResourceManager resourceMngr = OdataResourceManager.Instance;
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), typeof(Guid), isKey: true);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentId", context.LanguageCulture), typeof(Guid), isKey: true);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimeByDay", context.LanguageCulture), typeof(DateTime), isKey: true);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_BaselineNumber", context.LanguageCulture), typeof(int), isKey: true);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentBaselineBudgetCost", context.LanguageCulture), typeof(decimal), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentBaselineBudgetMaterialWork", context.LanguageCulture), typeof(decimal), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentBaselineBudgetWork", context.LanguageCulture), typeof(decimal), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentBaselineCost", context.LanguageCulture), typeof(decimal), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentBaselineMaterialWork", context.LanguageCulture), typeof(decimal), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentBaselineModifiedDate", context.LanguageCulture), typeof(DateTime?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentBaselineWork", context.LanguageCulture), typeof(decimal), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_FiscalPeriodId", context.LanguageCulture), typeof(Guid?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ResourceId", context.LanguageCulture), typeof(Guid?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TaskId", context.LanguageCulture), typeof(Guid), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TaskName", context.LanguageCulture), typeof(string), isKey: false);
	}

	protected override IEnumerable<ResourceProperty> LoadNavigationalPropertiesDeclaredOnThisType()
	{
		IOdataResourceManager resourceMngr = OdataResourceManager.Instance;
		yield return CreateForeignKeyProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_Assignment", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Assignment", context.LanguageCulture), null);
		yield return CreateForeignKeyProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_Baseline", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentBaseline", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentBaselineTimephasedDataSet", context.LanguageCulture));
		yield return CreateForeignKeyProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), null);
		yield return CreateForeignKeyProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_Tasks", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Task", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_AssignmentsBaselineTimephasedData", context.LanguageCulture));
		yield return CreateForeignKeyProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_Time", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Time", context.LanguageCulture), null);
	}
}
