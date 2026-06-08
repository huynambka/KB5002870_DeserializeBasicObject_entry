using System;

namespace Microsoft.Office.Server.Search.Administration.TopologyExport;

[Flags]
public enum TopologySettingsXmlOptions
{
	None = 0,
	WriteComponentIds = 1,
	WriteForTopolgyUI = 2
}
