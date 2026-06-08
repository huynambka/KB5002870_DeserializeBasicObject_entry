using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ObjectCache;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class KeyValuePair
{
	private string _propertyName;

	private string _value;

	public string PropertyName => _propertyName;

	public string Value => _value;

	public KeyValuePair(string propertyName, string value)
	{
		_propertyName = propertyName;
		_value = value;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return $"{_propertyName}:{_value}";
	}
}
