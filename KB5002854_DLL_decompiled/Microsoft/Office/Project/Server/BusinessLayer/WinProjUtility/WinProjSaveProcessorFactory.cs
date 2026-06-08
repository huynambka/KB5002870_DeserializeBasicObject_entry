using System;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Win32;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class WinProjSaveProcessorFactory
{
	internal static bool UseQueue(WinProjTraceContext wpTraceContext)
	{
		bool flag = true;
		try
		{
			string name = "SOFTWARE\\Microsoft\\Office\\16.0\\MS Project\\Server\\ActiveCache";
			string name2 = "UseQueue";
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(name);
			if (registryKey != null)
			{
				object value = registryKey.GetValue(name2);
				if (value != null && registryKey.GetValueKind(name2) == RegistryValueKind.DWord)
				{
					flag = 0 != (int)value;
				}
			}
		}
		catch (Exception ex)
		{
			if (wpTraceContext.ShouldTraceHigh)
			{
				wpTraceContext.Context.Error.SendTraceTag(959800185u, wpTraceContext.TraceCategory, ULSTraceLevel.High, wpTraceContext.GetTraceMessage(ex.GetStringForULS()));
			}
		}
		if (wpTraceContext.ShouldTraceVerbose)
		{
			wpTraceContext.Context.Error.SendTraceTag(959800186u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("useQueue = " + flag));
		}
		return flag;
	}

	internal static IWinProjSaveProcessor GetSaveProcessor(WinProjTraceContext wpTraceContext)
	{
		return new WinProjSynchronousSaveProcessor(wpTraceContext);
	}
}
