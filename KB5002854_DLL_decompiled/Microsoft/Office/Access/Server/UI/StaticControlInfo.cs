using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.UI;

[DataContract]
public class StaticControlInfo
{
	internal const string WidthAttribute = "Width";

	internal const string HeightAttribute = "Height";

	private static readonly ControlType[] readingOrderControls = new ControlType[6]
	{
		ControlType.Label,
		ControlType.Button,
		ControlType.CheckBox,
		ControlType.TextBox,
		ControlType.ListBox,
		ControlType.ComboBox
	};

	private XmlElement m_controlNode;

	private Dictionary<string, string> m_attributesToAdd;

	[DataMember(EmitDefaultValue = false)]
	public string Name { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string FormUrl { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public AccessServerObjectType ObjectType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string FormName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string MasterLink { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ChildLink { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string DSCaption { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Format { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Currency { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string TextFormat { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string AlternateBackgroundStyle { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Style { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string StyleHover { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string StyleSelected { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string BaseStyle { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string BaseStyleHover { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string BaseStyleSelected { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string CursorOnHover { get; set; }

	[DataMember(EmitDefaultValue = true)]
	public ControlType Type { get; set; }

	[DataMember(EmitDefaultValue = true)]
	public int BoundFieldId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Expression Expression { get; set; }

	[DataMember(EmitDefaultValue = true)]
	public int Precision { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Custom { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool DisplayAsHyperLink { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public object HyperlinkAddress { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool IsHyperLink { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public EventBinding[] EventBindings { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string DefaultValue { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Expression DefaultExpression { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public int? Width { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public int? Height { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool Locked { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool Disabled { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string PictureSizeMode { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string PictureAlignment { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string DisplayAs { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string DefaultPicture { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public ScrollBarsType ScrollBars { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string WebToolbar { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Expression ValidationRule { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ValidationText { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool Hidden { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Caption { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Aggregate { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool EnterNewLine { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool RTL { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ReadingOrder { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public TabularBorderStyle TabularBorderStyle { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool WaitForPostProcessing { get; set; }

	internal string ControlSource { get; set; }

	internal string Picture { get; set; }

	internal string PictureTiling { get; set; }

	internal string ParentStyle { get; set; }

	internal string OverrideStyle { get; set; }

	internal StaticControlInfo(XmlElement controlNode, ControlType type)
	{
		m_controlNode = controlNode;
		Type = type;
		BoundFieldId = -1;
		Init();
	}

	internal StaticControlInfo(string name, ControlType controlType, int fieldId)
	{
		Name = name;
		Type = controlType;
		BoundFieldId = fieldId;
		Init();
	}

	internal void Init()
	{
		Precision = -1;
	}

	internal static StaticControlInfo ProcessControlProperties(XmlElement controlNode, IFormXmlParser parser, ControlType type)
	{
		if (type == ControlType.Invalid)
		{
			try
			{
				type = (ControlType)Enum.Parse(typeof(ControlType), controlNode.LocalName, ignoreCase: true);
			}
			catch (ArgumentException)
			{
			}
		}
		StaticControlInfo staticControlInfo;
		switch (type)
		{
		case ControlType.ComboBox:
		case ControlType.ListBox:
			staticControlInfo = new ComboInfo(controlNode, type);
			break;
		case ControlType.NavigationControl:
			staticControlInfo = new NavControlInfo(controlNode, type);
			break;
		case ControlType.NavigationButton:
			staticControlInfo = new NavTabInfo(controlNode, type);
			break;
		case ControlType.TabControl:
			staticControlInfo = new TabControlInfo(controlNode, type);
			break;
		case ControlType.Label:
			staticControlInfo = new LabelControlInfo(controlNode, type);
			break;
		default:
			staticControlInfo = new StaticControlInfo(controlNode, type);
			break;
		}
		staticControlInfo.ProcessNode(controlNode, parser);
		return staticControlInfo;
	}

	internal void SetAttribute(string name, string value)
	{
		if (m_controlNode != null)
		{
			m_controlNode.SetAttribute(name, value);
		}
	}

	internal string GetAttribute(string name)
	{
		if (m_controlNode != null)
		{
			return m_controlNode.GetAttribute(name);
		}
		return null;
	}

	internal void ApplyFieldInfo(SchemaField field)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Invalid comparison between Unknown and I4
		SPFieldType val = field.Type;
		IsHyperLink = IsHyperLink || (int)val == 11;
		if ((int)val == 17)
		{
			val = field.CalculatedOutputType;
		}
		SetAttribute("WssType", ((object)val).ToString());
		if (Type == ControlType.TextBox && field.RichText)
		{
			TextFormat = "Rich Text";
			SetAttribute("RichTextType", true.ToString());
		}
		else
		{
			TextFormat = null;
			SetAttribute("RichTextType", false.ToString());
		}
		if (Format == null && !string.IsNullOrEmpty(field.FormatString))
		{
			Format = field.FormatString;
			SetAttribute("FormatDataAs", Format);
		}
		if (Currency == null && !string.IsNullOrEmpty(field.CurrencySymbol))
		{
			Currency = field.CurrencySymbol;
			SetAttribute("CurrencySymbol", Currency);
		}
		if (Precision < 0 && field.DecimalPlaces >= 0)
		{
			Precision = field.DecimalPlaces;
			SetAttribute("DecimalPlaces", Precision.ToString(CultureInfo.InvariantCulture));
		}
		if (Type == ControlType.ComboBox && ((int)field.Type == 15 || field.AllowMultipleValues))
		{
			(this as ComboInfo).MultipleSelect = true;
		}
	}

	internal virtual void ProcessNode(XmlElement controlNode, IFormXmlParser parser)
	{
		LinkedList<XmlAttribute> linkedList = new LinkedList<XmlAttribute>();
		foreach (XmlAttribute attribute in controlNode.Attributes)
		{
			if (ProcessAttribute(attribute.LocalName, attribute.Value, parser))
			{
				linkedList.AddLast(attribute);
			}
		}
		foreach (XmlAttribute item in linkedList)
		{
			controlNode.Attributes.Remove(item);
		}
		if (m_attributesToAdd != null)
		{
			foreach (KeyValuePair<string, string> item2 in m_attributesToAdd)
			{
				controlNode.SetAttribute(item2.Key, item2.Value);
			}
			m_attributesToAdd.Clear();
		}
		if (controlNode.ParentNode == null || (!(controlNode.ParentNode.LocalName == "Border") && !(controlNode.ParentNode.LocalName == "TabControl")))
		{
			return;
		}
		XmlAttribute xmlAttribute2 = controlNode.ParentNode.Attributes["Style"];
		if (xmlAttribute2 != null)
		{
			if (Type == ControlType.TabItem)
			{
				OverrideStyle = xmlAttribute2.Value;
			}
			else
			{
				ParentStyle = xmlAttribute2.Value;
			}
		}
	}

	internal virtual bool ProcessAttribute(string name, string value, IFormXmlParser parser)
	{
		bool result = true;
		switch (name)
		{
		case "ToolTip":
			DelayedAddAttribute("AltText", value);
			break;
		case "Width":
			if (!Width.HasValue)
			{
				Width = int.Parse(value.Trim(), CultureInfo.InvariantCulture);
			}
			result = false;
			break;
		case "Height":
			if (!Height.HasValue)
			{
				Height = int.Parse(value.Trim(), CultureInfo.InvariantCulture);
			}
			result = false;
			break;
		case "ControlWidth":
			Width = int.Parse(value.Trim(), CultureInfo.InvariantCulture);
			DelayedAddAttribute("Width", value);
			break;
		case "ControlHeight":
			Height = int.Parse(value.Trim(), CultureInfo.InvariantCulture);
			DelayedAddAttribute("Height", value);
			break;
		case "Style":
			Style = value;
			result = false;
			break;
		case "StyleHover":
			StyleHover = value;
			break;
		case "StyleSelected":
			StyleSelected = value;
			result = false;
			break;
		case "Locked":
			Locked = bool.Parse(value);
			break;
		case "IsEnabled":
			Disabled = !bool.Parse(value);
			result = false;
			break;
		case "Visibility":
			Hidden = value.Equals("Hidden", StringComparison.Ordinal);
			result = false;
			break;
		case "Name":
			Name = value;
			result = false;
			break;
		case "Content":
		case "Caption":
			SetCaption(value);
			if (Caption != value || name != "Caption")
			{
				DelayedAddAttribute("Caption", Caption);
			}
			if (name == "Caption")
			{
				result = false;
			}
			break;
		case "LinkMasterFields":
		{
			string validFieldName = parser.GetValidFieldName(value);
			if (validFieldName != null)
			{
				MasterLink = validFieldName;
				parser.IncludeField(validFieldName);
			}
			else
			{
				MasterLink = value;
			}
			break;
		}
		case "LinkChildFields":
			ChildLink = value;
			break;
		case "Tag":
			Custom = value;
			break;
		case "CurrencySymbol":
			Currency = value;
			Format = "CURRENCY";
			DelayedAddAttribute("FormatDataAs", Format);
			result = false;
			break;
		case "FormatDataAs":
			if (Currency == null)
			{
				Format = value.ToUpper(CultureInfo.InvariantCulture);
				m_controlNode.Attributes["FormatDataAs"].Value = Format;
			}
			result = false;
			break;
		case "DisplayAsHyperlink":
			DisplayAsHyperLink = !value.Equals("If Hyperlink", StringComparison.Ordinal);
			if (DisplayAsHyperLink)
			{
				result = false;
			}
			break;
		case "HyperlinkAddress":
		{
			bool flag = false;
			if (parser.IsExpression(value))
			{
				Expression expression = parser.ParseExpression(value);
				if (expression != null && !expression.ServerExpression)
				{
					HyperlinkAddress = expression;
					flag = true;
				}
			}
			else if (!string.IsNullOrEmpty(value))
			{
				HyperlinkAddress = value;
				flag = true;
			}
			if (flag)
			{
				CursorOnHover = "Hand";
				DelayedAddAttribute("Cursor", CursorOnHover);
			}
			break;
		}
		case "TextFormat":
			TextFormat = value;
			result = false;
			break;
		case "DecimalPlaces":
			Precision = int.Parse(value, CultureInfo.InvariantCulture);
			result = false;
			break;
		case "IsHyperlink":
			IsHyperLink = bool.Parse(value);
			result = false;
			break;
		case "DefaultValue":
			if (parser.IsExpression(value))
			{
				DefaultExpression = parser.ParseExpression(value);
			}
			else
			{
				DefaultValue = value;
			}
			break;
		case "SourceObject":
			if (!string.IsNullOrEmpty(value))
			{
				parser.ProcessSourceObject(value, this);
			}
			break;
		case "Cursor":
			CursorOnHover = value;
			result = false;
			break;
		case "Picture":
			Picture = value;
			result = false;
			break;
		case "PictureTiling":
			PictureTiling = value;
			break;
		case "SizeMode":
		case "PictureSizeMode":
			PictureSizeMode = value;
			break;
		case "PictureAlignment":
			PictureAlignment = value;
			break;
		case "DisplayAs":
			DisplayAs = value;
			result = false;
			break;
		case "DefaultPicture":
			DefaultPicture = value;
			break;
		case "ValidationRule":
			if (parser.IsExpression(value))
			{
				ValidationRule = parser.ParseExpression(value);
				break;
			}
			ULS.SendTraceTag(926429553u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Unexpected, "StaticControlInfo.ProcessAttribute: Invalid validation rule: {0}.", value);
			break;
		case "ValidationText":
			ValidationText = value;
			break;
		case "ScrollBars":
			if (value.Equals("Both", StringComparison.Ordinal))
			{
				ScrollBars = ScrollBarsType.Both;
				break;
			}
			if (value.Equals("Neither", StringComparison.Ordinal))
			{
				ScrollBars = ScrollBarsType.Neither;
				break;
			}
			if (value.Equals("Vertical Only", StringComparison.Ordinal))
			{
				ScrollBars = ScrollBarsType.Vertical;
				break;
			}
			if (value.Equals("Horizontal Only", StringComparison.Ordinal))
			{
				ScrollBars = ScrollBarsType.Horizontal;
				break;
			}
			throw new InvalidOperationException("Invalid ScrollBars property");
		case "WebToolbar":
			WebToolbar = value;
			break;
		case "ControlSource":
		{
			if (Type == ControlType.Invalid)
			{
				break;
			}
			if (parser.CheckAndStoreAggregateExpression(value, out var trimmedExpression))
			{
				DelayedAddAttribute("Aggregate", trimmedExpression);
				Aggregate = trimmedExpression;
				break;
			}
			if (parser.IsExpression(value))
			{
				Expression = parser.ParseExpression(value);
				break;
			}
			ControlSource = parser.GetValidFieldName(value);
			if (ControlSource != null)
			{
				m_controlNode.Attributes["ControlSource"].Value = XmlConvert.EncodeLocalName(ControlSource);
				result = false;
			}
			break;
		}
		case "AcceptsReturn":
			EnterNewLine = value != "Default";
			break;
		case "FlowDirection":
			if (Type == ControlType.SubForm || Type == ControlType.Form)
			{
				RTL = value == "RightToLeft";
			}
			else if (Array.IndexOf(readingOrderControls, Type) >= 0)
			{
				ReadingOrder = value;
			}
			break;
		case "DatasheetCaption":
			DSCaption = value;
			break;
		case "AlternateBackground":
		case "VerticalScrollBarVisibility":
		case "HorizontalScrollBarVisibility":
		case "PictureCaptionArrangement":
			result = false;
			break;
		case "TabularBorderStyle":
			TabularBorderStyle = (TabularBorderStyle)Enum.Parse(typeof(TabularBorderStyle), value, ignoreCase: true);
			break;
		case "WaitForPostProcessing":
			WaitForPostProcessing = bool.Parse(value);
			break;
		}
		return result;
	}

	protected void DelayedAddAttribute(string name, string value)
	{
		if (m_attributesToAdd == null)
		{
			m_attributesToAdd = new Dictionary<string, string>();
		}
		m_attributesToAdd.Add(name, value);
	}

	private void SetCaption(string caption)
	{
		if (caption == null)
		{
			return;
		}
		int num = caption.Length - 1;
		while (num >= 0 && (num = caption.LastIndexOf('&', num)) >= 0)
		{
			if (num == 0 || caption[num - 1] != '&')
			{
				caption = caption.Remove(num, 1);
			}
			num--;
		}
		Caption = caption;
	}
}
