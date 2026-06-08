using System;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

internal class MailUri : ExchangeServerObjectUri
{
	protected override string Scheme => "mail";

	public override IEntity Entity
	{
		get
		{
			if (entity == null)
			{
				entity = base.Catalog.GetEntity("Exchange", "Mail");
			}
			return entity;
		}
	}

	public MailUri()
	{
	}

	internal MailUri(Uri startAddress)
		: base(startAddress)
	{
	}
}
