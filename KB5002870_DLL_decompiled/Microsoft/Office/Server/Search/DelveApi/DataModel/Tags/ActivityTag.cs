using System.Net;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel.Tags;

[DataContract]
internal class ActivityTag : IVersionable<ActivityTag>
{
	public static string[] SelectProperties = new string[2] { "Title", "DocId" };

	[DataMember]
	public ulong Id { get; set; }

	[DataMember]
	public string Title { get; set; }

	[DataMember]
	public int Weight { get; set; }

	public ActivityTag ToVersion(int version)
	{
		if (version == 1)
		{
			return this;
		}
		throw new MiddleTierException(DelveApiErrorCode.UnsupportedVersionRequested, "Unsupported version requested.", HttpStatusCode.NotAcceptable);
	}
}
