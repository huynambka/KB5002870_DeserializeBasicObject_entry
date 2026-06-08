using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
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

	protected override Control CreateControlForEdit()
	{
		if (!IsFolderItem())
		{
			return base.CreateControlForEdit();
		}
		Control result = null;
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
		if (!SPReadOnly)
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

	protected override Control CreateControlAsLink()
	{
		if (!IsFolderItem() && !IsFileItem())
		{
			LiteralText literalText = new LiteralText();
			literalText.BreakAfter = true;
			return literalText;
		}
		SPMobileStripLink sPMobileStripLink = base.FileItemNavigation;
		if (sPMobileStripLink == null)
		{
			sPMobileStripLink = base.FolderItemNavigation;
		}
		if (sPMobileStripLink != null)
		{
			SPMobileUtility.GetEllipsisString(sPMobileStripLink.Text, TextLengthLimit);
			return sPMobileStripLink;
		}
		return base.CreateControlAsLink();
	}

	protected override bool NeedLinkRendering()
	{
		return true;
	}

	protected override Control CreateControlForSimpleView()
	{
		HyperLink hyperLink = base.FileItemNavigation ?? base.FolderItemNavigation;
		if (NeedEllipsisRendering && string.IsNullOrEmpty(hyperLink.Text))
		{
			SPMobileUtility.GetEllipsisString(hyperLink.Text, TextLengthLimit);
		}
		hyperLink.ID = "Field_Name_" + UniqueID.ToString(CultureInfo.InvariantCulture);
		return hyperLink;
	}
}
