using System;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAuditEntry
{
	private Guid m_guidSiteId;

	private Guid m_guidItemId;

	private SPAuditItemType m_itemType;

	private int m_userId;

	private int? m_appPrincipalId;

	private string m_strMachineName;

	private string m_strMachineIP;

	private string m_strDocLocation;

	private SPAuditLocationType m_locationType;

	private DateTime m_dtOccurred;

	private SPAuditEventType m_event;

	private string m_strEventName;

	private SPAuditEventSource m_eventSource;

	private string m_strSourceName;

	private string m_strEventData;

	public Guid SiteId => m_guidSiteId;

	public Guid ItemId => m_guidItemId;

	public SPAuditItemType ItemType => m_itemType;

	public int UserId => m_userId;

	public int? AppPrincipalId => m_appPrincipalId;

	public string MachineName => m_strMachineName;

	public string MachineIP => m_strMachineIP;

	public string DocLocation => m_strDocLocation;

	public SPAuditLocationType LocationType => m_locationType;

	public DateTime Occurred => m_dtOccurred;

	public SPAuditEventType Event => m_event;

	public string EventName => m_strEventName;

	public SPAuditEventSource EventSource => m_eventSource;

	public string SourceName => m_strSourceName;

	public string EventData => m_strEventData;

	internal SPAuditEntry(Guid siteId, Guid itemId, SPAuditItemType itemType, int userId, string machineName, string machineIP, string docLocation, SPAuditLocationType locationType, DateTime occurred, SPAuditEventType eventType, string eventName, SPAuditEventSource eventSource, string sourceName, string eventData, int? appPrincipalId)
	{
		m_guidSiteId = siteId;
		m_guidItemId = itemId;
		m_itemType = itemType;
		m_userId = userId;
		m_appPrincipalId = appPrincipalId;
		m_strMachineName = machineName;
		m_strMachineIP = machineIP;
		m_strDocLocation = docLocation;
		m_locationType = locationType;
		m_dtOccurred = occurred;
		m_event = eventType;
		m_strEventName = eventName;
		m_eventSource = eventSource;
		m_strSourceName = sourceName;
		m_strEventData = eventData;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder("<AuditEntry>");
		stringBuilder.AppendFormat("<SiteId>{0}</SiteId><ItemId>{1}</ItemId><ItemType>{2}</ItemType>", SiteId, ItemId, ItemType);
		if (UserId >= 0)
		{
			stringBuilder.AppendFormat("<UserId>{0}</UserId>", UserId);
		}
		if (MachineName != null)
		{
			stringBuilder.AppendFormat("<MachineName>{0}</MachineName>", MachineName);
		}
		if (MachineIP != null)
		{
			stringBuilder.AppendFormat("<MachineIP>{0}</MachineIP>", MachineIP);
		}
		if (DocLocation != null)
		{
			stringBuilder.AppendFormat("<DocLocation>{0}</DocLocation>", DocLocation);
		}
		if (LocationType != SPAuditLocationType.Invalid)
		{
			stringBuilder.AppendFormat("<LocationType>{0}</LocationType>", LocationType);
		}
		stringBuilder.AppendFormat("<Occurred>{0}</Occurred><Event>{1}</Event>", Occurred, Event);
		if (EventName != null)
		{
			stringBuilder.AppendFormat("<EventName>{0}</EventName>", EventName);
		}
		stringBuilder.AppendFormat("<EventSource>{0}</EventSource>", EventSource);
		if (SourceName != null)
		{
			stringBuilder.AppendFormat("<SourceName>{0}</SourceName>", SourceName);
		}
		if (EventData != null)
		{
			stringBuilder.AppendFormat("<EventData>{0}</EventData>", EventData);
		}
		if (AppPrincipalId.HasValue)
		{
			stringBuilder.AppendFormat("<AppPrincipalId>{0}</AppPrincipalId>", AppPrincipalId.Value);
		}
		stringBuilder.Append("</AuditEntry>");
		return stringBuilder.ToString();
	}
}
