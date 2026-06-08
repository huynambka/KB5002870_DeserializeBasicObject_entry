using System;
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
public sealed class SPMobileFileField : SPMobileBaseFieldControl
{
	private SPMobileTextBox m_TextBoxControl;

	protected override string TextLengthLimitKey => "mobile_filefieldtextlimit";

	public SPFieldFile FileField => Field as SPFieldFile;

	public string Text
	{
		get
		{
			return TextBoxControl.Text;
		}
		set
		{
			TextBoxControl.Text = value;
		}
	}

	public override object Value
	{
		get
		{
			if (!IsFolderItem())
			{
				return base.Value;
			}
			return Text;
		}
	}

	internal SPMobileTextBox TextBoxControl
	{
		get
		{
			if (m_TextBoxControl == null)
			{
				m_TextBoxControl = new SPMobileTextBox();
				m_TextBoxControl.ID = Field.InternalName + "_TextBox";
				m_TextBoxControl.MaxLength = SPGlobal.iMaxLengthOfFileNameNoSuffix;
			}
			return m_TextBoxControl;
		}
	}

	protected override MobileControl CreateControlForEdit()
	{
		if (!IsFolderItem())
		{
			return base.CreateControlForEdit();
		}
		MobileControl result = null;
		if (Item != null && Field != null)
		{
			if (NeedEllipsisRendering)
			{
				result = CreateControlForDisplay();
			}
			else
			{
				if (!Page.IsPostBack)
				{
					TextBoxControl.Text = Field.GetFieldValueForEdit(ItemFieldValue);
				}
				result = TextBoxControl;
			}
		}
		return result;
	}

	public override bool TrySaveFieldValue()
	{
		if (!ReadOnly)
		{
			ListItem[InternalName] = PostValue;
			if (IsFolderItem())
			{
				ListItem["Title"] = PostValue;
			}
			return true;
		}
		return false;
	}

	protected override MobileControl CreateControlAsLink()
	{
		if (!IsFolderItem() && !IsFileItem())
		{
			LiteralText literalText = new LiteralText();
			literalText.BreakAfter = true;
			return literalText;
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

	protected override bool NeedLinkRendering()
	{
		return true;
	}

	protected override MobileControl CreateControlForSimpleView()
	{
		Link targetLink = base.FileItemNavigation ?? base.FolderItemNavigation;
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
}
