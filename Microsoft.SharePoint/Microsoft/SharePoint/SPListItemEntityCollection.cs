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

namespace Microsoft.SharePoint
{
	// Token: 0x02001504 RID: 5380
	[ClientCallableType(ServerTypeId = "ff83e272-f05f-4215-93e2-2c6df20ec8c7", Name = "ListItemEntityCollection", CollectionChildItemType = typeof(SPListItem), CollectionCreateEntityMethodClientName = "Create", CollectionIndexerMethodClientName = "GetById", SampleUrl = "{apiroot}/web/lists({listid})/items")]
	internal class SPListItemEntityCollection : IEnumerable<SPListItem>, IEnumerable
	{
		// Token: 0x0600DB88 RID: 56200 RVA: 0x0056534F File Offset: 0x0056354F
		public SPListItemEntityCollection(SPList list)
			: this(list, "")
		{
		}

		// Token: 0x0600DB89 RID: 56201 RVA: 0x0056535D File Offset: 0x0056355D
		public SPListItemEntityCollection(SPList list, string rootFolder)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			this.m_list = list;
			this.m_rootFolder = rootFolder;
		}

		// Token: 0x170043B3 RID: 17331
		// (get) Token: 0x0600DB8A RID: 56202 RVA: 0x00565381 File Offset: 0x00563581
		public SPList List
		{
			get
			{
				return this.m_list;
			}
		}

		// Token: 0x0600DB8B RID: 56203 RVA: 0x00565389 File Offset: 0x00563589
		IEnumerator<SPListItem> IEnumerable<SPListItem>.GetEnumerator()
		{
			return Enumerable.Empty<SPListItem>().GetEnumerator();
		}

		// Token: 0x0600DB8C RID: 56204 RVA: 0x00565395 File Offset: 0x00563595
		IEnumerator IEnumerable.GetEnumerator()
		{
			return Enumerable.Empty<SPListItem>().GetEnumerator();
		}

		// Token: 0x0600DB8D RID: 56205 RVA: 0x005653A4 File Offset: 0x005635A4
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
		public SPListItem Create()
		{
			RESTfulCreateOperationContext restfulCreateOperationContext = RESTfulCreateOperationContext.Current;
			if (restfulCreateOperationContext == null)
			{
				throw new InvalidOperationException();
			}
			SPListItemCreationInformation splistItemCreationInformation = null;
			Guid guid = new Guid("089FAD9A-B9A7-4764-9355-5187ABF99BAE");
			if (!SPKillSwitch.IsActivated(guid, "3/24/2016", "Allow item creation in folder via RootFolder query param"))
			{
				splistItemCreationInformation = new SPListItemCreationInformation();
				splistItemCreationInformation.FolderUrl = this.m_rootFolder;
			}
			SPListItem splistItem = this.m_list.AddItem(splistItemCreationInformation);
			splistItem.SetFieldValuesFromRequestValues(this.m_list, restfulCreateOperationContext.RequestValues, true, restfulCreateOperationContext.EnforceDataValidation);
			ClientValue clientValue = null;
			ClientValue clientValue2 = null;
			int num = -1;
			int num2 = -1;
			bool flag = false;
			if (restfulCreateOperationContext.RequestValues.TryGetValue("ID", out clientValue) | restfulCreateOperationContext.RequestValues.TryGetValue("Id", out clientValue2))
			{
				if (clientValue != null)
				{
					num = (int)clientValue.ConvertTo(typeof(int));
				}
				if (clientValue2 != null)
				{
					num2 = (int)clientValue2.ConvertTo(typeof(int));
				}
				if (clientValue != null && clientValue2 != null && num != num2)
				{
					throw new SPException
					{
						ErrorCode = -2130575155
					};
				}
				if (num == -1)
				{
					num = num2;
				}
				if (num > 0)
				{
					splistItem.SetValue("ID", num, false);
					flag = true;
				}
			}
			try
			{
				splistItem.Update();
			}
			catch (SPException ex)
			{
				if (ex.ErrorCode == -2146232060 && flag)
				{
					try
					{
						splistItem = this.m_list.GetItemById_Client(num, true);
						ULS.SendTraceTag(2495361U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "Request has an ID which conflicts with an existing item's ID.");
						ClientServiceException ex2 = new ClientServiceException(SPResource.GetString("DuplicateListItemId", new object[] { num }));
						ex2.ErrorInformation = new ErrorInformation();
						ex2.ErrorInformation.ErrorCode = -2130575257;
						ex2.ErrorInformation.HttpStatusCode = new HttpStatusCode?(HttpStatusCode.BadRequest);
						throw new SPException(SPResource.GetString("DuplicateListItemId", new object[] { num }), ex2);
					}
					catch (ArgumentException)
					{
						ULS.SendTraceTag(2495362U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Medium, "Sql exception occured. Exception was not due to duplicated item ID.");
					}
				}
				throw;
			}
			return splistItem;
		}

