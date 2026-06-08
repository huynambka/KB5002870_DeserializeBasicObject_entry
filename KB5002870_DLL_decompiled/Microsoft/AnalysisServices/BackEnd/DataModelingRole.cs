using System;
using System.Collections.Generic;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public abstract class DataModelingRole : IDataModelingObject
{
	protected DataModelingSandbox sandbox;

	public string Id { get; protected set; }

	public string Name { get; set; }

	public string Description { get; set; }

	public DataModelingRoleMemberCollection Members { get; protected set; }

	public DataModelingRoleExternalMemberCollection ExternalMembers { get; protected set; }

	public DataModelingRolePermission Permission { get; set; }

	public event EventHandler<PropertyValueChangedEventArgs> PropertyChanged
	{
		add
		{
		}
		remove
		{
		}
	}

	protected DataModelingRole(DataModelingSandbox sandbox, string id, string name, string description, DataModelingRolePermission permission)
	{
		this.sandbox = sandbox;
		Id = id;
		Name = name;
		Description = description;
		Permission = permission;
	}

	public abstract void Delete();

	public abstract void Update(DataModelingSandbox sandbox, string name, string description, IEnumerable<string> roleMembers, DataModelingRolePermission permission, Dictionary<string, string> tableDaxPairs);

	private void OnPropertyChanged()
	{
	}
}
