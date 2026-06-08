using System.Threading.Tasks;

namespace Microsoft.Office.Web.Common;

public interface IServiceToServiceMsaOAuthRequest
{
	Task<S2SAuthToken> ExecuteRequest();
}
