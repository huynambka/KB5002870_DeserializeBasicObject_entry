using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ITransformableFilterValues
{
	bool AllowAllValue { get; }

	bool AllowEmptyValue { get; }

	bool AllowMultipleValues { get; }

	string ParameterName { get; }

	ReadOnlyCollection<string> ParameterValues { get; }
}
