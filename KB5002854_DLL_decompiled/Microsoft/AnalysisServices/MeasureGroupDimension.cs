using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("9BD35E38-ED73-4d48-B3F7-7D18241C115C")]
[XmlInclude(typeof(DataMiningMeasureGroupDimension))]
[XmlInclude(typeof(DegenerateMeasureGroupDimension))]
[XmlInclude(typeof(ManyToManyMeasureGroupDimension))]
[XmlInclude(typeof(ReferenceMeasureGroupDimension))]
[XmlInclude(typeof(RegularMeasureGroupDimension))]
[XmlType("MeasureGroup/Dimension")]
public abstract class MeasureGroupDimension : ModelComponent, ICloneable
{
	private string cubeDimensionID;

	private MeasureGroupDimensionBinding source;

	protected internal override string FriendlyName
	{
		get
		{
			CubeDimension cubeDimensionOrNull = CubeDimensionOrNull;
			if (cubeDimensionOrNull != null)
			{
				return ((NamedComponent)cubeDimensionOrNull).Name;
			}
			return cubeDimensionID;
		}
	}

	protected internal override string KeyForCollection => CubeDimensionID;

	[Browsable(false)]
	[XmlElement(IsNullable = false)]
	public string CubeDimensionID
	{
		get
		{
			return cubeDimensionID;
		}
		set
		{
			if (value != cubeDimensionID)
			{
				if (((ModelComponent)this).OwningCollection != null)
				{
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("CubeDimensionID", typeof(MeasureGroupDimension).Name));
				}
				cubeDimensionID = Utils.Trim(value);
			}
		}
	}

	[LocalizedDescription("PropertyDescription_MeasureGroupDimension_Source")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public MeasureGroupDimensionBinding Source
	{
		get
		{
			return source;
		}
		set
		{
			source = (MeasureGroupDimensionBinding)Binding.ChangeValue(this, source, value);
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public CubeDimension CubeDimension
	{
		get
		{
			if (cubeDimensionID != null)
			{
				return CubeDimensionOrException;
			}
			return null;
		}
	}

	internal CubeDimension CubeDimensionOrException => ParentCubeOrException.Dimensions[cubeDimensionID];

	internal CubeDimension CubeDimensionOrNull
	{
		get
		{
			if (cubeDimensionID != null)
			{
				return ParentCubeOrNull?.Dimensions.Find(cubeDimensionID);
			}
			return null;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Dimension Dimension
	{
		get
		{
			if (cubeDimensionID != null)
			{
				return DimensionOrException;
			}
			return null;
		}
	}

	internal Dimension DimensionOrException => CubeDimensionOrException.DimensionOrException;

	internal Dimension DimensionOrNull => CubeDimensionOrNull?.DimensionOrNull;

	internal MeasureGroup ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MeasureGroup));
			}
			return (MeasureGroup)(object)parent;
		}
	}

	internal MeasureGroup ParentOrNull => (MeasureGroup)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public MeasureGroup Parent => ParentOrNull;

	internal Cube ParentCubeOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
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
			return (Server)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Server ParentServer => ParentServerOrNull;

	object ICloneable.Clone()
	{
		return Clone();
	}

	protected internal override void BeforeRemove(bool cleanUp)
	{
		if (!cleanUp)
		{
			return;
		}
		MeasureGroup parentOrNull = ParentOrNull;
		if (parentOrNull == null)
		{
			return;
		}
		string text = CubeDimensionID;
		foreach (AggregationDesign item in (ModelComponentCollection)parentOrNull.AggregationDesigns)
		{
			((ModelComponentCollection)item.Dimensions).Remove(text, true, false);
			foreach (Aggregation item2 in (ModelComponentCollection)item.Aggregations)
			{
				((ModelComponentCollection)item2.Dimensions).Remove(text, true, false);
			}
		}
	}

	protected internal override void AfterRemove(ModelComponentCollection collection)
	{
		if (!(collection.Parent is MeasureGroup { ParentOrNull: { } parentOrNull } measureGroup))
		{
			return;
		}
		foreach (MeasureGroup item in (ModelComponentCollection)parentOrNull.MeasureGroups)
		{
			if (item.Dimensions.Find(cubeDimensionID) is ManyToManyMeasureGroupDimension manyToManyMeasureGroupDimension && manyToManyMeasureGroupDimension.MeasureGroupOrNull == measureGroup)
			{
				item.Dimensions.Remove(cubeDimensionID);
			}
		}
		StringCollection stringCollection = new StringCollection();
		foreach (MeasureGroupDimension item2 in collection)
		{
			if (item2 is ReferenceMeasureGroupDimension && Utils.AreIDsEqual(((ReferenceMeasureGroupDimension)item2).IntermediateCubeDimensionID, cubeDimensionID))
			{
				stringCollection.Add(item2.CubeDimensionID);
			}
		}
		int i = 0;
		for (int count = stringCollection.Count; i < count; i++)
		{
			collection.Remove(stringCollection[i], true, false);
		}
	}

	protected MeasureGroupDimension()
	{
	}

	protected MeasureGroupDimension(string cubeDimensionId)
	{
		CubeDimensionID = cubeDimensionId;
	}

	public MeasureGroupDimension CopyTo(MeasureGroupDimension obj)
	{
		((ModelComponent)this).CopyTo((ModelComponent)(object)obj);
		obj.CubeDimensionID = CubeDimensionID;
		obj.Source = MeasureGroupDimensionBinding.Copy(Source, obj.Source);
		return obj;
	}

	public abstract MeasureGroupDimension Clone();

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (!((ModelComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		if (CubeDimensionOrNull == null)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceIsInvalid(SR.CubeDimension, cubeDimensionID, "CubeDimensionID"));
			return false;
		}
		return true;
	}

	internal virtual void Validate(ValidationResultCollection results, ValidationOptions flags, ServerEdition serverEdition, DismissedValidationRuleCollection dismissedRules, DismissedValidationResultCollection dismissedResults)
	{
	}

	public override string ToString()
	{
		CubeDimension cubeDimensionOrNull = CubeDimensionOrNull;
		if (cubeDimensionOrNull != null)
		{
			return ((object)cubeDimensionOrNull).ToString();
		}
		if (cubeDimensionID != null && cubeDimensionID.Length > 0)
		{
			return cubeDimensionID;
		}
		return ((ModelComponent)this).ToString();
	}

	internal abstract bool HasSameDimensionalityAndGranularity(MeasureGroupDimension obj);
}
