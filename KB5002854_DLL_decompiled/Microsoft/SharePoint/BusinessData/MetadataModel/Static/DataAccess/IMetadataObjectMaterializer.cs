namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal interface IMetadataObjectMaterializer : ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	void InvalidateCache();

	MetadataObject GetById(uint id);
}
