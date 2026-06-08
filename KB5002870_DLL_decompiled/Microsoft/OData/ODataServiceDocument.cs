using System.Collections.Generic;

namespace Microsoft.OData;

public sealed class ODataServiceDocument : ODataAnnotatable
{
	public IEnumerable<ODataEntitySetInfo> EntitySets { get; set; }

	public IEnumerable<ODataSingletonInfo> Singletons { get; set; }

	public IEnumerable<ODataFunctionImportInfo> FunctionImports { get; set; }
}
