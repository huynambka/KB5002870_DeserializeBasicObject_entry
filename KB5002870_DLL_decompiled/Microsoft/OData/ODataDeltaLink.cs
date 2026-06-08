using System;

namespace Microsoft.OData;

public sealed class ODataDeltaLink : ODataDeltaLinkBase
{
	public ODataDeltaLink(Uri source, Uri target, string relationship)
		: base(source, target, relationship)
	{
	}
}
