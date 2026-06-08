using System;
using System.Collections.Generic;
using System.Globalization;
using AbsBlobStore;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

public abstract class SPAzureBlobCredentialBase
{
	internal static void ValidateLengthOfLocator(string primaryReadSas, string drReadSas)
	{
		Uri sasUri = new Uri(primaryReadSas.Split(',')[0]);
		Uri sasUri2 = new Uri(drReadSas.Split(',')[0]);
		string empty = string.Empty;
		List<string> list = new List<string>();
		list.Add(Utils.GetLocatorStringForUri(sasUri));
		list.Add(Utils.GetLocatorStringForUri(sasUri2));
		list.Sort(StringComparer.OrdinalIgnoreCase);
		empty = string.Join(";", list);
		ULS.SendTraceTag(18617427u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Locator will be size of [{0}], and be [{1}]", empty.Length, empty);
		if (empty.Length + 8 >= 64)
		{
			throw new SPException(string.Format(CultureInfo.InvariantCulture, "Locator That will be generated for SAS Keys will be too long. We only allow {0} characters, and we recieved one that will be {1} characters.", new object[2]
			{
				64,
				empty.Length + 8
			}));
		}
	}
}
