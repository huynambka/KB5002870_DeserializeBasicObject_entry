namespace Microsoft.Office.InfoPath.Server.Converter;

internal interface IConverterLogProvider
{
	ConverterLog Log { get; }

	ConverterLogLocation LogLocation { get; }
}
