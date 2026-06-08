using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C6F RID: 11375
	internal sealed class ULSEvent_iiii : ULSEvent
	{
		// Token: 0x0601BA52 RID: 113234 RVA: 0x0096BC47 File Offset: 0x00969E47
		public ULSEvent_iiii(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA53 RID: 113235 RVA: 0x0096BC50 File Offset: 0x00969E50
		public void Send(int int0, int int1, int int2, int int3)
		{
			base.Send(new object[] { int0, int1, int2, int3 });
		}
	}
}
