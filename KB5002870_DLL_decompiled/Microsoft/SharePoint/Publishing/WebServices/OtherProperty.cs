using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebServices;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class OtherProperty
{
	private string currentKey;

	private string currentValue;

	public string Key
	{
		get
		{
			return currentKey;
		}
		set
		{
			currentKey = value;
		}
	}

	public string Value
	{
		get
		{
			return currentValue;
		}
		set
		{
			currentValue = value;
		}
	}
}
