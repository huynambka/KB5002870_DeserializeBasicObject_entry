using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal class SharePointAccessObject : ISharePointAccess, ISharePointUpdate, IDisposable
{
	private const string ReportCenterTemplateName = "BICenterSite#0";

	private const string DataConnectionsListIdProperty = "PS_REF_DATA_CONNECTIONS_LIST";

	private const string TemplatesListIdProperty = "PS_REF_TEMPLATES_LIST";

	private const string ReportsListIdProperty = "PS_REF_REPORTS_LIST";

	private const string OfficeDataConnectionFileContentTypeId = "0x010100629D00608F814dd6AC8A86903AEE72AA";

	private const string DocumentContentTypeId = "0x0101";

	private SPSite _pwaSite;

	private Guid _pwaWebId;

	private SPWeb _rcWeb;

	private Dictionary<ProjectServerReportCenter.DocLibrary, SPFolder> _rootFoldersCache;

	private bool _disposed;

	public string PwaUrl
	{
		get
		{
			if (_pwaSite == null)
			{
				return string.Empty;
			}
			SPWeb val = _pwaSite.OpenWeb(_pwaWebId);
			try
			{
				return val.Url;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	public SPWeb RCWeb => _rcWeb;

	public SharePointAccessObject(SPSite pwaSite, Guid pwaWebId)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		_pwaSite = new SPSite(pwaSite.ID);
		_pwaWebId = pwaWebId;
		_rootFoldersCache = new Dictionary<ProjectServerReportCenter.DocLibrary, SPFolder>();
	}

	public bool CheckIfTheBITemplateExists(CultureInfo language)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		bool result = false;
		try
		{
			SPWebTemplateCollection webTemplates = _pwaSite.GetWebTemplates((uint)language.LCID);
			foreach (SPWebTemplate item in (SPBaseCollection)webTemplates)
			{
				SPWebTemplate val = item;
				if (string.Equals(val.Name, "BICenterSite#0", StringComparison.Ordinal))
				{
					result = true;
					break;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1702113334u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Exception while trying to determine if the Business Intelligence template is available on '{0}' site collection. Stack trace: {1}", new object[2]
			{
				PwaUrl,
				ex.ToString()
			}));
			result = false;
		}
		return result;
	}

	public void CreateReportCenterWeb(string webRelativeUrl, string webTitle, string webDescription, uint templateLcid)
	{
		if (_rcWeb != null)
		{
			_rcWeb.Dispose();
			_rcWeb = null;
		}
		SPWeb val = _pwaSite.OpenWeb(_pwaWebId);
		try
		{
			_rcWeb = val.Webs.Add(webRelativeUrl, webTitle, webDescription, templateLcid, "BICenterSite#0", false, false);
			_rcWeb.SiteLogoUrl = PsSharePointUtils.GetPwaImagePath(_pwaSite, "SiteIcon.png");
			_rcWeb.Update();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public bool OpenReportCenterWebByRelativeUrl(string relativeUrl)
	{
		//IL_0149: Expected O, but got Unknown
		if (_rcWeb != null)
		{
			_rcWeb.Dispose();
			_rcWeb = null;
		}
		ULS.SendTraceTag(2433176u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, "The report center relative URL: {0}", PIIUtility.FormatForPIIScrub(relativeUrl));
		try
		{
			SPWeb val = _pwaSite.OpenWeb(_pwaWebId);
			try
			{
				if (val.IsRootWeb)
				{
					_rcWeb = _pwaSite.OpenWeb(relativeUrl);
				}
				else
				{
					_rcWeb = _pwaSite.OpenWeb(val.ServerRelativeUrl + "/" + relativeUrl);
					ULS.SendTraceTag(2433177u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Checking for report center on URL: {0}", new object[1] { val.ServerRelativeUrl + "/" + relativeUrl }));
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			_rcWeb = null;
			ULS.SendTraceTag(1702113335u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to open the Business Intelligence site on '{0}', with exception: {1}", new object[2]
			{
				PwaUrl,
				ex.ToString()
			}));
			return false;
		}
		bool flag;
		try
		{
			flag = _rcWeb != null && _rcWeb.Exists;
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			flag = false;
			ULS.SendTraceTag(2413827u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Failed to check Exists property of Business Intelligence SPWeb for site '{0}', we will assume the web does not exist. Exception: {1}", new object[2]
			{
				PwaUrl,
				((object)ex3).ToString()
			}));
		}
		if (!flag)
		{
			_rcWeb = null;
			ULS.SendTraceTag(1702113336u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Since there is no Business Intelligence site on '{0}', we will create one automatically", new object[1] { PwaUrl }));
			return false;
		}
		return true;
	}

	public bool ValidateReportCenterWeb()
	{
		if (_rcWeb == null)
		{
			ULS.SendTraceTag(1702113337u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to validate the Business Intelligence site for '{0}': SPWeb was null", new object[1] { PwaUrl }));
			return false;
		}
		if (!_rcWeb.WebTemplate.Equals("BICenterSite#0".Substring(0, "BICenterSite#0".Length - 2), StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(1702113377u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to validate the Business Intelligence site for '{0}': It does not have the expected template", new object[1] { PwaUrl }));
			return false;
		}
		return true;
	}

	public void CreateRoleAssignmentsForOOBGroupsOnBISite(IPlatformContext context)
	{
		BICenterHelper.CreateRoleAssignmentsForOOBGroupsOnBISite(context, _rcWeb, context.Error);
	}

	public bool ActivateFeatures(Guid[] featuresToActivate)
	{
		if (featuresToActivate == null || featuresToActivate.Length == 0)
		{
			return true;
		}
		bool result = true;
		for (int i = 0; i < featuresToActivate.Length; i++)
		{
			try
			{
				if (_pwaSite.Features[featuresToActivate[i]] == null)
				{
					ULS.SendTraceTag(1955978u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, "Attempting to activate {0} Feature.", featuresToActivate[i]);
					_pwaSite.Features.Add(featuresToActivate[i]);
				}
			}
			catch (Exception ex)
			{
				if (!featuresToActivate[i].Equals(new Guid("A1CB5B7F-E5E9-421B-915F-BF519B0760EF")))
				{
					result = false;
				}
				ULS.SendTraceTag(1702113379u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to activate feature '{0}' on '{1}' site, with exception: {2}", new object[3]
				{
					featuresToActivate[i],
					PwaUrl,
					ex.ToString()
				}));
			}
		}
		return result;
	}

	public bool ActivateWebFeatures(Guid[] featuresToActivate)
	{
		if (featuresToActivate == null || featuresToActivate.Length == 0)
		{
			return true;
		}
		bool result = true;
		for (int i = 0; i < featuresToActivate.Length; i++)
		{
			try
			{
				if (_rcWeb.Features[featuresToActivate[i]] == null)
				{
					ULS.SendTraceTag(2389333u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, "Attempting to activate {0} Feature.", featuresToActivate[i]);
					_rcWeb.Features.Add(featuresToActivate[i]);
				}
			}
			catch (Exception ex)
			{
				result = false;
				ULS.SendTraceTag(2389334u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to activate feature '{0}' on '{1}' site, with exception: {2}", new object[3]
				{
					featuresToActivate[i],
					PwaUrl,
					ex.ToString()
				}));
			}
		}
		return result;
	}

	public void UpdateWebTitleWithTheLocalizedValue(CultureInfo language, string titleResource, string descriptionResource)
	{
		//IL_004a: Expected O, but got Unknown
		//IL_00c9: Expected O, but got Unknown
		if (_rcWeb == null)
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.InvalidWeb, "Failed to update web title: SPWeb was null");
		}
		try
		{
			_rcWeb.TitleResource.SetValueForUICulture(language, SPUtility.GetLocalizedString(titleResource, "pws", (uint)language.LCID));
			_rcWeb.TitleResource.Update();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(1731358008u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to set the localized title for '{0}' (language={1}). Exception: {2}", new object[3]
			{
				_rcWeb.Url,
				language.Name,
				((object)ex2).ToString()
			}));
		}
		try
		{
			_rcWeb.DescriptionResource.SetValueForUICulture(language, SPUtility.GetLocalizedString(titleResource, "pws", (uint)language.LCID));
			_rcWeb.DescriptionResource.Update();
		}
		catch (SPException ex3)
		{
			SPException ex4 = ex3;
			ULS.SendTraceTag(1731358009u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to set the localized description for '{0}' (language={1}). Exception: {2}", new object[3]
			{
				_rcWeb.Url,
				language.Name,
				((object)ex4).ToString()
			}));
		}
	}

	public void EnsureReportCenterWebStructure(CultureInfo contentCi)
	{
		if (_rcWeb == null)
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.InvalidWeb, "Failed to ensure the structure: SPWeb was null");
		}
		if (!RootFoldersNeedRefresh())
		{
			return;
		}
		SPList list = FindListFromWebProperties(_rcWeb, "PS_REF_DATA_CONNECTIONS_LIST");
		SPList list2 = FindListFromWebProperties(_rcWeb, "PS_REF_TEMPLATES_LIST");
		SPList list3 = FindListFromWebProperties(_rcWeb, "PS_REF_REPORTS_LIST");
		if (list == null || list2 == null || list3 == null)
		{
			FindListTemplates(_rcWeb, out var connectionsListTemplate, out var reportsListTemplate);
			if (list == null)
			{
				EnsureList(_rcWeb, out list, "Data Connections", "$Resources:ppsma,Onet_BIDataConnections_Title;", "$Resources:ppsma,Onet_BIDataConnections_Description;", connectionsListTemplate, "PS_REF_DATA_CONNECTIONS_LIST");
			}
			if (list3 == null)
			{
				EnsureList(_rcWeb, out list3, "Sample Reports", "$Resources:pws,ROOT_XL_FOLDER_NAME_REPORT;", "$Resources:pws,ROOT_XL_FOLDER_DESCRIPTION_REPORT;", reportsListTemplate, "PS_REF_REPORTS_LIST");
			}
			if (list2 == null)
			{
				EnsureList(_rcWeb, out list2, "Templates", "$Resources:pws,ROOT_XL_FOLDER_NAME_TEMPLATE;", "$Resources:pws,ROOT_XL_FOLDER_DESCRIPTION_TEMPLATE;", reportsListTemplate, "PS_REF_TEMPLATES_LIST");
			}
		}
		string localizedString = SPUtility.GetLocalizedString("$Resources:core,dcl_schema_view_allitems;", "core", _rcWeb.Language);
		SPView val;
		try
		{
			val = list.Views[localizedString];
		}
		catch (Exception ex)
		{
			val = null;
			ULS.SendTraceTag(1702113380u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Could not find the '{0}' view on the Data Connections library, so the view could not be made default ({1}). Exception: {2}", new object[3]
			{
				localizedString,
				PwaUrl,
				ex.ToString()
			}));
		}
		if (val != null)
		{
			try
			{
				if (!val.DefaultView)
				{
					val.DefaultView = true;
					val.Update();
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1702113381u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to set the '{0}' view default on the Data Connections library ({1}). Exception: {2}", new object[3]
				{
					localizedString,
					PwaUrl,
					ex2.ToString()
				}));
			}
		}
		CacheFolder(ProjectServerReportCenter.DocLibrary.DataConnections, list.RootFolder);
		CacheFolder(ProjectServerReportCenter.DocLibrary.Reports, list3.RootFolder);
		CacheFolder(ProjectServerReportCenter.DocLibrary.Templates, list2.RootFolder);
	}

	public string UploadFile(ProjectServerReportCenter.DocLibrary targetDocLib, string subFolderName, string fileName, Stream fileContents, Dictionary<string, string> sharePointProperties, CultureInfo ci)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		EnsureReportCenterWebStructure(ci);
		SPFolder parentFolder = _rootFoldersCache[targetDocLib];
		string nativeName = ci.NativeName;
		string text = null;
		SPFolder val = FindOrCreateFolder(parentFolder, nativeName);
		if (!string.IsNullOrEmpty(subFolderName))
		{
			val = FindOrCreateFolder(val, subFolderName);
		}
		text = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { val.Url, fileName });
		SPFile val2 = val.Files.Add(text, fileContents, true);
		SPListItem item = val2.Item;
		if (item != null)
		{
			UpdateContentTypeIfNecessary(targetDocLib, item);
			UpdateFields(item, sharePointProperties);
			if (item.ModerationInformation != null)
			{
				if ((int)item.ModerationInformation.Status != 0)
				{
					item.ModerationInformation.Status = (SPModerationStatusType)0;
				}
				item.ModerationInformation.Comment = string.Empty;
				((SPItem)item).Update();
			}
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { _rcWeb.Url, text });
	}

	public void DeleteFile(ProjectServerReportCenter.DocLibrary targetDocLib, string subFolderName, string fileName, CultureInfo ci)
	{
		EnsureReportCenterWebStructure(ci);
		SPFolder parentFolder = _rootFoldersCache[targetDocLib];
		string nativeName = ci.NativeName;
		string text = null;
		SPFolder val = FindOrCreateFolder(parentFolder, nativeName);
		if (!string.IsNullOrEmpty(subFolderName))
		{
			val = FindOrCreateFolder(val, subFolderName);
		}
		text = SPUrlUtility.CombineUrl(val.Url, fileName);
		try
		{
			val.Files.Delete(text);
		}
		catch
		{
		}
	}

	public string ReadReportCenterLink(IPlatformContext context)
	{
		string text = null;
		Admin admin = new Admin(context);
		SiteMapDataSet siteMapDataSet = admin.ReadSiteMapTyped();
		SiteMapDataSet.SiteMapRow siteMapRow = (from row in siteMapDataSet.SiteMap.OfType<SiteMapDataSet.SiteMapRow>()
			where row.SM_UID == WSS.ReportCenterLinkUid || row.SM_UID == WSS.BusinessIntelligenceCenterLinkUid
			select row).FirstOrDefault();
		ULS.ShipAssertTag(1648835u, ULSCat.msoulscat_PS_ServerBI, siteMapRow != null);
		if (siteMapRow != null)
		{
			text = siteMapRow.SM_URL;
			ULS.SendTraceTag(1442380u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Getting the BI center link pageid = {0}, name = {1} from the PWA web", new object[2] { siteMapRow.SM_UID, text }));
		}
		else
		{
			ULS.SendTraceTag(1442381u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "BI center link not found"));
		}
		if (!string.IsNullOrEmpty(text))
		{
			return "ProjectBICenter";
		}
		return null;
	}

	private void Dispose(bool disposing)
	{
		if (_disposed)
		{
			return;
		}
		if (disposing)
		{
			if (_rcWeb != null)
			{
				_rcWeb.Dispose();
				_rcWeb = null;
			}
			if (_pwaSite != null)
			{
				_pwaSite.Dispose();
				_pwaSite = null;
			}
		}
		_disposed = true;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private unsafe void UpdateContentTypeIfNecessary(ProjectServerReportCenter.DocLibrary targetDocLib, SPListItem item)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		SPList parentList = item.ParentList;
		if (!parentList.ContentTypesEnabled)
		{
			return;
		}
		SPContentTypeId val = default(SPContentTypeId);
		switch (targetDocLib)
		{
		case ProjectServerReportCenter.DocLibrary.DataConnections:
			((SPContentTypeId)(ref val))._002Ector("0x010100629D00608F814dd6AC8A86903AEE72AA");
			break;
		case ProjectServerReportCenter.DocLibrary.Templates:
		case ProjectServerReportCenter.DocLibrary.Reports:
			((SPContentTypeId)(ref val))._002Ector("0x0101");
			break;
		default:
			throw new NotImplementedException(string.Format(CultureInfo.InvariantCulture, "There is no code to handle this document library: {0}", new object[1] { targetDocLib }));
		}
		SPContentTypeId val2;
		try
		{
			val2 = parentList.ContentTypes.BestMatch(val);
			if (!((SPContentTypeId)(ref val2)).IsChildOf(val))
			{
				ULS.SendTraceTag(1731358049u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to get the content type '{0}' for {1} document library. The 'best match' content type ({0}) is not a child of the requested one", new object[3]
				{
					((object)(*(SPContentTypeId*)(&val))/*cast due to .constrained prefix*/).ToString(),
					targetDocLib,
					((object)(*(SPContentTypeId*)(&val2))/*cast due to .constrained prefix*/).ToString()
				}));
				val2 = SPContentTypeId.Empty;
			}
		}
		catch (Exception ex)
		{
			val2 = SPContentTypeId.Empty;
			ULS.SendTraceTag(1702113382u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to get the content type '{0}' for {1} document library with an exception: {2}", new object[3]
			{
				((object)(*(SPContentTypeId*)(&val2))/*cast due to .constrained prefix*/).ToString(),
				targetDocLib,
				ex.ToString()
			}));
		}
		if (val2 == SPContentTypeId.Empty)
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.FailedToDeployContent, string.Format(CultureInfo.InvariantCulture, "Could not find the content type for items in {0} document library ({1})", new object[2]
			{
				targetDocLib,
				((object)(*(SPContentTypeId*)(&val2))/*cast due to .constrained prefix*/).ToString()
			}));
		}
		((SPItem)item)["ContentTypeId"] = val2;
	}

	private void FindListTemplates(SPWeb web, out SPListTemplate connectionsListTemplate, out SPListTemplate reportsListTemplate)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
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
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.InvalidWeb, "Failed to ensure the structure: The list template \"doclib\" was not found");
		}
		if (connectionsListTemplate == null)
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.InvalidWeb, "Failed to ensure the structure: The list template \"BIDataConnectionsLib\" was not found");
		}
	}

	private SPList FindListFromWebProperties(SPWeb web, string propertyName)
	{
		if (((StringDictionary)(object)web.Properties).ContainsKey(propertyName))
		{
			string text = ((StringDictionary)(object)web.Properties)[propertyName];
			if (text == null || !PSUtility.TryParseGuid(text, out var guid))
			{
				guid = Guid.Empty;
				ULS.SendTraceTag(1731358050u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to read property [{0}] from web '{1}': The string '{2}' is not a valid Guid", new object[3]
				{
					propertyName,
					web.Url,
					(text == null) ? "<NULL>" : text
				}));
			}
			if (guid != Guid.Empty)
			{
				try
				{
					return web.Lists[guid];
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1731358051u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to read property [{0}] from web '{1}', with exception: {2}", new object[3]
					{
						propertyName,
						web.Url,
						ex.ToString()
					}));
					throw;
				}
			}
		}
		ULS.SendTraceTag(1731358052u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "The web '{0}' doesn't have the [{1}] property defined", new object[2] { web.Url, propertyName }));
		return null;
	}

	private SPList FindListsByUrl(SPWeb web, string listUrl)
	{
		try
		{
			return web.GetList(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { web.Url, listUrl }));
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(1731358053u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The list with url={0}/{1} was not found. The list will be created automatically", new object[2] { web.Url, listUrl }));
			return null;
		}
	}

	private void EnsureList(SPWeb rcWeb, out SPList list, string url, string docLibTitle, string docDescription, SPListTemplate template, string propertyName)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected I4, but got Unknown
		ULS.SendTraceTag(2484054u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "List Name is {0}", new object[1] { docLibTitle }));
		list = FindListsByUrl(rcWeb, url);
		Guid guid;
		if (list == null)
		{
			guid = rcWeb.Lists.Add(docLibTitle, docDescription, url, template.FeatureId.ToString(string.Empty, CultureInfo.InvariantCulture), (int)template.Type, System.Convert.ToString(template.Type, CultureInfo.InvariantCulture), (QuickLaunchOptions)1);
			list = rcWeb.Lists[guid];
		}
		else
		{
			guid = list.ID;
		}
		try
		{
			if (((StringDictionary)(object)rcWeb.Properties).ContainsKey(propertyName))
			{
				((StringDictionary)(object)rcWeb.Properties)[propertyName] = guid.ToString(string.Empty, CultureInfo.InvariantCulture);
			}
			else
			{
				((StringDictionary)(object)rcWeb.Properties).Add(propertyName, guid.ToString(string.Empty, CultureInfo.InvariantCulture));
			}
			rcWeb.Properties.Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1731358054u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to set the site ({0}) property [{1}] with the list UID '{2}' with exception: {3}", rcWeb.Url, propertyName, guid, ex.ToString()));
			throw;
		}
	}

	private bool RootFoldersNeedRefresh()
	{
		if (_rootFoldersCache == null || _rootFoldersCache.Count == 0)
		{
			return true;
		}
		if (!_rootFoldersCache.ContainsKey(ProjectServerReportCenter.DocLibrary.DataConnections) || _rootFoldersCache[ProjectServerReportCenter.DocLibrary.DataConnections] == null)
		{
			return true;
		}
		if (!_rootFoldersCache.ContainsKey(ProjectServerReportCenter.DocLibrary.Templates) || _rootFoldersCache[ProjectServerReportCenter.DocLibrary.Templates] == null)
		{
			return true;
		}
		if (!_rootFoldersCache.ContainsKey(ProjectServerReportCenter.DocLibrary.Reports) || _rootFoldersCache[ProjectServerReportCenter.DocLibrary.Reports] == null)
		{
			return true;
		}
		return false;
	}

	private void CacheFolder(ProjectServerReportCenter.DocLibrary docLib, SPFolder folder)
	{
		if (_rootFoldersCache.ContainsKey(docLib))
		{
			_rootFoldersCache[docLib] = folder;
		}
		else
		{
			_rootFoldersCache.Add(docLib, folder);
		}
	}

	private SPFolder FindOrCreateFolder(SPFolder parentFolder, string subFolderName)
	{
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		if (parentFolder == null || !parentFolder.Exists)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Cannot get the folder '{0}'. The given parent is invalid", new object[1] { subFolderName }));
		}
		ULS.SendTraceTag(2433178u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "Parent Folder and SubFolder are", new object[2] { parentFolder, subFolderName }));
		string text = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { parentFolder.Url, subFolderName });
		SPFolder val = parentFolder.ParentWeb.GetFolder(text);
		if (val == null || !val.Exists)
		{
			ULS.SendTraceTag(2433179u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Creating the subFolder {0} ", new object[1] { subFolderName }));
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
					ULS.SendTraceTag(1702113383u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to set the folder title for '{0}' ({1})", new object[3]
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

	public bool UpdateFields(SPListItem item, Dictionary<string, string> sharePointProperties)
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
				ULS.SendTraceTag(1667461169u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Failed to get the '{0}' field for the item '{1}' with an exception: {2}", new object[3]
				{
					key,
					item.Url,
					ex.ToString()
				}));
				val = null;
			}
			if (val == null)
			{
				ULS.SendTraceTag(1667461170u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "The item '{0}' doesn't have a '{1}' field", new object[2] { item.Url, key }));
				continue;
			}
			try
			{
				item[val.Id] = sharePointProperties[key];
				list.Add(val.Id);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1667461171u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Failed to set the '{0}' field for the item '{1}' with an exception: {2}", new object[3]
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
			ULS.SendTraceTag(1667461172u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Failed to update the item '{0}' with an exception: {1}", new object[2]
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
				ULS.SendTraceTag(1681406007u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Failed to update the fields of item '{0}', even after reseting their values to null. Exception: {1}", new object[2]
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
