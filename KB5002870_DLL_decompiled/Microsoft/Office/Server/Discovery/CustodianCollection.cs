using System.Collections.Generic;

namespace Microsoft.Office.Server.Discovery;

public class CustodianCollection : List<Custodian>
{
	internal CustodianCollection(IList<Custodian> custodians)
		: base((IEnumerable<Custodian>)custodians)
	{
	}
}
