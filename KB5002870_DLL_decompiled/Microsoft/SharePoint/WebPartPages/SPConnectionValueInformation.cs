using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPConnectionValueInformation
{
	private bool _isValueLookupId;

	public bool IsValueLookupId
	{
		get
		{
			return _isValueLookupId;
		}
		set
		{
			_isValueLookupId = value;
		}
	}
}
