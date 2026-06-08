using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020EA RID: 8426
	internal sealed class SPFileLevelMonitor : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, ISupportNameValuePairsSerialization, IFlexibleMonitor
	{
		// Token: 0x170062D8 RID: 25304
		// (get) Token: 0x06014A91 RID: 84625 RVA: 0x007FDBC7 File Offset: 0x007FBDC7
		public string Name
		{
			get
			{
				return SPFileLevelMonitor.s_Name;
			}
		}

		// Token: 0x170062D9 RID: 25305
		// (get) Token: 0x06014A92 RID: 84626 RVA: 0x007FDBCE File Offset: 0x007FBDCE
		public object Value
		{
			get
			{
				return this.m_Level.ToString();
			}
		}

		// Token: 0x170062DA RID: 25306
		// (get) Token: 0x06014A93 RID: 84627 RVA: 0x007FDBE0 File Offset: 0x007FBDE0
		public string ValueFieldName
		{
			get
			{
				return "FileLevel";
			}
		}

		// Token: 0x170062DB RID: 25307
		// (set) Token: 0x06014A94 RID: 84628 RVA: 0x007FDBE7 File Offset: 0x007FBDE7
		public SPFileLevel Level
		{
			set
			{
				this.m_Level = value;
			}
		}

		// Token: 0x170062DC RID: 25308
		// (get) Token: 0x06014A95 RID: 84629 RVA: 0x007FDBF0 File Offset: 0x007FBDF0
		public string Description
		{
			get
			{
				return SPResource.GetString(SPGlobal.ServerCulture, "SPFileLevelMonitorDescription", new object[0]);
			}
		}

		// Token: 0x170062DD RID: 25309
		// (get) Token: 0x06014A96 RID: 84630 RVA: 0x007FDC07 File Offset: 0x007FBE07
		public bool ValueIsExcessive
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06014A98 RID: 84632 RVA: 0x007FDC19 File Offset: 0x007FBE19
		public string RenderValueForWeb()
		{
			return SPEncode.ScriptEncode(SPEncode.HtmlEncode(this.Value.ToString()));
		}

		// Token: 0x06014A99 RID: 84633 RVA: 0x007FDC30 File Offset: 0x007FBE30
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06014A9A RID: 84634 RVA: 0x007FDC39 File Offset: 0x007FBE39
		private void Dispose(bool disposing)
		{
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x170062DE RID: 25310
		// (get) Token: 0x06014A9B RID: 84635 RVA: 0x007FDC44 File Offset: 0x007FBE44
		public string Namespace
		{
			get
			{
				return "FileLevel";
			}
		}

		// Token: 0x170062DF RID: 25311
		// (get) Token: 0x06014A9C RID: 84636 RVA: 0x007FDC4C File Offset: 0x007FBE4C
		public IList<KeyValuePair<string, object>> NameValuePairs
		{
			get
			{
				return new List<KeyValuePair<string, object>>
				{
					new KeyValuePair<string, object>(this.Namespace, this.Value)
				};
			}
		}

		// Token: 0x0400D77D RID: 55165
		private SPFileLevel m_Level = SPFileLevel.Published;

		// Token: 0x0400D77E RID: 55166
		private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPFileLevelMonitorName", new object[0]);
	}
}
