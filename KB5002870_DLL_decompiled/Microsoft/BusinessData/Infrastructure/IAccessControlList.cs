using System.Collections;
using System.Collections.Generic;

namespace Microsoft.BusinessData.Infrastructure;

public interface IAccessControlList : IEnumerable<IAccessControlEntry>, IEnumerable
{
	void Clear();

	void Add(IAccessControlEntry ace);

	bool AccessCheck(BdcRights rightsMask);

	IAccessControlList Clone();
}
