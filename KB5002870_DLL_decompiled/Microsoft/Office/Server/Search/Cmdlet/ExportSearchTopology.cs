using System.IO;
using System.Management.Automation;
using System.Xml;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.Office.Server.Search.Administration.TopologyExport;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Export", "SPEnterpriseSearchTopology", SupportsShouldProcess = true)]
internal sealed class ExportSearchTopology : SPCmdlet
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
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		SearchServiceApplication val = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		TopologySettings val2 = new TopologySettings(val);
		Directory.SetCurrentDirectory(((PSCmdlet)this).SessionState.Path.CurrentFileSystemLocation.Path);
		using TextWriter w = new StreamWriter(Filename);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(w);
		xmlTextWriter.Formatting = Formatting.Indented;
		xmlTextWriter.Indentation = 4;
		XmlTextWriter xmlTextWriter2 = xmlTextWriter;
		SearchTopology val3 = (SearchTopology)val.ActiveTopology;
		SearchTopologyXmlTransformer.WriteTopologyToXml(val3, val2, (XmlWriter)xmlTextWriter2);
	}
}
