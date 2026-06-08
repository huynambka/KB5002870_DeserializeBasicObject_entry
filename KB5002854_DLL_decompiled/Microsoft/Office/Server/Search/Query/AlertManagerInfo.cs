using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AlertManagerInfo
{
	private bool searchAlertsEnabled;

	private int searchAlertNotificationQuota;

	private int searchAlertNotificationFormatVersion;

	[DataMember]
	public bool SearchAlertsEnabled
	{
		get
		{
			return searchAlertsEnabled;
		}
		set
		{
			searchAlertsEnabled = value;
		}
	}

	[DataMember]
	public int SearchAlertNotificationQuota
	{
		get
		{
			return searchAlertNotificationQuota;
		}
		set
		{
			searchAlertNotificationQuota = value;
		}
	}

	[DataMember]
	public int SearchAlertNotificationFormatVersion
	{
		get
		{
			return searchAlertNotificationFormatVersion;
		}
		set
		{
			searchAlertNotificationFormatVersion = value;
		}
	}
}
