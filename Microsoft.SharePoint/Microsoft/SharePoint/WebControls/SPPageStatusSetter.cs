using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200224B RID: 8779
	[NonVisualControl]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPPageStatusSetter : Control
	{
		// Token: 0x06015826 RID: 88102 RVA: 0x00843040 File Offset: 0x00841240
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			if (SPPageStatusSetter.s_colorToString == null)
			{
				SPPageStatusSetter.s_colorToString = new Dictionary<SPPageStatusColor, string>(4);
				SPPageStatusSetter.s_colorToString[SPPageStatusColor.Blue] = "blue";
				SPPageStatusSetter.s_colorToString[SPPageStatusColor.Green] = "green";
				SPPageStatusSetter.s_colorToString[SPPageStatusColor.Yellow] = "yellow";
				SPPageStatusSetter.s_colorToString[SPPageStatusColor.Red] = "red";
			}
			base.OnLoad(e);
		}

		// Token: 0x06015827 RID: 88103 RVA: 0x008430A6 File Offset: 0x008412A6
		public void AddStatus(string title, string html)
		{
			this.AddStatus(title, html, SPPageStatusColor.Blue);
		}

		// Token: 0x06015828 RID: 88104 RVA: 0x008430B4 File Offset: 0x008412B4
		public void AddStatus(string title, string html, SPPageStatusColor color)
		{
			if (this.m_lst == null)
			{
				this.m_lst = new List<SPPageStatusSetter.SPStatus>();
			}
			SPPageStatusSetter.SPStatus spstatus = new SPPageStatusSetter.SPStatus();
			spstatus.strTitle = title;
			spstatus.strHtml = html;
			spstatus.color = color;
			this.m_lst.Add(spstatus);
		}

		// Token: 0x06015829 RID: 88105 RVA: 0x008430FC File Offset: 0x008412FC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			using (new SPMonitoredScope("SPPageStatusSetter Control Render", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter()
			}))
			{
				if (this.m_lst != null)
				{
					bool flag = SPUtility.ContextCompatibilityLevel >= 15;
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("removeAllStatus(false);");
					foreach (SPPageStatusSetter.SPStatus spstatus in this.m_lst)
					{
						if (flag)
						{
							stringBuilder.Append("ExecuteOrDelayUntilScriptLoaded(function() {");
						}
						stringBuilder.AppendFormat("var statusId = addStatus(\"{0}\", \"{1}\", false);", SPHttpUtility.EcmaScriptStringLiteralEncode(spstatus.strTitle), SPHttpUtility.EcmaScriptStringLiteralEncode(spstatus.strHtml));
						stringBuilder.AppendFormat("setStatusPriColor(statusId, \"{0}\");", SPHttpUtility.EcmaScriptStringLiteralEncode(SPPageStatusSetter.s_colorToString[spstatus.color]));
						if (flag)
						{
							stringBuilder.Append("}, 'strings.js');");
						}
					}
					FormField formField = this.Context.Items["WikiField"] as FormField;
					SPPageContentManager.RegisterStartupScript((formField != null) ? formField : this.Page, typeof(SPPageStatusSetter), "pageStatus" + Guid.NewGuid(), stringBuilder.ToString());
				}
			}
		}

		// Token: 0x0400DE90 RID: 56976
		private const SPPageStatusColor DEFAULT_COLOR = SPPageStatusColor.Blue;

		// Token: 0x0400DE91 RID: 56977
		private static Dictionary<SPPageStatusColor, string> s_colorToString;

		// Token: 0x0400DE92 RID: 56978
		private IList<SPPageStatusSetter.SPStatus> m_lst;

		// Token: 0x0200224C RID: 8780
		private class SPStatus
		{
			// Token: 0x0400DE93 RID: 56979
			internal string strTitle;

			// Token: 0x0400DE94 RID: 56980
			internal string strHtml;

			// Token: 0x0400DE95 RID: 56981
			internal SPPageStatusColor color;
		}
	}
}
