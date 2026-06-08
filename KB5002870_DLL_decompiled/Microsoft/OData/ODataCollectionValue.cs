using System.Collections.Generic;

namespace Microsoft.OData;

public sealed class ODataCollectionValue : ODataValue
{
	public string TypeName { get; set; }

	public IEnumerable<object> Items { get; set; }
}
