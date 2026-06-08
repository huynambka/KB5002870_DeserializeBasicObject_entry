using System.Threading.Tasks;

namespace Microsoft.Office.Web.Common;

public interface IServiceToServiceAuthManager
{
	Task<S2SAuthToken> GetToken();
}
