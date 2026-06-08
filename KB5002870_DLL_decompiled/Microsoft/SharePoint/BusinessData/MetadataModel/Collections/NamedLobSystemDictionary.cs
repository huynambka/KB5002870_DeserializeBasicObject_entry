using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class NamedLobSystemDictionary : ReadOnlyNamedMetadataObjectDictionary<ILobSystem>, INamedLobSystemDictionary, IReadOnlyNamedDictionary<ILobSystem>, IReadOnlyDictionary<string, ILobSystem>, IReadOnlyCollection<KeyValuePair<string, ILobSystem>>, IEnumerable<KeyValuePair<string, ILobSystem>>, IEnumerable
{
	public override KeyValuePair<string, ILobSystem> this[int index] => base[index];

	public NamedLobSystemDictionary()
		: base(5)
	{
	}

	public NamedLobSystemDictionary(int size)
		: base(size)
	{
	}
}
