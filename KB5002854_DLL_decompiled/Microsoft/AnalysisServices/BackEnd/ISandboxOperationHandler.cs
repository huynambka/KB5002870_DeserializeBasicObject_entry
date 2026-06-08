using System.Collections.Generic;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public interface ISandboxOperationHandler
{
	void ModifySandboxObjects(IEnumerable<Tuple<ObjectPath, object>> propertyValuePairs);
}
