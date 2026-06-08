namespace Microsoft.AnalysisServices.Turtle;

internal class UntypedParentLink<TChild> : UntypedObjectLink<TChild> where TChild : MetadataObject
{
	internal new MetadataObject Object
	{
		get
		{
			return base.Object;
		}
		set
		{
			SetObject(value);
		}
	}

	internal UntypedParentLink(TChild child, string attrID, string attrType, int iAttrID, int iAttrType)
		: base(child, attrID, attrType, iAttrID, iAttrType)
	{
	}

	internal void Compare(UntypedParentLink<TChild> other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
	{
		Compare((ObjectLinkBase<TChild, MetadataObject>)other, opts, thisObj, otherObj);
	}

	internal void CopyID(UntypedParentLink<TChild> other)
	{
		CopyID((UntypedObjectLink<TChild>)other);
	}
}
