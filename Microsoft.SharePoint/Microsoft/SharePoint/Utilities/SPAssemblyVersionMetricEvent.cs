using System;
using Cil;
using Cil.Events.Internal;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020AE RID: 8366
	internal class SPAssemblyVersionMetricEvent : IMetricEvent
	{
		// Token: 0x1700626C RID: 25196
		// (get) Token: 0x060148A0 RID: 84128 RVA: 0x007F3EAA File Offset: 0x007F20AA
		[LoggingField(LogProperty = true, FieldType = FieldType.Metric)]
		public int Count
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x1700626D RID: 25197
		// (get) Token: 0x060148A1 RID: 84129 RVA: 0x007F3EAD File Offset: 0x007F20AD
		// (set) Token: 0x060148A2 RID: 84130 RVA: 0x007F3EB5 File Offset: 0x007F20B5
		[LoggingField(LogProperty = true)]
		public string AssemblyVersion { get; set; }

		// Token: 0x060148A3 RID: 84131 RVA: 0x007F3EBE File Offset: 0x007F20BE
		public SPAssemblyVersionMetricEvent(string assemblyVersion)
		{
			this.AssemblyVersion = assemblyVersion;
		}
	}
}
