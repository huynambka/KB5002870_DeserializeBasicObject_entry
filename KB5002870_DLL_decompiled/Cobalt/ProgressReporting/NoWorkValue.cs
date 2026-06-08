using System.Runtime.InteropServices;

namespace Cobalt.ProgressReporting;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct NoWorkValue : IWorkValue
{
	public uint GetAbsoluteValue()
	{
		return 0u;
	}

	public AbsoluteWorkValue GetAbsolute()
	{
		return new AbsoluteWorkValue(0u);
	}

	public PercentageWorkValue GetPercentage()
	{
		return new PercentageWorkValue(0);
	}
}
