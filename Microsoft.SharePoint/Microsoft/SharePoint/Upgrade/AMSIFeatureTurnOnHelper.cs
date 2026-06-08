using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032BA RID: 12986
	internal static class AMSIFeatureTurnOnHelper
	{
		// Token: 0x0601EA5B RID: 125531 RVA: 0x00A892DC File Offset: 0x00A874DC
		internal static void TurnOnAmsiByDefaultAndCheckFixWebConfig(SPWebApplication WssWebApplication)
		{
			ULS.SendTraceTag(504963265U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AntimalwareScan: entering a web app upgrade: {0}, {1}, {2}, {3}", new object[]
			{
				WssWebApplication.Name,
				WssWebApplication.Version,
				WssWebApplication.GetHashCode(),
				Environment.StackTrace
			});
			Guid guid = Guid.Parse("4CF046F3-38C7-495F-A7DA-A1292D32E8E9");
			if (WssWebApplication.Features[guid] != null)
			{
				bool flag = false;
				try
				{
					flag = !AntimalwareScanFeatureReceiver.CheckWebConfigContainsAntimalwareModule(WssWebApplication);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(504963264U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "AntimalwareScan: Check web.config failed. Exception: %s.", new object[] { ex.ToString() });
					flag = false;
				}
				if (flag)
				{
					try
					{
						WssWebApplication.WebConfigModifications.Add(AntimalwareScanFeatureReceiver.GetModification());
						WssWebApplication.Update();
						WssWebApplication.ApplyWebConfigModificationsAsync();
						ULS.SendTraceTag(504963235U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AntimalwareScan: feature upgrade supplement web.config file for this: {0},{1},{2},{3}", new object[]
						{
							WssWebApplication.Name,
							WssWebApplication.Version,
							WssWebApplication.GetHashCode(),
							Environment.StackTrace
						});
						return;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(504963264U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "AntimalwareScan: Apply web.config modification failed. Exception: %s.", new object[] { ex2.ToString() });
						return;
					}
				}
				ULS.SendTraceTag(504963234U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AntimalwareScan: feature upgrade no need to supplement web.config file for this: {0},{1},{2},{3}", new object[]
				{
					WssWebApplication.Name,
					WssWebApplication.Version,
					WssWebApplication.GetHashCode(),
					Environment.StackTrace
				});
				return;
			}
			ULS.SendTraceTag(504963233U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AntimalwareScan: feature not open in webapp, begin turn on for this: {0},{1} ", new object[]
			{
				WssWebApplication.Name,
				Environment.StackTrace
			});
			WssWebApplication.Features.Add(guid);
		}
	}
}
