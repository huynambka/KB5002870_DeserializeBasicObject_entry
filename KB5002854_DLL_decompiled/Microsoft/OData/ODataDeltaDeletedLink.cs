using System;

namespace Microsoft.OData;

public sealed class ODataDeltaDeletedLink : ODataDeltaLinkBase
{
	public ODataDeltaDeletedLink(Uri source, Uri target, string relationship)
		: base(source, target, relationship)
	{
	}
}
