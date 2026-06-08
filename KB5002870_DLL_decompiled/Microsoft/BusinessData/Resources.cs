using System.Resources;
using System.Security.Permissions;
using Microsoft.SharePoint;

namespace Microsoft.BusinessData;

internal static class Resources
{
	private static object syncRoot;

	private static ResourceManager resourceManager;

	public static ResourceManager ResourceManager
	{
		[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
		get
		{
			if (resourceManager == null)
			{
				lock (syncRoot)
				{
					resourceManager = CoreResource._BusinessDataRM;
				}
			}
			return resourceManager;
		}
	}

	static Resources()
	{
		syncRoot = new object();
	}
}
