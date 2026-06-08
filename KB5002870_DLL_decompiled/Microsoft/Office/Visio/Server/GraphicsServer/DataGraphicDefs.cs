using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class DataGraphicDefs
{
	private List<DataGraphicDef> definitions;

	internal List<DataGraphicDef> Definitions => definitions;

	internal DataGraphicDefs()
	{
		definitions = new List<DataGraphicDef>();
	}

	internal bool IsEmpty()
	{
		return definitions.Count == 0;
	}
}
