using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;
using Microsoft.SharePoint.ApplicationPages;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPStatusBar : WebControl
{
	protected override void OnPreRender(EventArgs e)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		base.OnPreRender(e);
		try
		{
			if (!SPAdministrationWebApplication.Local.StatusBarEnabled)
			{
				return;
			}
			SPMonitoredScope val = new SPMonitoredScope("Retrieving severity of Health reports for Central Admin status bar");
			try
			{
				string localizedSeverity = SPHealthAnalyzer.GetLocalizedSeverity((SPHealthCheckErrorLevel)1);
				string localizedSeverity2 = SPHealthAnalyzer.GetLocalizedSeverity((SPHealthCheckErrorLevel)2);
				SPQuery val2 = new SPQuery();
				val2.ViewFields = "<FieldRef Name='HealthReportSeverity'/><FieldRef Name='HealthReportCategory'/>";
				val2.RowLimit = 100u;
				val2.Query = string.Format(CultureInfo.InvariantCulture, "<Where>\r\n                        <And>\r\n                            <Or> \r\n                                <Eq> <FieldRef Name='HealthReportCategory'/> <Value Type='Text'>" + SPHealthAnalyzer.GetLocalizedCategory((SPHealthCategory)3) + "</Value> </Eq> \r\n                                <Eq> <FieldRef Name='HealthReportCategory'/> <Value Type='Text'>" + SPHealthAnalyzer.GetLocalizedCategory((SPHealthCategory)1) + "</Value> </Eq> \r\n                            </Or>\r\n                            <Or> \r\n                                <Eq> <FieldRef Name='HealthReportSeverity'/> <Value Type='Text'>{0}</Value> </Eq> \r\n                                <Eq> <FieldRef Name='HealthReportSeverity'/> <Value Type='Text'>{1}</Value> </Eq> \r\n                            </Or>\r\n                        </And>\r\n                        </Where>", new object[2] { localizedSeverity, localizedSeverity2 });
				bool flag = false;
				bool flag2 = false;
				SPHealthReportsList local = SPHealthReportsList.Local;
				try
				{
					SPListItemCollection items = ((SPList)local).GetItems(val2);
					foreach (SPListItem item in (SPBaseCollection)items)
					{
						SPListItem val3 = item;
						if (SPUtility.StsCompareStrings((string)((SPItem)val3)["HealthReportSeverity"], localizedSeverity))
						{
							flag = true;
							break;
						}
						flag2 = true;
					}
				}
				finally
				{
					((IDisposable)local)?.Dispose();
				}
				string text = "";
				if (flag)
				{
					text += getStatusBarScript((SPHealthCheckErrorLevel)1);
				}
				else
				{
					if (!flag2)
					{
						return;
					}
					text += getStatusBarScript((SPHealthCheckErrorLevel)2);
				}
				SPPageContentManager.RegisterStartupScript(Page, typeof(SPStatusBar), "SPStatusBar", text);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1718444339u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "An exception occured while checking the severity of Health Reports: {0}", new object[1] { ex.Message });
		}
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		try
		{
			AssemblyName name = Assembly.GetExecutingAssembly().GetName();
			AssemblyName assemblyName = new AssemblyName();
			assemblyName.Name = "Microsoft.Office.Server.UserProfiles";
			assemblyName.Version = name.Version;
			assemblyName.SetPublicKey(name.GetPublicKey());
			assemblyName.CultureInfo = CultureInfo.InvariantCulture;
			Assembly assembly = Assembly.Load(assemblyName);
			Type type = assembly.GetType("Microsoft.Office.Server.WebControls.SiteCreationOnlineTooltipBar", throwOnError: false);
			if (type != null)
			{
				WebControl child = Activator.CreateInstance(type) as WebControl;
				Controls.Add(child);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24694989u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "An exception occured loading Microsoft.Office.Server.UserProfiles: {0}", new object[1] { ex.Message });
		}
	}

	private static string getStatusBarScript(SPHealthCheckErrorLevel severity)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected I4, but got Unknown
		string resource = AdminUtil.GetResource("statusbar_view_issues");
		string text = "ExecuteOrDelayUntilScriptLoaded(function() {var sid = addStatus('', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(resource) + "', false);";
		switch (severity - 1)
		{
		case 0:
			text += "setStatusPriColor(sid, 'red');";
			break;
		case 1:
			text += "setStatusPriColor(sid, 'yellow');";
			break;
		}
		return text + "}, 'strings.js');";
	}
}
