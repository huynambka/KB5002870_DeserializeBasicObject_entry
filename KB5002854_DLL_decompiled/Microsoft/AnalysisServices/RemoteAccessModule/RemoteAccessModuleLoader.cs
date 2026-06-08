using System;
using System.IO;
using System.Reflection;
using System.Threading;

namespace Microsoft.AnalysisServices.RemoteAccessModule;

internal static class RemoteAccessModuleLoader
{
	private const string remoteAssemblyFileName = "Microsoft.AnalysisServices.Ram.dll";

	private const string remoteAccessServiceEntryPointClassName = "Microsoft.AnalysisServices.RemoteAccessModule.RemoteAccessServiceEntryPoint";

	private static object remoteAccessModuleInstance;

	public static bool TryLoad()
	{
		if (remoteAccessModuleInstance != null)
		{
			return true;
		}
		string dllFolder = Path.GetDirectoryName(Assembly.GetCallingAssembly().Location);
		try
		{
			if (!File.Exists(Path.Combine(dllFolder, "Microsoft.AnalysisServices.Ram.dll")))
			{
				return false;
			}
			ThreadPool.QueueUserWorkItem(delegate
			{
				remoteAccessModuleInstance = AppDomain.CurrentDomain.CreateInstanceFrom(Path.Combine(dllFolder, "Microsoft.AnalysisServices.Ram.dll"), "Microsoft.AnalysisServices.RemoteAccessModule.RemoteAccessServiceEntryPoint");
			});
		}
		catch (Exception)
		{
		}
		return true;
	}
}
