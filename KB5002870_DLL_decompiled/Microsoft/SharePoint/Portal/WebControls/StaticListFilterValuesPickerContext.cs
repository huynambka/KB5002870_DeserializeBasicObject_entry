using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class StaticListFilterValuesPickerContext : ListFilterValuesPickerUIContextBase
{
	private Collection<FilterValuePair> userDefinedValues = new Collection<FilterValuePair>();

	public Collection<FilterValuePair> UserDefinedValues => userDefinedValues;
}
