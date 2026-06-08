using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ReputationModel;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public static class ElevatedPrivilegesHelper
{
	public delegate void RunElevatedDelegate();

	internal static int SetLike(SPListItem item, bool like)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static int SetLike(SPListItem item, bool like, int userId, string loginName, bool performElevatedUpdate = true)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static List<string> GetLikerAccountNames(SPListItem item, int nMax = 0)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static double SetRating(SPListItem item, int rating)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static void RunElevated(SPListItem item, RunElevatedDelegate myDelegate)
	{
	}

	public static void RunElevated(SPList list, RunElevatedDelegate myDelegate)
	{
	}

	public static void RunElevated(SPWeb web, string theLockIndex, RunElevatedDelegate myDelegate)
	{
	}

	public static SPListItem AddElevatedItem(SPList list)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
