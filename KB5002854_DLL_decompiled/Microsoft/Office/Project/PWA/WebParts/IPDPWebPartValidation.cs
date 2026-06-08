using System.Collections.Generic;

namespace Microsoft.Office.Project.PWA.WebParts;

public interface IPDPWebPartValidation
{
	bool IsComplete();

	IEnumerable<string> GetIncompleteItems();
}
