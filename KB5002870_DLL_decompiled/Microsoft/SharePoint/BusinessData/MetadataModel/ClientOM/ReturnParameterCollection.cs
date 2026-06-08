using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;

[ClientCallableType(ServerTypeId = "48264C2B-6775-458B-88DE-0C2A11938A03", CollectionChildItemType = typeof(FieldValueDictionary))]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal class ReturnParameterCollection : ReadOnlyCollection<FieldValueDictionary>
{
	internal ReturnParameterCollection()
		: base(5)
	{
	}

	internal ReturnParameterCollection(int capacity)
		: base(capacity)
	{
	}
}
