using System;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.PWA.WSSEventReceivers;

public sealed class PWABICenterFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		ULS.SendTraceTag(1709715u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "PWABICenterFeatureReceiver Feature Activated.");
		SPWeb val = (SPWeb)properties.Feature.Parent;
		if (val == null)
		{
			ULS.SendTraceTag(1709716u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "PWABICenterFeatureReceiver: Cannot obtain web object.");
			return;
		}
		BICenterLegacyContentHelper(val, deployContent: true);
		ULS.SendTraceTag(1709717u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "PWABICenterFeatureReceiver Feature Activated Receiver Exit.");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		ULS.SendTraceTag(1709718u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "PWABICenterFeatureReceiver Feature Deactivating.");
		SPWeb val = (SPWeb)properties.Feature.Parent;
		if (val == null)
		{
			ULS.SendTraceTag(1709719u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "PWABICenterFeatureReceiver: Cannot obtain web object.");
			return;
		}
		BICenterLegacyContentHelper(val, deployContent: false);
		ULS.SendTraceTag(1709720u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "PWABICenterFeatureReceiver Feature Deactivating Receiver Exit.");
	}

	private static void BICenterLegacyContentHelper(SPWeb web, bool deployContent)
	{
		using IPlatformContext context = ContextFactory.CreatePlatformContextAsSystemAccount(web.Url);
		using ProjectServerReportCenter projectServerReportCenter = new ProjectServerReportCenter(context);
		projectServerReportCenter.OpenReportCenter();
		CultureInfo[] cultures = (from lcid in LanguageUtility.GetInstalledLanguages(context)
			select CultureInfo.GetCultureInfo(lcid)).ToArray();
		if (deployContent)
		{
			projectServerReportCenter.DeployAllLegacyContent(cultures);
		}
		else
		{
			projectServerReportCenter.DeleteAllLegacyContent(cultures);
		}
	}
}
