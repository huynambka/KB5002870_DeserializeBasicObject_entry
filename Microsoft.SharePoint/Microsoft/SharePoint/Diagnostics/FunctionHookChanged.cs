using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AD4 RID: 10964
	internal sealed class FunctionHookChanged : SqlExtendedEvent
	{
		// Token: 0x1700846A RID: 33898
		// (get) Token: 0x0601A53C RID: 107836 RVA: 0x00945E3D File Offset: 0x0094403D
		// (set) Token: 0x0601A53D RID: 107837 RVA: 0x00945E45 File Offset: 0x00944045
		public uint UnhookCount { get; set; }

		// Token: 0x1700846B RID: 33899
		// (get) Token: 0x0601A53E RID: 107838 RVA: 0x00945E4E File Offset: 0x0094404E
		// (set) Token: 0x0601A53F RID: 107839 RVA: 0x00945E56 File Offset: 0x00944056
		public SqlosFunctionHookAction Action { get; set; }

		// Token: 0x1700846C RID: 33900
		// (get) Token: 0x0601A540 RID: 107840 RVA: 0x00945E5F File Offset: 0x0094405F
		// (set) Token: 0x0601A541 RID: 107841 RVA: 0x00945E67 File Offset: 0x00944067
		public string DllName { get; set; }

		// Token: 0x1700846D RID: 33901
		// (get) Token: 0x0601A542 RID: 107842 RVA: 0x00945E70 File Offset: 0x00944070
		// (set) Token: 0x0601A543 RID: 107843 RVA: 0x00945E78 File Offset: 0x00944078
		public string FunctionName { get; set; }

		// Token: 0x1700846E RID: 33902
		// (get) Token: 0x0601A544 RID: 107844 RVA: 0x00945E81 File Offset: 0x00944081
		public override string EventName
		{
			get
			{
				return "sqlos.function_hook_changed";
			}
		}

		// Token: 0x0601A545 RID: 107845 RVA: 0x00945E88 File Offset: 0x00944088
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
