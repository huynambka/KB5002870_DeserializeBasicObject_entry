using System;
using System.Reflection;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.DotNetAssembly;

internal class DependentAssemblyResolver
{
	private int initCalls;

	private object syncRoot = new object();

	private ILobSystem lobSystem;

	public DependentAssemblyResolver(ILobSystem lobSystem)
	{
		if (lobSystem == null)
		{
			throw new ArgumentException("lobSystem");
		}
		this.lobSystem = lobSystem;
	}

	public void Initialize()
	{
		lock (syncRoot)
		{
			if (initCalls++ == 0)
			{
				ULS.SendTraceTag(963997817u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Adding Assembly resolve event on AppDomain.CurrentDomain.");
				AppDomain.CurrentDomain.AssemblyResolve += CurrentDomain_AssemblyResolve;
			}
		}
	}

	public void Release()
	{
		lock (syncRoot)
		{
			if (--initCalls == 0)
			{
				ULS.SendTraceTag(963997818u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Releasing Assembly resolve event on AppDomain.CurrentDomain.");
				AppDomain.CurrentDomain.AssemblyResolve -= CurrentDomain_AssemblyResolve;
			}
		}
	}

	private Assembly CurrentDomain_AssemblyResolve(object sender, ResolveEventArgs args)
	{
		Assembly result = null;
		ULS.SendTraceTag(963998000u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "CLR Requesting to resolve assembly : {0}.", args.Name);
		CompositeAssembly compositeAssembly = ProxyAssemblyCache.Value.GetCompositeAssembly((ILobSystemStruct)(object)lobSystem);
		if (compositeAssembly != null && compositeAssembly.ContainsDependentAssembly(args.Name))
		{
			ULS.SendTraceTag(963998001u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Assembly resolved.");
			result = compositeAssembly.GetDependentAssembly(args.Name);
		}
		return result;
	}
}
