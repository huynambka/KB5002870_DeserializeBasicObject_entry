using System.Management.Automation;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

[Cmdlet("Add", "SPInfoPathUserAgent", SupportsShouldProcess = true)]
internal sealed class AddUserAgentCmdlet : SPNewCmdletBase<ExemptUserAgent>
{
	private string _name;

	private ExemptUserAgentCollection _euaCollection;

	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true, Position = 0)]
	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	protected override bool RequireUserMachineAdmin()
	{
		return true;
	}

	protected override void InternalBeginProcessing()
	{
		_euaCollection = FormsService.GetLocal().ExemptUserAgents;
	}

	protected override ExemptUserAgent CreateDataObject()
	{
		_euaCollection.Add(Name);
		return ((SPPersistedObjectCollection<ExemptUserAgent>)(object)_euaCollection).GetValue<ExemptUserAgent>(Name);
	}
}
