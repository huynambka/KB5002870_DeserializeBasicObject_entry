using System;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

internal abstract class ExchangeServerObjectUri : ExchangeServerUri
{
	protected ExchangeServerObjectUri()
	{
	}

	protected ExchangeServerObjectUri(Uri startAddress)
		: base(startAddress)
	{
	}

	internal override Uri ToUri()
	{
		if (base.Identity == null)
		{
			throw new BadRequestException(base.SourceUri);
		}
		return base.ToUri();
	}
}
