using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[DebuggerDisplay("{FieldInternalName} ({FieldType})")]
internal sealed class ListField : IBinarySerializable, DataAdapterSharepointListQuery.IListFieldInfo
{
	[Flags]
	internal enum FieldAttribute
	{
		Normal = 0,
		ReadOnly = 1,
		Automatic = 2
	}

	private static List<string> AutomaticFields = new List<string>(new string[5] { "ID", "Author", "Editor", "Modified", "Created" });

	private string _fieldInternalName;

	private string _fieldHiddenInternalName;

	private string _fieldType;

	private bool _required;

	private bool _appendOnly;

	private FieldAttribute _attributes;

	private string _auxDomName;

	private string _showFieldName;

	private ItemFieldConnector _connector;

	internal string FieldInternalName => _fieldInternalName;

	public string FieldType => _fieldType;

	public bool Required => _required;

	internal FieldAttribute Attributes => _attributes;

	internal bool AppendOnly => _appendOnly;

	internal string AuxDomName => _auxDomName;

	internal string ShowFieldName => _showFieldName;

	public string SharePointFieldName => "ows_" + SharePointFieldSOAPInternalName;

	public string SharePointFieldInternalName => _fieldInternalName;

	public string SharePointFieldSOAPInternalName
	{
		get
		{
			if (!string.IsNullOrEmpty(_fieldHiddenInternalName))
			{
				return _fieldHiddenInternalName;
			}
			return _fieldInternalName;
		}
	}

	internal ListField(string fieldInternalName, string fieldHiddenInternalName, string fieldType, bool required, bool appendOnly, string auxDomName, string showFieldName)
	{
		_fieldInternalName = fieldInternalName;
		_fieldHiddenInternalName = fieldHiddenInternalName;
		_fieldType = fieldType;
		_required = required;
		_appendOnly = appendOnly;
		_auxDomName = auxDomName;
		_showFieldName = showFieldName;
		AdjustAttributesByName();
	}

	private void AdjustAttributesByName()
	{
		if (!string.IsNullOrEmpty(AutomaticFields.Find((string value) => value.Equals(_fieldInternalName, StringComparison.OrdinalIgnoreCase))))
		{
			_attributes = FieldAttribute.ReadOnly | FieldAttribute.Automatic;
		}
		else if (_fieldInternalName.Equals("Attachments", StringComparison.OrdinalIgnoreCase))
		{
			_attributes = FieldAttribute.Automatic;
		}
		else if (_fieldType.Equals("Calculated", StringComparison.OrdinalIgnoreCase))
		{
			_attributes = FieldAttribute.ReadOnly;
		}
	}

	internal ListField(EnhancedBinaryReader reader)
	{
		Deserialize(reader);
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_fieldInternalName);
		writer.Write(_fieldHiddenInternalName);
		writer.Write(_fieldType);
		writer.Write(_required);
		writer.Write(_appendOnly);
		writer.Write((int)_attributes);
		writer.Write(_auxDomName);
		writer.Write(_showFieldName);
	}

	internal void Deserialize(EnhancedBinaryReader reader)
	{
		_fieldInternalName = reader.ReadString();
		_fieldHiddenInternalName = reader.ReadString();
		_fieldType = reader.ReadString();
		_required = reader.ReadBoolean();
		_appendOnly = reader.ReadBoolean();
		int attributes = reader.ReadInt32();
		_attributes = (FieldAttribute)attributes;
		_auxDomName = reader.ReadString();
		_showFieldName = reader.ReadString();
	}

	internal void SetPropertyFromXml(SPListItem listItem, XPathNavigator node, Document document)
	{
		if ((_attributes & FieldAttribute.ReadOnly) != FieldAttribute.ReadOnly)
		{
			EnsureConnector();
			_connector.SetPropertyFromXml(listItem, node, this, document);
		}
	}

	internal XPathNavigator GetNodeByField(XPathNavigator parentNode)
	{
		string xpath = string.Format(CultureInfo.InvariantCulture, "*[local-name()='{0}']", new object[1] { FieldInternalName });
		return parentNode.SelectSingleNode(xpath);
	}

	private void EnsureConnector()
	{
		if (_connector == null)
		{
			_connector = ItemFieldConnector.GetFieldConnector(this);
		}
	}

	internal bool CanUseInQuery()
	{
		EnsureConnector();
		return _connector.CanUseInQuery();
	}
}
