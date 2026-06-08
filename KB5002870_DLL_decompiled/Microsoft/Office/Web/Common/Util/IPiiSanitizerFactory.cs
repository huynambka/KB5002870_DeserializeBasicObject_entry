namespace Microsoft.Office.Web.Common.Util;

public interface IPiiSanitizerFactory
{
	SanitizerDelegate GetPiiSanitizer(PiiSearcherType type);
}
