using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

public abstract class Relationship : NamedMetadataObject
{
	internal class Body : NamedMetadataObjectBody<Relationship>
	{
		internal string Name;

		internal bool IsActive;

		internal RelationshipType Type;

		internal CrossFilteringBehavior CrossFilteringBehavior;

		internal DateTimeRelationshipBehavior JoinOnDateBehavior;

		internal bool RelyOnReferentialIntegrity;

		internal RelationshipEndCardinality FromCardinality;

		internal RelationshipEndCardinality ToCardinality;

		internal ObjectState State;

		internal DateTime ModifiedTime;

		internal DateTime RefreshedTime;

		internal SecurityFilteringBehavior SecurityFilteringBehavior;

		internal ParentLink<Relationship, Model> ModelID;

		internal CrossLink<Relationship, Table> FromTableID;

		internal CrossLink<Relationship, Column> FromColumnID;

		internal CrossLink<Relationship, Table> ToTableID;

		internal CrossLink<Relationship, Column> ToColumnID;

		public Body(Relationship owner)
			: base(owner)
		{
			base.owner = owner;
			ModifiedTime = DateTime.MinValue;
			RefreshedTime = DateTime.MinValue;
			ModelID = new ParentLink<Relationship, Model>(owner, "Model");
			FromTableID = new CrossLink<Relationship, Table>(owner, "FromTable");
			FromColumnID = new CrossLink<Relationship, Column>(owner, "FromColumn");
			ToTableID = new CrossLink<Relationship, Table>(owner, "ToTable");
			ToColumnID = new CrossLink<Relationship, Column>(owner, "ToColumn");
		}

