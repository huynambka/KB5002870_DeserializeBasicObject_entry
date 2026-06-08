using System.IO;

namespace Microsoft.Office.Server.Search.Connector;

public interface ICacheableItemInfo : IItemInfo, IInfo
{
	void SerializeItem(Stream output);
}
