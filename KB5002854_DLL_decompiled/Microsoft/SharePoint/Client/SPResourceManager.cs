using System.Reflection;
using System.Resources;

namespace Microsoft.SharePoint.Client;

public class SPResourceManager : ResourceManager
{
	public SPResourceManager(string baseName, Assembly assembly)
		: base(baseName, assembly)
	{
	}
}
