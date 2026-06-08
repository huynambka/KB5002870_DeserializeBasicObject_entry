using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Guid("B12FFCB3-D3A6-4a57-B2F6-91A25EE48EFE")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:searchadmindashboardwebpart")]
public class SystemStatusBase : SearchAdminDashboardWebPart, ICallbackEventHandler
{
	protected override bool AllowPaging => false;

	protected override bool HasMorePages => false;

	protected override uint TotalPages => 1u;

	protected override string[] GetHeaders()
	{
		return new string[0];
	}

	protected override int GetColumnSpan()
	{
		return 2;
	}

	protected virtual void HandleCallBackEvent()
	{
	}

	protected override void BindContentToTable(int pageNumber, Table contentTable)
	{
	}
}
