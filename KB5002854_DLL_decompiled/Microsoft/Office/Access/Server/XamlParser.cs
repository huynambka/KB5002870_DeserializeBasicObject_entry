using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Macro;
using Microsoft.Office.Access.Server.Macro.Compiler;
using Microsoft.Office.Access.Server.Query;
using Microsoft.Office.Access.Server.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server;

internal class XamlParser : IFormXmlParser
{
	internal const string FormEventControlName = "Form";

	private static readonly string[] AggregateNames = new string[3] { "COUNTA", "SUM", "AVERAGE" };

	private FormPageWriter m_writer;

	private Dictionary<string, FieldSchema> m_schemaList;

	private Dictionary<string, StaticControlInfo> m_controlList;

	private StringBuilder m_dataFields;

	private FormType m_formType;

	private int m_lcid;

	private string m_formControlName;

	private string m_suiBottomControlInfoId;

	private List<string> m_fieldsToAdd;

	private ArrayList m_aggregateExpressions;

	private StringBuilder m_macros;

	private Dictionary<string, List<EventBinding>> m_controlEventBindings;

	public XmlNamespaceManager NamespaceManager => m_writer.NamespaceManager;

	internal Dictionary<string, FieldSchema> SchemaList => m_schemaList;

	internal Dictionary<string, StaticControlInfo> ControlList => m_controlList;

	internal StringBuilder DataFields => m_dataFields;

	internal FormType FormType => m_formType;

	internal string FormControlName => m_formControlName;

	internal string SuiBottomControlInfoId => m_suiBottomControlInfoId;

	internal ArrayList AggregateExpressions => m_aggregateExpressions;

	internal StringBuilder Macros => m_macros;

	internal Dictionary<string, List<EventBinding>> ControlEventBindings => m_controlEventBindings;

	internal XamlParser(FormPageWriter writer, int lcid)
	{
		m_writer = writer;
		m_lcid = lcid;
		m_aggregateExpressions = new ArrayList();
		XmlNode xmlNode = m_writer.FormXml.SelectSingleNode("a:Form.Datasheet", NamespaceManager);
		if (xmlNode != null)
		{
			m_formType = FormType.Datasheet;
		}
		else
		{
			m_formType = FormType.Form;
		}
		ParseControls();
	}

	public void ProcessSourceObject(string sourceObject, StaticControlInfo controlInfo)
	{
		string objectName = sourceObject;
		AccessServerObjectType type = AccessServerObjectType.Form;
		FormObjectHandler.GetObjectNameAndType(ref objectName, ref type);
		string text = FormPageWriter.GetWebRelativeUrl(m_writer.AccessServicesFolder, type, objectName) + ".aspx";
		controlInfo.FormUrl = SPHttpUtility.UrlPathEncode(text, false, true);
		controlInfo.FormName = objectName;
		controlInfo.ObjectType = type;
	}

	public bool IsExpression(string controlSource)
	{
		controlSource = controlSource.TrimStart();
		if (controlSource != null && controlSource.Length > 0 && controlSource[0] == '=')
		{
			return true;
		}
		return false;
	}

	public bool CheckAndStoreAggregateExpression(string controlSource, out string trimmedExpression)
	{
		controlSource = controlSource.Trim();
		trimmedExpression = "";
		if (!IsExpression(controlSource))
		{
			return false;
		}
		int num = 1;
		int num2 = controlSource.IndexOf("(", num, StringComparison.Ordinal);
		if (num2 == -1)
		{
			return false;
		}
		string text = controlSource.Substring(num, num2 - num);
		text = text.Trim();
		if (Array.IndexOf(AggregateNames, text.ToUpperInvariant()) < 0)
		{
			return false;
		}
		int num3 = controlSource.IndexOf(")", num2, StringComparison.Ordinal);
		if (num3 != controlSource.Length - 1)
		{
			return false;
		}
		string text2 = controlSource.Substring(num2 + 1, num3 - 1 - num2);
		text2 = text2.Trim();
		if (text2.Length == 0)
		{
			return false;
		}
		if (text2[0] == '[' && text2[text2.Length - 1] == ']')
		{
			text2 = text2.Substring(1, text2.Length - 2).Trim();
		}
		if (string.IsNullOrEmpty(GetValidFieldName(text2)))
		{
			return false;
		}
		trimmedExpression = "=" + text + "([" + text2 + "])";
		m_aggregateExpressions.Add(trimmedExpression);
		IncludeField(text2);
		return true;
	}

