using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Query;
using Microsoft.Office.Access.Server.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server;

public class FormPageWriter : StringWriter
{
	internal const string SubformPlaceHolderId = "accsrv_placeholder";

	private const int MaxPageSize = 100;

	private string m_formName;

	private string m_formUniqueToken;

	private string m_webRelativeUrl;

	private string m_layoutsFolderRelativeUrl;

	private int m_lcid;

	private XmlElement m_formNode;

	private XmlNode m_dataNode;

	private XmlNamespaceManager m_manager;

	private XamlParser m_parser;

	private SchemaFields m_fields;

	private SharedDataBaseInfo m_dbi;

	private int m_pageSize;

	private bool m_hasNavigationButtons;

	private SPWeb m_web;

	private SPFolder m_accessServicesFolder;

	private StaticControlInfo m_formControlInfo;

	private Dictionary<string, Style> m_styles;

	private Dictionary<string, XmlNode> m_styledNodes;

	private string m_altBgndStyle;

	private string m_webImageClusterUrl;

	internal XmlNamespaceManager NamespaceManager => m_manager;

	internal SPFolder AccessServicesFolder => m_accessServicesFolder;

	internal XmlElement FormXml => m_formNode;

	internal string FormName => m_formName;

	internal string FormUniqueToken => m_formUniqueToken;

	internal string AlternateBackgroundStyle => m_altBgndStyle;

	internal string WebRelativeFormUrl => m_webRelativeUrl;

	internal SPWeb Web => m_web;

	internal SchemaFields Fields => m_fields;

	internal SharedDataBaseInfo DBInfo => m_dbi;

	internal bool HasNavigationButtons
	{
		get
		{
			if (m_hasNavigationButtons)
			{
				return m_fields != null;
			}
			return false;
		}
	}

	internal Dictionary<string, Style> Styles
	{
		get
		{
			EnsureStyles();
			return m_styles;
		}
	}

	private bool IsBoundForm
	{
		get
		{
			if (!string.IsNullOrEmpty(m_dbi.SelectCommand))
			{
				return m_fields != null;
			}
			return false;
		}
	}

	private XamlParser Parser => m_parser;

	private StaticControlInfo FormControlInfo
	{
		get
		{
			if (m_formControlInfo == null && Parser.ControlList != null)
			{
				m_formControlInfo = Parser.ControlList[Parser.FormControlName.ToUpperInvariant()];
			}
			return m_formControlInfo;
		}
	}

