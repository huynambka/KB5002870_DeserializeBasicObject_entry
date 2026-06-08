using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class ObjectTranslationCollection : MetadataObjectCollection<ObjectTranslation, Culture>
{
	internal class TranslatedEntity : IEquatable<TranslatedEntity>
	{
		public MetadataObject Object { get; private set; }

		public ObjectId ObjectId { get; private set; }

		public TranslatedProperty Property { get; private set; }

		public TranslatedEntity(MetadataObject translatedObj, ObjectId translatedObjectId, TranslatedProperty translatedProp)
		{
			Object = translatedObj;
			ObjectId = translatedObjectId;
			Property = translatedProp;
		}

		public TranslatedEntity(MetadataObject translatedObj, TranslatedProperty translatedProp)
		{
			Object = translatedObj;
			ObjectId = translatedObj.Id;
			Property = translatedProp;
		}

		public override int GetHashCode()
		{
			return ((Object != null) ? Object.GetHashCode() : 0) ^ ObjectId.GetHashCode() ^ Property.GetHashCode();
		}

		public override bool Equals(object obj)
		{
			if (!(obj is TranslatedEntity other))
			{
				return false;
			}
			return Equals(other);
		}

		public bool Equals(TranslatedEntity other)
		{
			if (Object == other.Object && ObjectId == other.ObjectId)
			{
				return Property == other.Property;
			}
			return false;
		}
	}

	internal new class Body : MetadataObjectCollection<ObjectTranslation, Culture>.Body
	{
		internal Dictionary<TranslatedEntity, ObjectTranslation> MapByObjectAndProperty { get; private set; }

		public Body(ObjectTranslationCollection owner)
			: base((MetadataObjectCollection<ObjectTranslation, Culture>)owner)
		{
			MapByObjectAndProperty = new Dictionary<TranslatedEntity, ObjectTranslation>();
		}

		internal void CopyFrom(Body other, CopyContext context)
		{
			base.CopyFrom(other, context);
			MapByObjectAndProperty.Clear();
			foreach (KeyValuePair<TranslatedEntity, ObjectTranslation> item in other.MapByObjectAndProperty)
			{
				MapByObjectAndProperty.Add(item.Key, item.Value);
			}
		}

		internal override void CopyFrom(MetadataObjectCollection<ObjectTranslation, Culture>.Body other, CopyContext context)
		{
			CopyFrom((Body)other, context);
		}

		internal void AddToIndex(ObjectTranslation item)
		{
			if (item.body.ObjectID.IsResolved)
			{
				TranslatedEntity key = new TranslatedEntity(item.Object, item._ObjectID, item.Property);
				MapByObjectAndProperty[key] = item;
			}
		}

		internal void RemoveFromIndex(ObjectTranslation item)
		{
			TranslatedEntity key = new TranslatedEntity(item.Object, item._ObjectID, item.Property);
			if (MapByObjectAndProperty.ContainsKey(key))
			{
				MapByObjectAndProperty.Remove(key);
			}
		}

		internal void RebuildIndex()
		{
			MapByObjectAndProperty.Clear();
			foreach (ObjectTranslation item in base.Owner)
			{
				AddToIndex(item);
			}
		}
	}

	private static List<TranslatedProperty> AllTranslatableProperties = new List<TranslatedProperty>(new TranslatedProperty[3]
	{
		TranslatedProperty.Caption,
		TranslatedProperty.Description,
		TranslatedProperty.DisplayFolder
	});

	private Body body;

	public ObjectTranslation this[MetadataObject translatedObj, TranslatedProperty translatedProp]
	{
		get
		{
			TranslatedEntity key = new TranslatedEntity(translatedObj, translatedProp);
			if (body.MapByObjectAndProperty.ContainsKey(key))
			{
				return body.MapByObjectAndProperty[key];
			}
			return null;
		}
	}

	internal override MetadataObjectCollection<ObjectTranslation, Culture>.Body _Body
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

	private void OnAfterConstructor()
	{
		body = new Body(this);
	}

	public void SetTranslation(MetadataObject translatedObj, TranslatedProperty translatedProp, string value)
	{
		TranslatedEntity key = new TranslatedEntity(translatedObj, translatedProp);
		if (string.IsNullOrEmpty(value))
		{
			if (body.MapByObjectAndProperty.ContainsKey(key))
			{
				Remove(body.MapByObjectAndProperty[key]);
			}
		}
		else if (body.MapByObjectAndProperty.ContainsKey(key))
		{
			body.MapByObjectAndProperty[key].Value = value;
		}
		else
		{
			Add(new ObjectTranslation
			{
				Object = translatedObj,
				Property = translatedProp,
				Value = value
			});
		}
	}

	internal override void OnItemAdding(ObjectTranslation item)
	{
		base.OnItemAdding(item);
		if (item.Object == null && item.body.ObjectID.IsResolved)
		{
			throw new ArgumentException(TomSR.Exception_TranslatedObjectNull);
		}
		if (item.Value == null)
		{
			throw new ArgumentNullException("item.Value");
		}
		if (item.body.ObjectID.IsResolved && body.MapByObjectAndProperty.ContainsKey(new TranslatedEntity(item.Object, item._ObjectID, item.Property)))
		{
			throw new ArgumentException(TomSR.Exception_ObjectTranslationAlreadyContainsTranslation(item.Property.ToString(), item.Object.GetFormattedObjectPath()));
		}
	}

	internal override void OnItemAdded(ObjectTranslation item)
	{
		base.OnItemAdded(item);
		AddToIndex(item);
	}

	internal override void OnItemRemoved(ObjectTranslation item)
	{
		base.OnItemRemoved(item);
		if (item.body.ObjectID.IsResolved)
		{
			RemoveFromIndex(item);
		}
	}

	internal void AddToIndex(ObjectTranslation item)
	{
		body.AddToIndex(item);
	}

	internal void RemoveFromIndex(ObjectTranslation item)
	{
		body.RemoveFromIndex(item);
	}

	internal void RebuildIndex()
	{
		body.RebuildIndex();
	}

	internal override MetadataObjectCollection<ObjectTranslation, Culture>.Body CreateBody()
	{
		return new Body(this);
	}

	internal override void CompareWith(MetadataObjectCollection<ObjectTranslation, Culture> other, CopyContext copyContext, Action<ObjectTranslation> invokeOnRemoved, Action<ObjectTranslation> invokeOnAdded, Action<ObjectTranslation, ObjectTranslation> invokeOnMatching)
	{
		_ = (ObjectTranslationCollection)other;
		Utils.CompareCollections(this, other, (copyContext.Flags & CopyFlags.Incremental) == CopyFlags.Incremental, new GenericLinkBasedObjectComparer<ObjectTranslation>(copyContext, (ObjectTranslation objTr) => objTr.body.ObjectID, (ObjectTranslation objTr) => objTr.body.Property), invokeOnRemoved, invokeOnAdded, invokeOnMatching);
	}

	internal ObjectTranslationCollection(Culture parent)
		: base(ObjectType.ObjectTranslation, parent)
	{
		OnAfterConstructor();
	}
}
