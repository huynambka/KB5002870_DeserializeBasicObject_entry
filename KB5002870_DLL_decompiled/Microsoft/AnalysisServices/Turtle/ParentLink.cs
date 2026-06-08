namespace Microsoft.AnalysisServices.Turtle;

internal class ParentLink<TChild, TParent> : TypedObjectLink<TChild, TParent> where TChild : MetadataObject where TParent : MetadataObject
{
	internal new TParent Object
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

	internal ParentLink(TChild child, string attrID, int iAttrID)
		: base(child, attrID, iAttrID)
	{
	}

	internal void Compare(ParentLink<TChild, TParent> other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
	{
		Compare((ObjectLinkBase<TChild, TParent>)other, opts, thisObj, otherObj);
	}

	internal void CopyID(ParentLink<TChild, TParent> other)
	{
		CopyID((ObjectLinkBase<TChild, TParent>)other);
	}
}
