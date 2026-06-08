using System;
using System.Collections.Generic;
using System.Data;

namespace Microsoft.AnalysisServices.Turtle;

internal abstract class ObjectLinkBase<TOwner, TObject> where TOwner : MetadataObject where TObject : MetadataObject
{
	private TOwner owner;

	private TObject obj;

	private ObjectId id;

	private string attrID;

	private int iAttrID;

	internal TOwner Owner => owner;

	protected string IDAttribute => attrID;

	internal bool IsNull => ObjectID.IsNull;

	internal ObjectId ObjectID => id;

	internal MetadataObject Object => obj;

	protected ObjectLinkBase(TOwner owner, string attrID, int iAttrID)
	{
		this.owner = owner;
		this.attrID = attrID;
		this.iAttrID = iAttrID;
	}

	protected void SetObject(TObject value)
	{
		SetObject(value, ObjectId.Null);
	}

	protected void SetObject(TObject value, ObjectId id)
	{
		Util.Verify(value == null || id.IsNull || value.ID == id);
		obj = value;
		this.id = value?.ID ?? id;
	}

	protected void SetID(ObjectId value)
	{
		Util.Verify(!value.IsNull && (id.IsNull || id == value));
		id = value;
	}

	protected void CopyID(ObjectLinkBase<TOwner, TObject> other)
	{
		id = other.id;
		if (obj != null && !id.IsNull && !obj.ID.IsNull && obj.ID != other.id)
		{
			obj = null;
		}
	}

	internal bool IsEqual(MetadataObject other)
	{
		if (ObjectID.IsNull || other == null || other.ID.IsNull)
		{
			return obj == other;
		}
		return ObjectID == other.ID;
	}

	internal virtual void Load(DataRow row, int[] columnMapping)
	{
		int num = columnMapping[iAttrID];
		if (num != -1)
		{
			object obj = row[num];
			if (!(obj is DBNull))
			{
				id = PropertyHelper.ConvertDataToID(obj);
			}
		}
	}

	internal virtual bool ApplyImpact(DataRow row, int[] columnMapping)
	{
		int num = columnMapping[iAttrID];
		if (num == -1)
		{
			return false;
		}
		ObjectId objectId = ObjectId.Null;
		object obj = row[num];
		if (!(obj is DBNull))
		{
			objectId = PropertyHelper.ConvertDataToID(obj);
		}
		if (id != objectId)
		{
			this.obj = null;
			id = objectId;
			return true;
		}
		return false;
	}

	protected void Compare(ObjectLinkBase<TOwner, TObject> other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
	{
		if (ObjectID.IsNull != other.ObjectID.IsNull)
		{
			throw new CompareSchemaException(thisObj, otherObj, "Wrong object ID: expected {0}, got {1}", ObjectID, other.ObjectID);
		}
		if (!ObjectID.IsNull)
		{
			try
			{
				Object.ComparePath(other.Object);
			}
			catch (CompareSchemaException ex)
			{
				throw new CompareSchemaException(thisObj, otherObj, "child objects are different: {0}", ex.Message);
			}
		}
	}

	internal virtual void FixReferences(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		if (!id.IsNull)
		{
			objectMap.TryGetValue(id, out var value);
			if (value != null && !(value is TObject))
			{
				throw new Exception($"Got an object of type {value.GetType().Name}, expected {typeof(TObject).Name}");
			}
			obj = (TObject)value;
		}
		else
		{
			obj = null;
		}
	}
}
