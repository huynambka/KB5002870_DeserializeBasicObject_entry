using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class SRHomePage : PJWebPage
{
	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.SRHome;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[1] { "RibbonPage" }), false);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("ps.teammembers.js"), false);
		RibbonScriptManager.ManualInitRibbon(((Control)(object)this).Page, base.PjContext);
		LogUserEngagement("SRHome");
		base.OnPreRender(e);
	}

	protected override string ProcessCallback(string arg)
	{
		PJServerCallBack pJServerCallBack = new SRAddEditDeleteCallBack();
		return pJServerCallBack.ProcessCallBack(arg);
	}
}
