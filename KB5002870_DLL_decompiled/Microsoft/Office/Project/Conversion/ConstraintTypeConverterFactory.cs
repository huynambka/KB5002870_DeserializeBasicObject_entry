namespace Microsoft.Office.Project.Conversion;

public class ConstraintTypeConverterFactory : ConverterFactory<ConstraintTypeConverter, int>
{
	public override ConversionType ConvType => ConversionType.ConstraintType;

	public override ConstraintTypeConverter CreateConverter(TextConverter textConv, ResourceCache rc)
	{
		return new ConstraintTypeConverter(textConv, rc);
	}
}
