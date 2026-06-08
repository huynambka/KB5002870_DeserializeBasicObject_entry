using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002535 RID: 9525
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileComputedField : SPMobileBaseTextField
	{
		// Token: 0x17006FF2 RID: 28658
		// (get) Token: 0x0601764A RID: 95818 RVA: 0x008ED270 File Offset: 0x008EB470
		public override bool SPReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17006FF3 RID: 28659
		// (get) Token: 0x0601764B RID: 95819 RVA: 0x008ED273 File Offset: 0x008EB473
		protected virtual SPFieldComputed ComputedField
		{
			get
			{
				return this.Field as SPFieldComputed;
			}
		}

		// Token: 0x17006FF4 RID: 28660
		// (get) Token: 0x0601764C RID: 95820 RVA: 0x008ED280 File Offset: 0x008EB480
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_singlelinetextfieldtextlimit";
			}
		}

		// Token: 0x0601764D RID: 95821 RVA: 0x008ED288 File Offset: 0x008EB488
		protected SPMobileStripLink CreateUrlwMenuLink(int textLimit)
		{
			string fieldValueAsText = this.ComputedField.GetFieldValueAsText(this.ItemFieldValue);
			if (string.IsNullOrEmpty(fieldValueAsText))
			{
				return null;
			}
			SPFieldUrlValue spfieldUrlValue = new SPFieldUrlValue(fieldValueAsText);
			this.LinkControl.Text = SPMobileUtility.GetEllipsisString(spfieldUrlValue.Description, textLimit);
			string text = SPMobileUtility.EncodePathAndQueryStrings(spfieldUrlValue.Url);
			this.LinkControl.NavigateUrl = SPMobileUtility.TryAppendMobileQueryString(text, true);
			return this.LinkControl;
		}

		// Token: 0x0601764E RID: 95822 RVA: 0x008ED2F4 File Offset: 0x008EB4F4
		protected override Control CreateControlForSimpleView()
		{
			HyperLink hyperLink = null;
			if (this.InternalName.Equals("URLwMenu"))
			{
				hyperLink = this.CreateUrlwMenuLink(0);
			}
			else if (this.InternalName.Equals("LinkFilename") || this.InternalName.Equals("LinkFilenameNoMenu") || this.InternalName.Equals("NameOrTitle"))
			{
				hyperLink = base.FileItemNavigation;
			}
			if (hyperLink == null)
			{
				return base.CreateControlForSimpleView();
			}
			if (this.NeedEllipsisRendering && !string.IsNullOrEmpty(hyperLink.Text))
			{
				SPMobileUtility.GetEllipsisString(hyperLink.Text, this.TextLengthLimit);
			}
			hyperLink.ID = "Field_Name_" + this.InternalName + this.UniqueID.ToString(CultureInfo.InvariantCulture);
			return hyperLink;
		}

		// Token: 0x0601764F RID: 95823 RVA: 0x008ED3B4 File Offset: 0x008EB5B4
		protected override Control CreateControlAsLink()
		{
			if (this.ComputedField.InternalName.Equals("URLwMenu"))
			{
				return this.CreateUrlwMenuLink(this.TextLengthLimit);
			}
			SPMobileStripLink spmobileStripLink = base.FileItemNavigation;
			if (spmobileStripLink == null)
			{
				spmobileStripLink = base.FolderItemNavigation;
			}
			if (spmobileStripLink != null && string.IsNullOrEmpty(spmobileStripLink.Text))
			{
				SPMobileUtility.GetEllipsisString(spmobileStripLink.Text, this.TextLengthLimit);
				return spmobileStripLink;
			}
			return base.CreateControlAsLink();
		}

		// Token: 0x06017650 RID: 95824 RVA: 0x008ED424 File Offset: 0x008EB624
		protected override bool NeedLinkRendering()
		{
			if (this.IsFileItem())
			{
				return this.m_linkFileFieldNames.Contains(this.InternalName);
			}
			if (this.IsFolderItem())
			{
				return !this.IsNonLinkFolderItem(this.Field);
			}
			return this.InternalName.Equals("URLwMenu");
		}

		// Token: 0x06017651 RID: 95825 RVA: 0x008ED473 File Offset: 0x008EB673
		protected virtual bool IsNonLinkFolderItem(SPField field)
		{
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			return this.m_folderFieldNames.Contains(field.InternalName);
		}

		// Token: 0x17006FF5 RID: 28661
		// (get) Token: 0x06017652 RID: 95826 RVA: 0x008ED494 File Offset: 0x008EB694
		internal override bool IsViewFilterField
		{
			get
			{
				return SPMobileUtility.IsSupportedComputedField(this.Field);
			}
		}

		// Token: 0x0400F19C RID: 61852
		private List<string> m_linkFileFieldNames = new List<string> { "LinkFilename", "LinkFilenameNoMenu", "NameOrTitle" };

		// Token: 0x0400F19D RID: 61853
		private List<string> m_folderFieldNames = new List<string> { "LinkDiscussionTitle", "PersonViewMinimal", "BodyAndMore" };
	}
}
