using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class SubmitTSDlgPage : PJDlgPage
{
	protected TextBox idComment;

	protected bool _hasResDrowndown;

	protected Guid tsUID = Guid.Empty;

	protected Guid tsManagerGuid = Guid.Empty;

	protected string tsManagerName = "";

	protected Guid _resUID;

	public override void PJDlgPage_OnLoad(EventArgs e)
	{
		_resUID = base.PjContext.UserGuid;
		if (base.PjContext.Request["NoRes"] != null)
		{
			_hasResDrowndown = false;
		}
		else
		{
			_hasResDrowndown = true;
		}
		if (base.PjContext.Request["tsUID"] != null)
		{
			string g = base.PjContext.Request["tsUID"];
			tsUID = new Guid(g);
			if (base.PjContext.Request["tsManagerUID"] != null)
			{
				tsManagerGuid = new Guid(base.PjContext.Request["tsManagerUID"]);
			}
			if (base.PjContext.Request["tsManagerName"] != null)
			{
				tsManagerName = base.PjContext.Request["tsManagerName"].ToString();
			}
		}
		AddClientIDReference(idComment);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
	}
}
