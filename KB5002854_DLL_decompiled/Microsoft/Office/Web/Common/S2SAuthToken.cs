using System;

namespace Microsoft.Office.Web.Common;

public class S2SAuthToken
{
	public string Token { get; private set; }

	public DateTime ExpiryTime { get; private set; }

	public TimeSpan ExpiresIn
	{
		get
		{
			if (!(ExpiryTime > DateTime.UtcNow))
			{
				return new TimeSpan(0L);
			}
			return ExpiryTime - DateTime.UtcNow;
		}
	}

	public S2SAuthToken(string token, DateTime expiryTime)
	{
		Token = token;
		ExpiryTime = expiryTime;
	}
}
