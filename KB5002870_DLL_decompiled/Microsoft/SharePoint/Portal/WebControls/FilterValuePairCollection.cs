using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[TypeConverter(typeof(FilterValuePairCollectionTypeConverter))]
public sealed class FilterValuePairCollection : List<FilterValuePair>
{
	public FilterValuePairCollection()
	{
	}

	public FilterValuePairCollection(IEnumerable<FilterValuePair> list)
		: base(list)
	{
	}
}
