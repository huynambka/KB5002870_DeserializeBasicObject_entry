using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration.SPUploadManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Administration;

internal class SPStartODLErrorLogUploadJobDefinition : SPJobDefinition
{
	internal const string DefaultName = "job-start-officedataloader-criticalerrorlogs-uploader";

	[Persisted]
	private Dictionary<string, DateTime> lastCapturedLogEntryCreationTimeInServers;

	public override string DisplayName => SPResource.GetString("SPStartODLErrorLogUploadJobTitle");

	public override string Description => SPResource.GetString("SPStartODLErrorLogUploadJobDescription");

	public SPStartODLErrorLogUploadJobDefinition()
	{
	}

	public SPStartODLErrorLogUploadJobDefinition(string name, SPTimerService service)
		: base(name, service, null, SPJobLockType.None)
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
		SPFlightRing local = SPFlightRing.Local;
		string ring = ((local == null) ? string.Empty : local.FlightingRing);
		if (!ExpFeaturesOnPrem.IsExpFeatureEnabled(ExpFeatureId.TASharePointHybridInsightsMonitoring, ring))
		{
			return;
		}
		try
		{
			if (lastCapturedLogEntryCreationTimeInServers == null)
			{
				RunWithConcurrencyRetries(delegate
				{
					lastCapturedLogEntryCreationTimeInServers = new Dictionary<string, DateTime>();
					Update(ensure: true);
				});
			}
			DateTime lastCapturedLogEntryCreationTime = default(DateTime).ToUniversalTime();
			if (lastCapturedLogEntryCreationTimeInServers.ContainsKey(Environment.MachineName))
			{
				lastCapturedLogEntryCreationTime = lastCapturedLogEntryCreationTimeInServers[Environment.MachineName];
			}
			Uri endPointUri = null;
			if (!GetEndPointUri(ref endPointUri))
			{
				return;
			}
			SPODLErrorManageClient spODLErrorManageClient = SPODLErrorManageClient.Instance;
			spODLErrorManageClient.LastCapturedLogEntryCreationTime = lastCapturedLogEntryCreationTime;
			spODLErrorManageClient.EndPointUri = endPointUri;
			if (spODLErrorManageClient.RunToUpLoadLogs())
			{
				RunWithConcurrencyRetries(delegate
				{
					lastCapturedLogEntryCreationTimeInServers[Environment.MachineName] = spODLErrorManageClient.LastCapturedLogEntryCreationTime;
					Update(ensure: true);
				});
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20800479u, ULSCat.msoulscat_WSS_ODL, ex, "Unexpected exception when running timer job {0}.", "job-start-officedataloader-criticalerrorlogs-uploader");
		}
	}

	internal bool GetEndPointUri(ref Uri endPointUri)
	{
		SPOdlConfiguration instance = SPOdlConfiguration.GetInstance();
		if (instance == null)
		{
			ULS.SendTraceTag(20800480u, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.High, "Failed to get the SPOdlConfiguration Instance.");
			return false;
		}
		string uploaderXml = instance.UploaderXml;
		if (string.IsNullOrEmpty(uploaderXml))
		{
			ULS.SendTraceTag(20800481u, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.High, "Invalid uploader.xml data.");
			return false;
		}
		string text = GetHostName(uploaderXml);
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(20800482u, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.High, "TenantUrl and Tenant Account are all empty, can't get available End Point.");
			return false;
		}
		if (!text.EndsWith("/", StringComparison.InvariantCultureIgnoreCase))
		{
			text += "/";
		}
		string uriString = text + "_layouts/15/WsaUpload.ashx";
		endPointUri = new Uri(uriString);
		return true;
	}

	internal string GetHostName(string uploaderString)
	{
		string text = "";
		string text2 = "";
		string text3 = "";
		try
		{
			XDocument xDocument = XDocument.Parse(uploaderString);
			XNamespace defaultNamespace = xDocument.Root.GetDefaultNamespace();
			var enumerable = from sysSubNode in xDocument.Elements(defaultNamespace + "Uploader").Elements(defaultNamespace + "DestinationSettings").Elements(defaultNamespace + "Destination")
				select new
				{
					tenantString = sysSubNode.AttributeValueOrEmpty("Tenant"),
					tenantRootUrl = sysSubNode.AttributeValueOrEmpty("TenantRootUrl")
				};
			if (enumerable == null)
			{
				return text;
			}
			foreach (var item in enumerable)
			{
				if (!string.IsNullOrEmpty(item.tenantRootUrl) || !string.IsNullOrEmpty(item.tenantString))
				{
					text2 = item.tenantString;
					text3 = item.tenantRootUrl;
					break;
				}
			}
			if (!string.IsNullOrEmpty(text3))
			{
				text = text3;
			}
			else if (!string.IsNullOrEmpty(text2))
			{
				string[] array = text2.Split('.');
				try
				{
					string text4 = array[0];
					text = "https://" + text4;
					text = array[1] switch
					{
						"onmicrosoft" => text + ".sharepoint.com", 
						"ccsctp" => text + ".spoppe.com", 
						"partner" => text + ".sharepoint.cn", 
						_ => "", 
					};
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(20800483u, ULSCat.msoulscat_WSS_ODL, ex, "Failed to transfer tenant account to its tenant url.");
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(20800512u, ULSCat.msoulscat_WSS_ODL, ex2, "Failed to get host name from uploader.xml.");
		}
		return text;
	}
}
