using System;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Compliance.Policy.DLP.XPL.Client;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.DataLossPrevention.Common;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Policy.DLP.ExpressLane;

internal class DLPExpressLaneConfigurationImpl : IClientFASTConfigurationService, IClientConfigurationService
{
	private const string SpoFarmApplicationPrefix = "spo:farm:";

	private static object _lock = new object();

	private X509Certificate2 clientCertificate;

	private string clientCertThumbprint;

	public int ProcessTimeSpanInSeconds => GetUnifiedComplianceSetting((SearchUnifiedComplianceSettings complianceSettings) => complianceSettings.GetSetting<int>("DlpExpressLaneClient_ProcessTimeSpan"), SearchUnifiedComplianceSettings.Defaults_DlpExpressLane_ProcessTimeSpanInSeconds);

	public X509Certificate2 ClientCertificate
	{
		get
		{
			if (!ShouldRefreshClientCert())
			{
				ULS.SendTraceTag(18110672u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "Return cached certificate.");
				return clientCertificate;
			}
			lock (_lock)
			{
				if (!ShouldRefreshClientCert())
				{
					ULS.SendTraceTag(18110673u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "Return cached certificate.");
					return clientCertificate;
				}
				string text = GetClientCertThumbprint();
				if (string.IsNullOrWhiteSpace(text))
				{
					throw new DLPExpressLaneException("DlpExpressLaneCertThumbprint is empty");
				}
				ULS.SendTraceTag(18110674u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)50, "Attempt to get client certificate for {0}.", new object[1] { text });
				X509Store x509Store = null;
				try
				{
					x509Store = new X509Store(StoreName.My, StoreLocation.LocalMachine);
					x509Store.Open(OpenFlags.OpenExistingOnly);
					X509Certificate2Collection x509Certificate2Collection = x509Store.Certificates.Find(X509FindType.FindByThumbprint, text, validOnly: false);
					if (x509Certificate2Collection == null || x509Certificate2Collection.Count == 0)
					{
						throw new DLPExpressLaneException("Cannot find the cert " + text);
					}
					X509Certificate2 x509Certificate = x509Certificate2Collection[0];
					if (x509Certificate == null)
					{
						throw new DLPExpressLaneException("Cert " + text + " is null");
					}
					if (x509Certificate.NotAfter < DateTime.UtcNow)
					{
						ULS.SendTraceTag(18110675u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)50, "Certificate {0} has expired.", new object[1] { text });
					}
					else if (x509Certificate.NotBefore > DateTime.UtcNow)
					{
						ULS.SendTraceTag(18110676u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)50, "Certificate {0} is not in use yet.", new object[1] { text });
					}
					else if (!x509Certificate.Verify())
					{
						throw new DLPExpressLaneException("Certificate " + text + " is not a valid cert.");
					}
					clientCertThumbprint = text;
					clientCertificate = x509Certificate;
				}
				finally
				{
					if (x509Store != null)
					{
						x509Store.Close();
						x509Store = null;
					}
				}
				return clientCertificate;
			}
		}
	}

	public bool UseClientCertificateForAuthentication => true;

	public int WebRequestTimeout => GetUnifiedComplianceSetting((SearchUnifiedComplianceSettings complianceSettings) => complianceSettings.GetSetting<int>("DlpExpressLaneClient_WebRequestTimeout"), SearchUnifiedComplianceSettings.Defaults_DlpExpressLane_WebRequestTimeoutInMsec);

	public int FrontEndUriCacheTimeout => GetUnifiedComplianceSetting((SearchUnifiedComplianceSettings complianceSettings) => complianceSettings.GetSetting<int>("DlpExpressLaneClient_FrontEndUriCacheTimeout"), SearchUnifiedComplianceSettings.Defaults_DlpExpressLane_FrontEndUriCacheTimeoutInMsec);

	public int DocRecordsCacheTimeout => GetUnifiedComplianceSetting((SearchUnifiedComplianceSettings complianceSettings) => complianceSettings.GetSetting<int>("DlpExpressLaneClient_DocRecordsCacheTimeout"), SearchUnifiedComplianceSettings.Defaults_DlpExpressLane_DocRecordsCacheTimeoutInMsec);

	public int DocRecordsCacheLimitInBufferSize => GetUnifiedComplianceSetting((SearchUnifiedComplianceSettings complianceSettings) => complianceSettings.GetSetting<int>("DlpExpressLaneClient_DocRecordsCacheMaxBufferSize"), SearchUnifiedComplianceSettings.Defaults_DlpExpressLane_DocRecordsCacheMaxSizeInBytes);

	public Uri GetDiscoveryServiceEndpoint(object clientContext)
	{
		throw new NotImplementedException("GetDiscoveryServiceEndpoint is not implemented yet.");
	}

	public Guid GetTenantId(object context)
	{
		if (!(context is DLPExpressLaneFastClientContext dLPExpressLaneFastClientContext))
		{
			throw new DLPExpressLaneInvalidArgumentException(string.Format(CultureInfo.InvariantCulture, "clientContext is null or not expected type: {0}", new object[1] { typeof(DLPExpressLaneFastClientContext).FullName }));
		}
		return dLPExpressLaneFastClientContext.TenantId;
	}

	public string GetApplicationId()
	{
		return "spo:farm:" + ((SPPersistedObject)SPFarm.Local).Id.ToString("D");
	}

	private bool ShouldRefreshClientCert()
	{
		if (clientCertificate == null)
		{
			ULS.SendTraceTag(18110677u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "Should refresh cert since it is null.");
			return true;
		}
		if (string.IsNullOrWhiteSpace(clientCertThumbprint))
		{
			ULS.SendTraceTag(18110678u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "Should refresh cert since the thumbprint is empty.");
			return true;
		}
		string text = GetClientCertThumbprint();
		if (!string.Equals(clientCertThumbprint, text, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(18110679u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)50, "Should refresh cert since the thumbprint has changed from {0} to {1}.", new object[2] { clientCertThumbprint, text });
			return true;
		}
		return false;
	}

	private static string GetClientCertThumbprint()
	{
		return GetUnifiedComplianceSetting((SearchUnifiedComplianceSettings complianceSettings) => complianceSettings.GetSetting<string>("DlpExpressLane_CertThumbprint"), null);
	}

	private static T GetUnifiedComplianceSetting<T>(Func<SearchUnifiedComplianceSettings, T> retrieveFunc, T defaultValue)
	{
		SearchUnifiedComplianceSettings complianceSettings = DLPUtilities.GetSearchServiceApplication().ComplianceSettings;
		if (complianceSettings != null)
		{
			return retrieveFunc(complianceSettings);
		}
		return defaultValue;
	}
}
