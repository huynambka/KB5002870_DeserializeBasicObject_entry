using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.AnalysisServices.Design.MemberPropertyDesigner, Microsoft.AnalysisServices.Design", typeof(IDesigner))]
[Guid("7BE640AB-7EF4-4e4c-A97E-1BE1AF45BA19")]
public sealed class AttributeRelationship : ModelComponent, ICloneable
{
	private string attributeID;

	private RelationshipType relationshipType = RelationshipType.Flexible;

	private Cardinality cardinality;

	private Optionality optionality;

	private OverrideBehavior overrideBehavior = OverrideBehavior.Strong;

	private string name;

	private bool visible = true;

	private TranslationCollection translations;

	protected internal override string KeyForCollection => AttributeID;

	[Browsable(false)]
	[XmlElement(IsNullable = false)]
	public string AttributeID
	{
		get
		{
			return attributeID;
		}
		set
		{
			if (value != attributeID)
			{
				if (((ModelComponent)this).OwningCollection != null)
				{
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("AttributeID", typeof(AttributeRelationship).Name));
				}
				attributeID = Utils.Trim(value);
			}
		}
	}

	[DefaultValue(RelationshipType.Flexible)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_AttributeRelationship_RelationshipType")]
	public RelationshipType RelationshipType
	{
		get
		{
			return relationshipType;
		}
		set
		{
			relationshipType = value;
		}
	}

	[DefaultValue(Cardinality.Many)]
	[LocalizedDescription("PropertyDescription_AttributeRelationship_Cardinality")]
	public Cardinality Cardinality
	{
		get
		{
			return cardinality;
		}
		set
		{
			cardinality = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(Optionality.Mandatory)]
	[LocalizedDescription("PropertyDescription_AttributeRelationship_Optionality")]
	public Optionality Optionality
	{
		get
		{
			return optionality;
		}
		set
		{
			optionality = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(OverrideBehavior.Strong)]
	[LocalizedDescription("PropertyDescription_AttributeRelationship_OverrideBehavior")]
	public OverrideBehavior OverrideBehavior
	{
		get
		{
			return overrideBehavior;
		}
		set
		{
			overrideBehavior = value;
		}
	}

	[LocalizedDescription("PropertyDescription_AttributeRelationship_Name")]
	[XmlElement(IsNullable = false)]
	public string Name
	{
		get
		{
			if (name == null)
			{
				DimensionAttribute attributeOrNull = AttributeOrNull;
				if (attributeOrNull != null)
				{
					return ((NamedComponent)attributeOrNull).Name;
				}
				return null;
			}
			return name;
		}
		set
		{
			name = Utils.Trim(value);
		}
	}

	[DefaultValue(true)]
	[LocalizedDescription("PropertyDescription_AttributeRelationship_Visible")]
	public bool Visible
	{
		get
		{
			return visible;
		}
		set
		{
			visible = value;
		}
	}

	[Browsable(false)]
	[XmlArray]
	public TranslationCollection Translations => translations;

	[LocalizedCategory("PropertyCategory_Basic")]
	[LocalizedDescription("PropertyDescription_AttributeRelationship_Attribute")]
	[MergableProperty(false)]
	[ReadOnly(false)]
	[TypeConverter("Microsoft.AnalysisServices.Design.MemberPropertyAttributeTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlIgnore]
	public DimensionAttribute Attribute
	{
		get
		{
			if (attributeID != null)
			{
				return AttributeOrException;
			}
			return null;
		}
		set
		{
			if (value == null)
			{
				AttributeID = null;
			}
			else
			{
				AttributeID = ((NamedComponent)value).ID;
			}
		}
	}

	internal DimensionAttribute AttributeOrException => ParentDimensionOrException.Attributes[attributeID];

	internal DimensionAttribute AttributeOrNull => ParentDimensionOrNull?.Attributes.Find(attributeID);

	internal bool IsRedundant
	{
		get
		{
			DimensionAttribute parent = Parent;
			DimensionAttribute attributeOrNull = AttributeOrNull;
			Hashtable hashtable = new Hashtable();
			if (attributeOrNull == null || attributeOrNull == parent)
			{
				return false;
			}
			foreach (AttributeRelationship item in ((ModelComponent)this).OwningCollection)
			{
				if (item == this)
				{
					continue;
				}
				DimensionAttribute attributeOrNull2 = item.AttributeOrNull;
				if (attributeOrNull2 != null && attributeOrNull2 != parent && attributeOrNull2 != attributeOrNull)
				{
					hashtable.Clear();
					hashtable.Add(parent, null);
					if (DimensionAttribute.PathExists(attributeOrNull2, attributeOrNull, hashtable))
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	protected internal override string FriendlyName
	{
		get
		{
			if (name != null)
			{
				return name;
			}
			DimensionAttribute attributeOrNull = AttributeOrNull;
			if (attributeOrNull != null)
			{
				return ((NamedComponent)attributeOrNull).Name;
			}
			return attributeID;
		}
	}

	internal DimensionAttribute ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(DimensionAttribute));
			}
			return (DimensionAttribute)(object)parent;
		}
	}

	internal DimensionAttribute ParentOrNull => (DimensionAttribute)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public DimensionAttribute Parent => ParentOrNull;

	internal Dimension ParentDimensionOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(DimensionAttribute));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Dimension));
			}
			return (Dimension)(object)parent;
		}
	}

	internal Dimension ParentDimensionOrNull
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			return (Dimension)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Dimension ParentDimension => ParentDimensionOrNull;

	internal Database ParentDatabaseOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(DimensionAttribute));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Dimension));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Database));
			}
			return (Database)(object)parent;
		}
	}

	internal Database ParentDatabaseOrNull
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			parent = parent.Parent;
			if (parent == null)
			{
				return null;
			}
			return (Database)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Database ParentDatabase => ParentDatabaseOrNull;

	internal Server ParentServerOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(DimensionAttribute));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Dimension));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Database));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Server));
			}
			return (Server)(object)parent;
		}
	}

	internal Server ParentServerOrNull
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			parent = parent.Parent;
			if (parent == null)
			{
				return null;
			}
			parent = parent.Parent;
			if (parent == null)
			{
				return null;
			}
			return (Server)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Server ParentServer => ParentServerOrNull;

	private void Initialize()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		translations = new TranslationCollection((ModelComponent)(object)this);
	}

	object ICloneable.Clone()
	{
		return CopyTo(new AttributeRelationship());
	}

	public AttributeRelationship()
	{
		Initialize();
	}

	public AttributeRelationship(string attributeId)
	{
		Initialize();
		AttributeID = attributeId;
	}

	public AttributeRelationship CopyTo(AttributeRelationship obj)
	{
		((ModelComponent)this).CopyTo((ModelComponent)(object)obj);
		obj.AttributeID = AttributeID;
		obj.RelationshipType = RelationshipType;
		obj.Cardinality = Cardinality;
		obj.Optionality = Optionality;
		obj.OverrideBehavior = OverrideBehavior;
		obj.Name = Name;
		obj.Visible = Visible;
		((ModelComponentCollection)Translations).CopyTo((ModelComponentCollection)(object)obj.Translations);
		return obj;
	}

	public AttributeRelationship Clone()
	{
		return CopyTo(new AttributeRelationship());
	}
}
