using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class NamedMethodInstanceDictionary : ReadOnlyNamedMetadataObjectDictionary<IMethodInstance>, INamedMethodInstanceDictionary, IReadOnlyNamedDictionary<IMethodInstance>, IReadOnlyDictionary<string, IMethodInstance>, IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>, IEnumerable<KeyValuePair<string, IMethodInstance>>, IEnumerable
{
	public override KeyValuePair<string, IMethodInstance> this[int index] => base[index];

	public NamedMethodInstanceDictionary()
		: base(5)
	{
	}

	public NamedMethodInstanceDictionary(int size)
		: base(size)
	{
	}
}
