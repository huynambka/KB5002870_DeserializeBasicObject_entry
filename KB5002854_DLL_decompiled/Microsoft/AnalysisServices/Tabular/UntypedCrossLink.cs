namespace Microsoft.AnalysisServices.Tabular;

internal class UntypedCrossLink<TOwner> : CrossLink<TOwner, MetadataObject> where TOwner : MetadataObject
{
	public UntypedCrossLink(TOwner owner, string propertyName)
		: base(owner, propertyName)
	{
	}
}
