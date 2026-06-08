using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C76 RID: 11382
	internal sealed class ULSEvent_Gsssssi : ULSEvent
	{
		// Token: 0x0601BA60 RID: 113248 RVA: 0x0096BEAE File Offset: 0x0096A0AE
		public ULSEvent_Gsssssi(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA61 RID: 113249 RVA: 0x0096BEB8 File Offset: 0x0096A0B8
		public void Send(Guid Guid0, string string1, string string2, string string3, string string4, string string5, int int6)
		{
			base.Send(new object[] { Guid0, string1, string2, string3, string4, string5, int6 });
		}
	}
}
