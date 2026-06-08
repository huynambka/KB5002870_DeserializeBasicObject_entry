using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020012A5 RID: 4773
	[ClientCallableType(Name = "APIHubConnector", ServerTypeId = "{95A3C720-F6C5-4979-80AD-42EE585CE0D0}", IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	[SubsetCallableType(ForcePolymorphicForReturnTypes = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPConnector
	{
		// Token: 0x17003885 RID: 14469
		// (get) Token: 0x0600BCF6 RID: 48374 RVA: 0x004C8CCC File Offset: 0x004C6ECC
		private static SPConnector.IConnector Connector
		{
			get
			{
				return CompMgrRoot.CreateInstance("Microsoft.SharePoint.Connector.DataConnector") as SPConnector.IConnector;
			}
		}

		// Token: 0x0600BCF7 RID: 48375 RVA: 0x004C8CE0 File Offset: 0x004C6EE0
		[ClientCallable(IsBeta = true)]
		internal static SPConnectorResult DeleteListItem(string listName, string itemId)
		{
			ULS.SendTraceTag(20767700U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:DeleteListItem - Calling connector module.");
			SPConnectorResult spconnectorResult = SPConnector.Connector.DeleteListItem(SPContext.Current, listName, itemId);
			ULS.SendTraceTag(20834184U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:DeleteListItem - Returning from connector module.");
			return spconnectorResult;
		}

		// Token: 0x0600BCF8 RID: 48376 RVA: 0x004C8D30 File Offset: 0x004C6F30
		[ClientCallableMethod(IsBeta = true, OperationType = OperationType.Read)]
		internal static SPConnectorResult GetTables()
		{
			ULS.SendTraceTag(20834185U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetTables - Calling connector module.");
			SPConnectorResult tables = SPConnector.Connector.GetTables(SPContext.Current);
			ULS.SendTraceTag(20834186U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetTables - Returning from connector module.");
			return tables;
		}

		// Token: 0x0600BCF9 RID: 48377 RVA: 0x004C8D7C File Offset: 0x004C6F7C
		[ClientCallableMethod(IsBeta = true, OperationType = OperationType.Read)]
		internal static SPConnectorResult GetTableMetadata(string listName)
		{
			ULS.SendTraceTag(21008535U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetTableMetadata - Calling connector module.");
			SPConnectorResult tableMetadata = SPConnector.Connector.GetTableMetadata(SPContext.Current, listName);
			ULS.SendTraceTag(21008536U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetTableMetadata - Returning from connector module.");
			return tableMetadata;
		}

		// Token: 0x0600BCFA RID: 48378 RVA: 0x004C8DCC File Offset: 0x004C6FCC
		[ClientCallableMethod(IsBeta = true, OperationType = OperationType.Read)]
		internal static SPConnectorResult GetListItem(string listName, string itemId)
		{
			ULS.SendTraceTag(21362578U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetListItem - Calling connector module.");
			SPConnectorResult listItem = SPConnector.Connector.GetListItem(SPContext.Current, listName, itemId);
			ULS.SendTraceTag(21362579U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetListItem - Returning from connector module.");
			return listItem;
		}

		// Token: 0x0600BCFB RID: 48379 RVA: 0x004C8E1C File Offset: 0x004C701C
		[ClientCallableMethod(IsBeta = true, OperationType = OperationType.Read)]
		internal static SPConnectorResult GetListItems(string listName, string queryOptions)
		{
			ULS.SendTraceTag(21362581U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetListItems - Calling connector module.");
			SPConnectorResult listItems = SPConnector.Connector.GetListItems(SPContext.Current, listName, queryOptions);
			ULS.SendTraceTag(21362582U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetListItems - Returning from connector module.");
			return listItems;
		}

		// Token: 0x0600BCFC RID: 48380 RVA: 0x004C8E6C File Offset: 0x004C706C
		[ClientCallableMethod(IsBeta = true)]
		internal static SPConnectorResult GetNewListItems(string listName, SPResourcePath folderPath, Uri referrer, Uri callback)
		{
			ULS.SendTraceTag(21362584U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetNewListItems - Calling connector module.");
			SPConnectorResult newListItems = SPConnector.Connector.GetNewListItems(SPContext.Current, listName, folderPath, referrer, callback);
			ULS.SendTraceTag(21362585U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetNewListItems - Returning from connector module.");
			return newListItems;
		}

		// Token: 0x0600BCFD RID: 48381 RVA: 0x004C8EBC File Offset: 0x004C70BC
		[ClientCallableMethod(IsBeta = true)]
		internal static SPConnectorResult GetUpdatedListItems(string listName, SPResourcePath folderPath, Uri referrer, Uri callback)
		{
			ULS.SendTraceTag(21362587U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetUpdatedListItems - Calling connector module.");
			SPConnectorResult updatedListItems = SPConnector.Connector.GetUpdatedListItems(SPContext.Current, listName, folderPath, referrer, callback);
			ULS.SendTraceTag(21362588U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetUpdatedListItems - Returning from connector module.");
			return updatedListItems;
		}

		// Token: 0x0600BCFE RID: 48382 RVA: 0x004C8F0C File Offset: 0x004C710C
		[ClientCallableMethod(IsBeta = true)]
		internal static SPConnectorResult GetDeletedListItems(string listName, SPResourcePath folderPath, Uri referrer, Uri callback)
		{
			ULS.SendTraceTag(36706134U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetDeletedListItems - Calling connector module.");
			SPConnectorResult deletedListItems = SPConnector.Connector.GetDeletedListItems(SPContext.Current, listName, folderPath, referrer, callback);
			ULS.SendTraceTag(36706135U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetDeletedListItems - Returning from connector module.");
			return deletedListItems;
		}

		// Token: 0x0600BCFF RID: 48383 RVA: 0x004C8F5C File Offset: 0x004C715C
		[ClientCallableMethod(IsBeta = true)]
		internal static SPConnectorResult GetEntityValues(string listName, string fieldId, string queryOptions)
		{
			ULS.SendTraceTag(21362590U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetEntityValues - Calling connector module.");
			SPConnectorResult entityValues = SPConnector.Connector.GetEntityValues(SPContext.Current, listName, fieldId, queryOptions);
			ULS.SendTraceTag(21362591U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetEntityValues - Returning from connector module.");
			return entityValues;
		}

		// Token: 0x0600BD00 RID: 48384 RVA: 0x004C8FAC File Offset: 0x004C71AC
		[ClientCallableMethod(IsBeta = true)]
		internal static SPConnectorResult ResolveEntityValue(string listName, string fieldId, string queryOptions)
		{
			ULS.SendTraceTag(34928093U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:ResolveEntityValue - Calling connector module.");
			SPConnectorResult spconnectorResult = SPConnector.Connector.ResolveEntityValue(SPContext.Current, listName, fieldId, queryOptions);
			ULS.SendTraceTag(34928094U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:ResolveEntityValue - Returning from connector module.");
			return spconnectorResult;
		}

		// Token: 0x0600BD01 RID: 48385 RVA: 0x004C8FFC File Offset: 0x004C71FC
		[ClientCallableMethod(IsBeta = true)]
		internal static SPConnectorResult GetEntities(string listName, string entityType)
		{
			ULS.SendTraceTag(26067720U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetEntities - Calling connector module.");
			SPConnectorResult entities = SPConnector.Connector.GetEntities(SPContext.Current, listName, entityType);
			ULS.SendTraceTag(26067721U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetEntities - Returning from connector module.");
			return entities;
		}

		// Token: 0x0600BD02 RID: 48386 RVA: 0x004C904C File Offset: 0x004C724C
		[ClientCallableMethod(IsBeta = true)]
		internal static SPConnectorResult CreateListItem(string listName, string itemData)
		{
			ULS.SendTraceTag(21362593U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:CreateListItem - Calling connector module.");
			SPConnectorResult spconnectorResult = SPConnector.Connector.CreateListItem(SPContext.Current, listName, itemData);
			ULS.SendTraceTag(21362594U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:CreateListItem - Returning from connector module.");
			return spconnectorResult;
		}

		// Token: 0x0600BD03 RID: 48387 RVA: 0x004C909C File Offset: 0x004C729C
		[ClientCallableMethod(IsBeta = true)]
		internal static SPConnectorResult UpdateListItem(string listName, string itemId, string itemData)
		{
			ULS.SendTraceTag(21362624U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:UpdateListItem - Calling connector module.");
			SPConnectorResult spconnectorResult = SPConnector.Connector.UpdateListItem(SPContext.Current, listName, itemId, itemData);
			ULS.SendTraceTag(21362625U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:UpdateListItem - Returning from connector module.");
			return spconnectorResult;
		}

		// Token: 0x0600BD04 RID: 48388 RVA: 0x004C90EC File Offset: 0x004C72EC
		[ClientCallableMethod(IsBeta = true)]
		internal static SPConnectorResult SetApprovalStatus(string listName, string itemId, string action, string comments, string etag)
		{
			if (!SPKillSwitch.IsActivated(new Guid("B76DAD06-75CB-42E7-B649-8A3F9FBADEEA"), "07/24/2017", "Connector publish page"))
			{
				ULS.SendTraceTag(24965857U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:PublishPage - Calling connector module.");
				SPConnectorResult spconnectorResult = SPConnector.Connector.SetApprovalStatus(SPContext.Current, listName, itemId, action, comments, etag);
				ULS.SendTraceTag(24965858U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:PublishPage - Returning from connector module.");
				return spconnectorResult;
			}
			ULS.SendTraceTag(24965859U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:PublishPage - Killswitch activated.");
			throw new ResourceNotFoundException();
		}

		// Token: 0x020012A6 RID: 4774
		public interface IConnector
		{
			// Token: 0x0600BD06 RID: 48390
			SPConnectorResult DeleteListItem(SPContext context, string listName, string itemId);

			// Token: 0x0600BD07 RID: 48391
			SPConnectorResult GetTables(SPContext context);

			// Token: 0x0600BD08 RID: 48392
			SPConnectorResult GetTableMetadata(SPContext context, string listName);

			// Token: 0x0600BD09 RID: 48393
			SPConnectorResult GetListItem(SPContext context, string listName, string itemId);

			// Token: 0x0600BD0A RID: 48394
			SPConnectorResult GetListItems(SPContext context, string listName, string queryOptions);

			// Token: 0x0600BD0B RID: 48395
			SPConnectorResult GetNewListItems(SPContext context, string listName, SPResourcePath folderPath, Uri referrerUrl, Uri callbackUrl);

			// Token: 0x0600BD0C RID: 48396
			SPConnectorResult GetUpdatedListItems(SPContext context, string listName, SPResourcePath folderPath, Uri referrerUrl, Uri callbackUrl);

			// Token: 0x0600BD0D RID: 48397
			SPConnectorResult GetDeletedListItems(SPContext context, string listName, SPResourcePath folderPath, Uri referrerUrl, Uri callbackUrl);

			// Token: 0x0600BD0E RID: 48398
			SPConnectorResult GetEntityValues(SPContext context, string listName, string fieldId, string queryOptions);

			// Token: 0x0600BD0F RID: 48399
			SPConnectorResult ResolveEntityValue(SPContext context, string listName, string fieldId, string queryOptions);

			// Token: 0x0600BD10 RID: 48400
			SPConnectorResult GetEntities(SPContext context, string listName, string entityType);

			// Token: 0x0600BD11 RID: 48401
			SPConnectorResult CreateListItem(SPContext context, string listName, string itemData);

			// Token: 0x0600BD12 RID: 48402
			SPConnectorResult UpdateListItem(SPContext context, string listName, string itemId, string itemData);

			// Token: 0x0600BD13 RID: 48403
			SPConnectorResult SetApprovalStatus(SPContext context, string listName, string itemId, string action, string comments, string etag);
		}
	}
}
