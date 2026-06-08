using System;

namespace Microsoft.SubstrateSearch.Api.PublicSchema;

public class Item : Result
{
	public DateTimeOffset CreatedDateTime { get; set; }

	public DateTimeOffset LastModifiedDateTime { get; set; }
}
