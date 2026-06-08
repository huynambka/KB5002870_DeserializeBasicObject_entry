using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class NameValuePropertyBag : List<NameValuePair>
{
	public NameValuePropertyBag()
	{
	}

	public NameValuePropertyBag(List<NameValuePair> nameValuePairs)
		: base((IEnumerable<NameValuePair>)nameValuePairs)
	{
	}
}
