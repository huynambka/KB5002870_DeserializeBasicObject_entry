using System;

namespace Microsoft.SharePoint.Publishing;

internal static class CacheSuperUsers
{
	private static object lockObject = new object();

	private static string superUserName = null;

	private static SPUserToken superUserToken = null;

	private static string superReaderName = null;

	private static SPUserToken superReaderToken = null;

	private static bool isInitialized = false;

	private static DateTime timeAdminTokenCreated;

	private static TimeSpan timeOutValue;

	internal static string SuperUserName => superUserName;

	internal static SPUserToken SuperUserToken => superUserToken;

	internal static string SuperReaderName => superReaderName;

	internal static SPUserToken SuperReaderToken => superReaderToken;

	internal static bool IsInitialized
	{
		get
		{
			if (isInitialized)
			{
				return timeAdminTokenCreated.Add(TimeOutValue) > DateTime.UtcNow;
			}
			return false;
		}
	}

	internal static DateTime TimeAdminTokenCreated => timeAdminTokenCreated;

	internal static TimeSpan TimeOutValue
	{
		get
		{
			return timeOutValue;
		}
		set
		{
			timeOutValue = value;
		}
	}

	internal static void Initialize(string superUserName, SPUserToken superUserTokenForSite, string superReaderName, SPUserToken superReaderTokenForSite, TimeSpan timeOut, bool forcedInitialize)
	{
		if (IsInitialized && !forcedInitialize)
		{
			return;
		}
		lock (lockObject)
		{
			if (!IsInitialized || forcedInitialize)
			{
				CacheSuperUsers.superUserName = superUserName;
				superUserToken = superUserTokenForSite;
				CacheSuperUsers.superReaderName = superReaderName;
				superReaderToken = superReaderTokenForSite;
				isInitialized = true;
				timeOutValue = timeOut;
				timeAdminTokenCreated = DateTime.UtcNow;
			}
		}
	}
}
