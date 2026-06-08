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
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldMultiLineText", ServerTypeId = "{9AE17ECC-11A6-4433-8B51-7ECB865FFE05}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldMultiLineText : SPField
{
	private SPPreviewValueSize previewValueSize;

	private bool? isWikiLink;

	private Dictionary<string, object> m_fieldSchema;

	public override Type FieldValueType => typeof(string);

	public SPPreviewValueSize PreviewValueSize
	{
		get
		{
			return previewValueSize;
		}
		set
		{
			previewValueSize = value;
		}
	}

	public override object PreviewValueTyped
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (RichText)
			{
				stringBuilder.Append("<div class=\"ms-rtestate-field\">");
			}
			stringBuilder.AppendFormat(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "FieldPreviewValue"), new object[1] { base.Title });
			switch (PreviewValueSize)
			{
			case SPPreviewValueSize.Medium:
				stringBuilder.Append(" " + SPResource.GetString(CultureInfo.CurrentUICulture, "MultiLineFieldPreviewValueSentence"));
				break;
			case SPPreviewValueSize.Large:
				stringBuilder.Append(" " + SPResource.GetString(CultureInfo.CurrentUICulture, "MultiLineFieldPreviewValueParagraph"));
				break;
			case SPPreviewValueSize.ExtraLarge:
			{
				string text = SPResource.GetString(CultureInfo.CurrentUICulture, "MultiLineFieldPreviewValueParagraph");
				stringBuilder.Append(" " + text);
				if (RichText)
				{
					stringBuilder.Append("<br/><br/>");
				}
				else
				{
					stringBuilder.Append("\r\n\r\n");
				}
				stringBuilder.Append(text);
				break;
			}
			}
			if (RichText)
			{
				stringBuilder.Append("</div>");
			}
			return stringBuilder.ToString();
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl baseFieldControl = ((!RichText) ? new NoteField() : new RichTextField());
			baseFieldControl.FieldName = base.InternalName;
			return baseFieldControl;
		}
	}

	public override string JSLink
	{
		get
		{
			string jSLink = base.JSLink;
			if (!string.IsNullOrEmpty(jSLink))
			{
				return jSLink;
			}
			if (GetType() == typeof(SPFieldMultiLineText) && (!RichText || RichTextMode == SPRichTextMode.Compatible || RichTextMode == SPRichTextMode.FullHtml))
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

	[ClientCallable]
	public virtual bool WikiLinking
	{
		[ClientCallableExceptionConstraint(FixedId = "ExternalDataSourcePresent", ErrorType = typeof(NotSupportedException), Condition = "The field has an external data source.")]
		get
		{
			if (isWikiLink.HasValue)
			{
				return isWikiLink.Value;
			}
			if (RichText)
			{
				string fieldAttributeValue = GetFieldAttributeValue("WikiLinking", 14);
				if (fieldAttributeValue == "TRUE" || fieldAttributeValue == "-1")
				{
					isWikiLink = true;
				}
				else
				{
					isWikiLink = false;
				}
			}
			else
			{
				isWikiLink = false;
			}
			return isWikiLink.Value;
		}
	}

	public int DifferencingLimit
	{
		get
		{
			string fieldAttributeValue = GetFieldAttributeValue("DifferencingLimit");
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
			SetFieldAttributeValue("DifferencingLimit", Convert.ToString(value, CultureInfo.InvariantCulture));
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl => new Microsoft.SharePoint.MobileControls.SPMobileNoteField();

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl => new Microsoft.SharePoint.Mobile.WebControls.SPMobileNoteField();

	[ClientCallableConstraint(FixedId = "NumberOfLinesMaxValue", Type = ClientCallableConstraintType.MaxValue, Value = 1000)]
	[ClientCallableConstraint(FixedId = "NumberOfLinesMinValue", Type = ClientCallableConstraintType.MinValue, Value = 1)]
	[ClientCallable]
	public int NumberOfLines
	{
		get
		{
			if (GetFieldIntValue("NumLines", out var outInt) && outInt > 0 && outInt < 1001)
			{
				return outInt;
			}
			return 6;
		}
		set
		{
			if (value < 1 || value > 1000)
			{
				throw new ArgumentOutOfRangeException();
			}
			SetFieldAttributeValue("NumLines", Convert.ToString(value));
		}
	}

	[ClientCallable]
	public bool AllowHyperlink
	{
		get
		{
			return GetFieldBoolValue("AllowHyperlink");
		}
		set
		{
			SetFieldBoolValue("AllowHyperlink", value);
		}
	}

	[ClientCallable]
	public bool RestrictedMode
	{
		get
		{
			XmlAttributeCollection attributes = base.Node.Attributes;
			XmlNode namedItem = attributes.GetNamedItem("RestrictedMode");
			if (namedItem == null || namedItem.Value == "TRUE" || namedItem.Value == "-1")
			{
				return true;
			}
			return false;
		}
		set
		{
			SetFieldBoolValue("RestrictedMode", value);
		}
	}

	[ClientCallable]
	public bool RichText
	{
		get
		{
			return GetFieldBoolValue("RichText", 10);
		}
		set
		{
			SetFieldBoolValue("RichText", value);
		}
	}

	public virtual SPRichTextMode RichTextMode
	{
		get
		{
			return GetFieldAttributeValue("RichTextMode", 35) switch
			{
				"ThemeHtml" => SPRichTextMode.ThemeHtml, 
				"HtmlAsXml" => SPRichTextMode.HtmlAsXml, 
				"FullHtml" => SPRichTextMode.FullHtml, 
				_ => SPRichTextMode.Compatible, 
			};
		}
		set
		{
			if (value == SPRichTextMode.HtmlAsXml || value == SPRichTextMode.ThemeHtml)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "HtmlAsXmlUnsupported"));
			}
			SetRichTextMode(value);
		}
	}

	public bool IsolateStyles
	{
		get
		{
			return GetFieldBoolValue("IsolateStyles");
		}
		set
		{
			SetFieldBoolValue("IsolateStyles", value);
		}
	}

	internal bool SupportsEmbedding
	{
		get
		{
			if (RichText)
			{
				return RichTextMode == SPRichTextMode.FullHtml;
			}
			return false;
		}
	}

	[ClientCallable]
	public bool AppendOnly
	{
		get
		{
			return GetFieldBoolValue("AppendOnly", 8);
		}
		set
		{
			SetFieldBoolValue("AppendOnly", value);
		}
	}

	[ClientCallable]
	public bool UnlimitedLengthInDocumentLibrary
	{
		get
		{
			return GetFieldBoolValue("UnlimitedLengthInDocumentLibrary");
		}
		set
		{
			SetFieldBoolValue("UnlimitedLengthInDocumentLibrary", value);
		}
	}

	public override bool Sortable => false;

	public override bool Filterable => false;

	public SPFieldMultiLineText(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public SPFieldMultiLineText(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	internal SPFieldMultiLineText(SPFieldCollection fields, int index)
		: base(fields, index)
	{
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override void AnnotateField(XmlNode fieldRefNode)
	{
		base.AnnotateField(fieldRefNode);
		SPField.AddAttributeNode(fieldRefNode, "RichText", RichText ? "TRUE" : "FALSE");
		SPField.AddAttributeNode(fieldRefNode, "AppendOnly", AppendOnly ? "TRUE" : "FALSE");
	}

	public override string GetFieldValueAsText(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		if (RichText)
		{
			return SPHttpUtility.ConvertSimpleHtmlToText(value.ToString(), -1);
		}
		return value.ToString();
	}

	public override string GetFieldValueAsHtml(object value)
	{
		return GetFieldValueAsHtml(value, null);
	}

	public string GetFieldValueAsHtml(object value, SPListItem item)
	{
		using SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
		GetFieldValueAsHtmlInternal(value, item, sPChunkedStringBuffer);
		return sPChunkedStringBuffer.ToString();
	}

	internal void GetFieldValueAsHtmlInternal(object value, SPListItem item, SPChunkedStringBuffer bufOutput)
	{
		if (value != null)
		{
			string text = ((!base.IsXLVWPRendering && !RichText) ? SPHttpUtility.HtmlEncode(value.ToString()) : value.ToString());
			if (WikiLinking)
			{
				ProcessWikiLinksInternal(text, item, bufOutput);
			}
			else
			{
				bufOutput.Append(text);
			}
		}
	}

	public override string GetFieldValueForEdit(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		if (WikiLinking && base.ParentList != null)
		{
			return SPUtility.ConvertHtmlLinkToWikiLink(value.ToString(), base.ParentList);
		}
		if (WikiLinking && SPContext.Current != null && SPContext.Current.List != null)
		{
			return SPUtility.ConvertHtmlLinkToWikiLink(value.ToString(), SPContext.Current.List);
		}
		if (RichText)
		{
			return GetFieldValueAsHtml(value);
		}
		return GetFieldValueAsText(value);
	}

	public override object GetFieldValueForClientRender(SPItem item, SPControlMode mode)
	{
		if (item == null || mode == SPControlMode.Invalid)
		{
			return string.Empty;
		}
		string text = null;
		switch (mode)
		{
		case SPControlMode.New:
			text = GetFieldValueForEdit(DefaultValueTyped);
			break;
		case SPControlMode.Edit:
			text = GetFieldValueForEdit(item[base.InternalName]);
			break;
		default:
		{
			string value = item[base.InternalName] as string;
			if (string.IsNullOrEmpty(value))
			{
				break;
			}
			try
			{
				BaseFieldControl fieldRenderingControl = FieldRenderingControl;
				if (fieldRenderingControl != null)
				{
					fieldRenderingControl.ControlMode = SPControlMode.Display;
					StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
					HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
					fieldRenderingControl.RenderControl(writer);
					text = stringWriter.ToString();
				}
			}
			catch (Exception)
			{
			}
			break;
		}
		}
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return string.Empty;
	}

	public override string GetValidatedString(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		if (WikiLinking && base.ParentList != null)
		{
			uint value2 = (uint)(value.ToString().Length / 1024);
			SQM.SetDpIfMax(SQMDP.DATAID_WIKIPAGESIZE, value2);
			SQM.AddToAvgDp(SQMDP.DATAID_WIKIPAGESIZEAVG, value2);
			string text = value.ToString();
			if (RichText)
			{
				text = RichTextField.RemoveRteCursor(text);
			}
			return SPUtility.ConvertWikiLinkToHtmlLink(text, base.ParentList);
		}
		return value.ToString();
	}

	public string ProcessWikiLinks(string input, SPListItem item)
	{
		using SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
		ProcessWikiLinksInternal(input, item, sPChunkedStringBuffer);
		return sPChunkedStringBuffer.ToString();
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "a1ff5589-a86b-4def-a230-952b687944bd", "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	internal void ProcessWikiLinksInternal(string input, SPListItem item, SPChunkedStringBuffer output)
	{
		if (item == null)
		{
			SPContext current = SPContext.Current;
			if (current == null)
			{
				output.Append(input);
				return;
			}
			item = current.ListItem;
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
		string value;
		bool flag;
		if (parentList != null)
		{
			value = parentList.RootFolder.ServerRelativeUrl;
			flag = SPBaseType.DocumentLibrary == parentList.BaseType || SPListTemplateType.DiscussionBoard == parentList.BaseTemplate;
		}
		else
		{
			value = null;
			flag = false;
		}
		string[] array = SPWikiUtility.RegexWikiLinkV4Split.Split(input);
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			bool flag2 = false;
			bool flag3 = false;
			string text3 = null;
			string text4 = null;
			string str = null;
			string text5 = null;
			Match match = SPWikiUtility.RegexWikiLinkV4Match.Match(text2);
			if (match.Success)
			{
				text3 = match.Groups["url"].Value;
				string value2 = match.Groups["idData"].Value;
				text5 = value2;
				value2 = value2.Replace("&#58;", ":");
				int num = value2.IndexOf(':');
				if (num >= 0)
				{
					value2 = value2.Substring(num + 1);
				}
				num = value2.IndexOf(':');
				if (num >= 0)
				{
					text4 = value2.Substring(0, num);
					value2 = value2.Substring(num + 1);
				}
				num = value2.IndexOf('|');
				if (num >= 0)
				{
					value2.Substring(0, num);
					value2 = value2.Substring(num + 1);
				}
				str = web.Request.DecodeEntities(value2);
				string value3 = match.Groups["linkClass"].Value;
				flag3 = 0 == string.Compare(value3, "ms-missinglink", StringComparison.InvariantCultureIgnoreCase);
				if (!flag3)
				{
					str = match.Groups["display"].Value;
				}
				flag2 = true;
			}
			else
			{
				Match match2 = SPWikiUtility.RegexWikiLinkV3Match.Match(text2);
				if (match2.Success)
				{
					text3 = match2.Groups["url"].Value;
					str = match2.Groups["display"].Value;
					string value4 = match2.Groups["linkClass"].Value;
					flag3 = 0 == string.Compare(value4, "ms-missinglink", StringComparison.InvariantCultureIgnoreCase);
					flag2 = true;
				}
			}
			if (flag2)
			{
				string str2 = text3;
				text3 = HttpUtility.UrlDecode(text3);
				text3 = web.Request.DecodeEntities(text3);
				if (!flag3 && flag && !string.IsNullOrEmpty(value) && text3.StartsWith(value, StringComparison.InvariantCultureIgnoreCase))
				{
					output.Append(text2);
					continue;
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(text);
				stringBuilder.Append("/" + SPUtility.GetLayoutsFolder(web) + "/WikiRedirect.aspx?");
				stringBuilder.Append("url");
				stringBuilder.Append('=');
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text3));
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
				if (!string.IsNullOrEmpty(text4))
				{
					stringBuilder.Append("&");
					stringBuilder.Append("keyword");
					stringBuilder.Append('=');
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text4));
				}
				string urlToEncode = stringBuilder.ToString();
				urlToEncode = SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter: false);
				stringBuilder = null;
				output.Append("<a");
				if (!string.IsNullOrEmpty(text5))
				{
					output.Append(" id=\"");
					output.Append(text5);
					output.Append("\"");
				}
				output.Append(" class=\"");
				output.Append(flag3 ? "ms-missinglink" : "ms-wikilink");
				output.Append("\"");
				if (SPContext.Current != null && SPContext.Current.IsPopUI)
				{
					output.Append(" href=\"");
					output.Append(SPHttpUtility.HtmlEncode(urlToEncode));
					output.Append("\">");
				}
				else
				{
					output.Append(" href=\"");
					output.Append(str2);
					output.Append("\" onclick=\"OpenPopUpPage('");
					output.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(urlToEncode));
					output.Append("'); return false;\">");
				}
				output.Append(str);
				output.Append("</a>");
			}
			else
			{
				output.Append(text2);
			}
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected void SetRichTextMode(SPRichTextMode mode)
	{
		SetFieldAttributeValue("RichTextMode", mode switch
		{
			SPRichTextMode.ThemeHtml => "ThemeHtml", 
			SPRichTextMode.HtmlAsXml => "HtmlAsXml", 
			SPRichTextMode.FullHtml => "FullHtml", 
			_ => "Compatible", 
		});
	}

	internal override bool IsOperationSupported(SPDataCompOp op)
	{
		if (op != SPDataCompOp.BeginsWith && op != SPDataCompOp.Contains && op != SPDataCompOp.IsNull)
		{
			return op == SPDataCompOp.IsNotNull;
		}
		return true;
	}

	public override object ValidateAndParseValue(SPListItem item, string value)
	{
		CheckRequiredValue(value);
		if (!UnlimitedLengthInDocumentLibrary && SPUtility.InvalidLengthForDocumentLibrary(base.ParentList, value))
		{
			throw new SPFieldValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "InputLengthGreaterThanMaxLength", 255L));
		}
		if (RichText)
		{
			if (base.Required && SPUtility.IsEmptyRichText(value))
			{
				throw new SPFieldValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingRequiredField"));
			}
			if (!string.IsNullOrEmpty(value) && SPContext.Current != null && SPContext.Current.Web != null)
			{
				SPStringCallback sPStringCallback = new SPStringCallback();
				SPContext.Current.Web.Request.GetSafeHtml(value, SupportsEmbedding, (ISPDataCallback)(object)sPStringCallback);
				value = sPStringCallback.StringResult;
			}
		}
		return ParseValue(item, value);
	}

	public override Dictionary<string, object> GetJsonClientFormFieldSchema(SPControlMode mode)
	{
		if (m_fieldSchema == null)
		{
			m_fieldSchema = base.GetJsonClientFormFieldSchema(mode);
			m_fieldSchema["RichText"] = RichText;
			m_fieldSchema["AppendOnly"] = AppendOnly;
			m_fieldSchema["RichTextMode"] = RichTextMode;
			m_fieldSchema["NumberOfLines"] = NumberOfLines;
			m_fieldSchema["AllowHyperlink"] = AllowHyperlink;
			m_fieldSchema["RestrictedMode"] = RestrictedMode;
			m_fieldSchema["ScriptEditorAdderId"] = ScriptEditorWebPart.WebPartAdderId;
		}
		return m_fieldSchema;
	}
}
