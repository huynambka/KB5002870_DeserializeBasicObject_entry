using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal static class SharePointHelperUtility
{
	internal static string GetSourceRootFolderName()
	{
		DirectoryInfo directoryInfo;
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0"))
		{
			string path = (string)registryKey.GetValue("InstallPath");
			directoryInfo = new DirectoryInfo(Path.Combine(path, "ReportCenterContent", "ProjectServer"));
		}
		return directoryInfo.FullName;
	}

	internal static List<CultureInfo> GetInstalledLanguages(SPWeb web)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		List<CultureInfo> list = new List<CultureInfo>();
		foreach (SPLanguage item in (SPBaseCollection)SPLanguageSettings.GetGlobalInstalledLanguages(web.Site.CompatibilityLevel))
		{
			SPLanguage val = item;
			ULS.SendTraceTag(5624021u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Verbose, "Language Installed: " + val.DisplayName);
			list.Add(CultureInfo.GetCultureInfo(val.LCID));
		}
		return list;
	}

	internal static CultureInfo[] GetReportLanguages(List<CultureInfo> cultures, string sourceRootFolderFullName)
	{
		List<CultureInfo> list = new List<CultureInfo>();
		foreach (CultureInfo culture in cultures)
		{
			ULS.SendTraceTag(5624022u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Verbose, "Language Found: " + culture.Name);
			if (CheckIfReportCenterContentExistsForLanguage(sourceRootFolderFullName, culture.LCID))
			{
				ULS.SendTraceTag(5624023u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Verbose, "Language Added: " + culture.Name);
				list.Add(culture);
			}
		}
		return list.ToArray();
	}

	internal static bool CheckIfReportCenterContentExistsForLanguage(string sourceRootFolderFullName, int lcid)
	{
		return Directory.Exists(Path.Combine(sourceRootFolderFullName, "ExcelContent", lcid.ToString()));
	}

	internal static Dictionary<Guid, string[]> GetCustomFieldNames(CultureInfo ci)
	{
		Dictionary<Guid, string[]> dictionary = new Dictionary<Guid, string[]>();
		CultureInfo cultureInfo = CultureInfo.GetCultureInfo(1033);
		if (!dictionary.ContainsKey(CustomField.RBS_MD_PROP_UID))
		{
			dictionary.Add(CustomField.RBS_MD_PROP_UID, new string[2]
			{
				PSResourceManager.PSI.GetString("CUSTFLD_RBS_NAME_TXT", cultureInfo),
				PSResourceManager.PSI.GetString("CUSTFLD_RBS_NAME_TXT", ci)
			});
		}
		else
		{
			dictionary[CustomField.RBS_MD_PROP_UID][1] = PSResourceManager.PSI.GetString("CUSTFLD_RBS_NAME_TXT", ci);
		}
		if (!dictionary.ContainsKey(CustomField.TEAM_MD_PROP_UID))
		{
			dictionary.Add(CustomField.TEAM_MD_PROP_UID, new string[2]
			{
				PSResourceManager.PSI.GetString("CUSTFLD_TEAMNAME_NAME_TXT", cultureInfo),
				PSResourceManager.PSI.GetString("CUSTFLD_TEAMNAME_NAME_TXT", ci)
			});
		}
		else
		{
			dictionary[CustomField.TEAM_MD_PROP_UID][1] = PSResourceManager.PSI.GetString("CUSTFLD_TEAMNAME_NAME_TXT", ci);
		}
		if (!dictionary.ContainsKey(CustomField.COST_TYPE_MD_PROP_UID))
		{
			dictionary.Add(CustomField.COST_TYPE_MD_PROP_UID, new string[2]
			{
				PSResourceManager.PSI.GetString("CUSTFLD_COSTTYPE_NAME_TXT", cultureInfo),
				PSResourceManager.PSI.GetString("CUSTFLD_COSTTYPE_NAME_TXT", ci)
			});
		}
		else
		{
			dictionary[CustomField.COST_TYPE_MD_PROP_UID][1] = PSResourceManager.PSI.GetString("CUSTFLD_COSTTYPE_NAME_TXT", ci);
		}
		if (!dictionary.ContainsKey(CustomField.PROJECT_STATE_MD_PROP_UID))
		{
			dictionary.Add(CustomField.PROJECT_STATE_MD_PROP_UID, new string[2]
			{
				PSResourceManager.PSI.GetString("CUSTFLD_STATE_NAME_TXT", cultureInfo),
				PSResourceManager.PSI.GetString("CUSTFLD_STATE_NAME_TXT", ci)
			});
		}
		else
		{
			dictionary[CustomField.PROJECT_STATE_MD_PROP_UID][1] = PSResourceManager.PSI.GetString("CUSTFLD_STATE_NAME_TXT", ci);
		}
		if (!dictionary.ContainsKey(CustomField.TASK_HEALTH_MD_PROP_UID))
		{
			dictionary.Add(CustomField.TASK_HEALTH_MD_PROP_UID, new string[2]
			{
				PSResourceManager.PSI.GetString("CUSTFLD_HEALTH_NAME_TXT", cultureInfo),
				PSResourceManager.PSI.GetString("CUSTFLD_HEALTH_NAME_TXT", ci)
			});
		}
		else
		{
			dictionary[CustomField.TASK_HEALTH_MD_PROP_UID][1] = PSResourceManager.PSI.GetString("CUSTFLD_HEALTH_NAME_TXT", ci);
		}
		if (!dictionary.ContainsKey(CustomField.PROJECT_IMPACT_MD_PROP_UID))
		{
			dictionary.Add(CustomField.PROJECT_IMPACT_MD_PROP_UID, new string[2]
			{
				PSResourceManager.PSI.GetString("CUSTFLD_PROJECT_IMPACT_NAME_TXT", cultureInfo),
				PSResourceManager.PSI.GetString("CUSTFLD_PROJECT_IMPACT_NAME_TXT", ci)
			});
		}
		else
		{
			dictionary[CustomField.PROJECT_IMPACT_MD_PROP_UID][1] = PSResourceManager.PSI.GetString("CUSTFLD_PROJECT_IMPACT_NAME_TXT", ci);
		}
		if (!dictionary.ContainsKey(CustomField.RELATIVE_IMPORTANCE_MD_PROP_UID))
		{
			dictionary.Add(CustomField.RELATIVE_IMPORTANCE_MD_PROP_UID, new string[2]
			{
				PSResourceManager.PSI.GetString("CUSTFLD_RELATIVE_IMPORTANCE_NAME_TXT", cultureInfo),
				PSResourceManager.PSI.GetString("CUSTFLD_RELATIVE_IMPORTANCE_NAME_TXT", ci)
			});
		}
		else
		{
			dictionary[CustomField.RELATIVE_IMPORTANCE_MD_PROP_UID][1] = PSResourceManager.PSI.GetString("CUSTFLD_RELATIVE_IMPORTANCE_NAME_TXT", ci);
		}
		if (!dictionary.ContainsKey(CustomField.PROJECT_DEPARTMENT_MD_PROP_UID))
		{
			dictionary.Add(CustomField.PROJECT_DEPARTMENT_MD_PROP_UID, new string[2]
			{
				PSResourceManager.PSI.GetString("CUSTFLD_PROJECT_DEPARTMENTS_NAME_TXT", cultureInfo),
				PSResourceManager.PSI.GetString("CUSTFLD_PROJECT_DEPARTMENTS_NAME_TXT", ci)
			});
		}
		else
		{
			dictionary[CustomField.PROJECT_DEPARTMENT_MD_PROP_UID][1] = PSResourceManager.PSI.GetString("CUSTFLD_PROJECT_DEPARTMENTS_NAME_TXT", ci);
		}
		if (!dictionary.ContainsKey(CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID))
		{
			dictionary.Add(CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID, new string[2]
			{
				PSResourceManager.PSI.GetString("CUSTFLD_RESOURCE_DEPARTMENTS_NAME_TXT", cultureInfo),
				PSResourceManager.PSI.GetString("CUSTFLD_RESOURCE_DEPARTMENTS_NAME_TXT", ci)
			});
		}
		else
		{
			dictionary[CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID][1] = PSResourceManager.PSI.GetString("CUSTFLD_RESOURCE_DEPARTMENTS_NAME_TXT", ci);
		}
		if (!dictionary.ContainsKey(CustomField.TASK_FLAG_STATUS_MD_PROP_UID))
		{
			dictionary.Add(CustomField.TASK_FLAG_STATUS_MD_PROP_UID, new string[2]
			{
				PSResourceManager.PSI.GetString("CUSTFLD_FLAG_STATUS_NAME_TXT", cultureInfo),
				PSResourceManager.PSI.GetString("CUSTFLD_FLAG_STATUS_NAME_TXT", ci)
			});
		}
		else
		{
			dictionary[CustomField.TASK_FLAG_STATUS_MD_PROP_UID][1] = PSResourceManager.PSI.GetString("CUSTFLD_FLAG_STATUS_NAME_TXT", ci);
		}
		return dictionary;
	}

	internal static void FindListTemplates(SPWeb web, out SPListTemplate connectionsListTemplate, out SPListTemplate reportsListTemplate)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		connectionsListTemplate = null;
		reportsListTemplate = null;
		foreach (SPListTemplate item in (SPBaseCollection)web.ListTemplates)
		{
			SPListTemplate val = item;
			if (val.InternalName.Equals("doclib", StringComparison.OrdinalIgnoreCase))
			{
				reportsListTemplate = val;
				if (connectionsListTemplate != null)
				{
					break;
				}
			}
			else if (val.InternalName.Equals("dcl", StringComparison.OrdinalIgnoreCase))
			{
				connectionsListTemplate = val;
				if (reportsListTemplate != null)
				{
					break;
				}
			}
		}
		if (reportsListTemplate == null)
		{
			throw new SPException("Failed to ensure the structure: The list template \"doclib\" was not found in Web:" + web.ID);
		}
		if (connectionsListTemplate == null)
		{
			throw new SPException("Failed to ensure the structure: The list template \"dcl(BIDataConnectionsLib)\" was not found in Web:" + web.ID);
		}
	}

	internal static void EnsureList(SPWeb web, string listTitle, string listDesc, string listUrl, SPListTemplate template, bool addToQL, ProjectServerReportCenter.DocLibrary docLibType)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		SPList list = GetList(web, listUrl);
		if (list == null)
		{
			CreateList(web, listTitle, listDesc, listUrl, template, addToQL, docLibType);
		}
		else if (!VerifyKnownList(list, docLibType))
		{
			throw new SPException(string.Format(CultureInfo.InvariantCulture, "List Url:{0} Title:{1} already exists. Please rename or move the list and reactivate the feature", new object[2] { listUrl, listTitle }));
		}
	}

	internal static SPList GetList(SPWeb web, string listUrl)
	{
		try
		{
			string text = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, listUrl);
			return web.GetList(text);
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(5624024u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "PWABIDocLibsFeatureReceiver: List Url:{0} not found on web:{1} and should be created", listUrl, web.ID);
		}
		return null;
	}

	internal static bool VerifyKnownList(SPList list, ProjectServerReportCenter.DocLibrary docLibType)
	{
		if (VerifyKnownListCustomProperty(list, docLibType))
		{
			return VerifyListTemplateAndContentTypes(list, docLibType);
		}
		return false;
	}

	internal static bool VerifyKnownListCustomProperty(SPList list, ProjectServerReportCenter.DocLibrary docLibType)
	{
		if (list == null)
		{
			ULS.SendTraceTag(17425943u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "The list is null, returning false");
			return false;
		}
		SPFolder rootFolder = list.RootFolder;
		if (rootFolder == null)
		{
			ULS.SendTraceTag(17425944u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "The rootFolder is null for List Title:{0}, returning false", list.Title);
			return false;
		}
		string key;
		string strB;
		switch (docLibType)
		{
		case ProjectServerReportCenter.DocLibrary.Reports:
			key = "PWABIReportTag";
			strB = "EB647D03-2E94-4558-9712-CCDEFDE1AF0C";
			break;
		case ProjectServerReportCenter.DocLibrary.Templates:
			key = "PWABITemplateTag";
			strB = "D7EFDC68-DA2C-44FA-A9D6-2F727E12CF24";
			break;
		case ProjectServerReportCenter.DocLibrary.DataConnections:
			key = "PWABIDCTag";
			strB = "9A0BBD12-D9D8-4568-A963-AECB59DDCF7B";
			break;
		default:
			throw new NotImplementedException("Unexpected list content type:" + docLibType);
		}
		if (rootFolder.Properties == null)
		{
			ULS.SendTraceTag(17425945u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "the rootFolder.Properties is null for List Title:{0}, returning false", list.Title);
			return false;
		}
		string text = rootFolder.Properties[key].ToString();
		if (rootFolder.Properties[key] == null)
		{
			ULS.SendTraceTag(17425946u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "the rootFolder.Properties[reportTag] is null for List Title:{0}, returning false", list.Title);
			return false;
		}
		if (!string.IsNullOrEmpty(text) && string.Compare(text, strB, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return true;
		}
		return false;
	}

	internal static bool VerifyListTemplateAndContentTypes(SPList list, ProjectServerReportCenter.DocLibrary docLibType)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeId val = default(SPContentTypeId);
		switch (docLibType)
		{
		case ProjectServerReportCenter.DocLibrary.Templates:
		case ProjectServerReportCenter.DocLibrary.Reports:
			((SPContentTypeId)(ref val))._002Ector("0x0101");
			break;
		case ProjectServerReportCenter.DocLibrary.DataConnections:
			((SPContentTypeId)(ref val))._002Ector("0x010100629D00608F814dd6AC8A86903AEE72AA");
			break;
		default:
			throw new NotImplementedException("Unexpected list content type:" + docLibType);
		}
		SPContentTypeId val2 = list.ContentTypes.BestMatch(val);
		if (!((SPContentTypeId)(ref val2)).IsChildOf(val))
		{
			return false;
		}
		return true;
	}

	internal static void CreateList(SPWeb web, string listTitle, string listDesc, string listUrl, SPListTemplate template, bool addToQL, ProjectServerReportCenter.DocLibrary docLibType)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected I4, but got Unknown
		Guid guid = web.Lists.Add(listTitle, listDesc, listUrl, template.FeatureId.ToString(string.Empty, CultureInfo.InvariantCulture), (int)template.Type, System.Convert.ToString(template.Type, CultureInfo.InvariantCulture));
		SPList list = web.Lists[guid];
		SetListCustomProperty(list, docLibType);
	}

	internal static void SetListCustomProperty(SPList list, ProjectServerReportCenter.DocLibrary docLibType)
	{
		SPFolder rootFolder = list.RootFolder;
		string text;
		string text2;
		switch (docLibType)
		{
		case ProjectServerReportCenter.DocLibrary.Reports:
			text = "PWABIReportTag";
			text2 = "EB647D03-2E94-4558-9712-CCDEFDE1AF0C";
			break;
		case ProjectServerReportCenter.DocLibrary.Templates:
			text = "PWABITemplateTag";
			text2 = "D7EFDC68-DA2C-44FA-A9D6-2F727E12CF24";
			break;
		case ProjectServerReportCenter.DocLibrary.DataConnections:
			text = "PWABIDCTag";
			text2 = "9A0BBD12-D9D8-4568-A963-AECB59DDCF7B";
			break;
		default:
			throw new NotImplementedException("Unexpected list content type:" + docLibType);
		}
		rootFolder.AddProperty((object)text, (object)text2);
		rootFolder.Update();
	}

	internal static SPFolder FindOrCreateFolder(SPFolder parentFolder, string subFolderName)
	{
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		if (parentFolder == null || !parentFolder.Exists)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Cannot get the folder '{0}'. The given parent is invalid", new object[1] { subFolderName }));
		}
		ULS.SendTraceTag(5624025u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "Parent Folder and SubFolder are", new object[2] { parentFolder, subFolderName }));
		string text = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { parentFolder.Url, subFolderName });
		SPFolder val = parentFolder.ParentWeb.GetFolder(text);
		if (val == null || !val.Exists)
		{
			ULS.SendTraceTag(5624026u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Creating the subFolder {0} ", new object[1] { subFolderName }));
			val = parentFolder.SubFolders.Add(subFolderName);
			if (val == null || !val.Exists)
			{
				throw new PsReportCenterException(PsReportCenterException.ErrorCodes.FailedToCreateFolder, string.Format(CultureInfo.InvariantCulture, "Cannot find the folder '{0}' (nor create it) under the web '{1}'", new object[2]
				{
					text,
					parentFolder.ParentWeb.Url
				}));
			}
			SPListItem item = val.Item;
			if (item != null)
			{
				bool flag = false;
				try
				{
					SPField fieldByInternalName = ((SPItem)item).Fields.GetFieldByInternalName("Title");
					if (fieldByInternalName != null)
					{
						item[fieldByInternalName.Id] = subFolderName;
						flag = true;
					}
				}
				catch (Exception ex)
				{
					flag = false;
					ULS.SendTraceTag(5624027u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to set the folder title for '{0}' ({1})", new object[3]
					{
						subFolderName,
						parentFolder.Url,
						ex.ToString()
					}));
				}
				if (flag)
				{
					((SPItem)item).Update();
				}
				if (item.ModerationInformation != null && (int)item.ModerationInformation.Status != 0)
				{
					item.ModerationInformation.Status = (SPModerationStatusType)0;
					item.ModerationInformation.Comment = string.Empty;
					((SPItem)item).Update();
				}
			}
		}
		return val;
	}

	internal static bool UpdateFields(SPListItem item, Dictionary<string, string> sharePointProperties)
	{
		List<Guid> list = new List<Guid>();
		foreach (string key in sharePointProperties.Keys)
		{
			SPField val;
			try
			{
				val = ((SPItem)item).Fields.GetFieldByInternalName(key);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5624028u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Failed to get the '{0}' field for the item '{1}' with an exception: {2}", new object[3]
				{
					key,
					item.Url,
					ex.ToString()
				}));
				val = null;
			}
			if (val == null)
			{
				ULS.SendTraceTag(5624029u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "The item '{0}' doesn't have a '{1}' field", new object[2] { item.Url, key }));
				continue;
			}
			try
			{
				item[val.Id] = sharePointProperties[key];
				list.Add(val.Id);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(5624030u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Failed to set the '{0}' field for the item '{1}' with an exception: {2}", new object[3]
				{
					key,
					item.Url,
					ex2.ToString()
				}));
			}
		}
		try
		{
			((SPItem)item).Update();
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(5624031u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Failed to update the item '{0}' with an exception: {1}", new object[2]
			{
				item.Url,
				ex3.ToString()
			}));
			try
			{
				foreach (Guid item2 in list)
				{
					item[item2] = null;
				}
				((SPItem)item).Update();
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(5624032u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Failed to update the fields of item '{0}', even after reseting their values to null. Exception: {1}", new object[2]
				{
					item.Url,
					ex4.ToString()
				}));
				return false;
			}
		}
		return true;
	}
}
