using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200283C RID: 10300
	internal sealed class FunctionHookChanged : SqlDenaliExtendedEvent
	{
		// Token: 0x170075C6 RID: 30150
		// (get) Token: 0x0601859B RID: 99739 RVA: 0x009242CD File Offset: 0x009224CD
		// (set) Token: 0x0601859C RID: 99740 RVA: 0x009242D5 File Offset: 0x009224D5
		public uint UnhookCount { get; set; }

		// Token: 0x170075C7 RID: 30151
		// (get) Token: 0x0601859D RID: 99741 RVA: 0x009242DE File Offset: 0x009224DE
		// (set) Token: 0x0601859E RID: 99742 RVA: 0x009242E6 File Offset: 0x009224E6
		public SqlosFunctionHookAction Action { get; set; }

		// Token: 0x170075C8 RID: 30152
		// (get) Token: 0x0601859F RID: 99743 RVA: 0x009242EF File Offset: 0x009224EF
		// (set) Token: 0x060185A0 RID: 99744 RVA: 0x009242F7 File Offset: 0x009224F7
		public string DllName { get; set; }

		// Token: 0x170075C9 RID: 30153
		// (get) Token: 0x060185A1 RID: 99745 RVA: 0x00924300 File Offset: 0x00922500
		// (set) Token: 0x060185A2 RID: 99746 RVA: 0x00924308 File Offset: 0x00922508
		public string FunctionName { get; set; }

		// Token: 0x170075CA RID: 30154
		// (get) Token: 0x060185A3 RID: 99747 RVA: 0x00924311 File Offset: 0x00922511
		public override string EventName
		{
			get
			{
				return "sqlos.function_hook_changed";
			}
		}

		// Token: 0x060185A4 RID: 99748 RVA: 0x00924318 File Offset: 0x00922518
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.UnhookCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Action = (SqlosFunctionHookAction)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.DllName = value;
				return;
			case 3:
				this.FunctionName = value;
				return;
			default:
				return;
			}
		}
	}
}
