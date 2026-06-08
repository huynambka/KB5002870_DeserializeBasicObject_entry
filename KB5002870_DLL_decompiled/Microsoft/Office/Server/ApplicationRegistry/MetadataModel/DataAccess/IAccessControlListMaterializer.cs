using System;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal interface IAccessControlListMaterializer
{
	uint CacheInvalidationStamp { get; }

	void InvalidateCache();

	IAccessControlList GetAccessControlListForObject(uint metadataObjectId, Type metadataObjectType);
}
