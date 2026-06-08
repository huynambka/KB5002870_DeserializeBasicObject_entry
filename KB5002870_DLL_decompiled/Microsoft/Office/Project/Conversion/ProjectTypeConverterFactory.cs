namespace Microsoft.Office.Project.Conversion;

public class ProjectTypeConverterFactory : ConverterFactory<ProjectTypeConverter, int>
{
	public override ConversionType ConvType => ConversionType.ProjectType;

	public override ProjectTypeConverter CreateConverter(TextConverter textConv, ResourceCache rc)
	{
		return new ProjectTypeConverter(textConv, rc);
	}
}
