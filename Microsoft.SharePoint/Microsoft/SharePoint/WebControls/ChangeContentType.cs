using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022DD RID: 8925
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ChangeContentType : FormComponent
	{
		// Token: 0x17006838 RID: 26680
		// (get) Token: 0x06015E10 RID: 89616 RVA: 0x00860D80 File Offset: 0x0085EF80
		// (set) Token: 0x06015E11 RID: 89617 RVA: 0x00860E40 File Offset: 0x0085F040
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (base.ControlMode != SPControlMode.Edit)
				{
					return false;
				}
				if (SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "OnlyIncludeOneField", SPRequestParameterSource.QueryString))
				{
					return false;
				}
				if (base.List == null || !base.List.ContentTypesEnabled || !base.Visible)
				{
					return false;
				}
				int num = 0;
				foreach (SPContentType spcontentType in base.ItemContext.ContentTypes)
				{
					if (base.ItemContext.FormContext.IsFolder || !spcontentType.Id.IsChildOf(SPBuiltInContentTypeId.Folder))
					{
						num++;
					}
				}
				return num > 1;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x17006839 RID: 26681
		// (get) Token: 0x06015E12 RID: 89618 RVA: 0x00860E49 File Offset: 0x0085F049
		protected override string DefaultTemplateName
		{
			get
			{
				return "ChangeContentType";
			}
		}

		// Token: 0x06015E13 RID: 89619 RVA: 0x00860E50 File Offset: 0x0085F050
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			if (this.Visible)
			{
				this.EnsureChildControls();
				DropDownList dropDownList = (DropDownList)this.TemplateContainer.FindControl("ContentTypeChoice");
				if (!this.Page.IsPostBack)
				{
					foreach (SPContentType spcontentType in base.ItemContext.ContentTypes)
					{
						if (base.ItemContext.FormContext.IsFolder || !spcontentType.Id.IsChildOf(SPBuiltInContentTypeId.Folder))
						{
							dropDownList.Items.Add(new ListItem(spcontentType.Name, spcontentType.Id.ToString()));
						}
					}
					dropDownList.Attributes["onchange"] = "javascript:ChangeContentType(\"" + dropDownList.ClientID + "\");return false;";
				}
				dropDownList.SelectedValue = base.ItemContext.ContentType.Id.ToString();
				Label label = (Label)this.TemplateContainer.FindControl("ContentTypeDescription");
				label.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(base.ItemContext.ContentType.Description);
				if (SPUtility.IsCompatibilityLevel15Up)
				{
					label.CssClass = "ms-metadata";
				}
			}
		}

		// Token: 0x0400E0B0 RID: 57520
		private const string OneFieldOnly = "OnlyIncludeOneField";
	}
}
