using System;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Delve;
using Microsoft.Office.Server.Search.DelveApi;

namespace Microsoft.Office.Server.Search.Internal.UI.Pulse;

internal sealed class OlsUtils
{
	private const string HasExchangeOnlineAccount = "hasExchangeOnlineAccount";

	private readonly MiddleTierApi middleTierApi;

	public OlsUtils(MiddleTierApi middleTierApi)
	{
		this.middleTierApi = middleTierApi;
	}

	public bool HasCurrentUserExchangeOnlineEmailBox()
	{
		ULS.SendTraceTag(16832605u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "HasCurrentUserExchangeOnlineEmailBox - start");
		if (TryGetHasExchangeOnlineCookie(out var hasAccount))
		{
			ULS.SendTraceTag(16832606u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "HasCurrentUserExchangeOnlineEmailBox: value present in the cookie: {0}", hasAccount);
			return hasAccount;
		}
		try
		{
			Task<bool> task = middleTierApi.HasExchangeOnlineEmailBox(DelveUtils.GetUserName());
			Task.WaitAny(task);
			if (task.IsFaulted)
			{
				ULS.SendTraceTag(16832607u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "HasCurrentUserExchangeOnlineEmailBox: the task is faulted.");
			}
			ULS.SendTraceTag(16832608u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "HasCurrentUserExchangeOnlineEmailBox: result: {0}", task.Result);
			SetHasExchangeCookie(task.Result, task.Result ? 14400 : 1440);
			return task.Result;
		}
		catch (Exception ex)
		{
			SetHasExchangeCookie(result: false, 180);
			ULS.SendTraceTag(16832609u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Unexpected exception while checking if the user has exchange online account: {0}", ex.GetType());
			throw ex;
		}
	}

	private void SetHasExchangeCookie(bool result, int expirationMinutes = 1440)
	{
		ULS.SendTraceTag(16832610u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Setting the cookie: result: {0}", result);
		HttpCookie httpCookie = new HttpCookie("hasExchangeOnlineAccount", result.ToString());
		httpCookie.Expires = DateTime.UtcNow.AddMinutes(expirationMinutes);
		HttpContext.Current.Response.Cookies.Add(httpCookie);
	}

	private bool TryGetHasExchangeOnlineCookie(out bool hasAccount)
	{
		if (HttpContext.Current.Request.Cookies["hasExchangeOnlineAccount"] != null && bool.TryParse(HttpContext.Current.Request.Cookies["hasExchangeOnlineAccount"].Value, out hasAccount))
		{
			return true;
		}
		hasAccount = false;
		return false;
	}
}
