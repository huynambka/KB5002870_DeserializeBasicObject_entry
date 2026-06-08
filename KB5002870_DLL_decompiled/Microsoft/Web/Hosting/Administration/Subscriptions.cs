using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class Subscriptions : List<Subscription>
{
	public Subscriptions()
	{
	}

	public Subscriptions(List<Subscription> subscriptions)
		: base((IEnumerable<Subscription>)subscriptions)
	{
	}
}
