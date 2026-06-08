using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileComputedField : SPMobileBaseTextField
{
	private List<string> m_linkFileFieldNames = new List<string> { "LinkFilename", "LinkFilenameNoMenu", "NameOrTitle" };

	private List<string> m_folderFieldNames = new List<string> { "LinkDiscussionTitle", "PersonViewMinimal", "BodyAndMore" };

	public override bool ReadOnly => true;

	protected virtual SPFieldComputed ComputedField => Field as SPFieldComputed;

	protected override string TextLengthLimitKey => "mobile_singlelinetextfieldtextlimit";

	internal override bool IsViewFilterField => SPMobileUtility.IsSupportedComputedField(Field);

	[Obsolete("This property is not used within SPMobileComputedField anymore.")]
	protected virtual SPFieldUrl ReferenceUrlField
	{
		get
		{
			if (Field == null || Field.FieldReferences == null)
			{
				return null;
			}
			string text = "URL";
			IList fieldReferences = Field.FieldReferences;
			if (fieldReferences == null || !fieldReferences.Contains(text))
			{
				return null;
			}
			return ListItem.Fields.GetFieldByInternalName(text) as SPFieldUrl;
		}
	}

	[Obsolete("This property is not used within SPMobileComputedField anymore.")]
	protected virtual SPFieldUrlValue ReferenceUrlFieldValue
	{
		get
		{
			SPFieldUrlValue result = null;
			if (ReferenceUrlField != null)
			{
				string internalName = ReferenceUrlField.InternalName;
				string value = ListItem.GetValue(internalName, bThrowException: false) as string;
				if (!string.IsNullOrEmpty(value))
				{
					object fieldValue = ReferenceUrlField.GetFieldValue(value);
					result = fieldValue as SPFieldUrlValue;
				}
			}
			return result;
		}
	}

	protected Link CreateUrlwMenuLink(int textLimit)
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

	protected override MobileControl CreateControlForSimpleView()
	{
		Link targetLink = null;
		if (InternalName.Equals("URLwMenu"))
		{
			targetLink = CreateUrlwMenuLink(0);
		}
		else if (InternalName.Equals("LinkFilename") || InternalName.Equals("LinkFilenameNoMenu") || InternalName.Equals("NameOrTitle"))
		{
			targetLink = base.FileItemNavigation ?? base.FolderItemNavigation;
		}
		if (targetLink == null)
		{
			return base.CreateControlForSimpleView();
		}
		if (NeedEllipsisRendering)
		{
			SPMobileUtility.ApplyEllipsisRenderingOnText(ref targetLink, TextLengthLimit);
		}
		if (!string.IsNullOrEmpty(targetLink.NavigateUrl))
		{
			targetLink.NavigateUrl = SPMobileUtility.TryAppendFilterQueryStringsFromCurrentUrl(targetLink.NavigateUrl);
		}
		return targetLink;
	}

	protected override MobileControl CreateControlAsLink()
	{
		if (ComputedField.InternalName.Equals("URLwMenu"))
		{
			return CreateUrlwMenuLink(TextLengthLimit);
		}
		Link targetLink = base.FileItemNavigation;
		if (targetLink == null)
		{
			targetLink = base.FolderItemNavigation;
		}
		if (targetLink != null)
		{
			SPMobileUtility.ApplyEllipsisRenderingOnText(ref targetLink, TextLengthLimit);
			return targetLink;
		}
		return base.CreateControlAsLink();
	}

	[Obsolete("Use SPMobileUtility.CreateFolderNavigation instead.")]
	protected virtual MobileControl CreateFolderNavigation()
	{
		MobileControl result = null;
		string text = Convert.ToString(ListItem["FileLeafRef"], CultureInfo.InvariantCulture);
		SPFolder sPFolder = null;
		SPFolder currentFolder = MobileContext.CurrentFolder;
		if (currentFolder != null && currentFolder.SubFolders != null && currentFolder.SubFolders.Count > 0)
		{
			foreach (SPFolder subFolder in currentFolder.SubFolders)
			{
				if (subFolder.Name == text)
				{
					sPFolder = subFolder;
					break;
				}
			}
		}
		if (sPFolder != null)
		{
			if (NeedEllipsisRendering)
			{
				text = GetEllipsisString(text);
			}
			LinkControl.Text = text;
			LinkControl.NavigateUrl = SPMobileUtility.GetViewUrl(List, View, sPFolder);
			result = LinkControl;
		}
		return result;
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

	[Obsolete("Use SPMobileComputedField.CreateUrlwMenuLink instead.")]
	protected virtual MobileControl CreateUrlwMenuLabel()
	{
		MobileControl result = null;
		if (ReferenceUrlField != null && ReferenceUrlFieldValue != null)
		{
			string description = ReferenceUrlFieldValue.Description;
			int textLengthLimit = TextLengthLimit;
			LabelControl.Text = SPMobileUtility.GetEllipsisString(description, textLengthLimit);
			result = LabelControl;
		}
		return result;
	}
}
