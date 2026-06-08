using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("7B6B477F-41B9-4310-84E0-E0C4F57A55D9")]
public sealed class MeasureGroupAttribute : ModelComponent, ICloneable
{
	private string attributeID;

	private DataItemCollection keyColumns;

	private MeasureGroupAttributeType type;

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
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("AttributeID", typeof(MeasureGroupAttribute).Name));
				}
				attributeID = Utils.Trim(value);
			}
		}
	}

	[MergableProperty(false)]
	[TypeConverter("Microsoft.AnalysisServices.Design.KeyColumnsTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlArrayItem("KeyColumn")]
	[XmlArray]
	public DataItemCollection KeyColumns => keyColumns;

	[DefaultValue(MeasureGroupAttributeType.Regular)]
	public MeasureGroupAttributeType Type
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

	internal DimensionAttribute AttributeOrException => ParentOrException.DimensionOrException.Attributes[attributeID];

	internal DimensionAttribute AttributeOrNull
	{
		get
		{
			if (attributeID != null)
			{
				return ParentOrNull?.DimensionOrNull?.Attributes.Find(attributeID);
			}
			return null;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public CubeAttribute CubeAttribute
	{
		get
		{
			if (attributeID != null)
			{
				return CubeAttributeOrException;
			}
			return null;
		}
	}

	internal CubeAttribute CubeAttributeOrException => ParentOrException.CubeDimensionOrException.Attributes[attributeID];

	internal CubeAttribute CubeAttributeOrNull
	{
		get
		{
			if (attributeID != null)
			{
				return ParentOrNull?.CubeDimensionOrNull?.Attributes.Find(attributeID);
			}
			return null;
		}
	}

	internal MeasureGroupDimension ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MeasureGroupDimension));
			}
			return (MeasureGroupDimension)(object)parent;
		}
	}

	internal MeasureGroupDimension ParentOrNull => (MeasureGroupDimension)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public MeasureGroupDimension Parent => ParentOrNull;

	internal MeasureGroup ParentMeasureGroupOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MeasureGroupDimension));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MeasureGroup));
			}
			return (MeasureGroup)(object)parent;
		}
	}

	internal MeasureGroup ParentMeasureGroupOrNull
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			return (MeasureGroup)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public MeasureGroup ParentMeasureGroup => ParentMeasureGroupOrNull;

	internal Cube ParentCubeOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MeasureGroupDimension));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MeasureGroup));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Cube));
			}
			return (Cube)(object)parent;
		}
	}

	internal Cube ParentCubeOrNull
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
			return (Cube)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Cube ParentCube => ParentCubeOrNull;

	internal Database ParentDatabaseOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MeasureGroupDimension));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MeasureGroup));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Cube));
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
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MeasureGroupDimension));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MeasureGroup));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Cube));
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
		keyColumns = new DataItemCollection((ModelComponent)(object)this);
	}

	object ICloneable.Clone()
	{
		return CopyTo(new MeasureGroupAttribute());
	}

	public MeasureGroupAttribute()
	{
		Initialize();
	}

	public MeasureGroupAttribute(string attributeId)
	{
		Initialize();
		AttributeID = attributeId;
	}

	public MeasureGroupAttribute CopyTo(MeasureGroupAttribute obj)
	{
		((ModelComponent)this).CopyTo((ModelComponent)(object)obj);
		obj.AttributeID = AttributeID;
		obj.Type = Type;
		KeyColumns.CopyTo(obj.KeyColumns);
		return obj;
	}

	public MeasureGroupAttribute Clone()
	{
		return CopyTo(new MeasureGroupAttribute());
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (!((ModelComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		DimensionAttribute attributeOrNull = AttributeOrNull;
		if (attributeOrNull == null)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceIsInvalid(SR.DimensionAttribute, attributeID, "AttributeID"));
			return false;
		}
		int count2 = keyColumns.Count;
		if (count2 > 0)
		{
			DataItemCollection dataItemCollection = attributeOrNull.KeyColumns;
			if (count2 != dataItemCollection.Count)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.MeasureGroupAttribute_KeyColumnsCountDontMatch(count2, dataItemCollection.Count));
			}
			else
			{
				Dimension parent = attributeOrNull.Parent;
				bool flag = parent != null && (parent.UnknownMember == UnknownMemberBehavior.Hidden || parent.UnknownMember == UnknownMemberBehavior.Visible);
				for (int i = 0; i < count2; i++)
				{
					DataItem dataItem = keyColumns[i];
					DataItem dataItem2 = dataItemCollection[i];
					if (dataItem.DataType != dataItem2.DataType)
					{
						errors.Add((IModelComponent)(object)this, ValidationSR.MeasureGroupAttribute_KeyColumnDataTypeDoesnMatch(i, dataItem.DataType.ToString(), dataItem2.DataType.ToString()));
					}
					if (dataItem.NullProcessing == NullProcessing.UnknownMember && !flag)
					{
						errors.Add((IModelComponent)(object)this, ValidationSR.DataItem_NullProcessing_UnknownMemberForKey(AllowedBindingsHelper.MeasureGroupAttributeKeyColumns, i));
					}
				}
			}
		}
		if (Type == MeasureGroupAttributeType.Granularity)
		{
			CubeAttribute cubeAttributeOrNull = CubeAttributeOrNull;
			if (attributeOrNull.Usage == AttributeUsage.Parent)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.MeasureGroupAttribute_AParentAttributeCannotBeGranularity);
			}
			if (cubeAttributeOrNull != null)
			{
				if (!cubeAttributeOrNull.AttributeHierarchyEnabled)
				{
					errors.Add((IModelComponent)(object)this, ValidationSR.MeasureGroupAttribute_GranularityRequiresAttributeHierarchyEnabled);
				}
			}
			else if (!attributeOrNull.AttributeHierarchyEnabled)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.MeasureGroupAttribute_GranularityRequiresAttributeHierarchyEnabled);
			}
		}
		return count == errors.Count;
	}
}
