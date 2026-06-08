using System;
using System.Reflection;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.DotNetAssembly
{
	// Token: 0x020037A1 RID: 14241
	internal class DependentAssemblyResolver
	{
		// Token: 0x06020FB1 RID: 135089 RVA: 0x00B6D914 File Offset: 0x00B6BB14
		public DependentAssemblyResolver(ILobSystem lobSystem)
		{
			if (lobSystem == null)
			{
				throw new ArgumentException("lobSystem");
			}
			this.lobSystem = lobSystem;
		}

		// Token: 0x06020FB2 RID: 135090 RVA: 0x00B6D93C File Offset: 0x00B6BB3C
		public void Initialize()
		{
			lock (this.syncRoot)
			{
				if (this.initCalls++ == 0)
				{
					ULS.SendTraceTag(963997817U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Adding Assembly resolve event on AppDomain.CurrentDomain.");
					AppDomain.CurrentDomain.AssemblyResolve += this.CurrentDomain_AssemblyResolve;
				}
			}
		}

		// Token: 0x06020FB3 RID: 135091 RVA: 0x00B6D9B8 File Offset: 0x00B6BBB8
		public void Release()
		{
			lock (this.syncRoot)
			{
				if (--this.initCalls == 0)
				{
					ULS.SendTraceTag(963997818U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Releasing Assembly resolve event on AppDomain.CurrentDomain.");
					AppDomain.CurrentDomain.AssemblyResolve -= this.CurrentDomain_AssemblyResolve;
				}
			}
		}

		// Token: 0x06020FB4 RID: 135092 RVA: 0x00B6DA34 File Offset: 0x00B6BC34
		private Assembly CurrentDomain_AssemblyResolve(object sender, ResolveEventArgs args)
		{
			Assembly assembly = null;
			ULS.SendTraceTag(963998000U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "CLR Requesting to resolve assembly : {0}.", new object[] { args.Name });
			CompositeAssembly compositeAssembly = ProxyAssemblyCache.Value.GetCompositeAssembly(this.lobSystem);
			if (compositeAssembly != null && compositeAssembly.ContainsDependentAssembly(args.Name))
			{
				ULS.SendTraceTag(963998001U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Assembly resolved.");
				assembly = compositeAssembly.GetDependentAssembly(args.Name);
			}
			return assembly;
		}

		// Token: 0x0401ABDE RID: 109534
		private int initCalls;

		// Token: 0x0401ABDF RID: 109535
		private object syncRoot = new object();

		// Token: 0x0401ABE0 RID: 109536
		private ILobSystem lobSystem;
	}
}
