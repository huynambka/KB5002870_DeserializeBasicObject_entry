using System.Xml;

namespace Microsoft.OData;

internal static class ErrorUtils
{
	internal const string ODataErrorMessageDefaultLanguage = "en-US";

	internal static void GetErrorDetails(ODataError error, out string code, out string message)
	{
		code = error.ErrorCode ?? string.Empty;
		message = error.Message ?? string.Empty;
	}

	internal static void WriteXmlError(XmlWriter writer, ODataError error, bool includeDebugInformation, int maxInnerErrorDepth)
	{
		GetErrorDetails(error, out var code, out var message);
		ODataInnerError innerError = (includeDebugInformation ? error.InnerError : null);
		WriteXmlError(writer, code, message, innerError, maxInnerErrorDepth);
	}

	private static void WriteXmlError(XmlWriter writer, string code, string message, ODataInnerError innerError, int maxInnerErrorDepth)
	{
		writer.WriteStartElement("m", "error", "http://docs.oasis-open.org/odata/ns/metadata");
		writer.WriteElementString("m", "code", "http://docs.oasis-open.org/odata/ns/metadata", code);
		writer.WriteElementString("m", "message", "http://docs.oasis-open.org/odata/ns/metadata", message);
		if (innerError != null)
		{
			WriteXmlInnerError(writer, innerError, "innererror", 0, maxInnerErrorDepth);
		}
		writer.WriteEndElement();
	}

	private static void WriteXmlInnerError(XmlWriter writer, ODataInnerError innerError, string innerErrorElementName, int recursionDepth, int maxInnerErrorDepth)
	{
		recursionDepth++;
		if (recursionDepth > maxInnerErrorDepth)
		{
			throw new ODataException(Strings.ValidationUtils_RecursionDepthLimitReached(maxInnerErrorDepth));
		}
		writer.WriteStartElement("m", innerErrorElementName, "http://docs.oasis-open.org/odata/ns/metadata");
		string text = innerError.Message ?? string.Empty;
		writer.WriteStartElement("message", "http://docs.oasis-open.org/odata/ns/metadata");
		writer.WriteString(text);
		writer.WriteEndElement();
		string text2 = innerError.TypeName ?? string.Empty;
		writer.WriteStartElement("type", "http://docs.oasis-open.org/odata/ns/metadata");
		writer.WriteString(text2);
		writer.WriteEndElement();
		string text3 = innerError.StackTrace ?? string.Empty;
		writer.WriteStartElement("stacktrace", "http://docs.oasis-open.org/odata/ns/metadata");
		writer.WriteString(text3);
		writer.WriteEndElement();
		if (innerError.InnerError != null)
		{
			WriteXmlInnerError(writer, innerError.InnerError, "internalexception", recursionDepth, maxInnerErrorDepth);
		}
		writer.WriteEndElement();
	}
}