	internal FormPageWriter(SPWeb web, XmlDocument formXml, MSysAsoItem item, SPFolder accessServicesFolder)
		: base(CultureInfo.InvariantCulture)
	{
		if (formXml == null)
		{
			throw new ArgumentException("FormXml parameter is null in the RunWriter method.");
		}
		m_accessServicesFolder = accessServicesFolder;
		m_formName = item.Name;
		m_formUniqueToken = "f" + item.ID.ToString(CultureInfo.InvariantCulture);
		m_webRelativeUrl = GetWebRelativeUrl(m_accessServicesFolder, AccessServerObjectType.Form, m_formName);
		m_layoutsFolderRelativeUrl = web.ServerRelativeUrl + "/" + SPUtility.GetLayoutsFolder(web.Site);
		m_lcid = web.Locale.LCID;
		m_web = web;
		m_manager = new XmlNamespaceManager(formXml.NameTable);
		m_manager.AddNamespace("d", "http://schemas.microsoft.com/client/2009/11");
		m_manager.AddNamespace("axl", "http://schemas.microsoft.com/office/accessservices/2009/11/application");
		m_manager.AddNamespace("a", "http://schemas.microsoft.com/office/accessservices/2009/11/forms");
		m_manager.AddNamespace("x", "http://schemas.microsoft.com/winfx/2009/04/xaml");
		m_manager.PushScope();
		m_formNode = formXml.SelectSingleNode("/axl:View/a:Form", m_manager) as XmlElement;
		m_dataNode = formXml.SelectSingleNode("/axl:View/axl:Data", m_manager);
		if (m_formNode == null)
		{
			throw new XmlException("Form XML to Aspx code conversion process failed - unable to find Form node in xaml.");
		}
		XmlAttribute xmlAttribute = m_formNode.Attributes["PageSize"];
		if (xmlAttribute != null)
		{
			m_pageSize = int.Parse(xmlAttribute.Value, CultureInfo.InvariantCulture);
		}
		if (m_pageSize < 1)
		{
			m_pageSize = 1;
		}
		if (m_pageSize > 100)
		{
			m_pageSize = 100;
		}
		xmlAttribute = m_formNode.Attributes["NavigationButtons"];
		if (xmlAttribute != null)
		{
			m_hasNavigationButtons = bool.Parse(xmlAttribute.Value);
		}
		else
		{
			m_hasNavigationButtons = true;
		}
		xmlAttribute = m_formNode.Attributes["WebImageCluster"];
		if (xmlAttribute != null)
		{
			m_webImageClusterUrl = "url(\"" + SPHttpUtility.UrlPathEncode(m_layoutsFolderRelativeUrl, false) + "/accsrv/resource.aspx" + "?" + "Resource" + "=" + SPHttpUtility.UrlKeyValueEncode(xmlAttribute.Value) + "&" + "type" + "=" + "cluster" + "\")";
		}
		XmlNodeList xmlNodeList = m_formNode.SelectNodes("//*[@Style]", m_manager);
		m_styledNodes = new Dictionary<string, XmlNode>(xmlNodeList.Count);
		Regex regex = new Regex("^\\{StaticResource (\\w+)\\}$");
		foreach (XmlNode item2 in xmlNodeList)
		{
			XmlAttribute xmlAttribute2 = item2.Attributes["Style"];
			string value = regex.Match(xmlAttribute2.Value).Groups[1].Value;
			if (!m_styledNodes.ContainsKey(value))
			{
				m_styledNodes[value] = item2;
			}
			xmlAttribute2.Value = m_formUniqueToken + "_" + value;
		}
		xmlNodeList = m_formNode.SelectNodes("//*[@StyleSelected]", m_manager);
		foreach (XmlNode item3 in xmlNodeList)
		{
			XmlAttribute xmlAttribute3 = item3.Attributes["StyleSelected"];
			xmlAttribute3.Value = m_formUniqueToken + "_" + regex.Match(xmlAttribute3.Value).Groups[1].Value;
		}
		xmlNodeList = m_formNode.SelectNodes("//*[@StyleHover]", m_manager);
		foreach (XmlNode item4 in xmlNodeList)
		{
			XmlAttribute xmlAttribute4 = item4.Attributes["StyleHover"];
			xmlAttribute4.Value = m_formUniqueToken + "_" + regex.Match(xmlAttribute4.Value).Groups[1].Value;
		}
		ParseDataNode(web);
		EnsureStyles();
		m_parser = new XamlParser(this, m_lcid);
		UpdateFormStyles();
	}

	internal static string GetWebRelativeUrl(SPFolder accessServicesFolder, AccessServerObjectType type, string objectName)
	{
		string folderUrl = GetFolderUrl(accessServicesFolder, type);
		StringBuilder stringBuilder = new StringBuilder("/", folderUrl.Length + objectName.Length + 1);
		stringBuilder.Append(folderUrl);
		stringBuilder.Append('/');
		stringBuilder.Append(objectName);
		return stringBuilder.ToString();
	}

	internal string EnsureUniqueStyleName(string baseName)
	{
		string text = (baseName = m_formUniqueToken + baseName);
		int num = 0;
		while (m_styles.ContainsKey(text))
		{
			num++;
			text = baseName + num.ToString(CultureInfo.InvariantCulture);
		}
		return text;
	}

