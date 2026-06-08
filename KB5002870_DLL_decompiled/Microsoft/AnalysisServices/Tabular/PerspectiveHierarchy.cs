using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class PerspectiveHierarchy : NamedMetadataObject
{
	internal class Body : MetadataObjectBody<PerspectiveHierarchy>
	{
		internal DateTime ModifiedTime;

		internal ParentLink<PerspectiveHierarchy, PerspectiveTable> PerspectiveTableID;

		internal CrossLink<PerspectiveHierarchy, Hierarchy> HierarchyID;

		internal string localName;

		public Body(PerspectiveHierarchy owner)
			: base(owner)
		{
			base.owner = owner;
			ModifiedTime = DateTime.MinValue;
			PerspectiveTableID = new ParentLink<PerspectiveHierarchy, PerspectiveTable>(owner, "PerspectiveTable");
			HierarchyID = new CrossLink<PerspectiveHierarchy, Hierarchy>(owner, "Hierarchy");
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
			if (!HierarchyID.IsEqualTo(other.HierarchyID, context))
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
			HierarchyID.CopyFrom(other.HierarchyID, context);
			localName = other.localName;
		}

		internal void CopyFrom(Body other)
		{
			ModifiedTime = other.ModifiedTime;
			PerspectiveTableID.CopyFrom(other.PerspectiveTableID, ObjectChangeTracker.BodyCloneContext);
			HierarchyID.CopyFrom(other.HierarchyID, ObjectChangeTracker.BodyCloneContext);
			localName = other.localName;
		}

		public override void CopyFrom(MetadataObjectBody<PerspectiveHierarchy> other, CopyContext context)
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
			HierarchyID.CompareWith(other.HierarchyID, "HierarchyID", "Hierarchy", PropertyFlags.None, context);
		}

		public override void CompareWith(IMetadataObjectBody other, CompareContext context)
		{
			base.CompareWith(other, context);
			CompareWith((Body)other, context);
		}
	}

	internal Body body;

	private PerspectiveHierarchyAnnotationCollection _Annotations;

	public override ObjectType ObjectType => ObjectType.PerspectiveHierarchy;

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

	public PerspectiveHierarchyAnnotationCollection Annotations => _Annotations;

	public override string Name
	{
		get
		{
			if (Hierarchy != null)
			{
				return Hierarchy.Name;
			}
			return body.localName;
		}
		set
		{
			if (Hierarchy == null)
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

	public Hierarchy Hierarchy
	{
		get
		{
			return body.HierarchyID.Object;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.HierarchyID.Object, value))
			{
				if (body.HierarchyID.Object != null)
				{
					throw new InvalidOperationException(TomSR.Exception_CantChangeImmutableProperty("Hierarchy", "PerspectiveHierarchy"));
				}
				ObjectChangeTracker.RegisterPropertyChanging(this, "Hierarchy", typeof(Hierarchy), body.HierarchyID.Object, value);
				Hierarchy oldValue = body.HierarchyID.Object;
				body.HierarchyID.Object = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Hierarchy", typeof(Hierarchy), oldValue, value);
			}
		}
	}

	internal ObjectId _HierarchyID
	{
		get
		{
			return body.HierarchyID.ObjectID;
		}
		set
		{
			body.HierarchyID.ObjectID = value;
		}
	}

	internal override string GetFormattedObjectPath()
	{
		if (Hierarchy != null)
		{
			if (PerspectiveTable != null && PerspectiveTable.Table != null)
			{
				if (PerspectiveTable.Perspective != null)
				{
					return TomSR.ObjectPath_PerspectiveHierarchy_3Args(Hierarchy.Name, PerspectiveTable.Table.Name, PerspectiveTable.Perspective.Name);
				}
				return TomSR.ObjectPath_PerspectiveHierarchy_2Args(Hierarchy.Name, PerspectiveTable.Table.Name);
			}
			return TomSR.ObjectPath_PerspectiveHierarchy_1Args(Hierarchy.Name);
		}
		return TomSR.ObjectPath_PerspectiveHierarchy_0Args;
	}

	public PerspectiveHierarchy()
	{
		body = new Body(this);
		_Annotations = new PerspectiveHierarchyAnnotationCollection(this);
	}

	internal PerspectiveHierarchy(StringComparerInfo comparerInfo)
	{
		body = new Body(this);
		_Annotations = new PerspectiveHierarchyAnnotationCollection(this, comparerInfo);
	}

	internal override ITxObjectBody CreateBody()
	{
		return new Body(this);
	}

	internal override MetadataObject CreateObjectOfSameType()
	{
		return new PerspectiveHierarchy();
	}

	internal override IMetadataObjectCollection GetParentCollection(MetadataObject parent)
	{
		return ((PerspectiveTable)parent).PerspectiveHierarchies;
	}

	internal override void ResolveLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.PerspectiveTableID.ResolveById(objectMap, throwIfCantResolve);
		body.HierarchyID.ResolveById(objectMap, throwIfCantResolve);
		if (Parent != null)
		{
			((PerspectiveTable)Parent).PerspectiveHierarchies.Add(this);
		}
	}

	internal override void ResolveCrossLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.HierarchyID.ResolveById(objectMap, throwIfCantResolve);
	}

	internal override IEnumerable<IMetadataObjectCollection> GetChildrenCollections()
	{
		yield return _Annotations;
	}

	internal override IEnumerable<IObjectLink> GetLinks()
	{
		yield return body.PerspectiveTableID;
		yield return body.HierarchyID;
	}

	internal void CopyFrom(PerspectiveHierarchy other, CopyContext context)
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
		CopyFrom((PerspectiveHierarchy)other, context);
	}

	[Obsolete("Deprecated. Use CopyTo method instead.", false)]
	public void CopyFrom(PerspectiveHierarchy other)
	{
		CopyFrom(other, CopyFlags.UserCopy);
	}

	public void CopyTo(PerspectiveHierarchy other)
	{
		other.CopyFrom(this, CopyFlags.UserCopy);
	}

	public PerspectiveHierarchy Clone()
	{
		return CloneInternal<PerspectiveHierarchy>();
	}

	internal override void WriteAllBodyProperties(IPropertyWriter writer, WriteOptions writeOptions, int dbCompatibilityLevel)
	{
		base.WriteAllBodyProperties(writer, writeOptions, dbCompatibilityLevel);
		if (body.PerspectiveTableID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "PerspectiveTableID", body.PerspectiveTableID.Object, writeOptions);
		}
		ValidationUtil.ValidateCrossLink(body.HierarchyID, null, throwOnError: true);
		if (body.HierarchyID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "HierarchyID", body.HierarchyID.Object, writeOptions);
		}
	}

	internal override void ReadAllBodyProperties(IPropertyReader reader)
	{
		base.ReadAllBodyProperties(reader);
		if (reader.TryReadProperty<ObjectId>("PerspectiveTableID", out var propValue))
		{
			body.PerspectiveTableID.ObjectID = propValue;
		}
		if (reader.TryReadProperty<ObjectId>("HierarchyID", out var propValue2))
		{
			body.HierarchyID.ObjectID = propValue2;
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
			body.HierarchyID.SetPath(new ObjectPath().Push(ObjectType.Table, PerspectiveTable.Name).Push(ObjectType.Hierarchy, Name));
		}
	}
}
