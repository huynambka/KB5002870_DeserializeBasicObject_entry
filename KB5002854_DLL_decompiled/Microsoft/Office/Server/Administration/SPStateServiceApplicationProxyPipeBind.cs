using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SPStateServiceApplicationProxyPipeBind : SPCmdletPipeBind<StateServiceApplicationProxy>
{
	private Guid _id;

	private string _name;

	public SPStateServiceApplicationProxyPipeBind(StateServiceApplicationProxy service)
		: base(service)
	{
	}

	public SPStateServiceApplicationProxyPipeBind(string input)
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
	public override StateServiceApplicationProxy Read()
	{
		StateServiceApplicationProxy result = null;
		if (_id != Guid.Empty)
		{
			result = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)StateServiceProxy.GetServiceProxy(SPFarm.Local)).ApplicationProxies).GetValue<StateServiceApplicationProxy>(_id);
		}
		else if (!string.IsNullOrEmpty(_name))
		{
			result = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)StateServiceProxy.GetServiceProxy(SPFarm.Local)).ApplicationProxies).GetValue<StateServiceApplicationProxy>(_name);
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Discover(StateServiceApplicationProxy Instance)
	{
		_id = ((SPPersistedObject)Instance).Id;
	}
}
