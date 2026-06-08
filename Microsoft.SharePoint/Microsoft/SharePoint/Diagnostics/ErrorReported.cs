using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B86 RID: 11142
	internal sealed class ErrorReported : SqlExtendedEvent
	{
		// Token: 0x17008844 RID: 34884
		// (get) Token: 0x0601ADA2 RID: 109986 RVA: 0x0094EE75 File Offset: 0x0094D075
		// (set) Token: 0x0601ADA3 RID: 109987 RVA: 0x0094EE7D File Offset: 0x0094D07D
		public int Error { get; set; }

		// Token: 0x17008845 RID: 34885
		// (get) Token: 0x0601ADA4 RID: 109988 RVA: 0x0094EE86 File Offset: 0x0094D086
		// (set) Token: 0x0601ADA5 RID: 109989 RVA: 0x0094EE8E File Offset: 0x0094D08E
		public int Severity { get; set; }

		// Token: 0x17008846 RID: 34886
		// (get) Token: 0x0601ADA6 RID: 109990 RVA: 0x0094EE97 File Offset: 0x0094D097
		// (set) Token: 0x0601ADA7 RID: 109991 RVA: 0x0094EE9F File Offset: 0x0094D09F
		public int State { get; set; }

		// Token: 0x17008847 RID: 34887
		// (get) Token: 0x0601ADA8 RID: 109992 RVA: 0x0094EEA8 File Offset: 0x0094D0A8
		// (set) Token: 0x0601ADA9 RID: 109993 RVA: 0x0094EEB0 File Offset: 0x0094D0B0
		public bool UserDefined { get; set; }

		// Token: 0x17008848 RID: 34888
		// (get) Token: 0x0601ADAA RID: 109994 RVA: 0x0094EEB9 File Offset: 0x0094D0B9
		// (set) Token: 0x0601ADAB RID: 109995 RVA: 0x0094EEC1 File Offset: 0x0094D0C1
		public string Message { get; set; }

		// Token: 0x17008849 RID: 34889
		// (get) Token: 0x0601ADAC RID: 109996 RVA: 0x0094EECA File Offset: 0x0094D0CA
		public override string EventName
		{
			get
			{
				return "sqlserver.error_reported";
			}
		}

		// Token: 0x0601ADAD RID: 109997 RVA: 0x0094EED4 File Offset: 0x0094D0D4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Error = Convert.ToInt32(value, CultureInfo.InvariantCulture);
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
				this.Message = value;
				return;
			default:
				return;
			}
		}
	}
}
