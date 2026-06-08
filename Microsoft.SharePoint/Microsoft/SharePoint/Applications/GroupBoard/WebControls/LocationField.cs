using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x02003587 RID: 13703
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class LocationField : TextField
	{
		// Token: 0x1700A396 RID: 41878
		// (get) Token: 0x0601FDBB RID: 130491 RVA: 0x00B0B330 File Offset: 0x00B09530
		protected override string DefaultTemplateName
		{
			get
			{
				return "GroupBoardLocationField";
			}
		}

		// Token: 0x0601FDBC RID: 130492 RVA: 0x00B0B337 File Offset: 0x00B09537
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			this.EnsureChildControls();
			base.OnInit(e);
		}

		// Token: 0x0601FDBD RID: 130493 RVA: 0x00B0B348 File Offset: 0x00B09548
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.m_isDirty != null && this.textBox != null)
			{
				SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(LocationField), "LocatioonFieldId", string.Concat(new string[]
				{
					"var gGbwLocationIsDirtyID = '",
					this.m_isDirty.ClientID,
					"'; var gGbwLocationTextID = '",
					this.textBox.ClientID,
					"';"
				}));
			}
		}

		// Token: 0x0601FDBE RID: 130494 RVA: 0x00B0B3C8 File Offset: 0x00B095C8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			if (base.ControlMode != SPControlMode.New)
			{
				return;
			}
			this.m_isDirty = (HtmlInputHidden)this.TemplateContainer.FindControl("IsDirty");
			if (this.m_isDirty != null && base.ControlMode != SPControlMode.New)
			{
				this.m_isDirty.Value = "true";
			}
			this.textBox.Attributes.Add("onchange", "GbwLocationDirty(this)");
		}

		// Token: 0x04019FCC RID: 106444
		private HtmlInputHidden m_isDirty;
	}
}
