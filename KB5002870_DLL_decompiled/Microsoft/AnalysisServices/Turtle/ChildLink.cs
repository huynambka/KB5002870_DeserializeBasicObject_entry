using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Turtle;

internal class ChildLink<TParent, TChild> : TypedObjectLink<TParent, TChild> where TParent : MetadataObject where TChild : MetadataObject
{
	internal new TChild Object
	{
		get
		{
			return base.Object;
		}
		set
		{
			if (Object == value)
			{
				return;
			}
			if (value != null && value.Parent != null)
			{
				throw new InvalidOperationException("Object already has a parent");
			}
			TChild val = Object;
			SetObject(value);
			if (val != null)
			{
				if (val.ID != 0uL)
				{
					TParent val2 = base.Owner;
					val2.Database.AddDeletionRequest(val);
				}
				val.Parent = null;
				val.IsDeleted = true;
			}
			if (Object != null)
			{
				TChild val3 = Object;
				val3.Parent = base.Owner;
			}
		}
	}

	internal ChildLink(TParent parent, string attrID, int iAttrID)
		: base(parent, attrID, iAttrID)
	{
	}

	internal void Compare(ChildLink<TParent, TChild> other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
	{
		TChild val = Object;
		TChild val2 = other.Object;
		if (val == null && val2 != null)
		{
			throw new CompareSchemaException(thisObj, otherObj, "Got non-null {0} child object, expected null", typeof(TChild).Name);
		}
		if (val != null && val2 == null)
		{
			throw new CompareSchemaException(thisObj, otherObj, "Got null {0} child object, expected non-null", typeof(TChild).Name);
		}
		val?.Compare(val2, opts);
	}

	internal void Update(ChildLink<TParent, TChild> other, Dictionary<ObjectId, MetadataObject> objectMap)
	{
		if (other.Object == null)
		{
			SetObject(null, other.ObjectID);
		}
		else
		{
			if (Object == null)
			{
				goto IL_0073;
			}
			TChild val = Object;
			if (!val.ID.IsNull)
			{
				TChild val2 = Object;
				if (val2.ID != other.ObjectID)
				{
					goto IL_0073;
				}
			}
			TChild val3 = other.Object;
			SetID(val3.ID);
			TChild val4 = Object;
			val4.Update(other.Object, objectMap);
		}
		goto IL_00e3;
		IL_00e3:
		if (Object != null)
		{
			TChild val5 = Object;
			val5.Parent = base.Owner;
		}
		return;
		IL_0073:
		SetObject(other.Object);
		TChild val6 = other.Object;
		objectMap[val6.ID] = other.Object;
		goto IL_00e3;
	}

	internal void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		if (Object != null)
		{
			TChild val = Object;
			val.UpdateNew(objectMap);
			TChild val2 = Object;
			val2.Parent = base.Owner;
		}
	}

	internal void CopyID(ChildLink<TParent, TChild> other)
	{
		CopyID((ObjectLinkBase<TParent, TChild>)other);
	}
}
