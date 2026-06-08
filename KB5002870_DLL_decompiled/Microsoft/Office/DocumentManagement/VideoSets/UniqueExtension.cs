using System;
using System.Text;

namespace Microsoft.Office.DocumentManagement.VideoSets;

internal static class UniqueExtension
{
	private static Random rand = new Random((int)DateTime.UtcNow.Ticks);

	private static int cchDigits = 6;

	private static string Separator = "_";

	public static int Length => cchDigits + Separator.Length;

	public static string GetUniqueExtension()
	{
		StringBuilder stringBuilder = new StringBuilder(Separator);
		for (int i = 0; i < cchDigits; i++)
		{
			uint num = (uint)rand.Next(36);
			if (num < 10)
			{
				stringBuilder.Append(num);
			}
			else
			{
				stringBuilder.Append((char)(65 + (num - 10)));
			}
		}
		return stringBuilder.ToString();
	}
}
