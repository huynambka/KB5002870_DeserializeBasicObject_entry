using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.Query;

[ClientCallableType(Name = "QueryPropertyValue", ServerTypeId = "{B25BA502-71D7-4AE4-A701-4CA2FB1223BE}", ValueObject = true)]
[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
public class QueryPropertyValue
{
	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public int QueryPropertyValueTypeIndex { get; set; }

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public string StrVal { get; set; }

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public int IntVal { get; set; }

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public bool BoolVal { get; set; }

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public string[] StrArray { get; set; }

	public QueryPropertyValue()
	{
		QueryPropertyValueTypeIndex = 0;
	}
}
