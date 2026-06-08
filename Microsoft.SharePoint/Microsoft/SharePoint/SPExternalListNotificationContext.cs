using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020013BE RID: 5054
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPExternalListNotificationContext
	{
		// Token: 0x0600C9F7 RID: 51703 RVA: 0x0050CCF2 File Offset: 0x0050AEF2
		internal SPExternalListNotificationContext(SPList list, Guid itemId, SPExternalListSubscriberType itemType)
		{
			this.ListId = list.ID;
			this.SubscriberId = itemId;
			this.SubscriberType = itemType;
		}

		// Token: 0x0600C9F8 RID: 51704 RVA: 0x0050CD14 File Offset: 0x0050AF14
		internal SPExternalListNotificationContext(string encodedMetadata)
		{
			if (string.IsNullOrEmpty(encodedMetadata))
			{
				ULS.SendTraceTag(1454488U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "EncodedMetadata is null.");
				throw new ArgumentNullException("encodedMetadata");
			}
			this.encodedMetadata = encodedMetadata;
			Dictionary<string, string> pairs = this.GetPairs();
			if (!pairs.ContainsKey("l") || !pairs.ContainsKey("i") || !pairs.ContainsKey("t"))
			{
				ULS.SendTraceTag(1454489U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "EncodedMetadata is malformed. encodedMetadata=" + encodedMetadata);
				throw new ArgumentException(null, "encodedMetadata");
			}
			this.ListId = new Guid(pairs["l"]);
			this.SubscriberId = new Guid(pairs["i"]);
			this.SubscriberType = (SPExternalListSubscriberType)Enum.Parse(typeof(SPExternalListSubscriberType), pairs["t"]);
		}

		// Token: 0x0600C9F9 RID: 51705 RVA: 0x0050CE00 File Offset: 0x0050B000
		internal string GetEncodedMetadata()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}{3}", new object[]
			{
				"l",
				':',
				this.ListId.ToString(),
				'|'
			});
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}{3}", new object[]
			{
				"i",
				':',
				this.SubscriberId.ToString(),
				'|'
			});
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[]
			{
				"t",
				':',
				this.SubscriberType.ToString()
			});
			return stringBuilder.ToString();
		}

		// Token: 0x0600C9FA RID: 51706 RVA: 0x0050CEF8 File Offset: 0x0050B0F8
		private Dictionary<string, string> GetPairs()
		{
			string[] array = this.encodedMetadata.Split(new char[] { '|' });
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (string text in array)
			{
				string[] array3 = text.Split(new char[] { ':' });
				if (array3.Length == 2)
				{
					dictionary[array3[0]] = array3[1];
				}
			}
			return dictionary;
		}

		// Token: 0x17003D06 RID: 15622
		// (get) Token: 0x0600C9FB RID: 51707 RVA: 0x0050CF6D File Offset: 0x0050B16D
		// (set) Token: 0x0600C9FC RID: 51708 RVA: 0x0050CF75 File Offset: 0x0050B175
		internal Guid ListId { get; private set; }

		// Token: 0x17003D07 RID: 15623
		// (get) Token: 0x0600C9FD RID: 51709 RVA: 0x0050CF7E File Offset: 0x0050B17E
		// (set) Token: 0x0600C9FE RID: 51710 RVA: 0x0050CF86 File Offset: 0x0050B186
		internal Guid SubscriberId { get; private set; }

		// Token: 0x17003D08 RID: 15624
		// (get) Token: 0x0600C9FF RID: 51711 RVA: 0x0050CF8F File Offset: 0x0050B18F
		// (set) Token: 0x0600CA00 RID: 51712 RVA: 0x0050CF97 File Offset: 0x0050B197
		internal SPExternalListSubscriberType SubscriberType { get; private set; }

		// Token: 0x0400824B RID: 33355
		private const string ListIdFormat = "l";

		// Token: 0x0400824C RID: 33356
		private const string ItemIdFormat = "i";

		// Token: 0x0400824D RID: 33357
		private const string ItemTypeFormat = "t";

		// Token: 0x0400824E RID: 33358
		private const char NameValueSeparator = ':';

		// Token: 0x0400824F RID: 33359
		private const char PairSeparator = '|';

		// Token: 0x04008250 RID: 33360
		private string encodedMetadata;
	}
}
