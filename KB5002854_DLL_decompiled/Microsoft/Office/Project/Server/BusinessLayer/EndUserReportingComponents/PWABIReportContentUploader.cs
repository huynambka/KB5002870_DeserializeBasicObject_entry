using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal class PWABIReportContentUploader
{
	private IHelpersFactory _helpersFactory;

	private string _sourceRootFolderFullName;

	protected SPWeb _web;

	protected ProjectServerReportCenter.ContentTarget[] _targets;

	public PWABIReportContentUploader(SPWeb pwaWeb, ProjectServerReportCenter.ContentTarget[] contentTargets)
	{
		_web = pwaWeb;
		_targets = contentTargets;
	}

	public void UploadContent()
	{
		UpdateContentInternal(uploadContent: true);
	}

	public void DeleteContent()
	{
		UpdateContentInternal(uploadContent: false);
	}

	private void UpdateContentInternal(bool uploadContent)
	{
		_sourceRootFolderFullName = SharePointHelperUtility.GetSourceRootFolderName();
		IEnumerable<CultureInfo> culturesForProvisioning = GetCulturesForProvisioning();
		_helpersFactory = CreateHelpersFactory();
		IMetadataLoader metadataLoader = CreateMetadataLoader(culturesForProvisioning);
		string fileName = Path.Combine(_sourceRootFolderFullName, "ReportCenterContentMetadata.xml");
		metadataLoader.LoadFromFile(fileName);
		ContentManager contentManager = CreateContentManager(metadataLoader);
		IEnumerable<DeployDataSourceInfo> databaseInfoInformation = GetDatabaseInfoInformation();
		Dictionary<ProjectServerReportCenter.ContentTarget, DeployDataSourceInfo> dictionary = new Dictionary<ProjectServerReportCenter.ContentTarget, DeployDataSourceInfo>();
		foreach (DeployDataSourceInfo item in databaseInfoInformation)
		{
			dictionary.Add(item.Target, item);
		}
		try
		{
			if (uploadContent)
			{
				ULS.SendTraceTag(5624033u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, "DeployContent : Begin");
				contentManager.DeployContent(dictionary, culturesForProvisioning);
			}
			else
			{
				ULS.SendTraceTag(5624034u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, "DeleteContent : Begin");
				contentManager.DeleteContent(dictionary, culturesForProvisioning);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5624035u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to update content for Project Server. Stack trace: {0}", new object[1] { ex.ToString() }));
		}
	}

	private IHelpersFactory CreateHelpersFactory()
	{
		return new MetadataHelpersFactory();
	}

	private IMetadataLoader CreateMetadataLoader(IEnumerable<CultureInfo> cultures)
	{
		Dictionary<CultureInfo, Dictionary<Guid, string[]>> dictionary = new Dictionary<CultureInfo, Dictionary<Guid, string[]>>();
		foreach (CultureInfo culture in cultures)
		{
			if (!dictionary.ContainsKey(culture))
			{
				dictionary.Add(culture, SharePointHelperUtility.GetCustomFieldNames(culture));
			}
		}
		return new MetadataLoader(_helpersFactory, dictionary);
	}

	private ContentManager CreateContentManager(IMetadataLoader metadata)
	{
		return new ContentManager(metadata, new SharePointUpdateObject(_web), _sourceRootFolderFullName);
	}

	private IEnumerable<DeployDataSourceInfo> GetDatabaseInfoInformation()
	{
		List<DeployDataSourceInfo> list = new List<DeployDataSourceInfo>();
		ProjectServerReportCenter.ContentTarget[] targets = _targets;
		for (int i = 0; i < targets.Length; i++)
		{
			switch (targets[i])
			{
			case ProjectServerReportCenter.ContentTarget.ForOData:
				list.Add(GetODataInfo());
				break;
			case ProjectServerReportCenter.ContentTarget.ForOlapDb:
				list.Add(GetOLAPDatabaseInfo());
				break;
			}
		}
		return list;
	}

	protected virtual IEnumerable<CultureInfo> GetCulturesForProvisioning()
	{
		return SharePointHelperUtility.GetReportLanguages(SharePointHelperUtility.GetInstalledLanguages(_web), _sourceRootFolderFullName);
	}

	protected virtual DeployDataSourceInfo GetODataInfo()
	{
		DeployDataSourceInfo instance = DeployDataSourceInfo.GetInstance(_web.Url, "N/A", ProjectServerReportCenter.ContentTarget.ForOData);
		if (string.IsNullOrEmpty(instance.ServerName))
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.FailedToGetODataInfo, "Failed to get OData information");
		}
		return instance;
	}

	protected virtual DeployDataSourceInfo GetOLAPDatabaseInfo()
	{
		throw new NotImplementedException();
	}
}
