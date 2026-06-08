using System;
using System.Threading.Tasks;
using System.Web;

namespace Microsoft.Office.Web.Common.Proxy;

internal static class HttpResponseBaseExtensions
{
	public static Task FlushAsync(this HttpResponseBase response)
	{
		if (response == null)
		{
			throw new ArgumentNullException("response");
		}
		return Task.Factory.FromAsync(response.BeginFlush, response.EndFlush, null);
	}
}
