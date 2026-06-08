using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020DA RID: 8410
	internal class SPQueryIOMonitor : SPSqlPerformanceMonitor
	{
		// Token: 0x170062B8 RID: 25272
		// (get) Token: 0x06014A1D RID: 84509 RVA: 0x007FC4A2 File Offset: 0x007FA6A2
		public override string Name
		{
			get
			{
				return "SQL IO Performance Monitor";
			}
		}

		// Token: 0x170062B9 RID: 25273
		// (get) Token: 0x06014A1E RID: 84510 RVA: 0x007FC4A9 File Offset: 0x007FA6A9
		public override string Description
		{
			get
			{
				return "Monitor the entensive IO operations on the SQL server";
			}
		}

		// Token: 0x170062BA RID: 25274
		// (get) Token: 0x06014A1F RID: 84511 RVA: 0x007FC4B0 File Offset: 0x007FA6B0
		public override object Value
		{
			get
			{
				this.GetTopIOQueries();
				return this.m_MaxIO;
			}
		}

		// Token: 0x170062BB RID: 25275
		// (get) Token: 0x06014A20 RID: 84512 RVA: 0x007FC4C3 File Offset: 0x007FA6C3
		public override object LastValue
		{
			get
			{
				return this.m_MaxIO;
			}
		}

		// Token: 0x06014A21 RID: 84513 RVA: 0x007FC4D0 File Offset: 0x007FA6D0
		public override string RenderValueForWeb()
		{
			return this.DiagnosticData;
		}

		// Token: 0x170062BC RID: 25276
		// (get) Token: 0x06014A22 RID: 84514 RVA: 0x007FC4D8 File Offset: 0x007FA6D8
		public override bool ValueIsExcessive
		{
			get
			{
				float num = (float)this.Value;
				return num > this.m_MaxValue;
			}
		}

		// Token: 0x170062BD RID: 25277
		// (get) Token: 0x06014A23 RID: 84515 RVA: 0x007FC4FC File Offset: 0x007FA6FC
		public override string DiagnosticData
		{
			get
			{
				string text = string.Empty;
				SPSQLQueryIODataProvider diagnosticDataProvider = base.GetDiagnosticDataProvider<SPSQLQueryIODataProvider>();
				if (diagnosticDataProvider != null)
				{
					text = diagnosticDataProvider.DiagnosticData;
				}
				return text;
			}
		}

		// Token: 0x06014A24 RID: 84516 RVA: 0x007FC521 File Offset: 0x007FA721
		public SPQueryIOMonitor(SPDatabase database)
			: base(database)
		{
			base.AddDiagnosticDataProvider(new SPSQLQueryIODataProvider(database));
		}

		// Token: 0x06014A25 RID: 84517 RVA: 0x007FC536 File Offset: 0x007FA736
		public SPQueryIOMonitor(SPDatabase database, uint min, uint max)
			: base(database, min, max)
		{
			base.AddDiagnosticDataProvider(new SPSQLQueryIODataProvider(database));
		}

		// Token: 0x06014A26 RID: 84518 RVA: 0x007FC550 File Offset: 0x007FA750
		private void GetTopIOQueries()
		{
			SPSQLQueryIODataProvider diagnosticDataProvider = base.GetDiagnosticDataProvider<SPSQLQueryIODataProvider>();
			if (diagnosticDataProvider != null)
			{
				List<Dictionary<string, object>> list = diagnosticDataProvider.Collect(0U, (uint)this.m_MaxValue, DateTime.Now.Subtract(TimeSpan.FromMinutes(5.0)));
				if (list.Count > 0)
				{
					object obj = list[0]["Total IO"];
					if (obj != null)
					{
						this.m_MaxIO = (uint)obj;
					}
				}
			}
		}

		// Token: 0x0400D753 RID: 55123
		private const string m_Name = "SQL IO Performance Monitor";

		// Token: 0x0400D754 RID: 55124
		private const string m_Description = "Monitor the entensive IO operations on the SQL server";

		// Token: 0x0400D755 RID: 55125
		private uint m_MaxIO;
	}
}
