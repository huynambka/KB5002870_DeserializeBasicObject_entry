using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

[Guid("B793A4F5-7982-41D5-8940-1CCFAA4C6D2B")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDistributedCacheClusterConfigStorageLocation : SPAutoSerializingObject
{
	[Persisted]
	private string _provider;

	[Persisted]
	private string _connectionString;

	public string Provider => _provider;

	public string ConnectionString
	{
		get
		{
			return _connectionString;
		}
		set
		{
			_connectionString = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPDistributedCacheClusterConfigStorageLocation()
	{
	}

	public SPDistributedCacheClusterConfigStorageLocation(string provider, string connectionString)
	{
		_provider = provider;
		_connectionString = connectionString;
	}
}
