using System;
using System.IO;
using System.Security.Cryptography;

namespace Microsoft.SharePoint.Win32;

internal class MD5HashProvider : IDisposable
{
	private IntPtr hProv = (IntPtr)0;

	internal MD5HashProvider()
	{
		if (!SPAdvApi32.UnsafeNativeMethods.CryptAcquireContext(out hProv, null, null, 1u, 4026531840u))
		{
			throw new CryptographicException();
		}
	}

	~MD5HashProvider()
	{
		Dispose(disposing: false);
	}

	void IDisposable.Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		IntPtr intPtr = hProv;
		hProv = (IntPtr)0;
		SPAdvApi32.UnsafeNativeMethods.CryptReleaseContext(intPtr, 0u);
	}

	internal byte[] GetHash(Stream inputStream)
	{
		IntPtr hHash = (IntPtr)0;
		byte[] array = null;
		try
		{
			hHash = CreateHash();
			byte[] array2 = new byte[4096];
			int num;
			do
			{
				num = inputStream.Read(array2, 0, 4096);
				if (num > 0)
				{
					AddHashData(hHash, array2, (uint)num);
				}
			}
			while (num > 0);
			return ComputeHash(hHash);
		}
		finally
		{
			SPAdvApi32.UnsafeNativeMethods.CryptDestroyHash(hHash);
		}
	}

	internal byte[] GetHash(byte[] hashInput)
	{
		IntPtr hHash = (IntPtr)0;
		byte[] array = null;
		try
		{
			hHash = CreateHash();
			AddHashData(hHash, hashInput, (uint)hashInput.Length);
			return ComputeHash(hHash);
		}
		finally
		{
			SPAdvApi32.UnsafeNativeMethods.CryptDestroyHash(hHash);
		}
	}

	internal IntPtr CreateHash()
	{
		if (!SPAdvApi32.UnsafeNativeMethods.CryptCreateHash(hProv, 32771u, (IntPtr)0, 0u, out var phHash))
		{
			throw new CryptographicException();
		}
		return phHash;
	}

	internal void AddHashData(IntPtr hHash, byte[] hashInput, uint cbSize)
	{
		if (!SPAdvApi32.UnsafeNativeMethods.CryptHashData(hHash, hashInput, cbSize, 0u))
		{
			throw new CryptographicException();
		}
	}

	internal byte[] ComputeHash(IntPtr hHash)
	{
		bool flag = false;
		uint data = 0u;
		byte[] array = null;
		uint length = 4u;
		if (SPAdvApi32.UnsafeNativeMethods.CryptGetHashParam(hHash, 4u, out data, ref length, 0u) && data == 16)
		{
			array = new byte[16];
			if (SPAdvApi32.UnsafeNativeMethods.CryptGetHashParam(hHash, 2u, array, ref data, 0u))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			throw new CryptographicException();
		}
		return array;
	}
}