	public Expression ParseExpression(string expression)
	{
		expression = expression.TrimStart();
		string script = null;
		string[] argumentNames = null;
		if (AbstractSyntaxTreeNode.TranslateExpressionToScript(expression, null, 0, out script, out argumentNames))
		{
			if (argumentNames != null)
			{
				IncludeReferences(argumentNames);
			}
			return new Expression(script, argumentNames);
		}
		ULS.SendTraceTag(5275740u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "XamlParser.ParseExpression: Failed to translate expression to script: {0}.", expression);
		object result = null;
		AbstractSyntaxTreeNode abstractSyntaxTreeNode = null;
		if (AbstractSyntaxTreeNode.CreateTree(null, 0, expression, null, out result))
		{
			abstractSyntaxTreeNode = result as AbstractSyntaxTreeNode;
		}
		if (abstractSyntaxTreeNode != null)
		{
			return new Expression(expression, null, serverExpression: true);
		}
		return null;
	}

	public string GetValidFieldName(string fieldName)
	{
		SchemaField schemaField = null;
		if (m_writer.Fields != null)
		{
			schemaField = m_writer.Fields.FindByDisplayName(fieldName);
			if (schemaField == null && QueryUtilities.ParseField(fieldName, out var sourceName, out var fieldName2))
			{
				schemaField = m_writer.Fields.FindByDisplayName(QueryUtilities.QualifyField(sourceName, fieldName2));
			}
			if (schemaField != null)
			{
				return schemaField.DisplayName;
			}
		}
		return null;
	}

	public void IncludeField(string fieldName)
	{
		if (m_writer.Fields != null)
		{
			SchemaField schemaField = m_writer.Fields.FindByDisplayName(fieldName);
			if (schemaField != null)
			{
				AddFieldToSchemaList(schemaField, extraField: true);
			}
		}
	}

	public void ProcessRowSource(ComboInfo comboInfo, XmlNode rowSource)
	{
		if (comboInfo.SourceType != RowSourceType.Query)
		{
			return;
		}
		XmlNode xmlNode = rowSource.SelectSingleNode("axl:Query/axl:Restriction", NamespaceManager);
		if (xmlNode != null && !string.IsNullOrEmpty(xmlNode.InnerText) && UIMacroSerializer.ProcessWhereCondition(xmlNode.InnerText, uiMacro: false, out var javascriptExpression))
		{
			comboInfo.Restriction = javascriptExpression;
			xmlNode.InnerText = "";
		}
		using (AccessServicesDataSource accessServicesDataSource = new AccessServicesDataSource(m_writer.Web))
		{
			accessServicesDataSource.SelectCommand = rowSource.InnerXml;
			SchemaFields schemaFields = accessServicesDataSource.GetSchemaFields();
			int num = Math.Max(comboInfo.ColumnCount, 1);
			List<string> list = new List<string>(num);
			foreach (SchemaField item in schemaFields)
			{
				list.Add(item.DisplayName);
				if (--num == 0)
				{
					break;
				}
			}
			if (list.Count > 0)
			{
				if (list.Count < schemaFields.Count)
				{
					comboInfo.ProjectedFields = list;
				}
				comboInfo.BoundField = new FieldSchema(schemaFields.FindByDisplayName(list[0]), -1, null);
			}
		}
		if (xmlNode != null && !string.IsNullOrEmpty(comboInfo.Restriction))
		{
			xmlNode.AppendChild(xmlNode.OwnerDocument.CreateCDataSection("{0}"));
		}
		comboInfo.RowSource = rowSource.InnerXml;
	}

	public string ProcessWhereCondition(string whereCondition)
	{
		UIMacroSerializer.ProcessWhereCondition(whereCondition, uiMacro: false, out var javascriptExpression);
		return javascriptExpression;
	}

