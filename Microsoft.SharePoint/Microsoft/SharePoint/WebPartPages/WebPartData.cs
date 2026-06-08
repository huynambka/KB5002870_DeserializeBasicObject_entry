using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002ED0 RID: 11984
	internal class WebPartData
	{
		// Token: 0x0601CFAD RID: 118701 RVA: 0x009E9ECC File Offset: 0x009E80CC
		private CultureInfo GetCultureFromDirName(string dirName)
		{
			CultureInfo cultureInfo;
			if (!WebPartData.__cultureTable.TryGetValue(dirName, out cultureInfo))
			{
				try
				{
					cultureInfo = (WebPartData.__cultureTable[dirName] = new CultureInfo(dirName));
				}
				catch
				{
					cultureInfo = CultureInfo.InvariantCulture;
				}
			}
			return cultureInfo;
		}

		// Token: 0x0601CFAE RID: 118702 RVA: 0x009E9F18 File Offset: 0x009E8118
		public static WebPartData InitWebPartDataFromFile(string filePath)
		{
			WebPartData webPartData = new WebPartData();
			int num = filePath.LastIndexOf(Path.DirectorySeparatorChar);
			CultureInfo cultureInfo = CultureInfo.InvariantCulture;
			if (num > 0)
			{
				int num2 = filePath.LastIndexOf(Path.DirectorySeparatorChar, num - 1, num - 1);
				string text = filePath.Substring(num2 + 1, num - num2 - 1);
				cultureInfo = webPartData.GetCultureFromDirName(text);
			}
			webPartData.FilePath = filePath.ToLower(CultureInfo.InvariantCulture);
			webPartData.FileName = filePath.Substring(num + 1);
			webPartData.Culture = cultureInfo;
			return webPartData;
		}

		// Token: 0x040181D7 RID: 98775
		private static SPVolatileCache<string, CultureInfo> __cultureTable = new SPVolatileCache<string, CultureInfo>();

		// Token: 0x040181D8 RID: 98776
		public string FilePath;

		// Token: 0x040181D9 RID: 98777
		public string Title;

		// Token: 0x040181DA RID: 98778
		public string Description;

		// Token: 0x040181DB RID: 98779
		public string PartImageLink;

		// Token: 0x040181DC RID: 98780
		public string FileName;

		// Token: 0x040181DD RID: 98781
		public CultureInfo Culture;

		// Token: 0x040181DE RID: 98782
		public string Assembly;

		// Token: 0x040181DF RID: 98783
		public string TypeName;
	}
}
