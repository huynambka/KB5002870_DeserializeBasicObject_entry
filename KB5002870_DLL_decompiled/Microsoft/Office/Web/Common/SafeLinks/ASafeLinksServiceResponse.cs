using System.Net;
using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.SafeLinks;

[DataContract]
public abstract class ASafeLinksServiceResponse : ISafeLinksServiceResponse, IWireSerializable
{
	[DataMember]
	public bool WasSuccessful { get; set; }

	[DataMember]
	public HttpStatusCode StatusCode { get; set; }

	[DataMember]
	public string RedirectUri { get; set; }

	[DataMember]
	public string ErrorText { get; set; }

	protected ASafeLinksServiceResponse(bool success)
	{
		WasSuccessful = success;
	}

	public string Serialize()
	{
		return WireSerializer.Serialize(this);
	}

	public virtual void Serialize(IWireSerializer serializer)
	{
		serializer.AddValue("Success", WasSuccessful);
	}
}
