using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200222E RID: 8750
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public static class MdsChromeControl
	{
		// Token: 0x0601579B RID: 87963 RVA: 0x00840AA8 File Offset: 0x0083ECA8
		internal static bool RenderDeltaNow(Control ctrl)
		{
			DeltaPage deltaPage = ctrl.Page as DeltaPage;
			return deltaPage != null && deltaPage.RenderDelta;
		}

		// Token: 0x0601579C RID: 87964 RVA: 0x00840ACC File Offset: 0x0083ECCC
		internal static void ValidateChromeControl(Control ctrl)
		{
			MdsChromeControl.ValidateID(ctrl.ID);
		}

		// Token: 0x0601579D RID: 87965 RVA: 0x00840AD9 File Offset: 0x0083ECD9
		private static void ValidateID(string ID)
		{
			if (string.IsNullOrEmpty(ID))
			{
				throw new ArgumentNullException("ID");
			}
		}

		// Token: 0x0601579E RID: 87966 RVA: 0x00840AF0 File Offset: 0x0083ECF0
		public static void RegisterPageUpdateJson(string json, Control ctrl)
		{
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				MdsChromeControl.ValidateChromeControl(ctrl);
				if (MdsChromeControl.RenderDeltaNow(ctrl))
				{
					SPPageContentManager.RegisterStartupScript(ctrl.Page, typeof(Page), "json" + ctrl.ID, string.Concat(new string[] { "var data", ctrl.ID, "= ", json, ";" }));
					MdsChromeControl.RegisterPageUpdateOnLoad(ctrl);
				}
			}
		}

		// Token: 0x0601579F RID: 87967 RVA: 0x00840B71 File Offset: 0x0083ED71
		internal static void RegisterPageUpdateOnLoad(Control ctrl)
		{
			SPPageContentManager.RegisterStartupScript(ctrl.Page, typeof(Page), "onload" + ctrl.ID, "_spBodyOnLoadFunctionNames.push('_cUpd" + ctrl.ID + "');");
		}

		// Token: 0x060157A0 RID: 87968 RVA: 0x00840BB0 File Offset: 0x0083EDB0
		public static void RegisterPageUpdateFunction(string function, Control ctrl)
		{
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				MdsChromeControl.ValidateChromeControl(ctrl);
				if (!MdsChromeControl.RenderDeltaNow(ctrl))
				{
					SPPageContentManager.RegisterStartupScript(ctrl, typeof(Page), "updatemethod" + ctrl.ID, string.Concat(new string[]
					{
						"function _cUpd", ctrl.ID, "(){var myd = null; if (typeof(data", ctrl.ID, ") != 'undefined') {myd = data", ctrl.ID, ";} var myc = document.getElementById('", ctrl.ClientID, "');_cUpdc", ctrl.ID,
						"(myd, myc);}function _cUpdc", ctrl.ID, "(data, ctrl){", function, "}"
					}));
				}
			}
		}
	}
}
