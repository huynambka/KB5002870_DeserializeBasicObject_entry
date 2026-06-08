using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020EC RID: 8428
	internal sealed class SPAppRequestMonitor : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, IFlexibleMonitor
	{
		// Token: 0x170062E4 RID: 25316
		// (get) Token: 0x06014AA7 RID: 84647 RVA: 0x007FDD1D File Offset: 0x007FBF1D
		public string Name
		{
			get
			{
				return SPAppRequestMonitor.s_Name;
			}
		}

		// Token: 0x170062E5 RID: 25317
		// (get) Token: 0x06014AA8 RID: 84648 RVA: 0x007FDD24 File Offset: 0x007FBF24
		public object Value
		{
			get
			{
				object obj = this["X-MS-WF-RequestorId"];
				if (obj != null)
				{
					return obj;
				}
				return Guid.Empty;
			}
		}

		// Token: 0x170062E6 RID: 25318
		// (get) Token: 0x06014AA9 RID: 84649 RVA: 0x007FDD4C File Offset: 0x007FBF4C
		public string ValueFieldName
		{
			get
			{
				return "AppRequestId";
			}
		}

		// Token: 0x170062E7 RID: 25319
		public object this[string name]
		{
			get
			{
				if (this.requestData == null || !this.requestData.ContainsKey(name))
				{
					return null;
				}
				return this.requestData[name];
			}
			set
			{
				if (this.requestData == null)
				{
					this.requestData = new Dictionary<string, object>();
				}
				this.requestData[name] = value;
			}
		}

		// Token: 0x170062E8 RID: 25320
		// (get) Token: 0x06014AAC RID: 84652 RVA: 0x007FDD9B File Offset: 0x007FBF9B
		public string Description
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170062E9 RID: 25321
		// (get) Token: 0x06014AAD RID: 84653 RVA: 0x007FDDA2 File Offset: 0x007FBFA2
		public bool ValueIsExcessive
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06014AAF RID: 84655 RVA: 0x007FDDAD File Offset: 0x007FBFAD
		public string RenderValueForWeb()
		{
			return SPEncode.ScriptEncode(SPEncode.HtmlEncode(this.Value.ToString()));
		}

		// Token: 0x06014AB0 RID: 84656 RVA: 0x007FDDC4 File Offset: 0x007FBFC4
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06014AB1 RID: 84657 RVA: 0x007FDDCD File Offset: 0x007FBFCD
		private void Dispose(bool disposing)
		{
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x0400D781 RID: 55169
		private static string s_Name = string.Empty;

		// Token: 0x0400D782 RID: 55170
		private Dictionary<string, object> requestData;
	}
}
