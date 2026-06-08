namespace Microsoft.Office.Project.Conversion;

public class ContourTypeConverterFactory : ConverterFactory<ContourTypeConverter, int>
{
	public override ConversionType ConvType => ConversionType.ContourType;

	public override ContourTypeConverter CreateConverter(TextConverter textConv, ResourceCache rc)
	{
		return new ContourTypeConverter(textConv, rc);
	}
}
