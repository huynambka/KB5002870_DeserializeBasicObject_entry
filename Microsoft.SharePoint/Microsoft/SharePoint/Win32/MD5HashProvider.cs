using System;
using System.IO;
using System.Security.Cryptography;

namespace Microsoft.SharePoint.Win32
{
	// Token: 0x02002476 RID: 9334
	internal class MD5HashProvider : IDisposable
	{
		// Token: 0x06016E6A RID: 93802 RVA: 0x008BE0D5 File Offset: 0x008BC2D5
		internal MD5HashProvider()
		{
			if (!SPAdvApi32.UnsafeNativeMethods.CryptAcquireContext(out this.hProv, null, null, 1U, 4026531840U))
			{
				throw new CryptographicException();
			}
		}

		// Token: 0x06016E6B RID: 93803 RVA: 0x008BE104 File Offset: 0x008BC304
		~MD5HashProvider()
		{
			this.Dispose(false);
		}

		// Token: 0x06016E6C RID: 93804 RVA: 0x008BE134 File Offset: 0x008BC334
		void IDisposable.Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06016E6D RID: 93805 RVA: 0x008BE144 File Offset: 0x008BC344
		private void Dispose(bool disposing)
		{
			IntPtr intPtr = this.hProv;
			this.hProv = (IntPtr)0;
			SPAdvApi32.UnsafeNativeMethods.CryptReleaseContext(intPtr, 0U);
		}

		// Token: 0x06016E6E RID: 93806 RVA: 0x008BE16C File Offset: 0x008BC36C
		internal byte[] GetHash(Stream inputStream)
		{
			IntPtr intPtr = (IntPtr)0;
			byte[] array = null;
			try
			{
				intPtr = this.CreateHash();
				byte[] array2 = new byte[4096];
				int num;
				do
				{
					num = inputStream.Read(array2, 0, 4096);
					if (num > 0)
					{
						this.AddHashData(intPtr, array2, (uint)num);
					}
				}
				while (num > 0);
				array = this.ComputeHash(intPtr);
			}
			finally
			{
				SPAdvApi32.UnsafeNativeMethods.CryptDestroyHash(intPtr);
			}
			return array;
		}

		// Token: 0x06016E6F RID: 93807 RVA: 0x008BE1D8 File Offset: 0x008BC3D8
		internal byte[] GetHash(byte[] hashInput)
		{
			IntPtr intPtr = (IntPtr)0;
			byte[] array = null;
			try
			{
				intPtr = this.CreateHash();
				this.AddHashData(intPtr, hashInput, (uint)hashInput.Length);
				array = this.ComputeHash(intPtr);
			}
			finally
			{
				SPAdvApi32.UnsafeNativeMethods.CryptDestroyHash(intPtr);
			}
			return array;
		}

		// Token: 0x06016E70 RID: 93808 RVA: 0x008BE224 File Offset: 0x008BC424
		internal IntPtr CreateHash()
		{
			IntPtr intPtr;
			if (!SPAdvApi32.UnsafeNativeMethods.CryptCreateHash(this.hProv, 32771U, (IntPtr)0, 0U, out intPtr))
			{
				throw new CryptographicException();
			}
			return intPtr;
		}

		// Token: 0x06016E71 RID: 93809 RVA: 0x008BE253 File Offset: 0x008BC453
		internal void AddHashData(IntPtr hHash, byte[] hashInput, uint cbSize)
		{
			if (!SPAdvApi32.UnsafeNativeMethods.CryptHashData(hHash, hashInput, cbSize, 0U))
			{
				throw new CryptographicException();
			}
		}

		// Token: 0x06016E72 RID: 93810 RVA: 0x008BE268 File Offset: 0x008BC468
		internal byte[] ComputeHash(IntPtr hHash)
		{
			bool flag = false;
			uint num = 0U;
			byte[] array = null;
			uint num2 = 4U;
			if (SPAdvApi32.UnsafeNativeMethods.CryptGetHashParam(hHash, 4U, out num, ref num2, 0U) && num == 16U)
			{
				array = new byte[16];
				if (SPAdvApi32.UnsafeNativeMethods.CryptGetHashParam(hHash, 2U, array, ref num, 0U))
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

		// Token: 0x0400EB24 RID: 60196
		private IntPtr hProv = (IntPtr)0;
	}
}
