using System;
using System.Collections.Generic;
using System.Globalization;
using AbsBlobStore;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200075B RID: 1883
	public abstract class SPAzureBlobCredentialBase
	{
		// Token: 0x06004957 RID: 18775 RVA: 0x0023F334 File Offset: 0x0023D534
		internal static void ValidateLengthOfLocator(string primaryReadSas, string drReadSas)
		{
			Uri uri = new Uri(primaryReadSas.Split(new char[] { ',' })[0]);
			Uri uri2 = new Uri(drReadSas.Split(new char[] { ',' })[0]);
			string text = string.Empty;
			List<string> list = new List<string>();
			list.Add(Utils.GetLocatorStringForUri(uri));
			list.Add(Utils.GetLocatorStringForUri(uri2));
			list.Sort(StringComparer.OrdinalIgnoreCase);
			text = string.Join(";", list);
			ULS.SendTraceTag(18617427U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Locator will be size of [{0}], and be [{1}]", new object[] { text.Length, text });
			if (text.Length + 8 >= 64)
			{
				throw new SPException(string.Format(CultureInfo.InvariantCulture, "Locator That will be generated for SAS Keys will be too long. We only allow {0} characters, and we recieved one that will be {1} characters.", new object[]
				{
					64,
					text.Length + 8
				}));
			}
		}
	}
}
