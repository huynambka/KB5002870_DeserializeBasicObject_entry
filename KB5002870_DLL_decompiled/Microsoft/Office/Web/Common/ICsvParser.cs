namespace Microsoft.Office.Web.Common;

public interface ICsvParser
{
	CsvRowEntry ReadNext();
}
