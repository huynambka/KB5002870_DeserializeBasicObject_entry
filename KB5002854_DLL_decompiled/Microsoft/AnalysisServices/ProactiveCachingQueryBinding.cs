using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("85A81986-C3BB-4612-84B8-677318AA1401")]
public sealed class ProactiveCachingQueryBinding : ProactiveCachingBinding
{
	private TimeSpan refreshInterval = Defaults.ProactiveCachingQueryBinding_RefreshInterval;

	private QueryNotificationCollection queryNotifications = new QueryNotificationCollection();

	[RefreshProperties(RefreshProperties.All)]
	public TimeSpan RefreshInterval
	{
		get
		{
			return refreshInterval;
		}
		set
		{
			refreshInterval = value;
		}
	}

	[XmlArrayItem(typeof(QueryNotification))]
	[XmlArray]
	public QueryNotificationCollection QueryNotifications => queryNotifications;

	public ProactiveCachingQueryBinding CopyTo(ProactiveCachingQueryBinding obj)
	{
		CopyTo((Binding)obj);
		obj.RefreshInterval = RefreshInterval;
		QueryNotifications.CopyTo(obj.QueryNotifications);
		return obj;
	}

	public override Binding Clone()
	{
		return CopyTo(new ProactiveCachingQueryBinding());
	}
}
