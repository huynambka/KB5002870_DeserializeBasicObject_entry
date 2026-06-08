using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002838 RID: 10296
	internal sealed class DumpExceptionRoutineExecuted : SqlDenaliExtendedEvent
	{
		// Token: 0x170075B5 RID: 30133
		// (get) Token: 0x06018575 RID: 99701 RVA: 0x00924063 File Offset: 0x00922263
		// (set) Token: 0x06018576 RID: 99702 RVA: 0x0092406B File Offset: 0x0092226B
		public uint ExceptionCode { get; set; }

		// Token: 0x170075B6 RID: 30134
		// (get) Token: 0x06018577 RID: 99703 RVA: 0x00924074 File Offset: 0x00922274
		// (set) Token: 0x06018578 RID: 99704 RVA: 0x0092407C File Offset: 0x0092227C
		public string ExceptionAddress { get; set; }

		// Token: 0x170075B7 RID: 30135
		// (get) Token: 0x06018579 RID: 99705 RVA: 0x00924085 File Offset: 0x00922285
		public override string EventName
		{
			get
			{
				return "sqlos.dump_exception_routine_executed";
			}
		}

		// Token: 0x0601857A RID: 99706 RVA: 0x0092408C File Offset: 0x0092228C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ExceptionCode = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ExceptionAddress = value;
				return;
			default:
				return;
			}
		}
	}
}
