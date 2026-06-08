using System;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPUserCodeToken
{
	private const int minTokenSize = 92;

	private const int guidBytesLength = 16;

	internal const int HashSize = 64;

	internal const int SaltSize = 16;

	internal const int ProxyOperationTokenSize = 76;

	private const long tokenTimeout = 6000000000L;

	private static byte[] magic = new byte[4] { 1, 2, 3, 4 };

	private static byte[] proxyOperationTokenmagic = new byte[4] { 5, 6, 7, 8 };

	private Guid siteId;

	private SPUserToken userToken;

	private long ticks;

	internal Guid SiteId => siteId;

	internal SPUserToken UserToken => userToken;

	internal SPUserCodeToken(Guid siteId, SPUserToken userToken)
		: this(siteId, userToken, DateTime.Now.Ticks)
	{
	}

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
		if (userToken.BinaryToken != null)
		{
			num += userToken.BinaryToken.Length;
		}
		int num2 = 0;
		byte[] array = new byte[num];
		magic.CopyTo(array, num2);
		num2 += magic.Length;
		long num3 = ticks;
		for (int i = 0; i < 8; i++)
		{
			array[num2++] = (byte)(num3 % 256);
			num3 /= 256;
		}
		byte[] array2 = siteId.ToByteArray();
		array2.CopyTo(array, num2);
		num2 += array2.Length;
		if (userToken.BinaryToken != null)
		{
			userToken.BinaryToken.CopyTo(array, num2);
			num2 += userToken.BinaryToken.Length;
		}
		serverSalt.CopyTo(array, num2);
		SHA512Managed sHA512Managed = new SHA512Managed();
		byte[] array3 = sHA512Managed.ComputeHash(array, 0, num2 + serverSalt.Length);
		array3.CopyTo(array, num2);
		return array;
	}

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
		for (i = 0; i < magic.Length; i++)
		{
			if (tokenBytes[i] != magic[i])
			{
				return null;
			}
		}
		long num = 0L;
		for (int num2 = 7; num2 >= 0; num2--)
		{
			num = num * 256 + tokenBytes[i + num2];
		}
		if (!IsTickValid(num))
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
		SHA512Managed sHA512Managed = new SHA512Managed();
		byte[] array4 = sHA512Managed.ComputeHash(array3, 0, i + serverSalt.Length);
		for (int j = 0; j < array4.Length; j++)
		{
			if (tokenBytes[i + j] != array4[j])
			{
				return null;
			}
		}
		return new SPUserCodeToken(guid, new SPUserToken(array2), num);
	}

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
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		byte[] bytes = uTF8Encoding.GetBytes(assemblyName);
		byte[] bytes2 = uTF8Encoding.GetBytes(typeName);
		int num = proxyOperationTokenmagic.Length + 8 + bytes.Length + bytes2.Length + serverSalt.Length;
		int num2 = 0;
		byte[] array = new byte[num];
		proxyOperationTokenmagic.CopyTo(array, num2);
		num2 += proxyOperationTokenmagic.Length;
		byte[] array2 = new byte[8];
		for (int i = 0; i < 8; i++)
		{
			array2[i] = (byte)(timeStamp % 256);
			timeStamp /= 256;
		}
		array2.CopyTo(array, num2);
		num2 += array2.Length;
		bytes2.CopyTo(array, num2);
		num2 += bytes2.Length;
		bytes.CopyTo(array, num2);
		num2 += bytes.Length;
		serverSalt.CopyTo(array, num2);
		SHA512Managed sHA512Managed = new SHA512Managed();
		byte[] array3 = sHA512Managed.ComputeHash(array);
		byte[] array4 = new byte[76];
		num2 = 0;
		proxyOperationTokenmagic.CopyTo(array4, 0);
		array2.CopyTo(array4, proxyOperationTokenmagic.Length);
		array3.CopyTo(array4, proxyOperationTokenmagic.Length + array2.Length);
		return array4;
	}

	internal static long GetTicksFromProxyOperationToken(byte[] proxyOperationToken)
	{
		if (proxyOperationToken == null || proxyOperationToken.Length != 76)
		{
			throw new InvalidOperationException();
		}
		int i;
		for (i = 0; i < proxyOperationTokenmagic.Length; i++)
		{
			if (proxyOperationToken[i] != proxyOperationTokenmagic[i])
			{
				throw new InvalidOperationException();
			}
		}
		long num = 0L;
		for (int num2 = 7; num2 >= 0; num2--)
		{
			num = num * 256 + proxyOperationToken[i + num2];
		}
		return num;
	}

	internal static bool IsTickValid(long ticks)
	{
		long num = DateTime.Now.Ticks;
		if (num < ticks || num - ticks > 6000000000L)
		{
			ULS.SendTraceTag(1731492455u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "tick of UserCodeToken is not valid");
			return false;
		}
		return true;
	}
}
