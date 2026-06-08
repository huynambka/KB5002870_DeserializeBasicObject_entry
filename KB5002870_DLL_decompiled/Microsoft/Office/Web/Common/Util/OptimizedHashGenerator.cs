using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace Microsoft.Office.Web.Common.Util;

public class OptimizedHashGenerator : IHashGenerator
{
	private static readonly Lazy<IHashGenerator> _instance = new Lazy<IHashGenerator>(() => new OptimizedHashGenerator(new BasicObjectPoolForLoggingUtilities<SHA256CryptoServiceProvider>()));

	private readonly IObjectPool<SHA256CryptoServiceProvider> _objectPool;

	public static IHashGenerator Instance => _instance.Value;

	public OptimizedHashGenerator(IObjectPool<SHA256CryptoServiceProvider> objectPool)
	{
		_objectPool = objectPool;
	}

	public bool TryGenerateSha256Hash(string input, out byte[] hash)
	{
		SHA256CryptoServiceProvider sHA256CryptoServiceProvider = null;
		bool flag = true;
		try
		{
			sHA256CryptoServiceProvider = _objectPool.Rent();
			hash = sHA256CryptoServiceProvider.ComputeHash(Encoding.ASCII.GetBytes(input));
		}
		catch (Exception ex)
		{
			hash = null;
			flag = false;
			if (!(ex is ThreadAbortException))
			{
				LogSanitizationExceptionRecorder.Instance.ReportException(ex, 0u, "Failed to compute the hash");
			}
			try
			{
				sHA256CryptoServiceProvider?.Dispose();
			}
			catch (Exception)
			{
			}
		}
		finally
		{
			if (sHA256CryptoServiceProvider != null && flag)
			{
				_objectPool.Return(sHA256CryptoServiceProvider);
			}
		}
		return flag;
	}
}
