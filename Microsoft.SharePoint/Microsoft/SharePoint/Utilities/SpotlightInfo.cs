using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002095 RID: 8341
	internal class SpotlightInfo
	{
		// Token: 0x060147F5 RID: 83957 RVA: 0x007EFB0E File Offset: 0x007EDD0E
		internal SpotlightInfo(string spotlightInfo)
		{
			this.ParseSpotlightFolders(spotlightInfo);
		}

		// Token: 0x060147F6 RID: 83958 RVA: 0x007EFB20 File Offset: 0x007EDD20
		public override string ToString()
		{
			string text = SpotlightInfo.ConvertCategoryListToString(this.defaultFolderIds);
			string text2 = SpotlightInfo.ConvertCategoryListToString(this.recursiveFolderIds);
			StringBuilder stringBuilder = new StringBuilder(text);
			if (!string.IsNullOrEmpty(text2))
			{
				if (!string.IsNullOrEmpty(text))
				{
					stringBuilder.Append('$');
				}
				stringBuilder.Append('r');
				stringBuilder.Append(text2);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060147F7 RID: 83959 RVA: 0x007EFB7C File Offset: 0x007EDD7C
		private static string ConvertCategoryListToString(Dictionary<int, List<int>> category)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (int num in category.Keys)
			{
				if (category[num].Count > 0)
				{
					stringBuilder.Append(num);
					stringBuilder.Append('=');
					stringBuilder.Append(string.Join<int>(char.ToString(';'), category[num]));
					stringBuilder.Append('|');
				}
			}
			if (stringBuilder.Length > 0)
			{
				return char.ToString('|') + stringBuilder.ToString();
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060147F8 RID: 83960 RVA: 0x007EFC34 File Offset: 0x007EDE34
		private void ParseSpotlightFolders(string viewSpotlightInfo)
		{
			this.defaultFolderIds = new Dictionary<int, List<int>>();
			this.recursiveFolderIds = new Dictionary<int, List<int>>();
			if (!string.IsNullOrEmpty(viewSpotlightInfo))
			{
				string[] array = viewSpotlightInfo.Split(new char[] { '$' });
				foreach (string text in array)
				{
					string text2 = text;
					if (!string.IsNullOrEmpty(text2))
					{
						Dictionary<int, List<int>> dictionary;
						if (text2[0] == 'r')
						{
							text2 = text2.Substring(1);
							dictionary = this.recursiveFolderIds;
						}
						else
						{
							dictionary = this.defaultFolderIds;
						}
						string[] array3 = text2.Split(new char[] { '|' });
						foreach (string text3 in array3)
						{
							if (!string.IsNullOrEmpty(text3))
							{
								int num = text3.IndexOf('=');
								int num2;
								if (num > 0 && num + 1 < text3.Length && int.TryParse(text3.Substring(0, num), out num2) && num2 >= 0 && !dictionary.ContainsKey(num2))
								{
									List<int> list = new List<int>();
									string[] array5 = text3.Substring(num + 1).Split(new char[] { ';' });
									foreach (string text4 in array5)
									{
										int num3;
										if (int.TryParse(text4, out num3) && num3 >= 0)
										{
											list.Add(num3);
										}
									}
									if (list.Count > 0)
									{
										dictionary.Add(num2, list);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0400D64A RID: 54858
		private const char spotlightFolderDelimiter = '|';

		// Token: 0x0400D64B RID: 54859
		private const char spotlightFolderItemSplitter = '=';

		// Token: 0x0400D64C RID: 54860
		private const char spotlightItemDelimiter = ';';

		// Token: 0x0400D64D RID: 54861
		private const char spotlightCategoryDelimiter = '$';

		// Token: 0x0400D64E RID: 54862
		private const char spotlightRecursiveMarker = 'r';

		// Token: 0x0400D64F RID: 54863
		internal Dictionary<int, List<int>> defaultFolderIds;

		// Token: 0x0400D650 RID: 54864
		internal Dictionary<int, List<int>> recursiveFolderIds;
	}
}
