using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Monitoring;

internal class AdminReportCoreFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1714761845u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "AdminReportCore: Activated.");
		CustomizeAdminReportLibView(properties);
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		ULS.SendTraceTag(1714761846u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "AdminReportCore: Upgrading.");
		if (upgradeActionName.Equals("B2BUpgrade"))
		{
			CustomizeAdminReportLibView(properties);
		}
	}

	private static void ConfirmNotNull(object value, string parameterName)
	{
		if (value == null)
		{
			throw new ArgumentNullException(parameterName);
		}
	}

	private static void CustomizeAdminReportLibView(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1714761847u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "AdminReportCore: Update default view.");
		ConfirmNotNull(properties, "properties");
		ConfirmNotNull(properties.Feature, "properties.Feature");
		ConfirmNotNull(properties.Feature.Parent, "properties.Feature.Parent");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			return;
		}
		ULS.SendTraceTag(1714761848u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "AdminReportCore: Found Site.");
		SPWeb rootWeb = val.RootWeb;
		if (rootWeb == null)
		{
			return;
		}
		ULS.SendTraceTag(1714761849u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "AdminReportCore: Found Web.");
		SPList list = rootWeb.GetList("AdminReports");
		if (list == null)
		{
			return;
		}
		ULS.SendTraceTag(1714761850u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "AdminReportCore: Found AdminReports list.");
		SPFieldCollection fields = list.Fields;
		SPField val2 = fields.TryGetFieldByStaticName("Title");
		if (val2 == null)
		{
			return;
		}
		ULS.SendTraceTag(1714762032u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "AdminReportCore: Found Title field.");
		checked
		{
			for (int i = 0; i < ((SPBaseCollection)list.Views).Count; i++)
			{
				SPView val3 = list.Views[i];
				if (val3.ViewFields.Exists("Title"))
				{
					continue;
				}
				for (int j = 0; j < ((SPBaseCollection)val3.ViewFields).Count; j++)
				{
					string text = val3.ViewFields[j];
					if (text.StartsWith("LinkFilename", StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(1714762033u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "AdminReportCore: Found LinkFilename field in a view.");
						val3.ViewFields.Add(val2);
						val3.ViewFields.MoveFieldTo("Title", j + 1);
						val3.Update();
						break;
					}
				}
			}
		}
	}
}
