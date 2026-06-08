using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control is obsolete.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class EditCategoryToolBarButton : ToolBarButton
{
	public LocStringId EditTextLocId = (LocStringId)2566;

	public LocStringId ViewTextLocId = (LocStringId)2567;

	public LocStringId EditToolTipLocId = (LocStringId)2566;

	public LocStringId ViewToolTipLocId = (LocStringId)2567;

	public bool AddAllUserParam
	{
		get
		{
			object obj = ViewState["AddAllUserParam"];
			if (obj == null)
			{
				return true;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["AddAllUserParam"] = value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		SQM.SetDpBitsOr(SQMDP.DATAID_UPGRADEWEBCONTROLSOM, 8192u);
		base.OnInit(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		SPRights permissionMask = (SPRights)4;
		if (!SiteInfo.HasPermissions(permissionMask))
		{
			Visible = false;
		}
		base.OnPreRender(e);
	}

	protected override string GetHrefString()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		if (DesignTimeHtmlProviderHelper.IsRenderingDesignTime)
		{
			return "http://www.microsoft.com";
		}
		CURLBuilder cURLBuilder = new CURLBuilder(HttpEncodingUtility.UrlPathDecode(SPAlternateUrl.ContextUri.ToString().Split('?')[0]));
		CURLBuilder.GetParam(EURLParam.CategoryViewMode);
		PageInfo pageInfo = PageInfo.GetPageInfo();
		bool isInEditMode = pageInfo.IsInEditMode;
		cURLBuilder.CopyAllParams();
		cURLBuilder.RemoveParam(EURLParam.PageView);
		cURLBuilder.SetParam(EURLParam.CategoryViewMode, isInEditMode ? "View" : "Edit");
		if (isInEditMode)
		{
			base.TextLocId = ViewTextLocId;
			base.ToolTipLocId = ViewToolTipLocId;
		}
		else
		{
			if (AddAllUserParam)
			{
				cURLBuilder.SetParam(EURLParam.PageView, "Shared");
			}
			base.TextLocId = EditTextLocId;
			base.ToolTipLocId = EditToolTipLocId;
		}
		return cURLBuilder.URL;
	}
}
