using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002016 RID: 8214
	internal static class SPCallContextIdClone
	{
		// Token: 0x06014409 RID: 82953 RVA: 0x007D5180 File Offset: 0x007D3380
		internal static void Clone(SPCallContextId context, string fullyQualifiedClassName, string methodName)
		{
			try
			{
				if (context == null || Guid.Empty.Equals(context.Value))
				{
					ULS.SendTraceTag(7115161U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Not cloning the user code context because it is null or its value is null. Class: {0} Method: {1} Stack: {2}", new object[]
					{
						fullyQualifiedClassName,
						methodName,
						Environment.StackTrace
					});
				}
				else
				{
					if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose))
					{
						ULS.SendTraceTag(7115162U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Creating a clone of the user code context whose value is {0}.", new object[] { context.Value });
					}
					SPCallContextIdClone.s_id = context.Value;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7115163U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Failed to clone the User code context. Exception will be ignored. Exception: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0601440A RID: 82954 RVA: 0x007D525C File Offset: 0x007D345C
		internal static void Clear()
		{
			SPCallContextIdClone.s_id = Guid.Empty;
		}

		// Token: 0x17006155 RID: 24917
		// (get) Token: 0x0601440B RID: 82955 RVA: 0x007D5268 File Offset: 0x007D3468
		internal static Guid Value
		{
			get
			{
				return SPCallContextIdClone.s_id;
			}
		}

		// Token: 0x0400D405 RID: 54277
		[ThreadStatic]
		private static Guid s_id;
	}
}
