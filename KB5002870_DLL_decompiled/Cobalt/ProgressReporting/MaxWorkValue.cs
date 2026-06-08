using System.Runtime.InteropServices;

namespace Cobalt.ProgressReporting;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct MaxWorkValue : IWorkValue
{
	public uint GetAbsoluteValue()
	{
		return uint.MaxValue;
	}

	public AbsoluteWorkValue GetAbsolute()
	{
		return new AbsoluteWorkValue(uint.MaxValue);
	}

	public PercentageWorkValue GetPercentage()
	{
		return new PercentageWorkValue(100);
	}
}
