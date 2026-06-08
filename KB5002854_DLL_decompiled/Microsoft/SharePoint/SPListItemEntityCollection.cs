using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Net;
using Microsoft.Data.OData;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Rest;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "ff83e272-f05f-4215-93e2-2c6df20ec8c7", Name = "ListItemEntityCollection", CollectionChildItemType = typeof(SPListItem), CollectionCreateEntityMethodClientName = "Create", CollectionIndexerMethodClientName = "GetById", SampleUrl = "{apiroot}/web/lists({listid})/items")]
internal class SPListItemEntityCollection : IEnumerable<SPListItem>, IEnumerable
{
	private SPList m_list;

	private string m_rootFolder;

	public SPList List => m_list;

	public SPListItemEntityCollection(SPList list)
		: this(list, "")
	{
	}

	public SPListItemEntityCollection(SPList list, string rootFolder)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		m_list = list;
		m_rootFolder = rootFolder;
	}

	IEnumerator<SPListItem> IEnumerable<SPListItem>.GetEnumerator()
	{
		return Enumerable.Empty<SPListItem>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return Enumerable.Empty<SPListItem>().GetEnumerator();
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	public SPListItem Create()
	{
		RESTfulCreateOperationContext current = RESTfulCreateOperationContext.Current;
		if (current == null)
		{
			throw new InvalidOperationException();
		}
		SPListItemCreationInformation sPListItemCreationInformation = null;
		Guid id = new Guid("089FAD9A-B9A7-4764-9355-5187ABF99BAE");
		if (!SPKillSwitch.IsActivated(id, "3/24/2016", "Allow item creation in folder via RootFolder query param"))
		{
			sPListItemCreationInformation = new SPListItemCreationInformation();
			sPListItemCreationInformation.FolderUrl = m_rootFolder;
		}
		SPListItem sPListItem = m_list.AddItem(sPListItemCreationInformation);
		sPListItem.SetFieldValuesFromRequestValues(m_list, current.RequestValues, bCreate: true, current.EnforceDataValidation);
		ClientValue value = null;
		ClientValue value2 = null;
		int num = -1;
		int num2 = -1;
		bool flag = false;
		if (current.RequestValues.TryGetValue("ID", out value) | current.RequestValues.TryGetValue("Id", out value2))
		{
			if (value != null)
			{
				num = (int)value.ConvertTo(typeof(int));
			}
			if (value2 != null)
			{
				num2 = (int)value2.ConvertTo(typeof(int));
			}
			if (value != null && value2 != null && num != num2)
			{
				SPException ex = new SPException();
				ex.ErrorCode = -2130575155;
				throw ex;
			}
			if (num == -1)
			{
				num = num2;
			}
			if (num > 0)
			{
				sPListItem.SetValue("ID", num, protectFields: false);
				flag = true;
			}
		}
		try
		{
			sPListItem.Update();
			return sPListItem;
		}
		catch (SPException ex2)
		{
			if (ex2.ErrorCode == -2146232060 && flag)
			{
				try
				{
					sPListItem = m_list.GetItemById_Client(num, bDatesInUtc: true);
					ULS.SendTraceTag(2495361u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "Request has an ID which conflicts with an existing item's ID.");
					ClientServiceException ex3 = new ClientServiceException(SPResource.GetString("DuplicateListItemId", num));
					ex3.ErrorInformation = new ErrorInformation();
					ex3.ErrorInformation.ErrorCode = -2130575257;
					ex3.ErrorInformation.HttpStatusCode = HttpStatusCode.BadRequest;
					throw new SPException(SPResource.GetString("DuplicateListItemId", num), ex3);
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(2495362u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Medium, "Sql exception occured. Exception was not due to duplicated item ID.");
				}
			}
			throw;
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read)]
	internal SPListItem GetById(int itemId)
	{
		RESTfulQuery query = RESTfulOperationContext.Current.Query;
		if (query == null)
		{
			return m_list.GetItemById_Client(itemId);
		}
		SPListItemEntityCollectionQuery sPListItemEntityCollectionQuery = new SPListItemEntityCollectionQuery(m_list, query, itemId);
		if (sPListItemEntityCollectionQuery.Items.Count > 0)
		{
			return sPListItemEntityCollectionQuery.Items[0];
		}
		string message = SPResource.GetString(CultureInfo.CurrentUICulture, "ItemGone");
		ResourceNotFoundException ex = new ResourceNotFoundException(message);
		ex.ErrorInformation.ErrorCode = -2130575338;
		throw new ArgumentException(message, ex);
	}

	internal bool TryWriteAsOData(ServerStub serverStub, ODataWriter writer, RESTfulQuery query, ProxyContext proxyContext)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		SPListItemEntityCollectionQuery sPListItemEntityCollectionQuery = new SPListItemEntityCollectionQuery(m_list, query, null);
		ODataFeed val = new ODataFeed();
		val.Id = Utility.GetUniqueODataId();
		if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
		{
			JsonLightUtility.LightupJsonLightWriter(query, val, proxyContext, List.ListItemEntityTypeFullName, SPListItemEntityMetadata.GetEntitySetFullNameFromListItemEntityTypeName(SPListItemEntityMetadata.GetListItemEntityTypeName(List)));
		}
		if (sPListItemEntityCollectionQuery.Items.ListItemCollectionPosition != null && !string.IsNullOrEmpty(sPListItemEntityCollectionQuery.Items.ListItemCollectionPosition.PagingInfo))
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			nameValueCollection["$skiptoken"] = sPListItemEntityCollectionQuery.Items.ListItemCollectionPosition.PagingInfo;
			Uri currentRestUri = Utility.GetCurrentRestUri(proxyContext, nameValueCollection);
			val.NextPageLink = currentRestUri;
		}
		writer.WriteStart(val);
		RESTfulQuery rESTfulQuery = new RESTfulQuery();
		rESTfulQuery.Expand = query.Expand;
		rESTfulQuery.Select = query.Select;
		foreach (SPListItem item in sPListItemEntityCollectionQuery.Items)
		{
			ProxyMap.GetServerStub(item.GetType(), proxyContext.ServiceHost)?.Write(item, null, writer, rESTfulQuery, proxyContext);
		}
		writer.WriteEnd();
		return true;
	}

	internal bool TryWriteAsOData(ServerStub serverStub, RESTfulODataWriter writer, RESTfulQuery query, ProxyContext proxyContext)
	{
		SPListItemEntityCollectionQuery sPListItemEntityCollectionQuery = new SPListItemEntityCollectionQuery(m_list, query, null);
		RESTfulODataFeed rESTfulODataFeed = new RESTfulODataFeed();
		rESTfulODataFeed.Id = new Uri(Utility.GetUniqueODataId(), UriKind.Relative);
		if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
		{
			Utility.LightupJsonLightWriter(proxyContext, rESTfulODataFeed, null, List.ListItemEntityTypeFullName, SPListItemEntityMetadata.GetEntitySetFullNameFromListItemEntityTypeName(SPListItemEntityMetadata.GetListItemEntityTypeName(List)));
		}
		if (sPListItemEntityCollectionQuery.Items.ListItemCollectionPosition != null && !string.IsNullOrEmpty(sPListItemEntityCollectionQuery.Items.ListItemCollectionPosition.PagingInfo))
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			nameValueCollection["$skiptoken"] = sPListItemEntityCollectionQuery.Items.ListItemCollectionPosition.PagingInfo;
			Uri currentRestUri = Utility.GetCurrentRestUri(proxyContext, nameValueCollection);
			rESTfulODataFeed.NextPageLink = currentRestUri;
		}
		writer.WriteStart(rESTfulODataFeed);
		RESTfulQuery rESTfulQuery = new RESTfulQuery();
		rESTfulQuery.Expand = query.Expand;
		rESTfulQuery.Select = query.Select;
		foreach (SPListItem item in sPListItemEntityCollectionQuery.Items)
		{
			ServerStub serverStub2 = ProxyMap.GetServerStub(item.GetType(), proxyContext.ServiceHost);
			if (serverStub2 != null)
			{
				item.TryWriteAsOData(serverStub2, null, writer, rESTfulQuery, proxyContext);
			}
		}
		writer.WriteEnd();
		return true;
	}
}