		internal bool IsEqualTo(Body other, CopyContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(Name, other.Name))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(IsActive, other.IsActive))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(Type, other.Type))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(CrossFilteringBehavior, other.CrossFilteringBehavior))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(JoinOnDateBehavior, other.JoinOnDateBehavior))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(RelyOnReferentialIntegrity, other.RelyOnReferentialIntegrity))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(FromCardinality, other.FromCardinality))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(ToCardinality, other.ToCardinality))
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
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(RefreshedTime, other.RefreshedTime))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(SecurityFilteringBehavior, other.SecurityFilteringBehavior))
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
			if (!FromTableID.IsEqualTo(other.FromTableID, context))
			{
				return false;
			}
			if (!FromColumnID.IsEqualTo(other.FromColumnID, context))
			{
				return false;
			}
			if (!ToTableID.IsEqualTo(other.ToTableID, context))
			{
				return false;
			}
			if (!ToColumnID.IsEqualTo(other.ToColumnID, context))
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
			base.Owner.Name = other.Name;
			IsActive = other.IsActive;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				Type = other.Type;
			}
			CrossFilteringBehavior = other.CrossFilteringBehavior;
			JoinOnDateBehavior = other.JoinOnDateBehavior;
			RelyOnReferentialIntegrity = other.RelyOnReferentialIntegrity;
			FromCardinality = other.FromCardinality;
			ToCardinality = other.ToCardinality;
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
			SecurityFilteringBehavior = other.SecurityFilteringBehavior;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ModelID.CopyFrom(other.ModelID, context);
			}
			FromTableID.CopyFrom(other.FromTableID, context);
			FromColumnID.CopyFrom(other.FromColumnID, context);
			ToTableID.CopyFrom(other.ToTableID, context);
			ToColumnID.CopyFrom(other.ToColumnID, context);
		}

		internal void CopyFrom(Body other)
		{
			Name = other.Name;
			IsActive = other.IsActive;
			Type = other.Type;
			CrossFilteringBehavior = other.CrossFilteringBehavior;
			JoinOnDateBehavior = other.JoinOnDateBehavior;
			RelyOnReferentialIntegrity = other.RelyOnReferentialIntegrity;
			FromCardinality = other.FromCardinality;
			ToCardinality = other.ToCardinality;
			State = other.State;
			ModifiedTime = other.ModifiedTime;
			RefreshedTime = other.RefreshedTime;
			SecurityFilteringBehavior = other.SecurityFilteringBehavior;
			ModelID.CopyFrom(other.ModelID, ObjectChangeTracker.BodyCloneContext);
			FromTableID.CopyFrom(other.FromTableID, ObjectChangeTracker.BodyCloneContext);
			FromColumnID.CopyFrom(other.FromColumnID, ObjectChangeTracker.BodyCloneContext);
			ToTableID.CopyFrom(other.ToTableID, ObjectChangeTracker.BodyCloneContext);
			ToColumnID.CopyFrom(other.ToColumnID, ObjectChangeTracker.BodyCloneContext);
		}

		public override void CopyFrom(MetadataObjectBody<Relationship> other, CopyContext context)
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
			if (!PropertyHelper.AreValuesIdentical(IsActive, other.IsActive))
			{
				context.RegisterPropertyChange(base.Owner, "IsActive", typeof(bool), PropertyFlags.DdlAndUser, other.IsActive, IsActive);
			}
			if (!PropertyHelper.AreValuesIdentical(CrossFilteringBehavior, other.CrossFilteringBehavior))
			{
				context.RegisterPropertyChange(base.Owner, "CrossFilteringBehavior", typeof(CrossFilteringBehavior), PropertyFlags.DdlAndUser, other.CrossFilteringBehavior, CrossFilteringBehavior);
			}
			if (!PropertyHelper.AreValuesIdentical(JoinOnDateBehavior, other.JoinOnDateBehavior))
			{
				context.RegisterPropertyChange(base.Owner, "JoinOnDateBehavior", typeof(DateTimeRelationshipBehavior), PropertyFlags.DdlAndUser, other.JoinOnDateBehavior, JoinOnDateBehavior);
			}
			if (!PropertyHelper.AreValuesIdentical(RelyOnReferentialIntegrity, other.RelyOnReferentialIntegrity))
			{
				context.RegisterPropertyChange(base.Owner, "RelyOnReferentialIntegrity", typeof(bool), PropertyFlags.DdlAndUser, other.RelyOnReferentialIntegrity, RelyOnReferentialIntegrity);
			}
			if (!PropertyHelper.AreValuesIdentical(FromCardinality, other.FromCardinality))
			{
				context.RegisterPropertyChange(base.Owner, "FromCardinality", typeof(RelationshipEndCardinality), PropertyFlags.DdlAndUser, other.FromCardinality, FromCardinality);
			}
			if (!PropertyHelper.AreValuesIdentical(ToCardinality, other.ToCardinality))
			{
				context.RegisterPropertyChange(base.Owner, "ToCardinality", typeof(RelationshipEndCardinality), PropertyFlags.DdlAndUser, other.ToCardinality, ToCardinality);
			}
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
			if (!PropertyHelper.AreValuesIdentical(SecurityFilteringBehavior, other.SecurityFilteringBehavior))
			{
				context.RegisterPropertyChange(base.Owner, "SecurityFilteringBehavior", typeof(SecurityFilteringBehavior), PropertyFlags.DdlAndUser, other.SecurityFilteringBehavior, SecurityFilteringBehavior);
			}
			ModelID.CompareWith(other.ModelID, "ModelID", "Model", PropertyFlags.ReadOnly, context);
			FromColumnID.CompareWith(other.FromColumnID, "FromColumnID", "FromColumn", PropertyFlags.None, context);
			ToColumnID.CompareWith(other.ToColumnID, "ToColumnID", "ToColumn", PropertyFlags.None, context);
			string text = "FromTableID";
			string customizedPropertyName = base.Owner.GetCustomizedPropertyName("FromTableID");
			if (text == customizedPropertyName)
			{
				FromTableID.CompareWith(other.FromTableID, text, PropertyFlags.None, context);
			}
			else
			{
				FromTableID.CompareWith(other.FromTableID, text, customizedPropertyName, PropertyFlags.None, context);
			}
			string text2 = "ToTableID";
			string customizedPropertyName2 = base.Owner.GetCustomizedPropertyName("ToTableID");
			if (text2 == customizedPropertyName2)
			{
				ToTableID.CompareWith(other.ToTableID, text2, PropertyFlags.None, context);
			}
			else
			{
				ToTableID.CompareWith(other.ToTableID, text2, customizedPropertyName2, PropertyFlags.None, context);
			}
		}

		public override void CompareWith(IMetadataObjectBody other, CompareContext context)
		{
			base.CompareWith(other, context);
			CompareWith((Body)other, context);
		}
	}

	internal Body body;

	private RelationshipAnnotationCollection _Annotations;

	public Table ToTable
	{
		get
		{
			return body.ToTableID.Object;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.ToTableID.Object, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "ToTable", typeof(Table), body.ToTableID.Object, value);
				Table oldValue = body.ToTableID.Object;
				body.ToTableID.Object = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "ToTable", typeof(Table), oldValue, value);
			}
		}
	}

	internal ObjectId _ToTableID
	{
		get
		{
			return body.ToTableID.ObjectID;
		}
		set
		{
			body.ToTableID.ObjectID = value;
		}
	}

	public Table FromTable
	{
		get
		{
			return body.FromTableID.Object;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.FromTableID.Object, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "FromTable", typeof(Table), body.FromTableID.Object, value);
				Table oldValue = body.FromTableID.Object;
				body.FromTableID.Object = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "FromTable", typeof(Table), oldValue, value);
			}
		}
	}

	internal ObjectId _FromTableID
	{
		get
		{
			return body.FromTableID.ObjectID;
		}
		set
		{
			body.FromTableID.ObjectID = value;
		}
	}

	public override ObjectType ObjectType => ObjectType.Relationship;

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

	public RelationshipAnnotationCollection Annotations => _Annotations;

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

	public bool IsActive
	{
		get
		{
			return body.IsActive;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.IsActive, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "IsActive", typeof(bool), body.IsActive, value);
				bool isActive = body.IsActive;
				body.IsActive = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "IsActive", typeof(bool), isActive, value);
			}
		}
	}

	public RelationshipType Type
	{
		get
		{
			return body.Type;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.Type, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Type", typeof(RelationshipType), body.Type, value);
				RelationshipType type = body.Type;
				body.Type = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Type", typeof(RelationshipType), type, value);
			}
		}
	}

	public CrossFilteringBehavior CrossFilteringBehavior
	{
		get
		{
			return body.CrossFilteringBehavior;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.CrossFilteringBehavior, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "CrossFilteringBehavior", typeof(CrossFilteringBehavior), body.CrossFilteringBehavior, value);
				CrossFilteringBehavior crossFilteringBehavior = body.CrossFilteringBehavior;
				body.CrossFilteringBehavior = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "CrossFilteringBehavior", typeof(CrossFilteringBehavior), crossFilteringBehavior, value);
			}
		}
	}

	public DateTimeRelationshipBehavior JoinOnDateBehavior
	{
		get
		{
			return body.JoinOnDateBehavior;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.JoinOnDateBehavior, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "JoinOnDateBehavior", typeof(DateTimeRelationshipBehavior), body.JoinOnDateBehavior, value);
				DateTimeRelationshipBehavior joinOnDateBehavior = body.JoinOnDateBehavior;
				body.JoinOnDateBehavior = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "JoinOnDateBehavior", typeof(DateTimeRelationshipBehavior), joinOnDateBehavior, value);
			}
		}
	}

	public bool RelyOnReferentialIntegrity
	{
		get
		{
			return body.RelyOnReferentialIntegrity;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.RelyOnReferentialIntegrity, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "RelyOnReferentialIntegrity", typeof(bool), body.RelyOnReferentialIntegrity, value);
				bool relyOnReferentialIntegrity = body.RelyOnReferentialIntegrity;
				body.RelyOnReferentialIntegrity = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "RelyOnReferentialIntegrity", typeof(bool), relyOnReferentialIntegrity, value);
			}
		}
	}

	internal RelationshipEndCardinality FromCardinality
	{
		get
		{
			return body.FromCardinality;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.FromCardinality, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "FromCardinality", typeof(RelationshipEndCardinality), body.FromCardinality, value);
				RelationshipEndCardinality fromCardinality = body.FromCardinality;
				body.FromCardinality = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "FromCardinality", typeof(RelationshipEndCardinality), fromCardinality, value);
			}
		}
	}

	internal RelationshipEndCardinality ToCardinality
	{
		get
		{
			return body.ToCardinality;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.ToCardinality, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "ToCardinality", typeof(RelationshipEndCardinality), body.ToCardinality, value);
				RelationshipEndCardinality toCardinality = body.ToCardinality;
				body.ToCardinality = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "ToCardinality", typeof(RelationshipEndCardinality), toCardinality, value);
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

	public SecurityFilteringBehavior SecurityFilteringBehavior
	{
		get
		{
			return body.SecurityFilteringBehavior;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.SecurityFilteringBehavior, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "SecurityFilteringBehavior", typeof(SecurityFilteringBehavior), body.SecurityFilteringBehavior, value);
				SecurityFilteringBehavior securityFilteringBehavior = body.SecurityFilteringBehavior;
				body.SecurityFilteringBehavior = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "SecurityFilteringBehavior", typeof(SecurityFilteringBehavior), securityFilteringBehavior, value);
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

	internal Column FromColumn
	{
		get
		{
			return body.FromColumnID.Object;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.FromColumnID.Object, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "FromColumn", typeof(Column), body.FromColumnID.Object, value);
				Column oldValue = body.FromColumnID.Object;
				body.FromColumnID.Object = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "FromColumn", typeof(Column), oldValue, value);
			}
		}
	}

	internal ObjectId _FromColumnID
	{
		get
		{
			return body.FromColumnID.ObjectID;
		}
		set
		{
			body.FromColumnID.ObjectID = value;
		}
	}

	internal Column ToColumn
	{
		get
		{
			return body.ToColumnID.Object;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.ToColumnID.Object, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "ToColumn", typeof(Column), body.ToColumnID.Object, value);
				Column oldValue = body.ToColumnID.Object;
				body.ToColumnID.Object = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "ToColumn", typeof(Column), oldValue, value);
			}
		}
	}

	internal ObjectId _ToColumnID
	{
		get
		{
			return body.ToColumnID.ObjectID;
		}
		set
		{
			body.ToColumnID.ObjectID = value;
		}
	}

	private void OnAfterConstructor()
	{
		FromCardinality = RelationshipEndCardinality.Many;
		ToCardinality = RelationshipEndCardinality.One;
	}

	internal override string GetFormattedObjectPath()
	{
		return TomSR.ObjectPath_Relationship_1Arg(Name);
	}

	internal Relationship()
	{
		body = new Body(this);
		body.Name = string.Empty;
		body.IsActive = true;
		body.Type = PropertyHelper.RelationshipTypeDefaultFromXsd(1);
		body.CrossFilteringBehavior = PropertyHelper.CrossFilteringBehaviorDefaultFromXsd(1);
		body.JoinOnDateBehavior = PropertyHelper.DateTimeRelationshipBehaviorDefaultFromXsd(1);
		body.RelyOnReferentialIntegrity = false;
		body.FromCardinality = PropertyHelper.RelationshipEndCardinalityDefaultFromXsd(0);
		body.ToCardinality = PropertyHelper.RelationshipEndCardinalityDefaultFromXsd(0);
		body.State = PropertyHelper.ObjectStateDefaultFromXsd(4);
		body.SecurityFilteringBehavior = PropertyHelper.SecurityFilteringBehaviorDefaultFromXsd(1);
		_Annotations = new RelationshipAnnotationCollection(this);
		OnAfterConstructor();
	}

	internal Relationship(StringComparerInfo comparerInfo)
	{
		body = new Body(this);
		body.Name = string.Empty;
		body.IsActive = true;
		body.Type = PropertyHelper.RelationshipTypeDefaultFromXsd(1);
		body.CrossFilteringBehavior = PropertyHelper.CrossFilteringBehaviorDefaultFromXsd(1);
		body.JoinOnDateBehavior = PropertyHelper.DateTimeRelationshipBehaviorDefaultFromXsd(1);
		body.RelyOnReferentialIntegrity = false;
		body.FromCardinality = PropertyHelper.RelationshipEndCardinalityDefaultFromXsd(0);
		body.ToCardinality = PropertyHelper.RelationshipEndCardinalityDefaultFromXsd(0);
		body.State = PropertyHelper.ObjectStateDefaultFromXsd(4);
		body.SecurityFilteringBehavior = PropertyHelper.SecurityFilteringBehaviorDefaultFromXsd(1);
		_Annotations = new RelationshipAnnotationCollection(this, comparerInfo);
		OnAfterConstructor();
	}

	internal override ITxObjectBody CreateBody()
	{
		return new Body(this);
	}

	internal override IMetadataObjectCollection GetParentCollection(MetadataObject parent)
	{
		return ((Model)parent).Relationships;
	}

	internal override void ResolveLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.ModelID.ResolveById(objectMap, throwIfCantResolve);
		body.FromTableID.ResolveById(objectMap, throwIfCantResolve);
		body.FromColumnID.ResolveById(objectMap, throwIfCantResolve);
		body.ToTableID.ResolveById(objectMap, throwIfCantResolve);
		body.ToColumnID.ResolveById(objectMap, throwIfCantResolve);
		if (Parent != null)
		{
			((Model)Parent).Relationships.Add(this);
		}
	}

	internal override void ResolveCrossLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.FromTableID.ResolveById(objectMap, throwIfCantResolve);
		body.FromColumnID.ResolveById(objectMap, throwIfCantResolve);
		body.ToTableID.ResolveById(objectMap, throwIfCantResolve);
		body.ToColumnID.ResolveById(objectMap, throwIfCantResolve);
	}

	internal override IEnumerable<IMetadataObjectCollection> GetChildrenCollections()
	{
		yield return _Annotations;
	}

	internal override IEnumerable<IObjectLink> GetLinks()
	{
		yield return body.ModelID;
		yield return body.FromTableID;
		yield return body.FromColumnID;
		yield return body.ToTableID;
		yield return body.ToColumnID;
	}

	internal void CopyFrom(Relationship other, CopyContext context)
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
		CopyFrom((Relationship)other, context);
	}

	[Obsolete("Deprecated. Use CopyTo method instead.", false)]
	public void CopyFrom(Relationship other)
	{
		CopyFrom(other, CopyFlags.UserCopy);
	}

	public void CopyTo(Relationship other)
	{
		other.CopyFrom(this, CopyFlags.UserCopy);
	}

	public Relationship Clone()
	{
		return CloneInternal<Relationship>();
	}

	internal override void WriteAllBodyProperties(IPropertyWriter writer, WriteOptions writeOptions, int dbCompatibilityLevel)
	{
		base.WriteAllBodyProperties(writer, writeOptions, dbCompatibilityLevel);
		ValidationUtil.ValidateCrossLink(body.FromTableID, null, throwOnError: true);
		if (body.FromTableID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "FromTableID", body.FromTableID.Object, writeOptions);
		}
		ValidationUtil.ValidateCrossLink(body.FromColumnID, null, throwOnError: true);
		if (body.FromColumnID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "FromColumnID", body.FromColumnID.Object, writeOptions);
		}
		ValidationUtil.ValidateCrossLink(body.ToTableID, null, throwOnError: true);
		if (body.ToTableID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "ToTableID", body.ToTableID.Object, writeOptions);
		}
		ValidationUtil.ValidateCrossLink(body.ToColumnID, null, throwOnError: true);
		if (body.ToColumnID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "ToColumnID", body.ToColumnID.Object, writeOptions);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Name))
		{
			writer.WriteProperty("Name", body.Name);
		}
		if (!body.IsActive)
		{
			writer.WriteProperty("IsActive", body.IsActive);
		}
		if (body.Type != PropertyHelper.RelationshipTypeDefaultFromXsd(1))
		{
			writer.WriteProperty("Type", body.Type);
		}
		if (body.CrossFilteringBehavior != PropertyHelper.CrossFilteringBehaviorDefaultFromXsd(1))
		{
			writer.WriteProperty("CrossFilteringBehavior", body.CrossFilteringBehavior);
		}
		if (body.JoinOnDateBehavior != PropertyHelper.DateTimeRelationshipBehaviorDefaultFromXsd(1))
		{
			writer.WriteProperty("JoinOnDateBehavior", body.JoinOnDateBehavior);
		}
		if (body.RelyOnReferentialIntegrity)
		{
			writer.WriteProperty("RelyOnReferentialIntegrity", body.RelyOnReferentialIntegrity);
		}
		if (body.FromCardinality != PropertyHelper.RelationshipEndCardinalityDefaultFromXsd(0))
		{
			writer.WriteProperty("FromCardinality", body.FromCardinality);
		}
		if (body.ToCardinality != PropertyHelper.RelationshipEndCardinalityDefaultFromXsd(0))
		{
			writer.WriteProperty("ToCardinality", body.ToCardinality);
		}
		if (body.SecurityFilteringBehavior != PropertyHelper.SecurityFilteringBehaviorDefaultFromXsd(1))
		{
			writer.WriteProperty("SecurityFilteringBehavior", body.SecurityFilteringBehavior);
		}
	}

	internal override void ReadAllBodyProperties(IPropertyReader reader)
	{
		base.ReadAllBodyProperties(reader);
		if (reader.TryReadProperty<ObjectId>("ModelID", out var propValue))
		{
			body.ModelID.ObjectID = propValue;
		}
		if (reader.TryReadProperty<ObjectId>("FromTableID", out var propValue2))
		{
			body.FromTableID.ObjectID = propValue2;
		}
		if (reader.TryReadProperty<ObjectId>("FromColumnID", out var propValue3))
		{
			body.FromColumnID.ObjectID = propValue3;
		}
		if (reader.TryReadProperty<ObjectId>("ToTableID", out var propValue4))
		{
			body.ToTableID.ObjectID = propValue4;
		}
		if (reader.TryReadProperty<ObjectId>("ToColumnID", out var propValue5))
		{
			body.ToColumnID.ObjectID = propValue5;
		}
		if (reader.TryReadProperty<string>("Name", out var propValue6))
		{
			body.Name = propValue6;
		}
		if (reader.TryReadProperty<bool>("IsActive", out var propValue7))
		{
			body.IsActive = propValue7;
		}
		if (reader.TryReadProperty<RelationshipType>("Type", out var propValue8))
		{
			body.Type = propValue8;
		}
		if (reader.TryReadProperty<CrossFilteringBehavior>("CrossFilteringBehavior", out var propValue9))
		{
			body.CrossFilteringBehavior = propValue9;
		}
		if (reader.TryReadProperty<DateTimeRelationshipBehavior>("JoinOnDateBehavior", out var propValue10))
		{
			body.JoinOnDateBehavior = propValue10;
		}
		if (reader.TryReadProperty<bool>("RelyOnReferentialIntegrity", out var propValue11))
		{
			body.RelyOnReferentialIntegrity = propValue11;
		}
		if (reader.TryReadProperty<RelationshipEndCardinality>("FromCardinality", out var propValue12))
		{
			body.FromCardinality = propValue12;
		}
		if (reader.TryReadProperty<RelationshipEndCardinality>("ToCardinality", out var propValue13))
		{
			body.ToCardinality = propValue13;
		}
		if (reader.TryReadProperty<ObjectState>("State", out var propValue14))
		{
			body.State = propValue14;
		}
		if (reader.TryReadProperty<DateTime>("ModifiedTime", out var propValue15))
		{
			body.ModifiedTime = propValue15;
		}
		if (reader.TryReadProperty<DateTime>("RefreshedTime", out var propValue16))
		{
			body.RefreshedTime = propValue16;
		}
		if (reader.TryReadProperty<SecurityFilteringBehavior>("SecurityFilteringBehavior", out var propValue17))
		{
			body.SecurityFilteringBehavior = propValue17;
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
