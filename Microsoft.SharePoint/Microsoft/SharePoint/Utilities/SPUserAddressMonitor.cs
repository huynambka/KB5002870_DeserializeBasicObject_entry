using System;
using System.Collections.Generic;
using System.Web;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020E9 RID: 8425
	internal sealed class SPUserAddressMonitor : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, ISupportNameValuePairsSerialization
	{
		// Token: 0x06014A83 RID: 84611 RVA: 0x007FDA90 File Offset: 0x007FBC90
		public SPUserAddressMonitor()
		{
			if (HttpContext.Current != null && HttpContext.Current.Request != null)
			{
				HttpRequest request = HttpContext.Current.Request;
				this.Address = request.UserHostAddress;
				ushort num = 0;
				if (ushort.TryParse(request.ServerVariables["REMOTE_PORT"], out num))
				{
					this.Port = num;
					return;
				}
			}
			else
			{
				this.Address = string.Empty;
				this.Port = 0;
			}
		}

		// Token: 0x170062D0 RID: 25296
		// (get) Token: 0x06014A84 RID: 84612 RVA: 0x007FDB02 File Offset: 0x007FBD02
		public string Name
		{
			get
			{
				return SPUserAddressMonitor.s_Name;
			}
		}

		// Token: 0x170062D1 RID: 25297
		// (get) Token: 0x06014A85 RID: 84613 RVA: 0x007FDB09 File Offset: 0x007FBD09
		// (set) Token: 0x06014A86 RID: 84614 RVA: 0x007FDB11 File Offset: 0x007FBD11
		public string Address { get; private set; }

		// Token: 0x170062D2 RID: 25298
		// (get) Token: 0x06014A87 RID: 84615 RVA: 0x007FDB1A File Offset: 0x007FBD1A
		// (set) Token: 0x06014A88 RID: 84616 RVA: 0x007FDB22 File Offset: 0x007FBD22
		public ushort Port { get; private set; }

		// Token: 0x170062D3 RID: 25299
		// (get) Token: 0x06014A89 RID: 84617 RVA: 0x007FDB2B File Offset: 0x007FBD2B
		public object Value
		{
			get
			{
				return this.Address;
			}
		}

		// Token: 0x170062D4 RID: 25300
		// (get) Token: 0x06014A8A RID: 84618 RVA: 0x007FDB33 File Offset: 0x007FBD33
		public string Description
		{
			get
			{
				return SPResource.GetString(SPGlobal.ServerCulture, "SPUserAddressMonitorDescription", new object[0]);
			}
		}

		// Token: 0x170062D5 RID: 25301
		// (get) Token: 0x06014A8B RID: 84619 RVA: 0x007FDB4A File Offset: 0x007FBD4A
		public bool ValueIsExcessive
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06014A8C RID: 84620 RVA: 0x007FDB50 File Offset: 0x007FBD50
		public string RenderValueForWeb()
		{
			string text = this.Value.ToString();
			return SPEncode.ScriptEncode(SPEncode.HtmlEncode(text));
		}

		// Token: 0x06014A8D RID: 84621 RVA: 0x007FDB74 File Offset: 0x007FBD74
		public void Dispose()
		{
		}

		// Token: 0x170062D6 RID: 25302
		// (get) Token: 0x06014A8E RID: 84622 RVA: 0x007FDB76 File Offset: 0x007FBD76
		public string Namespace
		{
			get
			{
				return "ClientUserAddress";
			}
		}

		// Token: 0x170062D7 RID: 25303
		// (get) Token: 0x06014A8F RID: 84623 RVA: 0x007FDB80 File Offset: 0x007FBD80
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

		// Token: 0x0400D77A RID: 55162
		private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPUserAddressMonitorName", new object[0]);
	}
}
