namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal interface ICachedObjectMaterializer : ICachedMaterializer
{
	uint ObjectCacheInvalidationStamp { get; }

	void InvalidateCachedObjects();
}
