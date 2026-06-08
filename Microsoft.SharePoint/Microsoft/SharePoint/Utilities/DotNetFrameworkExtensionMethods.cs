using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200350E RID: 13582
	internal static class DotNetFrameworkExtensionMethods
	{
		// Token: 0x0601FA14 RID: 129556 RVA: 0x00AF908C File Offset: 0x00AF728C
		internal static string ToBitString(this BitArray bitArray)
		{
			StringBuilder stringBuilder = new StringBuilder(bitArray.Count);
			foreach (object obj in bitArray)
			{
				bool flag = (bool)obj;
				stringBuilder.Append(flag ? 1 : 0);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601FA15 RID: 129557 RVA: 0x00AF90FC File Offset: 0x00AF72FC
		public static string FastToString(this SharePointAuditOperation operation)
		{
			string text = DotNetFrameworkExtensionMethods.EnumStrings<SharePointAuditOperation>.GetEnumString(operation);
			if (text == null)
			{
				ULS.SendTraceTag(17647809U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "FastToString failed. Falled back to regular ToString(). Operation: '{0}'.", new object[] { operation });
				text = operation.ToString();
			}
			return text;
		}

		// Token: 0x0200350F RID: 13583
		private static class EnumStrings<T>
		{
			// Token: 0x1700A2D8 RID: 41688
			// (get) Token: 0x0601FA16 RID: 129558 RVA: 0x00AF914C File Offset: 0x00AF734C
			private static Dictionary<T, string> StringDictionary
			{
				get
				{
					if (DotNetFrameworkExtensionMethods.EnumStrings<T>._stringDictionary == null)
					{
						Type typeFromHandle = typeof(T);
						if (!typeFromHandle.IsEnum)
						{
							throw new InvalidOperationException("Generic type must be an enumeration.");
						}
						Dictionary<T, string> dictionary = new Dictionary<T, string>();
						foreach (object obj in Enum.GetValues(typeFromHandle))
						{
							T t = (T)((object)obj);
							if (!dictionary.ContainsKey(t))
							{
								dictionary.Add(t, t.ToString());
							}
						}
						DotNetFrameworkExtensionMethods.EnumStrings<T>._stringDictionary = dictionary;
					}
					return DotNetFrameworkExtensionMethods.EnumStrings<T>._stringDictionary;
				}
			}

			// Token: 0x0601FA17 RID: 129559 RVA: 0x00AF91F4 File Offset: 0x00AF73F4
			public static string GetEnumString(T value)
			{
				string text;
				if (!DotNetFrameworkExtensionMethods.EnumStrings<T>.StringDictionary.TryGetValue(value, out text))
				{
					text = null;
				}
				return text;
			}

			// Token: 0x04019E2E RID: 106030
			private static Dictionary<T, string> _stringDictionary;
		}
	}
}
