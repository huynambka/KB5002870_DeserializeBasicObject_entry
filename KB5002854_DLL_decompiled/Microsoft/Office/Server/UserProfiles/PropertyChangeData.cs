using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PropertyChangeData
{
	private List<object> values = new List<object>();

	public string Name { get; set; }

	public ChangeTypes ChangeType { get; set; }

	public object[] Values
	{
		get
		{
			return values.ToArray();
		}
		set
		{
			values.Clear();
			values.AddRange(value);
		}
	}

	internal IList<object> ValueCollection => values;

	public PropertyChangeData()
	{
	}

	internal PropertyChangeData(string name, ChangeTypes changeType)
	{
		Name = name;
		ChangeType = changeType;
	}
}
