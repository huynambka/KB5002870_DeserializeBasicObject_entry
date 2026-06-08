using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F43 RID: 12099
	internal class ErrorInfo
	{
		// Token: 0x0601D58F RID: 120207 RVA: 0x00A0E0D3 File Offset: 0x00A0C2D3
		internal ErrorInfo()
		{
			this.errType = SqlParserErrorType.NoError;
		}

		// Token: 0x17009774 RID: 38772
		// (get) Token: 0x0601D590 RID: 120208 RVA: 0x00A0E0E2 File Offset: 0x00A0C2E2
		// (set) Token: 0x0601D591 RID: 120209 RVA: 0x00A0E0EA File Offset: 0x00A0C2EA
		internal SqlParserErrorType ErrorType
		{
			get
			{
				return this.errType;
			}
			set
			{
				this.errType = value;
			}
		}

		// Token: 0x040189D1 RID: 100817
		private SqlParserErrorType errType;
	}
}
