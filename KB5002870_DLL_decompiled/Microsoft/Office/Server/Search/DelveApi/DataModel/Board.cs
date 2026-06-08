using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public sealed class Board : IVersionable<Board>
{
	[DataMember]
	[Key]
	public string Name { get; set; }

	[DataMember]
	public IList<ContentItem> Items { get; set; }

	public Board ToVersion(int version)
	{
		if (version == 1)
		{
			return this;
		}
		if (version >= 1 && version < 1)
		{
			Board board = new Board();
			board.Name = Name;
			board.Items = Items.Select((ContentItem x) => x.ToVersion(version)).ToList();
			return board;
		}
		throw new MiddleTierException(DelveApiErrorCode.UnsupportedVersionRequested, "Unsupported version requested.", HttpStatusCode.NotAcceptable);
	}
}
