using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ActivityFeed;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ActivityFeedException : Exception
{
	public ActivityFeedException()
	{
	}

	public ActivityFeedException(string msg)
	{
	}

	[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.PathDiscovery)]
	public ActivityFeedException(string msg, Exception e)
	{
	}

	protected ActivityFeedException(SerializationInfo i, StreamingContext c)
	{
	}
}
