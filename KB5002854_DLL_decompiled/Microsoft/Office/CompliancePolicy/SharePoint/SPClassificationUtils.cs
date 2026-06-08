using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using System.Xml;
using Microsoft.Office.CompliancePolicy.Classification;
using Microsoft.Office.CompliancePolicy.PolicySync.FileSync.Client;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public static class SPClassificationUtils
{
	[DefaultValue(CustomSensitiveTypesSyncOperationStatus.None)]
	private enum CustomSensitiveTypesSyncOperationStatus
	{
		None,
		Prepare,
		Started,
		Failed,
		Succeeded
	}

	[DefaultValue(CustomSensitiveTypesSyncOperation.Save)]
	private enum CustomSensitiveTypesSyncOperation
	{
		Save,
		Delete
	}

	private const string CustomSensitiveTypeXmlFileName = "CustomSensitiveTypeDefinitions.xml";

	private const string CustomSensitiveType_SyncFileIdElementName = "FileId";

	private const string FileProperty_CustomSensitiveTypeSyncFileIdProperty = "customclassificationfileid";

	private const string WebProperty_CustomSensitiveTypeSyncToSearch_LastOperation = "customclassificationsynctosearchlastop";

	private const string WebProperty_CustomSensitiveTypeSyncToSearch_LastUtcTime = "customclassificationsynctosearchlastutc";

	private const string WebProperty_CustomSensitiveTypeSyncToSearch_LastStatus = "customclassificationsynctosearchlaststatus";

	private const string WebProperty_CustomSensitiveTypeSyncToSearch_LastFileId = "customclassificationsynctosearchlastfileid";

	public static Stream GetCustomSensitiveTypeStream(SPSite cpcSite)
	{
		if (cpcSite == null)
		{
			throw new ArgumentNullException("cpcSite");
		}
		if (cpcSite.ReadLocked)
		{
			throw new SPPolicyException("Cannot get custom sensitive type definition because site is readlocked.");
		}
		SPFile customSensitiveTypeFile = GetCustomSensitiveTypeFile(cpcSite);
		if (!customSensitiveTypeFile.Exists)
		{
			ULS.SendTraceTag(18162823u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Custom sensitive type file does not exist");
			return null;
		}
		string text = null;
		using (Stream stream = customSensitiveTypeFile.OpenBinaryStream())
		{
			StreamReader streamReader = new StreamReader(stream);
			string text2 = streamReader.ReadToEnd();
			if (string.IsNullOrWhiteSpace(text2))
			{
				throw new SPPolicyException("Custom Sensitive Type definition file exists but returned empty.");
			}
			Tuple<SyncFileEnvelope, string> tuple = SyncFileParser.ParseSyncFile(text2);
			text = tuple.Item2;
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new SPPolicyException("Custom Sensitive Type definition file exists but parsed rule packages are empty.");
		}
		byte[] bytes = Encoding.UTF8.GetBytes(text);
		return new MemoryStream(bytes);
	}

	public static void SaveCustomSensitiveTypeFile(SPSite cpcSite, Stream inputStream)
	{
		if (cpcSite == null)
		{
			throw new ArgumentNullException("cpcSite");
		}
		if (inputStream == null)
		{
			throw new ArgumentNullException("inputStream");
		}
		if (!inputStream.CanRead)
		{
			throw new ArgumentException("inputStream cannot read.");
		}
		if (cpcSite.WriteLocked || cpcSite.ReadOnly)
		{
			throw new SPPolicyException("Cannot save custom sensitive type definition because the site cannot write.");
		}
		Guid? msoTenantId = SPComplianceUtility.GetMsoTenantId(cpcSite);
		if (!msoTenantId.HasValue || msoTenantId.Value == Guid.Empty)
		{
			throw new SPPolicyException(string.Format(CultureInfo.InvariantCulture, "Cannot get tenant id for site [{0}:{1}]", new object[2] { cpcSite.SiteId, cpcSite.Url }));
		}
		StreamReader streamReader = new StreamReader(inputStream);
		string text = streamReader.ReadToEnd();
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new SPPolicyException(string.Format(CultureInfo.InvariantCulture, "SaveCustomSensitiveTypeFile :: Cannot save empty file"));
		}
		SaveCustomSensitiveTypeFile(cpcSite, text, msoTenantId.Value);
	}

	internal static void SaveCustomSensitiveTypeFile(SPSite cpcSite, string syncFile, Guid tenantId)
	{
		//IL_0270: Expected O, but got Unknown
		if (string.IsNullOrWhiteSpace(syncFile))
		{
			throw new ArgumentNullException("syncFile");
		}
		Guid guid = ((cpcSite.SiteSubscription == null) ? Guid.Empty : cpcSite.SiteSubscription.Id.Id);
		uint startTag = TaggingUtilities.ReserveTag(18355851u);
		uint successTag = TaggingUtilities.ReserveTag(18355852u);
		uint unexpectedFailureTag = TaggingUtilities.ReserveTag(18355853u);
		Guid siteSubscriptionID = guid;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CustomClassification.SharePoint.SaveDefinition", startTag, successTag, unexpectedFailureTag, string.Empty, siteSubscriptionID, null, null, (SPLogType)1);
		Tuple<SyncFileEnvelope, string> tuple = SyncFileParser.ParseSyncFile(syncFile);
		if (tuple == null)
		{
			string message = "Failed to parse custom sensitive type sync file. It is invalid.";
			sPReliabilityMonitor.UnexpectedFailure(message);
			throw new SyncAgentPermanentException(message);
		}
		SyncFileEnvelope item = tuple.Item1;
		string item2 = tuple.Item2;
		if (item == null || string.IsNullOrWhiteSpace(item2))
		{
			string message2 = string.Format(CultureInfo.InvariantCulture, "Failed to parse {0} from custom sensitive type sync file.", new object[1] { (item == null) ? "SyncFileEnvelope" : "RulePacks" });
			sPReliabilityMonitor.UnexpectedFailure(message2);
			throw new SyncAgentPermanentException(message2);
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("TenantId", tenantId);
		dictionary.Add("NewFileId", item.FileId);
		Dictionary<string, object> dictionary2 = dictionary;
		try
		{
			ValidateCustomSensitiveTypeDefinition(item2);
			bool flag = false;
			SPFile customSensitiveTypeFile = GetCustomSensitiveTypeFile(cpcSite);
			if (!customSensitiveTypeFile.Exists)
			{
				flag = true;
				dictionary2["SaveReason"] = "no existing file";
			}
			else
			{
				string text = customSensitiveTypeFile.GetProperty((object)"customclassificationfileid") as string;
				dictionary2.Add("ExistingFileId", text);
				if (!string.Equals(text, item.FileId, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					dictionary2["SaveReason"] = "FileId changed";
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(18355856u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Skip saving custom sensitive type definition file because it is same as the existing one. [{0}]", SerializeLogProperties(dictionary2));
				sPReliabilityMonitor.Success();
				return;
			}
			ULS.SendTraceTag(18355857u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Attempt to save custom sensitive type definition file. [{0}]", SerializeLogProperties(dictionary2));
			byte[] bytes = Encoding.UTF8.GetBytes(syncFile);
			using (MemoryStream memoryStream = new MemoryStream(bytes))
			{
				customSensitiveTypeFile.SaveBinary((Stream)memoryStream);
			}
			customSensitiveTypeFile.SetProperty((object)"customclassificationfileid", (object)item.FileId);
			customSensitiveTypeFile.Update();
			ULS.SendTraceTag(18355858u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Completed saving custom sensitive type definition file. [{0}]", SerializeLogProperties(dictionary2));
			sPReliabilityMonitor.Success();
		}
		catch (SPConcurrencyException ex)
		{
			SPConcurrencyException ex2 = ex;
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19244760u), (Exception)(object)ex2);
			throw;
		}
	}

	public static void DeleteCustomSensitiveTypeFile(SPSite cpcSite)
	{
		//IL_015b: Expected O, but got Unknown
		if (cpcSite == null)
		{
			throw new ArgumentNullException("cpcSite");
		}
		if (cpcSite.WriteLocked || cpcSite.ReadOnly)
		{
			throw new SPPolicyException("Cannot delete custom sensitive type definition because the site cannot write.");
		}
		Guid guid = ((cpcSite.SiteSubscription == null) ? Guid.Empty : cpcSite.SiteSubscription.Id.Id);
		uint startTag = TaggingUtilities.ReserveTag(18355859u);
		uint successTag = TaggingUtilities.ReserveTag(18355860u);
		uint unexpectedFailureTag = TaggingUtilities.ReserveTag(18355861u);
		Guid siteSubscriptionID = guid;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CustomClassification.SharePoint.DeleteDefinition", startTag, successTag, unexpectedFailureTag, string.Empty, siteSubscriptionID, null, null, (SPLogType)1);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("siteSubscriptionId", guid);
		Dictionary<string, object> dictionary2 = dictionary;
		ULS.SendTraceTag(18355862u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Attempt to delete custom sensitive type definition file. [{0}]", SerializeLogProperties(dictionary2));
		try
		{
			SPFile customSensitiveTypeFile = GetCustomSensitiveTypeFile(cpcSite);
			if (customSensitiveTypeFile.Exists)
			{
				string value = customSensitiveTypeFile.GetProperty((object)"customclassificationfileid") as string;
				dictionary2["ExisitingFileId"] = value;
				customSensitiveTypeFile.Delete();
				ULS.SendTraceTag(18355863u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Completed deleting custom sensitive type definition file. [{0}]", SerializeLogProperties(dictionary2));
			}
			else
			{
				ULS.SendTraceTag(18355864u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Skip deleting custom sensitive type definition file because it does not exist. [{0}]", SerializeLogProperties(dictionary2));
			}
			sPReliabilityMonitor.Success();
		}
		catch (SPConcurrencyException ex)
		{
			SPConcurrencyException ex2 = ex;
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19244761u), (Exception)(object)ex2);
			throw;
		}
	}

	internal static string GetCustomSensitiveTypeSyncFileId(Stream inputStream)
	{
		if (inputStream == null)
		{
			throw new ArgumentNullException("inputStream");
		}
		inputStream.Seek(0L, SeekOrigin.Begin);
		try
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
			XmlReaderSettings settings = xmlReaderSettings;
			using XmlReader xmlReader = XmlReader.Create(inputStream, settings);
			while (xmlReader.Read())
			{
				if (xmlReader.NodeType != XmlNodeType.Element || !xmlReader.LocalName.Equals("FileId", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				while (xmlReader.Read())
				{
					if (xmlReader.NodeType == XmlNodeType.EndElement || xmlReader.NodeType == XmlNodeType.Element)
					{
						return null;
					}
					if (xmlReader.NodeType == XmlNodeType.Text)
					{
						return xmlReader.Value;
					}
				}
			}
			return null;
		}
		catch (XmlException ex)
		{
			string text = "The custom sensitive type definition file is not a valid XML file.";
			ULS.SendTraceTag(18355865u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "{0} Exception: {1}", text, ex);
			throw new SPPolicyException(text, ex);
		}
		finally
		{
			inputStream.Seek(0L, SeekOrigin.Begin);
		}
	}

	internal static void ValidateCustomSensitiveTypeDefinition(string rulePacks)
	{
		if (string.IsNullOrEmpty(rulePacks))
		{
			throw new ArgumentException("rulePacks should not be null or empty");
		}
		byte[] bytes = Encoding.UTF8.GetBytes(rulePacks);
		using MemoryStream item = new MemoryStream(bytes);
		try
		{
			List<Stream> list = new List<Stream>();
			list.Add(item);
			InMemoryClassificationRuleStore inMemoryClassificationRuleStore = new InMemoryClassificationRuleStore(list);
			IEnumerable<RuleDefinitionDetails> allRuleDetails = inMemoryClassificationRuleStore.GetAllRuleDetails(loadLocalizableData: false);
			if (!allRuleDetails.Any())
			{
				string text = "The custom senstive type definition file does not contain any sensitive type. To delete existing custom sensitive types, delete the definition file.";
				ULS.SendTraceTag(18355866u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, text);
				throw new SPPolicyException(text);
			}
		}
		catch (XmlException ex)
		{
			string text2 = "The custom sensitive type definition file is not a valid XML file.";
			ULS.SendTraceTag(18355867u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "{0} Exception: {1}", text2, ex);
			throw new SPPolicyException(text2, ex);
		}
		catch (Exception ex2)
		{
			string text3 = "Failed to parse custom sensitive type definition file.";
			ULS.SendTraceTag(18355868u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "{0} Exception: {1}", text3, ex2);
			throw new SPPolicyException(text3, ex2);
		}
	}

	internal static bool IsCustomClassificationEnabled()
	{
		bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.IPDLPCustomClassificationApplication);
		ULS.SendTraceTag(19257292u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "IsCustomClassificationEnabled: {0}", flag);
		return flag;
	}

	private static SPFile GetCustomSensitiveTypeFile(SPSite cpcSite)
	{
		return cpcSite.RootWeb.GetFileByUrl("CustomSensitiveTypeDefinitions.xml");
	}

	private static string SerializeLogProperties(Dictionary<string, object> logProperties)
	{
		try
		{
			return new JavaScriptSerializer().Serialize(logProperties);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18355869u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "SerializeLogProperties throw exception: {0}", ex);
		}
		return string.Empty;
	}

	internal static void SaveCustomSensitiveTypesToSearchFarm(SPSite cpcSite, Guid tenantId, string syncFile, string fileId)
	{
		Guid siteSubscriptionId = ((cpcSite.SiteSubscription == null) ? Guid.Empty : cpcSite.SiteSubscription.Id.Id);
		using SPReliabilityMonitor monitor = new SPReliabilityMonitor("CustomClassification.SharePoint.SaveDefinitionToSearch", TaggingUtilities.ReserveTag(18633559u), TaggingUtilities.ReserveTag(18633560u), TaggingUtilities.ReserveTag(18633561u), siteSubscriptionID: siteSubscriptionId, userLogin: string.Empty, startCounter: null, successCounter: null, logType: (SPLogType)1);
		SPWeb rootWeb = cpcSite.RootWeb;
		ExecuteOperationOnSearchFarm(monitor, cpcSite, rootWeb, CustomSensitiveTypesSyncOperation.Save, fileId, delegate(SearchServiceApplicationProxy ssaProxy)
		{
			ssaProxy.SaveCustomSensitiveTypeDefinition(siteSubscriptionId, syncFile);
		});
	}

	internal static void DeleteCustomSensitiveTypesFromSearchFarm(SPSite cpcSite, Guid tenantId)
	{
		Guid siteSubscriptionId = ((cpcSite.SiteSubscription == null) ? Guid.Empty : cpcSite.SiteSubscription.Id.Id);
		using SPReliabilityMonitor monitor = new SPReliabilityMonitor("CustomClassification.SharePoint.DeleteDefinitionFromSearch", TaggingUtilities.ReserveTag(18633562u), TaggingUtilities.ReserveTag(18633563u), TaggingUtilities.ReserveTag(18633564u), siteSubscriptionID: siteSubscriptionId, userLogin: string.Empty, startCounter: null, successCounter: null, logType: (SPLogType)1);
		SPWeb rootWeb = cpcSite.RootWeb;
		ExecuteOperationOnSearchFarm(monitor, cpcSite, rootWeb, CustomSensitiveTypesSyncOperation.Delete, null, delegate(SearchServiceApplicationProxy ssaProxy)
		{
			ssaProxy.DeleteCustomSensitiveTypeDefinition(siteSubscriptionId);
		});
	}

	private static void ExecuteOperationOnSearchFarm(SPReliabilityMonitor monitor, SPSite cpcSite, SPWeb cpcWeb, CustomSensitiveTypesSyncOperation operation, string fileId, Action<SearchServiceApplicationProxy> actionCallback)
	{
		CustomSensitiveTypesSyncOperationStatus? operationStatus = GetOperationStatus(cpcWeb.GetProperty((object)"customclassificationsynctosearchlaststatus") as string);
		if (operationStatus.HasValue)
		{
			CustomSensitiveTypesSyncOperationStatus? customSensitiveTypesSyncOperationStatus = operationStatus;
			if ((customSensitiveTypesSyncOperationStatus.GetValueOrDefault() != CustomSensitiveTypesSyncOperationStatus.None || !customSensitiveTypesSyncOperationStatus.HasValue) && operationStatus != CustomSensitiveTypesSyncOperationStatus.Succeeded)
			{
				DateTime? dateTime = cpcWeb.GetProperty((object)"customclassificationsynctosearchlastutc") as DateTime?;
				CustomSensitiveTypesSyncOperation? customSensitiveTypesSyncOperation = cpcWeb.GetProperty((object)"customclassificationsynctosearchlastop") as CustomSensitiveTypesSyncOperation?;
				string text = cpcWeb.GetProperty((object)"customclassificationsynctosearchlastfileid") as string;
				ULS.SendTraceTag(18633565u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Last attempt on Custom sensitive types syncing to search farm failed. Now start a new operation. [LastOp:{0}, LastOpTime:{1}, LastOpStatus:{2}, LastOpFileId:{3}, NewOp:{4}, NewOpFileId:{5}]", customSensitiveTypesSyncOperation, dateTime.HasValue ? dateTime.Value.ToString("O", CultureInfo.InvariantCulture) : "NoValue", operationStatus.Value, text, operation, fileId);
			}
		}
		cpcWeb.SetProperty((object)"customclassificationsynctosearchlastop", (object)operation.ToString());
		cpcWeb.SetProperty((object)"customclassificationsynctosearchlastutc", (object)DateTime.UtcNow);
		cpcWeb.SetProperty((object)"customclassificationsynctosearchlaststatus", (object)CustomSensitiveTypesSyncOperationStatus.Prepare.ToString());
		cpcWeb.SetProperty((object)"customclassificationsynctosearchlastfileid", (object)fileId);
		SearchServiceApplicationProxy searchApplicationProxy = Microsoft.Office.DocumentManagement.CommonUtility.GetSearchApplicationProxy(cpcSite);
		if ((SPPersistedObject)(object)searchApplicationProxy == (SPPersistedObject)null)
		{
			cpcWeb.SetProperty((object)"customclassificationsynctosearchlaststatus", (object)CustomSensitiveTypesSyncOperationStatus.Failed.ToString());
			cpcWeb.Update();
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18633566u), "SearchServiceApplication proxy returned null.");
			throw new InvalidOperationException("SearchServiceApplication proxy returned null.");
		}
		cpcWeb.SetProperty((object)"customclassificationsynctosearchlaststatus", (object)CustomSensitiveTypesSyncOperationStatus.Started.ToString());
		try
		{
			actionCallback(searchApplicationProxy);
			cpcWeb.SetProperty((object)"customclassificationsynctosearchlaststatus", (object)CustomSensitiveTypesSyncOperationStatus.Succeeded.ToString());
			monitor.Success();
		}
		catch (Exception ex)
		{
			cpcWeb.SetProperty((object)"customclassificationsynctosearchlaststatus", (object)CustomSensitiveTypesSyncOperationStatus.Failed.ToString());
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18633567u), ex);
			throw;
		}
		finally
		{
			cpcWeb.Update();
		}
	}

	private static CustomSensitiveTypesSyncOperationStatus? GetOperationStatus(string statusString)
	{
		if (string.IsNullOrWhiteSpace(statusString))
		{
			return null;
		}
		if (Enum.TryParse<CustomSensitiveTypesSyncOperationStatus>(statusString, out var result))
		{
			return result;
		}
		return null;
	}
}
