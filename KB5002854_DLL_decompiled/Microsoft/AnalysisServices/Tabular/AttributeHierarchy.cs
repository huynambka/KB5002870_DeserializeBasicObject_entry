using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class AttributeHierarchy : MetadataObject
{
	internal class Body : MetadataObjectBody<AttributeHierarchy>
	{
		internal ObjectState State;

		internal DateTime ModifiedTime;

		internal DateTime RefreshedTime;

		internal ParentLink<AttributeHierarchy, Column> ColumnID;

		public Body(AttributeHierarchy owner)
			: base(owner)
		{
			base.owner = owner;
			ModifiedTime = DateTime.MinValue;
			RefreshedTime = DateTime.MinValue;
			ColumnID = new ParentLink<AttributeHierarchy, Column>(owner, "Column");
		}

		internal bool IsEqualTo(Body other, CopyContext context)
		{
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(State, other.State))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(RefreshedTime, other.RefreshedTime))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				if (!ColumnID.IsEqualTo(other.ColumnID, context))
				{
					return false;
				}
				ColumnID.CopyFrom(other.ColumnID, context);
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
				State = other.State;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ModifiedTime = other.ModifiedTime;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				RefreshedTime = other.RefreshedTime;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ColumnID.CopyFrom(other.ColumnID, context);
			}
		}

		internal void CopyFrom(Body other)
		{
			State = other.State;
			ModifiedTime = other.ModifiedTime;
			RefreshedTime = other.RefreshedTime;
			ColumnID.CopyFrom(other.ColumnID, ObjectChangeTracker.BodyCloneContext);
		}

		public override void CopyFrom(MetadataObjectBody<AttributeHierarchy> other, CopyContext context)
		{
			base.CopyFrom(other, context);
			CopyFrom((Body)other, context);
		}

		internal void CompareWith(Body other, CompareContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(State, other.State))
			{
				context.RegisterPropertyChange(base.Owner, "State", typeof(ObjectState), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.State, State);
			}
			if (!PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				context.RegisterPropertyChange(base.Owner, "ModifiedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.ModifiedTime, ModifiedTime);
			}
			if (!PropertyHelper.AreValuesIdentical(RefreshedTime, other.RefreshedTime))
			{
				context.RegisterPropertyChange(base.Owner, "RefreshedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.RefreshedTime, RefreshedTime);
			}
			ColumnID.CompareWith(other.ColumnID, "ColumnID", "Column", PropertyFlags.ReadOnly, context);
		}

		public override void CompareWith(IMetadataObjectBody other, CompareContext context)
		{
			base.CompareWith(other, context);
			CompareWith((Body)other, context);
		}
	}

	internal Body body;

	private AttributeHierarchyAnnotationCollection _Annotations;

	public override ObjectType ObjectType => ObjectType.AttributeHierarchy;

	public override MetadataObject Parent
	{
		get
		{
			return body.ColumnID.Object;
		}
		internal set
		{
			MetadataObject.UpdateMetadataObjectParent(body.ColumnID, (Column)value);
		}
	}

	internal override ObjectId ParentId => body.ColumnID.ObjectID;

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

	public AttributeHierarchyAnnotationCollection Annotations => _Annotations;

	public ObjectState State
	{
		get
		{
			return body.State;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.State, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "State", typeof(ObjectState), body.State, value);
				ObjectState state = body.State;
				body.State = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "State", typeof(ObjectState), state, value);
			}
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

	public DateTime RefreshedTime
	{
		get
		{
			return body.RefreshedTime;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.RefreshedTime, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "RefreshedTime", typeof(DateTime), body.RefreshedTime, value);
				DateTime refreshedTime = body.RefreshedTime;
				body.RefreshedTime = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "RefreshedTime", typeof(DateTime), refreshedTime, value);
			}
		}
	}

	public Column Column
	{
		get
		{
			return body.ColumnID.Object;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.ColumnID.Object, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Column", typeof(Column), body.ColumnID.Object, value);
				Column oldValue = body.ColumnID.Object;
				body.ColumnID.Object = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Column", typeof(Column), oldValue, value);
			}
		}
	}

	internal ObjectId _ColumnID
	{
		get
		{
			return body.ColumnID.ObjectID;
		}
		set
		{
			body.ColumnID.ObjectID = value;
		}
	}

	internal override string GetFormattedObjectPath()
	{
		if (Column != null && Column.Table != null)
		{
			return TomSR.ObjectPath_AttributeHierarchy_2Args(Column.Name, Column.Table.Name);
		}
		if (Column != null)
		{
			return TomSR.ObjectPath_Column_1Arg(Column.Name);
		}
		return TomSR.ObjectPath_AttributeHierarchy_0Args;
	}

	public AttributeHierarchy()
	{
		body = new Body(this);
		body.State = PropertyHelper.ObjectStateDefaultFromXsd(4);
		_Annotations = new AttributeHierarchyAnnotationCollection(this);
	}

	internal AttributeHierarchy(StringComparerInfo comparerInfo)
	{
		body = new Body(this);
		body.State = PropertyHelper.ObjectStateDefaultFromXsd(4);
		_Annotations = new AttributeHierarchyAnnotationCollection(this, comparerInfo);
	}

	internal override ITxObjectBody CreateBody()
	{
		return new Body(this);
	}

	internal override MetadataObject CreateObjectOfSameType()
	{
		return new AttributeHierarchy();
	}

	internal override IMetadataObjectCollection GetParentCollection(MetadataObject parent)
	{
		return null;
	}

	internal override void ResolveLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.ColumnID.ResolveById(objectMap, throwIfCantResolve);
	}

	internal override void ResolveCrossLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
	}

	internal override IEnumerable<IMetadataObjectCollection> GetChildrenCollections()
	{
		yield return _Annotations;
	}

	internal override IEnumerable<IObjectLink> GetLinks()
	{
		yield return body.ColumnID;
	}

	internal void CopyFrom(AttributeHierarchy other, CopyContext context)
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
		CopyFrom((AttributeHierarchy)other, context);
	}

	[Obsolete("Deprecated. Use CopyTo method instead.", false)]
	public void CopyFrom(AttributeHierarchy other)
	{
		CopyFrom(other, CopyFlags.UserCopy);
	}

	public void CopyTo(AttributeHierarchy other)
	{
		other.CopyFrom(this, CopyFlags.UserCopy);
	}

	public AttributeHierarchy Clone()
	{
		return CloneInternal<AttributeHierarchy>();
	}

	internal override void ReadAllBodyProperties(IPropertyReader reader)
	{
		base.ReadAllBodyProperties(reader);
		if (reader.TryReadProperty<ObjectId>("ColumnID", out var propValue))
		{
			body.ColumnID.ObjectID = propValue;
		}
		if (reader.TryReadProperty<ObjectState>("State", out var propValue2))
		{
			body.State = propValue2;
		}
		if (reader.TryReadProperty<DateTime>("ModifiedTime", out var propValue3))
		{
			body.ModifiedTime = propValue3;
		}
		if (reader.TryReadProperty<DateTime>("RefreshedTime", out var propValue4))
		{
			body.RefreshedTime = propValue4;
		}
	}
}
