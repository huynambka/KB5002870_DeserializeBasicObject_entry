using System;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA;

internal sealed class PWABIDocLibsFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(5624065u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PWABIDocLibsFeatureReceiver.FeatureActivation: begin");
		SPFeature feature = properties.Feature;
		object parent = feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			throw new SPException(SPResource.GetString(Utils.GetUserLanguageCulture(), "FeatureIsNotWebScope", new object[0]));
		}
		if (val.WebTemplateId != 6221)
		{
			string localizedString = SPUtility.GetLocalizedString("$Resources:pwafeatures,PWA_BIDocLibsFeatureReceiver_InvalidTemplate;", "pwafeatures", val.Language);
			throw new SPException(localizedString);
		}
		SPMonitoredScope val2 = new SPMonitoredScope("PWABIDocLibsFeatureReceiver:Lists Creation");
		try
		{
			SharePointHelperUtility.FindListTemplates(val, out var connectionsListTemplate, out var reportsListTemplate);
			SharePointHelperUtility.EnsureList(val, "$Resources:pwafeatures,PWA_BIDataConnections_Title;", "$Resources:pwafeatures,PWA_BIDataConnections_Description;", "PWADataConnections", connectionsListTemplate, addToQL: true, ProjectServerReportCenter.DocLibrary.DataConnections);
			SharePointHelperUtility.EnsureList(val, "$Resources:pwafeatures,PWA_BITemplates_Title;", "$Resources:pwafeatures,PWA_BITemplates_Description;", "PWATemplates", reportsListTemplate, addToQL: false, ProjectServerReportCenter.DocLibrary.Templates);
			SharePointHelperUtility.EnsureList(val, "$Resources:pwafeatures,PWA_BIReports_Title;", "$Resources:pwafeatures,PWA_BIReports_Description;", "PWAReports", reportsListTemplate, addToQL: true, ProjectServerReportCenter.DocLibrary.Reports);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		if (val.Features[ReportingConstants.PWABIODataReportsFeatureId] == null)
		{
			val.Features.Add(ReportingConstants.PWABIODataReportsFeatureId);
		}
		ULS.SendTraceTag(5624067u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PWABIDocLibsFeatureReceiver.FeatureActivation: end");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(5624068u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PWABIDocLibsFeatureReceiver.FeatureDeactivation: begin");
		SPFeature feature = properties.Feature;
		object parent = feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			throw new SPException(SPResource.GetString(Utils.GetUserLanguageCulture(), "FeatureIsNotWebScope", new object[0]));
		}
		if (val.Features[ReportingConstants.PWABIODataReportsFeatureId] != null)
		{
			val.Features.Remove(ReportingConstants.PWABIODataReportsFeatureId, true);
		}
		ULS.SendTraceTag(5624069u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PWABIDocLibsFeatureReceiver.FeatureDeactivation: end");
	}
}