	public void ParseControls()
	{
		if (m_controlList != null)
		{
			return;
		}
		string xpath = ((m_formType != FormType.Datasheet) ? "a:Form.Detail/d:DataTemplate/a:Section//d:Grid/d:Border/*" : "a:Form.Datasheet/a:Datasheet/*");
		XmlNodeList xmlNodeList = m_writer.FormXml.SelectNodes(xpath, NamespaceManager);
		xpath = "*/a:Section//d:Grid/d:Border/*";
		XmlNodeList xmlNodeList2 = m_writer.FormXml.SelectNodes(xpath, NamespaceManager);
		GenerateEmptyCellControls();
		int num = 1;
		if (xmlNodeList != null)
		{
			num += xmlNodeList.Count;
		}
		if (xmlNodeList2 != null)
		{
			num += xmlNodeList2.Count;
		}
		m_controlList = new Dictionary<string, StaticControlInfo>(2 * num);
		m_fieldsToAdd = new List<string>(num);
		m_schemaList = new Dictionary<string, FieldSchema>(2 * num);
		m_dataFields = new StringBuilder(num * 20);
		m_dataFields.Append("<datafields>");
		if (m_writer.Fields != null && m_writer.Fields.KeyField != null)
		{
			m_fieldsToAdd.Add(m_writer.Fields.KeyField.DisplayName);
		}
		if (xmlNodeList != null)
		{
			ProcessControls(xmlNodeList, headerFooter: false);
		}
		if (xmlNodeList2 != null)
		{
			ProcessControls(xmlNodeList2, headerFooter: true);
		}
		XmlNode xmlNode = m_writer.FormXml.SelectSingleNode("/axl:View/axl:UserInterfaceMacros", NamespaceManager);
		if (xmlNode != null)
		{
			ProcessMacros(xmlNode);
		}
		if (m_writer.Fields != null)
		{
			ProcessExtraFields();
			foreach (KeyValuePair<string, StaticControlInfo> control in m_controlList)
			{
				StaticControlInfo value = control.Value;
				if (value.ControlSource != null && m_schemaList.ContainsKey(value.ControlSource))
				{
					value.BoundFieldId = m_schemaList[value.ControlSource].InternalIndex;
				}
			}
			int keyIndex = ((m_writer.Fields.KeyField == null) ? (-1) : m_schemaList[m_writer.Fields.KeyField.DisplayName].InternalIndex);
			foreach (KeyValuePair<string, FieldSchema> schema in m_schemaList)
			{
				FieldSchema value2 = schema.Value;
				SchemaField schemaField = m_writer.Fields.FindByDisplayName(value2.ColumnName);
				if (schemaField.IdColumn != null)
				{
					value2.KeyIndex = m_schemaList[schemaField.IdColumn].InternalIndex;
				}
				else
				{
					value2.KeyIndex = keyIndex;
				}
			}
		}
		m_dataFields.Append("</datafields>");
		AddFormControl();
		if (m_writer.HasNavigationButtons && FormType == FormType.Form)
		{
			AddPageInfoControls();
		}
		FixupStyles();
	}

	private void ProcessControls(XmlNodeList controls, bool headerFooter)
	{
		foreach (XmlElement control in controls)
		{
			StaticControlInfo staticControlInfo = StaticControlInfo.ProcessControlProperties(control, this, ControlType.Invalid);
			if (staticControlInfo.Type == ControlType.EmptyCell)
			{
				continue;
			}
			AddControl(staticControlInfo);
			PostProcessControl(staticControlInfo, headerFooter);
			if (staticControlInfo.Type == ControlType.NavigationControl)
			{
				XmlNodeList xmlNodeList = control.SelectNodes("d:Border/a:NavigationButton[not(@DefaultInsertButton = 'true')]", NamespaceManager);
				foreach (XmlElement item in xmlNodeList)
				{
					StaticControlInfo controlInfo = StaticControlInfo.ProcessControlProperties(item, this, ControlType.NavigationButton);
					AddControl(controlInfo);
				}
				XmlNode xmlNode = control.SelectSingleNode("d:Border/a:NavigationButton[@DefaultInsertButton = 'true']", NamespaceManager);
				if (xmlNode != null)
				{
					control.RemoveChild(xmlNode.ParentNode);
				}
			}
			if (staticControlInfo.Type != ControlType.TabControl)
			{
				continue;
			}
			XmlNodeList xmlNodeList2 = control.SelectNodes("a:TabItem", NamespaceManager);
			foreach (XmlElement item2 in xmlNodeList2)
			{
				StaticControlInfo controlInfo2 = StaticControlInfo.ProcessControlProperties(item2, this, ControlType.TabItem);
				AddControl(controlInfo2);
			}
		}
	}

