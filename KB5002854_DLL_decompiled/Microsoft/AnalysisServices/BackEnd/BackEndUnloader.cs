using System;

namespace Microsoft.AnalysisServices.BackEnd;

public static class BackEndUnloader
{
	internal static EventHandler Unloading;

	public static void Unload()
	{
		if (Unloading != null)
		{
			Unloading(typeof(BackEndUnloader), EventArgs.Empty);
		}
	}
}
