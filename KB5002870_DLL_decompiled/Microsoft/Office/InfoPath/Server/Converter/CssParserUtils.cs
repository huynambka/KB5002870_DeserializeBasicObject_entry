using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class CssParserUtils
{
	private CssParserUtils()
	{
	}

	internal static bool TryParse(CssScanner scanner, ICssComponent component)
	{
		CssScanner.CssScannerCheckpoint checkPoint = scanner.Backup();
		bool flag = false;
		try
		{
			component.Parse(scanner);
		}
		catch (CssException)
		{
			ULS.SendTraceTag(1831887475u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Invalid or unsupported css expression found during conversion");
			flag = true;
		}
		if (component.Initialized && !flag)
		{
			return true;
		}
		scanner.Restore(checkPoint);
		return false;
	}
}
