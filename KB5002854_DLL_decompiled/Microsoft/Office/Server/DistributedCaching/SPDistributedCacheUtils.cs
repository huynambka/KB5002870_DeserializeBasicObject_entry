using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using System.Xml.Serialization;
using Microsoft.ApplicationServer.Caching;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;

namespace Microsoft.Office.Server.DistributedCaching;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class SPDistributedCacheUtils
{
	internal static bool IsSerializable(object o)
	{
		if (o == null)
		{
			return false;
		}
		Type type = o.GetType();
		if (!Attribute.IsDefined(type, typeof(DataContractAttribute)) && !type.IsSerializable)
		{
			return o is IXmlSerializable;
		}
		return true;
	}

	internal static Exception HandleDataCacheException(DataCacheException ex, string methodName, string usageName)
	{
		switch (ex.ErrorCode)
		{
		case 8:
			ULS.SendTraceTag(1671497u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", methodName, usageName, ((object)ex).ToString());
			return new SPDistributedCacheDuplicateKeyException("Key already exists.", (Exception)(object)ex);
		case 6:
			ULS.SendTraceTag(1671498u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", methodName, usageName, ((object)ex).ToString());
			return new SPDistributedCacheKeyNotFoundException("Key not found.", (Exception)(object)ex);
		case 7:
			ULS.SendTraceTag(1671499u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", methodName, usageName, ((object)ex).ToString());
			return new SPDistributedCacheRegionAlreadyExistsException("A region with this name already exists.", (Exception)(object)ex);
		case 5:
			ULS.SendTraceTag(1671500u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", methodName, usageName, ((object)ex).ToString());
			return new SPDistributedCacheRegionNotFoundException("Region not found.", (Exception)(object)ex);
		case 13:
			ULS.SendTraceTag(1671501u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", methodName, usageName, ((object)ex).ToString());
			return new SPDistributedCacheInvalidCacheLockHandleException("Invalid Cache Lock Handle", (Exception)(object)ex);
		case 11:
			ULS.SendTraceTag(1671502u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", methodName, usageName, ((object)ex).ToString());
			return new SPDistributedCachedObjectAlreadyLockedException("Object is already locked.", (Exception)(object)ex);
		case 12:
			ULS.SendTraceTag(1671503u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", methodName, usageName, ((object)ex).ToString());
			return new SPDistributedCachedObjectNotLockedException("Object is not locked.", (Exception)(object)ex);
		case 17:
			if (ex.SubStatus == 5)
			{
				ULS.SendTraceTag(1671504u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", methodName, usageName, ((object)ex).ToString());
				return new SPDistributedCacheClusterDownException("Cache cluster is down, restart the cache cluster and Retry", (Exception)(object)ex);
			}
			if (ex.SubStatus == 1)
			{
				ULS.SendTraceTag(1671505u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", methodName, usageName, ((object)ex).ToString());
				return new SPDistributedCacheServerStillConfiguringException("Cache server is reconfiguring, Retry Later", (Exception)(object)ex);
			}
			if (ex.SubStatus == 2)
			{
				ULS.SendTraceTag(1671506u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", methodName, usageName, ((object)ex).ToString());
				return new SPDistributedCacheNotEnoughCacheHostsPresentException("Not enough cache hosts are present in the cluster to support this operation", (Exception)(object)ex);
			}
			if (ex.SubStatus == 6 || ex.SubStatus == 8)
			{
				ULS.SendTraceTag(1671507u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", methodName, usageName, ((object)ex).ToString());
				return new SPDistributedCacheServerThrottledException("Cache Server is running low on memory. Retry Later.", (Exception)(object)ex);
			}
			ULS.SendTraceTag(1671508u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", methodName, usageName, ((object)ex).ToString());
			return new SPDistributedCacheGenericException(((Exception)(object)ex).Message, (Exception)(object)ex);
		case 16:
			ULS.SendTraceTag(1671509u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", methodName, usageName, ((object)ex).ToString());
			return new SPDistributedCacheConnectionTerminatedException("Connection to the server terminated,check if the cache host(s) is running ", (Exception)(object)ex);
		case 18:
			ULS.SendTraceTag(1671510u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", methodName, usageName, ((object)ex).ToString());
			return new SPDistributedCacheClientRequestTimeOutException("Communications with the cache cluster has experienced a delay past the timeout value,please increase the RequestTimeout of the client.", (Exception)(object)ex);
		default:
			ULS.SendTraceTag(1671511u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", methodName, usageName, ((object)ex).ToString());
			return new SPDistributedCacheGenericException(((Exception)(object)ex).Message, (Exception)(object)ex);
		}
	}

	internal static Exception HandleException(Exception ex, string methodName, string usageName)
	{
		DataCacheException ex2 = (DataCacheException)(object)((ex is DataCacheException) ? ex : null);
		if (ex2 != null)
		{
			return HandleDataCacheException(ex2, methodName, usageName);
		}
		if (ex is SPDistributedCacheException)
		{
			ULS.SendTraceTag(1671512u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", methodName, usageName, ex.ToString());
			return ex;
		}
		if (ex is SerializationException)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", methodName, usageName, ex.ToString());
			return ex;
		}
		ULS.SendTraceTag(1671513u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", methodName, usageName, ex.ToString());
		return new SPDistributedCacheGenericException(ex.Message, ex);
	}

	internal static byte[] Encrypt(byte[] secretKey, byte[] buffer)
	{
		try
		{
			return Transform(secretKey, buffer, encrypt: true);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(131358u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in Encrypt - Exception '{0}'.", ex.ToString());
			throw new SPDistributedCachedObjectEncryptionFailedException("Failed to Encrypt data.", ex.InnerException);
		}
	}

	internal static byte[] Decrypt(byte[] secretKey, byte[] buffer)
	{
		try
		{
			return Transform(secretKey, buffer, encrypt: false);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(131359u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in Decrypt - Exception '{0}'.", ex.ToString());
			throw new SPDistributedCachedObjectDecryptionFailedException("Failed to Decrypt data.", ex.InnerException);
		}
	}

	private static byte[] Transform(byte[] secretKey, byte[] buffer, bool encrypt)
	{
		using AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider();
		byte[] array = buffer;
		aesCryptoServiceProvider.Key = secretKey;
		aesCryptoServiceProvider.Mode = CipherMode.CBC;
		ICryptoTransform cryptoTransform = null;
		try
		{
			int num = aesCryptoServiceProvider.BlockSize / 8;
			byte[] array2 = new byte[num];
			checked
			{
				if (encrypt)
				{
					RandomNumberGenerator randomNumberGenerator = new RNGCryptoServiceProvider();
					randomNumberGenerator.GetBytes(array2);
					aesCryptoServiceProvider.IV = array2;
					cryptoTransform = aesCryptoServiceProvider.CreateEncryptor();
				}
				else
				{
					Buffer.BlockCopy(buffer, 0, array2, 0, num);
					aesCryptoServiceProvider.IV = array2;
					array = new byte[buffer.Length - num];
					Buffer.BlockCopy(buffer, num, array, 0, array.Length);
					cryptoTransform = aesCryptoServiceProvider.CreateDecryptor();
				}
				byte[] array3 = Transform(array, cryptoTransform);
				if (encrypt)
				{
					byte[] array4 = new byte[num + array3.Length];
					Buffer.BlockCopy(array2, 0, array4, 0, num);
					Buffer.BlockCopy(array3, 0, array4, num, array3.Length);
					return array4;
				}
				return array3;
			}
		}
		catch
		{
			throw;
		}
		finally
		{
			cryptoTransform.Dispose();
		}
	}

	private static byte[] Transform(byte[] buffer, ICryptoTransform transformer)
	{
		using MemoryStream memoryStream = new MemoryStream();
		using CryptoStream cryptoStream = new CryptoStream(memoryStream, transformer, CryptoStreamMode.Write);
		cryptoStream.Write(buffer, 0, buffer.Length);
		cryptoStream.FlushFinalBlock();
		return memoryStream.ToArray();
	}

	internal static T ByteArrayToObject<T>(byte[] Buffer)
	{
		try
		{
			XmlObjectSerializer xmlObjectSerializer = new DataContractSerializer(typeof(T));
			using MemoryStream stream = new MemoryStream(Buffer);
			return (T)xmlObjectSerializer.ReadObject(stream);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(131360u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in ByteArrayToObject - Exception '{0}'.", ex.ToString());
			throw;
		}
	}

	internal static byte[] ObjectToByteArray(object obj)
	{
		if (obj != null)
		{
			XmlObjectSerializer xmlObjectSerializer = new DataContractSerializer(obj.GetType());
			using MemoryStream memoryStream = new MemoryStream();
			try
			{
				xmlObjectSerializer.WriteObject(memoryStream, obj);
				memoryStream.Flush();
				return memoryStream.ToArray();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(131361u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in ObjectToByteArray - Exception '{0}'.", ex.ToString());
				throw;
			}
		}
		return null;
	}

	internal static byte[] PreProcessData(byte[] secretKey, object cachedObject, bool bEncrptyData)
	{
		if (cachedObject == null)
		{
			return null;
		}
		byte[] array = ObjectToByteArray(cachedObject);
		if (bEncrptyData)
		{
			return Encrypt(secretKey, array);
		}
		return array;
	}

	internal static T PostProcessData<T>(byte[] secretKey, object cachedObject, bool bDecrptyData)
	{
		return PostProcessData<T>(secretKey, cachedObject, bDecrptyData, null);
	}

	internal static T PostProcessData<T>(byte[] secretKey, object cachedObject, bool bDecrptyData, SPDistributedCacheTelemetryData teleData)
	{
		try
		{
			if (cachedObject == null)
			{
				if (teleData != null)
				{
					teleData.ObjectSize = 0;
					teleData.OpType = (CacheOperation)2;
				}
				return default(T);
			}
			byte[] array = cachedObject as byte[];
			if (teleData != null)
			{
				teleData.ObjectSize = array.Length;
				teleData.OpType = (CacheOperation)0;
			}
			if (bDecrptyData)
			{
				try
				{
					return ByteArrayToObject<T>(Decrypt(secretKey, array));
				}
				catch (SPDistributedCachedObjectDecryptionFailedException ex)
				{
					ULS.SendTraceTag(8697673u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Unable to decrypt using secret key. Exception '{0}'.", ex.ToString());
				}
			}
			return ByteArrayToObject<T>(array);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(8697676u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unable to PostProcessData - Exception '{0}'.", ex2.ToString());
			throw;
		}
	}

	internal static IEnumerable<KeyValuePair<string, T>> PostProcessBulkData<T>(byte[] secretKey, IEnumerable<KeyValuePair<string, object>> cachedObjects, bool bDecrptyData)
	{
		Dictionary<string, T> dictionary = new Dictionary<string, T>();
		foreach (KeyValuePair<string, object> cachedObject in cachedObjects)
		{
			if (!dictionary.ContainsKey(cachedObject.Key))
			{
				dictionary.Add(cachedObject.Key, PostProcessData<T>(secretKey, cachedObject.Value, bDecrptyData));
			}
		}
		return dictionary;
	}

	internal static string SecureStringToString(SecureString sstrIn)
	{
		if (sstrIn == null)
		{
			return string.Empty;
		}
		IntPtr intPtr = IntPtr.Zero;
		string text = null;
		try
		{
			intPtr = Marshal.SecureStringToBSTR(sstrIn);
			return Marshal.PtrToStringBSTR(intPtr);
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeBSTR(intPtr);
			}
		}
	}

	internal static byte[] StringToBytes(string text)
	{
		if (string.IsNullOrEmpty(text) || text.Length == 0)
		{
			return null;
		}
		int num = text.Length / 2;
		checked
		{
			if (num * 2 != text.Length)
			{
				throw new ArgumentNullException("text");
			}
			byte[] array = new byte[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = Convert.ToByte(text.Substring(i * 2, 2), 16);
			}
			return array;
		}
	}

	internal static string BytesToString(byte[] data)
	{
		if (data == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (byte b in data)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, b.ToString("X2", CultureInfo.InvariantCulture));
		}
		return stringBuilder.ToString();
	}

	private static bool ByteArraysEqual(byte[] b1, byte[] b2)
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
		for (int i = 0; i < b1.Length; i = checked(i + 1))
		{
			if (b1[i] != b2[i])
			{
				return false;
			}
		}
		return true;
	}
}
