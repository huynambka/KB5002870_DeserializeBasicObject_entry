namespace Microsoft.SharePoint.Utilities;

internal static class SPRecursionGuard
{
	public enum ExecuteState
	{
		Success,
		RecursionDetected
	}

	public delegate void RecursionBlock();

	public static ExecuteState Execute(string key, RecursionBlock code)
	{
		if (SPThreadContext.Items.Contains(key))
		{
			return ExecuteState.RecursionDetected;
		}
		try
		{
			SPThreadContext.Items.Add(key, null);
			code();
		}
		finally
		{
			SPThreadContext.Items.Remove(key);
		}
		return ExecuteState.Success;
	}
}
