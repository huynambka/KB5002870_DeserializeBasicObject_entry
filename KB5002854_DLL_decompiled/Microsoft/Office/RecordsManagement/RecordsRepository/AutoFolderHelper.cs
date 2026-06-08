using System;
using System.Collections;
using System.Globalization;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal class AutoFolderHelper
{
	internal static void GenerateMetaDataBasedAutoFolder(EcmDocumentRoutingWeb edrWeb, EcmDocumentRouterRule rule, Hashtable properties, ref EcmDocumentRouterResultProperties resultProps)
	{
		if (rule == null || edrWeb == null)
		{
			return;
		}
		DocumentRouterAutoFolderSettings autoFolderSettings = rule.AutoFolderSettings;
		if (autoFolderSettings != null && autoFolderSettings.Enabled)
		{
			SPFolder val = null;
			string empty = string.Empty;
			string text = string.Empty;
			if (properties.ContainsKey(autoFolderSettings.AutoFolderPropertyId.ToString()))
			{
				text = autoFolderSettings.AutoFolderPropertyId.ToString();
			}
			else if (properties.ContainsKey(autoFolderSettings.AutoFolderPropertyInternalName))
			{
				text = autoFolderSettings.AutoFolderPropertyInternalName;
			}
			if (!string.IsNullOrEmpty(text))
			{
				object obj = properties[text];
				empty = obj.ToString();
				val = GenerateMetaDataBasedAutoFolder(edrWeb, autoFolderSettings, empty, resultProps.FolderFinal);
			}
			if (val != null)
			{
				resultProps.FolderFinal = val;
				ULS.SendTraceTag(879714928u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Verbose, "Created auto folder {0} for routing", resultProps.FolderFinal.ServerRelativePath);
			}
			else
			{
				ULS.SendTraceTag(879714929u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Could not create auto folder based on {0} for routing", autoFolderSettings.AutoFolderPropertyName);
			}
		}
	}

	internal static void GetOrCreateVolumeBasedAutoFolder(DocumentRouterAutoFolderSettings folderPartitioning, ref EcmDocumentRouterResultProperties resultProps)
	{
		if (folderPartitioning.Enabled)
		{
			SPFolder targetFolder = resultProps.FolderFinal;
			GetOrCreateVolumeBasedAutoFolderCore(folderPartitioning, ref targetFolder);
			resultProps.FolderFinal = targetFolder;
			resultProps.FolderUrl = SPResourcePath.GetDecodedUrlOrDefault(targetFolder.ServerRelativePath);
		}
	}

	internal static void GetOrCreateVolumeBasedAutoFolder(DocumentRouterAutoFolderSettings folderPartitioning, ref SPFolder targetFolder)
	{
		if (folderPartitioning.Enabled)
		{
			GetOrCreateVolumeBasedAutoFolderCore(folderPartitioning, ref targetFolder);
		}
	}

	internal static void GetOrCreateVolumeBasedAutoFolderCore(DocumentRouterAutoFolderSettings folderPartitioning, ref SPFolder targetFolder)
	{
		if (targetFolder.ItemCount < folderPartitioning.MaxFolderItems)
		{
			return;
		}
		bool flag = false;
		if (targetFolder.Properties.ContainsKey("MostRecentFolder"))
		{
			string strFolder = targetFolder.Properties["MostRecentFolder"] as string;
			SPFolder val = Utility.EnsureListSubFolder(targetFolder, strFolder);
			if (val != null && val.ItemCount < folderPartitioning.MaxFolderItems)
			{
				targetFolder = val;
				flag = true;
			}
		}
		if (!flag)
		{
			GenerateSizeBasedAutoFolder(folderPartitioning.AutoFolderFolderNameFormat, ref targetFolder);
		}
	}

	internal static SPFolder GenerateMetaDataBasedAutoFolder(EcmDocumentRoutingWeb edrWeb, DocumentRouterAutoFolderSettings settings, string propertyValue, SPFolder rootFolder)
	{
		if (settings == null || !settings.Enabled || string.IsNullOrEmpty(settings.AutoFolderFolderNameFormat) || string.IsNullOrEmpty(settings.AutoFolderPropertyName))
		{
			return null;
		}
		CommonUtility.ConfirmNotNull(edrWeb, "edrWeb");
		CommonUtility.ConfirmNotNull(rootFolder, "rootFolder");
		string text = settings.AutoFolderFolderNameFormat;
		SPFolder taxFolder = null;
		if (text.Contains("%1"))
		{
			text = text.Replace("%1", settings.AutoFolderPropertyName);
		}
		if (text.Contains("%2") && !TryCreateTaxonomyFolder(edrWeb, rootFolder, settings.AutoFolderPropertyTypeAsString, settings.TaxTermStoreId, text, ref propertyValue, ref taxFolder))
		{
			if (string.IsNullOrEmpty(propertyValue))
			{
				propertyValue = Utility.GetResourceString(PolicyResourceManager.Ids.DocumentRouterAutoFolderDefaultName);
			}
			text = text.Replace("%2", propertyValue);
		}
		if (taxFolder == null)
		{
			taxFolder = Utility.EnsureListSubFolder(rootFolder, text, convertToValidUrl: true, approveFolderOnCreate: true);
		}
		return taxFolder;
	}

	internal static void GenerateSizeBasedAutoFolder(string folderNameFormat, ref SPFolder rootFolder)
	{
		if (string.IsNullOrEmpty(folderNameFormat) || rootFolder == null)
		{
			throw new ArgumentNullException();
		}
		string newValue = DateTime.Now.ToString("s", CultureInfo.CurrentCulture);
		string text = folderNameFormat;
		if (folderNameFormat.Contains("%1"))
		{
			text = text.Replace("%1", newValue);
		}
		SPFolder val = Utility.EnsureListSubFolder(rootFolder, text, convertToValidUrl: true, approveFolderOnCreate: true);
		if (val != null)
		{
			rootFolder.Properties["MostRecentFolder"] = val.Name;
			rootFolder.Update();
			rootFolder = val;
		}
		else
		{
			ULS.SendTraceTag(879714930u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Could not create auto folder {0} for routing", text);
		}
	}

	private static bool TryCreateTaxonomyFolder(EcmDocumentRoutingWeb edrWeb, SPFolder rootFolder, string fieldTypeAsString, Guid termStoreId, string foldernameFormat, ref string taxonomyFieldValue, ref SPFolder taxFolder)
	{
		if (edrWeb == null || string.IsNullOrEmpty(fieldTypeAsString) || string.IsNullOrEmpty(taxonomyFieldValue))
		{
			return false;
		}
		if (fieldTypeAsString == "TaxonomyFieldType" || fieldTypeAsString == "TaxonomyFieldTypeMulti")
		{
			try
			{
				TaxonomySession routerTaxonomySession = edrWeb.Router.RouterTaxonomySession;
				TermStore termStore = null;
				termStore = (termStoreId.Equals(Guid.Empty) ? routerTaxonomySession.DefaultKeywordsTermStore : routerTaxonomySession.TermStores[termStoreId]);
				if (termStore == null)
				{
					ULS.SendTraceTag(1664510061u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Routing Engine: AutoFolder: A term store {0} was not found for metadata autofoldering in {1}", termStoreId.ToString(), edrWeb.ContextWeb.Url);
					return false;
				}
				Guid termId = ExtractTaxProperty(ref taxonomyFieldValue);
				if (termId.Equals(Guid.Empty))
				{
					return false;
				}
				Term term = termStore.GetTerm(termId);
				if (term != null)
				{
					string path = term.GetPath();
					if (!string.IsNullOrEmpty(path))
					{
						char[] separator = new char[1] { TaxonomyField.TaxonomyTermPathDelimiter };
						string[] array = path.Split(separator);
						if (array != null && array.Length > 0)
						{
							SPFolder val = rootFolder;
							int i;
							for (i = 0; i < array.Length; i++)
							{
								string text = foldernameFormat.Replace("%2", array[i]);
								val = Utility.EnsureListSubFolder(val, text, convertToValidUrl: true, approveFolderOnCreate: true);
								if (val == null)
								{
									ULS.SendTraceTag(892614772u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Routing: Could not create folder {0} for routing. AutoFoldering on Taxonomy Term {1} failed", text, term.Name);
									break;
								}
							}
							if (i == array.Length)
							{
								taxFolder = val;
							}
						}
					}
				}
				else
				{
					ULS.SendTraceTag(892614773u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Routing: Autofoldering failed. Tax Term for Guid {0} not found", termId.ToString());
				}
			}
			catch (Exception ex)
			{
				taxFolder = null;
				ULS.SendTraceTag(892614774u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Routing: Autofoldering failed. Taxonomy term value {0} threw exception {1}. Stack Trace: {2}", taxonomyFieldValue, ex.Message, ex.StackTrace);
			}
		}
		return taxFolder != null;
	}

	private static Guid ExtractTaxProperty(ref string propertyValue)
	{
		if (string.IsNullOrEmpty(propertyValue))
		{
			return Guid.Empty;
		}
		Guid result = Guid.Empty;
		string[] array = propertyValue.Split(SPFieldMultiChoiceValue.Delimiter.ToCharArray());
		if (array.Length > 0)
		{
			string text = array[0];
			string[] array2 = text.Split("|".ToCharArray());
			if (array2.Length == 2)
			{
				propertyValue = array2[0];
				string g = array2[1];
				try
				{
					result = new Guid(g);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(892614775u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Routing: Autofoldering failed. Taxonomy term value {0} did not have a valid Guid: {1}", text, ex.Message);
				}
			}
		}
		return result;
	}
}
