using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

internal class FusionInstall
{
	public const int InstallSuccess = 0;

	public const int InstallAssemblyNotFound = 1;

	internal static int AddAssemblyToCache(bool force, string assembly)
	{
		IAssemblyCache ppAsmCache = null;
		int num = CreateAssemblyCache(out ppAsmCache, 0u);
		if (num != 0)
		{
			return num;
		}
		return ppAsmCache.InstallAssembly(force ? 1u : 0u, assembly, (IntPtr)0);
	}

	internal static int AddAssemblyToCache(string assembly)
	{
		return AddAssemblyToCache(force: false, assembly);
	}

	internal static int RemoveAssemblyFromCache(string assembly)
	{
		IAssemblyCache ppAsmCache = null;
		int num = CreateAssemblyCache(out ppAsmCache, 0u);
		if (num != 0)
		{
			return num;
		}
		uint pulDisposition;
		return ppAsmCache.UninstallAssembly(0u, assembly, (IntPtr)0, out pulDisposition);
	}

	[DllImport("Fusion.dll", CharSet = CharSet.Auto)]
	internal static extern int CreateAssemblyCache(out IAssemblyCache ppAsmCache, uint dwReserved);
}
