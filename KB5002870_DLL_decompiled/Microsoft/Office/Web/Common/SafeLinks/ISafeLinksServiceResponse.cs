using System.Net;

namespace Microsoft.Office.Web.Common.SafeLinks;

public interface ISafeLinksServiceResponse : IWireSerializable
{
	HttpStatusCode StatusCode { get; set; }

	string RedirectUri { get; set; }

	bool WasSuccessful { get; set; }

	string ErrorText { get; set; }

	string Serialize();
}
