using System;
using System.Collections.Generic;
using Cil;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x02001016 RID: 4118
	internal static class OAuthMetricsEventHelper
	{
		// Token: 0x0600A6C5 RID: 42693 RVA: 0x0043A5D0 File Offset: 0x004387D0
		internal static void LogOAuthMetricsEvent(string tokenType, QosErrorType qosErrorType, string errorInfo)
		{
			if (!SPKillSwitch.IsActivated(OAuthMetricsEventHelper.SendMetricsForTokenTypeClientName, "03/21/2018", "Send Token Type, Client Name Metrics to Geneva"))
			{
				OAuthMetricsEvent oauthMetricsEvent = OAuthMetricsEventHelper.GetOAuthMetricsEvent(tokenType);
				if (oauthMetricsEvent != null)
				{
					string text = ((qosErrorType == QosErrorType.Success) ? "Success" : "Failure");
					oauthMetricsEvent.SetResult(qosErrorType, text, 0, errorInfo);
					SPLogger.LogEvent(oauthMetricsEvent, SPLogLevel.Information, "LogOAuthMetricsEvent", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ApplicationServices\\SPOAuthMetricsEvent.cs", 138);
					return;
				}
				ULS.SendTraceTag(36844571U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "monitor is null, skipping logging");
			}
		}

		// Token: 0x0600A6C6 RID: 42694 RVA: 0x0043A644 File Offset: 0x00438844
		private static ClientName GetClientName(string clientId)
		{
			ClientName clientName;
			if (!OAuthMetricsEventHelper.clientDictionary.ContainsKey(clientId))
			{
				ULS.SendTraceTag(36844572U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Un-whitelisted client sent us an OAuth token. Client Id : '{0}'.", new object[] { clientId });
				clientName = ClientName.None;
			}
			else
			{
				OAuthMetricsEventHelper.clientDictionary.TryGetValue(clientId, out clientName);
				ULS.SendTraceTag(36844573U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Whitelisted client sent us an OAuth token. Client Id : '{0}'.", new object[] { clientId });
			}
			return clientName;
		}

		// Token: 0x0600A6C7 RID: 42695 RVA: 0x0043A6B8 File Offset: 0x004388B8
		private static OAuthMetricsEvent GetOAuthMetricsEvent(string tokenType)
		{
			OAuthMetricsEvent oauthMetricsEvent = null;
			if (!SPKillSwitch.IsActivated(OAuthMetricsEventHelper.SendMetricsForTokenTypeClientName, "03/21/2018", "Send Token Type, Client Name Metrics to Geneva") && SPAppRequestContext.Current != null)
			{
				try
				{
					SPIncomingOAuthIdentityType spincomingOAuthIdentityType = SPIncomingOAuthIdentityType.NotSet;
					try
					{
						spincomingOAuthIdentityType = (SPIncomingOAuthIdentityType)Enum.Parse(typeof(SPIncomingOAuthIdentityType), tokenType);
					}
					catch (ArgumentException)
					{
						ULS.SendTraceTag(36844574U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPApplicationAuthenticationModule: Unrecognized IdentityType : '{0}'.", new object[] { tokenType });
					}
					ClientName clientName = OAuthMetricsEventHelper.GetClientName(SPAppRequestContext.Current.ClientId);
					bool flag = clientName != ClientName.None && spincomingOAuthIdentityType != SPIncomingOAuthIdentityType.NotSet;
					if (flag)
					{
						oauthMetricsEvent = new OAuthMetricsEvent
						{
							Component = SPComponentId.OAuth,
							Feature = SPFeatureId.OAuth_Incoming,
							OperationName = SPOperationId.OAuth_Incoming_IdentityTypeAndClient,
							IdentityType = spincomingOAuthIdentityType,
							ClientName = clientName
						};
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(36844575U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPApplicationAuthenticationModule: Invalid metric to Geneva. Exception : '{0}'.", new object[] { ex });
				}
			}
			return oauthMetricsEvent;
		}

		// Token: 0x04006033 RID: 24627
		private static readonly Guid SendMetricsForTokenTypeClientName = new Guid("620040ca-710d-4b41-9a3b-3466cdfafa9f");

		// Token: 0x04006034 RID: 24628
		internal static Dictionary<string, ClientName> clientDictionary = new Dictionary<string, ClientName>
		{
			{
				"00000003-0000-0000-c000-000000000000",
				ClientName.graph
			},
			{
				"9e4a5442-a5c9-4f6f-b03f-5b9fcaaf24b1",
				ClientName.odcsm
			},
			{
				"fdcc4bb8-c7a1-469c-87a5-bce687a5fdf9",
				ClientName.odcsmFairfax
			},
			{
				"fe217466-5583-431c-9531-14ff7268b7b3",
				ClientName.zillah
			},
			{
				"eaf8a961-f56e-47eb-9ffd-936e22a554ef",
				ClientName.devilFish
			},
			{
				"5c34faf7-98ce-4786-a380-5600f1f8e80c",
				ClientName.teamSpace
			},
			{
				"cc15fd57-2c6c-4117-a88c-83b1d56b4bbe",
				ClientName.teamsService
			},
			{
				"5e3ce6c0-2b1f-4285-8d4b-75ee78787346",
				ClientName.teamsWebApp
			},
			{
				"166f1b03-5b19-416f-a94b-1d7aa2d247dc",
				ClientName.collabDb
			},
			{
				"b97b6bd4-a49f-4a0c-af18-af507d1da76c",
				ClientName.shredder
			},
			{
				"3138fe80-4087-4b04-80a6-8866c738028a",
				ClientName.microService
			},
			{
				"05a65629-4c1b-48c1-a78b-804c4abdd4af",
				ClientName.CASService
			},
			{
				"dcad865d-9257-4521-ad4d-bae3e137b345",
				ClientName.SharePointHome
			},
			{
				"94c63fef-13a3-47bc-8074-75af8c65887a",
				ClientName.delve
			},
			{
				"394866fc-eedb-4f01-8536-3ff84b16be2a",
				ClientName.loki
			},
			{
				"944f0bd1-117b-4b1c-af26-804ed95e767e",
				ClientName.MediaTAService
			},
			{
				"0cd196ee-71bf-4fd6-a57c-b491ffd4fb1e",
				ClientName.MediaTAServiceFairfax
			},
			{
				"0bf30f3b-4a52-48df-9a82-234910c4a086",
				ClientName.webhooks
			},
			{
				"475226c6-020e-4fb2-8a90-7a972cbfc1d4",
				ClientName.powerAppsResourceProvider
			},
			{
				"66a88757-258c-4c72-893c-3e8bed4d6899",
				ClientName.substrateSearch
			},
			{
				"ec156f81-f23a-47bd-b16f-9fb2c66420f9",
				ClientName.exchangeSubstrate
			},
			{
				"48af08dc-f6d2-435f-b2a7-069abd99c086",
				ClientName.exchangeConnectors
			},
			{
				"71a7c376-13e6-4100-968e-92ce98c5d3d2",
				ClientName.weveWebApp
			},
			{
				"3c896ded-22c5-450f-91f6-3d1ef0848f6e",
				ClientName.weveEngine
			},
			{
				"1dc3210d-facc-40a1-88bc-0aa5df687d30",
				ClientName.dragongate
			},
			{
				"09abbdfd-ed23-44ee-a2d9-a627aa1c90f3",
				ClientName.Planner
			},
			{
				"00000002-0000-0ff1-ce00-000000000000",
				ClientName.exchange
			},
			{
				"00000007-0000-0000-c000-000000000000",
				ClientName.Crm
			},
			{
				"00000006-0000-0ff1-ce00-000000000000",
				ClientName.O365Portal
			},
			{
				"67e3df25-268a-4324-a550-0de1c7f97287",
				ClientName.Wac
			},
			{
				"00000015-0000-0000-c000-000000000000",
				ClientName.DynamicsAX
			},
			{
				"00000007-0000-0ff1-ce00-000000000000",
				ClientName.Eop
			},
			{
				"2d4d3d8e-2be3-4bef-9f87-7875a61c29de",
				ClientName.OneNote
			},
			{
				"00000005-0000-0ff1-ce00-000000000000",
				ClientName.Yammer
			},
			{
				"80ccca67-54bd-44ab-8625-4b79c4dc7775",
				ClientName.ComplianceCenter
			},
			{
				"00000004-0000-0ff1-ce00-000000000000",
				ClientName.Lync
			},
			{
				"00000009-0000-0000-c000-000000000000",
				ClientName.PowerBI
			},
			{
				"fc4979e5-0aa5-429f-b13a-5d1365be5566",
				ClientName.PowerBIFairfax
			},
			{
				"3ab4b783-69c8-4af2-b6b3-7bb6d4bcff21",
				ClientName.Outlook
			},
			{
				"00000003-0000-0ff1-ce00-000000000000",
				ClientName.SharePoint
			}
		};
	}
}
