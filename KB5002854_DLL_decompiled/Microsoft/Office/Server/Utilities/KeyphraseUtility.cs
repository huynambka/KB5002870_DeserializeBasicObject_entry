using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.NaturalLanguage.Core.Interfaces;
using Microsoft.NaturalLanguage.KeywordExtraction;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Utilities;

internal class KeyphraseUtility
{
	public static string[] ExtractKeywords(SPListItem listItem)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		List<string> list = new List<string>();
		if (listItem != null)
		{
			try
			{
				ContentItem val = new ContentItem(string.Empty, CultureInfo.InvariantCulture);
				val.Type = (ContentType)5;
				val.Title = listItem.Title;
				if (string.IsNullOrWhiteSpace(val.Title))
				{
					val.Title = listItem.Name;
				}
				KeywordExtractor val2 = new KeywordExtractor();
				val2.ShortTextMode = true;
				IEnumerable<Keyword> enumerable = val2.Extract(val);
				foreach (Keyword item in enumerable)
				{
					list.Add("\"" + item.KeywordString + "\"");
				}
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(1946901u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "Argument Exception in KeyphraseUtilities: " + ex.Message);
			}
		}
		return list.ToArray();
	}
}
