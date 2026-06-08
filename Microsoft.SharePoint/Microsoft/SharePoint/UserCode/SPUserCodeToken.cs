using System;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F4F RID: 8015
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPUserCodeToken
	{
		// Token: 0x06013D2E RID: 81198 RVA: 0x007AF434 File Offset: 0x007AD634
		internal SPUserCodeToken(Guid siteId, SPUserToken userToken)
			: this(siteId, userToken, DateTime.Now.Ticks)
		{
		}

		// Token: 0x06013D2F RID: 81199 RVA: 0x007AF456 File Offset: 0x007AD656
		private SPUserCodeToken(Guid siteId, SPUserToken userToken, long ticks)
		{
			if (userToken == null)
			{
				throw new ArgumentNullException("userToken");
			}
			this.siteId = siteId;
			this.userToken = userToken;
			this.ticks = ticks;
		}

		// Token: 0x17005F9D RID: 24477
		// (get) Token: 0x06013D30 RID: 81200 RVA: 0x007AF481 File Offset: 0x007AD681
		internal Guid SiteId
		{
			get
			{
				return this.siteId;
			}
		}

		// Token: 0x17005F9E RID: 24478
		// (get) Token: 0x06013D31 RID: 81201 RVA: 0x007AF489 File Offset: 0x007AD689
		internal SPUserToken UserToken
		{
			get
			{
				return this.userToken;
			}
		}

		// Token: 0x06013D32 RID: 81202 RVA: 0x007AF494 File Offset: 0x007AD694
		internal byte[] GetTokenBytes(byte[] serverSalt)
		{
			if (serverSalt == null)
			{
				throw new ArgumentNullException("serverSalt");
			}
			if (serverSalt.Length != 16)
			{
				throw new ArgumentOutOfRangeException("serverSalt");
			}
			int num = 92;
			if (this.userToken.BinaryToken != null)
			{
				num += this.userToken.BinaryToken.Length;
			}
			int num2 = 0;
			byte[] array = new byte[num];
			SPUserCodeToken.magic.CopyTo(array, num2);
			num2 += SPUserCodeToken.magic.Length;
			long num3 = this.ticks;
			for (int i = 0; i < 8; i++)
			{
				array[num2++] = (byte)(num3 % 256L);
				num3 /= 256L;
			}
			byte[] array2 = this.siteId.ToByteArray();
			array2.CopyTo(array, num2);
			num2 += array2.Length;
			if (this.userToken.BinaryToken != null)
			{
				this.userToken.BinaryToken.CopyTo(array, num2);
				num2 += this.userToken.BinaryToken.Length;
			}
			serverSalt.CopyTo(array, num2);
			SHA512Managed sha512Managed = new SHA512Managed();
			byte[] array3 = sha512Managed.ComputeHash(array, 0, num2 + serverSalt.Length);
			array3.CopyTo(array, num2);
			return array;
		}

		// Token: 0x06013D33 RID: 81203 RVA: 0x007AF5A8 File Offset: 0x007AD7A8
		internal static SPUserCodeToken TryParse(byte[] tokenBytes, byte[] serverSalt)
		{
			if (tokenBytes == null)
			{
				throw new ArgumentNullException("tokenBytes");
			}
			if (tokenBytes.Length < 92)
			{
				throw new ArgumentOutOfRangeException("tokenBytes");
			}
			if (serverSalt == null)
			{
				throw new ArgumentNullException("serverSalt");
			}
			if (serverSalt.Length != 16)
			{
				throw new ArgumentOutOfRangeException("serverSalt");
			}
			int i;
			for (i = 0; i < SPUserCodeToken.magic.Length; i++)
			{
				if (tokenBytes[i] != SPUserCodeToken.magic[i])
				{
					return null;
				}
			}
			long num = 0L;
			for (int j = 7; j >= 0; j--)
			{
				num = num * 256L + (long)((ulong)tokenBytes[i + j]);
			}
			if (!SPUserCodeToken.IsTickValid(num))
			{
				return null;
			}
			i += 8;
			byte[] array = new byte[16];
			Array.Copy(tokenBytes, i, array, 0, 16);
			Guid guid = new Guid(array);
			i += 16;
			byte[] array2 = null;
			if (tokenBytes.Length > 92)
			{
				array2 = new byte[tokenBytes.Length - 92];
				Array.Copy(tokenBytes, i, array2, 0, array2.Length);
				i += array2.Length;
			}
			byte[] array3 = new byte[tokenBytes.Length];
			tokenBytes.CopyTo(array3, 0);
			serverSalt.CopyTo(array3, i);
			SHA512Managed sha512Managed = new SHA512Managed();
			byte[] array4 = sha512Managed.ComputeHash(array3, 0, i + serverSalt.Length);
			for (int k = 0; k < array4.Length; k++)
			{
				if (tokenBytes[i + k] != array4[k])
				{
					return null;
				}
			}
			return new SPUserCodeToken(guid, new SPUserToken(array2), num);
		}

		// Token: 0x06013D34 RID: 81204 RVA: 0x007AF6F4 File Offset: 0x007AD8F4
		internal static byte[] GetProxyOperationTokenBytes(string assemblyName, string typeName, long timeStamp, byte[] serverSalt)
		{
			if (string.IsNullOrEmpty(assemblyName) || string.IsNullOrEmpty(typeName))
			{
				return null;
			}
			if (serverSalt == null)
			{
				throw new ArgumentNullException("serverSalt");
			}
			if (serverSalt.Length != 16)
			{
				throw new ArgumentOutOfRangeException("serverSalt");
			}
			UTF8Encoding utf8Encoding = new UTF8Encoding();
			byte[] bytes = utf8Encoding.GetBytes(assemblyName);
			byte[] bytes2 = utf8Encoding.GetBytes(typeName);
			int num = SPUserCodeToken.proxyOperationTokenmagic.Length + 8 + bytes.Length + bytes2.Length + serverSalt.Length;
			int num2 = 0;
			byte[] array = new byte[num];
			SPUserCodeToken.proxyOperationTokenmagic.CopyTo(array, num2);
			num2 += SPUserCodeToken.proxyOperationTokenmagic.Length;
			byte[] array2 = new byte[8];
			for (int i = 0; i < 8; i++)
			{
				array2[i] = (byte)(timeStamp % 256L);
				timeStamp /= 256L;
			}
			array2.CopyTo(array, num2);
			num2 += array2.Length;
			bytes2.CopyTo(array, num2);
			num2 += bytes2.Length;
			bytes.CopyTo(array, num2);
			num2 += bytes.Length;
			serverSalt.CopyTo(array, num2);
			SHA512Managed sha512Managed = new SHA512Managed();
			byte[] array3 = sha512Managed.ComputeHash(array);
			byte[] array4 = new byte[76];
			SPUserCodeToken.proxyOperationTokenmagic.CopyTo(array4, 0);
			array2.CopyTo(array4, SPUserCodeToken.proxyOperationTokenmagic.Length);
			array3.CopyTo(array4, SPUserCodeToken.proxyOperationTokenmagic.Length + array2.Length);
			return array4;
		}

		// Token: 0x06013D35 RID: 81205 RVA: 0x007AF848 File Offset: 0x007ADA48
		internal static long GetTicksFromProxyOperationToken(byte[] proxyOperationToken)
		{
			if (proxyOperationToken == null || proxyOperationToken.Length != 76)
			{
				throw new InvalidOperationException();
			}
			int i;
			for (i = 0; i < SPUserCodeToken.proxyOperationTokenmagic.Length; i++)
			{
				if (proxyOperationToken[i] != SPUserCodeToken.proxyOperationTokenmagic[i])
				{
					throw new InvalidOperationException();
				}
			}
			long num = 0L;
			for (int j = 7; j >= 0; j--)
			{
				num = num * 256L + (long)((ulong)proxyOperationToken[i + j]);
			}
			return num;
		}

		// Token: 0x06013D36 RID: 81206 RVA: 0x007AF8AC File Offset: 0x007ADAAC
		internal static bool IsTickValid(long ticks)
		{
			long num = DateTime.Now.Ticks;
			if (num < ticks || num - ticks > 6000000000L)
			{
				ULS.SendTraceTag(1731492455U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "tick of UserCodeToken is not valid");
				return false;
			}
			return true;
		}

		// Token: 0x0400CF76 RID: 53110
		private const int minTokenSize = 92;

		// Token: 0x0400CF77 RID: 53111
		private const int guidBytesLength = 16;

		// Token: 0x0400CF78 RID: 53112
		internal const int HashSize = 64;

		// Token: 0x0400CF79 RID: 53113
		internal const int SaltSize = 16;

		// Token: 0x0400CF7A RID: 53114
		internal const int ProxyOperationTokenSize = 76;

		// Token: 0x0400CF7B RID: 53115
		private const long tokenTimeout = 6000000000L;

		// Token: 0x0400CF7C RID: 53116
		private static byte[] magic = new byte[] { 1, 2, 3, 4 };

		// Token: 0x0400CF7D RID: 53117
		private static byte[] proxyOperationTokenmagic = new byte[] { 5, 6, 7, 8 };

		// Token: 0x0400CF7E RID: 53118
		private Guid siteId;

		// Token: 0x0400CF7F RID: 53119
		private SPUserToken userToken;

		// Token: 0x0400CF80 RID: 53120
		private long ticks;
	}
}
