namespace Microsoft.Office.Project.Conversion;

public class BookingTypeConverterFactory : ConverterFactory<BookingTypeConverter, int>
{
	public override ConversionType ConvType => ConversionType.BookingType;

	public override BookingTypeConverter CreateConverter(TextConverter textConv, ResourceCache rc)
	{
		return new BookingTypeConverter(textConv, rc);
	}
}
