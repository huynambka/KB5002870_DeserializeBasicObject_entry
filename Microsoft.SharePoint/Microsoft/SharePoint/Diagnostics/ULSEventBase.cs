using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BDA RID: 11226
	internal class ULSEventBase
	{
		// Token: 0x0601B22C RID: 111148 RVA: 0x009567AB File Offset: 0x009549AB
		static ULSEventBase()
		{
			ULS.Initialize();
		}

		// Token: 0x0601B22D RID: 111149 RVA: 0x009567B2 File Offset: 0x009549B2
		protected void Send(params object[] data)
		{
			ULSEventBase.s_SendFunction(this, data);
		}

		// Token: 0x17008A45 RID: 35397
		// (get) Token: 0x0601B22E RID: 111150 RVA: 0x009567C0 File Offset: 0x009549C0
		public uint Id
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x0601B22F RID: 111151 RVA: 0x009567C8 File Offset: 0x009549C8
		public ULSEventBase(uint id)
		{
			this.m_id = id;
		}

		// Token: 0x04011E3E RID: 73278
		internal static ULS.SendStronglyTypedEventFunction s_SendFunction;

		// Token: 0x04011E3F RID: 73279
		private readonly uint m_id;
	}
}
