using System.Runtime.InteropServices;

namespace Microsoft.Office.Visio.Server.Model;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal class VisioObjAttrsMarshal
{
	[MarshalAs(UnmanagedType.I4)]
	private int id;

	[MarshalAs(UnmanagedType.LPWStr)]
	private string name;

	[MarshalAs(UnmanagedType.LPWStr)]
	private string displayName;

	[MarshalAs(UnmanagedType.I4)]
	private int lineStyleId;

	[MarshalAs(UnmanagedType.I4)]
	private int fillStyleId;

	[MarshalAs(UnmanagedType.I4)]
	private int textStyleId;

	internal VisioObjAttrsMarshal(VObject obj)
	{
		checked
		{
			id = (int)obj.ID;
			name = obj.Name;
			displayName = obj.DisplayName;
			lineStyleId = (int)((obj.LineStyle != null) ? obj.LineStyle.ID : 0);
			fillStyleId = (int)((obj.FillStyle != null) ? obj.FillStyle.ID : 0);
			textStyleId = (int)((obj.TextStyle != null) ? obj.TextStyle.ID : 0);
		}
	}
}
