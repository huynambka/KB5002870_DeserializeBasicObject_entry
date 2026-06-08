using System;
using System.Runtime.Serialization;
using System.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002013 RID: 8211
	[Serializable]
	internal class SPBITSMissingRangeException : SPException
	{
		// Token: 0x17006152 RID: 24914
		// (get) Token: 0x060143FA RID: 82938 RVA: 0x007D5031 File Offset: 0x007D3231
		// (set) Token: 0x060143FB RID: 82939 RVA: 0x007D5039 File Offset: 0x007D3239
		public long LastValidByte { get; private set; }

		// Token: 0x060143FC RID: 82940 RVA: 0x007D5042 File Offset: 0x007D3242
		public SPBITSMissingRangeException(long lastValidByte)
		{
			this.LastValidByte = lastValidByte;
		}

		// Token: 0x060143FD RID: 82941 RVA: 0x007D5051 File Offset: 0x007D3251
		protected SPBITSMissingRangeException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}

		// Token: 0x060143FE RID: 82942 RVA: 0x007D505B File Offset: 0x007D325B
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo si, StreamingContext context)
		{
			base.GetObjectData(si, context);
		}
	}
}
