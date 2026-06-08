using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200260D RID: 9741
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileNoteField : SPMobileBaseTextField
	{
		// Token: 0x17007232 RID: 29234
		// (get) Token: 0x06017B5C RID: 97116 RVA: 0x009009FD File Offset: 0x008FEBFD
		internal string FormTextLengthLimitKey
		{
			get
			{
				return "mobile_multilinetextfieldtextlimit";
			}
		}

		// Token: 0x17007233 RID: 29235
		// (get) Token: 0x06017B5D RID: 97117 RVA: 0x00900A04 File Offset: 0x008FEC04
		public int FormTextLengthLimit
		{
			get
			{
				return SPMobileUtility.GetMobileConfigValueAsInt(this.Web, this.FormTextLengthLimitKey);
			}
		}

		// Token: 0x17007234 RID: 29236
		// (get) Token: 0x06017B5E RID: 97118 RVA: 0x00900A17 File Offset: 0x008FEC17
		public SPFieldMultiLineText MultiLineTextField
		{
			get
			{
				return this.Field as SPFieldMultiLineText;
			}
		}

		// Token: 0x17007235 RID: 29237
		// (get) Token: 0x06017B5F RID: 97119 RVA: 0x00900A24 File Offset: 0x008FEC24
		private bool AppendOnly
		{
			get
			{
				return this.MultiLineTextField != null && this.MultiLineTextField.AppendOnly;
			}
		}

		// Token: 0x17007236 RID: 29238
		// (get) Token: 0x06017B60 RID: 97120 RVA: 0x00900A3C File Offset: 0x008FEC3C
		public bool MultiText
		{
			get
			{
				if (this.MobileContext != null)
				{
					string markupLanguage = this.MobileContext.MarkupLanguage;
					if (!string.IsNullOrEmpty(markupLanguage))
					{
						bool flag = "html32".Equals(markupLanguage);
						bool flag2 = "chtml10".Equals(markupLanguage);
						bool flag3 = "xhtml-mp".Equals(markupLanguage);
						return flag || flag2 || flag3;
					}
				}
				return false;
			}
		}

		// Token: 0x17007237 RID: 29239
		// (get) Token: 0x06017B61 RID: 97121 RVA: 0x00900A94 File Offset: 0x008FEC94
		public override object Value
		{
			get
			{
				bool flag = this.PageType == PAGETYPE.PAGE_NEWFORM;
				if (flag && this.RichText && this.MultiText)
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

		// Token: 0x17007238 RID: 29240
		// (get) Token: 0x06017B62 RID: 97122 RVA: 0x00900B74 File Offset: 0x008FED74
		// (set) Token: 0x06017B63 RID: 97123 RVA: 0x00900B95 File Offset: 0x008FED95
		public override string Text
		{
			get
			{
				if (this.MultiText)
				{
					return this.MultiTextBoxControl.Text;
				}
				return this.TextBoxControl.Text;
			}
			set
			{
				if (this.MultiText)
				{
					this.MultiTextBoxControl.Text = value;
					return;
				}
				this.TextBoxControl.Text = value;
			}
		}

		// Token: 0x17007239 RID: 29241
		// (get) Token: 0x06017B64 RID: 97124 RVA: 0x00900BB8 File Offset: 0x008FEDB8
		public bool RichText
		{
			get
			{
				return this.MultiLineTextField != null && this.MultiLineTextField.RichText;
			}
		}

		// Token: 0x06017B65 RID: 97125 RVA: 0x00900BD0 File Offset: 0x008FEDD0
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

		// Token: 0x06017B66 RID: 97126 RVA: 0x00900C70 File Offset: 0x008FEE70
		internal string RemoveZeroWidthSpace(string source)
		{
			string text = source;
			if (!string.IsNullOrEmpty(text))
			{
				text = Regex.Replace(text, this.UnicodeZeroWidthSpace, string.Empty);
			}
			return text;
		}

		// Token: 0x06017B67 RID: 97127 RVA: 0x00900C9C File Offset: 0x008FEE9C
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

		// Token: 0x1700723A RID: 29242
		// (get) Token: 0x06017B68 RID: 97128 RVA: 0x00900D0A File Offset: 0x008FEF0A
		internal Regex LeadingNewLinesRegx
		{
			get
			{
				return new Regex("^(" + this.NewLineString + ")+");
			}
		}

		// Token: 0x1700723B RID: 29243
		// (get) Token: 0x06017B69 RID: 97129 RVA: 0x00900D26 File Offset: 0x008FEF26
		internal Regex TrailingNewLinesRegx
		{
			get
			{
				return new Regex("(" + this.NewLineString + ")+$");
			}
		}

		// Token: 0x1700723C RID: 29244
		// (get) Token: 0x06017B6A RID: 97130 RVA: 0x00900D42 File Offset: 0x008FEF42
		internal Regex MultiNewLinesRegx
		{
			get
			{
				return new Regex("(\\s*" + this.NewLineString + "+){2,100}");
			}
		}

		// Token: 0x1700723D RID: 29245
		// (get) Token: 0x06017B6B RID: 97131 RVA: 0x00900D60 File Offset: 0x008FEF60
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

		// Token: 0x1700723E RID: 29246
		// (get) Token: 0x06017B6C RID: 97132 RVA: 0x00900E44 File Offset: 0x008FF044
		internal string NewLineString
		{
			get
			{
				return "\r\n";
			}
		}

		// Token: 0x1700723F RID: 29247
		// (get) Token: 0x06017B6D RID: 97133 RVA: 0x00900E4C File Offset: 0x008FF04C
		internal char AsciiSpaceValue
		{
			get
			{
				int num = 160;
				return Convert.ToChar(num);
			}
		}

		// Token: 0x17007240 RID: 29248
		// (get) Token: 0x06017B6E RID: 97134 RVA: 0x00900E65 File Offset: 0x008FF065
		internal string UnicodeZeroWidthSpace
		{
			get
			{
				return "\u200b";
			}
		}

		// Token: 0x17007241 RID: 29249
		// (get) Token: 0x06017B6F RID: 97135 RVA: 0x00900E6C File Offset: 0x008FF06C
		internal string EmptyLineString
		{
			get
			{
				return this.AsciiSpaceValue + this.NewLineString;
			}
		}

		// Token: 0x17007242 RID: 29250
		// (get) Token: 0x06017B70 RID: 97136 RVA: 0x00900E84 File Offset: 0x008FF084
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

		// Token: 0x17007243 RID: 29251
		// (get) Token: 0x06017B71 RID: 97137 RVA: 0x00900F00 File Offset: 0x008FF100
		public override bool ReadOnly
		{
			get
			{
				bool flag = true;
				if (!this.IsEllipsisRenderingText)
				{
					switch (this.PageType)
					{
					case PAGETYPE.PAGE_EDITFORM:
						flag = this.RichText || !this.MultiText;
						break;
					case PAGETYPE.PAGE_NEWFORM:
						flag = false;
						break;
					}
				}
				return flag;
			}
		}

		// Token: 0x06017B72 RID: 97138 RVA: 0x00900F50 File Offset: 0x008FF150
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (!this.ReadOnly && this.MultiText)
			{
				if (base.MobilePage != null && base.MobilePage.Adapter != null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
					HtmlTextWriter htmlTextWriter = base.MobilePage.Adapter.CreateTextWriter(stringWriter);
					this.MultiTextBoxControl.RenderControl(htmlTextWriter);
					htmlTextWriter.Flush();
					string text = "cols=\"";
					string text2 = stringBuilder.ToString();
					int num = text2.IndexOf(text, StringComparison.OrdinalIgnoreCase);
					int num2 = text2.IndexOf(" ", num + text.Length, StringComparison.Ordinal);
					if (num != -1 && num2 != -1)
					{
						string text3 = text2.Substring(num, num2 - num + 1);
						stringBuilder.Replace(text3, string.Empty);
						output.Write(stringBuilder.ToString());
						return;
					}
				}
			}
			else
			{
				base.Render(output);
			}
		}

		// Token: 0x17007244 RID: 29252
		// (get) Token: 0x06017B73 RID: 97139 RVA: 0x00901034 File Offset: 0x008FF234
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

		// Token: 0x06017B74 RID: 97140 RVA: 0x00901078 File Offset: 0x008FF278
		protected override MobileControl CreateControlForNew()
		{
			MobileControl mobileControl = null;
			if (this.Field != null)
			{
				string fieldValueAsText = this.Field.GetFieldValueAsText(this.ItemFieldValue);
				if (this.MultiText)
				{
					if (!this.Page.IsPostBack)
					{
						this.MultiTextBoxControl.Text = fieldValueAsText;
					}
					return this.MultiTextBoxControl;
				}
				if (!this.Page.IsPostBack)
				{
					this.TextBoxControl.Text = fieldValueAsText;
				}
				mobileControl = this.TextBoxControl;
			}
			return mobileControl;
		}

		// Token: 0x06017B75 RID: 97141 RVA: 0x009010EC File Offset: 0x008FF2EC
		protected override MobileControl CreateControlForEdit()
		{
			if (!this.ReadOnly && this.Field != null)
			{
				string fieldValueAsText = this.Field.GetFieldValueAsText(this.ItemFieldValue);
				if (this.MultiText)
				{
					if (!this.Page.IsPostBack && !this.AppendOnly)
					{
						this.MultiTextBoxControl.Text = fieldValueAsText;
					}
					return this.MultiTextBoxControl;
				}
			}
			return this.CreateControlForDisplay();
		}

		// Token: 0x06017B76 RID: 97142 RVA: 0x00901154 File Offset: 0x008FF354
		protected override MobileControl CreateControlForView()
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
			this.TextViewControl.Text = text.Replace(this.NewLineString, "<br>");
			this.TextViewControl.BreakAfter = this.BreakAfter;
			return this.TextViewControl;
		}

		// Token: 0x17007245 RID: 29253
		// (get) Token: 0x06017B77 RID: 97143 RVA: 0x009011ED File Offset: 0x008FF3ED
		protected override string ValidationControlId
		{
			get
			{
				if (this.MultiText)
				{
					return this.MultiTextBoxControl.ID;
				}
				return base.ValidationControlId;
			}
		}

		// Token: 0x17007246 RID: 29254
		// (get) Token: 0x06017B78 RID: 97144 RVA: 0x00901209 File Offset: 0x008FF409
		protected override SPMobileFieldValidator FieldValidatorControl
		{
			get
			{
				if (this.m_FieldValidator == null && !this.ReadOnly)
				{
					this.m_FieldValidator = new SPMobileNoteFieldValidator();
					this.m_FieldValidator.FieldControl = this;
					this.m_FieldValidator.ControlToValidate = this.ValidationControlId;
				}
				return this.m_FieldValidator;
			}
		}

		// Token: 0x17007247 RID: 29255
		// (get) Token: 0x06017B79 RID: 97145 RVA: 0x00901249 File Offset: 0x008FF449
		internal TextView TextViewControl
		{
			get
			{
				if (this.m_TextViewControl == null)
				{
					this.m_TextViewControl = new SPMobileTextView();
					this.m_TextViewControl.Direction = SPMobileUtility.GetFieldDirection(this.List, this.Field);
				}
				return this.m_TextViewControl;
			}
		}

		// Token: 0x06017B7A RID: 97146 RVA: 0x00901280 File Offset: 0x008FF480
		protected override MobileControl CreateControlForSimpleView()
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
			this.LinkControl.NavigateUrl = SPMobileUtility.TryAppendFilterQueryStringsFromCurrentUrl(dispFormUrl);
			return this.LinkControl;
		}

		// Token: 0x17007248 RID: 29256
		// (get) Token: 0x06017B7B RID: 97147 RVA: 0x00901300 File Offset: 0x008FF500
		// (set) Token: 0x06017B7C RID: 97148 RVA: 0x00901318 File Offset: 0x008FF518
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

		// Token: 0x17007249 RID: 29257
		// (get) Token: 0x06017B7D RID: 97149 RVA: 0x00901324 File Offset: 0x008FF524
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

		// Token: 0x0400F2B7 RID: 62135
		private string m_PlainText = string.Empty;

		// Token: 0x0400F2B8 RID: 62136
		private SPMobileNoteFieldValidator m_FieldValidator;

		// Token: 0x0400F2B9 RID: 62137
		private SPMobileTextView m_TextViewControl;

		// Token: 0x0400F2BA RID: 62138
		private int m_Rows = -1;

		// Token: 0x0400F2BB RID: 62139
		private SPMobileMultiTextBox m_MultiTextBoxControl;
	}
}
