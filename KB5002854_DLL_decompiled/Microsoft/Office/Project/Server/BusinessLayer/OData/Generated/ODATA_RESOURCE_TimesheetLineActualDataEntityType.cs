using System;
using System.Collections.Generic;
using System.Data.Services.Providers;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_TimesheetLineActualDataEntityType : EntityTypeBase
{
	internal ODATA_RESOURCE_TimesheetLineActualDataEntityType(IDataServiceMetadataProvider provider, IODataContext context, string namespaceName, string name)
		: base(provider, context, (ResourceTypeKind)0, namespaceName, name, isAbstract: false)
	{
	}

	protected override IEnumerable<ResourceProperty> LoadStaticPrimitivePropertiesDeclaredOnThisType()
	{
		IOdataResourceManager resourceMngr = OdataResourceManager.Instance;
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetLineId", context.LanguageCulture), typeof(Guid), isKey: true);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AdjustmentIndex", context.LanguageCulture), typeof(int), isKey: true);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimeByDay", context.LanguageCulture), typeof(DateTime), isKey: true);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ActualOvertimeWorkBillable", context.LanguageCulture), typeof(decimal), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ActualOvertimeWorkNonBillable", context.LanguageCulture), typeof(decimal), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ActualWorkBillable", context.LanguageCulture), typeof(decimal), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ActualWorkNonBillable", context.LanguageCulture), typeof(decimal), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_Comment", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_CreatedDate", context.LanguageCulture), typeof(DateTime), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_LastChangedResourceName", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_PlannedWork", context.LanguageCulture), typeof(decimal), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ResourceName", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimeByDay_DayOfMonth", context.LanguageCulture), typeof(byte), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimeByDay_DayOfWeek", context.LanguageCulture), typeof(byte), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetLineModifiedDate", context.LanguageCulture), typeof(DateTime), isKey: false);
	}

	protected override IEnumerable<ResourceProperty> LoadNavigationalPropertiesDeclaredOnThisType()
	{
		IOdataResourceManager resourceMngr = OdataResourceManager.Instance;
		yield return CreateForeignKeyProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_LastChangedByResource", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Resource", context.LanguageCulture), null);
		yield return CreateForeignKeyProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_Time", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Time", context.LanguageCulture), null);
		yield return CreateForeignKeyProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetLine", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_TimesheetLine", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Actuals", context.LanguageCulture));
	}
}
