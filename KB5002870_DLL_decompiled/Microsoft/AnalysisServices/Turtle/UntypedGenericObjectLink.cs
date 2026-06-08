namespace Microsoft.AnalysisServices.Turtle;

internal class UntypedGenericObjectLink<TOwner> : UntypedObjectLink<TOwner> where TOwner : MetadataObject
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

	internal UntypedGenericObjectLink(TOwner owner, string attrID, string attrType, int iAttrID, int iAttrType)
		: base(owner, attrID, attrType, iAttrID, iAttrType)
	{
	}

	internal void Compare(UntypedGenericObjectLink<TOwner> other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
	{
		Compare((ObjectLinkBase<TOwner, MetadataObject>)other, opts, thisObj, otherObj);
	}

	internal void CopyID(UntypedGenericObjectLink<TOwner> other)
	{
		CopyID((UntypedObjectLink<TOwner>)other);
	}
}
