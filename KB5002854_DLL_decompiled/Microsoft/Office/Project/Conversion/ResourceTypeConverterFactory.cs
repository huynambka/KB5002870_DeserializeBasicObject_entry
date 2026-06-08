namespace Microsoft.Office.Project.Conversion;

public class ResourceTypeConverterFactory : ConverterFactory<ResourceTypeConverter, int>
{
	public override ConversionType ConvType => ConversionType.ResourceType;

	public override ResourceTypeConverter CreateConverter(TextConverter textConv, ResourceCache rc)
	{
		return new ResourceTypeConverter(textConv, rc);
	}
}
