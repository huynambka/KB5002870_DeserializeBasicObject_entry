using System.Collections.Generic;
using System.Net;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel.Yammer;

[DataContract]
internal class YammerCommentCountResponse : Dictionary<string, YammerCommentCount>, IVersionable<YammerCommentCountResponse>
{
	public YammerCommentCountResponse ToVersion(int version)
	{
		if (version == 1)
		{
			return this;
		}
		throw new MiddleTierException(DelveApiErrorCode.UnsupportedVersionRequested, "Unsupported version requested.", HttpStatusCode.NotAcceptable);
	}
}
