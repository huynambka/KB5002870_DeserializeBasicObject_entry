using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SPStateServiceApplicationPipeBind : SPCmdletPipeBind<StateServiceApplication>
{
	private Guid _id;

	private string _name;

	public SPStateServiceApplicationPipeBind(StateServiceApplication service)
		: base(service)
	{
	}

	public SPStateServiceApplicationPipeBind(string input)
	{
		try
		{
			_id = new Guid(input);
		}
		catch (FormatException)
		{
			_name = input;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override StateServiceApplication Read()
	{
		StateServiceApplication result = null;
		if (_id != Guid.Empty)
		{
			result = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)StateService.GetService(SPFarm.Local)).Applications).GetValue<StateServiceApplication>(_id);
		}
		else if (!string.IsNullOrEmpty(_name))
		{
			result = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)StateService.GetService(SPFarm.Local)).Applications).GetValue<StateServiceApplication>(_name);
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Discover(StateServiceApplication Instance)
	{
		_id = ((SPPersistedObject)Instance).Id;
	}
}
