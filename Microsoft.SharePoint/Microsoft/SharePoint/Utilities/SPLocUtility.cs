using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FAC RID: 8108
	internal class SPLocUtility
	{
		// Token: 0x06014012 RID: 81938 RVA: 0x007BE560 File Offset: 0x007BC760
		internal static string GetLocalizedCountValue(string locText, string intervalText, int count)
		{
			List<string> list = new List<string>();
			string[] array = new string[] { "||" };
			string[] array2 = new string[] { "," };
			string[] array3 = new string[] { "-" };
			string text = "";
			int num = -1;
			list.AddRange(intervalText.Split(array, StringSplitOptions.None));
			for (int i = 0; i < list.Count; i++)
			{
				string text2 = list[i];
				if (!string.IsNullOrEmpty(text2))
				{
					string[] array4 = text2.Split(array2, StringSplitOptions.None);
					foreach (string text3 in array4)
					{
						if (!string.IsNullOrEmpty(text3))
						{
							int num2;
							if (!int.TryParse(text3, out num2))
							{
								if (text3.IndexOf('-') != -1)
								{
									string[] array6 = text3.Split(array3, StringSplitOptions.None);
									if (array6 != null && array6.Length == 2)
									{
										int num3;
										if (string.IsNullOrEmpty(array6[0]))
										{
											num3 = 0;
										}
										else if (!int.TryParse(array6[0], out num3))
										{
											goto IL_0189;
										}
										if (count >= num3)
										{
											if (string.IsNullOrEmpty(array6[1]))
											{
												num = i;
												break;
											}
											int num4;
											if (int.TryParse(array6[1], out num4) && count <= num4)
											{
												num = i;
												break;
											}
										}
									}
								}
								else if (text3.IndexOf('*') != -1)
								{
									string text4 = text3.Trim().Replace("*", "[0-9]*");
									Regex regex = new Regex("^" + text4 + "$");
									if (regex.IsMatch(count.ToString()))
									{
										num = i;
										break;
									}
								}
							}
							else if (count == num2)
							{
								num = i;
								break;
							}
						}
						IL_0189:;
					}
					if (num != -1)
					{
						break;
					}
				}
			}
			if (num != -1)
			{
				string[] array7 = locText.Split(array, StringSplitOptions.None);
				if (array7 != null && array7.Length > num)
				{
					text = array7[num];
				}
			}
			return text;
		}
	}
}
