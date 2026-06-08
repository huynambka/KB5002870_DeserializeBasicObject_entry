using System.Threading.Tasks;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public interface ICoauthAdapter
{
	void GetWhoAmI(BaseDocument baseDoc, out WhoAmIResult result);

	Task<bool> AmIAloneAsync(BaseDocument documentForRequest, string transitionId);

	Task<CoauthResponse> ExecuteCoauthRequestAsync(CoauthRequest request);
}
