namespace Microsoft.Office.Server.PowerPoint.Conversion;

public enum ConversionError
{
	None,
	DocumentDownloadFailed,
	DocumentTypeDisabled,
	DocumentOpenFailed,
	DocumentConvertFailed,
	ServiceUnavailable,
	ServiceBusy,
	ServiceFailed
}
