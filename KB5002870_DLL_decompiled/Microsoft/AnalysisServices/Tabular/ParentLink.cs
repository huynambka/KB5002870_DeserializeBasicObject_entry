namespace Microsoft.AnalysisServices.Tabular;

internal class ParentLink<TOwner, TObject> : ObjectLinkBase<TOwner, TObject> where TOwner : MetadataObject where TObject : MetadataObject
{
	public override LinkType LinkType => LinkType.ParentLink;

	public ParentLink(TOwner owner, string propertyName)
		: base(owner, propertyName)
	{
	}

	public override void CopyFrom(ObjectLinkBase<TOwner, TObject> other, CopyContext context)
	{
		if ((context.Flags & CopyFlags.CloningBody) == CopyFlags.CloningBody)
		{
			base.CopyFrom(other, context);
		}
		else if ((context.Flags & CopyFlags.ShallowCopy) == CopyFlags.ShallowCopy)
		{
			base.CopyFrom(other, context);
		}
	}

	public override bool IsEqualTo(ObjectLinkBase<TOwner, TObject> other, CopyContext context)
	{
		return false;
	}
}
