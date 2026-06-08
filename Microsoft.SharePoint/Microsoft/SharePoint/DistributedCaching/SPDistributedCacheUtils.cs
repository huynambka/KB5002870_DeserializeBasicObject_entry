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
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A28 RID: 6696
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	internal sealed class SPDistributedCacheUtils
	{
		// Token: 0x06010CE4 RID: 68836 RVA: 0x00680B78 File Offset: 0x0067ED78
		internal static bool IsSerializable(object o)
		{
			if (o == null)
			{
				return false;
			}
			Type type = o.GetType();
			return Attribute.IsDefined(type, typeof(DataContractAttribute)) || type.IsSerializable || o is IXmlSerializable;
		}

		// Token: 0x06010CE5 RID: 68837 RVA: 0x00680BB8 File Offset: 0x0067EDB8
		internal static Exception HandleDataCacheException(DataCacheException ex, string methodName, string usageName)
		{
			switch (ex.ErrorCode)
			{
			case 5:
				ULS.SendTraceTag(1671500U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", new object[]
				{
					methodName,
					usageName,
					ex.ToString()
				});
				return new SPDistributedCacheRegionNotFoundException("Region not found.", ex);
			case 6:
				ULS.SendTraceTag(1671498U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", new object[]
				{
					methodName,
					usageName,
					ex.ToString()
				});
				return new SPDistributedCacheKeyNotFoundException("Key not found.", ex);
			case 7:
				ULS.SendTraceTag(1671499U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", new object[]
				{
					methodName,
					usageName,
					ex.ToString()
				});
				return new SPDistributedCacheRegionAlreadyExistsException("A region with this name already exists.", ex);
			case 8:
				ULS.SendTraceTag(1671497U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", new object[]
				{
					methodName,
					usageName,
					ex.ToString()
				});
				return new SPDistributedCacheDuplicateKeyException("Key already exists.", ex);
			case 11:
				ULS.SendTraceTag(1671502U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", new object[]
				{
					methodName,
					usageName,
					ex.ToString()
				});
				return new SPDistributedCachedObjectAlreadyLockedException("Object is already locked.", ex);
			case 12:
				ULS.SendTraceTag(1671503U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", new object[]
				{
					methodName,
					usageName,
					ex.ToString()
				});
				return new SPDistributedCachedObjectNotLockedException("Object is not locked.", ex);
			case 13:
				ULS.SendTraceTag(1671501U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", new object[]
				{
					methodName,
					usageName,
					ex.ToString()
				});
				return new SPDistributedCacheInvalidCacheLockHandleException("Invalid Cache Lock Handle", ex);
			case 16:
				ULS.SendTraceTag(1671509U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", new object[]
				{
					methodName,
					usageName,
					ex.ToString()
				});
				return new SPDistributedCacheConnectionTerminatedException("Connection to the server terminated,check if the cache host(s) is running ", ex);
			case 17:
				if (ex.SubStatus == 5)
				{
					ULS.SendTraceTag(1671504U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", new object[]
					{
						methodName,
						usageName,
						ex.ToString()
					});
					return new SPDistributedCacheClusterDownException("Cache cluster is down, restart the cache cluster and Retry", ex);
				}
				if (ex.SubStatus == 1)
				{
					ULS.SendTraceTag(1671505U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", new object[]
					{
						methodName,
						usageName,
						ex.ToString()
					});
					return new SPDistributedCacheServerStillConfiguringException("Cache server is reconfiguring, Retry Later", ex);
				}
				if (ex.SubStatus == 2)
				{
					ULS.SendTraceTag(1671506U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", new object[]
					{
						methodName,
						usageName,
						ex.ToString()
					});
					return new SPDistributedCacheNotEnoughCacheHostsPresentException("Not enough cache hosts are present in the cluster to support this operation", ex);
				}
				if (ex.SubStatus == 6 || ex.SubStatus == 8)
				{
					ULS.SendTraceTag(1671507U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", new object[]
					{
						methodName,
						usageName,
						ex.ToString()
					});
					return new SPDistributedCacheServerThrottledException("Cache Server is running low on memory. Retry Later.", ex);
				}
				ULS.SendTraceTag(1671508U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", new object[]
				{
					methodName,
					usageName,
					ex.ToString()
				});
				return new SPDistributedCacheGenericException(ex.Message, ex);
			case 18:
				ULS.SendTraceTag(1671510U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", new object[]
				{
					methodName,
					usageName,
					ex.ToString()
				});
				return new SPDistributedCacheClientRequestTimeOutException("Communications with the cache cluster has experienced a delay past the timeout value,please increase the RequestTimeout of the client.", ex);
			}
			ULS.SendTraceTag(1671511U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", new object[]
			{
				methodName,
				usageName,
				ex.ToString()
			});
			return new SPDistributedCacheGenericException(ex.Message, ex);
		}

		// Token: 0x06010CE6 RID: 68838 RVA: 0x00680FF0 File Offset: 0x0067F1F0
		internal static Exception HandleException(Exception ex, string methodName, string usageName)
		{
			DataCacheException ex2 = ex as DataCacheException;
			if (ex2 != null)
			{
				return SPDistributedCacheUtils.HandleDataCacheException(ex2, methodName, usageName);
			}
			if (ex is SPDistributedCacheException)
			{
				ULS.SendTraceTag(1671512U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", new object[]
				{
					methodName,
					usageName,
					ex.ToString()
				});
				return ex;
			}
			if (ex is SerializationException)
			{
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", new object[]
				{
					methodName,
					usageName,
					ex.ToString()
				});
				return ex;
			}
			ULS.SendTraceTag(1671513U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in method '{0}' , usage '{1}' - Exception '{2}'.", new object[]
			{
				methodName,
				usageName,
				ex.ToString()
			});
			return new SPDistributedCacheGenericException(ex.Message, ex);
		}

		// Token: 0x06010CE7 RID: 68839 RVA: 0x006810BC File Offset: 0x0067F2BC
		internal static byte[] Encrypt(byte[] secretKey, byte[] buffer)
		{
			byte[] array;
			try
			{
				array = SPDistributedCacheUtils.Transform(secretKey, buffer, true);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(131358U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in Encrypt - Exception '{0}'.", new object[] { ex.ToString() });
				throw new SPDistributedCachedObjectEncryptionFailedException("Failed to Encrypt data.", ex.InnerException);
			}
			return array;
		}

		// Token: 0x06010CE8 RID: 68840 RVA: 0x00681120 File Offset: 0x0067F320
		internal static byte[] Decrypt(byte[] secretKey, byte[] buffer)
		{
			byte[] array;
			try
			{
				array = SPDistributedCacheUtils.Transform(secretKey, buffer, false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(131359U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in Decrypt - Exception '{0}'.", new object[] { ex.ToString() });
				throw new SPDistributedCachedObjectDecryptionFailedException("Failed to Decrypt data.", ex.InnerException);
			}
			return array;
		}

		// Token: 0x06010CE9 RID: 68841 RVA: 0x00681184 File Offset: 0x0067F384
		private static byte[] Transform(byte[] secretKey, byte[] buffer, bool encrypt)
		{
			byte[] array5;
			using (AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider())
			{
				byte[] array = buffer;
				aesCryptoServiceProvider.Key = secretKey;
				aesCryptoServiceProvider.Mode = CipherMode.CBC;
				ICryptoTransform cryptoTransform = null;
				try
				{
					int num = aesCryptoServiceProvider.BlockSize / 8;
					byte[] array2 = new byte[num];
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
					byte[] array3 = SPDistributedCacheUtils.Transform(array, cryptoTransform);
					if (encrypt)
					{
						byte[] array4 = new byte[num + array3.Length];
						Buffer.BlockCopy(array2, 0, array4, 0, num);
						Buffer.BlockCopy(array3, 0, array4, num, array3.Length);
						array5 = array4;
					}
					else
					{
						array5 = array3;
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
			return array5;
		}

		// Token: 0x06010CEA RID: 68842 RVA: 0x00681290 File Offset: 0x0067F490
		private static byte[] Transform(byte[] buffer, ICryptoTransform transformer)
		{
			byte[] array2;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (CryptoStream cryptoStream = new CryptoStream(memoryStream, transformer, CryptoStreamMode.Write))
				{
					cryptoStream.Write(buffer, 0, buffer.Length);
					cryptoStream.FlushFinalBlock();
					byte[] array = memoryStream.ToArray();
					array2 = array;
				}
			}
			return array2;
		}

		// Token: 0x06010CEB RID: 68843 RVA: 0x006812FC File Offset: 0x0067F4FC
		internal static T ByteArrayToObject<T>(byte[] Buffer)
		{
			T t;
			try
			{
				XmlObjectSerializer xmlObjectSerializer = new DataContractSerializer(typeof(T));
				using (MemoryStream memoryStream = new MemoryStream(Buffer))
				{
					t = (T)((object)xmlObjectSerializer.ReadObject(memoryStream));
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(131360U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in ByteArrayToObject - Exception '{0}'.", new object[] { ex.ToString() });
				throw;
			}
			return t;
		}

		// Token: 0x06010CEC RID: 68844 RVA: 0x00681384 File Offset: 0x0067F584
		internal static byte[] ObjectToByteArray(object obj)
		{
			if (obj != null)
			{
				XmlObjectSerializer xmlObjectSerializer = new DataContractSerializer(obj.GetType());
				using (MemoryStream memoryStream = new MemoryStream())
				{
					try
					{
						xmlObjectSerializer.WriteObject(memoryStream, obj);
						memoryStream.Flush();
						return memoryStream.ToArray();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(131361U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in ObjectToByteArray - Exception '{0}'.", new object[] { ex.ToString() });
						throw;
					}
				}
			}
			return null;
		}

		// Token: 0x06010CED RID: 68845 RVA: 0x00681414 File Offset: 0x0067F614
		internal static byte[] PreProcessData(byte[] secretKey, object cachedObject, bool bEncrptyData)
		{
			if (cachedObject == null)
			{
				return null;
			}
			byte[] array = SPDistributedCacheUtils.ObjectToByteArray(cachedObject);
			if (bEncrptyData)
			{
				return SPDistributedCacheUtils.Encrypt(secretKey, array);
			}
			return array;
		}

		// Token: 0x06010CEE RID: 68846 RVA: 0x00681439 File Offset: 0x0067F639
		internal static T PostProcessData<T>(byte[] secretKey, object cachedObject, bool bDecrptyData)
		{
			return SPDistributedCacheUtils.PostProcessData<T>(secretKey, cachedObject, bDecrptyData, null);
		}

		// Token: 0x06010CEF RID: 68847 RVA: 0x00681444 File Offset: 0x0067F644
		internal static T PostProcessData<T>(byte[] secretKey, object cachedObject, bool bDecrptyData, SPDistributedCacheTelemetryData teleData)
		{
			T t;
			try
			{
				if (cachedObject == null)
				{
					if (teleData != null)
					{
						teleData.ObjectSize = 0;
						teleData.OpType = CacheOperation.Miss;
					}
					t = default(T);
				}
				else
				{
					byte[] array = cachedObject as byte[];
					if (teleData != null)
					{
						teleData.ObjectSize = array.Length;
						teleData.OpType = CacheOperation.Read;
					}
					if (bDecrptyData)
					{
						try
						{
							return SPDistributedCacheUtils.ByteArrayToObject<T>(SPDistributedCacheUtils.Decrypt(secretKey, array));
						}
						catch (SPDistributedCachedObjectDecryptionFailedException ex)
						{
							ULS.SendTraceTag(8697673U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Unable to decrypt using secret key. Exception '{0}'.", new object[] { ex.ToString() });
						}
					}
					t = SPDistributedCacheUtils.ByteArrayToObject<T>(array);
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(8697676U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unable to PostProcessData - Exception '{0}'.", new object[] { ex2.ToString() });
				throw;
			}
			return t;
		}

		// Token: 0x06010CF0 RID: 68848 RVA: 0x00681524 File Offset: 0x0067F724
		internal static IEnumerable<KeyValuePair<string, T>> PostProcessBulkData<T>(byte[] secretKey, IEnumerable<KeyValuePair<string, object>> cachedObjects, bool bDecrptyData)
		{
			Dictionary<string, T> dictionary = new Dictionary<string, T>();
			foreach (KeyValuePair<string, object> keyValuePair in cachedObjects)
			{
				if (!dictionary.ContainsKey(keyValuePair.Key))
				{
					dictionary.Add(keyValuePair.Key, SPDistributedCacheUtils.PostProcessData<T>(secretKey, keyValuePair.Value, bDecrptyData));
				}
			}
			return dictionary;
		}

		// Token: 0x06010CF1 RID: 68849 RVA: 0x00681598 File Offset: 0x0067F798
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
				text = Marshal.PtrToStringBSTR(intPtr);
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeBSTR(intPtr);
				}
			}
			return text;
		}

		// Token: 0x06010CF2 RID: 68850 RVA: 0x006815EC File Offset: 0x0067F7EC
		internal static byte[] StringToBytes(string text)
		{
			if (string.IsNullOrEmpty(text) || text.Length == 0)
			{
				return null;
			}
			int num = text.Length / 2;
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

		// Token: 0x06010CF3 RID: 68851 RVA: 0x00681654 File Offset: 0x0067F854
		internal static string BytesToString(byte[] data)
		{
			if (data == null)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (byte b in data)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, b.ToString("X2", CultureInfo.InvariantCulture), new object[0]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06010CF4 RID: 68852 RVA: 0x006816B0 File Offset: 0x0067F8B0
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
			for (int i = 0; i < b1.Length; i++)
			{
				if (b1[i] != b2[i])
				{
					return false;
				}
			}
			return true;
		}
	}
}
