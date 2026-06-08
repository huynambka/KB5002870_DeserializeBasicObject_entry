using System;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public sealed class RelationshipEndAttribute : ModelComponent, ICloneable
{
	private string attributeID;

	protected internal override string FriendlyName => attributeID;

	protected internal override string KeyForCollection => AttributeID;

	[LocalizedDescription("PropertyDescription_RelationshipEndAttribute_AttributeID")]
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
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("AttributeID", typeof(RelationshipEndAttribute).Name));
				}
				attributeID = Utils.Trim(value);
			}
		}
	}

	public RelationshipEndAttribute()
	{
	}

	public RelationshipEndAttribute(string attributeID)
	{
		AttributeID = attributeID;
	}

	object ICloneable.Clone()
	{
		return CopyTo(new RelationshipEndAttribute());
	}

	public RelationshipEndAttribute Clone()
	{
		return CopyTo(new RelationshipEndAttribute());
	}

	public RelationshipEndAttribute CopyTo(RelationshipEndAttribute obj)
	{
		((ModelComponent)this).CopyTo((ModelComponent)(object)obj);
		obj.AttributeID = AttributeID;
		return obj;
	}
}
