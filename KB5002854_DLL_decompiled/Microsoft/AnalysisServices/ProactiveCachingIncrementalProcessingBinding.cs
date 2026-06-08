using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("DA982292-8FD9-4F41-92D9-C1B2F024F060")]
public sealed class ProactiveCachingIncrementalProcessingBinding : ProactiveCachingBinding
{
	private TimeSpan refreshInterval = Defaults.ProactiveCachingIncrementalProcessingBinding_RefreshInterval;

	private IncrementalProcessingNotificationCollection incrementalProcessingNotifications = new IncrementalProcessingNotificationCollection();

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

	[XmlArrayItem(typeof(IncrementalProcessingNotification))]
	[XmlArray]
	public IncrementalProcessingNotificationCollection IncrementalProcessingNotifications => incrementalProcessingNotifications;

	public ProactiveCachingIncrementalProcessingBinding CopyTo(ProactiveCachingIncrementalProcessingBinding obj)
	{
		CopyTo((Binding)obj);
		obj.RefreshInterval = RefreshInterval;
		IncrementalProcessingNotifications.CopyTo(obj.IncrementalProcessingNotifications);
		return obj;
	}

	public override Binding Clone()
	{
		return CopyTo(new ProactiveCachingIncrementalProcessingBinding());
	}
}
