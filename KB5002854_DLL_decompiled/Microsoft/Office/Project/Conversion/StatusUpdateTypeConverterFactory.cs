namespace Microsoft.Office.Project.Conversion;

public class StatusUpdateTypeConverterFactory : ConverterFactory<StatusUpdateTypeConverter, int>
{
	public override ConversionType ConvType => ConversionType.StatusUpdateType;

	public override StatusUpdateTypeConverter CreateConverter(TextConverter textConv, ResourceCache rc)
	{
		return new StatusUpdateTypeConverter(textConv, rc);
	}
}
