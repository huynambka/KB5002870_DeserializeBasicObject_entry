using System;
using System.Collections.Generic;
using System.Collections.Specialized;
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
public class SPMobileChoiceField : SPMobileBaseChoiceField
{
	private int m_selectedFillInTextIndex = -1;

	protected override string OptionNumberLimitKey => "mobile_choicefieldoptionnumberlimit";

	protected override string OptionTextLengthLimitKey => "mobile_choicefieldoptiontextlimit";

	protected override string DisplaySelectionNumberLimitKey => "mobile_multichoice_displaylimitforselectedchoices";

	public virtual SPFieldChoice ChoiceField => Field as SPFieldChoice;

	protected virtual StringCollection ChoiceOptionTexts
	{
		get
		{
			if (ChoiceField == null)
			{
				throw new SPException(SPResource.GetString("FieldNotFound", base.FieldName));
			}
			return ChoiceField.Choices;
		}
	}

	public virtual int OptionCount => ChoiceOptionTexts.Count;

	public override bool ReadOnly
	{
		get
		{
			if (PageType == PAGETYPE.PAGE_EDITFORM)
			{
				if (base.OptionNumberLimit > 0)
				{
					return OptionCount > base.OptionNumberLimit;
				}
				return false;
			}
			return false;
		}
	}

	protected override bool NeedEllipsisRendering
	{
		get
		{
			if (EllipsisEnabled)
			{
				return IsEllipsisRenderingPageType;
			}
			return false;
		}
	}

	internal bool FillInChoice
	{
		get
		{
			if (!(Field is SPFieldMultiChoice sPFieldMultiChoice))
			{
				return false;
			}
			return sPFieldMultiChoice.FillInChoice;
		}
	}

	internal List<string> SelectedElements
	{
		get
		{
			string fieldValue = Convert.ToString(ItemFieldValue, CultureInfo.InvariantCulture);
			SPFieldMultiChoiceValue sPFieldMultiChoiceValue = new SPFieldMultiChoiceValue(fieldValue);
			List<string> list = new List<string>(sPFieldMultiChoiceValue.Count);
			for (int i = 0; i < sPFieldMultiChoiceValue.Count; i++)
			{
				list.Add(sPFieldMultiChoiceValue[i]);
			}
			return list;
		}
	}

	internal int SelectedFillInTextIndex
	{
		get
		{
			if (FillInChoice && m_selectedFillInTextIndex == -1)
			{
				StringCollection choiceOptionTexts = ChoiceOptionTexts;
				if (choiceOptionTexts == null)
				{
					return -1;
				}
				for (int i = 0; i < SelectedElements.Count; i++)
				{
					if (!choiceOptionTexts.Contains(SelectedElements[i]))
					{
						m_selectedFillInTextIndex = i;
						break;
					}
				}
			}
			return m_selectedFillInTextIndex;
		}
	}

	[Obsolete("Do not use this property since it is deprecated.")]
	protected virtual string WarningMessage
	{
		get
		{
			if (base.OptionNumberLimit > 0 && OptionCount > base.OptionNumberLimit)
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string format = SPResource.GetString("WarningMessageChoiceLimit");
				string text = Convert.ToString(base.OptionNumberLimit, invariantCulture);
				return string.Format(invariantCulture, format, new object[1] { text });
			}
			return string.Empty;
		}
	}

	protected override MobileControl CreateControlForNew()
	{
		if (ReadOnly)
		{
			return CreateControlForDisplay();
		}
		return CreateChoiceControl();
	}

	protected override MobileControl CreateControlForDisplay()
	{
		if (Item != null && Field != null)
		{
			int textLimit = base.OptionTextLengthLimit;
			int limit = base.DisplaySelectionNumberLimit;
			if (!NeedEllipsisRendering)
			{
				textLimit = (limit = 0);
			}
			string fieldValueAsText = Field.GetFieldValueAsText(ItemFieldValue);
			string str = SPMobileChoiceParser.Parse(fieldValueAsText, textLimit);
			LabelControl.Text = SPMobileChoiceParser.ToDisplayText(str, limit);
		}
		return LabelControl;
	}

	protected override MobileControl CreateControlForView()
	{
		if (Item != null && Field != null)
		{
			string str = Convert.ToString(ItemFieldValue, CultureInfo.InvariantCulture);
			string str2 = SPMobileChoiceParser.Parse(str, 0);
			int limit = 0;
			if (NeedEllipsisRendering)
			{
				limit = TextLengthLimit;
			}
			LabelControl.Text = SPMobileChoiceParser.ToViewText(str2, limit);
		}
		return LabelControl;
	}

	protected virtual MobileControl CreateChoiceControl()
	{
		StringCollection choiceOptionTexts = ChoiceOptionTexts;
		if (choiceOptionTexts == null)
		{
			return null;
		}
		SelectionListControl.Items.Clear();
		string fieldValueAsText = Field.GetFieldValueAsText(ItemFieldValue);
		if (string.IsNullOrEmpty(fieldValueAsText))
		{
			SelectionListControl.Items.Add(new MobileListItem(string.Empty, string.Empty));
		}
		for (int i = 0; i < choiceOptionTexts.Count && (base.OptionNumberLimit <= 0 || i < base.OptionNumberLimit); i++)
		{
			string text = choiceOptionTexts[i];
			string ellipsisString = SPMobileUtility.GetEllipsisString(text, base.OptionTextLengthLimit);
			MobileListItem mobileListItem = new MobileListItem(ellipsisString, text);
			if (text.Equals(fieldValueAsText))
			{
				mobileListItem.Selected = true;
			}
			SelectionListControl.Items.Add(mobileListItem);
		}
		SetFillInTextToChoiceField();
		return SelectionListControl;
	}

	protected void SetFillInTextToChoiceField()
	{
		if (PageType == PAGETYPE.PAGE_EDITFORM && SelectedFillInTextIndex >= 0)
		{
			SPMobileUtility.InsertAsFirstListItem(SelectionListControl, SelectedElements[SelectedFillInTextIndex], SelectedElements[SelectedFillInTextIndex], base.OptionTextLengthLimit);
			int count = SelectionListControl.Items.Count;
			if (base.OptionNumberLimit > 0 && base.OptionNumberLimit < count)
			{
				SelectionListControl.Items.RemoveAt(count - 1);
			}
		}
	}
}
