namespace Microsoft.Office.Project.Conversion;

public class AccrualConverterFactory : ConverterFactory<AccrualConverter, int>
{
	public override ConversionType ConvType => ConversionType.Accrual;

	public override AccrualConverter CreateConverter(TextConverter textConv, ResourceCache rc)
	{
		return new AccrualConverter(textConv, rc);
	}
}
