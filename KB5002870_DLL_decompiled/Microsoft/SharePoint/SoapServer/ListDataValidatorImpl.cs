using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal class ListDataValidatorImpl : SoapArgumentsValidatorBase, IListData
{
	private IListData m_Impl;

	internal ListDataValidatorImpl(IListData impl)
	{
		if (impl == null)
		{
			throw new ArgumentNullException();
		}
		m_Impl = impl;
	}

	public SPChunkedStringBuffer UpdateListItems(string strListName, string strXmlData)
	{
		return m_Impl.UpdateListItems(strListName, strXmlData);
	}

	public SPChunkedStringBuffer UpdateListItemsWithKnowledge(string strListName, string strXmlData, string strSyncScope, string knowledge)
	{
		return m_Impl.UpdateListItemsWithKnowledge(strListName, strXmlData, strSyncScope, knowledge);
	}

	public SPChunkedStringBuffer AddDiscussionBoardItem(string strListName, byte[] message)
	{
		return m_Impl.AddDiscussionBoardItem(strListName, message);
	}

	public SPChunkedStringBuffer AddWikiPage(string strListName, string listRelPageUrl, string wikiContent)
	{
		return m_Impl.AddWikiPage(strListName, listRelPageUrl, wikiContent);
	}

	public SPChunkedStringBuffer GetListItems(string strListName, string strViewName, string strQuery, string strViewFields, string strRowLimit, string strQueryOptions, string strWebID)
	{
		ValidateArgumentForGetListItems(strListName, strViewName, strQuery, strViewFields, strRowLimit, strQueryOptions, strWebID);
		return m_Impl.GetListItems(strListName, strViewName, strQuery, strViewFields, strRowLimit, strQueryOptions, strWebID);
	}

	public SPChunkedStringBuffer GetListItemChanges(string strListName, string strViewFields, string strSince, string strContains)
	{
		return m_Impl.GetListItemChanges(strListName, strViewFields, strSince, strContains);
	}

	public SPChunkedStringBuffer GetListItemChangesWithKnowledge(string strListName, string strViewName, string strQuery, string strViewFields, string strRowLimit, string strQueryOptions, string strSyncScope, string knowledge, string strContains)
	{
		return m_Impl.GetListItemChangesWithKnowledge(strListName, strViewName, strQuery, strViewFields, strRowLimit, strQueryOptions, strSyncScope, knowledge, strContains);
	}

	public SPChunkedStringBuffer GetListItemChangesSinceToken(string strListName, string strViewName, string strQuery, string strViewFields, string strRowLimit, string strQueryOptions, string strChangeToken, string strContains)
	{
		return m_Impl.GetListItemChangesSinceToken(strListName, strViewName, strQuery, strViewFields, strRowLimit, strQueryOptions, strChangeToken, strContains);
	}

	public SPChunkedStringBuffer GetVersionCollection(string strListID, string strListItemID, string strFieldName)
	{
		ValidateNotEmptyArgument("listItemID", strListItemID);
		return m_Impl.GetVersionCollection(strListID, strListItemID, strFieldName);
	}

	public string AddAttachment(string ListName, string ListItemID, string FileName, byte[] Attachment)
	{
		ValidateNotEmptyArgument("listItemID", ListItemID);
		return m_Impl.AddAttachment(ListName, ListItemID, FileName, Attachment);
	}

	public SPChunkedStringBuffer GetAttachmentCollection(string ListName, string ListItemID)
	{
		ValidateNotEmptyArgument("listItemID", ListItemID);
		return m_Impl.GetAttachmentCollection(ListName, ListItemID);
	}

	public void DeleteAttachment(string ListName, string ListItemID, string Url)
	{
		ValidateNotEmptyArgument("listItemID", ListItemID);
		m_Impl.DeleteAttachment(ListName, ListItemID, Url);
	}

	public bool CheckOutFile(string pageUrl, string checkoutToLocal, string lastmodified, UrlMetadata urlMetadata)
	{
		ValidateNotEmptyArgument("pageUrl", pageUrl);
		return m_Impl.CheckOutFile(pageUrl, checkoutToLocal, lastmodified, urlMetadata);
	}

	public bool UndoCheckOut(string pageUrl, UrlMetadata urlMetadata)
	{
		ValidateNotEmptyArgument("pageUrl", pageUrl);
		return m_Impl.UndoCheckOut(pageUrl, urlMetadata);
	}

	public bool CheckInFile(string pageUrl, string comment, string CheckinType, UrlMetadata urlMetadata)
	{
		ValidateNotEmptyArgument("pageUrl", pageUrl);
		return m_Impl.CheckInFile(pageUrl, comment, CheckinType, urlMetadata);
	}

	internal void ValidateArgumentForGetListItems(string strListName, string strViewName, string strQuery, string strViewFields, string strRowLimit, string strQueryOptions, string strWebID)
	{
		if (XmlUtil.AssertNotEmpty(strViewName))
		{
			ValidateViewNameAsGUID(strViewName);
		}
		if (XmlUtil.AssertNotEmpty(strQuery))
		{
			ValidateXmlTagName(strQuery, "Query", "query");
		}
		if (XmlUtil.AssertNotEmpty(strViewFields))
		{
			ValidateXmlTagName(strViewFields, "ViewFields", "viewFields");
		}
		if (XmlUtil.AssertNotEmpty(strRowLimit))
		{
			ValidateParameterAsUInt32(strRowLimit, "rowLimit");
		}
		if (XmlUtil.AssertNotEmpty(strQueryOptions))
		{
			ValidateXmlTagName(strQueryOptions, "QueryOptions", "queryOptions");
		}
		if (XmlUtil.AssertNotEmpty(strWebID))
		{
			ValidateParameterAsGUID(strWebID, "webID");
		}
	}

	public SPChunkedStringBuffer GetListWebPropertiesWithPrefix(string listName, string propertyPrefix, bool includeWebProperties)
	{
		return m_Impl.GetListWebPropertiesWithPrefix(listName, propertyPrefix, includeWebProperties);
	}

	public SPChunkedStringBuffer GetListWebPropertiesWithPrefix(SPList list, string propertyPrefix, bool includeWebProperties)
	{
		return m_Impl.GetListWebPropertiesWithPrefix(list, propertyPrefix, includeWebProperties);
	}
}
