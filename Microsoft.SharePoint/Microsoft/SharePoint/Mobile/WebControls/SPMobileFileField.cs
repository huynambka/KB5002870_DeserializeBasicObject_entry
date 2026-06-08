using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002553 RID: 9555
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileFileField : SPMobileBaseFieldControl
	{
		// Token: 0x17007047 RID: 28743
		// (get) Token: 0x060176FC RID: 95996 RVA: 0x008EFB81 File Offset: 0x008EDD81
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_filefieldtextlimit";
			}
		}

		// Token: 0x17007048 RID: 28744
		// (get) Token: 0x060176FD RID: 95997 RVA: 0x008EFB88 File Offset: 0x008EDD88
		public SPFieldFile FileField
		{
			get
			{
				return this.Field as SPFieldFile;
			}
		}

		// Token: 0x17007049 RID: 28745
		// (get) Token: 0x060176FE RID: 95998 RVA: 0x008EFB95 File Offset: 0x008EDD95
		// (set) Token: 0x060176FF RID: 95999 RVA: 0x008EFBA2 File Offset: 0x008EDDA2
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

		// Token: 0x1700704A RID: 28746
		// (get) Token: 0x06017700 RID: 96000 RVA: 0x008EFBB0 File Offset: 0x008EDDB0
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

		// Token: 0x1700704B RID: 28747
		// (get) Token: 0x06017701 RID: 96001 RVA: 0x008EFBC8 File Offset: 0x008EDDC8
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

		// Token: 0x06017702 RID: 96002 RVA: 0x008EFC20 File Offset: 0x008EDE20
		protected override Control CreateControlForEdit()
		{
			if (!this.IsFolderItem())
			{
				return base.CreateControlForEdit();
			}
			Control control = null;
			if (this.Item != null && this.Field != null)
			{
				if (this.NeedEllipsisRendering)
				{
					control = this.CreateControlForDisplay();
				}
				else
				{
					if (!this.Page.IsPostBack)
					{
						this.TextBoxControl.Text = this.Field.GetFieldValueForEdit(this.ItemFieldValue);
					}
					control = this.TextBoxControl;
				}
			}
			return control;
		}

		// Token: 0x06017703 RID: 96003 RVA: 0x008EFC90 File Offset: 0x008EDE90
		public override bool TrySaveFieldValue()
		{
			if (!this.SPReadOnly)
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

		// Token: 0x06017704 RID: 96004 RVA: 0x008EFCE0 File Offset: 0x008EDEE0
		protected override Control CreateControlAsLink()
		{
			if (!this.IsFolderItem() && !this.IsFileItem())
			{
				return new LiteralText
				{
					BreakAfter = true
				};
			}
			SPMobileStripLink spmobileStripLink = base.FileItemNavigation;
			if (spmobileStripLink == null)
			{
				spmobileStripLink = base.FolderItemNavigation;
			}
			if (spmobileStripLink != null)
			{
				SPMobileUtility.GetEllipsisString(spmobileStripLink.Text, this.TextLengthLimit);
				return spmobileStripLink;
			}
			return base.CreateControlAsLink();
		}

		// Token: 0x06017705 RID: 96005 RVA: 0x008EFD3A File Offset: 0x008EDF3A
		protected override bool NeedLinkRendering()
		{
			return true;
		}

		// Token: 0x06017706 RID: 96006 RVA: 0x008EFD40 File Offset: 0x008EDF40
		protected override Control CreateControlForSimpleView()
		{
			HyperLink hyperLink = base.FileItemNavigation ?? base.FolderItemNavigation;
			if (this.NeedEllipsisRendering && string.IsNullOrEmpty(hyperLink.Text))
			{
				SPMobileUtility.GetEllipsisString(hyperLink.Text, this.TextLengthLimit);
			}
			hyperLink.ID = "Field_Name_" + this.UniqueID.ToString(CultureInfo.InvariantCulture);
			return hyperLink;
		}

		// Token: 0x0400F1BF RID: 61887
		private SPMobileTextBox m_TextBoxControl;
	}
}
