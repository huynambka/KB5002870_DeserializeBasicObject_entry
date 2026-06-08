using System.Collections;
using System.Collections.Specialized;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.Query;

[ClientCallableType(Name = "StringCollection", ServerTypeId = "{17C6C8BA-C570-4db1-993A-FBACF4E4EF07}", CollectionChildItemType = typeof(string))]
public sealed class ClientStringCollection : IEnumerable
{
	private StringCollection clientStringCollection;

	internal StringCollection ToStringCollection()
	{
		return clientStringCollection;
	}

	internal ClientStringCollection(StringCollection properties)
	{
		clientStringCollection = properties;
	}

	[ClientCallableMethod(RequiredRight = ResourceRight.None)]
	public ClientStringCollection()
	{
		clientStringCollection = new StringCollection();
	}

	public IEnumerator GetEnumerator()
	{
		return (IEnumerator)clientStringCollection.GetEnumerator();
	}

	[ClientCallableMethod(RequiredRight = ResourceRight.None)]
	public void Add(string property)
	{
		clientStringCollection.Add(property);
	}

	[ClientCallableMethod(RequiredRight = ResourceRight.None)]
	public void Clear()
	{
		clientStringCollection.Clear();
	}
}
