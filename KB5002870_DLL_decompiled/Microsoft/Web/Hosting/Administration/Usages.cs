using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class Usages : List<Usage>
{
	public Usages()
	{
	}

	public Usages(List<Usage> usages)
		: base((IEnumerable<Usage>)usages)
	{
	}
}
