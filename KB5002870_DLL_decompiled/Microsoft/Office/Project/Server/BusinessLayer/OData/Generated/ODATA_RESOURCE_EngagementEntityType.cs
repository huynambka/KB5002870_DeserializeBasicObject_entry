using System;
using System.Collections.Generic;
using System.Data.Services.Providers;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_EngagementEntityType : EntityTypeBase
{
	internal ODATA_RESOURCE_EngagementEntityType(IDataServiceMetadataProvider provider, IODataContext context, string namespaceName, string name)
		: base(provider, context, (ResourceTypeKind)0, namespaceName, name, isAbstract: false)
	{
	}

	protected override IEnumerable<ResourceProperty> LoadStaticPrimitivePropertiesDeclaredOnThisType()
	{
		IOdataResourceManager resourceMngr = OdataResourceManager.Instance;
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_EngagementId", context.LanguageCulture), typeof(Guid), isKey: true);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_CommittedFinishDate", context.LanguageCulture), typeof(DateTime?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_CommittedMaxUnits", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_CommittedStartDate", context.LanguageCulture), typeof(DateTime?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_CommittedWork", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_EngagementCreatedDate", context.LanguageCulture), typeof(DateTime?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_EngagementModifiedDate", context.LanguageCulture), typeof(DateTime?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_EngagementName", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_EngagementReviewedDate", context.LanguageCulture), typeof(DateTime?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_EngagementStatus", context.LanguageCulture), typeof(byte), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_EngagementSubmittedDate", context.LanguageCulture), typeof(DateTime?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ModifiedByResourceId", context.LanguageCulture), typeof(Guid), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ModifiedByResourceName", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), typeof(Guid), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ProposedFinishDate", context.LanguageCulture), typeof(DateTime?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ProposedMaxUnits", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ProposedStartDate", context.LanguageCulture), typeof(DateTime?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ProposedWork", context.LanguageCulture), typeof(decimal?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ResourceId", context.LanguageCulture), typeof(Guid), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ResourceName", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ReviewedByResourceId", context.LanguageCulture), typeof(Guid?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_ReviewedByResourceName", context.LanguageCulture), typeof(string), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_SubmittedByResourceId", context.LanguageCulture), typeof(Guid?), isKey: false);
		yield return CreatePrimitiveProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_SubmittedByResourceName", context.LanguageCulture), typeof(string), isKey: false);
	}

	protected override IEnumerable<ResourceProperty> LoadNavigationalPropertiesDeclaredOnThisType()
	{
		IOdataResourceManager resourceMngr = OdataResourceManager.Instance;
		yield return CreateReferenceProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_TimephasedInfo", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_EngagementTimephasedData", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Engagement", context.LanguageCulture));
		yield return CreateReferenceProperty(resourceMngr.GetStringValue("ODATA_RESOURCE_Comment", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_EngagementComment", context.LanguageCulture), resourceMngr.GetStringValue("ODATA_RESOURCE_Engagement", context.LanguageCulture));
	}
}
