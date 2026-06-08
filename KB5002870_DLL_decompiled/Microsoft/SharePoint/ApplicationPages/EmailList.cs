using System;
using System.Collections;
using System.Web;
using System.Web.Security;

namespace Microsoft.SharePoint.ApplicationPages;

public sealed class EmailList : ArrayList
{
	public EmailList(string strUsers, bool fUserInput, int nMaxItems)
		: this(strUsers, string.Empty, fUserInput, nMaxItems, HttpContext.Current.User.Identity is FormsIdentity)
	{
	}

	public EmailList(string strUsers, string strZones, bool fUserInput, int nMaxItems, bool isFormsAuthentication)
	{
		if (fUserInput)
		{
			ParseUserInput(strUsers, strZones, nMaxItems, isFormsAuthentication);
			return;
		}
		string[] array = strUsers.Split(';');
		int num = 0;
		for (int i = 0; i + 6 <= array.Length; i += 6)
		{
			EmailListItem emailListItem = new EmailListItem
			{
				Input = EmailListItem.UnescapeSemicolon(array[i]),
				Id = EmailListItem.UnescapeSemicolon(array[i + 1]),
				Email = EmailListItem.UnescapeSemicolon(array[i + 2]),
				DN = EmailListItem.UnescapeSemicolon(array[i + 3]),
				ZoneName = EmailListItem.UnescapeSemicolon(array[i + 4])
			};
			try
			{
				emailListItem.Flags = int.Parse(array[i + 5]);
			}
			catch
			{
				continue;
			}
			emailListItem.Index = num++;
			Add(emailListItem);
			if (emailListItem.Index >= nMaxItems)
			{
				break;
			}
		}
	}

	private bool FEmailLoginChar(string str, char ch)
	{
		int num = str.IndexOf(ch);
		if (num == -1 || num == 0 || num == str.Length - 1)
		{
			return false;
		}
		if (num != str.LastIndexOf(ch))
		{
			return false;
		}
		return true;
	}

	private void ParseUserInput(string strUsers, string strZones, int nMaxItems, bool isFormsAuthenticationMode)
	{
		string[] array = strUsers.Split(';', ',', '\n');
		string[] array2 = strZones.Split(';', ',', '\n');
		bool flag = strZones.Length != 0;
		if (flag && array.Length != array2.Length)
		{
			throw new InvalidOperationException();
		}
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			string text2 = (flag ? array2[i].Trim() : string.Empty);
			if (text.Length == 0 || string.Compare(text, ".") == 0)
			{
				continue;
			}
			int j;
			for (j = 0; j < num && (string.Compare(text, ((EmailListItem)this[j]).Input, ignoreCase: true) != 0 || (flag && text2.Equals(text2, StringComparison.CurrentCulture))); j++)
			{
			}
			if (j == num)
			{
				EmailListItem emailListItem = new EmailListItem();
				emailListItem.Input = text;
				emailListItem.ZoneName = text2;
				if (FEmailLoginChar(text, '@'))
				{
					emailListItem.IsEmail = true;
					emailListItem.Email = emailListItem.Input;
				}
				else if (!isFormsAuthenticationMode && FEmailLoginChar(text, '\\'))
				{
					emailListItem.IsLogin = true;
					emailListItem.Id = emailListItem.Input;
				}
				else
				{
					emailListItem.IsAmbigGroup = true;
				}
				emailListItem.Index = num++;
				Add(emailListItem);
				if (emailListItem.Index >= nMaxItems)
				{
					break;
				}
			}
		}
	}

	public override string ToString()
	{
		string text = "";
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				EmailListItem emailListItem = (EmailListItem)enumerator.Current;
				text += emailListItem.ToString();
			}
			return text;
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
	}
}
