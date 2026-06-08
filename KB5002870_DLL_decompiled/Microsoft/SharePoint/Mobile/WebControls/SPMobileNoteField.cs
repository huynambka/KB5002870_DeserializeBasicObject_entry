using System;
using System.Security.Permissions;
using System.Text.RegularExpressions;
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
public sealed class SPMobileNoteField : SPMobileBaseTextField
{
	private string m_PlainText = string.Empty;

	private SPMobileNoteFieldValidator m_FieldValidator;

	private SPMobileTextView m_TextViewControl;

	private int m_Rows = -1;

	private SPMobileMultiTextBox m_MultiTextBoxControl;

	internal string FormTextLengthLimitKey => "mobile_multilinetextfieldtextlimit";

	public int FormTextLengthLimit => SPMobileUtility.GetMobileConfigValueAsInt(Web, FormTextLengthLimitKey);

	public SPFieldMultiLineText MultiLineTextField => Field as SPFieldMultiLineText;

	private bool AppendOnly
	{
		get
		{
			if (MultiLineTextField == null)
			{
				return false;
			}
			return MultiLineTextField.AppendOnly;
		}
	}

	public override object Value
	{
		get
		{
			if (PageType == PAGETYPE.PAGE_NEWFORM && RichText)
			{
				string text = "<div>";
				string text2 = "</div>";
				if (!string.IsNullOrEmpty(Text))
				{
					string[] separator = new string[1] { NewLineString };
					StringSplitOptions options = StringSplitOptions.None;
					string[] array = Text.Split(separator, options);
					string text3 = string.Empty;
					for (int i = 0; i < array.Length; i++)
					{
						string text4 = SPEncode.HtmlEncode(array[i]);
						if (string.IsNullOrEmpty(text4))
						{
							string text5 = "&#160;";
							text4 = text5;
						}
						text3 = text3 + text + text4 + text2;
						if (i < array.Length - 1)
						{
							text3 += NewLineString;
						}
					}
					return text3;
				}
			}
			return base.Value;
		}
	}

	public override string Text
	{
		get
		{
			return MultiTextBoxControl.Text;
		}
		set
		{
			MultiTextBoxControl.Text = value;
		}
	}

	public bool RichText
	{
		get
		{
			if (MultiLineTextField == null)
			{
				return false;
			}
			return MultiLineTextField.RichText;
		}
	}

	internal Regex LeadingNewLinesRegx => new Regex("^(" + NewLineString + ")+");

	internal Regex TrailingNewLinesRegx => new Regex("(" + NewLineString + ")+$");

	internal Regex MultiNewLinesRegx => new Regex("(\\s*" + NewLineString + "+){2,100}");

	public string PlainText
	{
		get
		{
			if (string.IsNullOrEmpty(m_PlainText) && Field != null)
			{
				string fieldValueAsText = Field.GetFieldValueAsText(ItemFieldValue);
				if (AppendOnly && !IsView)
				{
					SPListItemVersionCollection versions = ListItem.Versions;
					if (versions != null)
					{
						foreach (SPListItemVersion item in versions)
						{
							fieldValueAsText = Field.GetFieldValueAsText(item[InternalName]);
							if (!string.IsNullOrEmpty(fieldValueAsText))
							{
								break;
							}
						}
					}
				}
				m_PlainText = StripSPHelpLinkTag(fieldValueAsText);
				m_PlainText = RemoveConsecutiveNewlines(m_PlainText);
			}
			return m_PlainText;
		}
	}

	internal string NewLineString => "\r\n";

	internal char AsciiSpaceValue
	{
		get
		{
			int value = 160;
			return Convert.ToChar(value);
		}
	}

	internal string UnicodeZeroWidthSpace => "\u200b";

	internal string EmptyLineString => AsciiSpaceValue + NewLineString;

	protected override bool IsEllipsisRenderingText
	{
		get
		{
			if (Field != null)
			{
				int num = 0;
				string fieldValueAsText = Field.GetFieldValueAsText(ItemFieldValue);
				if (!string.IsNullOrEmpty(fieldValueAsText))
				{
					if (IsView)
					{
						num = TextLengthLimit;
						if (fieldValueAsText.Contains(NewLineString))
						{
							return true;
						}
					}
					else if (PageType == PAGETYPE.PAGE_DISPLAYFORM || PageType == PAGETYPE.PAGE_EDITFORM)
					{
						num = FormTextLengthLimit;
					}
					if (num > 0)
					{
						return fieldValueAsText.Length > num;
					}
					return false;
				}
			}
			return false;
		}
	}

	public override bool SPReadOnly
	{
		get
		{
			bool result = true;
			if (!IsEllipsisRenderingText)
			{
				switch (PageType)
				{
				case PAGETYPE.PAGE_EDITFORM:
					result = false;
					break;
				case PAGETYPE.PAGE_NEWFORM:
					result = false;
					break;
				}
			}
			return result;
		}
	}

	internal string EllipsisPlainText
	{
		get
		{
			int length = (IsView ? TextLengthLimit : FormTextLengthLimit);
			if (string.IsNullOrEmpty(PlainText))
			{
				return string.Empty;
			}
			return SPMobileUtility.GetEllipsisString(PlainText, length);
		}
	}

