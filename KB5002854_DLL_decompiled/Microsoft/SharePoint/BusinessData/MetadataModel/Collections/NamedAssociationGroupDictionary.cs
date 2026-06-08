using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class NamedAssociationGroupDictionary : ReadOnlyNamedMetadataObjectDictionary<IAssociationGroup>, INamedAssociationGroupDictionary, IReadOnlyNamedDictionary<IAssociationGroup>, IReadOnlyDictionary<string, IAssociationGroup>, IReadOnlyCollection<KeyValuePair<string, IAssociationGroup>>, IEnumerable<KeyValuePair<string, IAssociationGroup>>, IEnumerable
{
	public override KeyValuePair<string, IAssociationGroup> this[int index] => base[index];

	public NamedAssociationGroupDictionary()
		: base(5)
	{
	}

	public NamedAssociationGroupDictionary(int size)
		: base(size)
	{
	}
}
