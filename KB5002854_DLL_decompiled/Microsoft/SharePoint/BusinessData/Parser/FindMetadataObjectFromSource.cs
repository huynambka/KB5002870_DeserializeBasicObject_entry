namespace Microsoft.SharePoint.BusinessData.Parser;

internal delegate TMetadataObjectTarget FindMetadataObjectFromSource<TSourceMetadataObject, TMetadataObjectTarget>(string name, TSourceMetadataObject source);
