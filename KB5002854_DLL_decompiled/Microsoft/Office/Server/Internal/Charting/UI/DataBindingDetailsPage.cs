using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Internal.Charting.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Internal.Charting.UI;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class DataBindingDetailsPage : ChartAdminPageBase, IDataBindingPage
{
	private string chartWebPartUrl;

	private ChartWebPart chartWebPart;

	private ChartDataBinding chartDataBinding;

	private string processKey;

	public ChartWebPart ChartWebPart => chartWebPart;

	public string ChartWebPartUrl => chartWebPartUrl;

	public string ProcessKey => processKey;

	public ChartDataBinding ChartDataBinding
	{
		get
		{
			return chartDataBinding;
		}
		set
		{
			chartDataBinding = value;
			SaveInCurrentWorkingSet(ProcessKey + "ChartDataBinding", chartDataBinding);
		}
	}

	public string CustomSessionKey => base.CustomSessionStateKey;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		chartWebPartUrl = ((Page)(object)this).Request.UrlReferrer.ToString();
		processKey = Guid.NewGuid().ToString();
	}
}
