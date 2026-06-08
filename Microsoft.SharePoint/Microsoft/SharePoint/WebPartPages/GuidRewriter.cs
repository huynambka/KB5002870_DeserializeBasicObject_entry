using System;
using System.Collections.Specialized;
using System.Text.RegularExpressions;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FDD RID: 12253
	internal class GuidRewriter
	{
		// Token: 0x0601DA7B RID: 121467 RVA: 0x00A39E49 File Offset: 0x00A38049
		internal GuidRewriter(StringDictionary dict)
		{
			this.m_dict = dict;
		}

		// Token: 0x0601DA7C RID: 121468 RVA: 0x00A39E58 File Offset: 0x00A38058
		public string MatchGuid(Match c)
		{
			if (this.m_dict.ContainsKey(c.Value))
			{
				return this.m_dict[c.Value];
			}
			return c.Value;
		}

		// Token: 0x0601DA7D RID: 121469 RVA: 0x00A39E85 File Offset: 0x00A38085
		internal string Rewrite(string str)
		{
			return Regex.Replace(str, GuidRewriter.s_guidPat, new MatchEvaluator(this.MatchGuid));
		}

		// Token: 0x04018CD6 RID: 101590
		private StringDictionary m_dict;

		// Token: 0x04018CD7 RID: 101591
		private static string s_guidPat = "[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}";
	}
}
