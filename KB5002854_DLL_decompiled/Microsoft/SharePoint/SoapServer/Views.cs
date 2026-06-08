using System;
using System.Web.Services;

namespace Microsoft.SharePoint.SoapServer;

[WebService(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class Views : GenericService, ISoapServerViews
{
	private IViews m_ViewSchemaImpl;

	public Views()
	{
		m_ViewSchemaImpl = base.Factory.CreateViews();
	}

	[WebMethod]
	public SoapXmlElement GetView(string listName, string viewName)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_ViewSchemaImpl.GetView(listName, viewName));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetViewHtml(string listName, string viewName)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_ViewSchemaImpl.GetViewHtml(listName, viewName));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void DeleteView(string listName, string viewName)
	{
		try
		{
			m_ViewSchemaImpl.DeleteView(listName, viewName);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement AddView(string listName, string viewName, SoapXmlElement viewFields, SoapXmlElement query, SoapXmlElement rowLimit, string type, bool makeViewDefault)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_ViewSchemaImpl.AddView(listName, viewName, SoapXml.SoapXmlElement2String(viewFields), SoapXml.SoapXmlElement2String(query), SoapXml.SoapXmlElement2String(rowLimit), type, makeViewDefault));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetViewCollection(string listName)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_ViewSchemaImpl.GetViewCollection(listName));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement UpdateView(string listName, string viewName, SoapXmlElement viewProperties, SoapXmlElement query, SoapXmlElement viewFields, SoapXmlElement aggregations, SoapXmlElement formats, SoapXmlElement rowLimit)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_ViewSchemaImpl.UpdateView(listName, viewName, SoapXml.SoapXmlElement2String(viewProperties), SoapXml.SoapXmlElement2String(query), SoapXml.SoapXmlElement2String(viewFields), SoapXml.SoapXmlElement2String(aggregations), SoapXml.SoapXmlElement2String(formats), SoapXml.SoapXmlElement2String(rowLimit)));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement UpdateViewHtml(string listName, string viewName, SoapXmlElement viewProperties, SoapXmlElement toolbar, SoapXmlElement viewHeader, SoapXmlElement viewBody, SoapXmlElement viewFooter, SoapXmlElement viewEmpty, SoapXmlElement rowLimitExceeded, SoapXmlElement query, SoapXmlElement viewFields, SoapXmlElement aggregations, SoapXmlElement formats, SoapXmlElement rowLimit)
	{
		return UpdateViewHtml2(listName, viewName, viewProperties, toolbar, viewHeader, viewBody, viewFooter, viewEmpty, rowLimitExceeded, query, viewFields, aggregations, formats, rowLimit, null);
	}

	[WebMethod]
	public SoapXmlElement UpdateViewHtml2(string listName, string viewName, SoapXmlElement viewProperties, SoapXmlElement toolbar, SoapXmlElement viewHeader, SoapXmlElement viewBody, SoapXmlElement viewFooter, SoapXmlElement viewEmpty, SoapXmlElement rowLimitExceeded, SoapXmlElement query, SoapXmlElement viewFields, SoapXmlElement aggregations, SoapXmlElement formats, SoapXmlElement rowLimit, string openApplicationExtension)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_ViewSchemaImpl.UpdateViewHtml(listName, viewName, SoapXml.SoapXmlElement2String(viewProperties), SoapXml.SoapXmlElement2String(toolbar), SoapXml.SoapXmlElement2String(viewHeader), SoapXml.SoapXmlElement2String(viewBody), SoapXml.SoapXmlElement2String(viewFooter), SoapXml.SoapXmlElement2String(viewEmpty), SoapXml.SoapXmlElement2String(rowLimitExceeded), SoapXml.SoapXmlElement2String(query), SoapXml.SoapXmlElement2String(viewFields), SoapXml.SoapXmlElement2String(aggregations), SoapXml.SoapXmlElement2String(formats), SoapXml.SoapXmlElement2String(rowLimit), openApplicationExtension));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}
}