	internal static string GetCompilationFailureHtml(uint uiLcid, StringManager.StringId stringId)
	{
		string format = "<%@ Page Language=\"C#\" Inherits=\"Microsoft.Office.Access.Server.UI.FormPageBase\" Debug=\"true\"%>\r\n\t\t\t\t<%@ Register tagprefix=\"Acc\" namespace=\"Microsoft.Office.Access.Server.UI\" Assembly=\"Microsoft.Office.Access.Server.UI{2}\" %>\r\n\t\t\t\t<!DOCTYPE HTML PUBLIC \"-//W3C//DTD XHTML 1.0 Strict//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd\">\r\n\t\t\t\t<body><Acc:SubformPlaceHolder id=\"{1}\" CompilationFailure=\"True\" {7}runat=\"server\">{0}<br />\r\n\t\t\t\t<a href=\"/{4}/help.aspx?Lcid={5}&Key={6}&ShowNav=true\">{3}</a></Acc:SubformPlaceHolder></body>";
		return string.Format(CultureInfo.InvariantCulture, format, StringManager.GetString(stringId, StringManager.EncodingType.NoEncoding), "accsrv_placeholder", ", Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", StringManager.GetString(StringManager.StringId.HelpText_Generic, StringManager.EncodingType.NoEncoding), SPUtility.ContextLayoutsFolder, uiLcid, "WSSEndUser_ASGeneric", "");
	}

	internal void WriteAspx()
	{
		GetStringBuilder().Length = 0;
		OutputHeading();
		if (Parser.FormType == FormType.Datasheet)
		{
			string arg = "accsrv_content";
			StringBuilder stringBuilder = new StringBuilder("class=\"frm-dft");
			if (Parser.ControlList != null)
			{
				string style = FormControlInfo.Style;
				if (style != null)
				{
					stringBuilder.Append(" ");
					stringBuilder.Append(style);
				}
			}
			stringBuilder.Append("\" ");
			stringBuilder.Append("style=\"");
			XmlAttribute xmlAttribute = m_formNode.Attributes["Width"];
			if (xmlAttribute != null)
			{
				stringBuilder.AppendFormat("width:{0};", xmlAttribute.Value);
			}
			xmlAttribute = m_formNode.Attributes["Height"];
			stringBuilder.AppendFormat("height:{0};", (xmlAttribute != null) ? xmlAttribute.Value : "100%");
			stringBuilder.Append("\"");
			Write("<div id=\"{0}\" {1}></div>", arg, stringBuilder.ToString());
			Write("<Acc:AccessBootstrap Formtype=\"Datasheet\" ContentId=\"{0}\" runat=\"server\"/></form></body></html>", arg);
		}
		else
		{
			OutputDFWP();
		}
	}

	internal void WriteJscript()
	{
		GetStringBuilder().Length = 0;
		ICollection<StaticControlInfo> collection = null;
		StaticControlInfo[] array = null;
		FieldSchema[] array2 = null;
		if (Parser.Macros != null)
		{
			Write(Parser.Macros.ToString());
		}
		if (Parser.ControlList != null)
		{
			array = new StaticControlInfo[Parser.ControlList.Values.Count];
			array[0] = FormControlInfo;
			Parser.ControlList.Remove(Parser.FormControlName.ToUpperInvariant());
			collection = Parser.ControlList.Values;
			if (Parser.ControlEventBindings != null)
			{
				if (Parser.ControlEventBindings.TryGetValue("Form", out var value))
				{
					FormControlInfo.EventBindings = value.ToArray();
				}
				foreach (StaticControlInfo item in collection)
				{
					if (Parser.ControlEventBindings.TryGetValue(item.Name, out value))
					{
						item.EventBindings = value.ToArray();
					}
				}
			}
			collection.CopyTo(array, 1);
		}
		if (Parser.SchemaList != null)
		{
			if (Parser.SchemaList != null && !string.IsNullOrEmpty(m_dbi.SelectCommand))
			{
				QueryProcessor queryProcessor = new QueryProcessor(m_web, new MSysAso(m_web));
				foreach (FieldSchema value2 in Parser.SchemaList.Values)
				{
					IEnumerable<SchemaField> dependentFields = queryProcessor.GetDependentFields(m_dbi.OriginalCommand ?? m_dbi.SelectCommand, value2.ColumnName);
					if (dependentFields == null)
					{
						continue;
					}
					List<int> list = new List<int>(Parser.SchemaList.Count);
					foreach (SchemaField item2 in dependentFields)
					{
						if (Parser.SchemaList.ContainsKey(item2.DisplayName))
						{
							FieldSchema fieldSchema = Parser.SchemaList[item2.DisplayName];
							list.Add(fieldSchema.InternalIndex);
						}
					}
					if (list.Count > 0)
					{
						value2.DependentFields = new int[list.Count];
						list.CopyTo(value2.DependentFields);
					}
				}
			}
			array2 = new FieldSchema[Parser.SchemaList.Count];
			Parser.SchemaList.Values.CopyTo(array2, 0);
		}
		string arg = new StaticFormBootstrap((int)Parser.FormType, m_dbi, array, array2, m_pageSize).ToJSON(new List<Type>
		{
			typeof(ComboInfo),
			typeof(LabelControlInfo),
			typeof(NavControlInfo),
			typeof(NavTabInfo),
			typeof(TabControlInfo),
			typeof(Expression)
		});
		Write("function __register{2}(){{ Access.AccessApplication.registerFormBootstrap('{0}', {1});return '{0}';}}\r\n", SPHttpUtility.EcmaScriptStringLiteralEncode(m_formName), arg, m_formUniqueToken);
		Write("if (Access.AccessApplication.get_loaded()){{__register{0}();}}\nelse\n{{Access.AccessApplication.set_preloadedFormCallback(__register{0});}}\n", m_formUniqueToken);
	}

