using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class Culture : NamedMetadataObject
{
	internal class Body : NamedMetadataObjectBody<Culture>
	{
		internal string Name;

		internal DateTime ModifiedTime;

		internal DateTime StructureModifiedTime;

		internal ParentLink<Culture, Model> ModelID;

		internal ChildLink<Culture, LinguisticMetadata> LinguisticMetadataID;

		public Body(Culture owner)
			: base(owner)
		{
			base.owner = owner;
			ModifiedTime = DateTime.MinValue;
			StructureModifiedTime = DateTime.MinValue;
			ModelID = new ParentLink<Culture, Model>(owner, "Model");
			LinguisticMetadataID = new ChildLink<Culture, LinguisticMetadata>(owner, "LinguisticMetadata");
		}

		internal bool IsEqualTo(Body other, CopyContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(Name, other.Name))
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
			if (!LinguisticMetadataID.IsEqualTo(other.LinguisticMetadataID, context))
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
			LinguisticMetadataID.CopyFrom(other.LinguisticMetadataID, context);
		}

		internal void CopyFrom(Body other)
		{
			Name = other.Name;
			ModifiedTime = other.ModifiedTime;
			StructureModifiedTime = other.StructureModifiedTime;
			ModelID.CopyFrom(other.ModelID, ObjectChangeTracker.BodyCloneContext);
			LinguisticMetadataID.CopyFrom(other.LinguisticMetadataID, ObjectChangeTracker.BodyCloneContext);
		}

		public override void CopyFrom(MetadataObjectBody<Culture> other, CopyContext context)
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
			if (!PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				context.RegisterPropertyChange(base.Owner, "ModifiedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.ModifiedTime, ModifiedTime);
			}
			if (!PropertyHelper.AreValuesIdentical(StructureModifiedTime, other.StructureModifiedTime))
			{
				context.RegisterPropertyChange(base.Owner, "StructureModifiedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.StructureModifiedTime, StructureModifiedTime);
			}
			ModelID.CompareWith(other.ModelID, "ModelID", "Model", PropertyFlags.ReadOnly, context);
			LinguisticMetadataID.CompareWith(other.LinguisticMetadataID, "LinguisticMetadataID", "LinguisticMetadata", PropertyFlags.None, context);
		}

		public override void CompareWith(IMetadataObjectBody other, CompareContext context)
		{
			base.CompareWith(other, context);
			CompareWith((Body)other, context);
		}
	}

	internal Body body;

	private ObjectTranslationCollection _ObjectTranslations;

	private CultureAnnotationCollection _Annotations;

	public override ObjectType ObjectType => ObjectType.Culture;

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

	public ObjectTranslationCollection ObjectTranslations => _ObjectTranslations;

	public CultureAnnotationCollection Annotations => _Annotations;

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

	public LinguisticMetadata LinguisticMetadata
	{
		get
		{
			return body.LinguisticMetadataID.Object;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.LinguisticMetadataID.Object, value))
			{
				Stack<string> requestingPaths = null;
				if (value != null)
				{
					requestingPaths = ValidateCompatLevelRequirement(value.CompatLevelRequirement, $"[{GetFormattedObjectPath()}]::{value.CompatLevelRequestingPath}");
				}
				ObjectChangeTracker.RegisterPropertyChanging(this, "LinguisticMetadata", typeof(LinguisticMetadata), body.LinguisticMetadataID.Object, value);
				if (value != null)
				{
					SetCompatLevelRequirement(value.CompatLevelRequirement, requestingPaths);
				}
				else
				{
					ResetCompatLevelRequirement();
				}
				LinguisticMetadata oldValue = body.LinguisticMetadataID.Object;
				body.LinguisticMetadataID.Object = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "LinguisticMetadata", typeof(LinguisticMetadata), oldValue, value);
			}
		}
	}

	internal ObjectId _LinguisticMetadataID
	{
		get
		{
			return body.LinguisticMetadataID.ObjectID;
		}
		set
		{
			body.LinguisticMetadataID.ObjectID = value;
		}
	}

	internal override string GetFormattedObjectPath()
	{
		return TomSR.ObjectPath_Culture_1Arg(Name);
	}

	public Culture()
	{
		body = new Body(this);
		body.Name = string.Empty;
		_ObjectTranslations = new ObjectTranslationCollection(this);
		_Annotations = new CultureAnnotationCollection(this);
	}

	internal Culture(StringComparerInfo comparerInfo)
	{
		body = new Body(this);
		body.Name = string.Empty;
		_ObjectTranslations = new ObjectTranslationCollection(this);
		_Annotations = new CultureAnnotationCollection(this, comparerInfo);
	}

	internal override ITxObjectBody CreateBody()
	{
		return new Body(this);
	}

	internal override MetadataObject CreateObjectOfSameType()
	{
		return new Culture();
	}

	internal override IMetadataObjectCollection GetParentCollection(MetadataObject parent)
	{
		return ((Model)parent).Cultures;
	}

	internal override void ResolveLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.ModelID.ResolveById(objectMap, throwIfCantResolve);
		body.LinguisticMetadataID.ResolveById(objectMap, throwIfCantResolve);
		if (Parent != null)
		{
			((Model)Parent).Cultures.Add(this);
		}
	}

	internal override void ResolveCrossLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
	}

	internal override IEnumerable<IMetadataObjectCollection> GetChildrenCollections()
	{
		yield return _ObjectTranslations;
		yield return _Annotations;
	}

	internal override IEnumerable<IObjectLink> GetLinks()
	{
		yield return body.ModelID;
		yield return body.LinguisticMetadataID;
	}

	internal void CopyFrom(Culture other, CopyContext context)
	{
		base.CopyFrom(other, context);
		if (!body.IsEqualTo(other.body, context))
		{
			ObjectChangeTracker.RegisterUpcomingPropertyChange(this);
		}
		body.CopyFrom(other.body, context);
		if ((context.Flags & CopyFlags.ShallowCopy) != CopyFlags.ShallowCopy)
		{
			ObjectTranslations.CopyFrom(other.ObjectTranslations, context);
			Annotations.CopyFrom(other.Annotations, context);
		}
	}

	internal override void CopyFrom(MetadataObject other, CopyContext context)
	{
		CopyFrom((Culture)other, context);
	}

	[Obsolete("Deprecated. Use CopyTo method instead.", false)]
	public void CopyFrom(Culture other)
	{
		CopyFrom(other, CopyFlags.UserCopy);
	}

	public void CopyTo(Culture other)
	{
		other.CopyFrom(this, CopyFlags.UserCopy);
	}

	public Culture Clone()
	{
		return CloneInternal<Culture>();
	}

	internal override void WriteAllBodyProperties(IPropertyWriter writer, WriteOptions writeOptions, int dbCompatibilityLevel)
	{
		base.WriteAllBodyProperties(writer, writeOptions, dbCompatibilityLevel);
		if (!PropertyHelper.IsDefaultValueForString(body.Name))
		{
			writer.WriteProperty("Name", body.Name);
		}
	}

	internal override void ReadAllBodyProperties(IPropertyReader reader)
	{
		base.ReadAllBodyProperties(reader);
		if (reader.TryReadProperty<ObjectId>("ModelID", out var propValue))
		{
			body.ModelID.ObjectID = propValue;
		}
		if (reader.TryReadProperty<ObjectId>("LinguisticMetadataID", out var propValue2))
		{
			body.LinguisticMetadataID.ObjectID = propValue2;
		}
		if (reader.TryReadProperty<string>("Name", out var propValue3))
		{
			body.Name = propValue3;
		}
		if (reader.TryReadProperty<DateTime>("ModifiedTime", out var propValue4))
		{
			body.ModifiedTime = propValue4;
		}
		if (reader.TryReadProperty<DateTime>("StructureModifiedTime", out var propValue5))
		{
			body.StructureModifiedTime = propValue5;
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
