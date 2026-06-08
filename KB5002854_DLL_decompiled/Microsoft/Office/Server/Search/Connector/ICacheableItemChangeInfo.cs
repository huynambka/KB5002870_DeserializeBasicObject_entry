using System.IO;

namespace Microsoft.Office.Server.Search.Connector;

public interface ICacheableItemChangeInfo : IItemChangeInfo, IInfo
{
	void SerializeItem(Stream output);
}
