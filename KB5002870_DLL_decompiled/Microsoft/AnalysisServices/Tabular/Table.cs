using System;
using System.Collections.Generic;
using Microsoft.AnalysisServices.Tabular.DataRefresh;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class Table : NamedMetadataObject
{
	internal class Body : NamedMetadataObjectBody<Table>
	{
		internal string Name;

		internal string DataCategory;

		internal string Description;

		internal bool IsHidden;

		internal DateTime ModifiedTime;

		internal DateTime StructureModifiedTime;

		internal ParentLink<Table, Model> ModelID;

		public Body(Table owner)
			: base(owner)
		{
			base.owner = owner;
			ModifiedTime = DateTime.MinValue;
			StructureModifiedTime = DateTime.MinValue;
			ModelID = new ParentLink<Table, Model>(owner, "Model");
		}

		internal bool IsEqualTo(Body other, CopyContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(Name, other.Name))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(DataCategory, other.DataCategory))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(Description, other.Description))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(IsHidden, other.IsHidden))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(StructureModifiedTime, other.StructureModifiedTime))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				if (!ModelID.IsEqualTo(other.ModelID, context))
				{
					return false;
				}
				ModelID.CopyFrom(other.ModelID, context);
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
			base.Owner.Name = other.Name;
			DataCategory = other.DataCategory;
			Description = other.Description;
			IsHidden = other.IsHidden;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ModifiedTime = other.ModifiedTime;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				StructureModifiedTime = other.StructureModifiedTime;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ModelID.CopyFrom(other.ModelID, context);
			}
		}

		internal void CopyFrom(Body other)
		{
			Name = other.Name;
			DataCategory = other.DataCategory;
			Description = other.Description;
			IsHidden = other.IsHidden;
			ModifiedTime = other.ModifiedTime;
			StructureModifiedTime = other.StructureModifiedTime;
			ModelID.CopyFrom(other.ModelID, ObjectChangeTracker.BodyCloneContext);
		}

		public override void CopyFrom(MetadataObjectBody<Table> other, CopyContext context)
		{
			base.CopyFrom(other, context);
			CopyFrom((Body)other, context);
		}

		internal void CompareWith(Body other, CompareContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(Name, other.Name))
			{
				PropertyFlags propertyFlags = (base.RenameRequestedThroughAPI ? PropertyFlags.User : PropertyFlags.DdlAndUser);
				context.RegisterPropertyChange(base.Owner, "Name", typeof(string), propertyFlags, other.Name, Name);
			}
			if (!PropertyHelper.AreValuesIdentical(DataCategory, other.DataCategory))
			{
				context.RegisterPropertyChange(base.Owner, "DataCategory", typeof(string), PropertyFlags.DdlAndUser, other.DataCategory, DataCategory);
			}
			if (!PropertyHelper.AreValuesIdentical(Description, other.Description))
			{
				context.RegisterPropertyChange(base.Owner, "Description", typeof(string), PropertyFlags.DdlAndUser, other.Description, Description);
			}
			if (!PropertyHelper.AreValuesIdentical(IsHidden, other.IsHidden))
			{
				context.RegisterPropertyChange(base.Owner, "IsHidden", typeof(bool), PropertyFlags.DdlAndUser, other.IsHidden, IsHidden);
			}
			if (!PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				context.RegisterPropertyChange(base.Owner, "ModifiedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.ModifiedTime, ModifiedTime);
			}
			if (!PropertyHelper.AreValuesIdentical(StructureModifiedTime, other.StructureModifiedTime))
			{
				context.RegisterPropertyChange(base.Owner, "StructureModifiedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.StructureModifiedTime, StructureModifiedTime);
			}
			ModelID.CompareWith(other.ModelID, "ModelID", "Model", PropertyFlags.ReadOnly, context);
		}

		public override void CompareWith(IMetadataObjectBody other, CompareContext context)
		{
			base.CompareWith(other, context);
			CompareWith((Body)other, context);
		}
	}

	internal Body body;

	private ColumnCollection _Columns;

	private PartitionCollection _Partitions;

	private MeasureCollection _Measures;

	private HierarchyCollection _Hierarchies;

	private TableAnnotationCollection _Annotations;

	public override ObjectType ObjectType => ObjectType.Table;

	public override MetadataObject Parent
	{
		get
		{
			return body.ModelID.Object;
		}
		internal set
		{
			MetadataObject.UpdateMetadataObjectParent(body.ModelID, (Model)value);
		}
	}

	internal override ObjectId ParentId => body.ModelID.ObjectID;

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

	public ColumnCollection Columns => _Columns;

	public PartitionCollection Partitions => _Partitions;

	public MeasureCollection Measures => _Measures;

	public HierarchyCollection Hierarchies => _Hierarchies;

	public TableAnnotationCollection Annotations => _Annotations;

	public override string Name
	{
		get
		{
			return body.Name;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.Name, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Name", typeof(string), body.Name, value);
				string name = body.Name;
				body.Name = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Name", typeof(string), name, value);
			}
		}
	}

	public string DataCategory
	{
		get
		{
			return body.DataCategory;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.DataCategory, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "DataCategory", typeof(string), body.DataCategory, value);
				string dataCategory = body.DataCategory;
				body.DataCategory = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "DataCategory", typeof(string), dataCategory, value);
			}
		}
	}

	public string Description
	{
		get
		{
			return body.Description;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.Description, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Description", typeof(string), body.Description, value);
				string description = body.Description;
				body.Description = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Description", typeof(string), description, value);
			}
		}
	}

	public bool IsHidden
	{
		get
		{
			return body.IsHidden;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.IsHidden, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "IsHidden", typeof(bool), body.IsHidden, value);
				bool isHidden = body.IsHidden;
				body.IsHidden = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "IsHidden", typeof(bool), isHidden, value);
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

	public DateTime StructureModifiedTime
	{
		get
		{
			return body.StructureModifiedTime;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.StructureModifiedTime, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "StructureModifiedTime", typeof(DateTime), body.StructureModifiedTime, value);
				DateTime structureModifiedTime = body.StructureModifiedTime;
				body.StructureModifiedTime = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "StructureModifiedTime", typeof(DateTime), structureModifiedTime, value);
			}
		}
	}

	internal ObjectId _ModelID
	{
		get
		{
			return body.ModelID.ObjectID;
		}
		set
		{
			body.ModelID.ObjectID = value;
		}
	}

	internal override string GetFormattedObjectPath()
	{
		return TomSR.ObjectPath_Table_1Arg(Name);
	}

	public Table()
	{
		body = new Body(this);
		body.Name = string.Empty;
		body.DataCategory = string.Empty;
		body.Description = string.Empty;
		_Columns = new ColumnCollection(this);
		_Partitions = new PartitionCollection(this);
		_Measures = new MeasureCollection(this);
		_Hierarchies = new HierarchyCollection(this);
		_Annotations = new TableAnnotationCollection(this);
	}

	internal Table(StringComparerInfo comparerInfo)
	{
		body = new Body(this);
		body.Name = string.Empty;
		body.DataCategory = string.Empty;
		body.Description = string.Empty;
		_Columns = new ColumnCollection(this, comparerInfo);
		_Partitions = new PartitionCollection(this, comparerInfo);
		_Measures = new MeasureCollection(this, comparerInfo);
		_Hierarchies = new HierarchyCollection(this, comparerInfo);
		_Annotations = new TableAnnotationCollection(this, comparerInfo);
	}

	internal override ITxObjectBody CreateBody()
	{
		return new Body(this);
	}

	internal override MetadataObject CreateObjectOfSameType()
	{
		return new Table();
	}

	internal override IMetadataObjectCollection GetParentCollection(MetadataObject parent)
	{
		return ((Model)parent).Tables;
	}

	internal override void ResolveLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.ModelID.ResolveById(objectMap, throwIfCantResolve);
		if (Parent != null)
		{
			((Model)Parent).Tables.Add(this);
		}
	}

	internal override void ResolveCrossLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
	}

	internal override IEnumerable<IMetadataObjectCollection> GetChildrenCollections()
	{
		yield return _Columns;
		yield return _Partitions;
		yield return _Measures;
		yield return _Hierarchies;
		yield return _Annotations;
	}

	internal override IEnumerable<IObjectLink> GetLinks()
	{
		yield return body.ModelID;
	}

	internal void CopyFrom(Table other, CopyContext context)
	{
		base.CopyFrom(other, context);
		if (!body.IsEqualTo(other.body, context))
		{
			ObjectChangeTracker.RegisterUpcomingPropertyChange(this);
		}
		body.CopyFrom(other.body, context);
		if ((context.Flags & CopyFlags.ShallowCopy) != CopyFlags.ShallowCopy)
		{
			Columns.CopyFrom(other.Columns, context);
			Partitions.CopyFrom(other.Partitions, context);
			Measures.CopyFrom(other.Measures, context);
			Hierarchies.CopyFrom(other.Hierarchies, context);
			Annotations.CopyFrom(other.Annotations, context);
		}
	}

	internal override void CopyFrom(MetadataObject other, CopyContext context)
	{
		CopyFrom((Table)other, context);
	}

	[Obsolete("Deprecated. Use CopyTo method instead.", false)]
	public void CopyFrom(Table other)
	{
		CopyFrom(other, CopyFlags.UserCopy);
	}

	public void CopyTo(Table other)
	{
		other.CopyFrom(this, CopyFlags.UserCopy);
	}

	public Table Clone()
	{
		return CloneInternal<Table>();
	}

	internal override void WriteAllBodyProperties(IPropertyWriter writer, WriteOptions writeOptions, int dbCompatibilityLevel)
	{
		base.WriteAllBodyProperties(writer, writeOptions, dbCompatibilityLevel);
		if (!PropertyHelper.IsDefaultValueForString(body.Name))
		{
			writer.WriteProperty("Name", body.Name);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.DataCategory))
		{
			writer.WriteProperty("DataCategory", body.DataCategory);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Description))
		{
			writer.WriteProperty("Description", body.Description);
		}
		if (!PropertyHelper.IsDefaultValueForBoolean(body.IsHidden))
		{
			writer.WriteProperty("IsHidden", body.IsHidden);
		}
	}

	internal override void ReadAllBodyProperties(IPropertyReader reader)
	{
		base.ReadAllBodyProperties(reader);
		if (reader.TryReadProperty<ObjectId>("ModelID", out var propValue))
		{
			body.ModelID.ObjectID = propValue;
		}
		if (reader.TryReadProperty<string>("Name", out var propValue2))
		{
			body.Name = propValue2;
		}
		if (reader.TryReadProperty<string>("DataCategory", out var propValue3))
		{
			body.DataCategory = propValue3;
		}
		if (reader.TryReadProperty<string>("Description", out var propValue4))
		{
			body.Description = propValue4;
		}
		if (reader.TryReadProperty<bool>("IsHidden", out var propValue5))
		{
			body.IsHidden = propValue5;
		}
		if (reader.TryReadProperty<DateTime>("ModifiedTime", out var propValue6))
		{
			body.ModifiedTime = propValue6;
		}
		if (reader.TryReadProperty<DateTime>("StructureModifiedTime", out var propValue7))
		{
			body.StructureModifiedTime = propValue7;
		}
	}

	[Obsolete("Deprecated. Use RequestRefresh method instead.", false)]
	public void Refresh(RefreshType type)
	{
		ObjectChangeTracker.RegisterObjectForRefresh(this, type);
	}

	[Obsolete("Deprecated. Use RequestRefresh method instead.", false)]
	public void Refresh(RefreshType type, ICollection<OverrideCollection> overrides)
	{
		ObjectChangeTracker.RegisterObjectForRefresh(this, type, overrides);
	}

	public void RequestRefresh(RefreshType type)
	{
		ObjectChangeTracker.RegisterObjectForRefresh(this, type);
	}

	public void RequestRefresh(RefreshType type, ICollection<OverrideCollection> overrides)
	{
		ObjectChangeTracker.RegisterObjectForRefresh(this, type, overrides);
	}

	[Obsolete("Deprecated. Use RequestRename method instead.", false)]
	public void Rename(string newName)
	{
		ObjectChangeTracker.RegisterObjectRenaming(this);
		Name = newName;
		INamedMetadataObjectBody namedMetadataObjectBody = (INamedMetadataObjectBody)_Body;
		namedMetadataObjectBody.RenameRequestedThroughAPI = true;
		ObjectChangeTracker.RegisterObjectRenamed(this);
	}

	public void RequestRename(string newName)
	{
		ObjectChangeTracker.RegisterObjectRenaming(this);
		Name = newName;
		INamedMetadataObjectBody namedMetadataObjectBody = (INamedMetadataObjectBody)_Body;
		namedMetadataObjectBody.RenameRequestedThroughAPI = true;
		ObjectChangeTracker.RegisterObjectRenamed(this);
	}

	internal override IEnumerable<MetadataObject> GetNameLinkedObjects(string objectName = null)
	{
		if (objectName == null)
		{
			objectName = Name;
		}
		if (base.Model == null)
		{
			yield break;
		}
		foreach (Perspective p in base.Model.Perspectives)
		{
			PerspectiveTable pt = p.PerspectiveTables.Find(objectName);
			if (pt != null)
			{
				yield return pt;
			}
		}
		foreach (ModelRole r in base.Model.Roles)
		{
			TablePermission tp = r.TablePermissions.Find(objectName);
			if (tp != null)
			{
				yield return tp;
			}
		}
	}
}
