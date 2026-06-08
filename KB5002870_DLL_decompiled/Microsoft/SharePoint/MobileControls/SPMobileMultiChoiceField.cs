using System;
using System.Collections.Generic;
using System.Collections.Specialized;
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
public sealed class SPMobileMultiChoiceField : SPMobileChoiceField
{
	public SPFieldMultiChoice MultiChoiceField => Field as SPFieldMultiChoice;

	protected override StringCollection ChoiceOptionTexts
	{
		get
		{
			if (MultiChoiceField == null)
			{
				throw new SPException(SPResource.GetString("FieldNotFound", base.FieldName));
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

	public override bool ReadOnly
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
			return base.ReadOnly;
		}
	}

	public override object Value
	{
		get
		{
			List<string> list = new List<string>();
			foreach (MobileListItem item in SelectionListControl.Items)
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

	protected override MobileControl CreateChoiceControl()
	{
		StringCollection choiceOptionTexts = ChoiceOptionTexts;
		if (choiceOptionTexts == null)
		{
			return null;
		}
		SelectionListControl.Items.Clear();
		SelectionListControl.SelectType = ListSelectType.MultiSelectListBox;
		for (int i = 0; i < choiceOptionTexts.Count && (base.OptionNumberLimit <= 0 || i < base.OptionNumberLimit); i++)
		{
			string text = choiceOptionTexts[i];
			string ellipsisString = SPMobileUtility.GetEllipsisString(text, base.OptionTextLengthLimit);
			MobileListItem mobileListItem = new MobileListItem(ellipsisString, text);
			if (!Page.IsPostBack && base.SelectedElements.Contains(text))
			{
				mobileListItem.Selected = true;
			}
			SelectionListControl.Items.Add(mobileListItem);
		}
		SetFillInTextToChoiceField();
		return SelectionListControl;
	}
}
