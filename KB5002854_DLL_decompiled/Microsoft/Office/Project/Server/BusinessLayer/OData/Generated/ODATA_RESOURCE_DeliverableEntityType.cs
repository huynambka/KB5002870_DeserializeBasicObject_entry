using System;
using System.Collections.Generic;
using System.Data.Services.Providers;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_DeliverableEntityType : EntityTypeBase
{
	public override SQMDP? SqmDpCount => SQMDP.DATAID_PROJECT_ODATA_DELIVERABLE_ENTITY_COUNT_SERVER;

	public override SQMDP? SqmDpSelect => SQMDP.DATAID_PROJECT_ODATA_DELIVERABLE_ENTITY_SELECT_COUNT_SERVER;

	public override SQMDP? SqmDpFilter => SQMDP.DATAID_PROJECT_ODATA_DELIVERABLE_ENTITY_FILTER_COUNT_SERVER;

	internal ODATA_RESOURCE_DeliverableEntityType(IDataServiceMetadataProvider provider, IODataContext context, string namespaceName, string name)
		: base(provider, context, (ResourceTypeKind)0, namespaceName, name, isAbstract: false)
	{
	}

	protected override IEnumerable<ResourceProperty> LoadStaticPrimitivePropertiesDeclaredOnThisType()
	{
		IOdataResourceManager resourceMngr = OdataResourceManager.Instance;
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), typeof(Guid), isKey: true);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_DeliverableId", context.LanguageCulture), typeof(Guid), isKey: true);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_CreateByResource", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_CreatedDate", context.LanguageCulture), typeof(DateTime?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_Description", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_FinishDate", context.LanguageCulture), typeof(DateTime?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_IsFolder", context.LanguageCulture), typeof(bool), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ItemRelativeUrlPath", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ModifiedByResource", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ModifiedDate", context.LanguageCulture), typeof(DateTime?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_StartDate", context.LanguageCulture), typeof(DateTime?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_Title", context.LanguageCulture), typeof(string), isKey: false);
	}

	protected override IEnumerable<ResourceProperty> LoadNavigationalPropertiesDeclaredOnThisType()
	{
		IOdataResourceManager resourceMngr = OdataResourceManager.Instance;
		yield return CreateReferenceProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_DependentProjects", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Dependencies", context.LanguageCulture));
		yield return CreateReferenceProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_DependentTasks", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Task", context.LanguageCulture), null);
		yield return CreateReferenceProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ParentProjects", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), null);
		yield return CreateReferenceProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ParentTasks", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Task", context.LanguageCulture), null);
		yield return CreateForeignKeyProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Deliverables", context.LanguageCulture));
	}
}
