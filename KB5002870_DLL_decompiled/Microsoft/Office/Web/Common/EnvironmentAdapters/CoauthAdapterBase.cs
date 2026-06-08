using System;
using System.Threading.Tasks;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class CoauthAdapterBase : ICoauthAdapter
{
	public virtual void GetWhoAmI(BaseDocument baseDoc, out WhoAmIResult result)
	{
		throw new NotImplementedException();
	}

	public virtual Task<bool> AmIAloneAsync(BaseDocument documentForRequest, string transitionId)
	{
		throw new NotImplementedException();
	}

	public virtual Task<CoauthResponse> ExecuteCoauthRequestAsync(CoauthRequest request)
	{
		throw new NotImplementedException();
	}
}
