using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class PerspectiveMeasure : NamedMetadataObject
{
	internal class Body : MetadataObjectBody<PerspectiveMeasure>
	{
		internal DateTime ModifiedTime;

		internal ParentLink<PerspectiveMeasure, PerspectiveTable> PerspectiveTableID;

		internal CrossLink<PerspectiveMeasure, Measure> MeasureID;

		internal string localName;

		public Body(PerspectiveMeasure owner)
			: base(owner)
		{
			base.owner = owner;
			ModifiedTime = DateTime.MinValue;
			PerspectiveTableID = new ParentLink<PerspectiveMeasure, PerspectiveTable>(owner, "PerspectiveTable");
			MeasureID = new CrossLink<PerspectiveMeasure, Measure>(owner, "Measure");
		}

		internal bool IsEqualTo(Body other, CopyContext context)
		{
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				if (!PerspectiveTableID.IsEqualTo(other.PerspectiveTableID, context))
				{
					return false;
				}
				PerspectiveTableID.CopyFrom(other.PerspectiveTableID, context);
			}
			if (!MeasureID.IsEqualTo(other.MeasureID, context))
			{
				return false;
			}
			return true;
		}

		internal void CopyFrom(Body other, CopyContext context)
		{
			if ((context.Flags & CopyFlags.CloningBody) == CopyFlags.CloningBody)
			{
				CopyFrom(other);
				return;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ModifiedTime = other.ModifiedTime;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				PerspectiveTableID.CopyFrom(other.PerspectiveTableID, context);
			}
			MeasureID.CopyFrom(other.MeasureID, context);
			localName = other.localName;
		}

		internal void CopyFrom(Body other)
		{
			ModifiedTime = other.ModifiedTime;
			PerspectiveTableID.CopyFrom(other.PerspectiveTableID, ObjectChangeTracker.BodyCloneContext);
			MeasureID.CopyFrom(other.MeasureID, ObjectChangeTracker.BodyCloneContext);
			localName = other.localName;
		}

		public override void CopyFrom(MetadataObjectBody<PerspectiveMeasure> other, CopyContext context)
		{
			base.CopyFrom(other, context);
			CopyFrom((Body)other, context);
		}

		internal void CompareWith(Body other, CompareContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				context.RegisterPropertyChange(base.Owner, "ModifiedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.ModifiedTime, ModifiedTime);
			}
			PerspectiveTableID.CompareWith(other.PerspectiveTableID, "PerspectiveTableID", "PerspectiveTable", PropertyFlags.ReadOnly, context);
			MeasureID.CompareWith(other.MeasureID, "MeasureID", "Measure", PropertyFlags.None, context);
		}

		public override void CompareWith(IMetadataObjectBody other, CompareContext context)
		{
			base.CompareWith(other, context);
			CompareWith((Body)other, context);
		}
	}

	internal Body body;

	private PerspectiveMeasureAnnotationCollection _Annotations;

	public override ObjectType ObjectType => ObjectType.PerspectiveMeasure;

	public override MetadataObject Parent
	{
		get
		{
			return body.PerspectiveTableID.Object;
		}
		internal set
		{
			MetadataObject.UpdateMetadataObjectParent(body.PerspectiveTableID, (PerspectiveTable)value);
		}
	}

	internal override ObjectId ParentId => body.PerspectiveTableID.ObjectID;

	internal override IMetadataObjectBody _Body
	{
		get
		{
			return body;
		}
		set
		{
			body = (Body)value;
		}
	}

	public PerspectiveMeasureAnnotationCollection Annotations => _Annotations;

	public override string Name
	{
		get
		{
			if (Measure != null)
			{
				return Measure.Name;
			}
			return body.localName;
		}
		set
		{
			if (Measure == null)
			{
				body.localName = value;
				return;
			}
			throw new InvalidOperationException(TomSR.Exception_NameCannotBeSetForReferencedObjects);
		}
	}

	public DateTime ModifiedTime
	{
		get
		{
			return body.ModifiedTime;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.ModifiedTime, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "ModifiedTime", typeof(DateTime), body.ModifiedTime, value);
				DateTime modifiedTime = body.ModifiedTime;
				body.ModifiedTime = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "ModifiedTime", typeof(DateTime), modifiedTime, value);
			}
		}
	}

	public PerspectiveTable PerspectiveTable
	{
		get
		{
			return body.PerspectiveTableID.Object;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.PerspectiveTableID.Object, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "PerspectiveTable", typeof(PerspectiveTable), body.PerspectiveTableID.Object, value);
				PerspectiveTable oldValue = body.PerspectiveTableID.Object;
				body.PerspectiveTableID.Object = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "PerspectiveTable", typeof(PerspectiveTable), oldValue, value);
			}
		}
	}

	internal ObjectId _PerspectiveTableID
	{
		get
		{
			return body.PerspectiveTableID.ObjectID;
		}
		set
		{
			body.PerspectiveTableID.ObjectID = value;
		}
	}

	public Measure Measure
	{
		get
		{
			return body.MeasureID.Object;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.MeasureID.Object, value))
			{
				if (body.MeasureID.Object != null)
				{
					throw new InvalidOperationException(TomSR.Exception_CantChangeImmutableProperty("Measure", "PerspectiveMeasure"));
				}
				ObjectChangeTracker.RegisterPropertyChanging(this, "Measure", typeof(Measure), body.MeasureID.Object, value);
				Measure oldValue = body.MeasureID.Object;
				body.MeasureID.Object = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Measure", typeof(Measure), oldValue, value);
			}
		}
	}

	internal ObjectId _MeasureID
	{
		get
		{
			return body.MeasureID.ObjectID;
		}
		set
		{
			body.MeasureID.ObjectID = value;
		}
	}

	internal override string GetFormattedObjectPath()
	{
		if (Measure != null)
		{
			if (PerspectiveTable != null && PerspectiveTable.Table != null)
			{
				if (PerspectiveTable.Perspective != null)
				{
					return TomSR.ObjectPath_PerspectiveMeasure_3Args(Measure.Name, PerspectiveTable.Table.Name, PerspectiveTable.Perspective.Name);
				}
				return TomSR.ObjectPath_PerspectiveMeasure_2Args(Measure.Name, PerspectiveTable.Table.Name);
			}
			return TomSR.ObjectPath_PerspectiveMeasure_1Args(Measure.Name);
		}
		return TomSR.ObjectPath_PerspectiveMeasure_0Args;
	}

	public PerspectiveMeasure()
	{
		body = new Body(this);
		_Annotations = new PerspectiveMeasureAnnotationCollection(this);
	}

	internal PerspectiveMeasure(StringComparerInfo comparerInfo)
	{
		body = new Body(this);
		_Annotations = new PerspectiveMeasureAnnotationCollection(this, comparerInfo);
	}

	internal override ITxObjectBody CreateBody()
	{
		return new Body(this);
	}

	internal override MetadataObject CreateObjectOfSameType()
	{
		return new PerspectiveMeasure();
	}

	internal override IMetadataObjectCollection GetParentCollection(MetadataObject parent)
	{
		return ((PerspectiveTable)parent).PerspectiveMeasures;
	}

	internal override void ResolveLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.PerspectiveTableID.ResolveById(objectMap, throwIfCantResolve);
		body.MeasureID.ResolveById(objectMap, throwIfCantResolve);
		if (Parent != null)
		{
			((PerspectiveTable)Parent).PerspectiveMeasures.Add(this);
		}
	}

	internal override void ResolveCrossLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.MeasureID.ResolveById(objectMap, throwIfCantResolve);
	}

	internal override IEnumerable<IMetadataObjectCollection> GetChildrenCollections()
	{
		yield return _Annotations;
	}

	internal override IEnumerable<IObjectLink> GetLinks()
	{
		yield return body.PerspectiveTableID;
		yield return body.MeasureID;
	}

	internal void CopyFrom(PerspectiveMeasure other, CopyContext context)
	{
		base.CopyFrom(other, context);
		if (!body.IsEqualTo(other.body, context))
		{
			ObjectChangeTracker.RegisterUpcomingPropertyChange(this);
		}
		body.CopyFrom(other.body, context);
		if ((context.Flags & CopyFlags.ShallowCopy) != CopyFlags.ShallowCopy)
		{
			Annotations.CopyFrom(other.Annotations, context);
		}
	}

	internal override void CopyFrom(MetadataObject other, CopyContext context)
	{
		CopyFrom((PerspectiveMeasure)other, context);
	}

	[Obsolete("Deprecated. Use CopyTo method instead.", false)]
	public void CopyFrom(PerspectiveMeasure other)
	{
		CopyFrom(other, CopyFlags.UserCopy);
	}

	public void CopyTo(PerspectiveMeasure other)
	{
		other.CopyFrom(this, CopyFlags.UserCopy);
	}

	public PerspectiveMeasure Clone()
	{
		return CloneInternal<PerspectiveMeasure>();
	}

	internal override void WriteAllBodyProperties(IPropertyWriter writer, WriteOptions writeOptions, int dbCompatibilityLevel)
	{
		base.WriteAllBodyProperties(writer, writeOptions, dbCompatibilityLevel);
		if (body.PerspectiveTableID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "PerspectiveTableID", body.PerspectiveTableID.Object, writeOptions);
		}
		ValidationUtil.ValidateCrossLink(body.MeasureID, null, throwOnError: true);
		if (body.MeasureID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "MeasureID", body.MeasureID.Object, writeOptions);
		}
	}

	internal override void ReadAllBodyProperties(IPropertyReader reader)
	{
		base.ReadAllBodyProperties(reader);
		if (reader.TryReadProperty<ObjectId>("PerspectiveTableID", out var propValue))
		{
			body.PerspectiveTableID.ObjectID = propValue;
		}
		if (reader.TryReadProperty<ObjectId>("MeasureID", out var propValue2))
		{
			body.MeasureID.ObjectID = propValue2;
		}
		if (reader.TryReadProperty<DateTime>("ModifiedTime", out var propValue3))
		{
			body.ModifiedTime = propValue3;
		}
	}

	internal override void ReconstructIndirectNameCrossLinksPaths()
	{
		if (PerspectiveTable != null && !string.IsNullOrEmpty(PerspectiveTable.Name) && !string.IsNullOrEmpty(Name))
		{
			body.MeasureID.SetPath(new ObjectPath().Push(ObjectType.Table, PerspectiveTable.Name).Push(ObjectType.Measure, Name));
		}
	}
}
