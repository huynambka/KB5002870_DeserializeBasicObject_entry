using System;

namespace Microsoft.Office.Visio.Server.Model;

internal static class MathHelper
{
	internal static bool MsoIsEqual(float num1, float num2)
	{
		return (double)Math.Abs(num1 - num2) < 2.384185791015625E-07;
	}
}
