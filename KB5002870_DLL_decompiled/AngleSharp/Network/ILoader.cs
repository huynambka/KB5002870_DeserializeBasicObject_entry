using System.Collections.Generic;

namespace AngleSharp.Network;

public interface ILoader
{
	IEnumerable<IDownload> GetDownloads();
}
