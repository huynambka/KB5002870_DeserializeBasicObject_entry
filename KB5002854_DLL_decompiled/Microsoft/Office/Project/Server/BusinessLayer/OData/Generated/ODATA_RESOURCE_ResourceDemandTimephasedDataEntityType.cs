using System;
using System.Collections.Generic;
using System.Data.Services.Providers;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_ResourceDemandTimephasedDataEntityType : EntityTypeBase
{
	internal ODATA_RESOURCE_ResourceDemandTimephasedDataEntityType(IDataServiceMetadataProvider provider, IODataContext context, string namespaceName, string name)
		: base(provider, context, (ResourceTypeKind)0, namespaceName, name, isAbstract: false)
	{
	}

	protected override IEnumerable<ResourceProperty> LoadStaticPrimitivePropertiesDeclaredOnThisType()
	{
		IOdataResourceManager resourceMngr = OdataResourceManager.Instance;
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), typeof(Guid), isKey: true);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ResourceId", context.LanguageCulture), typeof(Guid), isKey: true);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimeByDay", context.LanguageCulture), typeof(DateTime), isKey: true);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_FiscalPeriodId", context.LanguageCulture), typeof(Guid?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ResourceDemand", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ResourceDemandModifiedDate", context.LanguageCulture), typeof(DateTime?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ResourceName", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ResourcePlanUtilizationDate", context.LanguageCulture), typeof(DateTime?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ResourcePlanUtilizationType", context.LanguageCulture), typeof(short?), isKey: false);
	}

	protected override IEnumerable<ResourceProperty> LoadNavigationalPropertiesDeclaredOnThisType()
	{
		IOdataResourceManager resourceMngr = OdataResourceManager.Instance;
		yield return CreateForeignKeyProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_Resource", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Resource", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_ResourceDemandTimephasedInfo", context.LanguageCulture));
		yield return CreateForeignKeyProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), null);
		yield return CreateForeignKeyProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_Time", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Time", context.LanguageCulture), null);
	}
}
