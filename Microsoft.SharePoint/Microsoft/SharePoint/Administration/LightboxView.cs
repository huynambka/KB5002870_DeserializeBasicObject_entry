using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000064 RID: 100
	internal class LightboxView : SPSimpleUsageEvent
	{
		// Token: 0x060003A9 RID: 937 RVA: 0x000786C7 File Offset: 0x000768C7
		public LightboxView(string pMediaUrl, string pFileExtension)
		{
			this.MediaUrl = pMediaUrl;
			this.FileExtension = pFileExtension;
		}

		// Token: 0x060003AA RID: 938 RVA: 0x000786DD File Offset: 0x000768DD
		internal LightboxView()
		{
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060003AB RID: 939 RVA: 0x000786E8 File Offset: 0x000768E8
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "MediaUrl", this.MediaUrl },
					{ "FileExtension", this.FileExtension }
				};
			}
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0007871E File Offset: 0x0007691E
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("LightboxView", this.PropertyDictionary);
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00078730 File Offset: 0x00076930
		public static void WriteLog(string pMediaUrl, string pFileExtension)
		{
			SPSimpleUsageEventLog.WriteLog("LightboxView", new Dictionary<string, object>
			{
				{ "MediaUrl", pMediaUrl },
				{ "FileExtension", pFileExtension }
			});
		}

		// Token: 0x040001EB RID: 491
		internal string MediaUrl;

		// Token: 0x040001EC RID: 492
		internal string FileExtension;
	}
}
