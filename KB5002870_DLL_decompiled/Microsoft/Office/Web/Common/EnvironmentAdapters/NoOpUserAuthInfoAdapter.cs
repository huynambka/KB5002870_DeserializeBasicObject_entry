using System.Web;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class NoOpUserAuthInfoAdapter : IUserAuthInfoAdapter
{
	public bool IsSupported()
	{
		return false;
	}

	public bool TryExtractInfo(BaseUser user, BaseDocument baseDoc, HttpContextBase context, out UserAuthInfo userAuthInfo)
	{
		userAuthInfo = null;
		return false;
	}
}
