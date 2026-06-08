using System.Runtime.InteropServices;

namespace Microsoft.Office.Visio.Server.Model;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal class PageMarshal : ObjectMarshalData
{
	private VisioObjMarshal baseObj;

	private double viewScale;

	[MarshalAs(UnmanagedType.I1)]
	private bool isBackground;

	internal PageMarshal(Page page)
	{
		isBackground = page.IsBackground;
		viewScale = page.Settings.ViewScale;
		baseObj = new VisioObjMarshal(page);
	}

	protected override void DisposeObject()
	{
		baseObj.Dispose();
	}
}
