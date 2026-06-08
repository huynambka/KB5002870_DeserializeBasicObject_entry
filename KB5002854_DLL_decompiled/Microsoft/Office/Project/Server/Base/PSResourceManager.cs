using System;
using System.Globalization;
using System.Reflection;
using System.Resources;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.Base;

internal static class PSResourceManager
{
	private static Lazy<ResourceManager> m_PsiRM = new Lazy<ResourceManager>(() => InitializeResourceManager("Microsoft.Office.Project.Shared.Intl", "Microsoft.Office.Project.PSIResources"));

	private static Lazy<ResourceManager> m_AdministrationRM = new Lazy<ResourceManager>(() => InitializeResourceManager("Microsoft.Office.Project.Server.Administration.Intl", "Microsoft.Office.Project.Server.Administration"));

	public static ResourceManager PSI => m_PsiRM.Value;

	public static ResourceManager Administration => m_AdministrationRM.Value;

	private static ResourceManager InitializeResourceManager(string resourceAssemblyFileName, string resourceRootName)
	{
		AssemblyName name = Assembly.GetExecutingAssembly().GetName();
		AssemblyName assemblyName = new AssemblyName();
		assemblyName.Name = resourceAssemblyFileName;
		assemblyName.Version = name.Version;
		assemblyName.CultureInfo = CultureInfo.InvariantCulture;
		AssemblyName assemblyName2 = assemblyName;
		assemblyName2.SetPublicKey(name.GetPublicKey());
		ResourceManager result = new ResourceManager(resourceRootName, Assembly.Load(assemblyName2));
		ULS.SendTraceTag(947545209u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "Resource {0}.resources loaded from assembly {1}.", resourceRootName, assemblyName2);
		return result;
	}
}
