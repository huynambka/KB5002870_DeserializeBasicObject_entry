using System;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002556 RID: 9558
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileNoteField : SPMobileBaseTextField
	{
		// Token: 0x1700705B RID: 28763
		// (get) Token: 0x0601771D RID: 96029 RVA: 0x008F0475 File Offset: 0x008EE675
		internal string FormTextLengthLimitKey
		{
			get
			{
				return "mobile_multilinetextfieldtextlimit";
			}
		}

		// Token: 0x1700705C RID: 28764
		// (get) Token: 0x0601771E RID: 96030 RVA: 0x008F047C File Offset: 0x008EE67C
		public int FormTextLengthLimit
		{
			get
			{
				return SPMobileUtility.GetMobileConfigValueAsInt(this.Web, this.FormTextLengthLimitKey);
			}
		}

		// Token: 0x1700705D RID: 28765
		// (get) Token: 0x0601771F RID: 96031 RVA: 0x008F048F File Offset: 0x008EE68F
		public SPFieldMultiLineText MultiLineTextField
		{
			get
			{
				return this.Field as SPFieldMultiLineText;
			}
		}

		// Token: 0x1700705E RID: 28766
		// (get) Token: 0x06017720 RID: 96032 RVA: 0x008F049C File Offset: 0x008EE69C
		private bool AppendOnly
		{
			get
			{
				return this.MultiLineTextField != null && this.MultiLineTextField.AppendOnly;
			}
		}

		// Token: 0x1700705F RID: 28767
		// (get) Token: 0x06017721 RID: 96033 RVA: 0x008F04B4 File Offset: 0x008EE6B4
		public override object Value
		{
			get
			{
				bool flag = this.PageType == PAGETYPE.PAGE_NEWFORM;
				if (flag && this.RichText)
				{
					string text = "<div>";
					string text2 = "</div>";
					if (!string.IsNullOrEmpty(this.Text))
					{
						string[] array = new string[] { this.NewLineString };
						StringSplitOptions stringSplitOptions = StringSplitOptions.None;
						string[] array2 = this.Text.Split(array, stringSplitOptions);
						string text3 = string.Empty;
						for (int i = 0; i < array2.Length; i++)
						{
							string text4 = SPEncode.HtmlEncode(array2[i]);
							if (string.IsNullOrEmpty(text4))
							{
								string text5 = "&#160;";
								text4 = text5;
							}
							text3 = text3 + text + text4 + text2;
							if (i < array2.Length - 1)
							{
								text3 += this.NewLineString;
							}
						}
						return text3;
					}
				}
				return base.Value;
			}
		}

		// Token: 0x17007060 RID: 28768
		// (get) Token: 0x06017722 RID: 96034 RVA: 0x008F0589 File Offset: 0x008EE789
		// (set) Token: 0x06017723 RID: 96035 RVA: 0x008F0596 File Offset: 0x008EE796
		public override string Text
		{
			get
			{
				return this.MultiTextBoxControl.Text;
			}
			set
			{
				this.MultiTextBoxControl.Text = value;
			}
		}

		// Token: 0x17007061 RID: 28769
		// (get) Token: 0x06017724 RID: 96036 RVA: 0x008F05A4 File Offset: 0x008EE7A4
		public bool RichText
		{
			get
			{
				return this.MultiLineTextField != null && this.MultiLineTextField.RichText;
			}
		}

		// Token: 0x06017725 RID: 96037 RVA: 0x008F05BC File Offset: 0x008EE7BC
		internal string StripSPHelpLinkTag(string source)
		{
			if (string.IsNullOrEmpty(source))
			{
				return string.Empty;
			}
			StringComparison stringComparison = StringComparison.Ordinal;
			string text = "sphelplink(";
			int num = source.IndexOf(text, stringComparison);
			if (num != -1)
			{
				int num2 = source.IndexOf(",", num, stringComparison) + 1;
				int num3 = source.IndexOf(")", num2, stringComparison);
				string text2 = source.Substring(0, num);
				string text3 = source.Substring(num3 + 1);
				string text4 = source.Substring(num2, num3 - num2);
				text4 = text4.TrimStart(new char[] { ' ' });
				return text2 + text4 + this.StripSPHelpLinkTag(text3);
			}
			return source;
		}

		// Token: 0x06017726 RID: 96038 RVA: 0x008F065C File Offset: 0x008EE85C
		internal string RemoveZeroWidthSpace(string source)
		{
			string text = source;
			if (!string.IsNullOrEmpty(text))
			{
				text = Regex.Replace(text, this.UnicodeZeroWidthSpace, string.Empty);
			}
			return text;
		}

		// Token: 0x06017727 RID: 96039 RVA: 0x008F0688 File Offset: 0x008EE888
		internal string RemoveConsecutiveNewlines(string source)
		{
			string text = source;
			if (text.StartsWith(this.NewLineString, StringComparison.Ordinal))
			{
				text = this.LeadingNewLinesRegx.Replace(source, string.Empty);
			}
			if (text.EndsWith(this.NewLineString, StringComparison.Ordinal))
			{
				text = this.TrailingNewLinesRegx.Replace(text, string.Empty);
			}
			return this.MultiNewLinesRegx.Replace(text, this.NewLineString + this.EmptyLineString);
		}

		// Token: 0x17007062 RID: 28770
		// (get) Token: 0x06017728 RID: 96040 RVA: 0x008F06F6 File Offset: 0x008EE8F6
		internal Regex LeadingNewLinesRegx
		{
			get
			{
				return new Regex("^(" + this.NewLineString + ")+");
			}
		}

		// Token: 0x17007063 RID: 28771
		// (get) Token: 0x06017729 RID: 96041 RVA: 0x008F0712 File Offset: 0x008EE912
		internal Regex TrailingNewLinesRegx
		{
			get
			{
				return new Regex("(" + this.NewLineString + ")+$");
			}
		}

		// Token: 0x17007064 RID: 28772
		// (get) Token: 0x0601772A RID: 96042 RVA: 0x008F072E File Offset: 0x008EE92E
		internal Regex MultiNewLinesRegx
		{
			get
			{
				return new Regex("(\\s*" + this.NewLineString + "+){2,100}");
			}
		}

		// Token: 0x17007065 RID: 28773
		// (get) Token: 0x0601772B RID: 96043 RVA: 0x008F074C File Offset: 0x008EE94C
		public string PlainText
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_PlainText) && this.Field != null)
				{
					string text = this.Field.GetFieldValueAsText(this.ItemFieldValue);
					if (this.AppendOnly && !this.IsView)
					{
						SPListItemVersionCollection versions = this.ListItem.Versions;
						if (versions != null)
						{
							foreach (object obj in versions)
							{
								SPListItemVersion splistItemVersion = (SPListItemVersion)obj;
								text = this.Field.GetFieldValueAsText(splistItemVersion[this.InternalName]);
								if (!string.IsNullOrEmpty(text))
								{
									break;
								}
							}
						}
					}
					this.m_PlainText = this.StripSPHelpLinkTag(text);
					this.m_PlainText = this.RemoveConsecutiveNewlines(this.m_PlainText);
				}
				return this.m_PlainText;
			}
		}

		// Token: 0x17007066 RID: 28774
		// (get) Token: 0x0601772C RID: 96044 RVA: 0x008F0830 File Offset: 0x008EEA30
		internal string NewLineString
		{
			get
			{
				return "\r\n";
			}
		}

		// Token: 0x17007067 RID: 28775
		// (get) Token: 0x0601772D RID: 96045 RVA: 0x008F0838 File Offset: 0x008EEA38
		internal char AsciiSpaceValue
		{
			get
			{
				int num = 160;
				return Convert.ToChar(num);
			}
		}

		// Token: 0x17007068 RID: 28776
		// (get) Token: 0x0601772E RID: 96046 RVA: 0x008F0851 File Offset: 0x008EEA51
		internal string UnicodeZeroWidthSpace
		{
			get
			{
				return "\u200b";
			}
		}

		// Token: 0x17007069 RID: 28777
		// (get) Token: 0x0601772F RID: 96047 RVA: 0x008F0858 File Offset: 0x008EEA58
		internal string EmptyLineString
		{
			get
			{
				return this.AsciiSpaceValue + this.NewLineString;
			}
		}

		// Token: 0x1700706A RID: 28778
		// (get) Token: 0x06017730 RID: 96048 RVA: 0x008F0870 File Offset: 0x008EEA70
		protected override bool IsEllipsisRenderingText
		{
			get
			{
				if (this.Field != null)
				{
					int num = 0;
					string fieldValueAsText = this.Field.GetFieldValueAsText(this.ItemFieldValue);
					if (!string.IsNullOrEmpty(fieldValueAsText))
					{
						if (this.IsView)
						{
							num = this.TextLengthLimit;
							if (fieldValueAsText.Contains(this.NewLineString))
							{
								return true;
							}
						}
						else if (this.PageType == PAGETYPE.PAGE_DISPLAYFORM || this.PageType == PAGETYPE.PAGE_EDITFORM)
						{
							num = this.FormTextLengthLimit;
						}
						return num > 0 && fieldValueAsText.Length > num;
					}
				}
				return false;
			}
		}

		// Token: 0x1700706B RID: 28779
		// (get) Token: 0x06017731 RID: 96049 RVA: 0x008F08EC File Offset: 0x008EEAEC
		public override bool SPReadOnly
		{
			get
			{
				bool flag = true;
				if (!this.IsEllipsisRenderingText)
				{
					switch (this.PageType)
					{
					case PAGETYPE.PAGE_EDITFORM:
						flag = false;
						break;
					case PAGETYPE.PAGE_NEWFORM:
						flag = false;
						break;
					}
				}
				return flag;
			}
		}

		// Token: 0x1700706C RID: 28780
		// (get) Token: 0x06017732 RID: 96050 RVA: 0x008F0928 File Offset: 0x008EEB28
		internal string EllipsisPlainText
		{
			get
			{
				int num = (this.IsView ? this.TextLengthLimit : this.FormTextLengthLimit);
				if (string.IsNullOrEmpty(this.PlainText))
				{
					return string.Empty;
				}
				return SPMobileUtility.GetEllipsisString(this.PlainText, num);
			}
		}

		// Token: 0x06017733 RID: 96051 RVA: 0x008F096C File Offset: 0x008EEB6C
		protected override Control CreateControlForNew()
		{
			Control control = null;
			if (this.Field != null)
			{
				string fieldValueAsText = this.Field.GetFieldValueAsText(this.ItemFieldValue);
				if (!this.Page.IsPostBack)
				{
					this.MultiTextBoxControl.Text = fieldValueAsText;
				}
				return this.MultiTextBoxControl;
			}
			return control;
		}

		// Token: 0x06017734 RID: 96052 RVA: 0x008F09B8 File Offset: 0x008EEBB8
		protected override Control CreateControlForEdit()
		{
			if (!this.SPReadOnly && this.Field != null)
			{
				string fieldValueAsText = this.Field.GetFieldValueAsText(this.ItemFieldValue);
				this.MultiTextBoxControl.Text = fieldValueAsText;
				return this.MultiTextBoxControl;
			}
			return this.CreateControlForDisplay();
		}

		// Token: 0x06017735 RID: 96053 RVA: 0x008F0A00 File Offset: 0x008EEC00
		protected override Control CreateControlForView()
		{
			string text = string.Empty;
			if (this.RichText)
			{
				if (this.ItemFieldValue != null)
				{
					string text2 = this.ItemFieldValue.ToString();
					text = SPMobileUtility.ConvertSimpleHtmlToMobileText(text2);
				}
			}
			else
			{
				text = (this.NeedEllipsisRendering ? this.EllipsisPlainText : this.PlainText);
				text = SPEncode.HtmlEncode(text);
			}
			text = this.RemoveConsecutiveNewlines(text);
			text = this.RemoveZeroWidthSpace(text);
			this.TextViewControl.Text = text.Replace("\n", "<br>");
			return this.TextViewControl;
		}

		// Token: 0x1700706D RID: 28781
		// (get) Token: 0x06017736 RID: 96054 RVA: 0x008F0A87 File Offset: 0x008EEC87
		protected override string ValidationControlId
		{
			get
			{
				return this.MultiTextBoxControl.ID;
			}
		}

		// Token: 0x1700706E RID: 28782
		// (get) Token: 0x06017737 RID: 96055 RVA: 0x008F0A94 File Offset: 0x008EEC94
		protected override SPMobileFieldValidator FieldValidatorControl
		{
			get
			{
				if (this.m_FieldValidator == null && !this.SPReadOnly)
				{
					this.m_FieldValidator = new SPMobileNoteFieldValidator();
					this.m_FieldValidator.FieldControl = this;
					this.m_FieldValidator.ControlToValidate = this.ValidationControlId;
					this.m_FieldValidator.CssClass = "mb-form-field-validate";
					this.m_FieldValidator.Attributes.Add("style", "font-size:12px; color:red;");
					this.m_FieldValidator.Display = ValidatorDisplay.Dynamic;
				}
				return this.m_FieldValidator;
			}
		}

		// Token: 0x1700706F RID: 28783
		// (get) Token: 0x06017738 RID: 96056 RVA: 0x008F0B15 File Offset: 0x008EED15
		internal Literal TextViewControl
		{
			get
			{
				if (this.m_TextViewControl == null)
				{
					this.m_TextViewControl = new SPMobileTextView();
					this.m_TextViewControl.Direction = (SPMobileTextDirection)SPMobileUtility.GetFieldDirection(this.List, this.Field);
				}
				return this.m_TextViewControl;
			}
		}

		// Token: 0x06017739 RID: 96057 RVA: 0x008F0B4C File Offset: 0x008EED4C
		protected override Control CreateControlForSimpleView()
		{
			string text = this.PlainText;
			if (string.IsNullOrEmpty(text))
			{
				return base.CreateControlForSimpleView();
			}
			text = text.Replace(this.NewLineString, " ");
			if (this.NeedEllipsisRendering)
			{
				text = this.GetEllipsisString(text);
			}
			string dispFormUrl = SPMobileUtility.GetDispFormUrl(this.View, this.Item, this.SharePointContext);
			this.LinkControl.Text = text;
			this.LinkControl.NavigateUrl = dispFormUrl;
			return this.LinkControl;
		}

		// Token: 0x17007070 RID: 28784
		// (get) Token: 0x0601773A RID: 96058 RVA: 0x008F0BC7 File Offset: 0x008EEDC7
		// (set) Token: 0x0601773B RID: 96059 RVA: 0x008F0BDF File Offset: 0x008EEDDF
		public int Rows
		{
			get
			{
				if (this.m_Rows == -1)
				{
					this.m_Rows = 4;
				}
				return this.m_Rows;
			}
			set
			{
				this.m_Rows = value;
			}
		}

		// Token: 0x17007071 RID: 28785
		// (get) Token: 0x0601773C RID: 96060 RVA: 0x008F0BE8 File Offset: 0x008EEDE8
		internal SPMobileMultiTextBox MultiTextBoxControl
		{
			get
			{
				if (this.Field != null && this.m_MultiTextBoxControl == null)
				{
					this.m_MultiTextBoxControl = new SPMobileMultiTextBox();
					this.m_MultiTextBoxControl.Rows = this.Rows;
					this.m_MultiTextBoxControl.ID = this.Field.InternalName + "_MultiTextBox";
				}
				return this.m_MultiTextBoxControl;
			}
		}

		// Token: 0x0400F1C7 RID: 61895
		private string m_PlainText = string.Empty;

		// Token: 0x0400F1C8 RID: 61896
		private SPMobileNoteFieldValidator m_FieldValidator;

		// Token: 0x0400F1C9 RID: 61897
		private SPMobileTextView m_TextViewControl;

		// Token: 0x0400F1CA RID: 61898
		private int m_Rows = -1;

		// Token: 0x0400F1CB RID: 61899
		private SPMobileMultiTextBox m_MultiTextBoxControl;
	}
}
