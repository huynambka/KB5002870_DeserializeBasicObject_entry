using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Web.Common.RequestPipe;
using Microsoft.Office.Web.Conversion.ViewerInterface;
using Microsoft.Office.Word.Server;
using Microsoft.SharePoint;

namespace Microsoft.Office.ConversionServices.Service;

internal static class Helper
{
	private static RandomNumberGenerator s_randomNumberGenerator;

	internal static string ServiceAppInstallPath => Path.GetFullPath(Path.Combine(SetupUtility.InstallLocationBinPath, "..\\WebServices\\WordServer"));

	internal static string ProxyConfigPath => Path.Combine(ServiceAppInstallPath, "Proxy.config");

	internal static SPMinuteSchedule ToSPMinuteSchedule(this TimeSpan value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPMinuteSchedule val = new SPMinuteSchedule();
		val.Interval = (int)value.TotalMinutes;
		return val;
	}

	internal static string GetAbsoluteUrl(this SPFolder folder)
	{
		string url = folder.ParentWeb.Url;
		string url2 = folder.Url;
		return url + '/' + url2 + '/';
	}

	internal static string GetAbsoluteUrl(this SPFile file)
	{
		string url = file.ParentFolder.ParentWeb.Url;
		string url2 = file.Url;
		return url + '/' + url2;
	}

	internal static byte[] GenerateRandomBytes(ushort size)
	{
		if (s_randomNumberGenerator == null)
		{
			s_randomNumberGenerator = new RNGCryptoServiceProvider();
		}
		byte[] array = new byte[size];
		s_randomNumberGenerator.GetBytes(array);
		return array;
	}

	internal static ulong ReadUIntLE(this byte[] source, int index, byte byteCount)
	{
		ulong num = 0uL;
		int num2;
		for (num2 = index + byteCount - 1; num2 > index; num2--)
		{
			num |= source[num2];
			num <<= 8;
		}
		return num | source[num2];
	}

	internal static ulong ReadUIntBE(this byte[] source, int index, byte byteCount)
	{
		ulong num = 0uL;
		int i = index;
		for (int num2 = index + byteCount - 1; i < num2; i++)
		{
			num |= source[i];
			num <<= 8;
		}
		return num | source[i];
	}

	internal static void WriteUIntLE(this byte[] dest, int index, byte byteCount, ulong val)
	{
		int num;
		for (num = index + byteCount - 1; num > index; num--)
		{
			dest[num] = (byte)(val & 0xFF);
			val >>= 8;
		}
		dest[num] = (byte)(val & 0xFF);
	}

	internal static void WriteUIntBE(this byte[] dest, int index, byte byteCount, ulong val)
	{
		int i = index;
		for (int num = index + byteCount - 1; i < num; i++)
		{
			dest[i] = (byte)(val & 0xFF);
			val >>= 8;
		}
		dest[i] = (byte)(val & 0xFF);
	}

	internal static byte[] GetUserTokenHeader(byte[] userToken)
	{
		if (userToken == null)
		{
			return null;
		}
		if (userToken.Length == 0)
		{
			return null;
		}
		byte[] array = new byte[32];
		Array.Copy(userToken, 0, array, 0, 32);
		return array;
	}

	internal static byte[] GetUserTokenSid(byte[] userToken)
	{
		if (userToken == null)
		{
			return null;
		}
		if (userToken.Length == 0)
		{
			return null;
		}
		int num = (int)userToken.ReadUIntLE(20, 4);
		byte[] array = new byte[num];
		Array.Copy(userToken, 40, array, 0, num);
		return array;
	}

	internal static byte[] GetUserTokenGroups(byte[] userToken)
	{
		if (userToken == null)
		{
			return null;
		}
		if (userToken.Length == 0)
		{
			return null;
		}
		int num = (int)userToken.ReadUIntLE(20, 4);
		int num2 = (int)userToken.ReadUIntLE(24, 4);
		byte[] array = new byte[num2];
		Array.Copy(userToken, 40 + num, array, 0, num2);
		return array;
	}

	internal static byte[] ConcatUserToken(byte[] userTokenHeader, byte[] userTokenSid, byte[] userTokenGroups)
	{
		if (userTokenHeader.Length < 40)
		{
			byte[] array = new byte[40];
			Array.Copy(userTokenHeader, 0, array, 0, userTokenHeader.Length);
			userTokenHeader = array;
		}
		int num = userTokenHeader.Length + userTokenSid.Length + userTokenGroups.Length;
		byte[] array2 = new byte[num];
		int num2 = 0;
		Array.Copy(userTokenHeader, 0, array2, num2, userTokenHeader.Length);
		num2 += userTokenHeader.Length;
		Array.Copy(userTokenSid, 0, array2, num2, userTokenSid.Length);
		num2 += userTokenSid.Length;
		Array.Copy(userTokenGroups, 0, array2, num2, userTokenGroups.Length);
		byte[] bytes = BitConverter.GetBytes(num);
		Buffer.BlockCopy(bytes, 0, array2, 8, 4);
		bytes = BitConverter.GetBytes(0);
		Buffer.BlockCopy(bytes, 0, array2, 32, 4);
		Buffer.BlockCopy(bytes, 0, array2, 36, 4);
		return array2;
	}

	internal static bool IsRetryable(this Result result)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Invalid comparison between Unknown and I4
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Invalid comparison between Unknown and I4
		if (result < (Result)65536)
		{
			if (result >= Result.NotFailed)
			{
				return result == Result.OutputFileReadOnly;
			}
			return true;
		}
		if (result < (Result)131072)
		{
			switch ((ConversionResult)result)
			{
			case ConversionResult.ServiceBusy:
			case ConversionResult.NoManagerAvailable:
			case ConversionResult.WorkerException:
			case ConversionResult.WorkerCrashed:
			case ConversionResult.WorkerHung:
			case ConversionResult.UnknownResponse:
			case ConversionResult.UnknownError:
				return true;
			default:
				return false;
			}
		}
		ServerResultCode serverResultCode = ConversionResultHelper.GetServerResultCode((ConversionResult)result);
		if ((int)serverResultCode == 100 || (int)serverResultCode == 106 || (int)serverResultCode == 115)
		{
			return true;
		}
		return false;
	}

	internal static Ucid[] UcidsFromJobIds(ICollection<ulong> jobIds)
	{
		Ucid[] array = new Ucid[jobIds.Count];
		int num = 0;
		foreach (ulong jobId in jobIds)
		{
			ref Ucid reference = ref array[num];
			reference = new Ucid(jobId);
			num++;
		}
		return array;
	}

	internal static ICollection<ulong> JobIdsFromUcids(ICollection<Ucid> ucids)
	{
		HashSet<ulong> hashSet = new HashSet<ulong>();
		foreach (Ucid ucid in ucids)
		{
			hashSet.Add(ucid.JobId);
		}
		return hashSet;
	}
}
