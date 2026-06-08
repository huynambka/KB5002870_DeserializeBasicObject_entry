using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020E8 RID: 8424
	public sealed class SPCurrentUsernameMonitor : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, ISupportNameValuePairsSerialization
	{
		// Token: 0x170062CA RID: 25290
		// (get) Token: 0x06014A78 RID: 84600 RVA: 0x007FD8C1 File Offset: 0x007FBAC1
		public string Name
		{
			get
			{
				return SPCurrentUsernameMonitor.s_Name;
			}
		}

		// Token: 0x170062CB RID: 25291
		// (get) Token: 0x06014A79 RID: 84601 RVA: 0x007FD8C8 File Offset: 0x007FBAC8
		public object Value
		{
			get
			{
				try
				{
					return SPCurrentUsernameMonitor.GetCurrentUserName();
				}
				catch (ObjectDisposedException)
				{
				}
				return this.m_CachedValue;
			}
		}

		// Token: 0x170062CC RID: 25292
		// (get) Token: 0x06014A7A RID: 84602 RVA: 0x007FD8F8 File Offset: 0x007FBAF8
		public string Description
		{
			get
			{
				return SPResource.GetString(SPGlobal.ServerCulture, "SPCurrentUsernameMonitorDescription", new object[0]);
			}
		}

		// Token: 0x170062CD RID: 25293
		// (get) Token: 0x06014A7B RID: 84603 RVA: 0x007FD90F File Offset: 0x007FBB0F
		public bool ValueIsExcessive
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06014A7C RID: 84604 RVA: 0x007FD914 File Offset: 0x007FBB14
		public SPCurrentUsernameMonitor()
		{
			try
			{
				this.m_CachedValue = SPCurrentUsernameMonitor.GetCurrentUserName();
			}
			catch (ObjectDisposedException)
			{
				ULS.SendTraceTag(2200646U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "The CurrentUserName monitor is constructed on a thread with disposed identity");
			}
		}

		// Token: 0x06014A7D RID: 84605 RVA: 0x007FD968 File Offset: 0x007FBB68
		public string RenderValueForWeb()
		{
			string text = this.Value.ToString();
			return SPEncode.ScriptEncode(SPEncode.HtmlEncode(text));
		}

		// Token: 0x06014A7E RID: 84606 RVA: 0x007FD98C File Offset: 0x007FBB8C
		public void Dispose()
		{
		}

		// Token: 0x06014A7F RID: 84607 RVA: 0x007FD990 File Offset: 0x007FBB90
		internal static string GetCurrentUserName()
		{
			string text = SPUtility.GetCurrentThreadUserLogin();
			if (string.IsNullOrEmpty(text))
			{
				if (HttpContext.Current != null && HttpContext.Current.User != null && HttpContext.Current.User.Identity.IsAuthenticated)
				{
					text = HttpContext.Current.User.Identity.Name;
				}
				else
				{
					text = string.Empty;
				}
			}
			else if (text.Equals("sharepoint\\system", StringComparison.OrdinalIgnoreCase) && HttpContext.Current != null && HttpContext.Current.User != null && HttpContext.Current.User.Identity.IsAuthenticated)
			{
				text = HttpContext.Current.User.Identity.Name;
			}
			return text;
		}

		// Token: 0x170062CE RID: 25294
		// (get) Token: 0x06014A80 RID: 84608 RVA: 0x007FDA40 File Offset: 0x007FBC40
		public string Namespace
		{
			get
			{
				return "CurrentUser";
			}
		}

		// Token: 0x170062CF RID: 25295
		// (get) Token: 0x06014A81 RID: 84609 RVA: 0x007FDA48 File Offset: 0x007FBC48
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

		// Token: 0x0400D778 RID: 55160
		private string m_CachedValue = string.Empty;

		// Token: 0x0400D779 RID: 55161
		private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPCurrentUsernameMonitorName", new object[0]);
	}
}
