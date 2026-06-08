using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SPStateDatabasePipeBind : SPCmdletPipeBind<StateDatabase>
{
	private Guid _id;

	private string _name;

	public SPStateDatabasePipeBind(StateDatabase service)
		: base(service)
	{
	}

	public SPStateDatabasePipeBind(string input)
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
	public override StateDatabase Read()
	{
		if (_id != Guid.Empty)
		{
			return (StateDatabase)(object)SPFarm.Local.GetObject(_id);
		}
		if (!string.IsNullOrEmpty(_name))
		{
			foreach (StateDatabase item in new SPPersistedTypeCollection<StateDatabase>(SPFarm.Local))
			{
				if (((SPPersistedObject)item).Name.Equals(_name, StringComparison.CurrentCultureIgnoreCase))
				{
					return item;
				}
			}
		}
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Discover(StateDatabase Instance)
	{
		_id = ((SPPersistedObject)Instance).Id;
	}
}
