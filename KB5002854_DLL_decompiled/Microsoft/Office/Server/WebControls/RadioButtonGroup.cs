using System;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.WebControls;

internal sealed class RadioButtonGroup
{
	private string groupName;

	public string GroupName => groupName;

	public RadioButtonGroup(string groupName)
	{
		if (groupName == null)
		{
			throw new ArgumentNullException("groupName");
		}
		this.groupName = groupName;
	}

	public RadioButton CreateButton()
	{
		RadioButton radioButton = new RadioButton();
		radioButton.GroupName = groupName;
		return radioButton;
	}

	public RadioButton CreateButton(LocStringId textId)
	{
		return CreateButton(htmlEncode: true, textId);
	}

	public RadioButton CreateButton(bool htmlEncode, LocStringId textId)
	{
		RadioButton radioButton = CreateButton();
		radioButton.Text = SPHttpUtility.NoEncode(WCUtil.Text(htmlEncode, textId));
		return radioButton;
	}

	public RadioButton CreateButtonWithId(string id)
	{
		RadioButton radioButton = CreateButton();
		radioButton.ID = id;
		return radioButton;
	}

	public static Label CreateLabel(RadioButton associated, LocStringId textId)
	{
		return CreateLabel(associated, htmlEncode: true, textId, null);
	}

	public static Label CreateLabel(RadioButton associated, bool htmlEncode, LocStringId textId)
	{
		return CreateLabel(associated, htmlEncode, textId, null);
	}

	public static Label CreateLabel(RadioButton associated, bool htmlEncode, LocStringId textId, params object[] formatArgs)
	{
		Label label = new Label();
		label.AssociatedControlID = associated.ID;
		label.Text = SPHttpUtility.NoEncode(WCUtil.Text(htmlEncode, textId, formatArgs));
		return label;
	}
}
