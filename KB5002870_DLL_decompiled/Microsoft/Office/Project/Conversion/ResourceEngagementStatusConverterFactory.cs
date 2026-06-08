namespace Microsoft.Office.Project.Conversion;

public class ResourceEngagementStatusConverterFactory : ConverterFactory<EngagementStatusConverter, int>
{
	public override ConversionType ConvType => ConversionType.EngagementStatus;

	public override EngagementStatusConverter CreateConverter(TextConverter textConv, ResourceCache rc)
	{
		return new EngagementStatusConverter(textConv, rc);
	}
}
