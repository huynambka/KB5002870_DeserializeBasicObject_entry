namespace Microsoft.Office.Project.Conversion;

public class LinkConverterFactory : ConverterFactory<LinkConverter, ITaskLink>
{
	public override ConversionType ConvType => ConversionType.Link;

	public override LinkConverter CreateConverter(TextConverter textConv, ResourceCache rc)
	{
		return new LinkConverter(textConv, rc);
	}
}
