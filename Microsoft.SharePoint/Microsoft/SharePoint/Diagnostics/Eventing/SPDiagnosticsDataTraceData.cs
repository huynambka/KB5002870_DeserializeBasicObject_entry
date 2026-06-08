using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics.Eventing
{
	// Token: 0x020019BE RID: 6590
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPDiagnosticsDataTraceData : TraceEvent
	{
		// Token: 0x17005266 RID: 21094
		// (get) Token: 0x060109D2 RID: 68050 RVA: 0x0065F241 File Offset: 0x0065D441
		public long ScopeId
		{
			get
			{
				return base.GetInt64At(0);
			}
		}

		// Token: 0x17005267 RID: 21095
		// (get) Token: 0x060109D3 RID: 68051 RVA: 0x0065F24A File Offset: 0x0065D44A
		public string Name
		{
			get
			{
				return base.GetUnicodeStringAt(8);
			}
		}

		// Token: 0x17005268 RID: 21096
		// (get) Token: 0x060109D4 RID: 68052 RVA: 0x0065F253 File Offset: 0x0065D453
		public int DataType
		{
			get
			{
				return base.GetByteAt(base.SkipUnicodeString(8));
			}
		}

		// Token: 0x17005269 RID: 21097
		// (get) Token: 0x060109D5 RID: 68053 RVA: 0x0065F264 File Offset: 0x0065D464
		public object Value
		{
			get
			{
				if (this.DataType == 1)
				{
					return base.GetDoubleAt(base.SkipUnicodeString(8) + 1);
				}
				if (this.DataType == 0)
				{
					return base.GetInt64At(base.SkipUnicodeString(8) + 1);
				}
				return base.GetUnicodeStringAt(base.SkipUnicodeString(8) + 1);
			}
		}

		// Token: 0x060109D6 RID: 68054 RVA: 0x0065F2BC File Offset: 0x0065D4BC
		internal SPDiagnosticsDataTraceData(Action<SPDiagnosticsDataTraceData> action, int eventID, int task, string taskName, Guid taskGuid, int opcode, string opcodeName, Guid providerGuid, string providerName)
			: base(eventID, task, taskName, taskGuid, opcode, opcodeName, providerGuid, providerName)
		{
			this.Action = action;
		}

		// Token: 0x060109D7 RID: 68055 RVA: 0x0065F2E4 File Offset: 0x0065D4E4
		public override void Dispatch()
		{
			this.Action(this);
		}

		// Token: 0x1700526A RID: 21098
		// (get) Token: 0x060109D8 RID: 68056 RVA: 0x0065F2F4 File Offset: 0x0065D4F4
		public override string[] PayloadNames
		{
			get
			{
				if (this.payloadNames == null)
				{
					this.payloadNames = new string[] { "ScopeId", "Name", "Value" };
				}
				return this.payloadNames;
			}
		}

		// Token: 0x060109D9 RID: 68057 RVA: 0x0065F338 File Offset: 0x0065D538
		public override object PayloadValue(int index)
		{
			switch (index)
			{
			case 0:
				return this.ScopeId;
			case 1:
				return this.Name;
			case 2:
				return this.Value;
			default:
				throw new InvalidOperationException(SPResource.GetString("InvalidPayloadIndex", new object[0]));
			}
		}

		// Token: 0x14000049 RID: 73
		// (add) Token: 0x060109DA RID: 68058 RVA: 0x0065F38C File Offset: 0x0065D58C
		// (remove) Token: 0x060109DB RID: 68059 RVA: 0x0065F3C4 File Offset: 0x0065D5C4
		private event Action<SPDiagnosticsDataTraceData> Action;
	}
}
