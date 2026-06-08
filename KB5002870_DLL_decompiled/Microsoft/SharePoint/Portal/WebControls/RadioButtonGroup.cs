using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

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
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return CreateButton(htmlEncode: true, textId);
	}

	public RadioButton CreateButton(bool htmlEncode, LocStringId textId)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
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
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return CreateLabel(associated, htmlEncode: true, textId, null);
	}

	public static Label CreateLabel(RadioButton associated, bool htmlEncode, LocStringId textId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return CreateLabel(associated, htmlEncode, textId, null);
	}

	public static Label CreateLabel(RadioButton associated, bool htmlEncode, LocStringId textId, params object[] formatArgs)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Label label = new Label();
		label.AssociatedControlID = associated.ID;
		label.Text = SPHttpUtility.NoEncode(WCUtil.Text(htmlEncode, textId, formatArgs));
		return label;
	}
}
