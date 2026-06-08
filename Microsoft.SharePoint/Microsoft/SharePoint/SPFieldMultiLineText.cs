using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x020013EE RID: 5102
	[ClientCallableType(Name = "FieldMultiLineText", ServerTypeId = "{9AE17ECC-11A6-4433-8B51-7ECB865FFE05}")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFieldMultiLineText : SPField
	{
		// Token: 0x0600CBD4 RID: 52180 RVA: 0x005193DD File Offset: 0x005175DD
		public SPFieldMultiLineText(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0600CBD5 RID: 52181 RVA: 0x005193E7 File Offset: 0x005175E7
		public SPFieldMultiLineText(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0600CBD6 RID: 52182 RVA: 0x005193F2 File Offset: 0x005175F2
		internal SPFieldMultiLineText(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x17003D94 RID: 15764
		// (get) Token: 0x0600CBD7 RID: 52183 RVA: 0x005193FC File Offset: 0x005175FC
		public override Type FieldValueType
		{
			get
			{
				return typeof(string);
			}
		}

		// Token: 0x17003D95 RID: 15765
		// (get) Token: 0x0600CBD8 RID: 52184 RVA: 0x00519408 File Offset: 0x00517608
		// (set) Token: 0x0600CBD9 RID: 52185 RVA: 0x00519410 File Offset: 0x00517610
		public SPPreviewValueSize PreviewValueSize
		{
			get
			{
				return this.previewValueSize;
			}
			set
			{
				this.previewValueSize = value;
			}
		}

		// Token: 0x17003D96 RID: 15766
		// (get) Token: 0x0600CBDA RID: 52186 RVA: 0x0051941C File Offset: 0x0051761C
		public override object PreviewValueTyped
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (this.RichText)
				{
					stringBuilder.Append("<div class=\"ms-rtestate-field\">");
				}
				stringBuilder.AppendFormat(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "FieldPreviewValue", new object[0]), new object[] { base.Title });
				switch (this.PreviewValueSize)
				{
				case SPPreviewValueSize.Medium:
					stringBuilder.Append(" " + SPResource.GetString(CultureInfo.CurrentUICulture, "MultiLineFieldPreviewValueSentence", new object[0]));
					break;
				case SPPreviewValueSize.Large:
					stringBuilder.Append(" " + SPResource.GetString(CultureInfo.CurrentUICulture, "MultiLineFieldPreviewValueParagraph", new object[0]));
					break;
				case SPPreviewValueSize.ExtraLarge:
				{
					string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "MultiLineFieldPreviewValueParagraph", new object[0]);
					stringBuilder.Append(" " + @string);
					if (this.RichText)
					{
						stringBuilder.Append("<br/><br/>");
					}
					else
					{
						stringBuilder.Append("\r\n\r\n");
					}
					stringBuilder.Append(@string);
					break;
				}
				}
				if (this.RichText)
				{
					stringBuilder.Append("</div>");
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17003D97 RID: 15767
		// (get) Token: 0x0600CBDB RID: 52187 RVA: 0x00519554 File Offset: 0x00517754
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				BaseFieldControl baseFieldControl;
				if (this.RichText)
				{
					baseFieldControl = new RichTextField();
				}
				else
				{
					baseFieldControl = new NoteField();
				}
				baseFieldControl.FieldName = base.InternalName;
				return baseFieldControl;
			}
		}

		// Token: 0x17003D98 RID: 15768
		// (get) Token: 0x0600CBDC RID: 52188 RVA: 0x00519584 File Offset: 0x00517784
		// (set) Token: 0x0600CBDD RID: 52189 RVA: 0x005195DD File Offset: 0x005177DD
		public override string JSLink
		{
			get
			{
				string jslink = base.JSLink;
				if (!string.IsNullOrEmpty(jslink))
				{
					return jslink;
				}
				if (base.GetType() == typeof(SPFieldMultiLineText) && (!this.RichText || this.RichTextMode == SPRichTextMode.Compatible || this.RichTextMode == SPRichTextMode.FullHtml))
				{
					return "clienttemplates.js";
				}
				return string.Empty;
			}
			set
			{
				base.JSLink = value;
			}
		}

		// Token: 0x17003D99 RID: 15769
		// (get) Token: 0x0600CBDE RID: 52190 RVA: 0x005195E8 File Offset: 0x005177E8
		[ClientCallable]
		public virtual bool WikiLinking
		{
			[ClientCallableExceptionConstraint(FixedId = "ExternalDataSourcePresent", ErrorType = typeof(NotSupportedException), Condition = "The field has an external data source.")]
			get
			{
				if (this.isWikiLink != null)
				{
					return this.isWikiLink.Value;
				}
				if (this.RichText)
				{
					string fieldAttributeValue = base.GetFieldAttributeValue("WikiLinking", 14);
					if (fieldAttributeValue == "TRUE" || fieldAttributeValue == "-1")
					{
						this.isWikiLink = new bool?(true);
					}
					else
					{
						this.isWikiLink = new bool?(false);
					}
				}
				else
				{
					this.isWikiLink = new bool?(false);
				}
				return this.isWikiLink.Value;
			}
		}

		// Token: 0x17003D9A RID: 15770
		// (get) Token: 0x0600CBDF RID: 52191 RVA: 0x00519674 File Offset: 0x00517874
		// (set) Token: 0x0600CBE0 RID: 52192 RVA: 0x005196A1 File Offset: 0x005178A1
		public int DifferencingLimit
		{
			get
			{
				string fieldAttributeValue = base.GetFieldAttributeValue("DifferencingLimit");
				if (fieldAttributeValue == null)
				{
					return 1500;
				}
				return Convert.ToInt32(fieldAttributeValue, CultureInfo.InvariantCulture);
			}
			set
			{
				if (value > 5000)
				{
					value = 1500;
				}
				base.SetFieldAttributeValue("DifferencingLimit", Convert.ToString(value, CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x17003D9B RID: 15771
		// (get) Token: 0x0600CBE1 RID: 52193 RVA: 0x005196C9 File Offset: 0x005178C9
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return new Microsoft.SharePoint.MobileControls.SPMobileNoteField();
			}
		}

		// Token: 0x17003D9C RID: 15772
		// (get) Token: 0x0600CBE2 RID: 52194 RVA: 0x005196D0 File Offset: 0x005178D0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl
		{
			get
			{
				return new Microsoft.SharePoint.Mobile.WebControls.SPMobileNoteField();
			}
		}

		// Token: 0x17003D9D RID: 15773
		// (get) Token: 0x0600CBE3 RID: 52195 RVA: 0x005196D8 File Offset: 0x005178D8
		// (set) Token: 0x0600CBE4 RID: 52196 RVA: 0x00519703 File Offset: 0x00517903
		[ClientCallable]
		[ClientCallableConstraint(FixedId = "NumberOfLinesMinValue", Type = ClientCallableConstraintType.MinValue, Value = 1)]
		[ClientCallableConstraint(FixedId = "NumberOfLinesMaxValue", Type = ClientCallableConstraintType.MaxValue, Value = 1000)]
		public int NumberOfLines
		{
			get
			{
				int num;
				if (base.GetFieldIntValue("NumLines", out num) && num > 0 && num < 1001)
				{
					return num;
				}
				return 6;
			}
			set
			{
				if (value < 1 || value > 1000)
				{
					throw new ArgumentOutOfRangeException();
				}
				base.SetFieldAttributeValue("NumLines", Convert.ToString(value));
			}
		}

		// Token: 0x17003D9E RID: 15774
		// (get) Token: 0x0600CBE5 RID: 52197 RVA: 0x00519729 File Offset: 0x00517929
		// (set) Token: 0x0600CBE6 RID: 52198 RVA: 0x00519736 File Offset: 0x00517936
		[ClientCallable]
		public bool AllowHyperlink
		{
			get
			{
				return base.GetFieldBoolValue("AllowHyperlink");
			}
			set
			{
				base.SetFieldBoolValue("AllowHyperlink", value);
			}
		}

		// Token: 0x17003D9F RID: 15775
		// (get) Token: 0x0600CBE7 RID: 52199 RVA: 0x00519748 File Offset: 0x00517948
		// (set) Token: 0x0600CBE8 RID: 52200 RVA: 0x00519797 File Offset: 0x00517997
		[ClientCallable]
		public bool RestrictedMode
		{
			get
			{
				XmlAttributeCollection attributes = base.Node.Attributes;
				XmlNode namedItem = attributes.GetNamedItem("RestrictedMode");
				return namedItem == null || namedItem.Value == "TRUE" || namedItem.Value == "-1";
			}
			set
			{
				base.SetFieldBoolValue("RestrictedMode", value);
			}
		}

		// Token: 0x17003DA0 RID: 15776
		// (get) Token: 0x0600CBE9 RID: 52201 RVA: 0x005197A6 File Offset: 0x005179A6
		// (set) Token: 0x0600CBEA RID: 52202 RVA: 0x005197B5 File Offset: 0x005179B5
		[ClientCallable]
		public bool RichText
		{
			get
			{
				return base.GetFieldBoolValue("RichText", 10);
			}
			set
			{
				base.SetFieldBoolValue("RichText", value);
			}
		}

		// Token: 0x0600CBEB RID: 52203 RVA: 0x005197C4 File Offset: 0x005179C4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override void AnnotateField(XmlNode fieldRefNode)
		{
			base.AnnotateField(fieldRefNode);
			SPField.AddAttributeNode(fieldRefNode, "RichText", this.RichText ? "TRUE" : "FALSE");
			SPField.AddAttributeNode(fieldRefNode, "AppendOnly", this.AppendOnly ? "TRUE" : "FALSE");
		}

		// Token: 0x17003DA1 RID: 15777
		// (get) Token: 0x0600CBEC RID: 52204 RVA: 0x00519818 File Offset: 0x00517A18
		// (set) Token: 0x0600CBED RID: 52205 RVA: 0x00519868 File Offset: 0x00517A68
		public virtual SPRichTextMode RichTextMode
		{
			get
			{
				string fieldAttributeValue = base.GetFieldAttributeValue("RichTextMode", 35);
				string text;
				if ((text = fieldAttributeValue) != null)
				{
					if (text == "ThemeHtml")
					{
						return SPRichTextMode.ThemeHtml;
					}
					if (text == "HtmlAsXml")
					{
						return SPRichTextMode.HtmlAsXml;
					}
					if (text == "FullHtml")
					{
						return SPRichTextMode.FullHtml;
					}
				}
				return SPRichTextMode.Compatible;
			}
			set
			{
				if (value == SPRichTextMode.HtmlAsXml || value == SPRichTextMode.ThemeHtml)
				{
					throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "HtmlAsXmlUnsupported", new object[0]));
				}
				this.SetRichTextMode(value);
			}
		}

		// Token: 0x17003DA2 RID: 15778
		// (get) Token: 0x0600CBEE RID: 52206 RVA: 0x00519894 File Offset: 0x00517A94
		// (set) Token: 0x0600CBEF RID: 52207 RVA: 0x005198A1 File Offset: 0x00517AA1
		public bool IsolateStyles
		{
			get
			{
				return base.GetFieldBoolValue("IsolateStyles");
			}
			set
			{
				base.SetFieldBoolValue("IsolateStyles", value);
			}
		}

		// Token: 0x17003DA3 RID: 15779
		// (get) Token: 0x0600CBF0 RID: 52208 RVA: 0x005198B0 File Offset: 0x00517AB0
		internal bool SupportsEmbedding
		{
			get
			{
				return this.RichText && this.RichTextMode == SPRichTextMode.FullHtml;
			}
		}

		// Token: 0x17003DA4 RID: 15780
		// (get) Token: 0x0600CBF1 RID: 52209 RVA: 0x005198C5 File Offset: 0x00517AC5
		// (set) Token: 0x0600CBF2 RID: 52210 RVA: 0x005198D3 File Offset: 0x00517AD3
		[ClientCallable]
		public bool AppendOnly
		{
			get
			{
				return base.GetFieldBoolValue("AppendOnly", 8);
			}
			set
			{
				base.SetFieldBoolValue("AppendOnly", value);
			}
		}

		// Token: 0x17003DA5 RID: 15781
		// (get) Token: 0x0600CBF3 RID: 52211 RVA: 0x005198E2 File Offset: 0x00517AE2
		// (set) Token: 0x0600CBF4 RID: 52212 RVA: 0x005198EF File Offset: 0x00517AEF
		[ClientCallable]
		public bool UnlimitedLengthInDocumentLibrary
		{
			get
			{
				return base.GetFieldBoolValue("UnlimitedLengthInDocumentLibrary");
			}
			set
			{
				base.SetFieldBoolValue("UnlimitedLengthInDocumentLibrary", value);
			}
		}

		// Token: 0x17003DA6 RID: 15782
		// (get) Token: 0x0600CBF5 RID: 52213 RVA: 0x005198FE File Offset: 0x00517AFE
		public override bool Sortable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17003DA7 RID: 15783
		// (get) Token: 0x0600CBF6 RID: 52214 RVA: 0x00519901 File Offset: 0x00517B01
		public override bool Filterable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600CBF7 RID: 52215 RVA: 0x00519904 File Offset: 0x00517B04
		public override string GetFieldValueAsText(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			if (this.RichText)
			{
				return SPHttpUtility.ConvertSimpleHtmlToText(value.ToString(), -1);
			}
			return value.ToString();
		}

		// Token: 0x0600CBF8 RID: 52216 RVA: 0x0051992A File Offset: 0x00517B2A
		public override string GetFieldValueAsHtml(object value)
		{
			return this.GetFieldValueAsHtml(value, null);
		}

		// Token: 0x0600CBF9 RID: 52217 RVA: 0x00519934 File Offset: 0x00517B34
		public string GetFieldValueAsHtml(object value, SPListItem item)
		{
			string text;
			using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
			{
				this.GetFieldValueAsHtmlInternal(value, item, spchunkedStringBuffer);
				text = spchunkedStringBuffer.ToString();
			}
			return text;
		}

		// Token: 0x0600CBFA RID: 52218 RVA: 0x00519974 File Offset: 0x00517B74
		internal void GetFieldValueAsHtmlInternal(object value, SPListItem item, SPChunkedStringBuffer bufOutput)
		{
			if (value == null)
			{
				return;
			}
			string text;
			if (base.IsXLVWPRendering || this.RichText)
			{
				text = value.ToString();
			}
			else
			{
				text = SPHttpUtility.HtmlEncode(value.ToString());
			}
			if (this.WikiLinking)
			{
				this.ProcessWikiLinksInternal(text, item, bufOutput);
				return;
			}
			bufOutput.Append(text);
		}

		// Token: 0x0600CBFB RID: 52219 RVA: 0x005199C4 File Offset: 0x00517BC4
		public override string GetFieldValueForEdit(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			if (this.WikiLinking && base.ParentList != null)
			{
				return SPUtility.ConvertHtmlLinkToWikiLink(value.ToString(), base.ParentList);
			}
			if (this.WikiLinking && SPContext.Current != null && SPContext.Current.List != null)
			{
				return SPUtility.ConvertHtmlLinkToWikiLink(value.ToString(), SPContext.Current.List);
			}
			if (this.RichText)
			{
				return this.GetFieldValueAsHtml(value);
			}
			return this.GetFieldValueAsText(value);
		}

		// Token: 0x0600CBFC RID: 52220 RVA: 0x00519A44 File Offset: 0x00517C44
		public override object GetFieldValueForClientRender(SPItem item, SPControlMode mode)
		{
			if (item == null || mode == SPControlMode.Invalid)
			{
				return string.Empty;
			}
			string text = null;
			if (mode == SPControlMode.New)
			{
				text = this.GetFieldValueForEdit(this.DefaultValueTyped);
			}
			else if (mode == SPControlMode.Edit)
			{
				text = this.GetFieldValueForEdit(item[base.InternalName]);
			}
			else
			{
				string text2 = item[base.InternalName] as string;
				if (!string.IsNullOrEmpty(text2))
				{
					try
					{
						BaseFieldControl fieldRenderingControl = this.FieldRenderingControl;
						if (fieldRenderingControl != null)
						{
							fieldRenderingControl.ControlMode = SPControlMode.Display;
							StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
							HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
							fieldRenderingControl.RenderControl(htmlTextWriter);
							text = stringWriter.ToString();
						}
					}
					catch (Exception)
					{
					}
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return string.Empty;
		}

		// Token: 0x0600CBFD RID: 52221 RVA: 0x00519AFC File Offset: 0x00517CFC
		public override string GetValidatedString(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			if (this.WikiLinking && base.ParentList != null)
			{
				uint num = (uint)(value.ToString().Length / 1024);
				SQM.SetDpIfMax(SQMDP.DATAID_WIKIPAGESIZE, num);
				SQM.AddToAvgDp(SQMDP.DATAID_WIKIPAGESIZEAVG, num);
				string text = value.ToString();
				if (this.RichText)
				{
					text = RichTextField.RemoveRteCursor(text);
				}
				return SPUtility.ConvertWikiLinkToHtmlLink(text, base.ParentList);
			}
			return value.ToString();
		}

		// Token: 0x0600CBFE RID: 52222 RVA: 0x00519B74 File Offset: 0x00517D74
		public string ProcessWikiLinks(string input, SPListItem item)
		{
			string text;
			using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
			{
				this.ProcessWikiLinksInternal(input, item, spchunkedStringBuffer);
				text = spchunkedStringBuffer.ToString();
			}
			return text;
		}

		// Token: 0x0600CBFF RID: 52223 RVA: 0x00519BB4 File Offset: 0x00517DB4
		[SuppressPoundPercentUnsafeRef(new string[] { "a1ff5589-a86b-4def-a230-952b687944bd", "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
		internal void ProcessWikiLinksInternal(string input, SPListItem item, SPChunkedStringBuffer output)
		{
			if (item == null)
			{
				SPContext spcontext = SPContext.Current;
				if (spcontext == null)
				{
					output.Append(input);
					return;
				}
				item = spcontext.ListItem;
			}
			if (item == null || item.IsNew)
			{
				output.Append(input);
				return;
			}
			SPWeb web = item.Web;
			string text = web.ServerRelativeUrl;
			if (text.EndsWith("/"))
			{
				text = text.Substring(0, text.Length - 1);
			}
			SPList parentList = item.ParentList;
			string text2;
			bool flag;
			if (parentList != null)
			{
				text2 = parentList.RootFolder.ServerRelativeUrl;
				flag = SPBaseType.DocumentLibrary == parentList.BaseType || SPListTemplateType.DiscussionBoard == parentList.BaseTemplate;
			}
			else
			{
				text2 = null;
				flag = false;
			}
			string[] array = SPWikiUtility.RegexWikiLinkV4Split.Split(input);
			foreach (string text3 in array)
			{
				bool flag2 = false;
				bool flag3 = false;
				string text4 = null;
				string text5 = null;
				string text6 = null;
				string text7 = null;
				Match match = SPWikiUtility.RegexWikiLinkV4Match.Match(text3);
				if (match.Success)
				{
					text4 = match.Groups["url"].Value;
					string text8 = match.Groups["idData"].Value;
					text7 = text8;
					text8 = text8.Replace("&#58;", ":");
					int num = text8.IndexOf(':');
					if (num >= 0)
					{
						text8 = text8.Substring(num + 1);
					}
					num = text8.IndexOf(':');
					if (num >= 0)
					{
						text5 = text8.Substring(0, num);
						text8 = text8.Substring(num + 1);
					}
					num = text8.IndexOf('|');
					if (num >= 0)
					{
						text8.Substring(0, num);
						text8 = text8.Substring(num + 1);
					}
					text6 = web.Request.DecodeEntities(text8);
					string value = match.Groups["linkClass"].Value;
					flag3 = 0 == string.Compare(value, "ms-missinglink", StringComparison.InvariantCultureIgnoreCase);
					if (!flag3)
					{
						text6 = match.Groups["display"].Value;
					}
					flag2 = true;
				}
				else
				{
					Match match2 = SPWikiUtility.RegexWikiLinkV3Match.Match(text3);
					if (match2.Success)
					{
						text4 = match2.Groups["url"].Value;
						text6 = match2.Groups["display"].Value;
						string value2 = match2.Groups["linkClass"].Value;
						flag3 = 0 == string.Compare(value2, "ms-missinglink", StringComparison.InvariantCultureIgnoreCase);
						flag2 = true;
					}
				}
				if (flag2)
				{
					string text9 = text4;
					text4 = HttpUtility.UrlDecode(text4);
					text4 = web.Request.DecodeEntities(text4);
					if (!flag3 && flag && !string.IsNullOrEmpty(text2) && text4.StartsWith(text2, StringComparison.InvariantCultureIgnoreCase))
					{
						output.Append(text3);
					}
					else
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append(text);
						stringBuilder.Append("/" + SPUtility.GetLayoutsFolder(web) + "/WikiRedirect.aspx?");
						stringBuilder.Append("url");
						stringBuilder.Append('=');
						stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text4));
						if (SPContext.Current != null && SPContext.Current.HttpRequestContext != null && SPContext.Current.HttpRequestContext.Request != null)
						{
							stringBuilder.Append("&Source=");
							stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(SPContext.Current.HttpRequestContext.Request.RawUrl));
						}
						else if (item.File != null)
						{
							stringBuilder.Append("&Source=");
							stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(item.File.ServerRelativeUrl));
						}
						if (!string.IsNullOrEmpty(text5))
						{
							stringBuilder.Append("&");
							stringBuilder.Append("keyword");
							stringBuilder.Append('=');
							stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text5));
						}
						string text10 = stringBuilder.ToString();
						text10 = SPHttpUtility.UrlPathEncode(text10, false);
						output.Append("<a");
						if (!string.IsNullOrEmpty(text7))
						{
							output.Append(" id=\"");
							output.Append(text7);
							output.Append("\"");
						}
						output.Append(" class=\"");
						output.Append(flag3 ? "ms-missinglink" : "ms-wikilink");
						output.Append("\"");
						if (SPContext.Current != null && SPContext.Current.IsPopUI)
						{
							output.Append(" href=\"");
							output.Append(SPHttpUtility.HtmlEncode(text10));
							output.Append("\">");
						}
						else
						{
							output.Append(" href=\"");
							output.Append(text9);
							output.Append("\" onclick=\"OpenPopUpPage('");
							output.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text10));
							output.Append("'); return false;\">");
						}
						output.Append(text6);
						output.Append("</a>");
					}
				}
				else
				{
					output.Append(text3);
				}
			}
		}

		// Token: 0x0600CC00 RID: 52224 RVA: 0x0051A090 File Offset: 0x00518290
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected void SetRichTextMode(SPRichTextMode mode)
		{
			string text;
			switch (mode)
			{
			case SPRichTextMode.FullHtml:
				text = "FullHtml";
				break;
			case SPRichTextMode.HtmlAsXml:
				text = "HtmlAsXml";
				break;
			case SPRichTextMode.ThemeHtml:
				text = "ThemeHtml";
				break;
			default:
				text = "Compatible";
				break;
			}
			base.SetFieldAttributeValue("RichTextMode", text);
		}

		// Token: 0x0600CC01 RID: 52225 RVA: 0x0051A0E0 File Offset: 0x005182E0
		internal override bool IsOperationSupported(SPDataCompOp op)
		{
			return op == SPDataCompOp.BeginsWith || op == SPDataCompOp.Contains || op == SPDataCompOp.IsNull || op == SPDataCompOp.IsNotNull;
		}

		// Token: 0x0600CC02 RID: 52226 RVA: 0x0051A0FC File Offset: 0x005182FC
		public override object ValidateAndParseValue(SPListItem item, string value)
		{
			this.CheckRequiredValue(value);
			if (!this.UnlimitedLengthInDocumentLibrary && SPUtility.InvalidLengthForDocumentLibrary(base.ParentList, value))
			{
				throw new SPFieldValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "InputLengthGreaterThanMaxLength", new object[] { 255L }));
			}
			if (this.RichText)
			{
				if (base.Required && SPUtility.IsEmptyRichText(value))
				{
					throw new SPFieldValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingRequiredField", new object[0]));
				}
				if (!string.IsNullOrEmpty(value) && SPContext.Current != null && SPContext.Current.Web != null)
				{
					SPStringCallback spstringCallback = new SPStringCallback();
					SPContext.Current.Web.Request.GetSafeHtml(value, this.SupportsEmbedding, spstringCallback);
					value = spstringCallback.StringResult;
				}
			}
			return this.ParseValue(item, value);
		}

		// Token: 0x0600CC03 RID: 52227 RVA: 0x0051A1D4 File Offset: 0x005183D4
		public override Dictionary<string, object> GetJsonClientFormFieldSchema(SPControlMode mode)
		{
			if (this.m_fieldSchema == null)
			{
				this.m_fieldSchema = base.GetJsonClientFormFieldSchema(mode);
				this.m_fieldSchema["RichText"] = this.RichText;
				this.m_fieldSchema["AppendOnly"] = this.AppendOnly;
				this.m_fieldSchema["RichTextMode"] = this.RichTextMode;
				this.m_fieldSchema["NumberOfLines"] = this.NumberOfLines;
				this.m_fieldSchema["AllowHyperlink"] = this.AllowHyperlink;
				this.m_fieldSchema["RestrictedMode"] = this.RestrictedMode;
				this.m_fieldSchema["ScriptEditorAdderId"] = ScriptEditorWebPart.WebPartAdderId;
			}
			return this.m_fieldSchema;
		}

		// Token: 0x0400832B RID: 33579
		private SPPreviewValueSize previewValueSize;

		// Token: 0x0400832C RID: 33580
		private bool? isWikiLink;

		// Token: 0x0400832D RID: 33581
		private Dictionary<string, object> m_fieldSchema;
	}
}
