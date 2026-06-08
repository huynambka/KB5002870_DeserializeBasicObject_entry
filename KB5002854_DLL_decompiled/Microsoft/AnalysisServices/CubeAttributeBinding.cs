using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("398A84EF-F7F5-405e-A642-3C3CE569257F")]
public sealed class CubeAttributeBinding : Binding
{
	private string cubeID;

	private string cubeDimensionID;

	private string attributeID;

	private AttributeBindingType type;

	private int ordinal;

	[LocalizedDescription("PropertyDescription_CubeAttributeBinding_CubeID")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string CubeID
	{
		get
		{
			return cubeID;
		}
		set
		{
			cubeID = Utils.Trim(value);
		}
	}

	[LocalizedDescription("PropertyDescription_CubeAttributeBinding_CubeDimensionID")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string CubeDimensionID
	{
		get
		{
			return cubeDimensionID;
		}
		set
		{
			cubeDimensionID = Utils.Trim(value);
		}
	}

	[LocalizedDescription("PropertyDescription_CubeAttributeBinding_AttributeID")]
	[ReadOnly(true)]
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

	[LocalizedDescription("PropertyDescription_CubeAttributeBinding_Type")]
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
	[LocalizedDescription("PropertyDescription_CubeAttributeBinding_Ordinal")]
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

	public CubeAttributeBinding()
	{
		cubeID = null;
		cubeDimensionID = null;
		attributeID = null;
		type = AttributeBindingType.All;
		ordinal = 0;
	}

	public CubeAttributeBinding(string cubeId, string cubeDimensionId, string attributeId, AttributeBindingType type)
	{
		CubeID = cubeId;
		CubeDimensionID = cubeDimensionId;
		AttributeID = attributeId;
		Type = type;
		Ordinal = 0;
	}

	public CubeAttributeBinding(string cubeId, string cubeDimensionId, string attributeId, AttributeBindingType type, int ordinal)
	{
		CubeID = cubeId;
		CubeDimensionID = cubeDimensionId;
		AttributeID = attributeId;
		Type = type;
		Ordinal = ordinal;
	}

	public override Binding Clone()
	{
		return new CubeAttributeBinding(CubeID, CubeDimensionID, AttributeID, Type, Ordinal);
	}

	public override string ToString()
	{
		return CubeID + "." + CubeDimensionID + "." + AttributeID;
	}
}
