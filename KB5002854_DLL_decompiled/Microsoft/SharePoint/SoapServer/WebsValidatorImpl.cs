using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal class WebsValidatorImpl : SoapArgumentsValidatorBase, IWebs
{
	private IWebs m_Impl;

	internal WebsValidatorImpl(IWebs impl)
	{
		if (impl == null)
		{
			throw new ArgumentNullException();
		}
		m_Impl = impl;
	}

	public SPChunkedStringBuffer GetWebCollection()
	{
		return m_Impl.GetWebCollection();
	}

	public string GetWeb(string webUrl)
	{
		ValidateNoneNullArgument("webUrl", webUrl);
		return m_Impl.GetWeb(webUrl);
	}

	public SPChunkedStringBuffer GetListTemplates()
	{
		return m_Impl.GetListTemplates();
	}

	public SPChunkedStringBuffer GetAllSubWebCollection()
	{
		return m_Impl.GetAllSubWebCollection();
	}

	public string WebUrlFromPageUrl(string pageUrl)
	{
		ValidateNotEmptyArgument("pageUrl", pageUrl);
		return m_Impl.WebUrlFromPageUrl(pageUrl);
	}

	public CustomizedPageStatus GetCustomizedPageStatus(string fileUrl)
	{
		ValidateNotEmptyArgument("fileUrl", fileUrl);
		return m_Impl.GetCustomizedPageStatus(fileUrl);
	}

	public void RevertFileContentStream(string fileUrl)
	{
		ValidateNotEmptyArgument("fileUrl", fileUrl);
		m_Impl.RevertFileContentStream(fileUrl);
	}

	public void RevertAllFileContentStreams()
	{
		m_Impl.RevertAllFileContentStreams();
	}

	public void CustomizeCss(string cssFile)
	{
		ValidateNotEmptyArgument("cssFile", cssFile);
		m_Impl.CustomizeCss(cssFile);
	}

	public void RevertCss(string cssFile)
	{
		ValidateNotEmptyArgument("cssFile", cssFile);
		m_Impl.RevertCss(cssFile);
	}

	public string GetObjectIdFromUrl(string objectUrl)
	{
		ValidateNotEmptyArgument("objectUrl", objectUrl);
		return m_Impl.GetObjectIdFromUrl(objectUrl);
	}
}
