using Microsoft.Office.OpenWebApplication;

namespace Microsoft.SharePoint.Utilities;

internal struct ExcludedActionExtOrProgIdPair
{
	public readonly WopiAction Action;

	public readonly string ExtOrProgId;

	public ExcludedActionExtOrProgIdPair(WopiAction action, string extOrProgId)
	{
		Action = action;
		ExtOrProgId = extOrProgId;
	}
}