		// Token: 0x0600DB8E RID: 56206 RVA: 0x005655D4 File Offset: 0x005637D4
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read)]
		internal SPListItem GetById(int itemId)
		{
			RESTfulQuery query = RESTfulOperationContext.Current.Query;
			if (query == null)
			{
				return this.m_list.GetItemById_Client(itemId);
			}
			SPListItemEntityCollectionQuery splistItemEntityCollectionQuery = new SPListItemEntityCollectionQuery(this.m_list, query, new int?(itemId));
			if (splistItemEntityCollectionQuery.Items.Count > 0)
			{
				return splistItemEntityCollectionQuery.Items[0];
			}
			string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "ItemGone", new object[0]);
			throw new ArgumentException(@string, new ResourceNotFoundException(@string)
			{
				ErrorInformation = 
				{
					ErrorCode = -2130575338
				}
			});
		}

		// Token: 0x0600DB8F RID: 56207 RVA: 0x00565660 File Offset: 0x00563860
		internal bool TryWriteAsOData(ServerStub serverStub, ODataWriter writer, RESTfulQuery query, ProxyContext proxyContext)
		{
			SPListItemEntityCollectionQuery splistItemEntityCollectionQuery = new SPListItemEntityCollectionQuery(this.m_list, query, null);
			ODataFeed odataFeed = new ODataFeed();
			odataFeed.Id = Utility.GetUniqueODataId();
			if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
			{
				JsonLightUtility.LightupJsonLightWriter(query, odataFeed, proxyContext, this.List.ListItemEntityTypeFullName, SPListItemEntityMetadata.GetEntitySetFullNameFromListItemEntityTypeName(SPListItemEntityMetadata.GetListItemEntityTypeName(this.List)));
			}
			if (splistItemEntityCollectionQuery.Items.ListItemCollectionPosition != null && !string.IsNullOrEmpty(splistItemEntityCollectionQuery.Items.ListItemCollectionPosition.PagingInfo))
			{
				NameValueCollection nameValueCollection = new NameValueCollection();
				nameValueCollection["$skiptoken"] = splistItemEntityCollectionQuery.Items.ListItemCollectionPosition.PagingInfo;
				Uri currentRestUri = Utility.GetCurrentRestUri(proxyContext, nameValueCollection);
				odataFeed.NextPageLink = currentRestUri;
			}
			writer.WriteStart(odataFeed);
			RESTfulQuery restfulQuery = new RESTfulQuery();
			restfulQuery.Expand = query.Expand;
			restfulQuery.Select = query.Select;
			foreach (object obj in splistItemEntityCollectionQuery.Items)
			{
				SPListItem splistItem = (SPListItem)obj;
				ServerStub serverStub2 = ProxyMap.GetServerStub(splistItem.GetType(), proxyContext.ServiceHost);
				if (serverStub2 != null)
				{
					serverStub2.Write(splistItem, null, writer, restfulQuery, proxyContext);
				}
			}
			writer.WriteEnd();
			return true;
		}

		// Token: 0x0600DB90 RID: 56208 RVA: 0x005657C0 File Offset: 0x005639C0
		internal bool TryWriteAsOData(ServerStub serverStub, RESTfulODataWriter writer, RESTfulQuery query, ProxyContext proxyContext)
		{
			SPListItemEntityCollectionQuery splistItemEntityCollectionQuery = new SPListItemEntityCollectionQuery(this.m_list, query, null);
			RESTfulODataFeed restfulODataFeed = new RESTfulODataFeed();
			restfulODataFeed.Id = new Uri(Utility.GetUniqueODataId(), UriKind.Relative);
			if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
			{
				Utility.LightupJsonLightWriter(proxyContext, restfulODataFeed, null, this.List.ListItemEntityTypeFullName, SPListItemEntityMetadata.GetEntitySetFullNameFromListItemEntityTypeName(SPListItemEntityMetadata.GetListItemEntityTypeName(this.List)));
			}
			if (splistItemEntityCollectionQuery.Items.ListItemCollectionPosition != null && !string.IsNullOrEmpty(splistItemEntityCollectionQuery.Items.ListItemCollectionPosition.PagingInfo))
			{
				NameValueCollection nameValueCollection = new NameValueCollection();
				nameValueCollection["$skiptoken"] = splistItemEntityCollectionQuery.Items.ListItemCollectionPosition.PagingInfo;
				Uri currentRestUri = Utility.GetCurrentRestUri(proxyContext, nameValueCollection);
				restfulODataFeed.NextPageLink = currentRestUri;
			}
			writer.WriteStart(restfulODataFeed);
			RESTfulQuery restfulQuery = new RESTfulQuery();
			restfulQuery.Expand = query.Expand;
			restfulQuery.Select = query.Select;
			foreach (object obj in splistItemEntityCollectionQuery.Items)
			{
				SPListItem splistItem = (SPListItem)obj;
				ServerStub serverStub2 = ProxyMap.GetServerStub(splistItem.GetType(), proxyContext.ServiceHost);
				if (serverStub2 != null)
				{
					splistItem.TryWriteAsOData(serverStub2, null, writer, restfulQuery, proxyContext);
				}
			}
			writer.WriteEnd();
			return true;
		}

		// Token: 0x04008AA9 RID: 35497
		private SPList m_list;

		// Token: 0x04008AAA RID: 35498
		private string m_rootFolder;
	}
}
