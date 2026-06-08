using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
internal class PublicAzureSites : List<PublicAzureSite>
{
	public PublicAzureSites()
	{
	}

	public PublicAzureSites(List<PublicAzureSite> sites)
		: base((IEnumerable<PublicAzureSite>)sites)
	{
	}
}
