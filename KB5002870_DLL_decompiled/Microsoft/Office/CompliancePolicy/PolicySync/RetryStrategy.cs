using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[Serializable]
public sealed class RetryStrategy
{
	private const string DefaultRetryStrategy = "2:15;2:30;2:60;2:300;2:1200;2:3600";

	private readonly int maxTryCount;

	private readonly Dictionary<int, TimeSpan> retryTable = new Dictionary<int, TimeSpan>();

	public RetryStrategy(string retryStrategy)
	{
		if (string.IsNullOrEmpty(retryStrategy))
		{
			retryStrategy = "2:15;2:30;2:60;2:300;2:1200;2:3600";
		}
		string[] array = retryStrategy.ToLower().Split(';');
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split(':');
			if (array3.Length != 2)
			{
				throw new ArgumentException("invalid format for retryStrategy", "retryStrategy");
			}
			int num = int.Parse(array3[0].Trim());
			int num2 = int.Parse(array3[1].Trim());
			if (num < 0 || num2 < 0)
			{
				throw new ArgumentException("invalid format for retryStrategy", "retryStrategy");
			}
			if (num > 0)
			{
				int key = (retryTable.Any() ? (retryTable.Keys.Max() + num) : num);
				retryTable[key] = TimeSpan.FromSeconds(num2);
			}
		}
		if (!retryTable.Any())
		{
			retryTable[0] = TimeSpan.Zero;
		}
		maxTryCount = retryTable.Keys.Max();
	}

	public bool CanRetry(int currentTryCount)
	{
		if (currentTryCount <= maxTryCount)
		{
			return currentTryCount >= 0;
		}
		return false;
	}

	public TimeSpan GetRetryInterval(int currentTryCount)
	{
		if (!CanRetry(currentTryCount))
		{
			throw new ArgumentException("not retriable", "currentTryCount");
		}
		return retryTable[retryTable.Keys.Where((int p) => p >= currentTryCount).Min()];
	}
}
