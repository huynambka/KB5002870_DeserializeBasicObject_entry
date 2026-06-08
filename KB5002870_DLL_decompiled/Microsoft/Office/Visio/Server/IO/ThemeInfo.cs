using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.IO;

internal class ThemeInfo
{
	internal EffectScheme FmtScheme { get; set; }

	internal EffectScheme FmtConnectorScheme { get; set; }

	internal ThemeScheme ThemeScheme { get; set; }
}
