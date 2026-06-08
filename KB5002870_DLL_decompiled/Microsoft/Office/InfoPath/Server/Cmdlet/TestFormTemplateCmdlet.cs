using System.IO;
using System.Management.Automation;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

[Cmdlet("Test", "SPInfoPathFormTemplate")]
internal sealed class TestFormTemplateCmdlet : SPCmdlet
{
	private string _path;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public string Path
	{
		get
		{
			return _path;
		}
		set
		{
			_path = value;
		}
	}

	protected override void InternalProcessRecord()
	{
		if (!System.IO.Path.IsPathRooted(Path))
		{
			PathInfo val = ((PSCmdlet)this).CurrentProviderLocation(string.Empty);
			Path = val.Path + "/" + Path;
		}
		ConverterMessageCollection converterMessageCollection = FormTemplateCollection.VerifyFormTemplate(Path);
		foreach (ConverterMessage item in converterMessageCollection)
		{
			((Cmdlet)this).WriteObject((object)item.DetailedMessage);
		}
	}
}
