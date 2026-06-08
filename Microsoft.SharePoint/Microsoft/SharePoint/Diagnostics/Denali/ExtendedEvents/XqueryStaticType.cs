using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A71 RID: 10865
	internal sealed class XqueryStaticType : SqlDenaliExtendedEvent
	{
		// Token: 0x17008381 RID: 33665
		// (get) Token: 0x0601A346 RID: 107334 RVA: 0x00943D57 File Offset: 0x00941F57
		// (set) Token: 0x0601A347 RID: 107335 RVA: 0x00943D5F File Offset: 0x00941F5F
		public int LineNumber { get; set; }

		// Token: 0x17008382 RID: 33666
		// (get) Token: 0x0601A348 RID: 107336 RVA: 0x00943D68 File Offset: 0x00941F68
		// (set) Token: 0x0601A349 RID: 107337 RVA: 0x00943D70 File Offset: 0x00941F70
		public string InferredType { get; set; }

		// Token: 0x17008383 RID: 33667
		// (get) Token: 0x0601A34A RID: 107338 RVA: 0x00943D79 File Offset: 0x00941F79
		// (set) Token: 0x0601A34B RID: 107339 RVA: 0x00943D81 File Offset: 0x00941F81
		public string OledbMethod { get; set; }

		// Token: 0x17008384 RID: 33668
		// (get) Token: 0x0601A34C RID: 107340 RVA: 0x00943D8A File Offset: 0x00941F8A
		public override string EventName
		{
			get
			{
				return "sqlserver.xquery_static_type";
			}
		}

		// Token: 0x0601A34D RID: 107341 RVA: 0x00943D94 File Offset: 0x00941F94
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.LineNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.InferredType = value;
				return;
			case 2:
				this.OledbMethod = value;
				return;
			default:
				return;
			}
		}
	}
}
