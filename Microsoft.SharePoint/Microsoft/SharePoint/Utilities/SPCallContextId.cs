using System;
using System.Runtime.Remoting.Messaging;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002015 RID: 8213
	[Serializable]
	internal class SPCallContextId : ILogicalThreadAffinative
	{
		// Token: 0x17006153 RID: 24915
		// (get) Token: 0x06014402 RID: 82946 RVA: 0x007D5081 File Offset: 0x007D3281
		// (set) Token: 0x06014403 RID: 82947 RVA: 0x007D5089 File Offset: 0x007D3289
		public Guid Value { get; set; }

		// Token: 0x06014404 RID: 82948 RVA: 0x007D5092 File Offset: 0x007D3292
		public SPCallContextId()
		{
			this.Value = Guid.NewGuid();
		}

		// Token: 0x17006154 RID: 24916
		// (get) Token: 0x06014405 RID: 82949 RVA: 0x007D50A8 File Offset: 0x007D32A8
		public static SPCallContextId Current
		{
			get
			{
				object data = CallContext.GetData("USERCODE_CALL_CONTEXT_ID_KEY");
				return data as SPCallContextId;
			}
		}

		// Token: 0x06014406 RID: 82950 RVA: 0x007D50C8 File Offset: 0x007D32C8
		public static SPCallContextId TryCreateAndOverwriteCurrent()
		{
			SPCallContextId spcallContextId = null;
			try
			{
				spcallContextId = new SPCallContextId();
				SPCallContextId.SetCurrent(spcallContextId);
				ULS.SendTraceTag(18720028U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Created new SPCallContextId: {0}", new object[] { spcallContextId.Value });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18720029U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Failed to create a new SPCallContextId. Exception will be ignored and operation will continue. Exception: {0}", new object[] { ex.ToString() });
			}
			return spcallContextId;
		}

		// Token: 0x06014407 RID: 82951 RVA: 0x007D514C File Offset: 0x007D334C
		public static void SetCurrent(SPCallContextId callContext)
		{
			CallContext.SetData("USERCODE_CALL_CONTEXT_ID_KEY", callContext);
		}

		// Token: 0x06014408 RID: 82952 RVA: 0x007D515C File Offset: 0x007D335C
		public override string ToString()
		{
			return this.Value.ToString();
		}
	}
}
