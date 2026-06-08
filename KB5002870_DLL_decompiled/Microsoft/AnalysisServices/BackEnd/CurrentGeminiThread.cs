using System;

namespace Microsoft.AnalysisServices.BackEnd;

public static class CurrentGeminiThread
{
	[ThreadStatic]
	private static GeminiThreadType currentThreadType;

	public static GeminiThreadType Type
	{
		get
		{
			return currentThreadType;
		}
		set
		{
			if (currentThreadType == GeminiThreadType.Unknown)
			{
				currentThreadType = value;
			}
		}
	}

	public static void ResetThreadType()
	{
		currentThreadType = GeminiThreadType.Unknown;
	}
}
