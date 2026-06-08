using System.Collections.Generic;
using System.Xml;

namespace Microsoft.SharePoint.Deployment;

internal class ExportStreamingContext : DeploymentStreamingContext
{
	private XmlTextWriter m_xmlWriter;

	private SPExportSettings m_settings;

	private ExportRequirementsManager m_RequirementsManager;

	private List<DeploymentObject> m_ProcessLast;

	internal List<DeploymentObject> ProcessLast => m_ProcessLast;

	internal ExportDataFileManager ExportFileManager => base.FileManager as ExportDataFileManager;

	internal new ExportObjectManager ObjectManager => base.ObjectManager as ExportObjectManager;

	internal ExportRequirementsManager RequirementsManager => m_RequirementsManager;

	internal XmlTextWriter XmlWriter
	{
		get
		{
			return m_xmlWriter;
		}
		set
		{
			m_xmlWriter = value;
		}
	}

	internal SPExportSettings Settings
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

	public ExportStreamingContext()
	{
	}

	public ExportStreamingContext(XmlTextWriter xmlWriter, SPExportSettings settings, ExportObjectManager objectManager, ExportDataFileManager exportFileManager, ExportRequirementsManager requirementsManager, ViewFormsList viewForms)
		: base(objectManager, exportFileManager, viewForms)
	{
		m_xmlWriter = xmlWriter;
		m_settings = settings;
		m_RequirementsManager = requirementsManager;
		m_ProcessLast = new List<DeploymentObject>();
	}
}
