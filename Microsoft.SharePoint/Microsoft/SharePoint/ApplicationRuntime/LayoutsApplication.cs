using System;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FD9 RID: 4057
	internal class LayoutsApplication : BaseApplication
	{
		// Token: 0x17003213 RID: 12819
		// (get) Token: 0x0600A4C7 RID: 42183 RVA: 0x00431520 File Offset: 0x0042F720
		private static Regex LayoutsLangRegex
		{
			get
			{
				if (LayoutsApplication.s_LayoutsLangRegex == null)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						if (LayoutsApplication.s_LayoutsLangRegex == null)
						{
							LayoutsApplication.s_LayoutsLangRegex = new Regex("^\\/_layouts\\/(\\d{2}\\/)?(?<lcid>\\d{4,})\\/", RegexOptions.Compiled);
						}
					}
				}
				return LayoutsApplication.s_LayoutsLangRegex;
			}
		}

		// Token: 0x0600A4C8 RID: 42184 RVA: 0x00431574 File Offset: 0x0042F774
		internal static bool IsLcidPath(string path)
		{
			Match match = LayoutsApplication.LayoutsLangRegex.Match(path);
			return match.Success;
		}

		// Token: 0x04005F1D RID: 24349
		private const string LayoutsLcidRegexString = "^\\/_layouts\\/(\\d{2}\\/)?(?<lcid>\\d{4,})\\/";

		// Token: 0x04005F1E RID: 24350
		private static Regex s_LayoutsLangRegex;
	}
}
