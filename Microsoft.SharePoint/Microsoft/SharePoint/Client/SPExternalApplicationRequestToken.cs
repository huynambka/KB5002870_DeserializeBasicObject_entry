using System;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Client
{
	// Token: 0x02001043 RID: 4163
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static class SPExternalApplicationRequestToken
	{
		// Token: 0x0600A8E0 RID: 43232 RVA: 0x00444950 File Offset: 0x00442B50
		internal static ClientExternalApplicationRequestToken CreateToken(SPWeb web, Guid appId, string appPrincipal)
		{
			Guid id = web.Site.ID;
			int num;
			if (web.CurrentUser != null)
			{
				num = web.CurrentUser.ID;
			}
			else
			{
				num = -1;
			}
			DateTime utcNow = DateTime.UtcNow;
			ClientExternalApplicationRequestToken clientExternalApplicationRequestToken = new ClientExternalApplicationRequestToken(1, id, num, appId, appPrincipal, utcNow, null, null);
			clientExternalApplicationRequestToken.ServerHash = SPExternalApplicationRequestToken.GetHash(clientExternalApplicationRequestToken.TokenPrefix, SPWebService.ContentService.ExternalApplicationSettings.Salt);
			return clientExternalApplicationRequestToken;
		}

		// Token: 0x0600A8E1 RID: 43233 RVA: 0x004449B8 File Offset: 0x00442BB8
		public static bool ValidateToken(IIdentity identity, ClientExternalApplicationRequestToken token)
		{
			if (string.IsNullOrEmpty(token.ApplicationPrincipalLogOnName))
			{
				return false;
			}
			if (!SPExternalApplicationRequestToken.ValidateServerHash(token))
			{
				return false;
			}
			WindowsIdentity windowsIdentity = identity as WindowsIdentity;
			if (windowsIdentity != null)
			{
				if (!SPUtility.StsCompareStrings(windowsIdentity.Name, token.ApplicationPrincipalLogOnName))
				{
					return false;
				}
			}
			else
			{
				string text = SPUtility.FormatAccountName(identity.Name);
				if (!SPUtility.StsCompareStrings(text, token.ApplicationPrincipalLogOnName))
				{
					return false;
				}
			}
			DateTime utcNow = DateTime.UtcNow;
			TimeSpan timeSpan = utcNow - token.DateTime;
			return timeSpan.TotalMinutes >= 0.0 && timeSpan.TotalMinutes <= SPWebService.ContentService.ExternalApplicationSettings.TokenTimeout.TotalMinutes;
		}

		// Token: 0x0600A8E2 RID: 43234 RVA: 0x00444A64 File Offset: 0x00442C64
		private static bool ValidateServerHash(ClientExternalApplicationRequestToken token)
		{
			byte[] salt = SPWebService.ContentService.ExternalApplicationSettings.Salt;
			if (salt == null || salt.Length != 16)
			{
				return false;
			}
			byte[] hash = SPExternalApplicationRequestToken.GetHash(token.TokenPrefix, salt);
			return SPExternalApplicationRequestToken.CompareBytes(token.ServerHash, hash);
		}

		// Token: 0x0600A8E3 RID: 43235 RVA: 0x00444AA8 File Offset: 0x00442CA8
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

		// Token: 0x0600A8E4 RID: 43236 RVA: 0x00444AE8 File Offset: 0x00442CE8
		private static byte[] GetHash(string str, byte[] secret)
		{
			int num = Encoding.Unicode.GetByteCount(str);
			num += secret.Length;
			byte[] array = new byte[num];
			num = Encoding.Unicode.GetBytes(str, 0, str.Length, array, 0);
			for (int i = 0; i < secret.Length; i++)
			{
				array[num + i] = secret[i];
			}
			SHA512Managed sha512Managed = new SHA512Managed();
			return sha512Managed.ComputeHash(array);
		}
	}
}
