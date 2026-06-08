using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics.Eventing
{
	// Token: 0x020019BC RID: 6588
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPMonitorScopeStartTraceData : TraceEvent
	{
		// Token: 0x1700525F RID: 21087
		// (get) Token: 0x060109C1 RID: 68033 RVA: 0x0065EF90 File Offset: 0x0065D190
		public string Name
		{
			get
			{
				return base.GetUnicodeStringAt(0);
			}
		}

		// Token: 0x17005260 RID: 21088
		// (get) Token: 0x060109C2 RID: 68034 RVA: 0x0065EF99 File Offset: 0x0065D199
		public long Id
		{
			get
			{
				return base.GetInt64At(base.SkipUnicodeString(0));
			}
		}

		// Token: 0x17005261 RID: 21089
		// (get) Token: 0x060109C3 RID: 68035 RVA: 0x0065EFA8 File Offset: 0x0065D1A8
		public long ParentId
		{
			get
			{
				return base.GetInt64At(base.SkipUnicodeString(0) + 8);
			}
		}

		// Token: 0x060109C4 RID: 68036 RVA: 0x0065EFBC File Offset: 0x0065D1BC
		internal SPMonitorScopeStartTraceData(Action<SPMonitorScopeStartTraceData> action, int eventID, int task, string taskName, Guid taskGuid, int opcode, string opcodeName, Guid providerGuid, string providerName)
			: base(eventID, task, taskName, taskGuid, opcode, opcodeName, providerGuid, providerName)
		{
			this.Action = action;
		}

		// Token: 0x060109C5 RID: 68037 RVA: 0x0065EFE4 File Offset: 0x0065D1E4
		public override void Dispatch()
		{
			this.Action(this);
		}

		// Token: 0x17005262 RID: 21090
		// (get) Token: 0x060109C6 RID: 68038 RVA: 0x0065EFF4 File Offset: 0x0065D1F4
		public override string[] PayloadNames
		{
			get
			{
				if (this.payloadNames == null)
				{
					this.payloadNames = new string[] { "Name", "Id", "Parent" };
				}
				return this.payloadNames;
			}
		}

		// Token: 0x060109C7 RID: 68039 RVA: 0x0065F038 File Offset: 0x0065D238
		public override object PayloadValue(int index)
		{
			switch (index)
			{
			case 0:
				return this.Name;
			case 1:
				return this.Id;
			case 2:
				return this.ParentId;
			default:
				throw new InvalidOperationException(SPResource.GetString("InvalidPayloadIndex", new object[0]));
			}
		}

		// Token: 0x14000047 RID: 71
		// (add) Token: 0x060109C8 RID: 68040 RVA: 0x0065F090 File Offset: 0x0065D290
		// (remove) Token: 0x060109C9 RID: 68041 RVA: 0x0065F0C8 File Offset: 0x0065D2C8
		private event Action<SPMonitorScopeStartTraceData> Action;
	}
}
