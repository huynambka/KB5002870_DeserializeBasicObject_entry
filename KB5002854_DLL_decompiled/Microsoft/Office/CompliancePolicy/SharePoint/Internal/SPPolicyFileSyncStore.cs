using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicySync;
using Microsoft.Office.CompliancePolicy.PolicySync.FileSync.Client;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

internal sealed class SPPolicyFileSyncStore : IFileSyncStoreFacade
{
	private ITenantInfoProvider tenantInfoProvider;

	public ITenantInfoProvider TenantInfoProvider
	{
		get
		{
			return tenantInfoProvider;
		}
		set
		{
			tenantInfoProvider = value;
		}
	}

	public SPPolicyFileSyncStore(ITenantInfoProvider tenantInfoProvider)
	{
		if (tenantInfoProvider == null)
		{
			throw new ArgumentNullException("tenantInfoProvider");
		}
		if (!(tenantInfoProvider is SPPolicyFileSyncTenantInfoProvider))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "SPPolicyFileSyncStore constructore expect an instance of SPPolicyFileSyncTenantInfoProvider, but the input is in type {0}", new object[1] { tenantInfoProvider.GetType().FullName }));
		}
		this.tenantInfoProvider = tenantInfoProvider;
	}

	public bool SaveTenantPolicyConfig(Guid tenantId, TenantPolicyConfig contentToSave)
	{
		throw new NotImplementedException("SPPolicyFileSyncStore.SaveTenantPolicyConfig is not implemented yet.");
	}

	public bool SaveCustomClassifications(Guid tenantId, CustomClassificationsConfig contentToSave)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		if (tenantId == Guid.Empty)
		{
			throw new ArgumentException("tenantId should not be empty Guid");
		}
		if (contentToSave == null)
		{
			throw new ArgumentNullException("contentToSave");
		}
		string policyCenterSiteUrl = ((SPPolicyFileSyncTenantInfoProvider)tenantInfoProvider).PolicyCenterSiteUrl;
		SyncFileContent syncFileInfo = contentToSave.Content;
		SPSite policyCenterSite = null;
		try
		{
			policyCenterSite = new SPSite(policyCenterSiteUrl, SPUserToken.SystemAccount);
			try
			{
				ULS.SendTraceTag(19244767u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "SPPolicyFileSyncStore.SaveCustomClassifications :: started.");
				string serializedSyncFile = SerializeToXml(tenantId, contentToSave);
				RunWithRetry(delegate
				{
					SPClassificationUtils.SaveCustomSensitiveTypeFile(policyCenterSite, serializedSyncFile, tenantId);
				}, (Exception ex3) => ex3 is SPConcurrencyException, delegate
				{
					//IL_001e: Unknown result type (might be due to invalid IL or missing references)
					//IL_0028: Expected O, but got Unknown
					policyCenterSite.Dispose();
					policyCenterSite = null;
					policyCenterSite = new SPSite(policyCenterSiteUrl, SPUserToken.SystemAccount);
				}, "Save CustomSensitiveTypeFile to SharePoint");
				RunWithRetry(delegate
				{
					SPClassificationUtils.SaveCustomSensitiveTypesToSearchFarm(policyCenterSite, tenantId, serializedSyncFile, syncFileInfo.FIleId);
				}, (Exception ex3) => true, null, "Save CustomSensitiveTypeFile to Search");
				return true;
			}
			catch (SPPolicyException ex)
			{
				ULS.SendTraceTag(19244768u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SPPolicyFileSyncStore.SaveCustomClassifications :: got exception {0}.", ex);
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(19244769u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SPPolicyFileSyncStore.SaveCustomClassifications :: got exception {0}.", ex2);
				throw;
			}
		}
		finally
		{
			if (policyCenterSite != null)
			{
				policyCenterSite.Dispose();
				policyCenterSite = null;
			}
		}
	}

	public bool SaveFullContentConfig(Guid tenantId, FullContentConfig contentToSave)
	{
		throw new NotImplementedException("SPPolicyFileSyncStore.SaveFullContentConfig is not implemented yet.");
	}

	public bool DeleteExistingCustomClassifications(Guid tenantId)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		string policyCenterSiteUrl = ((SPPolicyFileSyncTenantInfoProvider)tenantInfoProvider).PolicyCenterSiteUrl;
		SPSite policyCenterSite = null;
		try
		{
			policyCenterSite = new SPSite(policyCenterSiteUrl, SPUserToken.SystemAccount);
			try
			{
				ULS.SendTraceTag(19244770u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "SPPolicyFileSyncStore.DeleteExistingCustomClassifications :: started.");
				RunWithRetry(delegate
				{
					SPClassificationUtils.DeleteCustomSensitiveTypeFile(policyCenterSite);
				}, (Exception ex3) => ex3 is SPConcurrencyException, delegate
				{
					//IL_001e: Unknown result type (might be due to invalid IL or missing references)
					//IL_0028: Expected O, but got Unknown
					policyCenterSite.Dispose();
					policyCenterSite = null;
					policyCenterSite = new SPSite(policyCenterSiteUrl, SPUserToken.SystemAccount);
				}, "Delete CustomSensitiveTypeFile from SharePoint");
				RunWithRetry(delegate
				{
					SPClassificationUtils.DeleteCustomSensitiveTypesFromSearchFarm(policyCenterSite, tenantId);
				}, (Exception ex3) => true, null, "Delete CustomSensitiveTypeFile to Search");
				return true;
			}
			catch (SPPolicyException ex)
			{
				ULS.SendTraceTag(19244771u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SPPolicyFileSyncStore.DeleteExistingCustomClassifications :: got exception {0}.", ex);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(19244800u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SPPolicyFileSyncStore.DeleteExistingCustomClassifications :: got exception {0}.", ex2);
			}
			return false;
		}
		finally
		{
			if (policyCenterSite != null)
			{
				policyCenterSite.Dispose();
				policyCenterSite = null;
			}
		}
	}

	public bool DeleteExistingTenantPolicyConfig(Guid tenantId)
	{
		throw new NotImplementedException("SPPolicyFileSyncStore.DeleteExistingTenantPolicyConfig is not implemented yet.");
	}

	public bool DeleteExistingFullContentConfig(Guid tenantId)
	{
		throw new NotImplementedException("SPPolicyFileSyncStore.DeleteExistingFullContentConfig is not implemented yet.");
	}

	private static void RunWithRetry(Action execute, Func<Exception, bool> shouldRetry, Action prepareRetry, string opName, int maxTryCount = 3)
	{
		int num = 1;
		bool flag = false;
		do
		{
			try
			{
				if (num > 1 && prepareRetry != null)
				{
					ULS.SendTraceTag(19244801u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Execute {0} prepare retry function in attempt {1}.", opName, num);
					prepareRetry();
				}
				execute();
			}
			catch (Exception arg)
			{
				flag = true;
				if (shouldRetry(arg) && num < maxTryCount)
				{
					ULS.SendTraceTag(19244802u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Execute {0} failed in attempt {1} and will retry.", opName, num);
					num++;
					continue;
				}
				ULS.SendTraceTag(19244803u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Execute {0} failed with maximum attempts ({1}) and will stop.", opName, maxTryCount);
				throw;
			}
		}
		while (flag && num <= maxTryCount);
	}

	private static string SerializeToXml(Guid tenantId, CustomClassificationsConfig contentToSave)
	{
		SyncFileContent content = contentToSave.Content;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string rulePackageBlob in contentToSave.RulePackageBlobs)
		{
			stringBuilder.Append(rulePackageBlob);
		}
		using MemoryStream memoryStream = new MemoryStream();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
		xmlWriterSettings.ConformanceLevel = ConformanceLevel.Document;
		XmlWriter xmlWriter = XmlWriter.Create(memoryStream, xmlWriterSettings);
		xmlWriter.WriteStartDocument();
		xmlWriter.WriteStartElement("SyncFile", "http://schemas.protection.outlook.com/hygienews/");
		xmlWriter.WriteElementString("TenantId", tenantId.ToString());
		xmlWriter.WriteElementString("Type", SyncFileType.TenantDlpSensitiveInformationType.ToString());
		xmlWriter.WriteElementString("Timestamp", content.Timestamp.ToString());
		xmlWriter.WriteElementString("FileId", content.FIleId);
		xmlWriter.WriteRaw("<Content>" + stringBuilder.ToString() + "</Content>");
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndDocument();
		xmlWriter.Flush();
		return Encoding.UTF8.GetString(memoryStream.ToArray());
	}
}
