using System.Web;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public interface IUserAuthInfoAdapter
{
	bool IsSupported();

	bool TryExtractInfo(BaseUser user, BaseDocument baseDoc, HttpContextBase context, out UserAuthInfo userAuthInfo);
}
