using System;

namespace Microsoft.OData;

public abstract class ODataServiceDocumentElement : ODataAnnotatable
{
	public Uri Url { get; set; }

	public string Name { get; set; }

	public string Title { get; set; }
}
