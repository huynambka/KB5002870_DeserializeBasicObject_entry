using System.Runtime.InteropServices;

namespace Microsoft.Office.Visio.Server.Model;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal class StyleMarshal : ObjectMarshalData
{
	private VisioObjAttrsMarshal attrs;

	private SheetMarshal sheetMarshal;

	internal StyleMarshal(Style style)
	{
		attrs = new VisioObjAttrsMarshal(style);
		SheetMarshaller sheetMarshaller = new SheetMarshaller();
		SheetMarshalHelper.ProcessEntry(style.ValueEntry, sheetMarshaller);
		sheetMarshal = sheetMarshaller.MarshalData();
	}

	protected override void DisposeObject()
	{
		if (sheetMarshal != null)
		{
			sheetMarshal.Dispose();
		}
	}
}
