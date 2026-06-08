using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.ApplicationServer.Caching;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.DistributedCaching;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDataCacheItemVersion
{
	private DataCacheItemVersion _dataCacheItemVersion;

	internal DataCacheItemVersion SPCacheItemVersion => _dataCacheItemVersion;

	internal SPDataCacheItemVersion(DataCacheItemVersion dataCacheItemVersion)
	{
		_dataCacheItemVersion = dataCacheItemVersion;
	}
}
