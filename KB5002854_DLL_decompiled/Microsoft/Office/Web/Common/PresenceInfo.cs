using System;

namespace Microsoft.Office.Web.Common;

public class PresenceInfo
{
	public string UserName;

	public string Initials;

	public string UserId;

	public string Provider;

	public PresenceInfo(string userName, string userId, string provider)
	{
		UserName = userName;
		Initials = InitialsFromAuthorName(userName);
		UserId = userId;
		Provider = provider;
	}

	public static string InitialsFromAuthorName(string author)
	{
		string[] array = author.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 0)
		{
			return null;
		}
		char[] array2 = new char[2]
		{
			array[0][0],
			'\0'
		};
		if (array.Length == 1)
		{
			if (array[0].Length > 1)
			{
				array2[1] = array[0][1];
			}
		}
		else
		{
			array2[1] = array[checked(array.Length - 1)][0];
		}
		return new string(array2);
	}
}
