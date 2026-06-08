namespace Microsoft.AnalysisServices.Turtle;

internal class GenericObjectLink<TOwner, TObject> : TypedObjectLink<TOwner, TObject> where TOwner : MetadataObject where TObject : MetadataObject
{
	internal new TObject Object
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

	internal GenericObjectLink(TOwner owner, string attrID, int iAttrID)
		: base(owner, attrID, iAttrID)
	{
	}

	internal void Compare(GenericObjectLink<TOwner, TObject> other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
	{
		Compare((ObjectLinkBase<TOwner, TObject>)other, opts, thisObj, otherObj);
	}

	internal void CopyID(GenericObjectLink<TOwner, TObject> other)
	{
		CopyID((ObjectLinkBase<TOwner, TObject>)other);
	}
}
