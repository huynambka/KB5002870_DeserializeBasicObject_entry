using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.IO;

internal struct ExtensionSectionInfo
{
	internal MetaType MetaType { get; set; }

	internal bool NamedSection { get; set; }

	internal bool IsBuiltIn { get; set; }

	internal bool IsGeometrySection
	{
		get
		{
			if (MetaType.SystemType != null)
			{
				return MetaType.SystemType == typeof(Geometry);
			}
			return false;
		}
	}
}
