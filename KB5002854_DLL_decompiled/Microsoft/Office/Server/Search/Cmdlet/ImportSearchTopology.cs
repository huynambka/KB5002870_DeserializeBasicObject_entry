using System.IO;
using System.Management.Automation;
using System.Xml;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.Office.Server.Search.Administration.TopologyExport;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Import", "SPEnterpriseSearchTopology", SupportsShouldProcess = true)]
internal sealed class ImportSearchTopology : SPCmdlet
{
	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SearchServiceApplicationPipeBind SearchApplication
	{
		get
		{
			return (SearchServiceApplicationPipeBind)((SPCmdlet)this).Fields["SearchApplication"];
		}
		set
		{
			((SPCmdlet)this).Fields["SearchApplication"] = value;
		}
	}

	[Parameter(Mandatory = true)]
	public string Filename
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["Filename"];
		}
		set
		{
			((SPCmdlet)this).Fields["Filename"] = value;
		}
	}

	protected override void InternalProcessRecord()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected O, but got Unknown
		SearchServiceApplication val = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		Directory.SetCurrentDirectory(((PSCmdlet)this).SessionState.Path.CurrentFileSystemLocation.Path);
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.CloseInput = true;
		xmlReaderSettings.XmlResolver = null;
		XmlReaderSettings settings = xmlReaderSettings;
		SearchTopology val2;
		using (XmlReader xmlReader = XmlReader.Create(new StreamReader(Filename), settings))
		{
			XmlDocument xmlDocument = SearchTopologyXmlTransformer.LoadXmlDocument(xmlReader);
			val2 = (SearchTopology)val.SearchTopologyManager.Create((ConstellationTypes)0);
			if (xmlDocument.DocumentElement != null && xmlDocument.DocumentElement.NamespaceURI == "http://schemas.microsoft.com/office/2009/SearchTopology")
			{
				TopologySettings val3 = new TopologySettings(xmlDocument);
				SearchTopologyXmlTransformer.ConvertO14TopologyToO15Topology(val3, val2, (SearchDatabaseTopologySettings)null);
			}
			else
			{
				if (xmlDocument.DocumentElement == null || !(xmlDocument.DocumentElement.NamespaceURI == "http://schemas.microsoft.com/office/2012/search/topology"))
				{
					throw new InvalidDataException("Input XML has an invalid namespace or invalid XML document.");
				}
				SearchDatabaseTopologySettings val4 = new SearchDatabaseTopologySettings();
				SearchTopologyXmlTransformer.ReadTopologyComponentsFromXml(xmlDocument, val2);
				SearchTopologyXmlTransformer.ReadDatabasesFromXml(xmlDocument, val4);
				DatabaseImportManager val5 = new DatabaseImportManager(val, val4);
				val5.ValidatePreConditions();
				val5.ImportDatabases();
			}
		}
		val2.Activate();
	}
}
