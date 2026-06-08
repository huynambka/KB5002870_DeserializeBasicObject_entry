using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029CD RID: 10701
	internal sealed class OledbError : SqlDenaliExtendedEvent
	{
		// Token: 0x1700800E RID: 32782
		// (get) Token: 0x06019BBC RID: 105404 RVA: 0x0093BDFF File Offset: 0x00939FFF
		// (set) Token: 0x06019BBD RID: 105405 RVA: 0x0093BE07 File Offset: 0x0093A007
		public int Hresult { get; set; }

		// Token: 0x1700800F RID: 32783
		// (get) Token: 0x06019BBE RID: 105406 RVA: 0x0093BE10 File Offset: 0x0093A010
		// (set) Token: 0x06019BBF RID: 105407 RVA: 0x0093BE18 File Offset: 0x0093A018
		public string Message { get; set; }

		// Token: 0x17008010 RID: 32784
		// (get) Token: 0x06019BC0 RID: 105408 RVA: 0x0093BE21 File Offset: 0x0093A021
		// (set) Token: 0x06019BC1 RID: 105409 RVA: 0x0093BE29 File Offset: 0x0093A029
		public string LinkedServerName { get; set; }

		// Token: 0x17008011 RID: 32785
		// (get) Token: 0x06019BC2 RID: 105410 RVA: 0x0093BE32 File Offset: 0x0093A032
		// (set) Token: 0x06019BC3 RID: 105411 RVA: 0x0093BE3A File Offset: 0x0093A03A
		public string ProviderName { get; set; }

		// Token: 0x17008012 RID: 32786
		// (get) Token: 0x06019BC4 RID: 105412 RVA: 0x0093BE43 File Offset: 0x0093A043
		// (set) Token: 0x06019BC5 RID: 105413 RVA: 0x0093BE4B File Offset: 0x0093A04B
		public string MethodName { get; set; }

		// Token: 0x17008013 RID: 32787
		// (get) Token: 0x06019BC6 RID: 105414 RVA: 0x0093BE54 File Offset: 0x0093A054
		// (set) Token: 0x06019BC7 RID: 105415 RVA: 0x0093BE5C File Offset: 0x0093A05C
		public string Parameters { get; set; }

		// Token: 0x17008014 RID: 32788
		// (get) Token: 0x06019BC8 RID: 105416 RVA: 0x0093BE65 File Offset: 0x0093A065
		public override string EventName
		{
			get
			{
				return "sqlserver.oledb_error";
			}
		}

		// Token: 0x06019BC9 RID: 105417 RVA: 0x0093BE6C File Offset: 0x0093A06C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Hresult = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Message = value;
				return;
			case 2:
				this.LinkedServerName = value;
				return;
			case 3:
				this.ProviderName = value;
				return;
			case 4:
				this.MethodName = value;
				return;
			case 5:
				this.Parameters = value;
				return;
			default:
				return;
			}
		}
	}
}
