using System.IO;

namespace Microsoft.SharePoint.Deployment;

internal abstract class RequirementsManager
{
	internal const string g_RequirementFile = "Requirements.xml";

	private FileInfo m_RequirementFile;

	private string m_RequirementFileName;

	private SPLanguageCollection m_Languages;

	private SPSite m_Site;

	protected DataFileManager m_DataFileManager;

	internal SPSite Site
	{
		get
		{
			return m_Site;
		}
		set
		{
			m_Site = value;
		}
	}

	public FileInfo RequirementFile
	{
		get
		{
			if (m_RequirementFile == null)
			{
				string fileName = DataFileManager.SafePathCombine(m_DataFileManager.DataFilePath, "Requirements.xml");
				m_RequirementFile = new FileInfo(fileName);
			}
			return m_RequirementFile;
		}
	}

	public string RequirementFileName
	{
		get
		{
			if (m_RequirementFileName == null)
			{
				m_RequirementFileName = "Requirements.xml";
			}
			return m_RequirementFileName;
		}
	}

	public DataFileManager DataFileManager => m_DataFileManager;

	public SPLanguageCollection InstalledLanguages => m_Languages;

	public RequirementsManager(DataFileManager dataFileManager, SPSite site)
	{
		m_DataFileManager = dataFileManager;
		m_Site = site;
		SetInstalledLanguages(site);
	}

	private void SetInstalledLanguages(SPSite site)
	{
		m_Languages = SPLanguageSettings.GetInstalledLanguages(site.Request, null, site.CompatibilityLevel, 0u);
	}
}
