using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

internal abstract class TypedObjectLink<TOwner, TObject> : ObjectLinkBase<TOwner, TObject> where TOwner : MetadataObject where TObject : MetadataObject
{
	internal new TObject Object => (TObject)base.Object;

	internal TypedObjectLink(TOwner owner, string attrID, int iAttrID)
		: base(owner, attrID, iAttrID)
	{
	}

	internal void AddToXml(XElement row, ScriptGenerationMode mode = ScriptGenerationMode.Regular)
	{
		ObjectId value = base.ObjectID;
		if (value.IsNull && Object is Model)
		{
			value = ObjectId.Model;
		}
		if (Object == null)
		{
			DDLUtil.AddProperty(row, base.IDAttribute, PropertyHelper.ConvertIDToXml(ObjectId.Null));
		}
		else if (!value.IsNull && mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade)
		{
			DDLUtil.AddProperty(row, base.IDAttribute, PropertyHelper.ConvertIDToXml(value));
		}
		else
		{
			DDLUtil.AddObjectPath(row, Object, base.IDAttribute + ".");
		}
	}
}
