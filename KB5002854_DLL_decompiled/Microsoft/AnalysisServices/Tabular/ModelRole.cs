using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class ModelRole : NamedMetadataObject
{
	internal class Body : NamedMetadataObjectBody<ModelRole>
	{
		internal string Name;

		internal string Description;

		internal ModelPermission ModelPermission;

		internal DateTime ModifiedTime;

		internal ParentLink<ModelRole, Model> ModelID;

		public Body(ModelRole owner)
			: base(owner)
		{
			base.owner = owner;
			ModifiedTime = DateTime.MinValue;
			ModelID = new ParentLink<ModelRole, Model>(owner, "Model");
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
			if (!PropertyHelper.AreValuesIdentical(ModelPermission, other.ModelPermission))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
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
			Description = other.Description;
			ModelPermission = other.ModelPermission;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ModifiedTime = other.ModifiedTime;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ModelID.CopyFrom(other.ModelID, context);
			}
		}

		internal void CopyFrom(Body other)
		{
			Name = other.Name;
			Description = other.Description;
			ModelPermission = other.ModelPermission;
			ModifiedTime = other.ModifiedTime;
			ModelID.CopyFrom(other.ModelID, ObjectChangeTracker.BodyCloneContext);
		}

		public override void CopyFrom(MetadataObjectBody<ModelRole> other, CopyContext context)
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
			if (!PropertyHelper.AreValuesIdentical(ModelPermission, other.ModelPermission))
			{
				context.RegisterPropertyChange(base.Owner, "ModelPermission", typeof(ModelPermission), PropertyFlags.DdlAndUser, other.ModelPermission, ModelPermission);
			}
			if (!PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				context.RegisterPropertyChange(base.Owner, "ModifiedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.ModifiedTime, ModifiedTime);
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

	private ModelRoleMemberCollection _Members;

	private TablePermissionCollection _TablePermissions;

	private ModelRoleAnnotationCollection _Annotations;

	public override ObjectType ObjectType => ObjectType.Role;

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

	public ModelRoleMemberCollection Members => _Members;

	public TablePermissionCollection TablePermissions => _TablePermissions;

	public ModelRoleAnnotationCollection Annotations => _Annotations;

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

	public ModelPermission ModelPermission
	{
		get
		{
			return body.ModelPermission;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.ModelPermission, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "ModelPermission", typeof(ModelPermission), body.ModelPermission, value);
				ModelPermission modelPermission = body.ModelPermission;
				body.ModelPermission = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "ModelPermission", typeof(ModelPermission), modelPermission, value);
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
		return TomSR.ObjectPath_Role_1Arg(Name);
	}

	public ModelRole()
	{
		body = new Body(this);
		body.Name = string.Empty;
		body.Description = string.Empty;
		body.ModelPermission = PropertyHelper.ModelPermissionDefaultFromXsd(1);
		_Members = new ModelRoleMemberCollection(this);
		_TablePermissions = new TablePermissionCollection(this);
		_Annotations = new ModelRoleAnnotationCollection(this);
	}

	internal ModelRole(StringComparerInfo comparerInfo)
	{
		body = new Body(this);
		body.Name = string.Empty;
		body.Description = string.Empty;
		body.ModelPermission = PropertyHelper.ModelPermissionDefaultFromXsd(1);
		_Members = new ModelRoleMemberCollection(this, comparerInfo);
		_TablePermissions = new TablePermissionCollection(this, comparerInfo);
		_Annotations = new ModelRoleAnnotationCollection(this, comparerInfo);
	}

	internal override ITxObjectBody CreateBody()
	{
		return new Body(this);
	}

	internal override MetadataObject CreateObjectOfSameType()
	{
		return new ModelRole();
	}

	internal override IMetadataObjectCollection GetParentCollection(MetadataObject parent)
	{
		return ((Model)parent).Roles;
	}

	internal override void ResolveLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.ModelID.ResolveById(objectMap, throwIfCantResolve);
		if (Parent != null)
		{
			((Model)Parent).Roles.Add(this);
		}
	}

	internal override void ResolveCrossLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
	}

	internal override IEnumerable<IMetadataObjectCollection> GetChildrenCollections()
	{
		yield return _Members;
		yield return _TablePermissions;
		yield return _Annotations;
	}

	internal override IEnumerable<IObjectLink> GetLinks()
	{
		yield return body.ModelID;
	}

	internal void CopyFrom(ModelRole other, CopyContext context)
	{
		base.CopyFrom(other, context);
		if (!body.IsEqualTo(other.body, context))
		{
			ObjectChangeTracker.RegisterUpcomingPropertyChange(this);
		}
		body.CopyFrom(other.body, context);
		if ((context.Flags & CopyFlags.ShallowCopy) != CopyFlags.ShallowCopy)
		{
			Members.CopyFrom(other.Members, context);
			TablePermissions.CopyFrom(other.TablePermissions, context);
			Annotations.CopyFrom(other.Annotations, context);
		}
	}

	internal override void CopyFrom(MetadataObject other, CopyContext context)
	{
		CopyFrom((ModelRole)other, context);
	}

	[Obsolete("Deprecated. Use CopyTo method instead.", false)]
	public void CopyFrom(ModelRole other)
	{
		CopyFrom(other, CopyFlags.UserCopy);
	}

	public void CopyTo(ModelRole other)
	{
		other.CopyFrom(this, CopyFlags.UserCopy);
	}

	public ModelRole Clone()
	{
		return CloneInternal<ModelRole>();
	}

	internal override void WriteAllBodyProperties(IPropertyWriter writer, WriteOptions writeOptions, int dbCompatibilityLevel)
	{
		base.WriteAllBodyProperties(writer, writeOptions, dbCompatibilityLevel);
		if (!PropertyHelper.IsDefaultValueForString(body.Name))
		{
			writer.WriteProperty("Name", body.Name);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Description))
		{
			writer.WriteProperty("Description", body.Description);
		}
		if (body.ModelPermission != PropertyHelper.ModelPermissionDefaultFromXsd(1))
		{
			writer.WriteProperty("ModelPermission", body.ModelPermission);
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
		if (reader.TryReadProperty<string>("Description", out var propValue3))
		{
			body.Description = propValue3;
		}
		if (reader.TryReadProperty<ModelPermission>("ModelPermission", out var propValue4))
		{
			body.ModelPermission = propValue4;
		}
		if (reader.TryReadProperty<DateTime>("ModifiedTime", out var propValue5))
		{
			body.ModifiedTime = propValue5;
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
