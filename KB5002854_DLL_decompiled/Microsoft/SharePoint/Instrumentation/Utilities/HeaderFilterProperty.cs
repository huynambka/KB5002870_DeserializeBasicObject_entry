namespace Microsoft.SharePoint.Instrumentation.Utilities;

internal class HeaderFilterProperty
{
	internal bool IsPii { get; set; }

	internal HeaderLoggingLevel LoggingLevel { get; set; }

	internal HeaderFilterProperty(bool isPii, HeaderLoggingLevel loggingLevel)
	{
		IsPii = isPii;
		LoggingLevel = loggingLevel;
	}
}
