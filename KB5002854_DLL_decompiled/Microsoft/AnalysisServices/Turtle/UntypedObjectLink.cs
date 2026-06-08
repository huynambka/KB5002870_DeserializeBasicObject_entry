using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

internal abstract class UntypedObjectLink<TOwner> : ObjectLinkBase<TOwner, MetadataObject> where TOwner : MetadataObject
{
	private ObjectType type;

	private string attrType;

	private int iAttrType;

	internal ObjectType ObjectType => type;

	internal UntypedObjectLink(TOwner owner, string attrID, string attrType, int iAttrID, int iAttrType)
		: base(owner, attrID, iAttrID)
	{
		this.attrType = attrType;
		this.iAttrType = iAttrType;
	}

	internal override void Load(DataRow row, int[] columnMapping)
	{
		base.Load(row, columnMapping);
		int num = columnMapping[iAttrType];
		if (num != -1)
		{
			object obj = row[num];
			if (!(obj is DBNull))
			{
				type = PropertyHelper.ConvertDataToTypeID(obj);
			}
		}
		if (base.ObjectID.IsNull != (ObjectType == ObjectType.Null))
		{
			Util.Oops("Got ID but not type or vice versa");
		}
	}

	internal override bool ApplyImpact(DataRow row, int[] columnMapping)
	{
		bool result = base.ApplyImpact(row, columnMapping);
		int num = columnMapping[iAttrType];
		if (num != -1)
		{
			object obj = row[num];
			ObjectType objectType = ((!(obj is DBNull)) ? PropertyHelper.ConvertDataToTypeID(obj) : ObjectType.Null);
			if (objectType != type)
			{
				type = objectType;
				result = true;
			}
		}
		return result;
	}

	internal override void FixReferences(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		base.FixReferences(objectMap);
		if (base.Object != null && base.Object.ObjectType != ObjectType)
		{
			throw new Exception($"Got an object of type {base.Object.ObjectType}, expected {ObjectType}");
		}
	}

	protected void CopyID(UntypedObjectLink<TOwner> other)
	{
		CopyID((ObjectLinkBase<TOwner, MetadataObject>)other);
		type = other.type;
	}

	protected new void SetObject(MetadataObject value)
	{
		base.SetObject(value);
		type = value?.ObjectType ?? ObjectType.Null;
	}

	protected new void SetObject(MetadataObject value, ObjectId id)
	{
		throw new OopsException("This method must not be called, type must be provided as well");
	}

	internal void AddToXml(XElement row, ScriptGenerationMode mode = ScriptGenerationMode.Regular)
	{
		ObjectId value = base.ObjectID;
		if (value.IsNull && base.Object is Model)
		{
			value = ObjectId.Model;
		}
		if (base.Object == null)
		{
			DDLUtil.AddProperty(row, base.IDAttribute, PropertyHelper.ConvertIDToXml(ObjectId.Null));
			DDLUtil.AddProperty(row, attrType, PropertyHelper.ConvertTypeIDToXml(ObjectType.Null));
		}
		else if (mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade && !value.IsNull)
		{
			DDLUtil.AddProperty(row, base.IDAttribute, PropertyHelper.ConvertIDToXml(value));
			DDLUtil.AddProperty(row, attrType, PropertyHelper.ConvertTypeIDToXml(type));
		}
		else
		{
			DDLUtil.AddObjectPath(row, base.Object, base.IDAttribute + ".");
			DDLUtil.AddProperty(row, attrType, PropertyHelper.ConvertTypeIDToXml(type));
		}
	}
}
