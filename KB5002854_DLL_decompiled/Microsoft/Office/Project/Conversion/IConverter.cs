namespace Microsoft.Office.Project.Conversion;

public interface IConverter
{
	object Parse(string s);

	TextConversionStatus TryParseReturnStatus(string s, out object createdObject);

	string Format(object o, int formatType);
}
