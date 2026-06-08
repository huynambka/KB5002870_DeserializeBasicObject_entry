using System;
using System.Collections.Generic;
using System.Data.Services.Providers;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_CostConstraintScenarioEntityType : EntityTypeBase
{
	internal ODATA_RESOURCE_CostConstraintScenarioEntityType(IDataServiceMetadataProvider provider, IODataContext context, string namespaceName, string name)
		: base(provider, context, (ResourceTypeKind)0, namespaceName, name, isAbstract: false)
	{
	}

	protected override IEnumerable<ResourceProperty> LoadStaticPrimitivePropertiesDeclaredOnThisType()
	{
		IOdataResourceManager resourceMngr = OdataResourceManager.Instance;
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ScenarioId", context.LanguageCulture), typeof(Guid), isKey: true);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AnalysisId", context.LanguageCulture), typeof(Guid), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_AnalysisName", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_CreatedByResourceId", context.LanguageCulture), typeof(Guid?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_CreatedByResourceName", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_CreatedDate", context.LanguageCulture), typeof(DateTime), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ModifiedByResourceId", context.LanguageCulture), typeof(Guid?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ModifiedByResourceName", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ModifiedDate", context.LanguageCulture), typeof(DateTime), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ScenarioDescription", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ScenarioName", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_SelectedProjectsCost", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_SelectedProjectsPriority", context.LanguageCulture), typeof(double?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_UnselectedProjectsCost", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_UnselectedProjectsPriority", context.LanguageCulture), typeof(double?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_UseDependencies", context.LanguageCulture), typeof(bool), isKey: false);
	}

	protected override IEnumerable<ResourceProperty> LoadNavigationalPropertiesDeclaredOnThisType()
	{
		IOdataResourceManager resourceMngr = OdataResourceManager.Instance;
		yield return CreateForeignKeyProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_CreatedByResource", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Resource", context.LanguageCulture), null);
		yield return CreateForeignKeyProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ModifiedByResource", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Resource", context.LanguageCulture), null);
		yield return CreateForeignKeyProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_Analysis", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_PortfolioAnalysis", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_CostConstraintScenarios", context.LanguageCulture));
		yield return CreateReferenceProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ResourceConstraintScenarios", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_ResourceConstraintScenario", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_CostConstraintScenario", context.LanguageCulture));
		yield return CreateReferenceProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_CostScenarioProjects", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_CostScenarioProject", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_CostConstraintScenario", context.LanguageCulture));
	}
}
