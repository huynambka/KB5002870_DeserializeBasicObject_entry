using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200260B RID: 9739
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileFileField : SPMobileBaseFieldControl
	{
		// Token: 0x1700722B RID: 29227
		// (get) Token: 0x06017B4C RID: 97100 RVA: 0x009005C1 File Offset: 0x008FE7C1
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_filefieldtextlimit";
			}
		}

		// Token: 0x1700722C RID: 29228
		// (get) Token: 0x06017B4D RID: 97101 RVA: 0x009005C8 File Offset: 0x008FE7C8
		public SPFieldFile FileField
		{
			get
			{
				return this.Field as SPFieldFile;
			}
		}

		// Token: 0x1700722D RID: 29229
		// (get) Token: 0x06017B4E RID: 97102 RVA: 0x009005D5 File Offset: 0x008FE7D5
		// (set) Token: 0x06017B4F RID: 97103 RVA: 0x009005E2 File Offset: 0x008FE7E2
		public string Text
		{
			get
			{
				return this.TextBoxControl.Text;
			}
			set
			{
				this.TextBoxControl.Text = value;
			}
		}

		// Token: 0x1700722E RID: 29230
		// (get) Token: 0x06017B50 RID: 97104 RVA: 0x009005F0 File Offset: 0x008FE7F0
		public override object Value
		{
			get
			{
				if (!this.IsFolderItem())
				{
					return base.Value;
				}
				return this.Text;
			}
		}

		// Token: 0x1700722F RID: 29231
		// (get) Token: 0x06017B51 RID: 97105 RVA: 0x00900608 File Offset: 0x008FE808
		internal SPMobileTextBox TextBoxControl
		{
			get
			{
				if (this.m_TextBoxControl == null)
				{
					this.m_TextBoxControl = new SPMobileTextBox();
					this.m_TextBoxControl.ID = this.Field.InternalName + "_TextBox";
					this.m_TextBoxControl.MaxLength = SPGlobal.iMaxLengthOfFileNameNoSuffix;
				}
				return this.m_TextBoxControl;
			}
		}

		// Token: 0x06017B52 RID: 97106 RVA: 0x00900660 File Offset: 0x008FE860
		protected override MobileControl CreateControlForEdit()
		{
			if (!this.IsFolderItem())
			{
				return base.CreateControlForEdit();
			}
			MobileControl mobileControl = null;
			if (this.Item != null && this.Field != null)
			{
				if (this.NeedEllipsisRendering)
				{
					mobileControl = this.CreateControlForDisplay();
				}
				else
				{
					if (!this.Page.IsPostBack)
					{
						this.TextBoxControl.Text = this.Field.GetFieldValueForEdit(this.ItemFieldValue);
					}
					mobileControl = this.TextBoxControl;
				}
			}
			return mobileControl;
		}

		// Token: 0x06017B53 RID: 97107 RVA: 0x009006D0 File Offset: 0x008FE8D0
		public override bool TrySaveFieldValue()
		{
			if (!this.ReadOnly)
			{
				this.ListItem[this.InternalName] = this.PostValue;
				if (this.IsFolderItem())
				{
					this.ListItem["Title"] = this.PostValue;
				}
				return true;
			}
			return false;
		}

		// Token: 0x06017B54 RID: 97108 RVA: 0x00900720 File Offset: 0x008FE920
		protected override MobileControl CreateControlAsLink()
		{
			if (!this.IsFolderItem() && !this.IsFileItem())
			{
				return new LiteralText
				{
					BreakAfter = true
				};
			}
			Link link = base.FileItemNavigation;
			if (link == null)
			{
				link = base.FolderItemNavigation;
			}
			if (link != null)
			{
				SPMobileUtility.ApplyEllipsisRenderingOnText(ref link, this.TextLengthLimit);
				return link;
			}
			return base.CreateControlAsLink();
		}

		// Token: 0x06017B55 RID: 97109 RVA: 0x00900775 File Offset: 0x008FE975
		protected override bool NeedLinkRendering()
		{
			return true;
		}

		// Token: 0x06017B56 RID: 97110 RVA: 0x00900778 File Offset: 0x008FE978
		protected override MobileControl CreateControlForSimpleView()
		{
			Link link = base.FileItemNavigation ?? base.FolderItemNavigation;
			if (this.NeedEllipsisRendering)
			{
				SPMobileUtility.ApplyEllipsisRenderingOnText(ref link, this.TextLengthLimit);
			}
			if (!string.IsNullOrEmpty(link.NavigateUrl))
			{
				link.NavigateUrl = SPMobileUtility.TryAppendFilterQueryStringsFromCurrentUrl(link.NavigateUrl);
			}
			return link;
		}

		// Token: 0x0400F2B5 RID: 62133
		private SPMobileTextBox m_TextBoxControl;
	}
}