	private void AddControl(StaticControlInfo controlInfo)
	{
		m_controlList.Add(controlInfo.Name.ToUpperInvariant(), controlInfo);
	}

	private void AddFieldSchema(SchemaField field)
	{
		FieldSchema fieldSchema = new FieldSchema(field, m_schemaList.Count, this);
		if (fieldSchema.SourceObject == m_writer.DBInfo.SelectCommand)
		{
			fieldSchema.SourceObject = null;
		}
		m_schemaList.Add(field.DisplayName, fieldSchema);
		m_dataFields.Append(string.Format(CultureInfo.InvariantCulture, "@{0},{1};", new object[2]
		{
			XmlConvert.EncodeLocalName(field.DisplayName),
			field.DisplayName
		}));
	}

	private string GenerateControlInfoName(string suggestedName)
	{
		string text = suggestedName;
		int num = 0;
		while (m_controlList.ContainsKey(text.ToUpperInvariant()))
		{
			num++;
			text = suggestedName + num.ToString("D", CultureInfo.InvariantCulture);
		}
		return text;
	}

	private void PostProcessControl(StaticControlInfo controlInfo, bool headerFooter)
	{
		string controlSource = controlInfo.ControlSource;
		if (controlSource != null && m_writer.Fields != null)
		{
			SchemaField schemaField = m_writer.Fields.FindByDisplayName(controlSource);
			if (schemaField != null)
			{
				AddFieldToSchemaList(schemaField, headerFooter);
				controlInfo.ApplyFieldInfo(schemaField);
			}
			else
			{
				ULS.SendTraceTag(963850805u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "Control {0} is bound to an invalid Control Source: {1}.", controlInfo.Name, controlInfo.ControlSource);
			}
		}
	}

	private void AddFormControl()
	{
		m_formControlName = GenerateControlInfoName(m_writer.FormName);
		StaticControlInfo staticControlInfo = StaticControlInfo.ProcessControlProperties(m_writer.FormXml, this, ControlType.Form);
		staticControlInfo.Name = m_formControlName;
		staticControlInfo.FormName = m_writer.FormName;
		staticControlInfo.FormUrl = SPHttpUtility.UrlPathEncode(m_writer.WebRelativeFormUrl + ".aspx", false, true);
		staticControlInfo.ObjectType = AccessServerObjectType.Form;
		staticControlInfo.AlternateBackgroundStyle = m_writer.AlternateBackgroundStyle;
		AddControl(staticControlInfo);
	}

	private void AddPageInfoControls()
	{
		m_suiBottomControlInfoId = GenerateControlInfoName("sui");
		StaticControlInfo controlInfo = new StaticControlInfo(m_suiBottomControlInfoId, ControlType.PageInfo, -1);
		AddControl(controlInfo);
	}

