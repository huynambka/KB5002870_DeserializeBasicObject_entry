using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Upgrade;

internal static class AMSIFeatureTurnOnHelper
{
	internal static void TurnOnAmsiByDefaultAndCheckFixWebConfig(SPWebApplication WssWebApplication)
	{
		ULS.SendTraceTag(504963265u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AntimalwareScan: entering a web app upgrade: {0}, {1}, {2}, {3}", WssWebApplication.Name, WssWebApplication.Version, WssWebApplication.GetHashCode(), Environment.StackTrace);
		Guid featureId = Guid.Parse("4CF046F3-38C7-495F-A7DA-A1292D32E8E9");
		if (WssWebApplication.Features[featureId] != null)
		{
			bool flag = false;
			try
			{
				flag = !AntimalwareScanFeatureReceiver.CheckWebConfigContainsAntimalwareModule(WssWebApplication);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(504963264u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "AntimalwareScan: Check web.config failed. Exception: %s.", ex.ToString());
				flag = false;
			}
			if (flag)
			{
				try
				{
					WssWebApplication.WebConfigModifications.Add(AntimalwareScanFeatureReceiver.GetModification());
					WssWebApplication.Update();
					WssWebApplication.ApplyWebConfigModificationsAsync();
					ULS.SendTraceTag(504963235u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AntimalwareScan: feature upgrade supplement web.config file for this: {0},{1},{2},{3}", WssWebApplication.Name, WssWebApplication.Version, WssWebApplication.GetHashCode(), Environment.StackTrace);
					return;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(504963264u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "AntimalwareScan: Apply web.config modification failed. Exception: %s.", ex2.ToString());
					return;
				}
			}
			ULS.SendTraceTag(504963234u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AntimalwareScan: feature upgrade no need to supplement web.config file for this: {0},{1},{2},{3}", WssWebApplication.Name, WssWebApplication.Version, WssWebApplication.GetHashCode(), Environment.StackTrace);
		}
		else
		{
			ULS.SendTraceTag(504963233u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AntimalwareScan: feature not open in webapp, begin turn on for this: {0},{1} ", WssWebApplication.Name, Environment.StackTrace);
			WssWebApplication.Features.Add(featureId);
		}
	}
}
