using System;

namespace Microsoft.Office.Visio.Server.Model;

internal static class ArgumentHelper
{
	internal static void CheckByte(int value, string paramName)
	{
		if (value < 0 || value > 255)
		{
			throw new ArgumentException(null, paramName);
		}
	}

	internal static void CheckUShort(int value, string paramName)
	{
		if (value < 0 || value > 65535)
		{
			throw new ArgumentException(null, paramName);
		}
	}
}
