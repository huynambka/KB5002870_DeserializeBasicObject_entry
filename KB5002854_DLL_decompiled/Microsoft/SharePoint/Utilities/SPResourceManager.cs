using System.Reflection;
using System.Resources;

namespace Microsoft.SharePoint.Utilities;

public class SPResourceManager : ResourceManager
{
	public SPResourceManager(string baseName, Assembly assembly)
		: base(baseName, assembly)
	{
	}
}
