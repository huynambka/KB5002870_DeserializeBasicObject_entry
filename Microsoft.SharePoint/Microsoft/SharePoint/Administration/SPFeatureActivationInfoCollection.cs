using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008BC RID: 2236
	internal class SPFeatureActivationInfoCollection : List<SPFeatureActivationInfo>
	{
		// Token: 0x06005C52 RID: 23634 RVA: 0x002C2324 File Offset: 0x002C0524
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			HashSet<string> hashSet = new HashSet<string>();
			foreach (SPFeatureActivationInfo spfeatureActivationInfo in this)
			{
				string text = spfeatureActivationInfo.ToString();
				if (!hashSet.Contains(text))
				{
					stringBuilder.Append(text);
					hashSet.Add(text);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06005C53 RID: 23635 RVA: 0x002C23A0 File Offset: 0x002C05A0
		public static bool TryParse(string input, out SPFeatureActivationInfoCollection result)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			result = null;
			string[] array = input.Split(SPFeatureActivationInfoCollection.delimiters, StringSplitOptions.RemoveEmptyEntries);
			SPFeatureActivationInfoCollection spfeatureActivationInfoCollection = new SPFeatureActivationInfoCollection();
			foreach (string text in array)
			{
				SPFeatureActivationInfo spfeatureActivationInfo = null;
				if (!SPFeatureActivationInfo.TryParse(text, out spfeatureActivationInfo))
				{
					return false;
				}
				spfeatureActivationInfoCollection.Add(spfeatureActivationInfo);
			}
			result = spfeatureActivationInfoCollection;
			return true;
		}

		// Token: 0x040037B1 RID: 14257
		private static char[] delimiters = new char[] { ';' };
	}
}
