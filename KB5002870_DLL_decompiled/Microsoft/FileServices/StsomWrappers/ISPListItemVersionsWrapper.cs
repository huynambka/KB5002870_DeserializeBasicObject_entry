using System.Collections;
using System.Collections.Generic;

namespace Microsoft.FileServices.StsomWrappers;

internal interface ISPListItemVersionsWrapper : IEnumerable<ISPListItemVersionWrapper>, IEnumerable
{
	int Count { get; }

	ISPListItemVersionWrapper GetByVersionId(int id);

	ISPListItemVersionWrapper GetByLabel(string label);

	void RestoreByLabel(string label);

	void RestoreById(int id);
}
