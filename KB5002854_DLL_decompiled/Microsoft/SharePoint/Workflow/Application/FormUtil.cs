using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow.Application;

internal class FormUtil
{
	internal static bool GetSPUserFromName(SPWeb web, string userName, out SPUser user)
	{
		try
		{
			user = web.AllUsers[userName];
			return true;
		}
		catch (SPException)
		{
		}
		try
		{
			user = web.AllUsers.GetByEmail(userName);
			return true;
		}
		catch (SPException)
		{
		}
		int num = userName.IndexOf(";#");
		if (num >= 0 && int.TryParse(userName.Remove(num), out var result))
		{
			try
			{
				user = web.AllUsers.GetByID(result);
				return true;
			}
			catch (SPException)
			{
			}
		}
		try
		{
			string text = default(string);
			string text2 = default(string);
			SPUtility.GetFullNameandEmailfromLogin(web, userName, ref text, ref text2);
			web.AllUsers.Add(userName, text2, text, (string)null);
			user = web.AllUsers[userName];
			return true;
		}
		catch (SPException)
		{
		}
		user = null;
		return false;
	}
}
