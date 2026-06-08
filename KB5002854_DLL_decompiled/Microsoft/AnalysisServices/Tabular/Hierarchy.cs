using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class Hierarchy : NamedMetadataObject
{
	internal class Body : NamedMetadataObjectBody<Hierarchy>
	{
		internal string Name;

		internal string Description;

		internal bool IsHidden;

		internal ObjectState State;

		internal DateTime ModifiedTime;

		internal DateTime StructureModifiedTime;

		internal DateTime RefreshedTime;

		internal string DisplayFolder;

		internal ParentLink<Hierarchy, Table> TableID;

		public Body(Hierarchy owner)
			: base(owner)
		{
			base.owner = owner;
			ModifiedTime = DateTime.MinValue;
			StructureModifiedTime = DateTime.MinValue;
			RefreshedTime = DateTime.MinValue;
			TableID = new ParentLink<Hierarchy, Table>(owner, "Table");
		}

		internal bool IsEqualTo(Body other, CopyContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(Name, other.Name))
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
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(State, other.State))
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
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(RefreshedTime, other.RefreshedTime))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(DisplayFolder, other.DisplayFolder))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				if (!TableID.IsEqualTo(other.TableID, context))
				{
					return false;
				}
				TableID.CopyFrom(other.TableID, context);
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
			Description = other.Description;
			IsHidden = other.IsHidden;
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
				StructureModifiedTime = other.StructureModifiedTime;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				RefreshedTime = other.RefreshedTime;
			}
			DisplayFolder = other.DisplayFolder;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				TableID.CopyFrom(other.TableID, context);
			}
		}

		internal void CopyFrom(Body other)
		{
			Name = other.Name;
			Description = other.Description;
			IsHidden = other.IsHidden;
			State = other.State;
			ModifiedTime = other.ModifiedTime;
			StructureModifiedTime = other.StructureModifiedTime;
			RefreshedTime = other.RefreshedTime;
			DisplayFolder = other.DisplayFolder;
			TableID.CopyFrom(other.TableID, ObjectChangeTracker.BodyCloneContext);
		}

		public override void CopyFrom(MetadataObjectBody<Hierarchy> other, CopyContext context)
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
			if (!PropertyHelper.AreValuesIdentical(Description, other.Description))
			{
				context.RegisterPropertyChange(base.Owner, "Description", typeof(string), PropertyFlags.DdlAndUser, other.Description, Description);
			}
			if (!PropertyHelper.AreValuesIdentical(IsHidden, other.IsHidden))
			{
				context.RegisterPropertyChange(base.Owner, "IsHidden", typeof(bool), PropertyFlags.DdlAndUser, other.IsHidden, IsHidden);
			}
			if (!PropertyHelper.AreValuesIdentical(State, other.State))
			{
				context.RegisterPropertyChange(base.Owner, "State", typeof(ObjectState), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.State, State);
			}
			if (!PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				context.RegisterPropertyChange(base.Owner, "ModifiedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.ModifiedTime, ModifiedTime);
			}
			if (!PropertyHelper.AreValuesIdentical(StructureModifiedTime, other.StructureModifiedTime))
			{
				context.RegisterPropertyChange(base.Owner, "StructureModifiedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.StructureModifiedTime, StructureModifiedTime);
			}
			if (!PropertyHelper.AreValuesIdentical(RefreshedTime, other.RefreshedTime))
			{
				context.RegisterPropertyChange(base.Owner, "RefreshedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.RefreshedTime, RefreshedTime);
			}
			if (!PropertyHelper.AreValuesIdentical(DisplayFolder, other.DisplayFolder))
			{
				context.RegisterPropertyChange(base.Owner, "DisplayFolder", typeof(string), PropertyFlags.DdlAndUser, other.DisplayFolder, DisplayFolder);
			}
			TableID.CompareWith(other.TableID, "TableID", "Table", PropertyFlags.ReadOnly, context);
		}

		public override void CompareWith(IMetadataObjectBody other, CompareContext context)
		{
			base.CompareWith(other, context);
			CompareWith((Body)other, context);
		}
	}

	internal Body body;

	private LevelCollection _Levels;

	private HierarchyAnnotationCollection _Annotations;

	public override ObjectType ObjectType => ObjectType.Hierarchy;

	public override MetadataObject Parent
	{
		get
		{
			return body.TableID.Object;
		}
		internal set
		{
			MetadataObject.UpdateMetadataObjectParent(body.TableID, (Table)value);
		}
	}

	internal override ObjectId ParentId => body.TableID.ObjectID;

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

	public LevelCollection Levels => _Levels;

	public HierarchyAnnotationCollection Annotations => _Annotations;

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

	public string DisplayFolder
	{
		get
		{
			return body.DisplayFolder;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.DisplayFolder, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "DisplayFolder", typeof(string), body.DisplayFolder, value);
				string displayFolder = body.DisplayFolder;
				body.DisplayFolder = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "DisplayFolder", typeof(string), displayFolder, value);
			}
		}
	}

	public Table Table
	{
		get
		{
			return body.TableID.Object;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.TableID.Object, value))
			{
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
		if (Table != null)
		{
			return TomSR.ObjectPath_Hierarchy_2Args(Name, Table.Name);
		}
		return TomSR.ObjectPath_Hierarchy_1Arg(Name);
	}

	public Hierarchy()
	{
		body = new Body(this);
		body.Name = string.Empty;
		body.Description = string.Empty;
		body.State = PropertyHelper.ObjectStateDefaultFromXsd(4);
		body.DisplayFolder = string.Empty;
		_Levels = new LevelCollection(this);
		_Annotations = new HierarchyAnnotationCollection(this);
	}

	internal Hierarchy(StringComparerInfo comparerInfo)
	{
		body = new Body(this);
		body.Name = string.Empty;
		body.Description = string.Empty;
		body.State = PropertyHelper.ObjectStateDefaultFromXsd(4);
		body.DisplayFolder = string.Empty;
		_Levels = new LevelCollection(this, comparerInfo);
		_Annotations = new HierarchyAnnotationCollection(this, comparerInfo);
	}

	internal override ITxObjectBody CreateBody()
	{
		return new Body(this);
	}

	internal override MetadataObject CreateObjectOfSameType()
	{
		return new Hierarchy();
	}

	internal override IMetadataObjectCollection GetParentCollection(MetadataObject parent)
	{
		return ((Table)parent).Hierarchies;
	}

	internal override void ResolveLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.TableID.ResolveById(objectMap, throwIfCantResolve);
		if (Parent != null)
		{
			((Table)Parent).Hierarchies.Add(this);
		}
	}

	internal override void ResolveCrossLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
	}

	internal override IEnumerable<IMetadataObjectCollection> GetChildrenCollections()
	{
		yield return _Levels;
		yield return _Annotations;
	}

	internal override IEnumerable<IObjectLink> GetLinks()
	{
		yield return body.TableID;
	}

	internal void CopyFrom(Hierarchy other, CopyContext context)
	{
		base.CopyFrom(other, context);
		if (!body.IsEqualTo(other.body, context))
		{
			ObjectChangeTracker.RegisterUpcomingPropertyChange(this);
		}
		body.CopyFrom(other.body, context);
		if ((context.Flags & CopyFlags.ShallowCopy) != CopyFlags.ShallowCopy)
		{
			Levels.CopyFrom(other.Levels, context);
			Annotations.CopyFrom(other.Annotations, context);
		}
	}

	internal override void CopyFrom(MetadataObject other, CopyContext context)
	{
		CopyFrom((Hierarchy)other, context);
	}

	[Obsolete("Deprecated. Use CopyTo method instead.", false)]
	public void CopyFrom(Hierarchy other)
	{
		CopyFrom(other, CopyFlags.UserCopy);
	}

	public void CopyTo(Hierarchy other)
	{
		other.CopyFrom(this, CopyFlags.UserCopy);
	}

	public Hierarchy Clone()
	{
		return CloneInternal<Hierarchy>();
	}

	internal override void WriteAllBodyProperties(IPropertyWriter writer, WriteOptions writeOptions, int dbCompatibilityLevel)
	{
		base.WriteAllBodyProperties(writer, writeOptions, dbCompatibilityLevel);
		if (body.TableID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "TableID", body.TableID.Object, writeOptions);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Name))
		{
			writer.WriteProperty("Name", body.Name);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Description))
		{
			writer.WriteProperty("Description", body.Description);
		}
		if (!PropertyHelper.IsDefaultValueForBoolean(body.IsHidden))
		{
			writer.WriteProperty("IsHidden", body.IsHidden);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.DisplayFolder))
		{
			writer.WriteProperty("DisplayFolder", body.DisplayFolder);
		}
	}

	internal override void ReadAllBodyProperties(IPropertyReader reader)
	{
		base.ReadAllBodyProperties(reader);
		if (reader.TryReadProperty<ObjectId>("TableID", out var propValue))
		{
			body.TableID.ObjectID = propValue;
		}
		if (reader.TryReadProperty<string>("Name", out var propValue2))
		{
			body.Name = propValue2;
		}
		if (reader.TryReadProperty<string>("Description", out var propValue3))
		{
			body.Description = propValue3;
		}
		if (reader.TryReadProperty<bool>("IsHidden", out var propValue4))
		{
			body.IsHidden = propValue4;
		}
		if (reader.TryReadProperty<ObjectState>("State", out var propValue5))
		{
			body.State = propValue5;
		}
		if (reader.TryReadProperty<DateTime>("ModifiedTime", out var propValue6))
		{
			body.ModifiedTime = propValue6;
		}
		if (reader.TryReadProperty<DateTime>("StructureModifiedTime", out var propValue7))
		{
			body.StructureModifiedTime = propValue7;
		}
		if (reader.TryReadProperty<DateTime>("RefreshedTime", out var propValue8))
		{
			body.RefreshedTime = propValue8;
		}
		if (reader.TryReadProperty<string>("DisplayFolder", out var propValue9))
		{
			body.DisplayFolder = propValue9;
		}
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
		if (Table == null || base.Model == null)
		{
			yield break;
		}
		foreach (Perspective p in base.Model.Perspectives)
		{
			PerspectiveTable pt = p.PerspectiveTables.Find(Table.Name);
			if (pt != null)
			{
				PerspectiveHierarchy obj = pt.PerspectiveHierarchies.Find(objectName);
				if (obj != null)
				{
					yield return obj;
				}
			}
		}
	}
}
