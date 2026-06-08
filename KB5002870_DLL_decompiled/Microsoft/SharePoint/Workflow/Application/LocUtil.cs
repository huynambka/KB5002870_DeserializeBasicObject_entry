using System.Globalization;
using System.Reflection;
using System.Resources;

namespace Microsoft.SharePoint.Workflow.Application;

internal class LocUtil
{
	private static ResourceManager m_resmgr = null;

	internal static string GetResourceString(SPWeb web, string resourceId)
	{
		if (m_resmgr == null)
		{
			AssemblyName name = Assembly.GetExecutingAssembly().GetName();
			AssemblyName assemblyName = new AssemblyName();
			assemblyName.Name = name.Name + ".intl";
			assemblyName.Version = name.Version;
			assemblyName.SetPublicKey(name.GetPublicKey());
			assemblyName.CultureInfo = CultureInfo.InvariantCulture;
			Assembly assembly = Assembly.Load(assemblyName);
			m_resmgr = new ResourceManager(assemblyName.Name, assembly);
		}
		return m_resmgr.GetString(resourceId, new CultureInfo((int)web.Language, useUserOverride: false));
	}
}
