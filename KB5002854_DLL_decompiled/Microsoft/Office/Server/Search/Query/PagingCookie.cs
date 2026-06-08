using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Cryptography;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Query;

[Serializable]
public sealed class PagingCookie : ISerializable
{
	[NonSerialized]
	private static DataProtectionPermission dataProtectionPermission = new DataProtectionPermission(DataProtectionPermissionFlags.ProtectMemory);

	[NonSerialized]
	private static DataProtectionPermission dataUnprotectionPermission = new DataProtectionPermission(DataProtectionPermissionFlags.UnprotectMemory);

	[NonSerialized]
	private SortedDictionary<uint, uint> trimmedDocCountByScannedDocCount = new SortedDictionary<uint, uint>();

	[NonSerialized]
	private IDictionary<string, object> sessionProperties = new Dictionary<string, object>();

	[NonSerialized]
	private string queryText = string.Empty;

	[NonSerialized]
	private byte[] serializedEncryptedState;

	[NonSerialized]
	private bool initialized;

	internal IDictionary<string, object> SessionProperties => sessionProperties;

	internal PagingCookie()
	{
		initialized = true;
	}

	internal PagingCookie(SerializationInfo info, StreamingContext context)
	{
		serializedEncryptedState = (byte[])info.GetValue("dict", typeof(byte[]));
		queryText = info.GetString("query");
		initialized = false;
	}

	internal uint[] GetEffectiveStartRowAndOverlap(uint logicalStartRow)
	{
		if (!initialized)
		{
			SetDecryptedSerializedState(serializedEncryptedState);
			serializedEncryptedState = null;
			initialized = true;
		}
		SortedDictionary<uint, uint>.KeyCollection keys = trimmedDocCountByScannedDocCount.Keys;
		uint num = 0u;
		uint num2 = 0u;
		foreach (uint item in keys)
		{
			if (logicalStartRow >= item)
			{
				num2 = item;
				num = trimmedDocCountByScannedDocCount[item];
				ULS.SendTraceTag(1684877873u, ULSCat.msoulscat_SEARCH_RetailQueryQP, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Paging Cookie: Considering trimmed doc lower boundary= '{0}', actualStartRow = '{1}'", new object[2] { num2, num }));
				continue;
			}
			break;
		}
		if (num != 0)
		{
			return new uint[2]
			{
				num,
				logicalStartRow - num2
			};
		}
		return new uint[2] { 0u, logicalStartRow };
	}

	internal void AddTrimmedDocCountPerScannedDocCountEntry(uint trimmedDocCount, uint scannedDocCount)
	{
		trimmedDocCountByScannedDocCount[trimmedDocCount] = scannedDocCount;
	}

	internal void ResetCookie()
	{
		trimmedDocCountByScannedDocCount.Clear();
		initialized = true;
		serializedEncryptedState = null;
	}

	internal void SetQueryText(string newQueryText)
	{
		if (string.IsNullOrEmpty(newQueryText) || !newQueryText.Equals(queryText))
		{
			ULS.SendTraceTag(1684877874u, ULSCat.msoulscat_SEARCH_RetailQueryQP, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Resetting cookie"));
			ResetCookie();
			queryText = newQueryText;
		}
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		info.AddValue("dict", GetEncryptedSerializedState());
		info.AddValue("query", queryText);
	}

	private void SetDecryptedSerializedState(byte[] bytes)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		CodeToRunElevated val = null;
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					dataUnprotectionPermission.Assert();
					try
					{
						ProtectedMemory.Unprotect(bytes, MemoryProtectionScope.SameLogon);
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
			int startPos = 0;
			byte b = bytes[startPos++];
			for (int num = 0; num < b; num++)
			{
				uint key = ReadUInt(bytes, ref startPos);
				uint value = ReadUInt(bytes, ref startPos);
				trimmedDocCountByScannedDocCount[key] = value;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684877875u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Error decrypting paging cookie: ");
			ULS.SendExceptionTag(1684877876u, ULSCat.msoulscat_SPS_BusinessData, ex);
		}
	}

	private byte[] GetEncryptedSerializedState()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		IList<byte> list = new List<byte>();
		SortedDictionary<uint, uint>.KeyCollection keys = trimmedDocCountByScannedDocCount.Keys;
		list.Add(Convert.ToByte(keys.Count));
		foreach (uint item in keys)
		{
			WriteUInt(item, list);
			WriteUInt(trimmedDocCountByScannedDocCount[item], list);
		}
		int num = 16 - list.Count % 16;
		for (int i = 0; i < num; i++)
		{
			list.Add(0);
		}
		byte[] bytes = new byte[list.Count];
		list.CopyTo(bytes, 0);
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			dataProtectionPermission.Assert();
			try
			{
				ProtectedMemory.Protect(bytes, MemoryProtectionScope.SameLogon);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		});
		return bytes;
	}

	private void WriteUInt(uint ui, IList<byte> bytes)
	{
		bytes.Add(Convert.ToByte(ui & 0xFF));
		bytes.Add(Convert.ToByte((ui & 0xFF00) >> 8));
		bytes.Add(Convert.ToByte((ui & 0xFF0000) >> 16));
		bytes.Add(Convert.ToByte((ui & 0xFF000000u) >> 24));
	}

	private uint ReadUInt(byte[] bytes, ref int startPos)
	{
		uint num = bytes[startPos++];
		num |= (uint)(bytes[startPos++] << 8);
		num |= (uint)(bytes[startPos++] << 16);
		return num | (uint)(bytes[startPos++] << 24);
	}
}
