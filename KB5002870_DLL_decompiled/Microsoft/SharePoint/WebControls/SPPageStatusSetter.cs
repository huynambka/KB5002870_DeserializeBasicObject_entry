using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[NonVisualControl]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPPageStatusSetter : Control
{
	private class SPStatus
	{
		internal string strTitle;

		internal string strHtml;

		internal SPPageStatusColor color;
	}

	private const SPPageStatusColor DEFAULT_COLOR = SPPageStatusColor.Blue;

	private static Dictionary<SPPageStatusColor, string> s_colorToString;

	private IList<SPStatus> m_lst;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (s_colorToString == null)
		{
			s_colorToString = new Dictionary<SPPageStatusColor, string>(4);
			s_colorToString[SPPageStatusColor.Blue] = "blue";
			s_colorToString[SPPageStatusColor.Green] = "green";
			s_colorToString[SPPageStatusColor.Yellow] = "yellow";
			s_colorToString[SPPageStatusColor.Red] = "red";
		}
		base.OnLoad(e);
	}

	public void AddStatus(string title, string html)
	{
		AddStatus(title, html, SPPageStatusColor.Blue);
	}

	public void AddStatus(string title, string html, SPPageStatusColor color)
	{
		if (m_lst == null)
		{
			m_lst = new List<SPStatus>();
		}
		SPStatus sPStatus = new SPStatus();
		sPStatus.strTitle = title;
		sPStatus.strHtml = html;
		sPStatus.color = color;
		m_lst.Add(sPStatus);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		using (new SPMonitoredScope("SPPageStatusSetter Control Render", TraceSeverity.Verbose, new SPSqlQueryCounter(), new SPRequestUsageCounter()))
		{
			if (m_lst == null)
			{
				return;
			}
			bool flag = SPUtility.ContextCompatibilityLevel >= 15;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("removeAllStatus(false);");
			foreach (SPStatus item in m_lst)
			{
				if (flag)
				{
					stringBuilder.Append("ExecuteOrDelayUntilScriptLoaded(function() {");
				}
				stringBuilder.AppendFormat("var statusId = addStatus(\"{0}\", \"{1}\", false);", SPHttpUtility.EcmaScriptStringLiteralEncode(item.strTitle), SPHttpUtility.EcmaScriptStringLiteralEncode(item.strHtml));
				stringBuilder.AppendFormat("setStatusPriColor(statusId, \"{0}\");", SPHttpUtility.EcmaScriptStringLiteralEncode(s_colorToString[item.color]));
				if (flag)
				{
					stringBuilder.Append("}, 'strings.js');");
				}
			}
			SPPageContentManager.RegisterStartupScript((Context.Items["WikiField"] is FormField formField) ? ((Control)formField) : ((Control)Page), typeof(SPPageStatusSetter), "pageStatus" + Guid.NewGuid(), stringBuilder.ToString());
		}
	}
}
