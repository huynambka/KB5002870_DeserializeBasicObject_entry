using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server.UI;

[DataContract]
public class ComboInfo : StaticControlInfo
{
	[DataMember(EmitDefaultValue = false)]
	public bool LimitToList { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool Editable { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool MultipleSelect { get; set; }

	[DataMember]
	public RowSourceType SourceType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string RowSource { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Restriction { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ColumnWidths { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ListWidth { get; set; }

	[DataMember]
	public int ColumnCount { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool ColumnHeads { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool InheritValueList { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string SeparatorCharacters { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ListItemsEditForm { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public FieldSchema BoundField { get; set; }

	public ICollection<string> ProjectedFields { get; set; }

	internal ComboInfo(XmlElement controlNode, ControlType type)
		: base(controlNode, type)
	{
		Init();
	}

	private new void Init()
	{
		SourceType = RowSourceType.Query;
		ColumnCount = 1;
		Editable = true;
		InheritValueList = true;
	}

	internal override void ProcessNode(XmlElement controlNode, IFormXmlParser parser)
	{
		base.ProcessNode(controlNode, parser);
		XmlNode xmlNode = controlNode.SelectSingleNode("a:RowSource", parser.NamespaceManager);
		if (xmlNode == null)
		{
			xmlNode = controlNode.SelectSingleNode("a:ComboBox.RowSource", parser.NamespaceManager);
		}
		if (xmlNode == null)
		{
			xmlNode = controlNode.SelectSingleNode("a:ListBox.RowSource", parser.NamespaceManager);
		}
		if (xmlNode != null)
		{
			if (SourceType == RowSourceType.Value)
			{
				RowSource = SPHttpUtility.HtmlDecode(xmlNode.InnerXml);
			}
			else if (SourceType == RowSourceType.Query)
			{
				parser.ProcessRowSource(this, xmlNode);
			}
		}
	}

	internal override bool ProcessAttribute(string name, string value, IFormXmlParser parser)
	{
		bool result = base.ProcessAttribute(name, value, parser);
		switch (name)
		{
		case "RowSourceType":
			if (value.Equals("Value List", StringComparison.Ordinal))
			{
				SourceType = RowSourceType.Value;
				break;
			}
			if (value.Equals("Table/Query", StringComparison.Ordinal))
			{
				SourceType = RowSourceType.Query;
				break;
			}
			throw new InvalidOperationException("Invalid RowSourceType");
		case "LimitToList":
			LimitToList = bool.Parse(value);
			break;
		case "AllowValueListEdits":
			Editable = bool.Parse(value);
			break;
		case "ColumnWidths":
			ColumnWidths = value;
			break;
		case "ListWidth":
			ListWidth = value;
			break;
		case "ColumnCount":
			ColumnCount = int.Parse(value, CultureInfo.InvariantCulture);
			break;
		case "ShowColumnHeader":
			ColumnHeads = bool.Parse(value);
			break;
		case "InheritValueList":
			InheritValueList = bool.Parse(value);
			break;
		case "SeparatorCharacters":
			SeparatorCharacters = value;
			break;
		case "ListItemsEditForm":
			ListItemsEditForm = value;
			break;
		}
		return result;
	}
}
