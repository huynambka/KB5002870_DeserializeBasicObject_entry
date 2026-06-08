using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("4198255B-F85B-4F3D-9441-DA6F70765599")]
[XmlInclude(typeof(ProactiveCachingInheritedBinding))]
[XmlInclude(typeof(ProactiveCachingTablesBinding))]
public abstract class ProactiveCachingObjectNotificationBinding : ProactiveCachingBinding
{
	private NotificationTechnique notificationTechnique;

	[DefaultValue(NotificationTechnique.Client)]
	public NotificationTechnique NotificationTechnique
	{
		get
		{
			return notificationTechnique;
		}
		set
		{
			notificationTechnique = value;
		}
	}

	protected ProactiveCachingObjectNotificationBinding CopyTo(ProactiveCachingObjectNotificationBinding obj)
	{
		CopyTo((Binding)obj);
		obj.NotificationTechnique = NotificationTechnique;
		return obj;
	}
}
