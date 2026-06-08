using System.Xml.Serialization;

namespace Microsoft.SharePoint.SoapServer;

[XmlType(Namespace = "http://schemas.microsoft.com/sharepoint/soap/2002/1/alerts/")]
public struct AlertInfo
{
	public string CurrentUser;

	public string AlertServerName;

	public string AlertServerUrl;

	public string AlertServerType;

	public string AlertsManagementUrl;

	public string AlertWebTitle;

	public string NewAlertUrl;

	public string AlertWebId;

	public Alert[] Alerts;
}
