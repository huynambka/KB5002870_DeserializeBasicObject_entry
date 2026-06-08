using System;
using System.Security.Cryptography;

namespace Microsoft.FileServices;

public static class RandomGenerator
{
	private static RNGCryptoServiceProvider global = new RNGCryptoServiceProvider();

	[ThreadStatic]
	private static Random local;

	public static string Next()
	{
		Random random = local;
		if (random == null)
		{
			byte[] array = new byte[4];
			global.GetBytes(array);
			random = (local = new Random(BitConverter.ToInt32(array, 0)));
		}
		return $"{random.Next(0, 255):X2}";
	}
}
