using System.Collections.Generic;
using System.Collections.Specialized;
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
public sealed class SPMobileMultiChoiceField : SPMobileChoiceField
{
	public SPFieldMultiChoice MultiChoiceField => Field as SPFieldMultiChoice;

	protected override StringCollection ChoiceOptionTexts
	{
		get
		{
			if (MultiChoiceField == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "FieldNotFound", base.FieldName));
			}
			return MultiChoiceField.Choices;
		}
	}

	public override int OptionCount
	{
		get
		{
			SPFieldMultiChoice multiChoiceField = MultiChoiceField;
			if (multiChoiceField != null && multiChoiceField.Choices != null)
			{
				return multiChoiceField.Choices.Count;
			}
			return base.OptionCount;
		}
	}

	public override bool SPReadOnly
	{
		get
		{
			if (PageType == PAGETYPE.PAGE_EDITFORM && base.SelectedFillInTextIndex > 0)
			{
				if (base.OptionNumberLimit > 0)
				{
					return OptionCount >= base.OptionNumberLimit;
				}
				return false;
			}
			return base.SPReadOnly;
		}
	}

	public override object Value
	{
		get
		{
			List<string> list = new List<string>();
			foreach (ListItem item in SelectionListControl.Items)
			{
				if (item.Selected)
				{
					list.Add(item.Value);
				}
			}
			if (list != null && list.Count > 0)
			{
				string text = ";#";
				{
					foreach (string item2 in list)
					{
						text = text + item2 + ";#";
					}
					return text;
				}
			}
			return null;
		}
	}

	protected override Control CreateChoiceControl()
	{
		StringCollection choiceOptionTexts = ChoiceOptionTexts;
		if (choiceOptionTexts == null)
		{
			return null;
		}
		base.SelectType = ListSelectType.CheckBox;
		SelectionListControl.Items.Clear();
		for (int i = 0; i < choiceOptionTexts.Count && (base.OptionNumberLimit <= 0 || i < base.OptionNumberLimit); i++)
		{
			string text = choiceOptionTexts[i];
			string ellipsisString = SPMobileUtility.GetEllipsisString(text, base.OptionTextLengthLimit);
			ListItem listItem = new ListItem(SPHttpUtility.HtmlEncode(ellipsisString), text);
			if (!Page.IsPostBack && base.SelectedElements.Contains(text))
			{
				listItem.Selected = true;
			}
			SelectionListControl.Items.Add(listItem);
		}
		SetFillInTextToChoiceField();
		return SelectionListControl;
	}
}
