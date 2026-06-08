using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class PerspectiveColumn : NamedMetadataObject
{
	internal class Body : MetadataObjectBody<PerspectiveColumn>
	{
		internal DateTime ModifiedTime;

		internal ParentLink<PerspectiveColumn, PerspectiveTable> PerspectiveTableID;

		internal CrossLink<PerspectiveColumn, Column> ColumnID;

		internal string localName;

		public Body(PerspectiveColumn owner)
			: base(owner)
		{
			base.owner = owner;
			ModifiedTime = DateTime.MinValue;
			PerspectiveTableID = new ParentLink<PerspectiveColumn, PerspectiveTable>(owner, "PerspectiveTable");
			ColumnID = new CrossLink<PerspectiveColumn, Column>(owner, "Column");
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
			if (!ColumnID.IsEqualTo(other.ColumnID, context))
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
			ColumnID.CopyFrom(other.ColumnID, context);
			localName = other.localName;
		}

		internal void CopyFrom(Body other)
		{
			ModifiedTime = other.ModifiedTime;
			PerspectiveTableID.CopyFrom(other.PerspectiveTableID, ObjectChangeTracker.BodyCloneContext);
			ColumnID.CopyFrom(other.ColumnID, ObjectChangeTracker.BodyCloneContext);
			localName = other.localName;
		}

		public override void CopyFrom(MetadataObjectBody<PerspectiveColumn> other, CopyContext context)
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
			ColumnID.CompareWith(other.ColumnID, "ColumnID", "Column", PropertyFlags.None, context);
		}

		public override void CompareWith(IMetadataObjectBody other, CompareContext context)
		{
			base.CompareWith(other, context);
			CompareWith((Body)other, context);
		}
	}

	internal Body body;

	private PerspectiveColumnAnnotationCollection _Annotations;

	public override ObjectType ObjectType => ObjectType.PerspectiveColumn;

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

	public PerspectiveColumnAnnotationCollection Annotations => _Annotations;

	public override string Name
	{
		get
		{
			if (Column != null)
			{
				return Column.Name;
			}
			return body.localName;
		}
		set
		{
			if (Column == null)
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

	public Column Column
	{
		get
		{
			return body.ColumnID.Object;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.ColumnID.Object, value))
			{
				if (body.ColumnID.Object != null)
				{
					throw new InvalidOperationException(TomSR.Exception_CantChangeImmutableProperty("Column", "PerspectiveColumn"));
				}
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
		if (Column != null)
		{
			if (PerspectiveTable != null && PerspectiveTable.Table != null)
			{
				if (PerspectiveTable.Perspective != null)
				{
					return TomSR.ObjectPath_PerspectiveColumn_3Args(Column.Name, PerspectiveTable.Table.Name, PerspectiveTable.Perspective.Name);
				}
				return TomSR.ObjectPath_PerspectiveColumn_2Args(Column.Name, PerspectiveTable.Table.Name);
			}
			return TomSR.ObjectPath_PerspectiveColumn_1Args(Column.Name);
		}
		return TomSR.ObjectPath_PerspectiveColumn_0Args;
	}

	public PerspectiveColumn()
	{
		body = new Body(this);
		_Annotations = new PerspectiveColumnAnnotationCollection(this);
	}

	internal PerspectiveColumn(StringComparerInfo comparerInfo)
	{
		body = new Body(this);
		_Annotations = new PerspectiveColumnAnnotationCollection(this, comparerInfo);
	}

	internal override ITxObjectBody CreateBody()
	{
		return new Body(this);
	}

	internal override MetadataObject CreateObjectOfSameType()
	{
		return new PerspectiveColumn();
	}

	internal override IMetadataObjectCollection GetParentCollection(MetadataObject parent)
	{
		return ((PerspectiveTable)parent).PerspectiveColumns;
	}

	internal override void ResolveLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.PerspectiveTableID.ResolveById(objectMap, throwIfCantResolve);
		body.ColumnID.ResolveById(objectMap, throwIfCantResolve);
		if (Parent != null)
		{
			((PerspectiveTable)Parent).PerspectiveColumns.Add(this);
		}
	}

	internal override void ResolveCrossLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.ColumnID.ResolveById(objectMap, throwIfCantResolve);
	}

	internal override IEnumerable<IMetadataObjectCollection> GetChildrenCollections()
	{
		yield return _Annotations;
	}

	internal override IEnumerable<IObjectLink> GetLinks()
	{
		yield return body.PerspectiveTableID;
		yield return body.ColumnID;
	}

	internal void CopyFrom(PerspectiveColumn other, CopyContext context)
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
		CopyFrom((PerspectiveColumn)other, context);
	}

	[Obsolete("Deprecated. Use CopyTo method instead.", false)]
	public void CopyFrom(PerspectiveColumn other)
	{
		CopyFrom(other, CopyFlags.UserCopy);
	}

	public void CopyTo(PerspectiveColumn other)
	{
		other.CopyFrom(this, CopyFlags.UserCopy);
	}

	public PerspectiveColumn Clone()
	{
		return CloneInternal<PerspectiveColumn>();
	}

	internal override void WriteAllBodyProperties(IPropertyWriter writer, WriteOptions writeOptions, int dbCompatibilityLevel)
	{
		base.WriteAllBodyProperties(writer, writeOptions, dbCompatibilityLevel);
		if (body.PerspectiveTableID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "PerspectiveTableID", body.PerspectiveTableID.Object, writeOptions);
		}
		ValidationUtil.ValidateCrossLink(body.ColumnID, null, throwOnError: true);
		if (body.ColumnID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "ColumnID", body.ColumnID.Object, writeOptions);
		}
	}

	internal override void ReadAllBodyProperties(IPropertyReader reader)
	{
		base.ReadAllBodyProperties(reader);
		if (reader.TryReadProperty<ObjectId>("PerspectiveTableID", out var propValue))
		{
			body.PerspectiveTableID.ObjectID = propValue;
		}
		if (reader.TryReadProperty<ObjectId>("ColumnID", out var propValue2))
		{
			body.ColumnID.ObjectID = propValue2;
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
			body.ColumnID.SetPath(new ObjectPath().Push(ObjectType.Table, PerspectiveTable.Name).Push(ObjectType.Column, Name));
		}
	}
}
