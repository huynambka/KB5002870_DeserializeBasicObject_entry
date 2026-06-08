using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Dispatcher;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;

internal class BdcLocaleSoapHeaderMessageInspector : IClientMessageInspector
{
	private string xmlBlob;

	private string localeKeyword;

	private string localeFormat;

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

	public void AfterReceiveReply(ref Message reply, object correlationState)
	{
	}

	public object BeforeSendRequest(ref Message request, IClientChannel channel)
	{
		ULS.SendTraceTag(1664449072u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Adding locale soap message header to request");
		BdcLocaleSoapHeader bdcLocaleSoapHeader = new BdcLocaleSoapHeader(xmlBlob, localeKeyword);
		UserCultureFilter.CultureFormat format = (UserCultureFilter.CultureFormat)Enum.Parse(typeof(UserCultureFilter.CultureFormat), localeFormat.ToString());
		bdcLocaleSoapHeader.Locale = UserCultureFilter.GetLocale(format).ToString();
		request.Headers.Add(bdcLocaleSoapHeader);
		return null;
	}
}
