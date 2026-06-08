using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002017 RID: 8215
	internal class SPCamlRenderer
	{
		// Token: 0x0601440C RID: 82956 RVA: 0x007D526F File Offset: 0x007D346F
		public SPCamlRenderer(string camlStr)
		{
			this.m_context = new Dictionary<string, string>();
			this.m_camlStr = camlStr;
		}

		// Token: 0x0601440D RID: 82957 RVA: 0x007D5289 File Offset: 0x007D3489
		public SPCamlRenderer(string camlStr, Dictionary<string, string> context)
		{
			if (context != null)
			{
				this.m_context = context;
			}
			else
			{
				this.m_context = new Dictionary<string, string>();
			}
			this.m_camlStr = camlStr;
		}

		// Token: 0x0601440E RID: 82958 RVA: 0x007D52AF File Offset: 0x007D34AF
		public void AddToContext(string key, string val)
		{
			this.m_context[key] = val;
		}

		// Token: 0x0601440F RID: 82959 RVA: 0x007D52C0 File Offset: 0x007D34C0
		private void RenderContext()
		{
			this.m_contextVarNames = new string[this.m_context.Count];
			this.m_contextVarVals = new string[this.m_context.Count];
			this.m_context.Keys.CopyTo(this.m_contextVarNames, 0);
			this.m_context.Values.CopyTo(this.m_contextVarVals, 0);
			for (int i = 0; i < this.m_context.Keys.Count; i++)
			{
				this.m_contextVarVals[i] = this.m_context[this.m_contextVarNames[i]];
			}
		}

		// Token: 0x06014410 RID: 82960 RVA: 0x007D5360 File Offset: 0x007D3560
		public string Render()
		{
			string text = string.Empty;
			this.RenderContext();
			using (SPRequestAny requestAny = SPFarm.RequestAny)
			{
				text = requestAny.Request.RenderCAML(this.m_camlStr, ref this.m_contextVarNames, ref this.m_contextVarVals);
			}
			return text;
		}

		// Token: 0x0400D406 RID: 54278
		private string[] m_contextVarNames;

		// Token: 0x0400D407 RID: 54279
		private string[] m_contextVarVals;

		// Token: 0x0400D408 RID: 54280
		private Dictionary<string, string> m_context;

		// Token: 0x0400D409 RID: 54281
		private string m_camlStr;
	}
}
