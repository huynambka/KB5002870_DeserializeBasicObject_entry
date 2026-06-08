using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.InformationPolicy;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class CustomSettingsControl : UserControl, IPostBackDataHandler
{
	public abstract SPList List { get; set; }

	public abstract SPContentType ContentType { get; set; }

	public abstract string CustomData { get; set; }

	public abstract bool LoadPostData(string postDataKey, NameValueCollection values);

	public abstract void RaisePostDataChangedEvent();
}
