using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class NamedEntityDictionary : ReadOnlyNamedMetadataObjectDictionary<IEntity>, INamedEntityDictionary, IReadOnlyNamedDictionary<IEntity>, IReadOnlyDictionary<string, IEntity>, IReadOnlyCollection<KeyValuePair<string, IEntity>>, IEnumerable<KeyValuePair<string, IEntity>>, IEnumerable
{
	public override KeyValuePair<string, IEntity> this[int index] => base[index];

	public NamedEntityDictionary()
		: base(5)
	{
	}

	public NamedEntityDictionary(int size)
		: base(size)
	{
	}
}
