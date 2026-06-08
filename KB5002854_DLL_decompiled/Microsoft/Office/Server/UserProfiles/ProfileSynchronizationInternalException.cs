using System;

namespace Microsoft.Office.Server.UserProfiles;

internal class ProfileSynchronizationInternalException : Exception
{
	internal int SQLErrorCode
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal bool SuppressWatson
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal ProfileSynchronizationInternalException(string strMessage)
	{
	}

	internal ProfileSynchronizationInternalException(string strMessage, Exception innerException)
	{
	}

	internal ProfileSynchronizationInternalException(string strMessage, int sqlErrorCode)
	{
	}

	internal ProfileSynchronizationInternalException(string strMessage, bool suppressWatson)
	{
	}
}
