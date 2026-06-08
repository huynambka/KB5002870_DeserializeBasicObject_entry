using System;

namespace Microsoft.SharePoint.SoapServer
{
	// Token: 0x02001F04 RID: 7940
	internal class ErrorCodeAndString
	{
		// Token: 0x06013AD1 RID: 80593 RVA: 0x007A0B14 File Offset: 0x0079ED14
		internal ErrorCodeAndString(int errorCode, string errorString)
		{
			this.m_ErrorCode = errorCode;
			this.m_errorString = errorString;
		}

		// Token: 0x17005F27 RID: 24359
		// (get) Token: 0x06013AD2 RID: 80594 RVA: 0x007A0B2A File Offset: 0x0079ED2A
		public string ErrorString
		{
			get
			{
				return this.m_errorString;
			}
		}

		// Token: 0x17005F28 RID: 24360
		// (get) Token: 0x06013AD3 RID: 80595 RVA: 0x007A0B32 File Offset: 0x0079ED32
		public int ErrorCode
		{
			get
			{
				return this.m_ErrorCode;
			}
		}

		// Token: 0x0400CDB7 RID: 52663
		private int m_ErrorCode;

		// Token: 0x0400CDB8 RID: 52664
		private string m_errorString;
	}
}
