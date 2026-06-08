namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal interface ICachedRelationshipMaterializer : ICachedMaterializer
{
	uint RelationshipCacheInvalidationStamp { get; }

	void InvalidateCachedRelationships();
}
