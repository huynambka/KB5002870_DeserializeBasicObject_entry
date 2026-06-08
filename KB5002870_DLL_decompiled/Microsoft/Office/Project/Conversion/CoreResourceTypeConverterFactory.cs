namespace Microsoft.Office.Project.Conversion;

public class CoreResourceTypeConverterFactory : ConverterFactory<CoreResourceTypeConverter, int>
{
	public override ConversionType ConvType => ConversionType.CoreResourceType;

	public override CoreResourceTypeConverter CreateConverter(TextConverter textConv, ResourceCache rc)
	{
		return new CoreResourceTypeConverter(textConv, rc);
	}
}
