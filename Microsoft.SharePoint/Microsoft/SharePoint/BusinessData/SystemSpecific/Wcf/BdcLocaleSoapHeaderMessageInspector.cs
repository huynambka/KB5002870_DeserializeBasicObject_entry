using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Dispatcher;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf
{
	// Token: 0x020037A8 RID: 14248
	internal class BdcLocaleSoapHeaderMessageInspector : IClientMessageInspector
	{
		// Token: 0x06020FE3 RID: 135139 RVA: 0x00B6F354 File Offset: 0x00B6D554
		public BdcLocaleSoapHeaderMessageInspector(string xmlBlob, string localeKeyword, string localeFormat)
		{
			if (string.IsNullOrEmpty(xmlBlob))
			{
				throw new ArgumentNullException("xmlBlob");
			}
			if (string.IsNullOrEmpty(localeKeyword))
			{
				throw new ArgumentNullException("localeKeyword");
			}
			if (string.IsNullOrEmpty(localeFormat))
			{
				throw new ArgumentNullException("localeFormat");
			}
			this.xmlBlob = xmlBlob;
			this.localeKeyword = localeKeyword;
			this.localeFormat = localeFormat;
		}

		// Token: 0x06020FE4 RID: 135140 RVA: 0x00B6F3B5 File Offset: 0x00B6D5B5
		public void AfterReceiveReply(ref Message reply, object correlationState)
		{
		}

		// Token: 0x06020FE5 RID: 135141 RVA: 0x00B6F3B8 File Offset: 0x00B6D5B8
		public object BeforeSendRequest(ref Message request, IClientChannel channel)
		{
			ULS.SendTraceTag(1664449072U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Adding locale soap message header to request");
			BdcLocaleSoapHeader bdcLocaleSoapHeader = new BdcLocaleSoapHeader(this.xmlBlob, this.localeKeyword);
			UserCultureFilter.CultureFormat cultureFormat = (UserCultureFilter.CultureFormat)Enum.Parse(typeof(UserCultureFilter.CultureFormat), this.localeFormat.ToString());
			bdcLocaleSoapHeader.Locale = UserCultureFilter.GetLocale(cultureFormat).ToString();
			request.Headers.Add(bdcLocaleSoapHeader);
			return null;
		}

		// Token: 0x0401ABFD RID: 109565
		private string xmlBlob;

		// Token: 0x0401ABFE RID: 109566
		private string localeKeyword;

		// Token: 0x0401ABFF RID: 109567
		private string localeFormat;
	}
}
