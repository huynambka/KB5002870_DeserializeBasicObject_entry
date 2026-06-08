using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileComputedField : SPMobileBaseTextField
{
	private List<string> m_linkFileFieldNames = new List<string> { "LinkFilename", "LinkFilenameNoMenu", "NameOrTitle" };

	private List<string> m_folderFieldNames = new List<string> { "LinkDiscussionTitle", "PersonViewMinimal", "BodyAndMore" };

	public override bool SPReadOnly => true;

	protected virtual SPFieldComputed ComputedField => Field as SPFieldComputed;

	protected override string TextLengthLimitKey => "mobile_singlelinetextfieldtextlimit";

	internal override bool IsViewFilterField => SPMobileUtility.IsSupportedComputedField(Field);

	protected SPMobileStripLink CreateUrlwMenuLink(int textLimit)
	{
		string fieldValueAsText = ComputedField.GetFieldValueAsText(ItemFieldValue);
		if (string.IsNullOrEmpty(fieldValueAsText))
		{
			return null;
		}
		SPFieldUrlValue sPFieldUrlValue = new SPFieldUrlValue(fieldValueAsText);
		LinkControl.Text = SPMobileUtility.GetEllipsisString(sPFieldUrlValue.Description, textLimit);
		string url = SPMobileUtility.EncodePathAndQueryStrings(sPFieldUrlValue.Url);
		LinkControl.NavigateUrl = SPMobileUtility.TryAppendMobileQueryString(url, redirectToMobilePage: true);
		return LinkControl;
	}

	protected override Control CreateControlForSimpleView()
	{
		HyperLink hyperLink = null;
		if (InternalName.Equals("URLwMenu"))
		{
			hyperLink = CreateUrlwMenuLink(0);
		}
		else if (InternalName.Equals("LinkFilename") || InternalName.Equals("LinkFilenameNoMenu") || InternalName.Equals("NameOrTitle"))
		{
			hyperLink = base.FileItemNavigation;
		}
		if (hyperLink == null)
		{
			return base.CreateControlForSimpleView();
		}
		if (NeedEllipsisRendering && !string.IsNullOrEmpty(hyperLink.Text))
		{
			SPMobileUtility.GetEllipsisString(hyperLink.Text, TextLengthLimit);
		}
		hyperLink.ID = "Field_Name_" + InternalName + UniqueID.ToString(CultureInfo.InvariantCulture);
		return hyperLink;
	}

	protected override Control CreateControlAsLink()
	{
		if (ComputedField.InternalName.Equals("URLwMenu"))
		{
			return CreateUrlwMenuLink(TextLengthLimit);
		}
		SPMobileStripLink sPMobileStripLink = base.FileItemNavigation;
		if (sPMobileStripLink == null)
		{
			sPMobileStripLink = base.FolderItemNavigation;
		}
		if (sPMobileStripLink != null && string.IsNullOrEmpty(sPMobileStripLink.Text))
		{
			SPMobileUtility.GetEllipsisString(sPMobileStripLink.Text, TextLengthLimit);
			return sPMobileStripLink;
		}
		return base.CreateControlAsLink();
	}

	protected override bool NeedLinkRendering()
	{
		if (IsFileItem())
		{
			return m_linkFileFieldNames.Contains(InternalName);
		}
		if (IsFolderItem())
		{
			return !IsNonLinkFolderItem(Field);
		}
		return InternalName.Equals("URLwMenu");
	}

	protected virtual bool IsNonLinkFolderItem(SPField field)
	{
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		return m_folderFieldNames.Contains(field.InternalName);
	}
}
