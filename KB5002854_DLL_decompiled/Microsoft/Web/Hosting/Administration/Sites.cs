using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class Sites : List<Site>
{
	public Sites()
	{
	}

	public Sites(List<Site> sites)
		: base((IEnumerable<Site>)sites)
	{
	}
}
