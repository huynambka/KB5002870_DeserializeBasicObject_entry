using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPClientPerformanceMonitor : ISPPerformanceMonitor
{
	private static string[,] m_MonitorDefinitions = new string[1, 3] { { "~ Page Size", "The size of the page in bytes.  This does not include the size of external references such as images, scripts or stylesheets.", "(document.all[0].outerHTML.length - document.getElementById('DeveloperDashboardScript').outerHTML.length)" } };

	private string m_Name;

	private string m_Description;

	private string m_ClientScript;

	internal static string[,] MonitorDefinitions => m_MonitorDefinitions;

	public string Name => m_Name;

	public string Description => m_Description;

	public string ClientScript => m_ClientScript;

	internal static List<ISPPerformanceMonitor> Monitors
	{
		get
		{
			List<ISPPerformanceMonitor> list = new List<ISPPerformanceMonitor>();
			if (HttpContext.Current.Request.Browser.JScriptVersion.Major >= 5)
			{
				list.Add(new SPClientPerformanceMonitor(MonitorDefinitions[0, 0], MonitorDefinitions[0, 1], MonitorDefinitions[0, 2]));
			}
			return list;
		}
	}

	public object Value => string.Format(CultureInfo.InvariantCulture, "<span title=\"{0}\">' + {1} + '</span>", new object[2] { Description, ClientScript });

	public bool ValueIsExcessive => false;

	public SPClientPerformanceMonitor(string name, string description, string clientScript)
	{
		m_Name = name;
		m_Description = description;
		m_ClientScript = clientScript;
	}

	public string RenderValueForWeb()
	{
		return Value as string;
	}
}
