using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;

internal class SubscriberImport : IDisposable
{
	private const string SiteHasExpirationPolicyKey = "dlc_siteHasExpirationPolicy";

	private const string SiteHasPolicyKey = "dlc_siteHasPolicy";

	private const string PolicyChangesBagNameSpace = "microsoft.office.server.policy.changes";

	private StringCollection dirtyPolicyItemIds;

	private static string PolicyItemsXPath = "descendant::p:PolicyItems/descendant::p:PolicyItem";

	private static string PolicyItemXPathFormat = "descendant::p:PolicyItems/descendant::p:PolicyItem[@featureId=\"{0}\"]";

	private SPSite targetSite;

	private TaxonomySession session;

	private TermStore termStore;

	private bool pushdown;

	private SyndicationResult result;

	private Dictionary<Guid, Dictionary<SPContentTypeId, bool>> preexistingSharedCTIds;

	private bool isContentTypePreviousReadOnly;

	private PackageInfo packageInfo;

	private bool needToMarkSiteAsHavingExpirationPolicy;

	private bool SiteHasExpirationPolicy
	{
		get
		{
			object obj = ((StringDictionary)(object)RootWeb.Properties)["dlc_siteHasExpirationPolicy"];
			if (obj != null)
			{
				return 0 == CaseInsensitiveComparer.DefaultInvariant.Compare(bool.TrueString, obj);
			}
			return false;
		}
	}

	private SPWeb RootWeb => targetSite.RootWeb;

	private SPSite ContextSite { get; set; }

	private PackageInfo PackageInfo
	{
		get
		{
			return packageInfo;
		}
		set
		{
			packageInfo = value;
		}
	}

	internal SubscriberImport(SPSite site, TaxonomySession session, TermStore termStore, bool shouldPushdown, Dictionary<Guid, Dictionary<SPContentTypeId, bool>> existingSharedCTIds, SyndicationResult result)
	{
		targetSite = site;
		ContextSite = site;
		this.session = session;
		this.termStore = termStore;
		pushdown = shouldPushdown;
		preexistingSharedCTIds = existingSharedCTIds;
		this.result = result;
		needToMarkSiteAsHavingExpirationPolicy = false;
	}

	internal void Import(PackageInfo package, ref bool needToMarkSiteHavingExpirationPolicy)
	{
		RefreshSite();
		if (!(package.PackageType == HubConstants.TypeIdContentType))
		{
			PrimeImport(package, (SPIncludeSecurity)0, retainObjectIdentity: false, isContentType: false);
		}
		else
		{
			ImportContentType(package);
		}
		needToMarkSiteHavingExpirationPolicy = needToMarkSiteAsHavingExpirationPolicy;
	}

