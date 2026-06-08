using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300/300")]
public class RelationshipEnd : ModelComponent
{
	private string role;

	private Multiplicity multiplicity;

	private RelationshipEndVisualizationProperties visualizationProperties = new RelationshipEndVisualizationProperties();

	private string dimensionID;

	private RelationshipEndAttributeCollection attributes;

	private TranslationCollection translations;

	protected internal override string FriendlyName => role;

	protected internal override string KeyForCollection => null;

	[XmlElement(IsNullable = false, Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
	public string Role
	{
		get
		{
			return role;
		}
		set
		{
			role = value;
		}
	}

	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300/300")]
	public Multiplicity Multiplicity
	{
		get
		{
			return multiplicity;
		}
		set
		{
			multiplicity = value;
		}
	}

	[XmlElement(IsNullable = false, Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
	public RelationshipEndVisualizationProperties VisualizationProperties
	{
		get
		{
			return visualizationProperties;
		}
		set
		{
			visualizationProperties = value;
		}
	}

	[XmlElement(IsNullable = false, Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
	public string DimensionID
	{
		get
		{
			return dimensionID;
		}
		set
		{
			dimensionID = Utils.Trim(value);
		}
	}

	[Browsable(false)]
	[XmlArray(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
	[XmlArrayItem("Attribute")]
	public RelationshipEndAttributeCollection Attributes => attributes;

	[Browsable(false)]
	[XmlArray(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
	public TranslationCollection Translations => translations;

	internal RelationshipEnd()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		attributes = new RelationshipEndAttributeCollection(this);
		translations = new TranslationCollection((ModelComponent)(object)this);
	}

	public RelationshipEnd CopyTo(RelationshipEnd obj)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (obj == this)
		{
			throw new InvalidOperationException(SR.Copy_DestinationIsSelf);
		}
		obj.Role = Role;
		obj.Multiplicity = Multiplicity;
		obj.VisualizationProperties = RelationshipEndVisualizationProperties.CopyTo(VisualizationProperties, obj.VisualizationProperties);
		obj.DimensionID = DimensionID;
		((ModelComponentCollection)Attributes).CopyTo((ModelComponentCollection)(object)obj.Attributes);
		((ModelComponentCollection)Translations).CopyTo((ModelComponentCollection)(object)obj.Translations);
		return obj;
	}
}
