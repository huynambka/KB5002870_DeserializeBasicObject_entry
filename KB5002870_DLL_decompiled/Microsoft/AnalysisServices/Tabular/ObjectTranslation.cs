using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class ObjectTranslation : MetadataObject
{
	internal class Body : MetadataObjectBody<ObjectTranslation>
	{
		internal TranslatedProperty Property;

		internal string Value;

		internal DateTime ModifiedTime;

		internal ParentLink<ObjectTranslation, Culture> CultureID;

		internal UntypedCrossLink<ObjectTranslation> ObjectID;

		public Body(ObjectTranslation owner)
			: base(owner)
		{
			base.owner = owner;
			ModifiedTime = DateTime.MinValue;
			CultureID = new ParentLink<ObjectTranslation, Culture>(owner, "Culture");
			ObjectID = new UntypedCrossLink<ObjectTranslation>(owner, "Object");
		}

		internal bool IsEqualTo(Body other, CopyContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(Property, other.Property))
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
				if (!CultureID.IsEqualTo(other.CultureID, context))
				{
					return false;
				}
				CultureID.CopyFrom(other.CultureID, context);
			}
			if (!ObjectID.IsEqualTo(other.ObjectID, context))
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
			Property = other.Property;
			Value = other.Value;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ModifiedTime = other.ModifiedTime;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				CultureID.CopyFrom(other.CultureID, context);
			}
			ObjectID.CopyFrom(other.ObjectID, context);
		}

		internal void CopyFrom(Body other)
		{
			Property = other.Property;
			Value = other.Value;
			ModifiedTime = other.ModifiedTime;
			CultureID.CopyFrom(other.CultureID, ObjectChangeTracker.BodyCloneContext);
			ObjectID.CopyFrom(other.ObjectID, ObjectChangeTracker.BodyCloneContext);
		}

		public override void CopyFrom(MetadataObjectBody<ObjectTranslation> other, CopyContext context)
		{
			base.CopyFrom(other, context);
			CopyFrom((Body)other, context);
		}

		internal void CompareWith(Body other, CompareContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(Property, other.Property))
			{
				context.RegisterPropertyChange(base.Owner, "Property", typeof(TranslatedProperty), PropertyFlags.DdlAndUser, other.Property, Property);
			}
			if (!PropertyHelper.AreValuesIdentical(Value, other.Value))
			{
				context.RegisterPropertyChange(base.Owner, "Value", typeof(string), PropertyFlags.DdlAndUser, other.Value, Value);
			}
			if (!PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				context.RegisterPropertyChange(base.Owner, "ModifiedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.ModifiedTime, ModifiedTime);
			}
			CultureID.CompareWith(other.CultureID, "CultureID", "Culture", PropertyFlags.ReadOnly, context);
			ObjectID.CompareWith(other.ObjectID, "ObjectID", "Object", PropertyFlags.None, context);
		}

		public override void CompareWith(IMetadataObjectBody other, CompareContext context)
		{
			base.CompareWith(other, context);
			CompareWith((Body)other, context);
		}
	}

	internal Body body;

	public override ObjectType ObjectType => ObjectType.ObjectTranslation;

	public override MetadataObject Parent
	{
		get
		{
			return body.CultureID.Object;
		}
		internal set
		{
			MetadataObject.UpdateMetadataObjectParent(body.CultureID, (Culture)value);
		}
	}

	internal override ObjectId ParentId => body.CultureID.ObjectID;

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

	public TranslatedProperty Property
	{
		get
		{
			return body.Property;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.Property, value))
			{
				if (Parent != null)
				{
					throw new InvalidOperationException(TomSR.Exception_CantChangeImmutableProperty("Property", "ObjectTranslation"));
				}
				ObjectChangeTracker.RegisterPropertyChanging(this, "Property", typeof(TranslatedProperty), body.Property, value);
				TranslatedProperty property = body.Property;
				body.Property = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Property", typeof(TranslatedProperty), property, value);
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

	public Culture Culture
	{
		get
		{
			return body.CultureID.Object;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.CultureID.Object, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Culture", typeof(Culture), body.CultureID.Object, value);
				Culture oldValue = body.CultureID.Object;
				body.CultureID.Object = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Culture", typeof(Culture), oldValue, value);
			}
		}
	}

	internal ObjectId _CultureID
	{
		get
		{
			return body.CultureID.ObjectID;
		}
		set
		{
			body.CultureID.ObjectID = value;
		}
	}

	public MetadataObject Object
	{
		get
		{
			return body.ObjectID.Object;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.ObjectID.Object, value))
			{
				if (body.ObjectID.Object != null)
				{
					throw new InvalidOperationException(TomSR.Exception_CantChangeImmutableProperty("Object", "ObjectTranslation"));
				}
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

	internal override bool TryResolveCrossLinksByPath()
	{
		if (Culture != null)
		{
			Culture.ObjectTranslations.RemoveFromIndex(this);
		}
		bool result = base.TryResolveCrossLinksByPath();
		if (Culture != null)
		{
			Culture.ObjectTranslations.AddToIndex(this);
		}
		return result;
	}

	internal override void TryResolveCrossLinksAfterCopy(CopyContext copyContext)
	{
		if (Culture != null)
		{
			Culture.ObjectTranslations.RemoveFromIndex(this);
		}
		base.TryResolveCrossLinksAfterCopy(copyContext);
		if (Culture != null)
		{
			Culture.ObjectTranslations.AddToIndex(this);
		}
	}

	private void OnBeforeCopyFrom(ObjectTranslation other, CopyContext context)
	{
		if (Culture != null)
		{
			Culture.ObjectTranslations.RemoveFromIndex(this);
		}
	}

	private void OnAfterCopyFrom(ObjectTranslation other, CopyContext context)
	{
		if (Culture != null)
		{
			Culture.ObjectTranslations.AddToIndex(this);
		}
	}

	private void OnBeforeResolveLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		if (Culture != null)
		{
			Culture.ObjectTranslations.RemoveFromIndex(this);
		}
	}

	private void OnAfterResolveLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		if (Culture != null)
		{
			Culture.ObjectTranslations.AddToIndex(this);
		}
	}

	private void OnBeforeResolveCrossLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		if (Culture != null)
		{
			Culture.ObjectTranslations.RemoveFromIndex(this);
		}
	}

	private void OnAfterResolveCrossLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		if (Culture != null)
		{
			Culture.ObjectTranslations.AddToIndex(this);
		}
	}

	internal override string GetFormattedObjectPath()
	{
		if (Culture != null)
		{
			return TomSR.ObjectPath_ObjectTranslation_1Arg(Culture.Name);
		}
		return TomSR.ObjectPath_ObjectTranslation_0Args;
	}

	public ObjectTranslation()
	{
		body = new Body(this);
		body.Property = PropertyHelper.TranslatedPropertyDefaultFromXsd(-1);
		body.Value = string.Empty;
	}

	internal ObjectTranslation(StringComparerInfo comparerInfo)
	{
		body = new Body(this);
		body.Property = PropertyHelper.TranslatedPropertyDefaultFromXsd(-1);
		body.Value = string.Empty;
	}

	internal override ITxObjectBody CreateBody()
	{
		return new Body(this);
	}

	internal override MetadataObject CreateObjectOfSameType()
	{
		return new ObjectTranslation();
	}

	internal override IMetadataObjectCollection GetParentCollection(MetadataObject parent)
	{
		return ((Culture)parent).ObjectTranslations;
	}

	internal override void ResolveLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		OnBeforeResolveLinks(objectMap, throwIfCantResolve);
		body.CultureID.ResolveById(objectMap, throwIfCantResolve);
		body.ObjectID.ResolveById(objectMap, throwIfCantResolve);
		if (Parent != null)
		{
			((Culture)Parent).ObjectTranslations.Add(this);
		}
		OnAfterResolveLinks(objectMap, throwIfCantResolve);
	}

	internal override void ResolveCrossLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		OnBeforeResolveCrossLinks(objectMap, throwIfCantResolve);
		body.ObjectID.ResolveById(objectMap, throwIfCantResolve);
		OnAfterResolveCrossLinks(objectMap, throwIfCantResolve);
	}

	internal override IEnumerable<IMetadataObjectCollection> GetChildrenCollections()
	{
		yield break;
	}

	internal override IEnumerable<IObjectLink> GetLinks()
	{
		yield return body.CultureID;
		yield return body.ObjectID;
	}

	internal void CopyFrom(ObjectTranslation other, CopyContext context)
	{
		OnBeforeCopyFrom(other, context);
		base.CopyFrom(other, context);
		if (!body.IsEqualTo(other.body, context))
		{
			ObjectChangeTracker.RegisterUpcomingPropertyChange(this);
		}
		body.CopyFrom(other.body, context);
		OnAfterCopyFrom(other, context);
	}

	internal override void CopyFrom(MetadataObject other, CopyContext context)
	{
		CopyFrom((ObjectTranslation)other, context);
	}

	[Obsolete("Deprecated. Use CopyTo method instead.", false)]
	public void CopyFrom(ObjectTranslation other)
	{
		CopyFrom(other, CopyFlags.UserCopy);
	}

	public void CopyTo(ObjectTranslation other)
	{
		other.CopyFrom(this, CopyFlags.UserCopy);
	}

	public ObjectTranslation Clone()
	{
		return CloneInternal<ObjectTranslation>();
	}

	internal override void WriteAllBodyProperties(IPropertyWriter writer, WriteOptions writeOptions, int dbCompatibilityLevel)
	{
		base.WriteAllBodyProperties(writer, writeOptions, dbCompatibilityLevel);
		if (body.CultureID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "CultureID", body.CultureID.Object, writeOptions);
		}
		ValidationUtil.ValidateCrossLink(body.ObjectID, null, throwOnError: true);
		if (body.ObjectID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "ObjectID", body.ObjectID.Object, writeOptions);
			if (body.ObjectID.Object != null)
			{
				writer.WriteProperty("ObjectType", (int)body.ObjectID.Object.ObjectType);
			}
		}
		if (body.Property != PropertyHelper.TranslatedPropertyDefaultFromXsd(-1))
		{
			writer.WriteProperty("Property", body.Property);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Value))
		{
			writer.WriteProperty("Value", body.Value);
		}
	}

	internal override void ReadAllBodyProperties(IPropertyReader reader)
	{
		base.ReadAllBodyProperties(reader);
		if (reader.TryReadProperty<ObjectId>("CultureID", out var propValue))
		{
			body.CultureID.ObjectID = propValue;
		}
		if (reader.TryReadProperty<ObjectId>("ObjectID", out var propValue2))
		{
			body.ObjectID.ObjectID = propValue2;
		}
		if (reader.TryReadProperty<TranslatedProperty>("Property", out var propValue3))
		{
			body.Property = propValue3;
		}
		if (reader.TryReadProperty<string>("Value", out var propValue4))
		{
			body.Value = propValue4;
		}
		if (reader.TryReadProperty<DateTime>("ModifiedTime", out var propValue5))
		{
			body.ModifiedTime = propValue5;
		}
	}
}
