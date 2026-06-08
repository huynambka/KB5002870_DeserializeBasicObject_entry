using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class NamedMethodDictionary : ReadOnlyNamedMetadataObjectDictionary<IMethod>, INamedMethodDictionary, IReadOnlyNamedDictionary<IMethod>, IReadOnlyDictionary<string, IMethod>, IReadOnlyCollection<KeyValuePair<string, IMethod>>, IEnumerable<KeyValuePair<string, IMethod>>, IEnumerable
{
	public override KeyValuePair<string, IMethod> this[int index] => base[index];

	public NamedMethodDictionary()
		: base(5)
	{
	}

	public NamedMethodDictionary(int size)
		: base(size)
	{
	}
}
