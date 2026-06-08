using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.ApplicationServer.Caching;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.DistributedCaching;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDataCacheLockHandle
{
	private DataCacheLockHandle _dataCacheLockHandle;

	internal DataCacheLockHandle SPCacheLockHandle => _dataCacheLockHandle;

	internal SPDataCacheLockHandle(DataCacheLockHandle dataCacheLockHandle)
	{
		_dataCacheLockHandle = dataCacheLockHandle;
	}
}
