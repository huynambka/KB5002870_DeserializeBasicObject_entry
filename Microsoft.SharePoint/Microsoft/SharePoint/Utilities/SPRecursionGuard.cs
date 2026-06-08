using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020A9 RID: 8361
	internal static class SPRecursionGuard
	{
		// Token: 0x06014898 RID: 84120 RVA: 0x007F3E1C File Offset: 0x007F201C
		public static SPRecursionGuard.ExecuteState Execute(string key, SPRecursionGuard.RecursionBlock code)
		{
			if (SPThreadContext.Items.Contains(key))
			{
				return SPRecursionGuard.ExecuteState.RecursionDetected;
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
			return SPRecursionGuard.ExecuteState.Success;
		}

		// Token: 0x020020AA RID: 8362
		public enum ExecuteState
		{
			// Token: 0x0400D69D RID: 54941
			Success,
			// Token: 0x0400D69E RID: 54942
			RecursionDetected
		}

		// Token: 0x020020AB RID: 8363
		// (Invoke) Token: 0x0601489A RID: 84122
		public delegate void RecursionBlock();
	}
}
