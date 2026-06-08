using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("A590CCBA-97D1-4ce7-8D8A-9D593313B2C3")]
public sealed class AttributeBinding : Binding
{
	private string attributeID;

	private AttributeBindingType type = AttributeBindingType.Name;

	private int ordinal;

	[LocalizedDescription("PropertyDescription_AttributeBinding_AttributeID")]
	[XmlElement(IsNullable = false)]
	public string AttributeID
	{
		get
		{
			return attributeID;
		}
		set
		{
			attributeID = Utils.Trim(value);
		}
	}

	[LocalizedDescription("PropertyDescription_AttributeBinding_Type")]
	public AttributeBindingType Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
		}
	}

	[DefaultValue(0)]
	[LocalizedDescription("PropertyDescription_AttributeBinding_Ordinal")]
	public int Ordinal
	{
		get
		{
			return ordinal;
		}
		set
		{
			ordinal = value;
		}
	}

	public AttributeBinding()
	{
	}

	public AttributeBinding(string attributeId, AttributeBindingType type)
	{
		AttributeID = attributeId;
		Type = type;
	}

	public AttributeBinding(string attributeId, AttributeBindingType type, int ordinal)
	{
		AttributeID = attributeId;
		Type = type;
		Ordinal = ordinal;
	}

	public override Binding Clone()
	{
		return new AttributeBinding(AttributeID, Type, Ordinal);
	}

	public override string ToString()
	{
		return AttributeID;
	}
}