	internal void WriteCss()
	{
		GetStringBuilder().Length = 0;
		using CssTextWriter cssTextWriter = new CssTextWriter(this);
		ArrayList arrayList = ProcessStyles();
		foreach (Style item in arrayList)
		{
			string text = "." + item.Name;
			if (item.UsesAnchor)
			{
				cssTextWriter.WriteBeginRuleset(text, "a" + text);
			}
			else
			{
				cssTextWriter.WriteBeginRuleset(text);
			}
			foreach (KeyValuePair<string, Attribute> attribute in item.Attributes)
			{
				Attribute value = attribute.Value;
				if (value.ThemedColor != null)
				{
					cssTextWriter.WriteThemedColor(value.ThemedColor, value.ThemedTint, value.ThemedShade);
				}
				if (value.ThemedFont != null)
				{
					cssTextWriter.WriteThemedFont(value.ThemedFont);
				}
				if (string.Equals(value.Name, "text-align", StringComparison.Ordinal) && string.Equals(value.Value, "general", StringComparison.OrdinalIgnoreCase))
				{
					cssTextWriter.WriteDeclaration(value.Name, FormControlInfo.RTL ? "right" : "left");
				}
				else
				{
					cssTextWriter.WriteDeclaration(value.Name, value.Value);
				}
			}
			cssTextWriter.WriteEndRuleset();
		}
	}

