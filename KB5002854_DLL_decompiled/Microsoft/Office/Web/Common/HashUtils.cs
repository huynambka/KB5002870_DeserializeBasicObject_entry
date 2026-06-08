using System;
using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;

namespace Microsoft.Office.Web.Common;

public static class HashUtils
{
	private static readonly ConcurrentDictionary<Type, HashAlgorithm> _providers = new ConcurrentDictionary<Type, HashAlgorithm>();

	public static byte[] GetHashBytes<T>(string data) where T : HashAlgorithm, new()
	{
		Encoding.UTF8.GetBytes(data);
		return GetHashBytes<T>(data, Encoding.UTF8);
	}

	public static byte[] GetHashBytes<T>(string data, Encoding encoding) where T : HashAlgorithm, new()
	{
		if (encoding == null)
		{
			throw new ArgumentNullException("encoding");
		}
		byte[] bytes = encoding.GetBytes(data);
		lock (_providers)
		{
			HashAlgorithm orAdd = _providers.GetOrAdd(typeof(T), (Type t) => new T());
			try
			{
				return orAdd.ComputeHash(bytes);
			}
			catch (CryptographicException)
			{
				_providers.TryRemove(typeof(T), out var _);
				throw;
			}
		}
	}

	public static byte[] GetSha256HashBytes(string data)
	{
		return GetHashBytes<SHA256CryptoServiceProvider>(data);
	}

	public static uint GetFirstUIntFromHash<T>(string data) where T : HashAlgorithm, new()
	{
		return BitConverter.ToUInt32(GetHashBytes<T>(data), 0);
	}

	public static string GetAsciiSha256HashBase64(string data)
	{
		return Convert.ToBase64String(GetHashBytes<SHA256CryptoServiceProvider>(data, Encoding.ASCII));
	}
}
