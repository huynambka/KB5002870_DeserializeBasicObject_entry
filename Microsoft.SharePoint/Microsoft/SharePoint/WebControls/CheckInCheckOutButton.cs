using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002360 RID: 9056
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class CheckInCheckOutButton : FormButton
	{
		// Token: 0x170069D0 RID: 27088
		// (get) Token: 0x060162CA RID: 90826 RVA: 0x0087C8D8 File Offset: 0x0087AAD8
		// (set) Token: 0x060162CB RID: 90827 RVA: 0x0087C964 File Offset: 0x0087AB64
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return !base.ItemContext.FormContext.IsFolder && base.List != null && base.List.BaseType == SPBaseType.DocumentLibrary && base.List.BaseTemplate != SPListTemplateType.ListTemplateCatalog && base.List.BaseTemplate != SPListTemplateType.SolutionCatalog && base.List.BaseTemplate != SPListTemplateType.WebPartCatalog && base.List.BaseTemplate != SPListTemplateType.WebTemplateCatalog && !SPUtility.IsLockedAsReadOnly(base.Item, base.Web) && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x170069D1 RID: 27089
		// (get) Token: 0x060162CC RID: 90828 RVA: 0x0087C96D File Offset: 0x0087AB6D
		// (set) Token: 0x060162CD RID: 90829 RVA: 0x0087C975 File Offset: 0x0087AB75
		[DefaultValue("")]
		[Category("Behavior")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_command = value;
				this.ViewState["RibbonCommand"] = value;
			}
		}

		// Token: 0x170069D2 RID: 27090
		// (get) Token: 0x060162CE RID: 90830 RVA: 0x0087C999 File Offset: 0x0087AB99
		public override string ButtonID
		{
			get
			{
				if (base.ButtonID != null)
				{
					return base.ButtonID;
				}
				if (!SPUtility.IsCheckedOut(base.Item))
				{
					return "diidIOCheckOut";
				}
				return "diidIOCheckIn";
			}
		}

		// Token: 0x060162CF RID: 90831 RVA: 0x0087C9C4 File Offset: 0x0087ABC4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Visible)
			{
				string text = (string)base.Item["FileRef"];
				if (!SPUtility.IsCheckedOut(base.Item))
				{
					this.RibbonCommand = "Ribbon.ListForm.Display.Manage.CheckOut";
					if (string.IsNullOrEmpty(base.Text))
					{
						base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextCheckOut", new object[0]));
					}
					if (string.IsNullOrEmpty(base.ImageUrl))
					{
						base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/checkout.gif");
					}
					if (string.IsNullOrEmpty(this.AccessKey))
					{
						this.AccessKey = SPResource.GetString("ButtonTextCheckOutAK", new object[0]);
					}
					string text2 = "";
					if (base.List != null && base.List.BaseTemplate != SPListTemplateType.PictureLibrary && base.Web.UIVersion < 15 && base.ListItem != null && !base.ListItem.IsNew && base.ListItem.DoesUserHavePermissionsForUI(SPBasePermissions.UseClientIntegration))
					{
						text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPUtility.MapToControl(base.Web, text, "") + ".3");
					}
					if (string.IsNullOrEmpty(base.NavigateUrl))
					{
						base.NavigateUrl = "javascript:";
					}
					base.OnClientClick = string.Concat(new string[]
					{
						"javascript:CoreInvoke('CheckoutDocument', '",
						SPHttpUtility.EcmaScriptStringLiteralEncode(base.Web.Site.MakeFullUrl(base.List.ParentWebUrl)),
						"','",
						SPHttpUtility.EcmaScriptStringLiteralEncode(text),
						"','",
						text2,
						"');"
					});
				}
				else
				{
					this.RibbonCommand = "Ribbon.ListForm.Display.Manage.CheckIn";
					base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextCheckIn", new object[0]));
					base.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/checkin.gif";
					this.AccessKey = SPResource.GetString("ButtonTextCheckInAK", new object[0]);
					base.NavigateUrl = "javascript:";
					base.OnClientClick = string.Concat(new string[]
					{
						"javascript:CoreInvoke('NavigateToCheckinAspx','",
						SPHttpUtility.EcmaScriptStringLiteralEncode(base.Web.Site.MakeFullUrl(base.List.ParentWebUrl)),
						"','FileName=",
						SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlKeyValueEncode((string)base.Item["FileRef"])),
						"&List=",
						base.ListIdForUrlKeyValue,
						"');return false;"
					});
				}
				base.PermissionContext = PermissionContext.CurrentItem;
				if (base.Permissions == SPBasePermissions.EmptyMask)
				{
					base.Permissions = SPBasePermissions.EditListItems;
				}
			}
		}

		// Token: 0x0400E36B RID: 58219
		private string m_command = "Ribbon.ListForm.Display.Manage.CheckIn";
	}
}