	internal void GenerateQueries(FormObjectHandler handler)
	{
		if (IsBoundForm)
		{
			try
			{
				string selectCommand = GenerateFormQueries(handler);
				DBInfo.OriginalCommand = DBInfo.SelectCommand;
				DBInfo.SelectCommand = selectCommand;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1701131062u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Unexpected, "FormPageWriter.GenerateQueries: Unable to create saved query for form.  Exception occurred: {0}.  Original query: {1}.", ex, DBInfo.SelectCommand);
			}
		}
		if (Parser.ControlList == null)
		{
			return;
		}
		int queryCount = 0;
		foreach (StaticControlInfo value in Parser.ControlList.Values)
		{
			if (value.Type != ControlType.ComboBox && value.Type != ControlType.ListBox)
			{
				continue;
			}
			ComboInfo comboInfo = value as ComboInfo;
			if (comboInfo.SourceType == RowSourceType.Query && comboInfo.ProjectedFields != null && comboInfo.ProjectedFields.Count > 0 && comboInfo.Restriction == null)
			{
				try
				{
					string rowSource = handler.GenerateSystemQuery(comboInfo.RowSource, m_formName, comboInfo.ProjectedFields, ref queryCount, isComboBox: true);
					comboInfo.RowSource = rowSource;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1701131063u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Unexpected, "FormPageWriter.GenerateQueries: Unable to create saved query for combobox.  Exception occurred: {0}.  Original query: {1}.", ex2, comboInfo.RowSource);
				}
			}
		}
	}

	private string GenerateFormQueries(FormObjectHandler handler)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Invalid comparison between Unknown and I4
		string result = null;
		string selectCommand = DBInfo.SelectCommand;
		ULS.SendTraceTag(1701131065u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Verbose, "FormPageWriter.GenerateFormQueries: Generating system queries for form '{0}'.", m_formName);
		List<string> list = new List<string>(Fields.Count);
		list.AddRange(Parser.SchemaList.Keys);
		foreach (SchemaField field in Fields)
		{
			if ((int)field.Type == 7 && !Parser.SchemaList.ContainsKey(field.DisplayName))
			{
				list.Add(field.DisplayName);
			}
		}
		ULS.SendTraceTag(1701131105u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Verbose, "FormPageWriter.GenerateFormQueries: Projected {0} fields out of a possible {1}.", list.Count, Fields.Count);
		int queryCount = 0;
		if (list.Count > 0)
		{
			result = handler.GenerateSystemQuery(selectCommand, m_formName, list, ref queryCount, isComboBox: false);
		}
		return result;
	}

	private void OutputHeading()
	{
		Write("<%@ Page Language=\"C#\" Inherits=\"Microsoft.Office.Access.Server.UI.FormPageBase\" Debug=\"true\"%>\r\n\t\t\t\t<%@ Register Tagprefix=\"SharePoint\" Namespace=\"Microsoft.SharePoint.WebControls\" Assembly=\"Microsoft.SharePoint{0}\" %>\r\n\t\t\t\t<%@ Register Tagprefix=\"Utilities\" Namespace=\"Microsoft.SharePoint.Utilities\" Assembly=\"Microsoft.SharePoint{0}\" %> \r\n\t\t\t\t<%@ Import Namespace=\"Microsoft.SharePoint\" %>\r\n\t\t\t\t<%@ Import Namespace=\"Microsoft.Office.Access.Server.UI\" %>\r\n\t\t\t\t<%@ Register Tagprefix=\"WebPartPages\" Namespace=\"Microsoft.SharePoint.WebPartPages\" Assembly=\"Microsoft.SharePoint{0}\" %>\r\n\t\t\t\t<%@ Register tagprefix=\"Acc\" namespace=\"Microsoft.Office.Access.Server.UI\" Assembly=\"Microsoft.Office.Access.Server.UI{0}\" %>\r\n\t\t\t\t<%@ Register tagprefix=\"accsrv\" namespace=\"Microsoft.Office.Access.Server.Data\" Assembly=\"Microsoft.Office.Access.Server.Application{0}\" %>\r\n\t\t\t\t<!DOCTYPE HTML PUBLIC \"-//W3C//DTD XHTML 1.0 Strict//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd\">\r\n\t\t\t\t<html style=\"height:100%;\">\r\n\t\t\t\t<head runat=\"server\">\r\n\t\t\t\t\t<meta http-equiv=\"X-UA-Compatible\" content=\"IE=8\" />\r\n\t\t\t\t\t<title>{1}</title>\r\n\t\t\t\t\t<SharePoint:CssLink runat=\"server\" Alternate=\"true\"/>\r\n\t\t\t\t\t<SharePoint:CssRegistration Name=\"minimalv4.css\" runat=\"server\" />\r\n\t\t\t\t\t<SharePoint:CssRegistration Name=\"layouts.css\" runat=\"server\" />\r\n\t\t\t\t\t<SharePoint:ScriptLink name=\"core.js\" Localizable=\"{4}\" defer=\"true\" runat=\"server\"/>\r\n\t\t\t\t\t<Acc:ScriptIncludes FormCode=\"{2}\" DataSheetPage=\"{3}\" runat=\"server\"/>\r\n\t\t\t\t</head>\r\n\t\t\t\t<body style=\"height:100%;\">\r\n\t\t\t\t<form runat=\"server\" style=\"height:100%;\">\r\n\t\t\t\t<SharePoint:HtcMenuClientFiles runat=\"server\"/>\r\n\t\t\t\t<div id=\"notificationArea\" class=\"s4-noti\"></div>\r\n\t\t\t\t<asp:ScriptManager id=\"ScriptManager\" runat=\"server\" EnableHistory=\"true\" EnablePageMethods=\"false\" EnablePartialRendering=\"false\"  EnableScriptGlobalization=\"false\" EnableScriptLocalization=\"true\"/>\r\n\t\t\t\t<SharePoint:FormDigest runat=server/>", ", Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", SPHttpUtility.HtmlEncode(string.IsNullOrEmpty(m_formControlInfo.Caption) ? m_formControlInfo.Name : m_formControlInfo.Caption), m_webRelativeUrl + ".js", Parser.FormType == FormType.Datasheet, (m_web.Site.CompatibilityLevel < 15).ToString());
	}

	private void OutputDFWP()
	{
		string arg = "true";
		Write("<Acc:SubformPlaceHolder name=\"content\" id=\"{2}\" runat=\"server\" style=\"height:100%;\">\r\n\t\t\t\t<WebPartPages:DataFormWebPart runat=\"server\" IsIncluded=\"True\" FrameType=\"None\" NoDefaultStyle=\"TRUE\" ViewFlag=\"0\" Title=\"\" \r\n\t\t\t\tid=\"{1}\" pagesize=\"20\" SuppressWebPartChrome=\"true\" XslLink=\"/" + SPUtility.GetLayoutsFolder(m_web.Site) + "/accsrv/formxml.xsl\" CacheXslStorage=\"{0}\">", arg, XmlConvert.EncodeLocalName(m_formUniqueToken), "accsrv_placeholder");
		OutputDataSource();
		OutputDataFields();
		OutputParameters();
		EnsureStyles();
		XmlNode xmlNode = m_formNode.SelectSingleNode("a:Form.Resources", m_manager);
		xmlNode?.ParentNode.RemoveChild(xmlNode);
		Write("<XmlDefinition>{0}</XmlDefinition></WebPartPages:DataFormWebPart></Acc:SubformPlaceHolder></form></body></html>", m_formNode.OuterXml);
	}

	private void OutputDataSource()
	{
		if (string.IsNullOrEmpty(m_dbi.SelectCommand))
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList aggregateExpressions = Parser.AggregateExpressions;
		foreach (string item in aggregateExpressions)
		{
			stringBuilder.Append("<accsrv:AggregateExpression Expression=\"" + item + "\"/>");
		}
		Write("<DataSources>\r\n\t\t\t\t\t<accsrv:AccessServicesDataSource ID=\"ASDataSource\" SelectCommand=\"{0}\" runat=\"server\">\r\n\t\t\t\t\t\t<SelectParameters>\r\n\t\t\t\t\t\t\t<asp:Parameter Name=\"{1}\" type=\"String\" DefaultValue=\"{2}\"/>\r\n\t\t\t\t\t\t\t<Acc:AccessParameter name=\"{3}\" type=\"String\" querystringfield=\"{4}\" DefaultValue = \"{5}\"/>\r\n\t\t\t\t\t\t\t<Acc:AccessParameter name=\"{6}\" type=\"String\" querystringfield=\"{7}\" DefaultValue = \"{8}\"/>\r\n\t\t\t\t\t\t\t<Acc:AccessParameter name=\"{9}\" type=\"String\" querystringfield=\"{10}\"/>\r\n\t\t\t\t\t\t\t<Acc:AccessParameter name=\"{11}\" type=\"Int32\" querystringfield=\"{12}\" DefaultValue=\"1\"/>\r\n\t\t\t\t\t\t\t<Acc:AccessParameter name=\"{13}\" type=\"String\"/>\r\n\t\t\t\t\t\t</SelectParameters>\r\n\t\t\t\t\t\t<AggregateExpressions>{14}\r\n\t\t\t\t\t\t</AggregateExpressions>\r\n\t\t\t\t\t</accsrv:AccessServicesDataSource>\r\n\t\t\t\t\t</DataSources>", SPHttpUtility.HtmlEncode(m_dbi.SelectCommand), "AccSrv_maximumrows", m_pageSize, "AccSrv_Where", "Where", m_dbi.DataEntry ? "=0=1" : m_dbi.Restriction, "AccSrv_Ordering", "Ordering", m_dbi.Ordering, "AccSrv_DataMode", "DataMode", "AccSrv_Page", "Page", "AccSrv_sessionid", stringBuilder.ToString());
	}

	private void OutputDataFields()
	{
		if (Parser.DataFields != null)
		{
			Write(Parser.DataFields.ToString());
		}
	}

	private void OutputParameters()
	{
		Write("\r\n\t\t\t\t<ParameterBindings>\r\n \t\t\t\t\t<ParameterBinding Name=\"Assembly\" Location=\"None\" DefaultValue=\"Microsoft.Office.Access.Server.UI{0}\"/>\r\n\t\t\t\t\t<ParameterBinding Name=\"PageSize\" Location=\"None\" DefaultValue=\"{1}\"/>\r\n\t\t\t\t\t<ParameterBinding Name=\"NavigationButtons\" Location=\"None\" DefaultValue=\"{2}\"/>\r\n\t\t\t\t\t<ParameterBinding Name=\"SuiBottomControlInfoId\" Location=\"None\" DefaultValue=\"{3}\"/>\r\n\t\t\t\t</ParameterBindings>", ", Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", m_pageSize, HasNavigationButtons ? "TRUE" : "FALSE", Parser.SuiBottomControlInfoId);
	}

	private static string GetFolderUrl(SPFolder accessServicesFolder, AccessServerObjectType type)
	{
		return type switch
		{
			AccessServerObjectType.Form => accessServicesFolder.SubFolders["Forms"].Url, 
			AccessServerObjectType.Report => accessServicesFolder.SubFolders["Reports"].Url, 
			_ => throw new ArgumentException("FormPageWriter.GetFolderUrl - unexpected type argument."), 
		};
	}

	private void ParseDataNode(SPWeb web)
	{
		m_dbi = new SharedDataBaseInfo();
		if (m_dataNode == null)
		{
			return;
		}
		XmlAttribute xmlAttribute = m_dataNode.Attributes["AllowEdits"];
		m_dbi.AllowEdits = xmlAttribute == null || bool.Parse(xmlAttribute.Value);
		xmlAttribute = m_dataNode.Attributes["AllowAdditions"];
		m_dbi.AllowAdditions = xmlAttribute == null || bool.Parse(xmlAttribute.Value);
		xmlAttribute = m_dataNode.Attributes["AllowDeletions"];
		m_dbi.AllowDeletions = xmlAttribute == null || bool.Parse(xmlAttribute.Value);
		xmlAttribute = m_dataNode.Attributes["DataEntry"];
		m_dbi.DataEntry = xmlAttribute != null && bool.Parse(xmlAttribute.Value);
		XmlNode xmlNode = m_dataNode.SelectSingleNode("axl:Restriction", m_manager);
		if (xmlNode != null)
		{
			m_dbi.Restriction = xmlNode.InnerText;
		}
		xmlNode = m_dataNode.SelectSingleNode("axl:Ordering", m_manager);
		if (xmlNode != null)
		{
			m_dbi.Ordering = xmlNode.InnerText;
		}
		if ((xmlNode = m_dataNode.SelectSingleNode("axl:RecordSource", m_manager)) != null)
		{
			m_dbi.SelectCommand = xmlNode.InnerXml;
		}
		if (xmlNode != null)
		{
			using (AccessServicesDataSource accessServicesDataSource = new AccessServicesDataSource(web))
			{
				accessServicesDataSource.SelectCommand = m_dbi.SelectCommand;
				m_fields = accessServicesDataSource.GetSchemaFields();
			}
		}
	}

	private ArrayList ProcessStyles()
	{
		ArrayList arrayList = new ArrayList(Styles.Count);
		if (Parser.ControlList != null)
		{
			ArrayList[] array = new ArrayList[6]
			{
				arrayList,
				new ArrayList(m_styles.Count),
				new ArrayList(m_styles.Count / 3),
				new ArrayList(m_styles.Count / 3),
				new ArrayList(m_styles.Count / 3),
				new ArrayList(m_styles.Count / 3)
			};
			foreach (StaticControlInfo item in Parser.ControlList.Values.Where((StaticControlInfo nav) => nav.Type == ControlType.NavigationControl || nav.Type == ControlType.NavigationButton || nav.Type == ControlType.TabControl || nav.Type == ControlType.TabItem || nav.Type == ControlType.Button))
			{
				string[] array2 = ((item.Type != ControlType.Button) ? new string[6] { item.Style, item.BaseStyle, item.StyleSelected, item.BaseStyleSelected, item.StyleHover, item.BaseStyleHover } : new string[6] { item.Style, item.BaseStyle, item.StyleHover, item.BaseStyleHover, item.StyleSelected, item.BaseStyleSelected });
				int num = 0;
				string[] array3 = array2;
				foreach (string text in array3)
				{
					if (text != null)
					{
						string[] array4 = text.Trim().Split(' ');
						if (array4.Length > 0 && m_styles.TryGetValue(array4[0], out var value))
						{
							m_styles.Remove(array4[0]);
							if (item.Type == ControlType.NavigationControl || item.Type == ControlType.TabControl)
							{
								array[num].Insert(0, value);
							}
							else
							{
								array[num].Add(value);
							}
						}
					}
					num++;
				}
			}
			for (int num3 = 1; num3 < array.Length; num3++)
			{
				arrayList.AddRange(array[num3]);
			}
		}
		arrayList.AddRange(m_styles.Values);
		return arrayList;
	}

	private void EnsureStyles()
	{
		if (m_styles != null)
		{
			return;
		}
		XmlNodeList xmlNodeList = m_formNode.SelectNodes("a:Form.Resources/d:Style", m_manager);
		m_styles = new Dictionary<string, Style>(xmlNodeList.Count);
		foreach (XmlNode item in xmlNodeList)
		{
			Style style2 = Style.ProcessStyleNode(item, m_manager, m_formUniqueToken, m_webImageClusterUrl);
			m_styles[style2.Name] = style2;
		}
		XmlAttribute xmlAttribute = m_formNode.Attributes["AlternateBackground"];
		if (xmlAttribute != null)
		{
			m_altBgndStyle = EnsureUniqueStyleName("alt-bgnd");
			Style style3 = Style.CreateStyle(m_altBgndStyle, "background-color", xmlAttribute.Value);
			m_styles[style3.Name] = style3;
			xmlAttribute.Value = m_altBgndStyle;
		}
	}

	private void UpdateFormStyles()
	{
		EnsureStyles();
		if (FormControlInfo == null)
		{
			return;
		}
		Style style = Style.CreateFormStyle(EnsureUniqueStyleName("base"), FormControlInfo, m_layoutsFolderRelativeUrl);
		if (style.Attributes.Count > 0)
		{
			m_styles[style.Name] = style;
			StaticControlInfo formControlInfo = FormControlInfo;
			formControlInfo.Style = formControlInfo.Style + " " + style.Name;
			m_formNode.SetAttribute("Style", FormControlInfo.Style);
		}
		if (FormControlInfo.RTL)
		{
			style = Style.CreateStyle(EnsureUniqueStyleName("dft"), "direction", "rtl");
			m_styles[style.Name] = style;
		}
		foreach (StaticControlInfo item in Parser.ControlList.Values.Where((StaticControlInfo ctrl) => ctrl != FormControlInfo && ctrl.Type != ControlType.Field && ctrl.Type != ControlType.PageInfo))
		{
			if (item.Disabled && !item.Locked && item.Type != ControlType.TabItem)
			{
				item.Style += " acc-disabled";
			}
			if (item.ReadingOrder == "RightToLeft")
			{
				item.Style += " acc-rtl";
			}
			else if (item.ReadingOrder == "LeftToRight")
			{
				item.Style += " acc-ltr";
			}
			else if (FormControlInfo.RTL)
			{
				item.Style = item.Style + " " + style.Name;
			}
			else if (!item.Disabled)
			{
				continue;
			}
			item.SetAttribute("Style", item.Style);
		}
	}
}
