using System;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

internal delegate void DynamicMetadataObjectCreationDelegate(Type objectType, object value, object extraArg1, object metadataCatalog);
