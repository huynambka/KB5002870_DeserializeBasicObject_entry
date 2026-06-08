using System.Collections.Generic;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.ObjectBuilder2;

public class RecoveryStack : IRecoveryStack
{
	private Stack<IRequiresRecovery> recoveries = new Stack<IRequiresRecovery>();

	private object lockObj = new object();

	public int Count
	{
		get
		{
			lock (lockObj)
			{
				return recoveries.Count;
			}
		}
	}

	public void Add(IRequiresRecovery recovery)
	{
		Guard.ArgumentNotNull(recovery, "recovery");
		lock (lockObj)
		{
			recoveries.Push(recovery);
		}
	}

	public void ExecuteRecovery()
	{
		while (recoveries.Count > 0)
		{
			recoveries.Pop().Recover();
		}
	}
}
