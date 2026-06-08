using System.Xml;

namespace Microsoft.SharePoint.Deployment;

internal class ImportStreamingContext : DeploymentStreamingContext
{
	private XmlReader m_xmlReader;

	private SPImportSettings m_settings;

	internal XmlReader XmlReader
	{
		get
		{
			return m_xmlReader;
		}
		set
		{
			m_xmlReader = value;
		}
	}

	internal ImportDataFileManager ImportFileManager => base.FileManager as ImportDataFileManager;

	internal new ImportObjectManager ObjectManager => base.ObjectManager as ImportObjectManager;

	internal SPImportSettings Settings
	{
		get
		{
			return m_settings;
		}
		set
		{
			m_settings = value;
		}
	}

	public ImportStreamingContext(ImportObjectManager objectManager, ImportDataFileManager importFileManager, SPImportSettings importSettings, ViewFormsList viewList)
		: base(objectManager, importFileManager, viewList)
	{
		m_settings = importSettings;
	}
}
