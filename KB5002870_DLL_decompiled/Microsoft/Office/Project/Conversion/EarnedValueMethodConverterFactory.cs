namespace Microsoft.Office.Project.Conversion;

public class EarnedValueMethodConverterFactory : ConverterFactory<EarnedValueMethodConverter, int>
{
	public override ConversionType ConvType => ConversionType.EVMETH;

	public override EarnedValueMethodConverter CreateConverter(TextConverter textConv, ResourceCache rc)
	{
		return new EarnedValueMethodConverter(textConv, rc);
	}
}
