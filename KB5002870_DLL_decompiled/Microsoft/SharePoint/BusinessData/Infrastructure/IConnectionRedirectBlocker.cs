using System;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

internal interface IConnectionRedirectBlocker
{
	void DisallowRedirect(Uri uri);

	void AllowRedirect(Uri uri);
}
