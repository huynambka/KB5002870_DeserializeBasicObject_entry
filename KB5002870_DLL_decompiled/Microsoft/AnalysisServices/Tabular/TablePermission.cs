using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class TablePermission : NamedMetadataObject
{
	internal class Body : MetadataObjectBody<TablePermission>
	{
		internal string FilterExpression;

		internal DateTime ModifiedTime;

		internal ObjectState State;

		internal string ErrorMessage;

		internal ParentLink<TablePermission, ModelRole> RoleID;

		internal CrossLink<TablePermission, Table> TableID;

		internal string localName;

		public Body(TablePermission owner)
			: base(owner)
		{
			base.owner = owner;
			ModifiedTime = DateTime.MinValue;
			RoleID = new ParentLink<TablePermission, ModelRole>(owner, "Role");
			TableID = new CrossLink<TablePermission, Table>(owner, "Table");
		}

		internal bool IsEqualTo(Body other, CopyContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(FilterExpression, other.FilterExpression))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(State, other.State))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(ErrorMessage, other.ErrorMessage))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				if (!RoleID.IsEqualTo(other.RoleID, context))
				{
					return false;
				}
				RoleID.CopyFrom(other.RoleID, context);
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
			FilterExpression = other.FilterExpression;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ModifiedTime = other.ModifiedTime;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				State = other.State;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ErrorMessage = other.ErrorMessage;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				RoleID.CopyFrom(other.RoleID, context);
			}
			TableID.CopyFrom(other.TableID, context);
			localName = other.localName;
		}

		internal void CopyFrom(Body other)
		{
			FilterExpression = other.FilterExpression;
			ModifiedTime = other.ModifiedTime;
			State = other.State;
			ErrorMessage = other.ErrorMessage;
			RoleID.CopyFrom(other.RoleID, ObjectChangeTracker.BodyCloneContext);
			TableID.CopyFrom(other.TableID, ObjectChangeTracker.BodyCloneContext);
			localName = other.localName;
		}

		public override void CopyFrom(MetadataObjectBody<TablePermission> other, CopyContext context)
		{
			base.CopyFrom(other, context);
			CopyFrom((Body)other, context);
		}

		internal void CompareWith(Body other, CompareContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(FilterExpression, other.FilterExpression))
			{
				context.RegisterPropertyChange(base.Owner, "FilterExpression", typeof(string), PropertyFlags.DdlAndUser, other.FilterExpression, FilterExpression);
			}
			if (!PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				context.RegisterPropertyChange(base.Owner, "ModifiedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.ModifiedTime, ModifiedTime);
			}
			if (!PropertyHelper.AreValuesIdentical(State, other.State))
			{
				context.RegisterPropertyChange(base.Owner, "State", typeof(ObjectState), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.State, State);
			}
			if (!PropertyHelper.AreValuesIdentical(ErrorMessage, other.ErrorMessage))
			{
				context.RegisterPropertyChange(base.Owner, "ErrorMessage", typeof(string), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.ErrorMessage, ErrorMessage);
			}
			RoleID.CompareWith(other.RoleID, "RoleID", "Role", PropertyFlags.ReadOnly, context);
			TableID.CompareWith(other.TableID, "TableID", "Table", PropertyFlags.None, context);
		}

		public override void CompareWith(IMetadataObjectBody other, CompareContext context)
		{
			base.CompareWith(other, context);
			CompareWith((Body)other, context);
		}
	}

	internal Body body;

	private TablePermissionAnnotationCollection _Annotations;

	public override ObjectType ObjectType => ObjectType.TablePermission;

	public override MetadataObject Parent
	{
		get
		{
			return body.RoleID.Object;
		}
		internal set
		{
			MetadataObject.UpdateMetadataObjectParent(body.RoleID, (ModelRole)value);
		}
	}

	internal override ObjectId ParentId => body.RoleID.ObjectID;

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

	public TablePermissionAnnotationCollection Annotations => _Annotations;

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

	public string FilterExpression
	{
		get
		{
			return body.FilterExpression;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.FilterExpression, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "FilterExpression", typeof(string), body.FilterExpression, value);
				string filterExpression = body.FilterExpression;
				body.FilterExpression = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "FilterExpression", typeof(string), filterExpression, value);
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

	public string ErrorMessage
	{
		get
		{
			return body.ErrorMessage;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.ErrorMessage, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "ErrorMessage", typeof(string), body.ErrorMessage, value);
				string errorMessage = body.ErrorMessage;
				body.ErrorMessage = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "ErrorMessage", typeof(string), errorMessage, value);
			}
		}
	}

	public ModelRole Role
	{
		get
		{
			return body.RoleID.Object;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.RoleID.Object, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Role", typeof(Role), body.RoleID.Object, value);
				ModelRole oldValue = body.RoleID.Object;
				body.RoleID.Object = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Role", typeof(Role), oldValue, value);
			}
		}
	}

	internal ObjectId _RoleID
	{
		get
		{
			return body.RoleID.ObjectID;
		}
		set
		{
			body.RoleID.ObjectID = value;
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
		if (Role != null)
		{
			return TomSR.ObjectPath_TablePermission_2Args(Name, Role.Name);
		}
		return TomSR.ObjectPath_TablePermission_1Arg(Name);
	}

	public TablePermission()
	{
		body = new Body(this);
		body.FilterExpression = string.Empty;
		body.State = PropertyHelper.ObjectStateDefaultFromXsd(1);
		body.ErrorMessage = string.Empty;
		_Annotations = new TablePermissionAnnotationCollection(this);
	}

	internal TablePermission(StringComparerInfo comparerInfo)
	{
		body = new Body(this);
		body.FilterExpression = string.Empty;
		body.State = PropertyHelper.ObjectStateDefaultFromXsd(1);
		body.ErrorMessage = string.Empty;
		_Annotations = new TablePermissionAnnotationCollection(this, comparerInfo);
	}

	internal override ITxObjectBody CreateBody()
	{
		return new Body(this);
	}

	internal override MetadataObject CreateObjectOfSameType()
	{
		return new TablePermission();
	}

	internal override IMetadataObjectCollection GetParentCollection(MetadataObject parent)
	{
		return ((ModelRole)parent).TablePermissions;
	}

	internal override void ResolveLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.RoleID.ResolveById(objectMap, throwIfCantResolve);
		body.TableID.ResolveById(objectMap, throwIfCantResolve);
		if (Parent != null)
		{
			((ModelRole)Parent).TablePermissions.Add(this);
		}
	}

	internal override void ResolveCrossLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.TableID.ResolveById(objectMap, throwIfCantResolve);
	}

	internal override IEnumerable<IMetadataObjectCollection> GetChildrenCollections()
	{
		yield return _Annotations;
	}

	internal override IEnumerable<IObjectLink> GetLinks()
	{
		yield return body.RoleID;
		yield return body.TableID;
	}

	internal void CopyFrom(TablePermission other, CopyContext context)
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
		CopyFrom((TablePermission)other, context);
	}

	[Obsolete("Deprecated. Use CopyTo method instead.", false)]
	public void CopyFrom(TablePermission other)
	{
		CopyFrom(other, CopyFlags.UserCopy);
	}

	public void CopyTo(TablePermission other)
	{
		other.CopyFrom(this, CopyFlags.UserCopy);
	}

	public TablePermission Clone()
	{
		return CloneInternal<TablePermission>();
	}

	internal override void WriteAllBodyProperties(IPropertyWriter writer, WriteOptions writeOptions, int dbCompatibilityLevel)
	{
		base.WriteAllBodyProperties(writer, writeOptions, dbCompatibilityLevel);
		if (body.RoleID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "RoleID", body.RoleID.Object, writeOptions);
		}
		ValidationUtil.ValidateCrossLink(body.TableID, null, throwOnError: true);
		if (body.TableID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "TableID", body.TableID.Object, writeOptions);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.FilterExpression))
		{
			writer.WriteProperty("FilterExpression", body.FilterExpression);
		}
	}

	internal override void ReadAllBodyProperties(IPropertyReader reader)
	{
		base.ReadAllBodyProperties(reader);
		if (reader.TryReadProperty<ObjectId>("RoleID", out var propValue))
		{
			body.RoleID.ObjectID = propValue;
		}
		if (reader.TryReadProperty<ObjectId>("TableID", out var propValue2))
		{
			body.TableID.ObjectID = propValue2;
		}
		if (reader.TryReadProperty<string>("FilterExpression", out var propValue3))
		{
			body.FilterExpression = propValue3;
		}
		if (reader.TryReadProperty<DateTime>("ModifiedTime", out var propValue4))
		{
			body.ModifiedTime = propValue4;
		}
		if (reader.TryReadProperty<ObjectState>("State", out var propValue5))
		{
			body.State = propValue5;
		}
		if (reader.TryReadProperty<string>("ErrorMessage", out var propValue6))
		{
			body.ErrorMessage = propValue6;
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
