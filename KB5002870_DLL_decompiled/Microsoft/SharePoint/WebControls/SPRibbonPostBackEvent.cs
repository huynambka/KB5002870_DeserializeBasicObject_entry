using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[DataContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRibbonPostBackEvent
{
	[DataMember(Name = "id", Order = 1)]
	private string m_EventId;

	[DataMember(Name = "args", Order = 2, EmitDefaultValue = false)]
	private object[] m_Args;

	public string Id => m_EventId;

	public object[] Arguments => m_Args;

	public SPRibbonPostBackEvent(string eventId, object[] eventArgs)
	{
		if (string.IsNullOrEmpty(eventId))
		{
			throw new ArgumentNullException("eventId");
		}
		m_EventId = eventId;
		m_Args = eventArgs;
	}
}