	protected override string ValidationControlId => MultiTextBoxControl.ID;

	protected override SPMobileFieldValidator FieldValidatorControl
	{
		get
		{
			if (m_FieldValidator == null && !SPReadOnly)
			{
				m_FieldValidator = new SPMobileNoteFieldValidator();
				m_FieldValidator.FieldControl = this;
				m_FieldValidator.ControlToValidate = ValidationControlId;
				m_FieldValidator.CssClass = "mb-form-field-validate";
				m_FieldValidator.Attributes.Add("style", "font-size:12px; color:red;");
				m_FieldValidator.Display = ValidatorDisplay.Dynamic;
			}
			return m_FieldValidator;
		}
	}

	internal Literal TextViewControl
	{
		get
		{
			if (m_TextViewControl == null)
			{
				m_TextViewControl = new SPMobileTextView();
				m_TextViewControl.Direction = (SPMobileTextDirection)SPMobileUtility.GetFieldDirection(List, Field);
			}
			return m_TextViewControl;
		}
	}

	public int Rows
	{
		get
		{
			if (m_Rows == -1)
			{
				m_Rows = 4;
			}
			return m_Rows;
		}
		set
		{
			m_Rows = value;
		}
	}

	internal SPMobileMultiTextBox MultiTextBoxControl
	{
		get
		{
			if (Field != null && m_MultiTextBoxControl == null)
			{
				m_MultiTextBoxControl = new SPMobileMultiTextBox();
				m_MultiTextBoxControl.Rows = Rows;
				m_MultiTextBoxControl.ID = Field.InternalName + "_MultiTextBox";
			}
			return m_MultiTextBoxControl;
		}
	}

	internal string StripSPHelpLinkTag(string source)
	{
		if (string.IsNullOrEmpty(source))
		{
			return string.Empty;
		}
		StringComparison comparisonType = StringComparison.Ordinal;
		string value = "sphelplink(";
		int num = source.IndexOf(value, comparisonType);
		if (num != -1)
		{
			int num2 = source.IndexOf(",", num, comparisonType) + 1;
			int num3 = source.IndexOf(")", num2, comparisonType);
			string text = source.Substring(0, num);
			string source2 = source.Substring(num3 + 1);
			string text2 = source.Substring(num2, num3 - num2);
			text2 = text2.TrimStart(' ');
			return text + text2 + StripSPHelpLinkTag(source2);
		}
		return source;
	}

	internal string RemoveZeroWidthSpace(string source)
	{
		string text = source;
		if (!string.IsNullOrEmpty(text))
		{
			text = Regex.Replace(text, UnicodeZeroWidthSpace, string.Empty);
		}
		return text;
	}

	internal string RemoveConsecutiveNewlines(string source)
	{
		string text = source;
		if (text.StartsWith(NewLineString, StringComparison.Ordinal))
		{
			text = LeadingNewLinesRegx.Replace(source, string.Empty);
		}
		if (text.EndsWith(NewLineString, StringComparison.Ordinal))
		{
			text = TrailingNewLinesRegx.Replace(text, string.Empty);
		}
		return MultiNewLinesRegx.Replace(text, NewLineString + EmptyLineString);
	}

	protected override Control CreateControlForNew()
	{
		Control result = null;
		if (Field != null)
		{
			string fieldValueAsText = Field.GetFieldValueAsText(ItemFieldValue);
			if (!Page.IsPostBack)
			{
				MultiTextBoxControl.Text = fieldValueAsText;
			}
			return MultiTextBoxControl;
		}
		return result;
	}

	protected override Control CreateControlForEdit()
	{
		if (!SPReadOnly && Field != null)
		{
			string fieldValueAsText = Field.GetFieldValueAsText(ItemFieldValue);
			MultiTextBoxControl.Text = fieldValueAsText;
			return MultiTextBoxControl;
		}
		return CreateControlForDisplay();
	}

	protected override Control CreateControlForView()
	{
		string source = string.Empty;
		if (RichText)
		{
			if (ItemFieldValue != null)
			{
				string html = ItemFieldValue.ToString();
				source = SPMobileUtility.ConvertSimpleHtmlToMobileText(html);
			}
		}
		else
		{
			source = (NeedEllipsisRendering ? EllipsisPlainText : PlainText);
			source = SPEncode.HtmlEncode(source);
		}
		source = RemoveConsecutiveNewlines(source);
		source = RemoveZeroWidthSpace(source);
		TextViewControl.Text = source.Replace("\n", "<br>");
		return TextViewControl;
	}

	protected override Control CreateControlForSimpleView()
	{
		string plainText = PlainText;
		if (string.IsNullOrEmpty(plainText))
		{
			return base.CreateControlForSimpleView();
		}
		plainText = plainText.Replace(NewLineString, " ");
		if (NeedEllipsisRendering)
		{
			plainText = GetEllipsisString(plainText);
		}
		string dispFormUrl = SPMobileUtility.GetDispFormUrl(View, Item, SharePointContext);
		LinkControl.Text = plainText;
		LinkControl.NavigateUrl = dispFormUrl;
		return LinkControl;
	}
}
