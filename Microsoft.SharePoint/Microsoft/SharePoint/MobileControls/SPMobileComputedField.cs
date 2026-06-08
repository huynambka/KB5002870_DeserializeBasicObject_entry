using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025EB RID: 9707
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileComputedField : SPMobileBaseTextField
	{
		// Token: 0x170071BE RID: 29118
		// (get) Token: 0x06017A6C RID: 96876 RVA: 0x008FD35A File Offset: 0x008FB55A
		public override bool ReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170071BF RID: 29119
		// (get) Token: 0x06017A6D RID: 96877 RVA: 0x008FD35D File Offset: 0x008FB55D
		protected virtual SPFieldComputed ComputedField
		{
			get
			{
				return this.Field as SPFieldComputed;
			}
		}

		// Token: 0x170071C0 RID: 29120
		// (get) Token: 0x06017A6E RID: 96878 RVA: 0x008FD36A File Offset: 0x008FB56A
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_singlelinetextfieldtextlimit";
			}
		}

		// Token: 0x06017A6F RID: 96879 RVA: 0x008FD374 File Offset: 0x008FB574
		protected Link CreateUrlwMenuLink(int textLimit)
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

		// Token: 0x06017A70 RID: 96880 RVA: 0x008FD3E0 File Offset: 0x008FB5E0
		protected override MobileControl CreateControlForSimpleView()
		{
			Link link = null;
			if (this.InternalName.Equals("URLwMenu"))
			{
				link = this.CreateUrlwMenuLink(0);
			}
			else if (this.InternalName.Equals("LinkFilename") || this.InternalName.Equals("LinkFilenameNoMenu") || this.InternalName.Equals("NameOrTitle"))
			{
				link = base.FileItemNavigation ?? base.FolderItemNavigation;
			}
			if (link == null)
			{
				return base.CreateControlForSimpleView();
			}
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

		// Token: 0x06017A71 RID: 96881 RVA: 0x008FD490 File Offset: 0x008FB690
		protected override MobileControl CreateControlAsLink()
		{
			if (this.ComputedField.InternalName.Equals("URLwMenu"))
			{
				return this.CreateUrlwMenuLink(this.TextLengthLimit);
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

		// Token: 0x06017A72 RID: 96882 RVA: 0x008FD4EC File Offset: 0x008FB6EC
		[Obsolete("Use SPMobileUtility.CreateFolderNavigation instead.")]
		protected virtual MobileControl CreateFolderNavigation()
		{
			MobileControl mobileControl = null;
			string text = Convert.ToString(this.ListItem["FileLeafRef"], CultureInfo.InvariantCulture);
			SPFolder spfolder = null;
			SPFolder currentFolder = this.MobileContext.CurrentFolder;
			if (currentFolder != null && currentFolder.SubFolders != null && currentFolder.SubFolders.Count > 0)
			{
				foreach (object obj in currentFolder.SubFolders)
				{
					SPFolder spfolder2 = (SPFolder)obj;
					if (spfolder2.Name == text)
					{
						spfolder = spfolder2;
						break;
					}
				}
			}
			if (spfolder != null)
			{
				if (this.NeedEllipsisRendering)
				{
					text = this.GetEllipsisString(text);
				}
				this.LinkControl.Text = text;
				this.LinkControl.NavigateUrl = SPMobileUtility.GetViewUrl(this.List, this.View, spfolder);
				mobileControl = this.LinkControl;
			}
			return mobileControl;
		}

		// Token: 0x06017A73 RID: 96883 RVA: 0x008FD5E4 File Offset: 0x008FB7E4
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

		// Token: 0x06017A74 RID: 96884 RVA: 0x008FD633 File Offset: 0x008FB833
		protected virtual bool IsNonLinkFolderItem(SPField field)
		{
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			return this.m_folderFieldNames.Contains(field.InternalName);
		}

		// Token: 0x170071C1 RID: 29121
		// (get) Token: 0x06017A75 RID: 96885 RVA: 0x008FD654 File Offset: 0x008FB854
		internal override bool IsViewFilterField
		{
			get
			{
				return SPMobileUtility.IsSupportedComputedField(this.Field);
			}
		}

		// Token: 0x170071C2 RID: 29122
		// (get) Token: 0x06017A76 RID: 96886 RVA: 0x008FD664 File Offset: 0x008FB864
		[Obsolete("This property is not used within SPMobileComputedField anymore.")]
		protected virtual SPFieldUrl ReferenceUrlField
		{
			get
			{
				if (this.Field == null || this.Field.FieldReferences == null)
				{
					return null;
				}
				string text = "URL";
				IList fieldReferences = this.Field.FieldReferences;
				if (fieldReferences == null || !fieldReferences.Contains(text))
				{
					return null;
				}
				return this.ListItem.Fields.GetFieldByInternalName(text) as SPFieldUrl;
			}
		}

		// Token: 0x170071C3 RID: 29123
		// (get) Token: 0x06017A77 RID: 96887 RVA: 0x008FD6C0 File Offset: 0x008FB8C0
		[Obsolete("This property is not used within SPMobileComputedField anymore.")]
		protected virtual SPFieldUrlValue ReferenceUrlFieldValue
		{
			get
			{
				SPFieldUrlValue spfieldUrlValue = null;
				if (this.ReferenceUrlField != null)
				{
					string internalName = this.ReferenceUrlField.InternalName;
					string text = this.ListItem.GetValue(internalName, false) as string;
					if (!string.IsNullOrEmpty(text))
					{
						object fieldValue = this.ReferenceUrlField.GetFieldValue(text);
						spfieldUrlValue = fieldValue as SPFieldUrlValue;
					}
				}
				return spfieldUrlValue;
			}
		}

		// Token: 0x06017A78 RID: 96888 RVA: 0x008FD714 File Offset: 0x008FB914
		[Obsolete("Use SPMobileComputedField.CreateUrlwMenuLink instead.")]
		protected virtual MobileControl CreateUrlwMenuLabel()
		{
			MobileControl mobileControl = null;
			if (this.ReferenceUrlField != null && this.ReferenceUrlFieldValue != null)
			{
				string description = this.ReferenceUrlFieldValue.Description;
				int textLengthLimit = this.TextLengthLimit;
				this.LabelControl.Text = SPMobileUtility.GetEllipsisString(description, textLengthLimit);
				mobileControl = this.LabelControl;
			}
			return mobileControl;
		}

		// Token: 0x0400F290 RID: 62096
		private List<string> m_linkFileFieldNames = new List<string> { "LinkFilename", "LinkFilenameNoMenu", "NameOrTitle" };

		// Token: 0x0400F291 RID: 62097
		private List<string> m_folderFieldNames = new List<string> { "LinkDiscussionTitle", "PersonViewMinimal", "BodyAndMore" };
	}
}
