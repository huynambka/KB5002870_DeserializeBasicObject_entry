using System.Runtime.InteropServices;

namespace Microsoft.Office.Visio.Server.Model;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal class DocumentSettingsMarshal
{
	private int activePage;

	[MarshalAs(UnmanagedType.LPWStr)]
	private string hyperlinkBase;

	[MarshalAs(UnmanagedType.I1)]
	private bool protectShapes;

	public DocumentSettingsMarshal(DocumentSettings settings)
	{
		activePage = settings.ActivePage;
		hyperlinkBase = settings.HyperlinkBase;
		protectShapes = settings.ProtectShapes;
	}
}