	private void ProcessMacros(XmlNode macrosNode)
	{
		m_macros = new StringBuilder(256);
		using UIMacroSerializer uIMacroSerializer = new UIMacroSerializer(m_writer.Web, m_lcid, m_fieldsToAdd);
		m_controlEventBindings = new Dictionary<string, List<EventBinding>>();
		XmlNodeList xmlNodeList = macrosNode.SelectNodes("axl:UserInterfaceMacro", NamespaceManager);
		string controlName;
		string eventName;
		foreach (XmlNode item in xmlNodeList)
		{
			ExtractControlAndEvent(item, out controlName, out eventName);
			string functionName = GenerateMacroFunctionName(controlName, eventName);
			string script = uIMacroSerializer.SerializeEmbeddedMacro(m_writer.FormName, controlName, eventName, item.OuterXml, functionName);
			WriteEventHandler(script, controlName, eventName, functionName);
		}
		xmlNodeList = macrosNode.SelectNodes("axl:MacroReference", NamespaceManager);
		foreach (XmlNode item2 in xmlNodeList)
		{
			ExtractControlAndEvent(item2, out controlName, out eventName);
			string innerText = item2.InnerText;
			string functionName = GenerateMacroFunctionName(controlName, eventName);
			string script = uIMacroSerializer.SerializeReference(m_writer.FormName, controlName, eventName, innerText, functionName);
			WriteEventHandler(script, controlName, eventName, functionName);
		}
	}

	private void ExtractControlAndEvent(XmlNode macroNode, out string controlName, out string eventName)
	{
		ControlType controlType;
		if (macroNode.Attributes["For"] == null)
		{
			controlType = ControlType.Form;
			controlName = "Form";
		}
		else
		{
			controlName = macroNode.Attributes["For"].Value;
			controlType = LookupControlType(controlName);
		}
		if (controlType == ControlType.Invalid)
		{
			ULS.SendTraceTag(1701541175u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Unexpected, "Macro element found with invalid For attribute.");
			throw new MacroException(AccessServerMessageId.MacroCompilationException_InvalidControlName, controlName);
		}
		XmlAttribute xmlAttribute = macroNode.Attributes["Event"];
		if (xmlAttribute == null)
		{
			throw new MacroException(AccessServerMessageId.MacroCompilationException_InvalidEventName, "");
		}
		eventName = xmlAttribute.Value;
		if (string.IsNullOrEmpty(eventName) || !UIMacroSerializer.IsValidControlEvent(controlType, eventName))
		{
			ULS.SendTraceTag(1701541177u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Unexpected, "Macro element found with invalid Event attribute.");
			throw new MacroException(AccessServerMessageId.MacroCompilationException_InvalidEventName, eventName);
		}
	}

	private ControlType LookupControlType(string controlName)
	{
		if (string.IsNullOrEmpty(controlName))
		{
			return ControlType.Invalid;
		}
		if (m_controlList.TryGetValue(controlName.ToUpperInvariant(), out var value))
		{
			return value.Type;
		}
		return ControlType.Invalid;
	}

	private string GenerateMacroFunctionName(string controlName, string eventName)
	{
		string name = m_writer.FormUniqueToken + "_" + controlName.ToUpperInvariant() + "_" + eventName.ToUpperInvariant();
		return UIMacroSerializer.NormalizeJavaScriptName(name);
	}

	private void WriteEventHandler(string script, string controlName, string eventName, string functionName)
	{
		m_macros.Append(script);
		if (!m_controlEventBindings.TryGetValue(controlName, out var value))
		{
			value = new List<EventBinding>();
			m_controlEventBindings.Add(controlName, value);
		}
		EventBinding item = new EventBinding(eventName, functionName);
		value.Add(item);
	}

