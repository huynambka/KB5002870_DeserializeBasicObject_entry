namespace Microsoft.AnalysisServices.Tabular;

internal class UntypedParentLink<TOwner> : ParentLink<TOwner, MetadataObject> where TOwner : MetadataObject
{
	public UntypedParentLink(TOwner owner, string propertyName)
		: base(owner, propertyName)
	{
	}
}
