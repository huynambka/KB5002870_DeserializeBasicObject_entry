using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("28E086A9-7107-40d6-A878-77DA5BD59E12")]
public sealed class AttributePermission : ModelComponent, ICloneable
{
	private string attributeID;

	private string description;

	private string allowedSet;

	private string deniedSet;

	private string defaultMember;

	private string visualTotals = "0";

	protected internal override string KeyForCollection => AttributeID;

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
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("AttributeID", typeof(AttributePermission).Name));
				}
				attributeID = Utils.Trim(value);
			}
		}
	}

	[XmlElement(IsNullable = false)]
	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	[XmlElement(IsNullable = false)]
	public string AllowedSet
	{
		get
		{
			return allowedSet;
		}
		set
		{
			allowedSet = Utils.Trim(value);
		}
	}

	[XmlElement(IsNullable = false)]
	public string DeniedSet
	{
		get
		{
			return deniedSet;
		}
		set
		{
			deniedSet = Utils.Trim(value);
		}
	}

	[XmlElement(IsNullable = false)]
	public string DefaultMember
	{
		get
		{
			return defaultMember;
		}
		set
		{
			defaultMember = Utils.Trim(value);
		}
	}

	[DefaultValue("0")]
	[XmlElement(IsNullable = false)]
	public string VisualTotals
	{
		get
		{
			return visualTotals;
		}
		set
		{
			visualTotals = Utils.Trim(value);
		}
	}

	[Browsable(false)]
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
	}

	internal DimensionAttribute AttributeOrException
	{
		get
		{
			IModelComponent parentOrException = ParentOrException;
			if (parentOrException is DimensionPermission)
			{
				return ((DimensionPermission)(object)parentOrException).ParentOrException.Attributes[attributeID];
			}
			return ((CubeDimensionPermission)(object)parentOrException).DimensionOrException.Attributes[attributeID];
		}
	}

	internal DimensionAttribute AttributeOrNull
	{
		get
		{
			IModelComponent parentOrNull = ParentOrNull;
			Dimension dimension = null;
			if (parentOrNull is DimensionPermission)
			{
				dimension = ((DimensionPermission)(object)parentOrNull).ParentOrNull;
			}
			else if (parentOrNull is CubeDimensionPermission)
			{
				dimension = ((CubeDimensionPermission)(object)parentOrNull).DimensionOrNull;
			}
			return dimension?.Attributes.Find(attributeID);
		}
	}

	internal CubeAttribute CubeAttributeOrNull
	{
		get
		{
			IModelComponent parentOrNull = ParentOrNull;
			if (parentOrNull is CubeDimensionPermission)
			{
				return ((CubeDimensionPermission)(object)parentOrNull).CubeDimensionOrNull?.Attributes.Find(attributeID);
			}
			return null;
		}
	}

	protected internal override string FriendlyName
	{
		get
		{
			DimensionAttribute attributeOrNull = AttributeOrNull;
			if (attributeOrNull != null)
			{
				return ((NamedComponent)attributeOrNull).Name;
			}
			return attributeID;
		}
	}

	internal IModelComponent ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(IModelComponent));
			}
			return parent;
		}
	}

	internal IModelComponent ParentOrNull => ((ModelComponent)this).Parent;

	object ICloneable.Clone()
	{
		return CopyTo(new AttributePermission());
	}

	public AttributePermission()
	{
	}

	public AttributePermission(string attributeId)
	{
		AttributeID = attributeId;
	}

	public AttributePermission CopyTo(AttributePermission obj)
	{
		((ModelComponent)this).CopyTo((ModelComponent)(object)obj);
		obj.AttributeID = AttributeID;
		obj.Description = Description;
		obj.AllowedSet = AllowedSet;
		obj.DeniedSet = DeniedSet;
		obj.DefaultMember = DefaultMember;
		obj.VisualTotals = VisualTotals;
		return obj;
	}

	public AttributePermission Clone()
	{
		return CopyTo(new AttributePermission());
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (!((ModelComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		if (((ModelComponent)this).Parent is CubeDimensionPermission)
		{
			if (CubeAttributeOrNull == null)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceIsInvalid(SR.CubeAttribute, attributeID, "AttributeID"));
				return false;
			}
		}
		else if (AttributeOrNull == null)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceIsInvalid(SR.DimensionAttribute, attributeID, "AttributeID"));
			return false;
		}
		return true;
	}
}
