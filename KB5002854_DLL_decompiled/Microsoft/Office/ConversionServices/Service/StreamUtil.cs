using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Office.ConversionServices.Service.Messages;

namespace Microsoft.Office.ConversionServices.Service;

public class StreamUtil
{
	internal static void SaveStreamBytesToFile(string filePath, byte[] streamInBytes)
	{
		FileStream fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
		fileStream.Write(streamInBytes, 0, streamInBytes.Length);
		fileStream.Close();
	}

	internal static byte[] GetOutputBytes(Ucid ucid, ConversionServiceApplicationProxy serivceAppProxy, IConversionServiceApplication channel)
	{
		byte[] array = null;
		int num = 0;
		GetSyncStreamOutputBytesResponse syncStreamOutputBytes;
		do
		{
			syncStreamOutputBytes = serivceAppProxy.GetSyncStreamOutputBytes(ucid, channel, num);
			num += syncStreamOutputBytes.OutputStreamBytes.Length;
			if (array == null)
			{
				array = syncStreamOutputBytes.OutputStreamBytes;
				continue;
			}
			byte[] array2 = new byte[array.Length + syncStreamOutputBytes.OutputStreamBytes.Length];
			Array.Copy(array, 0, array2, 0, array.Length);
			Array.Copy(syncStreamOutputBytes.OutputStreamBytes, 0, array2, array.Length, syncStreamOutputBytes.OutputStreamBytes.Length);
			array = array2;
		}
		while (syncStreamOutputBytes.MoreBytesToReceive);
		return array;
	}

	internal static byte[] LoadFileIntoBytes(string filePath, int? maxSize)
	{
		return LoadFilePieceIntoBytes(filePath, maxSize, null, null);
	}

	internal static byte[] LoadFilePieceIntoBytes(string filePath, int? maxSize, int? startIndex, int? lengthToRead)
	{
		if (maxSize.HasValue)
		{
			FileInfo fileInfo = new FileInfo(filePath);
			if (fileInfo.Length > maxSize)
			{
				return null;
			}
		}
		if ((!startIndex.HasValue && lengthToRead.HasValue) || (startIndex.HasValue && !lengthToRead.HasValue))
		{
			throw new ArgumentException("startIndex and lengthToRead have to be either both null or both not null");
		}
		using FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
		int num = ((!lengthToRead.HasValue) ? checked((int)fileStream.Length) : lengthToRead.Value);
		int num2 = 0;
		byte[] array = new byte[num];
		if (startIndex.HasValue)
		{
			fileStream.Seek(startIndex.Value, SeekOrigin.Begin);
		}
		while (num > 0)
		{
			int num3 = fileStream.Read(array, num2, num);
			if (num3 == 0)
			{
				break;
			}
			num2 += num3;
			num -= num3;
		}
		return array;
	}

	internal static List<byte[]> LoadByteArrayIntoByteChunks(byte[] bytes)
	{
		List<byte[]> list;
		if (bytes.Length <= 1677721)
		{
			if (bytes.Length == 0)
			{
				return null;
			}
			list = new List<byte[]>(1);
			list.Add(bytes);
		}
		else
		{
			list = LoadStreamIntoByteChunks(new MemoryStream(bytes));
		}
		return list;
	}

	internal static List<byte[]> LoadStreamIntoByteChunks(Stream stream)
	{
		int num2;
		int num3;
		List<byte[]> list;
		if (stream.CanSeek)
		{
			if (stream.Length == 0 || stream.Length > int.MaxValue)
			{
				return null;
			}
			int num = (int)stream.Length;
			num2 = num % 1677721;
			num3 = num / 1677721;
			if (num2 > 0)
			{
				num3++;
			}
			else
			{
				num2 = 1677721;
			}
			list = new List<byte[]>(num3);
		}
		else
		{
			num2 = 0;
			num3 = 0;
			list = new List<byte[]>();
		}
		for (int i = 0; num3 == 0 || i < num3; i++)
		{
			int num4 = ((i == num3 - 1) ? num2 : 1677721);
			byte[] array = ReadChunk(stream, num4);
			if (array == null)
			{
				break;
			}
			list.Add(array);
			if (array.Length < num4)
			{
				break;
			}
		}
		if (list.Count != 0)
		{
			return list;
		}
		return null;
	}

	private static byte[] ReadChunk(Stream stream, int bytesToRead)
	{
		byte[] array = new byte[bytesToRead];
		int i;
		int num;
		for (i = 0; i < bytesToRead; i += num)
		{
			num = stream.Read(array, i, bytesToRead - i);
			if (num == 0)
			{
				break;
			}
		}
		if (i == 0)
		{
			return null;
		}
		if (i < bytesToRead)
		{
			byte[] array2 = new byte[i];
			Array.Copy(array, array2, i);
			array = array2;
		}
		return array;
	}
}