	private void ProcessExtraFields()
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Invalid comparison between Unknown and I4
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		if (m_fieldsToAdd.Count <= 0)
		{
			return;
		}
		XmlNode formXml = m_writer.FormXml;
		XmlElement xmlElement = formXml.OwnerDocument.CreateElement("a:Field", "http://schemas.microsoft.com/office/accessservices/2009/11/forms");
		foreach (string item in m_fieldsToAdd)
		{
			SchemaField schemaField = m_writer.Fields.FindByDisplayName(item);
			if (schemaField != null && !m_schemaList.ContainsKey(schemaField.DisplayName))
			{
				StaticControlInfo staticControlInfo = new StaticControlInfo(GenerateControlInfoName("_x"), ControlType.Field, m_schemaList.Count);
				AddControl(staticControlInfo);
				AddFieldSchema(schemaField);
				XmlElement xmlElement2 = (XmlElement)xmlElement.Clone();
				xmlElement2.SetAttribute("Name", "http://schemas.microsoft.com/winfx/2009/04/xaml", staticControlInfo.Name);
				xmlElement2.SetAttribute("ControlSource", XmlConvert.EncodeLocalName(schemaField.DisplayName));
				SPFieldType val = schemaField.Type;
				if ((int)val == 17)
				{
					val = schemaField.CalculatedOutputType;
				}
				xmlElement2.SetAttribute("WssType", ((object)val).ToString());
				staticControlInfo.ApplyFieldInfo(schemaField);
				formXml.AppendChild(xmlElement2);
			}
		}
	}

	private void AddFieldToSchemaList(SchemaField field, bool extraField)
	{
		if (!m_schemaList.ContainsKey(field.DisplayName))
		{
			if (extraField)
			{
				m_fieldsToAdd.Add(field.DisplayName);
			}
			else
			{
				AddFieldSchema(field);
			}
			if (field.IdColumn != null && m_fieldsToAdd != null)
			{
				m_fieldsToAdd.Add(field.IdColumn);
			}
		}
	}

	private void GenerateEmptyCellControls()
	{
		string xpath = "a:Form.Detail/d:DataTemplate/a:Section/d:Grid//d:Border[count(*) = 0] | */a:Section/d:Grid//d:Border[count(*) = 0]";
		XmlNodeList xmlNodeList = m_writer.FormXml.SelectNodes(xpath, NamespaceManager);
		Dictionary<string, Style> dictionary = new Dictionary<string, Style>();
		foreach (XmlNode item in xmlNodeList)
		{
			XmlElement xmlElement = m_writer.FormXml.OwnerDocument.CreateElement("a:EmptyCell", "http://schemas.microsoft.com/office/accessservices/2009/11/forms");
			xmlElement.SetAttribute("Name", "http://schemas.microsoft.com/winfx/2009/04/xaml", "_e");
			XmlAttribute xmlAttribute = item.Attributes["ControlWidth"];
			if (xmlAttribute != null)
			{
				xmlElement.Attributes.Append(xmlAttribute);
			}
			xmlAttribute = item.Attributes["ControlHeight"];
			if (xmlAttribute != null)
			{
				xmlElement.Attributes.Append(xmlAttribute);
			}
			item.AppendChild(xmlElement);
			StaticControlInfo staticControlInfo = StaticControlInfo.ProcessControlProperties(xmlElement, this, ControlType.EmptyCell);
			XmlAttribute xmlAttribute2 = item.Attributes["Style"];
			if (xmlAttribute2 == null)
			{
				continue;
			}
			Style value = null;
			if (!dictionary.TryGetValue(xmlAttribute2.Value, out value))
			{
				value = Style.SplitStyleForEmptyCell(m_writer.Styles[xmlAttribute2.Value], m_writer.EnsureUniqueStyleName("_e"));
				if (value != null)
				{
					m_writer.Styles[value.Name] = value;
					dictionary[xmlAttribute2.Value] = value;
				}
			}
			if (value != null)
			{
				staticControlInfo.SetAttribute("Style", value.Name);
			}
		}
	}

	private void IncludeReferences(string[] references)
	{
		for (int i = 0; i < references.Length; i++)
		{
			string validFieldName = GetValidFieldName(references[i]);
			if (validFieldName != null)
			{
				IncludeField(validFieldName);
				references[i] = validFieldName;
			}
		}
	}

	private void FixupStyles()
	{
		foreach (StaticControlInfo value4 in m_controlList.Values)
		{
			Style value = null;
			if (value4.OverrideStyle != null)
			{
				m_writer.Styles.TryGetValue(value4.OverrideStyle, out value);
			}
			if (!string.IsNullOrEmpty(value4.Style) && m_writer.Styles.TryGetValue(value4.Style, out var value2))
			{
				value2.OverrideStyle = value;
				value2.FixBorders();
				value2.FixLineHeight();
				if (value4.Width.HasValue || value4.Height.HasValue)
				{
					if (value4.Type == ControlType.Button || value4.Type == ControlType.NavigationButton)
					{
						if (value4.Width.HasValue)
						{
							value4.SetAttribute("Width", (value4.Width.Value + value2.GetBorderWidth(horizontal: true)).ToString(CultureInfo.InvariantCulture));
						}
						if (value4.Height.HasValue)
						{
							value4.SetAttribute("Height", (value4.Height.Value + value2.GetBorderWidth(horizontal: false)).ToString(CultureInfo.InvariantCulture));
						}
					}
					if (value4.Type == ControlType.ComboBox)
					{
						if (value4.Width.HasValue)
						{
							value4.SetAttribute("Width", (value4.Width.Value + value2.GetPadding(horizontal: true)).ToString(CultureInfo.InvariantCulture));
						}
						if (value4.Height.HasValue)
						{
							value4.SetAttribute("Height", (value4.Height.Value + value2.GetPadding(horizontal: false)).ToString(CultureInfo.InvariantCulture));
						}
						string originalPadding = value2.OriginalPadding;
						if (originalPadding != null)
						{
							value4.SetAttribute("ComboBoxPadding", originalPadding);
						}
					}
				}
				if (value2.ClusteredBackground)
				{
					Style baseStyle = value2.BaseStyle;
					if (baseStyle != null)
					{
						baseStyle.Name = m_writer.EnsureUniqueStyleName(value4.Name);
						m_writer.Styles[baseStyle.Name] = baseStyle;
						value4.BaseStyle = baseStyle.Name;
					}
					Style value3 = null;
					if (value4.ParentStyle != null)
					{
						m_writer.Styles.TryGetValue(value4.ParentStyle, out value3);
					}
					value2.FixWebImagePadding(value3, fixPaddingIfAbsent: true, value4.Type != ControlType.TabItem, value4.Type != ControlType.TabItem);
				}
				if (value4.Type == ControlType.TabItem || value4.Type == ControlType.TabControl || value4.Type == ControlType.Attachment || (m_formType == FormType.Datasheet && value4.IsHyperLink))
				{
					value2.UsesAnchor = true;
				}
			}
			if (!string.IsNullOrEmpty(value4.StyleHover) && m_writer.Styles.TryGetValue(value4.StyleHover, out value2))
			{
				value2.OverrideStyle = value;
				value2.FixBorders();
				value2.FixLineHeight();
				if (value2.ClusteredBackground)
				{
					value2.FixWebImagePadding(null, fixPaddingIfAbsent: false, value4.Type != ControlType.TabItem, value4.Type != ControlType.TabItem);
					Style baseStyle2 = value2.BaseStyle;
					if (baseStyle2 != null)
					{
						baseStyle2.Name = m_writer.EnsureUniqueStyleName(value4.Name);
						m_writer.Styles[baseStyle2.Name] = baseStyle2;
						value4.BaseStyleHover = baseStyle2.Name;
					}
				}
				if (value4.Type == ControlType.TabItem || value4.Type == ControlType.TabControl || value4.Type == ControlType.Attachment)
				{
					value2.UsesAnchor = true;
				}
			}
			if (string.IsNullOrEmpty(value4.StyleSelected) || !m_writer.Styles.TryGetValue(value4.StyleSelected, out value2))
			{
				continue;
			}
			value2.OverrideStyle = value;
			value2.FixBorders();
			value2.FixLineHeight();
			if (value2.ClusteredBackground)
			{
				value2.FixWebImagePadding(null, fixPaddingIfAbsent: false, value4.Type != ControlType.TabItem, value4.Type != ControlType.TabItem);
				Style baseStyle3 = value2.BaseStyle;
				if (baseStyle3 != null)
				{
					baseStyle3.Name = m_writer.EnsureUniqueStyleName(value4.Name);
					m_writer.Styles[baseStyle3.Name] = baseStyle3;
					value4.BaseStyleSelected = baseStyle3.Name;
				}
			}
			if (value4.Type == ControlType.TabItem || value4.Type == ControlType.TabControl || value4.Type == ControlType.Attachment)
			{
				value2.UsesAnchor = true;
			}
		}
	}
}
