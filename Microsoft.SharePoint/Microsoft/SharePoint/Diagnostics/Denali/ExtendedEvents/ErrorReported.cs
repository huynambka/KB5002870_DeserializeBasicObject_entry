using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002901 RID: 10497
	internal sealed class ErrorReported : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A7F RID: 31359
		// (get) Token: 0x06018FD2 RID: 102354 RVA: 0x0092F1A0 File Offset: 0x0092D3A0
		// (set) Token: 0x06018FD3 RID: 102355 RVA: 0x0092F1A8 File Offset: 0x0092D3A8
		public int ErrorNumber { get; set; }

		// Token: 0x17007A80 RID: 31360
		// (get) Token: 0x06018FD4 RID: 102356 RVA: 0x0092F1B1 File Offset: 0x0092D3B1
		// (set) Token: 0x06018FD5 RID: 102357 RVA: 0x0092F1B9 File Offset: 0x0092D3B9
		public int Severity { get; set; }

		// Token: 0x17007A81 RID: 31361
		// (get) Token: 0x06018FD6 RID: 102358 RVA: 0x0092F1C2 File Offset: 0x0092D3C2
		// (set) Token: 0x06018FD7 RID: 102359 RVA: 0x0092F1CA File Offset: 0x0092D3CA
		public int State { get; set; }

		// Token: 0x17007A82 RID: 31362
		// (get) Token: 0x06018FD8 RID: 102360 RVA: 0x0092F1D3 File Offset: 0x0092D3D3
		// (set) Token: 0x06018FD9 RID: 102361 RVA: 0x0092F1DB File Offset: 0x0092D3DB
		public bool UserDefined { get; set; }

		// Token: 0x17007A83 RID: 31363
		// (get) Token: 0x06018FDA RID: 102362 RVA: 0x0092F1E4 File Offset: 0x0092D3E4
		// (set) Token: 0x06018FDB RID: 102363 RVA: 0x0092F1EC File Offset: 0x0092D3EC
		public SqlserverErrorCategory Category { get; set; }

		// Token: 0x17007A84 RID: 31364
		// (get) Token: 0x06018FDC RID: 102364 RVA: 0x0092F1F5 File Offset: 0x0092D3F5
		// (set) Token: 0x06018FDD RID: 102365 RVA: 0x0092F1FD File Offset: 0x0092D3FD
		public SqlserverErrorDestination Destination { get; set; }

		// Token: 0x17007A85 RID: 31365
		// (get) Token: 0x06018FDE RID: 102366 RVA: 0x0092F206 File Offset: 0x0092D406
		// (set) Token: 0x06018FDF RID: 102367 RVA: 0x0092F20E File Offset: 0x0092D40E
		public bool IsIntercepted { get; set; }

		// Token: 0x17007A86 RID: 31366
		// (get) Token: 0x06018FE0 RID: 102368 RVA: 0x0092F217 File Offset: 0x0092D417
		// (set) Token: 0x06018FE1 RID: 102369 RVA: 0x0092F21F File Offset: 0x0092D41F
		public string Message { get; set; }

		// Token: 0x17007A87 RID: 31367
		// (get) Token: 0x06018FE2 RID: 102370 RVA: 0x0092F228 File Offset: 0x0092D428
		public override string EventName
		{
			get
			{
				return "sqlserver.error_reported";
			}
		}

		// Token: 0x06018FE3 RID: 102371 RVA: 0x0092F230 File Offset: 0x0092D430
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ErrorNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Severity = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.State = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.UserDefined = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Category = (SqlserverErrorCategory)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.Destination = (SqlserverErrorDestination)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.IsIntercepted = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.Message = value;
				return;
			default:
				return;
			}
		}
	}
}
