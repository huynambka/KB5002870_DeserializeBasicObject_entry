using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class NamedActionParameterDictionary : ReadOnlyNamedMetadataObjectDictionary<IActionParameter>, INamedActionParameterDictionary, IReadOnlyNamedDictionary<IActionParameter>, IReadOnlyDictionary<string, IActionParameter>, IReadOnlyCollection<KeyValuePair<string, IActionParameter>>, IEnumerable<KeyValuePair<string, IActionParameter>>, IEnumerable
{
	public override KeyValuePair<string, IActionParameter> this[int index] => base[index];

	public NamedActionParameterDictionary()
		: base(5)
	{
	}

	public NamedActionParameterDictionary(int size)
		: base(size)
	{
	}
}
