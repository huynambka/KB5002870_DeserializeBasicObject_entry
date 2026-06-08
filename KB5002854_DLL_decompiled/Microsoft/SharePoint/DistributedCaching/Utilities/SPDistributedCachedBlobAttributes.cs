using System;

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

[Flags]
public enum SPDistributedCachedBlobAttributes
{
	Default = 0,
	EncryptData = 1,
	EncryptKey = 2
}
