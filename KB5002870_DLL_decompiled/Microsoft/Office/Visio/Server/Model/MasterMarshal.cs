using System.Runtime.InteropServices;

namespace Microsoft.Office.Visio.Server.Model;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal class MasterMarshal : ObjectMarshalData
{
	private VisioObjMarshal baseObj;

	private int customPatternFlags;

	internal MasterMarshal(Master master)
	{
		baseObj = new VisioObjMarshal(master);
		customPatternFlags = master.CustomPatternFlags;
	}

	protected override void DisposeObject()
	{
		baseObj.Dispose();
	}
}
