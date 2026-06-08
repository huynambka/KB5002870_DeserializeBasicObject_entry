using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal class ContentManager
{
	protected IMetadataLoader _metadata;

	protected ISharePointUpdate _sharePointWrapper;

	private string _prototypesFolder;

	public ContentManager(IMetadataLoader metadata, ISharePointUpdate spWrapper, string prototypesFolder)
	{
		_metadata = metadata;
		_sharePointWrapper = spWrapper;
		_prototypesFolder = prototypesFolder.TrimEnd('\\');
	}

	public virtual bool DeployContent(Dictionary<ProjectServerReportCenter.ContentTarget, DeployDataSourceInfo> dbsInfo, IEnumerable<CultureInfo> culturesForContent)
	{
		bool result = true;
		for (int i = 0; i < _metadata.MetadataItemsCount; i++)
		{
			if (!_metadata.IsMetadataItemActive(i))
			{
				continue;
			}
			MetadataItemBase metadataItem = _metadata.GetMetadataItem(i);
			DeployDataSourceInfo deployDataSourceInfo;
			try
			{
				deployDataSourceInfo = metadataItem.FindTargetDBInfo(dbsInfo);
			}
			catch (PsReportCenterException ex)
			{
				ULS.SendTraceTag(1702066488u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to determine the target DBInfo for '{0}': {1}", new object[2] { metadataItem.Id, ex.Message }));
				deployDataSourceInfo = null;
			}
			if (deployDataSourceInfo == null)
			{
				continue;
			}
			foreach (CultureInfo item in culturesForContent)
			{
				ULS.SendTraceTag(5624018u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.VerboseEx, "Deploying content for culture: " + item.Name);
				if (!DeployItem(i, deployDataSourceInfo, item))
				{
					result = false;
				}
				else
				{
					_metadata.PushAttributeToDependents(metadataItem, item);
				}
			}
		}
		return result;
	}

	public virtual bool DeleteContent(Dictionary<ProjectServerReportCenter.ContentTarget, DeployDataSourceInfo> dbsInfo, IEnumerable<CultureInfo> culturesForContent)
	{
		bool result = true;
		for (int i = 0; i < _metadata.MetadataItemsCount; i++)
		{
			MetadataItemBase metadataItem = _metadata.GetMetadataItem(i);
			DeployDataSourceInfo deployDataSourceInfo;
			try
			{
				deployDataSourceInfo = metadataItem.FindTargetDBInfo(dbsInfo);
			}
			catch (PsReportCenterException ex)
			{
				ULS.SendTraceTag(1709711u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to determine the target DBInfo for '{0}': {1}", new object[2] { metadataItem.Id, ex.Message }));
				deployDataSourceInfo = null;
			}
			if (deployDataSourceInfo == null)
			{
				continue;
			}
			foreach (CultureInfo item in culturesForContent)
			{
				if (!DeleteItem(i, deployDataSourceInfo, item))
				{
					result = false;
				}
			}
		}
		return result;
	}

	protected virtual bool DeployItem(int itemIndex, DeployDataSourceInfo dbInfo, CultureInfo contentCulture)
	{
		MetadataItemBase metadataItem = _metadata.GetMetadataItem(itemIndex);
		try
		{
			using (Stream fileContents = metadataItem.GetItemContentForCulture(_prototypesFolder, dbInfo, contentCulture))
			{
				string subfolderNameForCulture = metadataItem.GetSubfolderNameForCulture(dbInfo, contentCulture);
				string sharePointFileNameForCulture = metadataItem.GetSharePointFileNameForCulture(contentCulture);
				ULS.SendTraceTag(2433170u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.VerboseEx, "SubFolderName and FileName are: '{0}' - {1}", PIIUtility.FormatForPIIScrub(subfolderNameForCulture), PIIUtility.FormatForPIIScrub(sharePointFileNameForCulture));
				Dictionary<string, string> dictionary = null;
				string[] existingPropertiesNames = metadataItem.GetExistingPropertiesNames();
				if (existingPropertiesNames != null && existingPropertiesNames.Length > 0)
				{
					dictionary = new Dictionary<string, string>();
					string[] array = existingPropertiesNames;
					foreach (string text in array)
					{
						string propertyValueForCulture = metadataItem.GetPropertyValueForCulture(text, contentCulture);
						dictionary.Add(text, propertyValueForCulture);
					}
				}
				string fullUrl = _sharePointWrapper.UploadFile(metadataItem.TargetDocLib, subfolderNameForCulture, sharePointFileNameForCulture, fileContents, dictionary, contentCulture);
				metadataItem.RememberItemUrlForCulture(fullUrl, contentCulture);
			}
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1702066489u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to deploy '{0}': {1}", new object[2] { metadataItem.Id, ex.Message }));
			ULS.SendTraceTag(1702066736u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to deploy '{0}'. Stack trace: {1}", new object[2]
			{
				metadataItem.Id,
				ex.ToString()
			}));
			_metadata.DeactivateMetadataItem(itemIndex);
			return false;
		}
	}

	protected virtual bool DeleteItem(int itemIndex, DeployDataSourceInfo dbInfo, CultureInfo contentCulture)
	{
		MetadataItemBase metadataItem = _metadata.GetMetadataItem(itemIndex);
		try
		{
			string subfolderNameForCulture = metadataItem.GetSubfolderNameForCulture(dbInfo, contentCulture);
			string sharePointFileNameForCulture = metadataItem.GetSharePointFileNameForCulture(contentCulture);
			_sharePointWrapper.DeleteFile(metadataItem.TargetDocLib, subfolderNameForCulture, sharePointFileNameForCulture, contentCulture);
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1709712u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to delete '{0}': {1}", new object[2] { metadataItem.Id, ex.Message }));
			ULS.SendTraceTag(1709713u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to delete '{0}'. Stack trace: {1}", new object[2]
			{
				metadataItem.Id,
				ex.ToString()
			}));
			return false;
		}
	}
}
