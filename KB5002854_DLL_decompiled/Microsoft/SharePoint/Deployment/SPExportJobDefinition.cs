using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.SharePoint.Deployment;

[Guid("C3565D38-3CEB-4FA3-B89F-AFE7F80A53CA")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class SPExportJobDefinition : SPUnattachedContentDatabaseJobDefinition
{
	[Persisted]
	private bool m_Overwrite;

	[Persisted]
	private string m_Filename;

	[Persisted]
	private string m_Url;

	[Persisted]
	private SPIncludeVersions m_Versions = SPIncludeVersions.All;

	[Persisted]
	private bool m_IncludeUserSecurity;

	[Persisted]
	private Guid m_WebId = Guid.Empty;

	[Persisted]
	private Guid m_ListId = Guid.Empty;

	public override string DisplayName => SPResource.GetString("ExportTimerJobName");

	public string Url => m_Url;

	public Guid WebId
	{
		get
		{
			return m_WebId;
		}
		set
		{
			m_WebId = value;
		}
	}

	public Guid ListId
	{
		get
		{
			return m_ListId;
		}
		set
		{
			m_ListId = value;
		}
	}

	public string Filename => m_Filename;

	public string LogFilename => m_Filename + ".export.log";

	public bool Overwrite => m_Overwrite;

	public override string Description => SPResource.GetString("ExportJobDefinitionDesctiption");

	public SPExportJobDefinition()
	{
	}

	public SPExportJobDefinition(SPSite site, string url, string filename, bool overwrite, SPIncludeVersions versions, bool includeUserSecurty)
		: base("Export Site", site)
	{
		m_Filename = filename;
		m_Overwrite = overwrite;
		m_Url = url;
		m_Versions = versions;
		m_IncludeUserSecurity = includeUserSecurty;
	}

	public override void Run()
	{
		SPExportSettings sPExportSettings = new SPExportSettings();
		SPExport sPExport = new SPExport(sPExportSettings);
		sPExportSettings.CommandLineVerbose = false;
		sPExportSettings.HaltOnNonfatalError = false;
		sPExportSettings.HaltOnWarning = false;
		sPExportSettings.ExportMethod = SPExportMethodType.ExportAll;
		sPExportSettings.FileCompression = true;
		sPExportSettings.ExcludeDependencies = true;
		sPExportSettings.SiteUrl = base.SiteCollectionUrl;
		sPExportSettings.FileLocation = Path.GetDirectoryName(m_Filename);
		sPExportSettings.BaseFileName = Path.GetFileName(m_Filename);
		sPExportSettings.LogFilePath = LogFilename;
		sPExportSettings.IncludeVersions = m_Versions;
		if (m_IncludeUserSecurity)
		{
			sPExportSettings.IncludeSecurity = SPIncludeSecurity.All;
		}
		else
		{
			sPExportSettings.IncludeSecurity = SPIncludeSecurity.None;
		}
		if (!base.Database.IsAttachedToFarm)
		{
			sPExportSettings.UnattachedContentDatabase = base.Database;
		}
		sPExportSettings.OverwriteExistingDataFile = m_Overwrite;
		if (WebId != Guid.Empty)
		{
			using SPSite sPSite = base.Database.Sites[base.SiteCollectionUrl];
			using SPWeb sPWeb = sPSite.AllWebs[WebId];
			SPExportObject sPExportObject = new SPExportObject();
			sPExportObject.ExcludeChildren = false;
			if (ListId == Guid.Empty)
			{
				sPExportObject.Id = WebId;
				sPExportObject.Type = SPDeploymentObjectType.Web;
				sPExportObject.Url = sPWeb.ServerRelativeUrl;
			}
			else
			{
				sPExportObject.Id = ListId;
				sPExportObject.Type = SPDeploymentObjectType.List;
			}
			sPExportSettings.ExportObjects.Add(sPExportObject);
		}
		sPExport.Run();
	}
}
