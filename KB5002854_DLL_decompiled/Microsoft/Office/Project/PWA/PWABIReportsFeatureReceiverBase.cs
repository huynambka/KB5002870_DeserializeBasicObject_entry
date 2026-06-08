using System;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA;

internal abstract class PWABIReportsFeatureReceiverBase : SPFeatureReceiver
{
	protected abstract string FeatureName { get; }

	protected abstract ProjectServerReportCenter.ContentTarget ContentTarget { get; }

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(5624070u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "{0}.FeatureActivation: begin", FeatureName);
		SPFeature feature = properties.Feature;
		object parent = feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			throw new SPException(SPResource.GetString(Utils.GetUserLanguageCulture(), "FeatureIsNotWebScope", new object[0]));
		}
		if (val.Features[ReportingConstants.PWABIDocLibsFeatureId] == null)
		{
			string localizedString = SPUtility.GetLocalizedString("$Resources:pwafeatures,PWA_PWABIReportsFeatureReceiverBase_MissingFeature;", "pwafeatures", val.Language);
			throw new SPException(localizedString);
		}
		SPMonitoredScope val2 = new SPMonitoredScope(FeatureName + ": Uploading Content");
		try
		{
			PWABIReportContentUploader pWABIReportContentUploader = new PWABIReportContentUploader(val, new ProjectServerReportCenter.ContentTarget[1] { ContentTarget });
			pWABIReportContentUploader.UploadContent();
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		ULS.SendTraceTag(5624071u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "{0}.FeatureActivation: end", FeatureName);
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(5624072u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "{0}.FeatureDeactivation: begin", FeatureName);
		SPFeature feature = properties.Feature;
		object parent = feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			throw new SPException(SPResource.GetString(Utils.GetUserLanguageCulture(), "FeatureIsNotWebScope", new object[0]));
		}
		PWABIReportContentUploader pWABIReportContentUploader = new PWABIReportContentUploader(val, new ProjectServerReportCenter.ContentTarget[1] { ContentTarget });
		pWABIReportContentUploader.DeleteContent();
		ULS.SendTraceTag(5624073u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "{0}.FeatureDeactivation: end", FeatureName);
	}
}
