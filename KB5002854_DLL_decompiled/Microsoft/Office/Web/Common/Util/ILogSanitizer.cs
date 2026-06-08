namespace Microsoft.Office.Web.Common.Util;

public interface ILogSanitizer
{
	bool SanitizeLogStatement(uint tag, ref string message);
}
