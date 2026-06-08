using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal class SharePointUpdateObject : ISharePointUpdate
{
	private Dictionary<ProjectServerReportCenter.DocLibrary, SPFolder> _rootFoldersCache;

	private string _webUrl;

	public SharePointUpdateObject(SPWeb web)
	{
		_webUrl = web.Url;
		BuildRootFolderCache(web);
	}

	public string UploadFile(ProjectServerReportCenter.DocLibrary targetDocLib, string subFolderName, string fileName, Stream fileContents, Dictionary<string, string> sharePointProperties, CultureInfo ci)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		SPFolder parentFolder = _rootFoldersCache[targetDocLib];
		string nativeName = ci.NativeName;
		string text = null;
		SPFolder val = SharePointHelperUtility.FindOrCreateFolder(parentFolder, nativeName);
		if (!string.IsNullOrEmpty(subFolderName))
		{
			val = SharePointHelperUtility.FindOrCreateFolder(val, subFolderName);
		}
		text = SPUrlUtility.CombineUrl(val.Url, fileName);
		SPFile val2 = val.Files.Add(text, fileContents, true);
		SPListItem item = val2.Item;
		if (item != null)
		{
			SharePointHelperUtility.UpdateFields(item, sharePointProperties);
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
		return SPUrlUtility.CombineUrl(_webUrl, text);
	}

	public void DeleteFile(ProjectServerReportCenter.DocLibrary targetDocLib, string subFolderName, string fileName, CultureInfo ci)
	{
		SPFolder parentFolder = _rootFoldersCache[targetDocLib];
		string nativeName = ci.NativeName;
		string text = null;
		SPFolder val = SharePointHelperUtility.FindOrCreateFolder(parentFolder, nativeName);
		if (!string.IsNullOrEmpty(subFolderName))
		{
			val = SharePointHelperUtility.FindOrCreateFolder(val, subFolderName);
		}
		text = SPUrlUtility.CombineUrl(val.Url, fileName);
		try
		{
			val.Files.Delete(text);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5624019u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, "Failed to delete file {0}. Exception{1}", fileName, ex.Message);
		}
	}

	private void BuildRootFolderCache(SPWeb web)
	{
		string serverRelativeUrl = web.ServerRelativeUrl;
		_rootFoldersCache = new Dictionary<ProjectServerReportCenter.DocLibrary, SPFolder>();
		try
		{
			_rootFoldersCache.Add(ProjectServerReportCenter.DocLibrary.DataConnections, web.GetList(SPUrlUtility.CombineUrl(serverRelativeUrl, "PWADataConnections")).RootFolder);
			_rootFoldersCache.Add(ProjectServerReportCenter.DocLibrary.Reports, web.GetList(SPUrlUtility.CombineUrl(serverRelativeUrl, "PWAReports")).RootFolder);
			_rootFoldersCache.Add(ProjectServerReportCenter.DocLibrary.Templates, web.GetList(SPUrlUtility.CombineUrl(serverRelativeUrl, "PWATemplates")).RootFolder);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5624020u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, "Exception in building the root folder cache. Exception: Message: {0} StackTrace: {1}", ex.Message, ex.StackTrace);
			throw;
		}
	}
}
