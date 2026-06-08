using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Generic;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "1849DC80-6AED-4acc-A38F-18CAF1D7A216", CollectionChildItemType = typeof(Label), ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class LabelCollection : PropertyCollection<Label>
{
	private LabelCollection()
	{
	}

	internal LabelCollection(Collection<Label> collection)
		: base(collection)
	{
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, CacheReturnValue = true, CaseInsensitiveCache = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal Label GetByValue(string index)
	{
		return base[index];
	}

	internal override string GetStringIndex(Label collectionMember)
	{
		CommonUtilities.ConfirmNotNull(collectionMember, "collectionMember");
		return collectionMember.Value;
	}
}
