using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library;

public static class PersistedObjectHelper
{
	public static void Update(Guid persistedObjectId, Action<SPPersistedObject> updateMethod, int maxRetries, bool throwIfFailed)
	{
		for (int i = 0; i < maxRetries; i++)
		{
			try
			{
				SPPersistedObject val = SPFarm.Local.GetObject(persistedObjectId);
				updateMethod(val);
				val.Update();
				break;
			}
			catch (SPConcurrencyException)
			{
				if (i == maxRetries - 1 && throwIfFailed)
				{
					throw;
				}
			}
		}
	}
}
