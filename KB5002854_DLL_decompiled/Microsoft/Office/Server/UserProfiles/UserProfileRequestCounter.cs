using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.UserProfiles;

internal class UserProfileRequestCounter : Microsoft.Office.Server.UserProfiles.UserProfileCounter, IDisposable
{
	internal UserProfileRequestCounter(PCID iterationCounter, PCID averageCounter, PCID averageBaseCounter)
	{
	}

	public void Dispose()
	{
	}

	public static void FailRequest()
	{
	}

	public static void FailureDatabaseReadOnly()
	{
	}

	public static void UsersNotFound()
	{
	}
}
