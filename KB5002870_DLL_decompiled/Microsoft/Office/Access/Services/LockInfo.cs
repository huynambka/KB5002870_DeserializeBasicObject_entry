using System.Threading;

namespace Microsoft.Office.Access.Services;

internal class LockInfo : ILockInfo
{
	private static int s_id;

	private int m_id;

	public int Id => m_id;

	internal LockInfo()
	{
		m_id = GetNextId();
	}

	internal static int GetNextId()
	{
		return Interlocked.Increment(ref s_id);
	}
}
