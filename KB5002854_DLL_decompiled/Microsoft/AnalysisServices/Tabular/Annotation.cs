using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class Annotation : NamedMetadataObject
{
	internal class Body : NamedMetadataObjectBody<Annotation>
	{
		internal string Name;

		internal string Value;

		internal DateTime ModifiedTime;

		internal UntypedParentLink<Annotation> ObjectID;

		public Body(Annotation owner)
			: base(owner)
		{
			base.owner = owner;
			ModifiedTime = DateTime.MinValue;
			ObjectID = new UntypedParentLink<Annotation>(owner, "Object");
		}

		internal bool IsEqualTo(Body other, CopyContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(Name, other.Name))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(Value, other.Value))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				if (!ObjectID.IsEqualTo(other.ObjectID, context))
				{
					return false;
				}
				ObjectID.CopyFrom(other.ObjectID, context);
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
			Value = other.Value;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ModifiedTime = other.ModifiedTime;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ObjectID.CopyFrom(other.ObjectID, context);
			}
		}

		internal void CopyFrom(Body other)
		{
			Name = other.Name;
			Value = other.Value;
			ModifiedTime = other.ModifiedTime;
			ObjectID.CopyFrom(other.ObjectID, ObjectChangeTracker.BodyCloneContext);
		}

		public override void CopyFrom(MetadataObjectBody<Annotation> other, CopyContext context)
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
			if (!PropertyHelper.AreValuesIdentical(Value, other.Value))
			{
				context.RegisterPropertyChange(base.Owner, "Value", typeof(string), PropertyFlags.DdlAndUser, other.Value, Value);
			}
			if (!PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				context.RegisterPropertyChange(base.Owner, "ModifiedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.ModifiedTime, ModifiedTime);
			}
			ObjectID.CompareWith(other.ObjectID, "ObjectID", "Object", PropertyFlags.ReadOnly, context);
		}

		public override void CompareWith(IMetadataObjectBody other, CompareContext context)
		{
			base.CompareWith(other, context);
			CompareWith((Body)other, context);
		}
	}

	internal Body body;

	public override ObjectType ObjectType => ObjectType.Annotation;

	public override MetadataObject Parent
	{
		get
		{
			return body.ObjectID.Object;
		}
		internal set
		{
			MetadataObject.UpdateMetadataObjectParent(body.ObjectID, value);
		}
	}

	internal override ObjectId ParentId => body.ObjectID.ObjectID;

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

	public string Value
	{
		get
		{
			return body.Value;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.Value, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Value", typeof(string), body.Value, value);
				string value2 = body.Value;
				body.Value = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Value", typeof(string), value2, value);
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

	public MetadataObject Object
	{
		get
		{
			return body.ObjectID.Object;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.ObjectID.Object, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Object", typeof(MetadataObject), body.ObjectID.Object, value);
				MetadataObject oldValue = body.ObjectID.Object;
				body.ObjectID.Object = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Object", typeof(MetadataObject), oldValue, value);
			}
		}
	}

	internal ObjectId _ObjectID
	{
		get
		{
			return body.ObjectID.ObjectID;
		}
		set
		{
			body.ObjectID.ObjectID = value;
		}
	}

	internal override string GetFormattedObjectPath()
	{
		return TomSR.ObjectPath_Annotation_1Arg(Name);
	}

	public Annotation()
	{
		body = new Body(this);
		body.Name = string.Empty;
		body.Value = string.Empty;
	}

	internal Annotation(StringComparerInfo comparerInfo)
	{
		body = new Body(this);
		body.Name = string.Empty;
		body.Value = string.Empty;
	}

	internal override ITxObjectBody CreateBody()
	{
		return new Body(this);
	}

	internal override MetadataObject CreateObjectOfSameType()
	{
		return new Annotation();
	}

	internal override IMetadataObjectCollection GetParentCollection(MetadataObject parent)
	{
		return parent.ObjectType switch
		{
			ObjectType.Model => ((Model)parent).Annotations, 
			ObjectType.DataSource => ((DataSource)parent).Annotations, 
			ObjectType.Table => ((Table)parent).Annotations, 
			ObjectType.Partition => ((Partition)parent).Annotations, 
			ObjectType.Column => ((Column)parent).Annotations, 
			ObjectType.AttributeHierarchy => ((AttributeHierarchy)parent).Annotations, 
			ObjectType.Hierarchy => ((Hierarchy)parent).Annotations, 
			ObjectType.Level => ((Level)parent).Annotations, 
			ObjectType.Measure => ((Measure)parent).Annotations, 
			ObjectType.Relationship => ((Relationship)parent).Annotations, 
			ObjectType.KPI => ((KPI)parent).Annotations, 
			ObjectType.Culture => ((Culture)parent).Annotations, 
			ObjectType.LinguisticMetadata => ((LinguisticMetadata)parent).Annotations, 
			ObjectType.Perspective => ((Perspective)parent).Annotations, 
			ObjectType.PerspectiveTable => ((PerspectiveTable)parent).Annotations, 
			ObjectType.PerspectiveColumn => ((PerspectiveColumn)parent).Annotations, 
			ObjectType.PerspectiveMeasure => ((PerspectiveMeasure)parent).Annotations, 
			ObjectType.PerspectiveHierarchy => ((PerspectiveHierarchy)parent).Annotations, 
			ObjectType.Role => ((ModelRole)parent).Annotations, 
			ObjectType.RoleMembership => ((ModelRoleMember)parent).Annotations, 
			ObjectType.TablePermission => ((TablePermission)parent).Annotations, 
			_ => throw Utils.CreateOopsException("Got a parent object of unexpected type: {0}", parent.GetType().Name), 
		};
	}

	internal override void ResolveLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.ObjectID.ResolveById(objectMap, throwIfCantResolve);
		if (Parent != null)
		{
			switch (Parent.ObjectType)
			{
			case ObjectType.Model:
				((Model)Parent).Annotations.Add(this);
				break;
			case ObjectType.DataSource:
				((DataSource)Parent).Annotations.Add(this);
				break;
			case ObjectType.Table:
				((Table)Parent).Annotations.Add(this);
				break;
			case ObjectType.Partition:
				((Partition)Parent).Annotations.Add(this);
				break;
			case ObjectType.Column:
				((Column)Parent).Annotations.Add(this);
				break;
			case ObjectType.AttributeHierarchy:
				((AttributeHierarchy)Parent).Annotations.Add(this);
				break;
			case ObjectType.Hierarchy:
				((Hierarchy)Parent).Annotations.Add(this);
				break;
			case ObjectType.Level:
				((Level)Parent).Annotations.Add(this);
				break;
			case ObjectType.Measure:
				((Measure)Parent).Annotations.Add(this);
				break;
			case ObjectType.Relationship:
				((Relationship)Parent).Annotations.Add(this);
				break;
			case ObjectType.KPI:
				((KPI)Parent).Annotations.Add(this);
				break;
			case ObjectType.Culture:
				((Culture)Parent).Annotations.Add(this);
				break;
			case ObjectType.LinguisticMetadata:
				((LinguisticMetadata)Parent).Annotations.Add(this);
				break;
			case ObjectType.Perspective:
				((Perspective)Parent).Annotations.Add(this);
				break;
			case ObjectType.PerspectiveTable:
				((PerspectiveTable)Parent).Annotations.Add(this);
				break;
			case ObjectType.PerspectiveColumn:
				((PerspectiveColumn)Parent).Annotations.Add(this);
				break;
			case ObjectType.PerspectiveMeasure:
				((PerspectiveMeasure)Parent).Annotations.Add(this);
				break;
			case ObjectType.PerspectiveHierarchy:
				((PerspectiveHierarchy)Parent).Annotations.Add(this);
				break;
			case ObjectType.Role:
				((ModelRole)Parent).Annotations.Add(this);
				break;
			case ObjectType.RoleMembership:
				((ModelRoleMember)Parent).Annotations.Add(this);
				break;
			case ObjectType.TablePermission:
				((TablePermission)Parent).Annotations.Add(this);
				break;
			default:
				throw Utils.CreateOopsException("Got a parent object of unexpected type: {0}", Parent.GetType().Name);
			}
		}
	}

	internal override void ResolveCrossLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
	}

	internal override IEnumerable<IMetadataObjectCollection> GetChildrenCollections()
	{
		yield break;
	}

	internal override IEnumerable<IObjectLink> GetLinks()
	{
		yield return body.ObjectID;
	}

	internal void CopyFrom(Annotation other, CopyContext context)
	{
		base.CopyFrom(other, context);
		if (!body.IsEqualTo(other.body, context))
		{
			ObjectChangeTracker.RegisterUpcomingPropertyChange(this);
		}
		body.CopyFrom(other.body, context);
	}

	internal override void CopyFrom(MetadataObject other, CopyContext context)
	{
		CopyFrom((Annotation)other, context);
	}

	[Obsolete("Deprecated. Use CopyTo method instead.", false)]
	public void CopyFrom(Annotation other)
	{
		CopyFrom(other, CopyFlags.UserCopy);
	}

	public void CopyTo(Annotation other)
	{
		other.CopyFrom(this, CopyFlags.UserCopy);
	}

	public Annotation Clone()
	{
		return CloneInternal<Annotation>();
	}

	internal override void WriteAllBodyProperties(IPropertyWriter writer, WriteOptions writeOptions, int dbCompatibilityLevel)
	{
		base.WriteAllBodyProperties(writer, writeOptions, dbCompatibilityLevel);
		if (body.ObjectID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "ObjectID", body.ObjectID.Object, writeOptions);
			if (body.ObjectID.Object != null)
			{
				writer.WriteProperty("ObjectType", (int)body.ObjectID.Object.ObjectType);
			}
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Name))
		{
			writer.WriteProperty("Name", body.Name);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Value))
		{
			writer.WriteProperty("Value", body.Value);
		}
	}

	internal override void ReadAllBodyProperties(IPropertyReader reader)
	{
		base.ReadAllBodyProperties(reader);
		if (reader.TryReadProperty<ObjectId>("ObjectID", out var propValue))
		{
			body.ObjectID.ObjectID = propValue;
		}
		if (reader.TryReadProperty<string>("Name", out var propValue2))
		{
			body.Name = propValue2;
		}
		if (reader.TryReadProperty<string>("Value", out var propValue3))
		{
			body.Value = propValue3;
		}
		if (reader.TryReadProperty<DateTime>("ModifiedTime", out var propValue4))
		{
			body.ModifiedTime = propValue4;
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
