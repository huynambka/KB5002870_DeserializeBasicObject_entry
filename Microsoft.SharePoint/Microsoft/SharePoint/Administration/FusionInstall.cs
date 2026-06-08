using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008B9 RID: 2233
	internal class FusionInstall
	{
		// Token: 0x06005C4C RID: 23628 RVA: 0x002C22A8 File Offset: 0x002C04A8
		internal static int AddAssemblyToCache(bool force, string assembly)
		{
			IAssemblyCache assemblyCache = null;
			int num = FusionInstall.CreateAssemblyCache(out assemblyCache, 0U);
			if (num != 0)
			{
				return num;
			}
			return assemblyCache.InstallAssembly(force ? 1U : 0U, assembly, (IntPtr)0);
		}

		// Token: 0x06005C4D RID: 23629 RVA: 0x002C22D9 File Offset: 0x002C04D9
		internal static int AddAssemblyToCache(string assembly)
		{
			return FusionInstall.AddAssemblyToCache(false, assembly);
		}

		// Token: 0x06005C4E RID: 23630 RVA: 0x002C22E4 File Offset: 0x002C04E4
		internal static int RemoveAssemblyFromCache(string assembly)
		{
			IAssemblyCache assemblyCache = null;
			int num = FusionInstall.CreateAssemblyCache(out assemblyCache, 0U);
			if (num != 0)
			{
				return num;
			}
			uint num2;
			return assemblyCache.UninstallAssembly(0U, assembly, (IntPtr)0, out num2);
		}

		// Token: 0x06005C4F RID: 23631
		[DllImport("Fusion.dll", CharSet = CharSet.Auto)]
		internal static extern int CreateAssemblyCache(out IAssemblyCache ppAsmCache, uint dwReserved);

		// Token: 0x040037A5 RID: 14245
		public const int InstallSuccess = 0;

		// Token: 0x040037A6 RID: 14246
		public const int InstallAssemblyNotFound = 1;
	}
}
