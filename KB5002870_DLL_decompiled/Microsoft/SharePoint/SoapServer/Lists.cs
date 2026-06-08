using System;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

[WebService(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class Lists : GenericService, ISoapServiceLists, ISoapServiceListData, ISoapServiceListSchema, IListSoapServiceContentTypes
{
	private IListSchema m_ListSchemaImpl;

	private IListData m_ListDataImpl;

	private IContentTypes m_ContentTypeImpl;

	internal UrlMetadata m_UrlMetadata;

	public UrlMetadata UrlMetadata
	{
		get
		{
			return m_UrlMetadata;
		}
		set
		{
			m_UrlMetadata = value;
		}
	}

	public Lists()
	{
		m_ListSchemaImpl = base.Factory.CreateListSchema();
		m_ListDataImpl = base.Factory.CreateListData();
		m_ContentTypeImpl = base.Factory.CreateContentTypes();
	}

	[WebMethod]
	public SoapXmlElement GetList(string listName)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		try
		{
			SPODBSettings.Current.CheckCurrentClientVersion();
			return new SoapXmlElement(m_ListSchemaImpl.GetList(listName));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetListAndView(string listName, string viewName)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_ListSchemaImpl.GetListAndView(listName, viewName));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void DeleteList(string listName)
	{
		try
		{
			m_ListSchemaImpl.DeleteList(listName);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement AddList(string listName, string description, int templateID)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_ListSchemaImpl.AddList(listName, description, templateID));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement AddListFromFeature(string listName, string description, Guid featureID, int templateID)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_ListSchemaImpl.AddListFromFeature(listName, description, featureID, templateID));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement UpdateList(string listName, SoapXmlElement listProperties, SoapXmlElement newFields, SoapXmlElement updateFields, SoapXmlElement deleteFields, string listVersion)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_ListSchemaImpl.UpdateList(listName, SoapXml.SoapXmlElement2String(listProperties), SoapXml.SoapXmlElement2String(newFields), SoapXml.SoapXmlElement2String(updateFields), SoapXml.SoapXmlElement2String(deleteFields), listVersion));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetListCollection()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_ListSchemaImpl.GetListCollection());
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetListItems(string listName, string viewName, SoapXmlElement query, SoapXmlElement viewFields, string rowLimit, SoapXmlElement queryOptions, string webID)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_ListDataImpl.GetListItems(listName, viewName, SoapXml.SoapXmlElement2String(query), SoapXml.SoapXmlElement2String(viewFields), rowLimit, SoapXml.SoapXmlElement2String(queryOptions), webID));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetListItemChanges(string listName, SoapXmlElement viewFields, string since, SoapXmlElement contains)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_ListDataImpl.GetListItemChanges(listName, SoapXml.SoapXmlElement2String(viewFields), since, SoapXml.SoapXmlElement2String(contains)));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetListItemChangesWithKnowledge(string listName, string viewName, SoapXmlElement query, SoapXmlElement viewFields, string rowLimit, SoapXmlElement queryOptions, string syncScope, SoapXmlElement knowledge, SoapXmlElement contains)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		try
		{
			SPODBSettings.Current.CheckCurrentClientVersion();
			return new SoapXmlElement(m_ListDataImpl.GetListItemChangesWithKnowledge(listName, viewName, SoapXml.SoapXmlElement2String(query), SoapXml.SoapXmlElement2String(viewFields), rowLimit, SoapXml.SoapXmlElement2String(queryOptions), syncScope, (knowledge == null) ? null : ((SoapXmlObject)knowledge).OuterXml, SoapXml.SoapXmlElement2String(contains)));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetListItemChangesSinceToken(string listName, string viewName, SoapXmlElement query, SoapXmlElement viewFields, string rowLimit, SoapXmlElement queryOptions, string changeToken, SoapXmlElement contains)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_ListDataImpl.GetListItemChangesSinceToken(listName, viewName, SoapXml.SoapXmlElement2String(query), SoapXml.SoapXmlElement2String(viewFields), rowLimit, SoapXml.SoapXmlElement2String(queryOptions), changeToken, SoapXml.SoapXmlElement2String(contains)));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement UpdateListItems(string listName, SoapXmlElement updates)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_ListDataImpl.UpdateListItems(listName, SoapXml.SoapXmlElement2String(updates)));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement UpdateListItemsWithKnowledge(string listName, SoapXmlElement updates, string syncScope, SoapXmlElement knowledge)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		try
		{
			SPODBSettings.Current.CheckCurrentClientVersion();
			return new SoapXmlElement(m_ListDataImpl.UpdateListItemsWithKnowledge(listName, SoapXml.SoapXmlElement2String(updates), syncScope, (knowledge == null) ? null : ((SoapXmlObject)knowledge).OuterXml));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement AddDiscussionBoardItem(string listName, byte[] message)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_ListDataImpl.AddDiscussionBoardItem(listName, message));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement AddWikiPage(string strListName, string listRelPageUrl, string wikiContent)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_ListDataImpl.AddWikiPage(strListName, listRelPageUrl, wikiContent));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetVersionCollection(string strlistID, string strlistItemID, string strFieldName)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_ListDataImpl.GetVersionCollection(strlistID, strlistItemID, strFieldName));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public string AddAttachment(string listName, string listItemID, string fileName, byte[] attachment)
	{
		try
		{
			return m_ListDataImpl.AddAttachment(listName, listItemID, fileName, attachment);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetAttachmentCollection(string listName, string listItemID)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_ListDataImpl.GetAttachmentCollection(listName, listItemID));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void DeleteAttachment(string listName, string listItemID, string url)
	{
		try
		{
			m_ListDataImpl.DeleteAttachment(listName, listItemID, url);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[SoapHeader("UrlMetadata", Direction = SoapHeaderDirection.In)]
	[WebMethod]
	public bool CheckOutFile(string pageUrl, string checkoutToLocal, string lastmodified)
	{
		try
		{
			return m_ListDataImpl.CheckOutFile(pageUrl, checkoutToLocal, lastmodified, UrlMetadata);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[SoapHeader("UrlMetadata", Direction = SoapHeaderDirection.In)]
	[WebMethod]
	public bool UndoCheckOut(string pageUrl)
	{
		try
		{
			return m_ListDataImpl.UndoCheckOut(pageUrl, UrlMetadata);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[SoapHeader("UrlMetadata", Direction = SoapHeaderDirection.In)]
	[WebMethod]
	public bool CheckInFile(string pageUrl, string comment, string CheckinType)
	{
		try
		{
			return m_ListDataImpl.CheckInFile(pageUrl, comment, CheckinType, UrlMetadata);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetListContentTypes(string listName, string contentTypeId)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_ContentTypeImpl.GetListContentTypes(listName, contentTypeId));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetListContentTypesAndProperties(string listName, string contentTypeId, string propertyPrefix, bool includeWebProperties)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_ContentTypeImpl.GetListContentTypesAndProps(listName, contentTypeId, m_ListDataImpl, propertyPrefix, includeWebProperties));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetListContentType(string listName, string contentTypeId)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_ContentTypeImpl.GetListContentType(listName, contentTypeId));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public string CreateContentType(string listName, string displayName, string parentType, SoapXmlElement fields, SoapXmlElement contentTypeProperties, string addToView)
	{
		try
		{
			EnsureUserIsAuthenticated();
			return m_ContentTypeImpl.CreateContentType(listName, displayName, parentType, SoapXml.SoapXmlElement2String(fields), SoapXml.SoapXmlElement2String(contentTypeProperties), addToView);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement UpdateContentType(string listName, string contentTypeId, SoapXmlElement contentTypeProperties, SoapXmlElement newFields, SoapXmlElement updateFields, SoapXmlElement deleteFields, string addToView)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		try
		{
			EnsureUserIsAuthenticated();
			return new SoapXmlElement(m_ContentTypeImpl.UpdateContentType(listName, contentTypeId, SoapXml.SoapXmlElement2String(contentTypeProperties), SoapXml.SoapXmlElement2String(newFields), SoapXml.SoapXmlElement2String(updateFields), SoapXml.SoapXmlElement2String(deleteFields), addToView));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement DeleteContentType(string listName, string contentTypeId)
	{
		try
		{
			EnsureUserIsAuthenticated();
			return SoapXml.String2SoapXmlElement(m_ContentTypeImpl.DeleteContentType(listName, contentTypeId));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement UpdateContentTypeXmlDocument(string listName, string contentTypeId, SoapXmlElement newDocument)
	{
		try
		{
			EnsureUserIsAuthenticated();
			return SoapXml.String2SoapXmlElement(m_ContentTypeImpl.UpdateContentTypeXmlDocument(listName, contentTypeId, ((SoapXmlObject)newDocument).OuterXml));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public string UpdateContentTypesXmlDocument(string listName, SoapXmlElement newDocument)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			EnsureUserIsAuthenticated();
			XmlDocument xmlDoc = newDocument.GetXmlDoc();
			XmlNodeList childNodes = xmlDoc.DocumentElement.ChildNodes;
			string result = null;
			if (childNodes != null && childNodes.Count > 1000)
			{
				throw new SPException(SPResource.GetString("ClientRequestExceedMaxResources", new object[0]));
			}
			foreach (XmlNode item in childNodes)
			{
				XmlElement xmlElement = (XmlElement)item;
				if (xmlElement != null)
				{
					XmlAttribute xmlAttribute = xmlElement.Attributes["ID"];
					if (xmlAttribute != null && xmlAttribute.Value != null)
					{
						result = m_ContentTypeImpl.UpdateContentTypeXmlDocument(listName, xmlAttribute.Value, item.InnerXml);
					}
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement DeleteContentTypeXmlDocument(string listName, string contentTypeId, string documentUri)
	{
		try
		{
			EnsureUserIsAuthenticated();
			return SoapXml.String2SoapXmlElement(m_ContentTypeImpl.DeleteContentTypeXmlDocument(listName, contentTypeId, documentUri));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement ApplyContentTypeToList(string webUrl, string contentTypeId, string listName)
	{
		try
		{
			using (Webs.GrantPermission(SPContext.GetContext(HttpContext.Current).Web))
			{
				EnsureUserIsAuthenticated();
				return SoapXml.String2SoapXmlElement(m_ContentTypeImpl.ApplyContentTypeTemplateToList(webUrl, contentTypeId, listName));
			}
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
}
