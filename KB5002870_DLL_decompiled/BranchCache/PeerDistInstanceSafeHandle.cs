using System.Runtime.ConstrainedExecution;
using Microsoft.Win32.SafeHandles;

namespace BranchCache;

internal class PeerDistInstanceSafeHandle : SafeHandleZeroOrMinusOneIsInvalid
{
	private PeerDistInstanceSafeHandle()
		: base(ownsHandle: true)
	{
	}

	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	protected override bool ReleaseHandle()
	{
		return PeerDist.Shutdown(this) != 0;
	}
}
