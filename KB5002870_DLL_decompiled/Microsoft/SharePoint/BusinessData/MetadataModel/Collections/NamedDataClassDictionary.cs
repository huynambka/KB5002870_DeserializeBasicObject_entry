using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class NamedDataClassDictionary : ReadOnlyNamedMetadataObjectDictionary<IDataClass>, INamedDataClassDictionary, IReadOnlyNamedDictionary<IDataClass>, IReadOnlyDictionary<string, IDataClass>, IReadOnlyCollection<KeyValuePair<string, IDataClass>>, IEnumerable<KeyValuePair<string, IDataClass>>, IEnumerable
{
	public override KeyValuePair<string, IDataClass> this[int index] => base[index];

	public NamedDataClassDictionary()
		: base(5)
	{
	}

	public NamedDataClassDictionary(int size)
		: base(size)
	{
	}
}
