using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.Workflow.Feature;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class WorkflowFeatureReceiver : SPFeatureReceiver
{
	private const string displayNameNoCodePublic = "wfpub";

	private const string folderCatalogsNoCodePublic = "_catalogs/wfpub";

	private const string reviewPublishingWFFeatureIdInvariant = "19F5F68E-1B92-4a02-B04D-61810EAD";

	internal static readonly Guid DlcOffWfCommonFeatureId = new Guid("C9C9515D-E4E2-4001-9050-74F980F93160");

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		FormsService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<FormsService>("");
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			return;
		}
		SPFeatureProperty val = properties.Definition.Properties["DeclarativeWorkflows"];
		if (val != null)
		{
			string value2 = val.Value;
			string[] array = value2.Split(new string[1] { ";#" }, StringSplitOptions.RemoveEmptyEntries);
			DirectoryInfo directoryInfo = new DirectoryInfo(properties.Definition.RootDirectory);
			string[] array2 = array;
			foreach (string text in array2)
			{
				string[] array3 = text.Split(new string[1] { "," }, StringSplitOptions.RemoveEmptyEntries);
				if (array3.Length == 3)
				{
					string text2 = array3[0];
					string text3 = array3[1];
					string formFolderPath = "_catalogs/wfpub/" + text3;
					string searchPattern = text2 + "_*.xsn";
					FileInfo[] files = directoryInfo.GetFiles(searchPattern);
					string[] array4 = new string[files.Length];
					for (int j = 0; j < array4.Length; j++)
					{
						array4[j] = Path.Combine(files[j].DirectoryName, files[j].Name);
						RegisterFormTemplate(array4[j], formFolderPath, properties.Definition);
					}
				}
			}
		}
		else
		{
			string[] array5 = EnumerateFormTemplates(properties.Definition);
			string[] array6 = array5;
			foreach (string fileName in array6)
			{
				RegisterFormTemplate(fileName, null, properties.Definition);
			}
		}
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		FormsService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<FormsService>("");
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			return;
		}
		SPFeatureProperty val = properties.Definition.Properties["DeclarativeWorkflows"];
		if (val != null)
		{
			string value2 = val.Value;
			string[] array = value2.Split(new string[1] { ";#" }, StringSplitOptions.RemoveEmptyEntries);
			DirectoryInfo directoryInfo = new DirectoryInfo(properties.Definition.RootDirectory);
			string[] array2 = array;
			foreach (string text in array2)
			{
				string[] array3 = text.Split(new string[1] { "," }, StringSplitOptions.RemoveEmptyEntries);
				if (array3.Length != 3)
				{
					continue;
				}
				string text2 = array3[0];
				string searchPattern = text2 + "_*.xsn";
				FileInfo[] files = directoryInfo.GetFiles(searchPattern);
				string[] array4 = new string[files.Length];
				for (int j = 0; j < array4.Length; j++)
				{
					array4[j] = Path.Combine(files[j].DirectoryName, files[j].Name);
					try
					{
						value.FormTemplates.UnregisterFormTemplate(array4[j], properties.Definition);
					}
					catch (InfoPathException)
					{
					}
				}
			}
			return;
		}
		string[] array5 = EnumerateFormTemplates(properties.Definition);
		string[] array6 = array5;
		foreach (string text3 in array6)
		{
			try
			{
				value.FormTemplates.UnregisterFormTemplate(text3, properties.Definition);
			}
			catch (InfoPathException)
			{
			}
		}
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		SPWeb val2 = val.OpenWeb();
		try
		{
			SPFeatureProperty val3 = properties.Definition.Properties["DeclarativeWorkflowFeatures"];
			SPFeatureProperty val4 = properties.Definition.Properties["DeclarativeWorkflows"];
			SPFeatureProperty val5 = properties.Definition.Properties["EnsureRootPublicLibrary"];
			if (val2.Site.UserDefinedWorkflowsEnabled && val2.IsRootWeb)
			{
				if (val3 != null)
				{
					string value = val3.Value;
					List<Guid> languageSpecificFeatureIds = GetLanguageSpecificFeatureIds(val2, value);
					foreach (Guid item in languageSpecificFeatureIds)
					{
						ActivateSiteScopedFeature(val, item);
					}
				}
				else if (val4 != null)
				{
					UpdateDeclarativeWorkflows(val2, properties.Definition, bAllowNewAssociation: true);
				}
				else if (val5 != null)
				{
					EnsureRootPublicLibrary(val2);
				}
			}
			List<Guid> list = new List<Guid>();
			GetNonDeclarativeWorkflowBaseTemplateIds(properties, list);
			if (list.Count > 0)
			{
				AssociateWorkflows(val2, list);
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	internal static void GetNonDeclarativeWorkflowBaseTemplateIds(SPFeatureReceiverProperties properties, List<Guid> workflowBaseTemplateIds)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (workflowBaseTemplateIds == null)
		{
			throw new ArgumentNullException("workflowBaseTemplateIds");
		}
		foreach (SPElementDefinition item2 in (IEnumerable)properties.Definition.GetElementDefinitions(CultureInfo.InvariantCulture))
		{
			SPElementDefinition val = item2;
			if (!(val.ElementType != "Workflow"))
			{
				Guid item = new Guid(val.Id);
				workflowBaseTemplateIds.Add(item);
			}
		}
	}

	internal static List<Guid> GetLanguageSpecificFeatureIds(SPWeb web, string featureIdInvariant)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (featureIdInvariant == null)
		{
			throw new ArgumentNullException("featureIdInvariant");
		}
		List<uint> list = new List<uint>();
		foreach (SPLanguage item2 in (SPBaseCollection)web.RegionalSettings.InstalledLanguages)
		{
			SPLanguage val = item2;
			list.Add((uint)val.LCID);
		}
		List<uint> list2 = new List<uint>();
		if (CaseInsensitiveComparer.DefaultInvariant.Compare(featureIdInvariant, "19F5F68E-1B92-4a02-B04D-61810EAD") == 0)
		{
			list2 = list;
		}
		else
		{
			foreach (SPWebInfo item3 in web.Site.AllWebs.WebsInfo)
			{
				uint language = item3.Language;
				if (!list2.Contains(language) && list.Contains(language))
				{
					list2.Add(language);
				}
			}
		}
		List<Guid> list3 = new List<Guid>();
		foreach (uint item4 in list2)
		{
			string g = featureIdInvariant + string.Format(CultureInfo.InvariantCulture, "{0:X4}", new object[1] { item4 });
			Guid item = new Guid(g);
			list3.Add(item);
		}
		return list3;
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (!val.WebApplication.SharePoint2010WorkflowsEnabled)
		{
			return;
		}
		SPWeb val2 = val.OpenWeb();
		try
		{
			SPFeatureProperty val3 = properties.Definition.Properties["DeclarativeWorkflowFeatures"];
			SPFeatureProperty val4 = properties.Definition.Properties["DeclarativeWorkflows"];
			if (!val2.Site.UserDefinedWorkflowsEnabled || !val2.IsRootWeb)
			{
				return;
			}
			if (val3 != null)
			{
				string value = val3.Value;
				List<Guid> list = new List<Guid>();
				foreach (SPFeature item in (IEnumerable<SPFeature>)val.Features)
				{
					string a = item.DefinitionId.ToString("D").Substring(0, 32);
					if (CaseInsensitiveComparer.DefaultInvariant.Compare(a, value) == 0)
					{
						list.Add(item.DefinitionId);
					}
				}
				{
					foreach (Guid item2 in list)
					{
						DeactivateSiteScopedFeature(val, item2);
					}
					return;
				}
			}
			if (val4 != null)
			{
				UpdateDeclarativeWorkflows(val2, properties.Definition, bAllowNewAssociation: false);
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	internal static void ActivateSiteScopedFeature(SPSite site, Guid featureId)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (Guid.Empty.Equals(featureId))
		{
			throw new ArgumentNullException("featureId");
		}
		SPFeatureCollection features = site.Features;
		if (features.Count <= 0)
		{
			ULS.SendTraceTag(1702244711u, ULSCat.msoulscat_DLC_Workflow, ULSTraceLevel.High, "The site {0} does not have any features.", site.Url);
			ULS.ShipAssertTag(1702244712u, ULSCat.msoulscat_DLC_Workflow, false, "The site does not have any features.");
			return;
		}
		try
		{
			if (features[featureId] == null)
			{
				features.Add(featureId, true);
				ULS.SendTraceTag(1702244713u, ULSCat.msoulscat_DLC_Workflow, ULSTraceLevel.Verbose, "The feature {0} is activated on the site {1}", featureId.ToString(), site.Url);
			}
			else
			{
				ULS.SendTraceTag(1702244714u, ULSCat.msoulscat_DLC_Workflow, ULSTraceLevel.Verbose, "The feature {0} is already activated on the site {1}", featureId.ToString(), site.Url);
			}
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendExceptionTag(1714908787u, ULSCat.msoulscat_DLC_Workflow, ex, "Failed to activate feature {0} on site {1}", featureId.ToString(), site.Url);
		}
	}

	internal static void DeactivateSiteScopedFeature(SPSite site, Guid featureId)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (Guid.Empty.Equals(featureId))
		{
			throw new ArgumentNullException("featureId");
		}
		SPFeatureCollection features = site.Features;
		if (features.Count <= 0)
		{
			ULS.SendTraceTag(1702244715u, ULSCat.msoulscat_DLC_Workflow, ULSTraceLevel.High, "The site {0} does not have any features.", site.Url);
			ULS.ShipAssertTag(1702244716u, ULSCat.msoulscat_DLC_Workflow, false, "The site does not have any features.");
		}
		else if (features[featureId] != null)
		{
			features.Remove(featureId, true);
			ULS.SendTraceTag(1702244717u, ULSCat.msoulscat_DLC_Workflow, ULSTraceLevel.Verbose, "The feature {0} is deactivated on the site {1}", featureId.ToString(), site.Url);
		}
		else
		{
			ULS.SendTraceTag(1702244718u, ULSCat.msoulscat_DLC_Workflow, ULSTraceLevel.Verbose, "The feature {0} is already deactivated on the site {1}", featureId.ToString(), site.Url);
		}
	}

	internal static string[] EnumerateFormTemplates(SPFeatureDefinition featureDef)
	{
		SPFeatureProperty val = featureDef.Properties["RegisterForms"];
		string searchPattern = ((val == null) ? "Forms\\*.xsn" : val.Value);
		DirectoryInfo directoryInfo = new DirectoryInfo(featureDef.RootDirectory);
		string[] array = null;
		try
		{
			FileInfo[] files = directoryInfo.GetFiles(searchPattern);
			array = new string[files.Length];
			for (int i = 0; i < files.Length; i++)
			{
				array[i] = Path.Combine(files[i].DirectoryName, files[i].Name);
			}
		}
		catch (DirectoryNotFoundException)
		{
			array = new string[0];
		}
		return array;
	}

	internal static void RegisterFormTemplate(string fileName, string formFolderPath, SPFeatureDefinition featureDef)
	{
		//IL_0090: Expected O, but got Unknown
		FormsService val = null;
		try
		{
			if (string.IsNullOrEmpty(formFolderPath))
			{
				FormTemplateCollection.RegisterFormTemplate(fileName, featureDef);
			}
			else
			{
				FormTemplateCollection.RegisterFormTemplate(fileName, formFolderPath, featureDef, false);
			}
		}
		catch (ArgumentException)
		{
			if (featureDef.CompatibilityLevel > 0 && featureDef.CompatibilityLevel < 16)
			{
				return;
			}
			try
			{
				if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
				{
					val = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<FormsService>("");
				}
				if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
				{
					val.FormTemplates.UnregisterFormTemplate(fileName, featureDef);
					if (string.IsNullOrEmpty(formFolderPath))
					{
						FormTemplateCollection.RegisterFormTemplate(fileName, featureDef);
					}
					else
					{
						FormTemplateCollection.RegisterFormTemplate(fileName, formFolderPath, featureDef, false);
					}
				}
			}
			catch (ArgumentException)
			{
			}
			catch (InfoPathException)
			{
			}
		}
		catch (InfoPathException ex4)
		{
			InfoPathException ex5 = ex4;
			Console.WriteLine("{0} ({1})", ((Exception)(object)ex5).Message, fileName);
		}
	}

	private static SPDocumentLibrary EnsureRootPublicLibrary(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		SPDocumentLibrary val = null;
		try
		{
			SPList obj = web.Lists["wfpub"];
			return (SPDocumentLibrary)(object)((obj is SPDocumentLibrary) ? obj : null);
		}
		catch (ArgumentException)
		{
			web.Lists.Add("wfpub", "wfpub", "_catalogs/wfpub", (string)null, 122, "100");
			SPList obj2 = web.Lists["wfpub"];
			return (SPDocumentLibrary)(object)((obj2 is SPDocumentLibrary) ? obj2 : null);
		}
	}

	internal static void UpdateDeclarativeWorkflows(SPWeb web, SPFeatureDefinition featureDef, bool bAllowNewAssociation)
	{
		if (web == null || (SPPersistedObject)(object)featureDef == (SPPersistedObject)null)
		{
			return;
		}
		SPFeatureProperty val = featureDef.Properties["DeclarativeWorkflows"];
		if (val == null)
		{
			return;
		}
		string value = val.Value;
		string[] array = value.Split(new string[1] { ";#" }, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split(new string[1] { "," }, StringSplitOptions.RemoveEmptyEntries);
			if (array3.Length != 3)
			{
				continue;
			}
			string text2 = array3[0];
			string text3 = array3[1];
			string text4 = array3[2];
			string s = text4.Substring(33, 4);
			if (!int.TryParse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
			{
				continue;
			}
			string text5 = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, "_catalogs/wfpub/" + text3 + "/" + text2 + "_" + result.ToString(CultureInfo.InvariantCulture) + ".xoml.wfconfig.xml");
			try
			{
				SPListItem listItem = web.GetListItem(text5);
				if (listItem != null)
				{
					SetAllowNewAssociationOnDeclarativeWorkflow(listItem, bAllowNewAssociation);
				}
			}
			catch (Exception ex)
			{
				if (ex is ArgumentException || ex is SPException)
				{
					ULS.SendTraceTag(1702244720u, ULSCat.msoulscat_DLC_Workflow, ULSTraceLevel.High, "Could not allow/disallow new association for {0} due to exception {1}", text5, ex.ToString());
					continue;
				}
				throw;
			}
		}
	}

	private static void AssociateWorkflows(SPWeb web, List<Guid> workflowBaseTemplateIds)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (workflowBaseTemplateIds == null)
		{
			throw new ArgumentNullException("workflowBaseTemplateIds");
		}
		SPContentType ctDocument = web.ContentTypes[SPBuiltInContentTypeId.Document];
		SPContentType ctXmlDocument = web.ContentTypes[SPBuiltInContentTypeId.XMLDocument];
		string text = SPResource.GetString("DefaultWorkflowTaskListName", new object[0]);
		string text2 = SPResource.GetString("DefaultWorkflowHistoryListName", new object[0]);
		bool flag = false;
		bool flag2 = false;
		foreach (Guid workflowBaseTemplateId in workflowBaseTemplateIds)
		{
			if (workflowBaseTemplateId == Guid.Empty)
			{
				continue;
			}
			SPWorkflowTemplate val = web.WorkflowTemplates[workflowBaseTemplateId];
			ULS.ShipAssertTag(946890343u, ULSCat.msoulscat_DLC_Workflow, val != null, "Workflow template could not be found.");
			if (val == null || CaseInsensitiveComparer.DefaultInvariant.Compare(val["AssociateOnActivation"], bool.TrueString) != 0)
			{
				continue;
			}
			SPWorkflowAssociation val2 = ctDocument.WorkflowAssociations.GetAssociationByName(val.Name, web.Locale);
			if (val2 == null)
			{
				val2 = SPWorkflowAssociation.CreateWebContentTypeAssociation(val, val.Name, text, text2);
				val2.AllowManual = true;
				val2.AutoStartCreate = false;
				val2.AutoStartChange = false;
				val2.PermissionsManual = (SPBasePermissions)4;
				val2.ContentTypePushDown = true;
				ctDocument.WorkflowAssociations.Add(val2);
				flag = true;
			}
			else if (val2.BaseId.CompareTo(workflowBaseTemplateId) == 0 && !val2.Enabled)
			{
				val2.Enabled = true;
				ctDocument.WorkflowAssociations.Update(val2);
				flag = true;
			}
			else
			{
				ULS.SendTraceTag(1651995191u, ULSCat.msoulscat_DLC_Workflow, ULSTraceLevel.Medium, "Failed to associate workflow {0} because there is a previous association named workflow {0} on ContentType {1}.", val.Name, ctDocument.Name);
			}
			SPWorkflowAssociation associationByName = ctXmlDocument.WorkflowAssociations.GetAssociationByName(val.Name, web.Locale);
			if (associationByName == null)
			{
				if (val2 != null)
				{
					ctXmlDocument.WorkflowAssociations.Add(val2);
					flag2 = true;
				}
			}
			else if (associationByName.BaseId.CompareTo(workflowBaseTemplateId) == 0 && !associationByName.Enabled)
			{
				associationByName.Enabled = true;
				ctXmlDocument.WorkflowAssociations.Update(associationByName);
				flag2 = true;
			}
			else
			{
				ULS.SendTraceTag(1651995192u, ULSCat.msoulscat_DLC_Workflow, ULSTraceLevel.Medium, "Failed to associate workflow {0} because there is a previous association named workflow {0} on ContentType {1}.", val.Name, ctXmlDocument.Name);
			}
		}
		if (flag)
		{
			ULS.SendWatsonOnExceptionTag(946890344u, ULSCat.msoulscat_DLC_Workflow, null, fRethrowException: false, delegate
			{
				try
				{
					ctDocument.UpdateWorkflowAssociationsOnChildren(false, false, true, false);
				}
				catch (Exception ex)
				{
					if (ex is ThreadAbortException)
					{
						ULS.SendTraceTag(946893417u, ULSCat.msoulscat_DLC_Workflow, ULSTraceLevel.Medium, "Workflow association pushdown was cancelled.");
					}
					else
					{
						if (!(ex is SPException))
						{
							throw;
						}
						ULS.SendTraceTag(1702244721u, ULSCat.msoulscat_DLC_Workflow, ULSTraceLevel.High, "SPException during workflow association pushdown : {0}", ex.ToString());
					}
				}
			}, null, null);
		}
		if (!flag2)
		{
			return;
		}
		ULS.SendWatsonOnExceptionTag(1630890351u, ULSCat.msoulscat_DLC_Workflow, null, fRethrowException: false, delegate
		{
			try
			{
				ctXmlDocument.UpdateWorkflowAssociationsOnChildren(false, false, true, false);
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException)
				{
					ULS.SendTraceTag(1630890352u, ULSCat.msoulscat_DLC_Workflow, ULSTraceLevel.Medium, "Workflow association pushdown was cancelled.");
				}
				else
				{
					if (!(ex is SPException))
					{
						throw;
					}
					ULS.SendTraceTag(1702244722u, ULSCat.msoulscat_DLC_Workflow, ULSTraceLevel.High, "SPException during workflow association pushdown : {0}", ex.ToString());
				}
			}
		}, null, null);
	}

	private static void SetAllowNewAssociationOnDeclarativeWorkflow(SPListItem configItem, bool bAllowNewAssociation)
	{
		if (configItem == null)
		{
			throw new ArgumentNullException("configItem");
		}
		if (bAllowNewAssociation)
		{
			if (configItem[SPBuiltInFieldId.NoCodeVisibility] != null && string.Compare((string)configItem[SPBuiltInFieldId.NoCodeVisibility], "DraftRootPublic", StringComparison.OrdinalIgnoreCase) == 0)
			{
				configItem[SPBuiltInFieldId.NoCodeVisibility] = "RootPublic";
				((SPItem)configItem).Update();
			}
		}
		else if (configItem[SPBuiltInFieldId.NoCodeVisibility] != null && string.Compare((string)configItem[SPBuiltInFieldId.NoCodeVisibility], "RootPublic", StringComparison.OrdinalIgnoreCase) == 0)
		{
			configItem[SPBuiltInFieldId.NoCodeVisibility] = "DraftRootPublic";
			((SPItem)configItem).Update();
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		if (properties == null || string.IsNullOrEmpty(upgradeActionName) || properties.Feature == null || properties.Feature.Parent == null || !(properties.Feature.Parent is SPSite))
		{
			return;
		}
		try
		{
			switch (upgradeActionName)
			{
			case "SetNoNewInstance":
				ULS.SendTraceTag(1718907190u, ULSCat.msoulscat_DLC_Workflow, ULSTraceLevel.Medium, "Upgrade action - SetNoNewInstance");
				SetNoNewInstance(properties);
				break;
			case "EnsureRootPublicLibrary":
				ULS.SendTraceTag(1718907191u, ULSCat.msoulscat_DLC_Workflow, ULSTraceLevel.Medium, "Upgrade action - EnsureRootPublicLibrary");
				EnsureRootPublicLibrary(properties);
				break;
			default:
				ULS.SendTraceTag(1718907192u, ULSCat.msoulscat_DLC_Workflow, ULSTraceLevel.High, "Unknown upgrade action - {0}", upgradeActionName);
				break;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1718907193u, ULSCat.msoulscat_DLC_Workflow, ULSTraceLevel.High, "Exception while upgrade ({0}) of workflow feature {1}", upgradeActionName, ex);
		}
	}

	internal static void SetNoNewInstance(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException();
		}
		List<Guid> list = new List<Guid>();
		GetNonDeclarativeWorkflowBaseTemplateIds(properties, list);
		if (list.Count != 0)
		{
			object parent = properties.Feature.Parent;
			SPSite val = (SPSite)((parent is SPSite) ? parent : null);
			UpdateAssociationsAsNoNewInstance(val.RootWeb, list);
		}
	}

	internal static void EnsureRootPublicLibrary(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException();
		}
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val.Features[DlcOffWfCommonFeatureId] != null)
		{
			EnsureRootPublicLibrary(val.RootWeb);
		}
	}

	internal static void UpdateAssociationsAsNoNewInstance(SPWeb web, List<Guid> workflowBaseTemplateIds)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (workflowBaseTemplateIds == null)
		{
			throw new ArgumentNullException("workflowBaseTemplateIds");
		}
		if (workflowBaseTemplateIds.Count == 0)
		{
			return;
		}
		SPContentType val = web.ContentTypes[SPBuiltInContentTypeId.Document];
		SPContentType val2 = web.ContentTypes[SPBuiltInContentTypeId.XMLDocument];
		bool flag = false;
		bool flag2 = false;
		foreach (Guid workflowBaseTemplateId in workflowBaseTemplateIds)
		{
			if (workflowBaseTemplateId == Guid.Empty)
			{
				continue;
			}
			SPWorkflowTemplate val3 = web.WorkflowTemplates[workflowBaseTemplateId];
			if (val3 != null)
			{
				SPWorkflowAssociation associationByName = val.WorkflowAssociations.GetAssociationByName(val3.Name, web.Locale);
				if (associationByName != null && associationByName.BaseId.Equals(workflowBaseTemplateId))
				{
					associationByName.Enabled = false;
					val.WorkflowAssociations.Update(associationByName);
					flag = true;
				}
				SPWorkflowAssociation associationByName2 = val2.WorkflowAssociations.GetAssociationByName(val3.Name, web.Locale);
				if (associationByName2 != null && associationByName2.BaseId.Equals(workflowBaseTemplateId))
				{
					associationByName2.Enabled = false;
					val2.WorkflowAssociations.Update(associationByName2);
					flag2 = true;
				}
			}
		}
		if (flag)
		{
			try
			{
				val.UpdateWorkflowAssociationsOnChildren(false, false, true, false);
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException)
				{
					ULS.SendTraceTag(1718907440u, ULSCat.msoulscat_DLC_Workflow, ULSTraceLevel.Medium, "Workflow association pushdown was cancelled.");
				}
				else
				{
					if (!(ex is SPException))
					{
						throw;
					}
					ULS.SendTraceTag(1718907441u, ULSCat.msoulscat_DLC_Workflow, ULSTraceLevel.High, "SPException during workflow association pushdown : {0}", ex.ToString());
				}
			}
		}
		if (!flag2)
		{
			return;
		}
		try
		{
			val2.UpdateWorkflowAssociationsOnChildren(false, false, true, false);
		}
		catch (Exception ex2)
		{
			if (ex2 is ThreadAbortException)
			{
				ULS.SendTraceTag(1718907442u, ULSCat.msoulscat_DLC_Workflow, ULSTraceLevel.Medium, "Workflow association pushdown was cancelled.");
				return;
			}
			if (ex2 is SPException)
			{
				ULS.SendTraceTag(1718907443u, ULSCat.msoulscat_DLC_Workflow, ULSTraceLevel.High, "SPException during workflow association pushdown : {0}", ex2.ToString());
				return;
			}
			throw;
		}
	}
}
