using System.Net;

namespace Microsoft.Office.Server.Search.Analytics;

internal class TokenHttpResult : HttpResult
{
	internal string MintedToken { get; set; }

	internal AppTokenInfo AppTokenInfo { get; set; }

	internal TokenHttpResult()
	{
		base.Error = new ErrorInfo();
	}

	internal bool IsInvalidResource()
	{
		if (base.Error != null)
		{
			if (base.Error.HttpCode == HttpStatusCode.BadRequest)
			{
				return base.Error.ErrorCode == "invalid_resource";
			}
			return false;
		}
		return false;
	}

	public override string ToString()
	{
		return string.Format("{0} HttpCode:'{1}' ErrorCode:'{2}', RetryAfter (seconds):'{3}'", base.Succeeded ? "TokenRetrievalSucceeded" : "TokenRetrievalFailed", (base.Error == null) ? string.Empty : base.Error.HttpCode.ToString(), (base.Error == null) ? string.Empty : base.Error.ErrorCode, base.RetryAfter.HasValue ? base.RetryAfter.Value.Seconds.ToString() : "n/a");
	}
}
