using System;
using System.Collections.Specialized;

namespace Microsoft.Office.Server.Search.Administration.Auth;

public interface IOAuthTokenValidator
{
	AuthenticatedUser Authenticate(NameValueCollection headers, Uri requestUrl);
}
