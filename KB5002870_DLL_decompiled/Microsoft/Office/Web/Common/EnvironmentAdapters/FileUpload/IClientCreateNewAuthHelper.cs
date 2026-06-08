using System.Web;
using Microsoft.Office.Web.Environment.Datacenter;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters.FileUpload;

public interface IClientCreateNewAuthHelper
{
	bool IsBrsEnabled();

	ClientCreateNewAuthToken GetCreateNewAuthToken(HttpContextBase context, DCBaseUser baseUser, string targetUrl);
}
