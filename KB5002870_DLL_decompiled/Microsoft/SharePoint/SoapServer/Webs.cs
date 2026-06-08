using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.Services;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

[WebService(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class Webs : GenericService, ISoapServerWebs, IWebSoapServiceContentTypes
{
	private IWebs m_WebsImpl;

	private IContentTypes m_ContentTypesImpl;

	public Webs()
	{
		m_WebsImpl = base.Factory.CreateWebs();
		m_ContentTypesImpl = base.Factory.CreateContentTypes();
	}

	[WebMethod]
	public SoapXmlElement GetWebCollection()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_WebsImpl.GetWebCollection());
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetWeb(string webUrl)
	{
		try
		{
			return SoapXml.String2SoapXmlElement(m_WebsImpl.GetWeb(webUrl));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetListTemplates()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_WebsImpl.GetListTemplates());
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetAllSubWebCollection()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_WebsImpl.GetAllSubWebCollection());
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public string WebUrlFromPageUrl(string pageUrl)
	{
		try
		{
			return m_WebsImpl.WebUrlFromPageUrl(pageUrl);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetContentTypes()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		try
		{
			using (GrantPermission(SPContext.GetContext(HttpContext.Current).Web))
			{
				EnsureUserIsAuthenticated();
				return new SoapXmlElement(m_ContentTypesImpl.GetContentTypeTemplates());
			}
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetContentType(string contentTypeId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		try
		{
			using (GrantPermission(SPContext.GetContext(HttpContext.Current).Web))
			{
				EnsureUserIsAuthenticated();
				return new SoapXmlElement(m_ContentTypesImpl.GetContentTypeTemplate(contentTypeId));
			}
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public string CreateContentType(string displayName, string parentType, SoapXmlElement newFields, SoapXmlElement contentTypeProperties)
	{
		try
		{
			using (GrantPermission(SPContext.GetContext(HttpContext.Current).Web))
			{
				EnsureUserIsAuthenticated();
				return m_ContentTypesImpl.CreateContentTypeTemplate(displayName, parentType, SoapXml.SoapXmlElement2String(newFields), SoapXml.SoapXmlElement2String(contentTypeProperties));
			}
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement UpdateContentType(string contentTypeId, SoapXmlElement contentTypeProperties, SoapXmlElement newFields, SoapXmlElement updateFields, SoapXmlElement deleteFields)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		try
		{
			using (GrantPermission(SPContext.GetContext(HttpContext.Current).Web))
			{
				EnsureUserIsAuthenticated();
				return new SoapXmlElement(m_ContentTypesImpl.UpdateContentTypeTemplate(contentTypeId, SoapXml.SoapXmlElement2String(contentTypeProperties), SoapXml.SoapXmlElement2String(newFields), SoapXml.SoapXmlElement2String(updateFields), SoapXml.SoapXmlElement2String(deleteFields)));
			}
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement DeleteContentType(string contentTypeId)
	{
		try
		{
			using (GrantPermission(SPContext.GetContext(HttpContext.Current).Web))
			{
				EnsureUserIsAuthenticated();
				return SoapXml.String2SoapXmlElement(m_ContentTypesImpl.DeleteContentTypeTemplate(contentTypeId));
			}
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement UpdateContentTypeXmlDocument(string contentTypeId, SoapXmlElement newDocument)
	{
		try
		{
			using (GrantPermission(SPContext.GetContext(HttpContext.Current).Web))
			{
				EnsureUserIsAuthenticated();
				return SoapXml.String2SoapXmlElement(m_ContentTypesImpl.UpdateContentTypeTemplateXmlDocument(contentTypeId, ((SoapXmlObject)newDocument).OuterXml));
			}
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement RemoveContentTypeXmlDocument(string contentTypeId, string documentUri)
	{
		try
		{
			using (GrantPermission(SPContext.GetContext(HttpContext.Current).Web))
			{
				EnsureUserIsAuthenticated();
				return SoapXml.String2SoapXmlElement(m_ContentTypesImpl.RemoveContentTypeTemplateXmlDocument(contentTypeId, documentUri));
			}
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetColumns()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		try
		{
			using (GrantPermission(SPContext.GetContext(HttpContext.Current).Web))
			{
				EnsureUserIsAuthenticated();
				return new SoapXmlElement(m_ContentTypesImpl.GetColumnTemplates());
			}
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement UpdateColumns(SoapXmlElement newFields, SoapXmlElement updateFields, SoapXmlElement deleteFields)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		try
		{
			using (GrantPermission(SPContext.GetContext(HttpContext.Current).Web))
			{
				EnsureUserIsAuthenticated();
				return new SoapXmlElement(m_ContentTypesImpl.UpdateColumnTemplates(SoapXml.SoapXmlElement2String(newFields), SoapXml.SoapXmlElement2String(updateFields), SoapXml.SoapXmlElement2String(deleteFields)));
			}
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public CustomizedPageStatus GetCustomizedPageStatus(string fileUrl)
	{
		try
		{
			return m_WebsImpl.GetCustomizedPageStatus(fileUrl);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void RevertFileContentStream(string fileUrl)
	{
		try
		{
			m_WebsImpl.RevertFileContentStream(fileUrl);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void RevertAllFileContentStreams()
	{
		try
		{
			m_WebsImpl.RevertAllFileContentStreams();
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void CustomizeCss(string cssFile)
	{
		try
		{
			m_WebsImpl.CustomizeCss(cssFile);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void RevertCss(string cssFile)
	{
		try
		{
			m_WebsImpl.RevertCss(cssFile);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	internal void EnsureUserIsAuthenticated()
	{
		SPWeb web = SPContext.GetContext(HttpContext.Current).Web;
		SPUtility.EnsureAuthentication(web);
	}

	[WebMethod]
	public string GetActivatedFeatures()
	{
		try
		{
			SPWeb web = SPContext.GetContext(HttpContext.Current).Web;
			using (GrantPermission(web))
			{
				EnsureUserIsAuthenticated();
				((SPSecurableObject)web).CheckPermissions((SPBasePermissions)262144);
				StringBuilder stringBuilder = new StringBuilder();
				foreach (SPFeature item in (IEnumerable<SPFeature>)web.Features)
				{
					stringBuilder.Append(item.DefinitionId.ToString());
					stringBuilder.Append(',');
				}
				stringBuilder.Append('\t');
				foreach (SPFeature item2 in (IEnumerable<SPFeature>)web.Site.Features)
				{
					stringBuilder.Append(item2.DefinitionId.ToString());
					stringBuilder.Append(',');
				}
				return stringBuilder.ToString();
			}
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetObjectIdFromUrl(string objectUrl)
	{
		try
		{
			return SoapXml.String2SoapXmlElement(m_WebsImpl.GetObjectIdFromUrl(objectUrl));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	internal static IDisposable GrantPermission(SPWeb web)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		SPBasePermissions val = (SPBasePermissions)0;
		if (((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)256))
		{
			val = (SPBasePermissions)262144;
		}
		return (IDisposable)new GrantAdditionalPermissionsInScope(val);
	}
}
