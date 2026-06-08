using System;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Client;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class SPExternalApplicationRequestToken
{
	internal static ClientExternalApplicationRequestToken CreateToken(SPWeb web, Guid appId, string appPrincipal)
	{
		Guid iD = web.Site.ID;
		int userId = ((web.CurrentUser == null) ? (-1) : web.CurrentUser.ID);
		DateTime utcNow = DateTime.UtcNow;
		ClientExternalApplicationRequestToken clientExternalApplicationRequestToken = new ClientExternalApplicationRequestToken(1, iD, userId, appId, appPrincipal, utcNow, null, null);
		clientExternalApplicationRequestToken.ServerHash = GetHash(clientExternalApplicationRequestToken.TokenPrefix, SPWebService.ContentService.ExternalApplicationSettings.Salt);
		return clientExternalApplicationRequestToken;
	}

	public static bool ValidateToken(IIdentity identity, ClientExternalApplicationRequestToken token)
	{
		if (string.IsNullOrEmpty(token.ApplicationPrincipalLogOnName))
		{
			return false;
		}
		if (!ValidateServerHash(token))
		{
			return false;
		}
		if (identity is WindowsIdentity windowsIdentity)
		{
			if (!SPUtility.StsCompareStrings(windowsIdentity.Name, token.ApplicationPrincipalLogOnName))
			{
				return false;
			}
		}
		else
		{
			string str = SPUtility.FormatAccountName(identity.Name);
			if (!SPUtility.StsCompareStrings(str, token.ApplicationPrincipalLogOnName))
			{
				return false;
			}
		}
		DateTime utcNow = DateTime.UtcNow;
		TimeSpan timeSpan = utcNow - token.DateTime;
		if (timeSpan.TotalMinutes < 0.0 || timeSpan.TotalMinutes > SPWebService.ContentService.ExternalApplicationSettings.TokenTimeout.TotalMinutes)
		{
			return false;
		}
		return true;
	}

	private static bool ValidateServerHash(ClientExternalApplicationRequestToken token)
	{
		byte[] salt = SPWebService.ContentService.ExternalApplicationSettings.Salt;
		if (salt == null || salt.Length != 16)
		{
			return false;
		}
		byte[] hash = GetHash(token.TokenPrefix, salt);
		return CompareBytes(token.ServerHash, hash);
	}

	private static bool CompareBytes(byte[] b1, byte[] b2)
	{
		if (b1 == b2)
		{
			return true;
		}
		if (b1 == null || b2 == null)
		{
			return false;
		}
		if (b1.Length != b2.Length)
		{
			return false;
		}
		for (int i = 0; i < b1.Length; i++)
		{
			if (b1[i] != b2[i])
			{
				return false;
			}
		}
		return true;
	}

	private static byte[] GetHash(string str, byte[] secret)
	{
		int byteCount = Encoding.Unicode.GetByteCount(str);
		byteCount += secret.Length;
		byte[] array = new byte[byteCount];
		byteCount = Encoding.Unicode.GetBytes(str, 0, str.Length, array, 0);
		for (int i = 0; i < secret.Length; i++)
		{
			array[byteCount + i] = secret[i];
		}
		SHA512Managed sHA512Managed = new SHA512Managed();
		return sHA512Managed.ComputeHash(array);
	}
}
