using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class LinguisticMetadata : MetadataObject
{
	internal class Body : MetadataObjectBody<LinguisticMetadata>
	{
		internal string Content;

		internal DateTime ModifiedTime;

		internal ParentLink<LinguisticMetadata, Culture> CultureID;

		public Body(LinguisticMetadata owner)
			: base(owner)
		{
			base.owner = owner;
			ModifiedTime = DateTime.MinValue;
			CultureID = new ParentLink<LinguisticMetadata, Culture>(owner, "Culture");
		}

		internal bool IsEqualTo(Body other, CopyContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(Content, other.Content))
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
			return true;
		}

		internal void CopyFrom(Body other, CopyContext context)
		{
			if ((context.Flags & CopyFlags.CloningBody) == CopyFlags.CloningBody)
			{
				CopyFrom(other);
				return;
			}
			Content = other.Content;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ModifiedTime = other.ModifiedTime;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				CultureID.CopyFrom(other.CultureID, context);
			}
		}

		internal void CopyFrom(Body other)
		{
			Content = other.Content;
			ModifiedTime = other.ModifiedTime;
			CultureID.CopyFrom(other.CultureID, ObjectChangeTracker.BodyCloneContext);
		}

		public override void CopyFrom(MetadataObjectBody<LinguisticMetadata> other, CopyContext context)
		{
			base.CopyFrom(other, context);
			CopyFrom((Body)other, context);
		}

		internal void CompareWith(Body other, CompareContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(Content, other.Content))
			{
				context.RegisterPropertyChange(base.Owner, "Content", typeof(string), PropertyFlags.DdlAndUser, other.Content, Content);
			}
			if (!PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				context.RegisterPropertyChange(base.Owner, "ModifiedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.ModifiedTime, ModifiedTime);
			}
			CultureID.CompareWith(other.CultureID, "CultureID", "Culture", PropertyFlags.ReadOnly, context);
		}

		public override void CompareWith(IMetadataObjectBody other, CompareContext context)
		{
			base.CompareWith(other, context);
			CompareWith((Body)other, context);
		}
	}

	internal Body body;

	private LinguisticMetadataAnnotationCollection _Annotations;

	public override ObjectType ObjectType => ObjectType.LinguisticMetadata;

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

	public LinguisticMetadataAnnotationCollection Annotations => _Annotations;

	public string Content
	{
		get
		{
			return body.Content;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.Content, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Content", typeof(string), body.Content, value);
				string content = body.Content;
				body.Content = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Content", typeof(string), content, value);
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

	internal override string GetFormattedObjectPath()
	{
		if (Culture != null)
		{
			return TomSR.ObjectPath_LinguisticMetadata_1Arg(Culture.Name);
		}
		return TomSR.ObjectPath_LinguisticMetadata_0Args;
	}

	public LinguisticMetadata()
	{
		body = new Body(this);
		body.Content = string.Empty;
		_Annotations = new LinguisticMetadataAnnotationCollection(this);
	}

	internal LinguisticMetadata(StringComparerInfo comparerInfo)
	{
		body = new Body(this);
		body.Content = string.Empty;
		_Annotations = new LinguisticMetadataAnnotationCollection(this, comparerInfo);
	}

	internal override ITxObjectBody CreateBody()
	{
		return new Body(this);
	}

	internal override MetadataObject CreateObjectOfSameType()
	{
		return new LinguisticMetadata();
	}

	internal override IMetadataObjectCollection GetParentCollection(MetadataObject parent)
	{
		return null;
	}

	internal override void ResolveLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.CultureID.ResolveById(objectMap, throwIfCantResolve);
	}

	internal override void ResolveCrossLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
	}

	internal override IEnumerable<IMetadataObjectCollection> GetChildrenCollections()
	{
		yield return _Annotations;
	}

	internal override IEnumerable<IObjectLink> GetLinks()
	{
		yield return body.CultureID;
	}

	internal void CopyFrom(LinguisticMetadata other, CopyContext context)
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
		CopyFrom((LinguisticMetadata)other, context);
	}

	[Obsolete("Deprecated. Use CopyTo method instead.", false)]
	public void CopyFrom(LinguisticMetadata other)
	{
		CopyFrom(other, CopyFlags.UserCopy);
	}

	public void CopyTo(LinguisticMetadata other)
	{
		other.CopyFrom(this, CopyFlags.UserCopy);
	}

	public LinguisticMetadata Clone()
	{
		return CloneInternal<LinguisticMetadata>();
	}

	internal override void WriteAllBodyProperties(IPropertyWriter writer, WriteOptions writeOptions, int dbCompatibilityLevel)
	{
		base.WriteAllBodyProperties(writer, writeOptions, dbCompatibilityLevel);
		if (body.CultureID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "CultureID", body.CultureID.Object, writeOptions);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Content))
		{
			writer.WriteProperty("Content", body.Content);
		}
	}

	internal override void ReadAllBodyProperties(IPropertyReader reader)
	{
		base.ReadAllBodyProperties(reader);
		if (reader.TryReadProperty<ObjectId>("CultureID", out var propValue))
		{
			body.CultureID.ObjectID = propValue;
		}
		if (reader.TryReadProperty<string>("Content", out var propValue2))
		{
			body.Content = propValue2;
		}
		if (reader.TryReadProperty<DateTime>("ModifiedTime", out var propValue3))
		{
			body.ModifiedTime = propValue3;
		}
	}
}
