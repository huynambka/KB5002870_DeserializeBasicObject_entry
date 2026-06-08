using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class NamedAssociationDictionary : ReadOnlyNamedMetadataObjectDictionary<IAssociation>, INamedAssociationDictionary, IReadOnlyNamedDictionary<IAssociation>, IReadOnlyDictionary<string, IAssociation>, IReadOnlyCollection<KeyValuePair<string, IAssociation>>, IEnumerable<KeyValuePair<string, IAssociation>>, IEnumerable
{
	public override KeyValuePair<string, IAssociation> this[int index] => base[index];

	public NamedAssociationDictionary()
		: base(5)
	{
	}

	public NamedAssociationDictionary(int size)
		: base(size)
	{
	}
}
