using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class Users : List<User>
{
	public Users()
	{
	}

	public Users(List<User> users)
		: base((IEnumerable<User>)users)
	{
	}
}
