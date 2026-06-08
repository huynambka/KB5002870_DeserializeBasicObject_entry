using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class RefinementPreview : LayoutsPageBase
{
	protected override SPBasePermissions RightsRequired => (SPBasePermissions)200704;

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Dialog.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "Search.Refinementconfiguration.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "Search.Refinementconfigurationdialog.js", false);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "sp.search.js", false);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "Srch.Resources.resx", false, true);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "Search.ClientControls.js", false);
	}
}
