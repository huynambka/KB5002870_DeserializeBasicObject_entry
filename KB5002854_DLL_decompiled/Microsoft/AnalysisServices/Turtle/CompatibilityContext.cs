using System;

namespace Microsoft.AnalysisServices.Turtle;

public abstract class CompatibilityContext
{
	[ThreadStatic]
	private static CompatibilityContext current;

	public static CompatibilityContext Current
	{
		get
		{
			return current;
		}
		set
		{
			current = value;
		}
	}

	public abstract CompatibilitySKU TargetSKU { get; }

	internal static CompatibilitySKU GetTargetSKU()
	{
		if (current == null)
		{
			return CompatibilitySKU.None;
		}
		return current.TargetSKU;
	}
}
