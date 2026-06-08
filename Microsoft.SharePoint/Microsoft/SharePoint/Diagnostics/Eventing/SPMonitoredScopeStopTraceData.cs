using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics.Eventing
{
	// Token: 0x020019BD RID: 6589
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPMonitoredScopeStopTraceData : TraceEvent
	{
		// Token: 0x17005263 RID: 21091
		// (get) Token: 0x060109CA RID: 68042 RVA: 0x0065F0FD File Offset: 0x0065D2FD
		public string Name
		{
			get
			{
				return base.GetUnicodeStringAt(0);
			}
		}

		// Token: 0x17005264 RID: 21092
		// (get) Token: 0x060109CB RID: 68043 RVA: 0x0065F106 File Offset: 0x0065D306
		public long Id
		{
			get
			{
				return base.GetInt64At(base.SkipUnicodeString(0));
			}
		}

		// Token: 0x060109CC RID: 68044 RVA: 0x0065F118 File Offset: 0x0065D318
		internal SPMonitoredScopeStopTraceData(Action<SPMonitoredScopeStopTraceData> action, int eventID, int task, string taskName, Guid taskGuid, int opcode, string opcodeName, Guid providerGuid, string providerName)
			: base(eventID, task, taskName, taskGuid, opcode, opcodeName, providerGuid, providerName)
		{
			this.Action = action;
		}

		// Token: 0x060109CD RID: 68045 RVA: 0x0065F140 File Offset: 0x0065D340
		public override void Dispatch()
		{
			this.Action(this);
		}

		// Token: 0x17005265 RID: 21093
		// (get) Token: 0x060109CE RID: 68046 RVA: 0x0065F150 File Offset: 0x0065D350
		public override string[] PayloadNames
		{
			get
			{
				if (this.payloadNames == null)
				{
					this.payloadNames = new string[] { "Name", "Id" };
				}
				return this.payloadNames;
			}
		}

		// Token: 0x060109CF RID: 68047 RVA: 0x0065F18C File Offset: 0x0065D38C
		public override object PayloadValue(int index)
		{
			switch (index)
			{
			case 0:
				return this.Name;
			case 1:
				return this.Id;
			default:
				throw new InvalidOperationException(SPResource.GetString("InvalidPayloadIndex", new object[0]));
			}
		}

		// Token: 0x14000048 RID: 72
		// (add) Token: 0x060109D0 RID: 68048 RVA: 0x0065F1D4 File Offset: 0x0065D3D4
		// (remove) Token: 0x060109D1 RID: 68049 RVA: 0x0065F20C File Offset: 0x0065D40C
		private event Action<SPMonitoredScopeStopTraceData> Action;
	}
}
