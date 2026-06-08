using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FD3 RID: 8147
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPClientPerformanceMonitor : ISPPerformanceMonitor
	{
		// Token: 0x17006088 RID: 24712
		// (get) Token: 0x06014157 RID: 82263 RVA: 0x007C7471 File Offset: 0x007C5671
		internal static string[,] MonitorDefinitions
		{
			get
			{
				return SPClientPerformanceMonitor.m_MonitorDefinitions;
			}
		}

		// Token: 0x17006089 RID: 24713
		// (get) Token: 0x06014158 RID: 82264 RVA: 0x007C7478 File Offset: 0x007C5678
		public string Name
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x1700608A RID: 24714
		// (get) Token: 0x06014159 RID: 82265 RVA: 0x007C7480 File Offset: 0x007C5680
		public string Description
		{
			get
			{
				return this.m_Description;
			}
		}

		// Token: 0x1700608B RID: 24715
		// (get) Token: 0x0601415A RID: 82266 RVA: 0x007C7488 File Offset: 0x007C5688
		public string ClientScript
		{
			get
			{
				return this.m_ClientScript;
			}
		}

		// Token: 0x1700608C RID: 24716
		// (get) Token: 0x0601415B RID: 82267 RVA: 0x007C7490 File Offset: 0x007C5690
		internal static List<ISPPerformanceMonitor> Monitors
		{
			get
			{
				List<ISPPerformanceMonitor> list = new List<ISPPerformanceMonitor>();
				if (HttpContext.Current.Request.Browser.JScriptVersion.Major >= 5)
				{
					list.Add(new SPClientPerformanceMonitor(SPClientPerformanceMonitor.MonitorDefinitions[0, 0], SPClientPerformanceMonitor.MonitorDefinitions[0, 1], SPClientPerformanceMonitor.MonitorDefinitions[0, 2]));
				}
				return list;
			}
		}

		// Token: 0x1700608D RID: 24717
		// (get) Token: 0x0601415C RID: 82268 RVA: 0x007C74F0 File Offset: 0x007C56F0
		public object Value
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "<span title=\"{0}\">' + {1} + '</span>", new object[] { this.Description, this.ClientScript });
			}
		}

		// Token: 0x1700608E RID: 24718
		// (get) Token: 0x0601415D RID: 82269 RVA: 0x007C7528 File Offset: 0x007C5728
		public bool ValueIsExcessive
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0601415E RID: 82270 RVA: 0x007C752B File Offset: 0x007C572B
		public SPClientPerformanceMonitor(string name, string description, string clientScript)
		{
			this.m_Name = name;
			this.m_Description = description;
			this.m_ClientScript = clientScript;
		}

		// Token: 0x0601415F RID: 82271 RVA: 0x007C7548 File Offset: 0x007C5748
		public string RenderValueForWeb()
		{
			return this.Value as string;
		}

		// Token: 0x06014160 RID: 82272 RVA: 0x007C7558 File Offset: 0x007C5758
		// Note: this type is marked as 'beforefieldinit'.
		static SPClientPerformanceMonitor()
		{
			string[,] array = new string[1, 3];
			array[0, 0] = "~ Page Size";
			array[0, 1] = "The size of the page in bytes.  This does not include the size of external references such as images, scripts or stylesheets.";
			array[0, 2] = "(document.all[0].outerHTML.length - document.getElementById('DeveloperDashboardScript').outerHTML.length)";
			SPClientPerformanceMonitor.m_MonitorDefinitions = array;
		}

		// Token: 0x0400D262 RID: 53858
		private static string[,] m_MonitorDefinitions;

		// Token: 0x0400D263 RID: 53859
		private string m_Name;

		// Token: 0x0400D264 RID: 53860
		private string m_Description;

		// Token: 0x0400D265 RID: 53861
		private string m_ClientScript;
	}
}
