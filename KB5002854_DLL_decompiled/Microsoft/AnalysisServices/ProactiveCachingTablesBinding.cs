using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("E0F5C3A7-D47D-47ED-BD52-99E1BBD1DB23")]
public sealed class ProactiveCachingTablesBinding : ProactiveCachingObjectNotificationBinding
{
	private TableNotificationCollection tableNotifications = new TableNotificationCollection();

	[XmlArrayItem(typeof(TableNotification))]
	[XmlArray]
	public TableNotificationCollection TableNotifications => tableNotifications;

	public ProactiveCachingTablesBinding CopyTo(ProactiveCachingTablesBinding obj)
	{
		CopyTo((ProactiveCachingObjectNotificationBinding)obj);
		TableNotifications.CopyTo(obj.TableNotifications);
		return obj;
	}

	public override Binding Clone()
	{
		return CopyTo(new ProactiveCachingTablesBinding());
	}
}
