using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class RawEventStoreLocation
{
	private readonly object _lock = new object();

	private readonly string uncPath;

	private readonly string machineName;

	private bool isOnline;

	private DateTime markedOffline;

	public string UncPath => uncPath;

	internal bool IsOnline
	{
		get
		{
			return isOnline;
		}
		set
		{
			lock (_lock)
			{
				if (isOnline && !value)
				{
					markedOffline = DateTime.UtcNow;
				}
				isOnline = value;
			}
		}
	}

	internal DateTime MarkedOffline => markedOffline;

	internal string MachineName => machineName;

	public RawEventStoreLocation(string uncShare, string machineName)
	{
		uncPath = uncShare;
		this.machineName = machineName;
		isOnline = true;
		markedOffline = DateTime.MinValue;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is RawEventStoreLocation rawEventStoreLocation))
		{
			return false;
		}
		return UncPath.Equals(rawEventStoreLocation.UncPath);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
