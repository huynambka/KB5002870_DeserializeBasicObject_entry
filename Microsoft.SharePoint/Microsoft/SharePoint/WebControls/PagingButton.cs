using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200236E RID: 9070
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class PagingButton : TemplateBasedControl
	{
		// Token: 0x170069E8 RID: 27112
		// (get) Token: 0x0601630E RID: 90894 RVA: 0x00880D5F File Offset: 0x0087EF5F
		protected override string DefaultTemplateName
		{
			get
			{
				return "PagingButton";
			}
		}

		// Token: 0x170069E9 RID: 27113
		// (get) Token: 0x0601630F RID: 90895 RVA: 0x00880D68 File Offset: 0x0087EF68
		// (set) Token: 0x06016310 RID: 90896 RVA: 0x00880DE4 File Offset: 0x0087EFE4
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				try
				{
					SPList parentList = base.RenderContext.ViewContext.View.ParentList;
					if (parentList != null && !parentList.DoesUserHavePermissionsForUI(SPBasePermissions.ViewFormPages, true))
					{
						return false;
					}
					return base.Visible;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6625088U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Failed to Check Visible property for PagingButton. Exception: {1}", new object[] { ex });
				}
				return false;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x06016311 RID: 90897 RVA: 0x00880DF0 File Offset: 0x0087EFF0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			Literal literal = (Literal)this.TemplateContainer.FindControl("WebPartQualifier");
			if (literal != null)
			{
				literal.Text = base.RenderContext.ViewContext.Qualifier;
			}
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				ScriptLink.RegisterOnDemand(this.Page, "offline.js", false);
			}
		}
	}
}
