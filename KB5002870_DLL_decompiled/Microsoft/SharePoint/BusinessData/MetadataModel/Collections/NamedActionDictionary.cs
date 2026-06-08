using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class NamedActionDictionary : ReadOnlyNamedMetadataObjectDictionary<IAction>, INamedActionDictionary, IReadOnlyNamedDictionary<IAction>, IReadOnlyDictionary<string, IAction>, IReadOnlyCollection<KeyValuePair<string, IAction>>, IEnumerable<KeyValuePair<string, IAction>>, IEnumerable
{
	public override KeyValuePair<string, IAction> this[int index] => base[index];

	public NamedActionDictionary()
		: base(5)
	{
	}

	public NamedActionDictionary(int size)
		: base(size)
	{
	}
}
