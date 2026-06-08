namespace Microsoft.SharePoint.BusinessData.Parser;

internal delegate TMetadataObjectTarget ReadChildData<TMetadataObjectSource, TMetadataObjectTarget>(TMetadataObjectSource metadataObject);
