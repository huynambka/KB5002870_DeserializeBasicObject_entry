namespace Microsoft.Office.Project.Conversion;

public class CommittedDecisionResultConverterFactory : ConverterFactory<CommittedDecisionResultConverter, int>
{
	public override ConversionType ConvType => ConversionType.CommittedDecisionResult;

	public override CommittedDecisionResultConverter CreateConverter(TextConverter textConv, ResourceCache rc)
	{
		return new CommittedDecisionResultConverter(textConv, rc);
	}
}
