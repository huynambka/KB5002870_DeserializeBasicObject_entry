using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class Level : NamedMetadataObject
{
	internal class Body : NamedMetadataObjectBody<Level>
	{
		internal int Ordinal;

		internal string Name;

		internal string Description;

		internal DateTime ModifiedTime;

		internal ParentLink<Level, Hierarchy> HierarchyID;

		internal CrossLink<Level, Column> ColumnID;

		public Body(Level owner)
			: base(owner)
		{
			base.owner = owner;
			ModifiedTime = DateTime.MinValue;
			HierarchyID = new ParentLink<Level, Hierarchy>(owner, "Hierarchy");
			ColumnID = new CrossLink<Level, Column>(owner, "Column");
		}

		internal bool IsEqualTo(Body other, CopyContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(Ordinal, other.Ordinal))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(Name, other.Name))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(Description, other.Description))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				if (!HierarchyID.IsEqualTo(other.HierarchyID, context))
				{
					return false;
				}
				HierarchyID.CopyFrom(other.HierarchyID, context);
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
			Ordinal = other.Ordinal;
			base.Owner.Name = other.Name;
			Description = other.Description;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ModifiedTime = other.ModifiedTime;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				HierarchyID.CopyFrom(other.HierarchyID, context);
			}
			ColumnID.CopyFrom(other.ColumnID, context);
		}

		internal void CopyFrom(Body other)
		{
			Ordinal = other.Ordinal;
			Name = other.Name;
			Description = other.Description;
			ModifiedTime = other.ModifiedTime;
			HierarchyID.CopyFrom(other.HierarchyID, ObjectChangeTracker.BodyCloneContext);
			ColumnID.CopyFrom(other.ColumnID, ObjectChangeTracker.BodyCloneContext);
		}

		public override void CopyFrom(MetadataObjectBody<Level> other, CopyContext context)
		{
			base.CopyFrom(other, context);
			CopyFrom((Body)other, context);
		}

		internal void CompareWith(Body other, CompareContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(Ordinal, other.Ordinal))
			{
				context.RegisterPropertyChange(base.Owner, "Ordinal", typeof(int), PropertyFlags.DdlAndUser, other.Ordinal, Ordinal);
			}
			if (!PropertyHelper.AreValuesIdentical(Name, other.Name))
			{
				PropertyFlags propertyFlags = (base.RenameRequestedThroughAPI ? PropertyFlags.User : PropertyFlags.DdlAndUser);
				context.RegisterPropertyChange(base.Owner, "Name", typeof(string), propertyFlags, other.Name, Name);
			}
			if (!PropertyHelper.AreValuesIdentical(Description, other.Description))
			{
				context.RegisterPropertyChange(base.Owner, "Description", typeof(string), PropertyFlags.DdlAndUser, other.Description, Description);
			}
			if (!PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				context.RegisterPropertyChange(base.Owner, "ModifiedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.ModifiedTime, ModifiedTime);
			}
			HierarchyID.CompareWith(other.HierarchyID, "HierarchyID", "Hierarchy", PropertyFlags.ReadOnly, context);
			ColumnID.CompareWith(other.ColumnID, "ColumnID", "Column", PropertyFlags.None, context);
		}

		public override void CompareWith(IMetadataObjectBody other, CompareContext context)
		{
			base.CompareWith(other, context);
			CompareWith((Body)other, context);
		}
	}

	internal Body body;

	private LevelAnnotationCollection _Annotations;

	public override ObjectType ObjectType => ObjectType.Level;

	public override MetadataObject Parent
	{
		get
		{
			return body.HierarchyID.Object;
		}
		internal set
		{
			MetadataObject.UpdateMetadataObjectParent(body.HierarchyID, (Hierarchy)value);
		}
	}

	internal override ObjectId ParentId => body.HierarchyID.ObjectID;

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

	public LevelAnnotationCollection Annotations => _Annotations;

	public int Ordinal
	{
		get
		{
			return body.Ordinal;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.Ordinal, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Ordinal", typeof(int), body.Ordinal, value);
				int ordinal = body.Ordinal;
				body.Ordinal = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Ordinal", typeof(int), ordinal, value);
			}
		}
	}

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

	public Hierarchy Hierarchy
	{
		get
		{
			return body.HierarchyID.Object;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.HierarchyID.Object, value))
			{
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
		if (Hierarchy != null && Hierarchy.Table != null)
		{
			return TomSR.ObjectPath_Level_3Args(Name, Hierarchy.Name, Hierarchy.Table.Name);
		}
		if (Hierarchy != null)
		{
			return TomSR.ObjectPath_Level_2Args(Name, Hierarchy.Name);
		}
		return TomSR.ObjectPath_Level_1Arg(Name);
	}

	public Level()
	{
		body = new Body(this);
		body.Ordinal = -1;
		body.Name = string.Empty;
		body.Description = string.Empty;
		_Annotations = new LevelAnnotationCollection(this);
	}

	internal Level(StringComparerInfo comparerInfo)
	{
		body = new Body(this);
		body.Ordinal = -1;
		body.Name = string.Empty;
		body.Description = string.Empty;
		_Annotations = new LevelAnnotationCollection(this, comparerInfo);
	}

	internal override ITxObjectBody CreateBody()
	{
		return new Body(this);
	}

	internal override MetadataObject CreateObjectOfSameType()
	{
		return new Level();
	}

	internal override IMetadataObjectCollection GetParentCollection(MetadataObject parent)
	{
		return ((Hierarchy)parent).Levels;
	}

	internal override void ResolveLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.HierarchyID.ResolveById(objectMap, throwIfCantResolve);
		body.ColumnID.ResolveById(objectMap, throwIfCantResolve);
		if (Parent != null)
		{
			((Hierarchy)Parent).Levels.Add(this);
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
		yield return body.HierarchyID;
		yield return body.ColumnID;
	}

	internal void CopyFrom(Level other, CopyContext context)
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
		CopyFrom((Level)other, context);
	}

	[Obsolete("Deprecated. Use CopyTo method instead.", false)]
	public void CopyFrom(Level other)
	{
		CopyFrom(other, CopyFlags.UserCopy);
	}

	public void CopyTo(Level other)
	{
		other.CopyFrom(this, CopyFlags.UserCopy);
	}

	public Level Clone()
	{
		return CloneInternal<Level>();
	}

	internal override void WriteAllBodyProperties(IPropertyWriter writer, WriteOptions writeOptions, int dbCompatibilityLevel)
	{
		base.WriteAllBodyProperties(writer, writeOptions, dbCompatibilityLevel);
		if (body.HierarchyID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "HierarchyID", body.HierarchyID.Object, writeOptions);
		}
		ValidationUtil.ValidateCrossLink(body.ColumnID, null, throwOnError: true);
		if (body.ColumnID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "ColumnID", body.ColumnID.Object, writeOptions);
		}
		if (body.Ordinal != -1)
		{
			writer.WriteProperty("Ordinal", body.Ordinal);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Name))
		{
			writer.WriteProperty("Name", body.Name);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Description))
		{
			writer.WriteProperty("Description", body.Description);
		}
	}

	internal override void ReadAllBodyProperties(IPropertyReader reader)
	{
		base.ReadAllBodyProperties(reader);
		if (reader.TryReadProperty<ObjectId>("HierarchyID", out var propValue))
		{
			body.HierarchyID.ObjectID = propValue;
		}
		if (reader.TryReadProperty<ObjectId>("ColumnID", out var propValue2))
		{
			body.ColumnID.ObjectID = propValue2;
		}
		if (reader.TryReadProperty<int>("Ordinal", out var propValue3))
		{
			body.Ordinal = propValue3;
		}
		if (reader.TryReadProperty<string>("Name", out var propValue4))
		{
			body.Name = propValue4;
		}
		if (reader.TryReadProperty<string>("Description", out var propValue5))
		{
			body.Description = propValue5;
		}
		if (reader.TryReadProperty<DateTime>("ModifiedTime", out var propValue6))
		{
			body.ModifiedTime = propValue6;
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
}
