using System;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

internal class FolderUri : ExchangeServerObjectUri
{
	protected override string Scheme => "pf";

	public override IEntity Entity
	{
		get
		{
			if (entity == null)
			{
				entity = base.Catalog.GetEntity("Exchange", "Folder");
			}
			return entity;
		}
	}

	public FolderUri()
	{
	}

	internal FolderUri(Uri startAddress)
		: base(startAddress)
	{
	}
}