	internal void UnshareContentType(string contentTypeIdString)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		RefreshSite();
		result.Status = SyndicationStatus.ContentTypeUnsharing;
		SPContentType contentType = GetContentType(contentTypeIdString);
		if (contentType != null)
		{
			result.ObjectName = contentType.Name;
			bool previousReadOnlyValue = false;
			Dictionary<SPContentTypeId, bool> dictionary = null;
			if (preexistingSharedCTIds.ContainsKey(termStore.Id))
			{
				dictionary = preexistingSharedCTIds[termStore.Id];
			}
			if (dictionary != null && dictionary.ContainsKey(contentType.Id))
			{
				previousReadOnlyValue = dictionary[contentType.Id];
			}
			UnshareContentType(contentType, previousReadOnlyValue);
		}
	}

	internal static void UnshareContentType(SPContentType contentType, bool previousReadOnlyValue)
	{
		bool flag = false;
		if (contentType.XmlDocuments["Microsoft.SharePoint.Taxonomy.ContentTypeSync"] != null)
		{
			contentType.XmlDocuments.Delete("Microsoft.SharePoint.Taxonomy.ContentTypeSync");
			flag = true;
		}
		if (contentType.ReadOnly && !previousReadOnlyValue)
		{
			contentType.ReadOnly = false;
			flag = true;
		}
		if (flag)
		{
			contentType.Update();
		}
	}

	private void PrimeImport(PackageInfo package, SPIncludeSecurity includeSecurity, bool retainObjectIdentity, bool isContentType)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		if (isContentType)
		{
			result.Status = SyndicationStatus.ImportingContentType;
		}
		else
		{
			result.Status = SyndicationStatus.ImportingNonContentType;
		}
		string text = null;
		string baseFileName = null;
		bool flag = !string.IsNullOrEmpty(package.LocalFolderPath);
		if (flag)
		{
			text = package.LocalFolderPath;
		}
		else
		{
			FileInfo fileInfo = new FileInfo(package.LocalFilePath);
			text = fileInfo.DirectoryName;
			baseFileName = fileInfo.Name;
		}
		try
		{
			PackageInfo = package;
			if (isContentType && flag)
			{
				ImportStarted(package.LocalFolderPath);
			}
			SPImportSettings val = new SPImportSettings();
			((SPDeploymentSettings)val).SiteUrl = targetSite.Url;
			((SPDeploymentSettings)val).FileCompression = !flag;
			((SPDeploymentSettings)val).FileLocation = text;
			((SPDeploymentSettings)val).BaseFileName = baseFileName;
			((SPDeploymentSettings)val).IncludeSecurity = includeSecurity;
			val.RetainObjectIdentity = retainObjectIdentity;
			SPImport val2 = new SPImport(val);
			try
			{
				if (isContentType && !flag)
				{
					((SPDeployment)val2).Started += ImportStarted;
				}
				((SPDeployment)val2).Error += ImportError;
				((SPDeployment)val2).Run();
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (ContentTypeSyndicationException ex)
		{
			ULS.SendTraceTag(947483502u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Syndication pre-import check failed on site '{0}': '{1}' ", targetSite.Url, ex.Message);
			throw;
		}
		finally
		{
			PackageInfo = null;
		}
	}

	private void ImportError(object sender, SPDeploymentErrorEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected I4, but got Unknown
		SPDeploymentErrorType errorType = e.ErrorType;
		SyndicationMessageType messageType;
		switch (errorType - -1)
		{
		case 0:
		case 1:
			messageType = SyndicationMessageType.Error;
			break;
		case 2:
			messageType = SyndicationMessageType.Warning;
			break;
		default:
			messageType = SyndicationMessageType.Information;
			break;
		}
		ULS.SendTraceTag(1731291702u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Received an error message from import: {0}. The recommendation is: {1}", e.ErrorMessage, e.Recommendation);
		result.AddMessage(messageType, e.ErrorMessage);
	}

	private void ImportWorkflowAssociations(ContentTypeInfo contentTypeInfo)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		ULS.SendTraceTag(1667774003u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Importing workflow associations");
		if (contentTypeInfo.WorkflowAssociations.Count > 0)
		{
			SPContentType contentType = GetContentType(contentTypeInfo.Id);
			if (contentType != null)
			{
				bool flag = false;
				List<string> list = new List<string>();
				foreach (SPWorkflowAssociation item in (SPBaseCollection)contentType.WorkflowAssociations)
				{
					SPWorkflowAssociation val = item;
					list.Add(val.Name);
				}
				StringEnumerator enumerator2 = contentTypeInfo.WorkflowAssociations.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						string current = enumerator2.Current;
						flag = ImportWorkflowAssociation(current, contentType, out var workflowAssociationName) || flag;
						string text = list.Find((string waname) => 0 == string.Compare(waname, workflowAssociationName, ignoreCase: true, RootWeb.Locale));
						if (!string.IsNullOrEmpty(text))
						{
							list.Remove(text);
						}
					}
				}
				finally
				{
					if (enumerator2 is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
				if (list.Count > 0)
				{
					foreach (string item2 in list)
					{
						SPWorkflowAssociation associationByName = contentType.WorkflowAssociations.GetAssociationByName(item2, RootWeb.Locale);
						if (associationByName != null)
						{
							contentType.WorkflowAssociations.Remove(associationByName);
							flag = true;
						}
					}
				}
				if (flag && pushdown)
				{
					ULS.SendTraceTag(1667774004u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Start to UpdateWorkflowAssociationsOnChildren");
					try
					{
						contentType.UpdateWorkflowAssociationsOnChildren(false, true, true, true);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1667774005u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, ex.Message);
						result.AddMessage(SyndicationMessageType.Error, ex.Message);
					}
					ULS.SendTraceTag(1667774006u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Finished UpdateWorkflowAssociationsOnChildren.");
				}
			}
			else
			{
				ULS.SendTraceTag(1667774007u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "No content type {0} can be found for the workflow associations.", contentTypeInfo.Name);
			}
		}
		else
		{
			ULS.SendTraceTag(1667774008u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "No workflow association for the imported content type is found");
		}
		ULS.SendTraceTag(1667774009u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Imported workflow associations");
	}

	private bool ImportWorkflowAssociation(string workflowAssociationXml, SPContentType targetContentType, out string workflowAssociationName)
	{
		bool flag = false;
		workflowAssociationName = null;
		bool templateExists = false;
		SPWorkflowAssociation val = LoadWorkflowAssociation(workflowAssociationXml, out templateExists);
		if (templateExists)
		{
			ULS.SendTraceTag(1667774049u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Found the workflow template {0} for the workflow association {1}", val.BaseId.ToString(), val.Name);
			workflowAssociationName = val.Name;
			SPWorkflowAssociation associationByName = targetContentType.WorkflowAssociations.GetAssociationByName(val.Name, CultureInfo.InvariantCulture);
			if (associationByName != null)
			{
				if (IsDifferentWorkflowAssociation(associationByName, val))
				{
					ULS.SendTraceTag(1667774050u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Updating the workflow association {0} for content type {1}", val.Name, targetContentType.Name);
					targetContentType.WorkflowAssociations.Update(val);
					flag = true;
				}
				else
				{
					ULS.SendTraceTag(1667774051u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "The workflow association {0} for content type {1} does not need to be updated", val.Name, targetContentType.Name);
				}
			}
			else
			{
				ULS.SendTraceTag(1667774052u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Adding the workflow association {0} for content type {1}", val.Name, targetContentType.Name);
				targetContentType.WorkflowAssociations.Add(val);
				flag = true;
			}
		}
		else
		{
			result.AddMessage(SyndicationMessageType.Error, Resources.GetFormattedString("ErrorNoWorkflowTemplate", val.Name, targetContentType.Name, val.BaseId.ToString()));
			ULS.SendTraceTag(1667774053u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Could not find the workflow template {0} for the workflow association {1}", val.BaseId.ToString(), val.Name);
		}
		return flag;
	}

	private SPWorkflowAssociation LoadWorkflowAssociation(string workflowAssociationXml, out bool templateExists)
	{
		SPWorkflowAssociation val = SPWorkflowAssociation.ImportFromXml(RootWeb, workflowAssociationXml);
		templateExists = DoesTemplateExist(val.BaseId);
		if (!templateExists)
		{
			OOBWorkflow.TemplateType templateTypeFromBaseId = OOBWorkflow.GetTemplateTypeFromBaseId(val.BaseId);
			if (templateTypeFromBaseId != OOBWorkflow.TemplateType.Unknown)
			{
				Guid templateBaseId = OOBWorkflow.GetTemplateBaseId(RootWeb, templateTypeFromBaseId);
				if (templateBaseId != val.BaseId)
				{
					string text = workflowAssociationXml.Replace(val.BaseId.ToString(), templateBaseId.ToString());
					templateExists = DoesTemplateExist(templateBaseId);
					if (templateExists)
					{
						val = SPWorkflowAssociation.ImportFromXml(RootWeb, text);
					}
				}
			}
		}
		return val;
	}

	private bool DoesTemplateExist(Guid baseId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		bool flag = false;
		foreach (SPWorkflowTemplate item in (SPBaseCollection)RootWeb.WorkflowTemplates)
		{
			SPWorkflowTemplate val = item;
			if (baseId == val.Id)
			{
				flag = true;
				break;
			}
		}
		return flag;
	}

	private static bool IsDifferentWorkflowAssociation(SPWorkflowAssociation workflowAssociation1, SPWorkflowAssociation workflowAssociation2)
	{
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		return workflowAssociation1.BaseId != workflowAssociation2.BaseId || workflowAssociation1.AllowAsyncManualStart != workflowAssociation2.AllowAsyncManualStart || workflowAssociation1.AllowManual != workflowAssociation2.AllowManual || string.Compare(workflowAssociation1.AssociationData, workflowAssociation2.AssociationData, StringComparison.Ordinal) != 0 || workflowAssociation1.AutoCleanupDays != workflowAssociation2.AutoCleanupDays || workflowAssociation1.AutoStartChange != workflowAssociation2.AutoStartChange || workflowAssociation1.AutoStartCreate != workflowAssociation2.AutoStartCreate || workflowAssociation1.CompressInstanceData != workflowAssociation2.CompressInstanceData || string.Compare(workflowAssociation1.Description, workflowAssociation2.Description, StringComparison.Ordinal) != 0 || workflowAssociation1.Enabled != workflowAssociation2.Enabled || workflowAssociation1.GloballyEnabled != workflowAssociation2.GloballyEnabled || string.Compare(workflowAssociation1.HistoryListTitle, workflowAssociation2.HistoryListTitle, StringComparison.Ordinal) != 0 || workflowAssociation1.IsDeclarative != workflowAssociation2.IsDeclarative || workflowAssociation1.LockItem != workflowAssociation2.LockItem || workflowAssociation1.MarkedForDelete != workflowAssociation2.MarkedForDelete || workflowAssociation1.PermissionsManual != workflowAssociation2.PermissionsManual || workflowAssociation1.StatusColumn != workflowAssociation2.StatusColumn || string.Compare(workflowAssociation1.TaskListTitle, workflowAssociation2.TaskListTitle, StringComparison.Ordinal) != 0;
	}

	private void ImportStarted(object sender, SPDeploymentEventArgs e)
	{
		ImportStarted(e.TempDirectoryPath);
	}

	private ContentTypeInfo ProcessPackage(string folderPath)
	{
		ContentTypeInfo contentTypeInfo = null;
		if (PackageInfo.ContentTypeInfo != null)
		{
			contentTypeInfo = PackageInfo.ContentTypeInfo;
			if (PackageInfo.IsValidPackageVersion(RootWeb))
			{
				contentTypeInfo.Refresh(RootWeb, folderPath, pushdown, termStore.Id, isContentTypePreviousReadOnly);
			}
		}
		else
		{
			contentTypeInfo = ContentTypeInfo.GenerateContentTypeInfo(folderPath, RootWeb, pushdown, termStore.Id, isContentTypePreviousReadOnly);
			PackageInfo.EnsurePackageVersion(folderPath);
			PackageInfo.SetLocalFolderPath();
			DirectoryInfo directoryInfo = new DirectoryInfo(folderPath);
			FileInfo[] files = directoryInfo.GetFiles();
			foreach (FileInfo fileInfo in files)
			{
				string destFileName = Path.Combine(PackageInfo.LocalFolderPath, fileInfo.Name);
				fileInfo.CopyTo(destFileName);
			}
			PackageInfo.ContentTypeInfo = contentTypeInfo;
		}
		return contentTypeInfo;
	}

	private void ImportStarted(string folderPath)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1667774056u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Pre-import validation");
		ContentTypeInfo contentTypeInfo = ProcessPackage(folderPath);
		result.ObjectName = contentTypeInfo.Name;
		SyndicationStatus status = result.Status;
		result.Status = SyndicationStatus.PreCheck;
		PackageInfo.ValidatePackageVersion(RootWeb);
		PreCheckFeatures(contentTypeInfo, folderPath);
		PreCheckContentType(contentTypeInfo);
		PrecheckField(contentTypeInfo);
		result.Status = status;
		SPContentType val = null;
		try
		{
			val = GetContentType(contentTypeInfo.Id);
		}
		catch (ArgumentException)
		{
			val = null;
		}
		if (val != null && val.ReadOnly != contentTypeInfo.IsReadOnly)
		{
			val.ReadOnly = contentTypeInfo.IsReadOnly;
			val.Update();
		}
		if (contentTypeInfo.PolicyXml != null)
		{
			ExtractDirtyPolicyItems(contentTypeInfo.PolicyXml, val);
		}
		ULS.SendTraceTag(1667774057u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Finished pre-import validation");
	}

	private void ImportContentType(PackageInfo package)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		string packageId = package.PackageId;
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector(packageId);
		Dictionary<SPContentTypeId, bool> dictionary = null;
		dictionary = ((!preexistingSharedCTIds.ContainsKey(termStore.Id)) ? new Dictionary<SPContentTypeId, bool>() : preexistingSharedCTIds[termStore.Id]);
		bool flag = dictionary.ContainsKey(val);
		isContentTypePreviousReadOnly = false;
		if (!flag)
		{
			isContentTypePreviousReadOnly = GetReadOnlyValue(packageId);
		}
		else
		{
			isContentTypePreviousReadOnly = dictionary[val];
		}
		PrimeImport(package, (SPIncludeSecurity)0, retainObjectIdentity: false, isContentType: true);
		result.Status = SyndicationStatus.SiteRefreshing;
		RefreshSite();
		result.Status = SyndicationStatus.WorkflowImporting;
		ImportWorkflowAssociations(package.ContentTypeInfo);
		result.Status = SyndicationStatus.ContentTypePolicyDirtyBagUpdating;
		UpdatePolicyDirtyBag(packageId);
		if (SyndicationUtility.ShouldCheckDocIdFeature(val))
		{
			UpdateCtForDocId(val, package);
		}
		if (SyndicationUtility.ShouldCheckDocsetFeature(val, targetSite))
		{
			ScheduleDocscetUpdate(val, package);
		}
		if (!flag)
		{
			dictionary[val] = isContentTypePreviousReadOnly;
		}
		result.Status = SyndicationStatus.ContentTypeSealing;
		MakesContentTypeReadOnly(packageId);
	}

	private void ScheduleDocscetUpdate(SPContentTypeId ctid, PackageInfo package)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (package.DocSetTemplateType != null)
			{
				package.DocSetTemplateType.InvokeMember("UpdateSyndicatedCt", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy | BindingFlags.InvokeMethod, null, null, new object[3] { targetSite, ctid, pushdown }, CultureInfo.InvariantCulture);
				ULS.SendTraceTag(1731295849u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "Document Set Template Update on Syndicated Site Scheduled");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1835429430u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, ex.ToString());
		}
	}

	private void UpdateCtForDocId(SPContentTypeId ctid, PackageInfo package)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			bool flag = FeatureUtility.IsDocIdAssignmentEnabled(targetSite);
			bool flag2 = false;
			SPContentType contentType = GetContentType(ctid);
			foreach (SPEventReceiverDefinition item in (SPBaseCollection)contentType.EventReceivers)
			{
				SPEventReceiverDefinition val = item;
				if (val.Class == "Microsoft.Office.DocumentManagement.Internal.DocIdHandler")
				{
					flag2 = true;
					break;
				}
			}
			if (flag != flag2 && package.DocIdEnableWorkItemJobDefinitionType != null)
			{
				package.DocIdEnableWorkItemJobDefinitionType.InvokeMember("UpdateSyndicatedCt", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy | BindingFlags.InvokeMethod, null, null, new object[4] { targetSite, ctid, flag, pushdown }, CultureInfo.InvariantCulture);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1835429431u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, ex.ToString());
			result.AddMessage(SyndicationMessageType.Error, Resources.GetString("ErrorMissingDocIdFeature"));
		}
	}

	private void PreCheckFeatures(ContentTypeInfo info, string folderPath)
	{
		PreCheckFeature(info.FeatureId);
		string text = Path.Combine(folderPath, "Requirements.xml");
		FileInfo fileInfo = new FileInfo(text);
		List<Guid> list = new List<Guid>();
		if (fileInfo.Exists)
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(text))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XPathNavigator xPathNavigator = xmlDocument.CreateNavigator();
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xPathNavigator.NameTable);
			xmlNamespaceManager.AddNamespace("rm", "urn:deployment-requirements-schema");
			XPathNodeIterator xPathNodeIterator = xPathNavigator.Select("/rm:Requirements/rm:Requirement", xmlNamespaceManager);
			while (xPathNodeIterator.MoveNext())
			{
				string attribute = xPathNodeIterator.Current.GetAttribute("Id", "");
				Guid item = new Guid(attribute);
				list.Add(item);
			}
		}
		foreach (Guid item2 in list)
		{
			PreCheckFeature(item2);
		}
	}

	private void PreCheckFeature(Guid featureId)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected I4, but got Unknown
		if (!(featureId != Guid.Empty))
		{
			return;
		}
		bool flag = false;
		SPFarm local = SPFarm.Local;
		SPFeatureDefinition val = null;
		try
		{
			val = local.FeatureDefinitions[featureId];
		}
		catch (ArgumentNullException)
		{
			val = null;
		}
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			SPFeatureScope scope = val.Scope;
			switch ((int)scope)
			{
			case 0:
				flag = SPWebService.ContentService.Features[featureId] != null;
				break;
			case 1:
				flag = targetSite.WebApplication.Features[featureId] != null;
				break;
			case 2:
				flag = targetSite.Features[featureId] != null;
				break;
			case 3:
				flag = RootWeb.Features[featureId] != null;
				break;
			}
		}
		if (!flag)
		{
			string text = null;
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
			{
				text = val.GetTitle(CultureInfo.CurrentCulture);
			}
			if (string.IsNullOrEmpty(text))
			{
				text = featureId.ToString();
			}
			throw new ContentTypeSyndicationException(SyndicationStatus.PreCheck, Resources.GetFormattedString("ErrorPreCheckFeatureNotExisting", result.ObjectName, text));
		}
	}

	private void PreCheckContentType(ContentTypeInfo info)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		SPContentType val = RootWeb.ContentTypes[info.Id];
		if (val == null)
		{
			if (RootWeb.ContentTypes[info.Name] != null)
			{
				text = Resources.GetFormattedString("ErrorPreCheckContentTypeNameConflict", info.Name);
			}
		}
		else
		{
			Guid guid = Guid.Empty;
			foreach (KeyValuePair<Guid, Dictionary<SPContentTypeId, bool>> preexistingSharedCTId in preexistingSharedCTIds)
			{
				if (preexistingSharedCTId.Value == null)
				{
					continue;
				}
				foreach (SPContentTypeId key in preexistingSharedCTId.Value.Keys)
				{
					if (key == info.Id)
					{
						guid = preexistingSharedCTId.Key;
						break;
					}
				}
				if (guid != Guid.Empty)
				{
					break;
				}
			}
			if (guid != Guid.Empty && guid != termStore.Id)
			{
				string text2 = null;
				TermStore item = session.TermStores.GetItem(guid);
				text2 = ((item == null) ? guid.ToString() : item.Name);
				ULS.SendTraceTag(2623254u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Content type '{0}' has been published from both service application '{1}' and '{2}'. The one from '{2}' will overwrite the one from '{1}'.", info.Name, text2, termStore.Name);
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			throw new ContentTypeSyndicationException(SyndicationStatus.PreCheck, text);
		}
	}

	private void PrecheckField(ContentTypeInfo info)
	{
		string text = null;
		foreach (KeyValuePair<Guid, string> item in info.FieldInfo)
		{
			SPField val = null;
			try
			{
				val = RootWeb.Fields[item.Key];
			}
			catch (ArgumentException)
			{
				val = null;
			}
			if (val != null)
			{
				continue;
			}
			try
			{
				val = RootWeb.Fields.GetFieldByInternalName(item.Value);
				if (val != null)
				{
					text = Resources.GetFormattedString("ErrorPreCheckFieldNameConflict", item.Value);
					break;
				}
			}
			catch (ArgumentException)
			{
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			throw new ContentTypeSyndicationException(SyndicationStatus.PreCheck, text);
		}
	}

	private bool GetReadOnlyValue(string contentTypeIdString)
	{
		SPContentType contentType = GetContentType(contentTypeIdString);
		bool flag = false;
		if (contentType != null)
		{
			flag = contentType.ReadOnly;
		}
		return flag;
	}

	private void MakesContentTypeReadOnly(string contentTypeIdString)
	{
		SPContentType contentType = GetContentType(contentTypeIdString);
		if (contentType != null && !contentType.ReadOnly)
		{
			contentType.ReadOnly = true;
			contentType.Update();
		}
	}

	private SPContentType GetContentType(string contentTypeIdString)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeId contentTypeId = default(SPContentTypeId);
		((SPContentTypeId)(ref contentTypeId))._002Ector(contentTypeIdString);
		return GetContentType(contentTypeId);
	}

	private SPContentType GetContentType(SPContentTypeId contentTypeId)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return RootWeb.ContentTypes[contentTypeId];
	}

	private void ExtractDirtyPolicyItems(XPathNavigator hubPolicyXml, SPContentType targetContentType)
	{
		if (hubPolicyXml == null)
		{
			return;
		}
		dirtyPolicyItemIds = new StringCollection();
		StringCollection hubPolicyItemIDs = new StringCollection();
		XmlDocument xmlDocument = null;
		XmlDocument xmlDocument2 = null;
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(hubPolicyXml.NameTable);
		xmlNamespaceManager.AddNamespace("p", "office.server.policy");
		xmlNamespaceManager.AddNamespace("dp", "microsoft.office.server.policy.changes");
		XPathNodeIterator xPathNodeIterator = hubPolicyXml.Select(PolicyItemsXPath, xmlNamespaceManager);
		bool flag = xPathNodeIterator != null && xPathNodeIterator.Count > 0;
		if (flag && !SiteHasExpirationPolicy)
		{
			needToMarkSiteAsHavingExpirationPolicy = true;
		}
		if (targetContentType != null)
		{
			string text = targetContentType.XmlDocuments["office.server.policy"];
			if (!string.IsNullOrEmpty(text))
			{
				xmlDocument = new XmlDocument();
				using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			string text2 = targetContentType.XmlDocuments["microsoft.office.server.policy.changes"];
			if (!string.IsNullOrEmpty(text2))
			{
				xmlDocument2 = new XmlDocument();
				using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(text2)))
				{
					xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument2.Load(xmlTextReader2);
				}
				foreach (XmlNode childNode in xmlDocument2.DocumentElement.ChildNodes)
				{
					dirtyPolicyItemIds.Add(childNode.LocalName);
				}
			}
		}
		if (flag)
		{
			ComparePolicyItems(xPathNodeIterator, xmlDocument, xmlNamespaceManager, ref hubPolicyItemIDs);
		}
		if (xmlDocument == null)
		{
			return;
		}
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes(PolicyItemsXPath, xmlNamespaceManager);
		if (xmlNodeList == null || xmlNodeList.Count <= 0)
		{
			return;
		}
		foreach (XmlNode item in xmlNodeList)
		{
			string value = item.Attributes["featureId"].Value;
			if (!dirtyPolicyItemIds.Contains(value) && !hubPolicyItemIDs.Contains(value))
			{
				dirtyPolicyItemIds.Add(value);
			}
		}
	}

	private void ComparePolicyItems(XPathNodeIterator hubPolicyItems, XmlDocument targetPolicyXml, XmlNamespaceManager nsmgr, ref StringCollection hubPolicyItemIDs)
	{
		if (hubPolicyItems == null || hubPolicyItems.Count <= 0)
		{
			return;
		}
		while (hubPolicyItems.MoveNext())
		{
			string attribute = hubPolicyItems.Current.GetAttribute("featureId", "");
			hubPolicyItemIDs.Add(attribute);
			string attribute2 = hubPolicyItems.Current.GetAttribute("UniqueId", "");
			if (dirtyPolicyItemIds.Contains(attribute))
			{
				continue;
			}
			bool flag = false;
			if (targetPolicyXml != null)
			{
				XmlNode xmlNode = targetPolicyXml.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, PolicyItemXPathFormat, new object[1] { attribute }), nsmgr);
				if (xmlNode != null)
				{
					XmlAttribute xmlAttribute = xmlNode.Attributes["UniqueId"];
					string text = ((xmlAttribute == null) ? string.Empty : xmlAttribute.Value);
					Guid guid = (string.IsNullOrEmpty(attribute2) ? Guid.Empty : new Guid(attribute2));
					Guid value = (string.IsNullOrEmpty(text) ? Guid.Empty : new Guid(text));
					flag = guid.CompareTo(value) != 0;
				}
				else
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				dirtyPolicyItemIds.Add(attribute);
			}
		}
	}

	private void UpdatePolicyDirtyBag(string objectId)
	{
		if (string.IsNullOrEmpty(objectId))
		{
			return;
		}
		SPContentType contentType = GetContentType(objectId);
		if (contentType == null)
		{
			ULS.SendTraceTag(959870577u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Policy Syndication failed. Target content type with id {0} does not exist in {1}", objectId, targetSite.Url);
			return;
		}
		bool flag = false;
		string xml = "<PolicyDirtyBag xmlns='microsoft.office.server.policy.changes' />";
		XmlDocument xmlDocument = null;
		string text = contentType.XmlDocuments["microsoft.office.server.policy.changes"];
		xmlDocument = (string.IsNullOrEmpty(text) ? CommonUtilities.LoadXml(xml) : CommonUtilities.LoadXml(text));
		if (dirtyPolicyItemIds != null && dirtyPolicyItemIds.Count > 0)
		{
			StringEnumerator enumerator = dirtyPolicyItemIds.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					XmlNode xmlNode = GetPolicyFeatureNode(xmlDocument, current);
					if (xmlNode == null)
					{
						xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, current, "microsoft.office.server.policy.changes");
						xmlDocument.DocumentElement.AppendChild(xmlNode);
						flag = true;
					}
					XmlAttribute xmlAttribute = xmlNode.Attributes["op"];
					if (xmlAttribute == null)
					{
						xmlAttribute = xmlDocument.CreateAttribute("op");
						xmlNode.Attributes.Append(xmlAttribute);
						xmlAttribute.Value = "Change";
						flag = true;
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
		XmlNodeList childNodes = xmlDocument.DocumentElement.ChildNodes;
		checked
		{
			for (int num = childNodes.Count - 1; num >= 0; num--)
			{
				XmlNode xmlNode2 = childNodes[num];
				if (dirtyPolicyItemIds == null || !dirtyPolicyItemIds.Contains(xmlNode2.LocalName))
				{
					xmlDocument.DocumentElement.RemoveChild(xmlNode2);
					flag = true;
				}
			}
			if (flag)
			{
				ULS.SendTraceTag(959870578u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Policy Syndication: Updating Target content type dirty bag: {0} in {1}", contentType.Name, targetSite.Url);
				contentType.XmlDocuments.Delete("microsoft.office.server.policy.changes");
				contentType.XmlDocuments.Add(xmlDocument);
				contentType.UpdateIncludingSealedAndReadOnly(false);
			}
		}
	}

	private XmlNode GetPolicyFeatureNode(XmlDocument policyDirtyItems, string policyFeatureId)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(policyDirtyItems.NameTable);
		xmlNamespaceManager.AddNamespace("policy", "microsoft.office.server.policy.changes");
		XmlNode xmlNode = policyDirtyItems.SelectSingleNode("//policy:" + policyFeatureId, xmlNamespaceManager);
		if (xmlNode == null)
		{
			xmlNode = policyDirtyItems.SelectSingleNode("descendant::" + policyFeatureId);
		}
		return xmlNode;
	}

	private void RefreshSite()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		Guid iD = targetSite.ID;
		CloseTargetSite();
		targetSite = new SPSite(iD);
	}

	private void CloseTargetSite()
	{
		if (targetSite != null && targetSite != ContextSite)
		{
			targetSite.Close();
			targetSite.Dispose();
			targetSite = null;
		}
	}

	public void Dispose()
	{
		CloseTargetSite();
		GC.SuppressFinalize(this);
	}
}
