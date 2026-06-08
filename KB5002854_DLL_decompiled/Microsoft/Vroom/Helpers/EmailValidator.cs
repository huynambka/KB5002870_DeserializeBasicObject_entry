using System;
using System.Net.Mail;

namespace Microsoft.Vroom.Helpers;

public static class EmailValidator
{
	public static bool ValidSmtpInput(string userSmtp)
	{
		if (string.IsNullOrEmpty(userSmtp))
		{
			return false;
		}
		try
		{
			MailAddress mailAddress = new MailAddress(userSmtp);
			return string.Equals(mailAddress.Address, userSmtp, StringComparison.InvariantCultureIgnoreCase);
		}
		catch
		{
			return false;
		}
	}

	public static bool TryExtractDomain(string userSmtp, out string domain)
	{
		domain = string.Empty;
		if (string.IsNullOrWhiteSpace(userSmtp))
		{
			return false;
		}
		string[] array = userSmtp.Split('@');
		if (array.Length != 2 || string.IsNullOrWhiteSpace(array[1]))
		{
			return false;
		}
		domain = array[1];
		return true;
	}
}
