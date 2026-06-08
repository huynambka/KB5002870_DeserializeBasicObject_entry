using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class PerspectiveTable : NamedMetadataObject
{
	internal class Body : MetadataObjectBody<PerspectiveTable>
	{
		internal bool IncludeAll;

		internal DateTime ModifiedTime;

		internal ParentLink<PerspectiveTable, Perspective> PerspectiveID;

		internal CrossLink<PerspectiveTable, Table> TableID;

		internal string localName;

		public Body(PerspectiveTable owner)
			: base(owner)
		{
			base.owner = owner;
			ModifiedTime = DateTime.MinValue;
			PerspectiveID = new ParentLink<PerspectiveTable, Perspective>(owner, "Perspective");
			TableID = new CrossLink<PerspectiveTable, Table>(owner, "Table");
		}

		internal bool IsEqualTo(Body other, CopyContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(IncludeAll, other.IncludeAll))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				if (!PerspectiveID.IsEqualTo(other.PerspectiveID, context))
				{
					return false;
				}
				PerspectiveID.CopyFrom(other.PerspectiveID, context);
			}
			if (!TableID.IsEqualTo(other.TableID, context))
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
			IncludeAll = other.IncludeAll;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ModifiedTime = other.ModifiedTime;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				PerspectiveID.CopyFrom(other.PerspectiveID, context);
			}
			TableID.CopyFrom(other.TableID, context);
			localName = other.localName;
		}

		internal void CopyFrom(Body other)
		{
			IncludeAll = other.IncludeAll;
			ModifiedTime = other.ModifiedTime;
			PerspectiveID.CopyFrom(other.PerspectiveID, ObjectChangeTracker.BodyCloneContext);
			TableID.CopyFrom(other.TableID, ObjectChangeTracker.BodyCloneContext);
			localName = other.localName;
		}

		public override void CopyFrom(MetadataObjectBody<PerspectiveTable> other, CopyContext context)
		{
			base.CopyFrom(other, context);
			CopyFrom((Body)other, context);
		}

		internal void CompareWith(Body other, CompareContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(IncludeAll, other.IncludeAll))
			{
				context.RegisterPropertyChange(base.Owner, "IncludeAll", typeof(bool), PropertyFlags.DdlAndUser, other.IncludeAll, IncludeAll);
			}
			if (!PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				context.RegisterPropertyChange(base.Owner, "ModifiedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.ModifiedTime, ModifiedTime);
			}
			PerspectiveID.CompareWith(other.PerspectiveID, "PerspectiveID", "Perspective", PropertyFlags.ReadOnly, context);
			TableID.CompareWith(other.TableID, "TableID", "Table", PropertyFlags.None, context);
		}

		public override void CompareWith(IMetadataObjectBody other, CompareContext context)
		{
			base.CompareWith(other, context);
			CompareWith((Body)other, context);
		}
	}

	internal Body body;

	private PerspectiveColumnCollection _PerspectiveColumns;

	private PerspectiveMeasureCollection _PerspectiveMeasures;

	private PerspectiveHierarchyCollection _PerspectiveHierarchies;

	private PerspectiveTableAnnotationCollection _Annotations;

	public override ObjectType ObjectType => ObjectType.PerspectiveTable;

	public override MetadataObject Parent
	{
		get
		{
			return body.PerspectiveID.Object;
		}
		internal set
		{
			MetadataObject.UpdateMetadataObjectParent(body.PerspectiveID, (Perspective)value);
		}
	}

	internal override ObjectId ParentId => body.PerspectiveID.ObjectID;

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

	public PerspectiveColumnCollection PerspectiveColumns => _PerspectiveColumns;

	public PerspectiveMeasureCollection PerspectiveMeasures => _PerspectiveMeasures;

	public PerspectiveHierarchyCollection PerspectiveHierarchies => _PerspectiveHierarchies;

	public PerspectiveTableAnnotationCollection Annotations => _Annotations;

	public override string Name
	{
		get
		{
			if (Table != null)
			{
				return Table.Name;
			}
			return body.localName;
		}
		set
		{
			if (Table == null)
			{
				body.localName = value;
				return;
			}
			throw new InvalidOperationException(TomSR.Exception_NameCannotBeSetForReferencedObjects);
		}
	}

	public bool IncludeAll
	{
		get
		{
			return body.IncludeAll;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.IncludeAll, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "IncludeAll", typeof(bool), body.IncludeAll, value);
				bool includeAll = body.IncludeAll;
				body.IncludeAll = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "IncludeAll", typeof(bool), includeAll, value);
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

	public Perspective Perspective
	{
		get
		{
			return body.PerspectiveID.Object;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.PerspectiveID.Object, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Perspective", typeof(Perspective), body.PerspectiveID.Object, value);
				Perspective oldValue = body.PerspectiveID.Object;
				body.PerspectiveID.Object = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Perspective", typeof(Perspective), oldValue, value);
			}
		}
	}

	internal ObjectId _PerspectiveID
	{
		get
		{
			return body.PerspectiveID.ObjectID;
		}
		set
		{
			body.PerspectiveID.ObjectID = value;
		}
	}

	public Table Table
	{
		get
		{
			return body.TableID.Object;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.TableID.Object, value))
			{
				if (body.TableID.Object != null)
				{
					throw new InvalidOperationException(TomSR.Exception_CantChangeImmutableProperty("Table", "PerspectiveTable"));
				}
				ObjectChangeTracker.RegisterPropertyChanging(this, "Table", typeof(Table), body.TableID.Object, value);
				Table oldValue = body.TableID.Object;
				body.TableID.Object = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Table", typeof(Table), oldValue, value);
			}
		}
	}

	internal ObjectId _TableID
	{
		get
		{
			return body.TableID.ObjectID;
		}
		set
		{
			body.TableID.ObjectID = value;
		}
	}

	internal override string GetFormattedObjectPath()
	{
		if (Perspective != null && Table != null)
		{
			return TomSR.ObjectPath_PerspectiveTable_2Args(Table.Name, Perspective.Name);
		}
		if (Table != null)
		{
			return TomSR.ObjectPath_PerspectiveTable_1Args(Table.Name);
		}
		return TomSR.ObjectPath_PerspectiveTable_0Args;
	}

	public PerspectiveTable()
	{
		body = new Body(this);
		_PerspectiveColumns = new PerspectiveColumnCollection(this);
		_PerspectiveMeasures = new PerspectiveMeasureCollection(this);
		_PerspectiveHierarchies = new PerspectiveHierarchyCollection(this);
		_Annotations = new PerspectiveTableAnnotationCollection(this);
	}

	internal PerspectiveTable(StringComparerInfo comparerInfo)
	{
		body = new Body(this);
		_PerspectiveColumns = new PerspectiveColumnCollection(this, comparerInfo);
		_PerspectiveMeasures = new PerspectiveMeasureCollection(this, comparerInfo);
		_PerspectiveHierarchies = new PerspectiveHierarchyCollection(this, comparerInfo);
		_Annotations = new PerspectiveTableAnnotationCollection(this, comparerInfo);
	}

	internal override ITxObjectBody CreateBody()
	{
		return new Body(this);
	}

	internal override MetadataObject CreateObjectOfSameType()
	{
		return new PerspectiveTable();
	}

	internal override IMetadataObjectCollection GetParentCollection(MetadataObject parent)
	{
		return ((Perspective)parent).PerspectiveTables;
	}

	internal override void ResolveLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.PerspectiveID.ResolveById(objectMap, throwIfCantResolve);
		body.TableID.ResolveById(objectMap, throwIfCantResolve);
		if (Parent != null)
		{
			((Perspective)Parent).PerspectiveTables.Add(this);
		}
	}

	internal override void ResolveCrossLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.TableID.ResolveById(objectMap, throwIfCantResolve);
	}

	internal override IEnumerable<IMetadataObjectCollection> GetChildrenCollections()
	{
		yield return _PerspectiveColumns;
		yield return _PerspectiveMeasures;
		yield return _PerspectiveHierarchies;
		yield return _Annotations;
	}

	internal override IEnumerable<IObjectLink> GetLinks()
	{
		yield return body.PerspectiveID;
		yield return body.TableID;
	}

	internal void CopyFrom(PerspectiveTable other, CopyContext context)
	{
		base.CopyFrom(other, context);
		if (!body.IsEqualTo(other.body, context))
		{
			ObjectChangeTracker.RegisterUpcomingPropertyChange(this);
		}
		body.CopyFrom(other.body, context);
		if ((context.Flags & CopyFlags.ShallowCopy) != CopyFlags.ShallowCopy)
		{
			PerspectiveColumns.CopyFrom(other.PerspectiveColumns, context);
			PerspectiveMeasures.CopyFrom(other.PerspectiveMeasures, context);
			PerspectiveHierarchies.CopyFrom(other.PerspectiveHierarchies, context);
			Annotations.CopyFrom(other.Annotations, context);
		}
	}

	internal override void CopyFrom(MetadataObject other, CopyContext context)
	{
		CopyFrom((PerspectiveTable)other, context);
	}

	[Obsolete("Deprecated. Use CopyTo method instead.", false)]
	public void CopyFrom(PerspectiveTable other)
	{
		CopyFrom(other, CopyFlags.UserCopy);
	}

	public void CopyTo(PerspectiveTable other)
	{
		other.CopyFrom(this, CopyFlags.UserCopy);
	}

	public PerspectiveTable Clone()
	{
		return CloneInternal<PerspectiveTable>();
	}

	internal override void WriteAllBodyProperties(IPropertyWriter writer, WriteOptions writeOptions, int dbCompatibilityLevel)
	{
		base.WriteAllBodyProperties(writer, writeOptions, dbCompatibilityLevel);
		if (body.PerspectiveID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "PerspectiveID", body.PerspectiveID.Object, writeOptions);
		}
		ValidationUtil.ValidateCrossLink(body.TableID, null, throwOnError: true);
		if (body.TableID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "TableID", body.TableID.Object, writeOptions);
		}
		if (!PropertyHelper.IsDefaultValueForBoolean(body.IncludeAll))
		{
			writer.WriteProperty("IncludeAll", body.IncludeAll);
		}
	}

	internal override void ReadAllBodyProperties(IPropertyReader reader)
	{
		base.ReadAllBodyProperties(reader);
		if (reader.TryReadProperty<ObjectId>("PerspectiveID", out var propValue))
		{
			body.PerspectiveID.ObjectID = propValue;
		}
		if (reader.TryReadProperty<ObjectId>("TableID", out var propValue2))
		{
			body.TableID.ObjectID = propValue2;
		}
		if (reader.TryReadProperty<bool>("IncludeAll", out var propValue3))
		{
			body.IncludeAll = propValue3;
		}
		if (reader.TryReadProperty<DateTime>("ModifiedTime", out var propValue4))
		{
			body.ModifiedTime = propValue4;
		}
	}

	internal override void ReconstructIndirectNameCrossLinksPaths()
	{
		if (!string.IsNullOrEmpty(Name))
		{
			body.TableID.SetPath(new ObjectPath().Push(ObjectType.Table, Name));
		}
	}
}
