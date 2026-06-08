using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAppUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private Guid siteId;

	private Guid webId;

	private int eventId;

	private string _value;

	private Guid appId;

	private Guid appInstanceId;

	private string installLocation;

	public Guid AppId
	{
		get
		{
			return appId;
		}
		set
		{
			appId = value;
		}
	}

	public Guid AppInstanceId
	{
		get
		{
			return appInstanceId;
		}
		set
		{
			appInstanceId = value;
		}
	}

	public Guid SiteId
	{
		get
		{
			return siteId;
		}
		set
		{
			siteId = value;
		}
	}

	public Guid WebId
	{
		get
		{
			return webId;
		}
		set
		{
			webId = value;
		}
	}

	public int EventId
	{
		get
		{
			return eventId;
		}
		set
		{
			eventId = value;
		}
	}

	public string Value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = value;
		}
	}

	public string InstallLocation
	{
		get
		{
			return installLocation;
		}
		set
		{
			installLocation = value;
		}
	}

	public override Type ParentType => typeof(SPAppUsageProvider);

	public SPAppUsageEntry()
	{
	}

	public SPAppUsageEntry(Guid siteId, Guid webId, int eventId, string value, Guid appId, Guid appInstanceId, string installLocation)
	{
		Initialize(siteId, webId, eventId, value, appId, appInstanceId, installLocation);
	}

	internal SPAppUsageEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<Guid>("SiteId", out siteId);
		info.TryGetValue<Guid>("WebId", out webId);
		info.TryGetValue<Guid>("AppId", out appId);
		info.TryGetValue<Guid>("AppInstanceId", out appInstanceId);
		info.TryGetValue<int>("EventId", out eventId);
		info.TryGetValue<string>("Value", out _value);
		info.TryGetValue<string>("InstallLocation", out installLocation);
	}

	public SPAppUsageEntry(object[] objArray)
		: base(objArray)
	{
		Initialize((Guid)objArray[SPUsageEntry.CommonColumnCount], (Guid)objArray[SPUsageEntry.CommonColumnCount + 1], (int)objArray[SPUsageEntry.CommonColumnCount + 2], (string)objArray[SPUsageEntry.CommonColumnCount + 3], (Guid)objArray[SPUsageEntry.CommonColumnCount + 4], (Guid)objArray[SPUsageEntry.CommonColumnCount + 5], (string)objArray[SPUsageEntry.CommonColumnCount + 6]);
	}

	private void Initialize(Guid siteId, Guid webId, int eventId, string value, Guid appId, Guid appInstanceId, string installLocation)
	{
		this.appId = appId;
		this.appInstanceId = appInstanceId;
		this.siteId = siteId;
		this.webId = webId;
		this.eventId = eventId;
		_value = value;
		this.installLocation = installLocation;
	}

	public void GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("SiteId", SiteId);
		info.AddValue("WebId", WebId);
		info.AddValue("EventId", EventId);
		info.AddValue("Value", Value);
		info.AddValue("AppId", AppId);
		info.AddValue("AppInstanceId", AppInstanceId);
		info.AddValue("InstallLocation", InstallLocation);
	}
}
