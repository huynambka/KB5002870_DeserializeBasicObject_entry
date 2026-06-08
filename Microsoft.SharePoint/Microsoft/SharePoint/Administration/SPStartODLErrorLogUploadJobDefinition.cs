using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration.SPUploadManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020002BE RID: 702
	internal class SPStartODLErrorLogUploadJobDefinition : SPJobDefinition
	{
		// Token: 0x060022EF RID: 8943 RVA: 0x001E575F File Offset: 0x001E395F
		public SPStartODLErrorLogUploadJobDefinition()
		{
		}

		// Token: 0x060022F0 RID: 8944 RVA: 0x001E5767 File Offset: 0x001E3967
		public SPStartODLErrorLogUploadJobDefinition(string name, SPTimerService service)
			: base(name, service, null, SPJobLockType.None)
		{
		}

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x060022F1 RID: 8945 RVA: 0x001E5773 File Offset: 0x001E3973
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPStartODLErrorLogUploadJobTitle", new object[0]);
			}
		}

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x060022F2 RID: 8946 RVA: 0x001E5785 File Offset: 0x001E3985
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPStartODLErrorLogUploadJobDescription", new object[0]);
			}
		}

		// Token: 0x060022F3 RID: 8947 RVA: 0x001E57E4 File Offset: 0x001E39E4
		public override void Execute(Guid targetInstanceId)
		{
			SPFlightRing local = SPFlightRing.Local;
			string text = ((local == null) ? string.Empty : local.FlightingRing);
			if (!ExpFeaturesOnPrem.IsExpFeatureEnabled(ExpFeatureId.TASharePointHybridInsightsMonitoring, text))
			{
				return;
			}
			try
			{
				if (this.lastCapturedLogEntryCreationTimeInServers == null)
				{
					base.RunWithConcurrencyRetries(delegate
					{
						this.lastCapturedLogEntryCreationTimeInServers = new Dictionary<string, DateTime>();
						this.Update(true);
					});
				}
				DateTime dateTime = default(DateTime).ToUniversalTime();
				if (this.lastCapturedLogEntryCreationTimeInServers.ContainsKey(Environment.MachineName))
				{
					dateTime = this.lastCapturedLogEntryCreationTimeInServers[Environment.MachineName];
				}
				Uri uri = null;
				if (this.GetEndPointUri(ref uri))
				{
					SPODLErrorManageClient spODLErrorManageClient = SPODLErrorManageClient.Instance;
					spODLErrorManageClient.LastCapturedLogEntryCreationTime = dateTime;
					spODLErrorManageClient.EndPointUri = uri;
					if (spODLErrorManageClient.RunToUpLoadLogs())
					{
						base.RunWithConcurrencyRetries(delegate
						{
							this.lastCapturedLogEntryCreationTimeInServers[Environment.MachineName] = spODLErrorManageClient.LastCapturedLogEntryCreationTime;
							this.Update(true);
						});
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(20800479U, ULSCat.msoulscat_WSS_ODL, ex, "Unexpected exception when running timer job {0}.", new object[] { "job-start-officedataloader-criticalerrorlogs-uploader" });
			}
		}

		// Token: 0x060022F4 RID: 8948 RVA: 0x001E5928 File Offset: 0x001E3B28
		internal bool GetEndPointUri(ref Uri endPointUri)
		{
			SPOdlConfiguration instance = SPOdlConfiguration.GetInstance();
			if (instance == null)
			{
				ULS.SendTraceTag(20800480U, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.High, "Failed to get the SPOdlConfiguration Instance.");
				return false;
			}
			string uploaderXml = instance.UploaderXml;
			if (string.IsNullOrEmpty(uploaderXml))
			{
				ULS.SendTraceTag(20800481U, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.High, "Invalid uploader.xml data.");
				return false;
			}
			string text = this.GetHostName(uploaderXml);
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(20800482U, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.High, "TenantUrl and Tenant Account are all empty, can't get available End Point.");
				return false;
			}
			if (!text.EndsWith("/", StringComparison.InvariantCultureIgnoreCase))
			{
				text += "/";
			}
			string text2 = text + "_layouts/15/WsaUpload.ashx";
			endPointUri = new Uri(text2);
			return true;
		}

		// Token: 0x060022F5 RID: 8949 RVA: 0x001E5B10 File Offset: 0x001E3D10
		internal string GetHostName(string uploaderString)
		{
			string text = "";
			string text2 = "";
			string text3 = "";
			try
			{
				XDocument xdocument = XDocument.Parse(uploaderString);
				XNamespace defaultNamespace = xdocument.Root.GetDefaultNamespace();
				var enumerable = from sysSubNode in xdocument.Elements(defaultNamespace + "Uploader").Elements<XElement>(defaultNamespace + "DestinationSettings").Elements<XElement>(defaultNamespace + "Destination")
					select new
					{
						tenantString = sysSubNode.AttributeValueOrEmpty("Tenant"),
						tenantRootUrl = sysSubNode.AttributeValueOrEmpty("TenantRootUrl")
					};
				if (enumerable == null)
				{
					return text;
				}
				foreach (var anon in enumerable)
				{
					if (!string.IsNullOrEmpty(anon.tenantRootUrl) || !string.IsNullOrEmpty(anon.tenantString))
					{
						text2 = anon.tenantString;
						text3 = anon.tenantRootUrl;
						break;
					}
				}
				if (!string.IsNullOrEmpty(text3))
				{
					text = text3;
				}
				else if (!string.IsNullOrEmpty(text2))
				{
					string[] array = text2.Split(new char[] { '.' });
					try
					{
						string text4 = array[0];
						text = "https://" + text4;
						string text5 = array[1];
						string text6;
						if ((text6 = text5) != null)
						{
							if (text6 == "onmicrosoft")
							{
								text += ".sharepoint.com";
								goto IL_0191;
							}
							if (text6 == "ccsctp")
							{
								text += ".spoppe.com";
								goto IL_0191;
							}
							if (text6 == "partner")
							{
								text += ".sharepoint.cn";
								goto IL_0191;
							}
						}
						text = "";
						IL_0191:;
					}
					catch (Exception ex)
					{
						ULS.SendExceptionTag(20800483U, ULSCat.msoulscat_WSS_ODL, ex, "Failed to transfer tenant account to its tenant url.", new object[0]);
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(20800512U, ULSCat.msoulscat_WSS_ODL, ex2, "Failed to get host name from uploader.xml.", new object[0]);
			}
			return text;
		}

		// Token: 0x0400176C RID: 5996
		internal const string DefaultName = "job-start-officedataloader-criticalerrorlogs-uploader";

		// Token: 0x0400176D RID: 5997
		[Persisted]
		private Dictionary<string, DateTime> lastCapturedLogEntryCreationTimeInServers;
	}
}
