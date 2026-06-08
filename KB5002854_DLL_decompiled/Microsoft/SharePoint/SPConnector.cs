using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "APIHubConnector", ServerTypeId = "{95A3C720-F6C5-4979-80AD-42EE585CE0D0}", IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType(ForcePolymorphicForReturnTypes = true)]
internal class SPConnector
{
	public interface IConnector
	{
		SPConnectorResult DeleteListItem(SPContext context, string listName, string itemId);

		SPConnectorResult GetTables(SPContext context);

		SPConnectorResult GetTableMetadata(SPContext context, string listName);

		SPConnectorResult GetListItem(SPContext context, string listName, string itemId);

		SPConnectorResult GetListItems(SPContext context, string listName, string queryOptions);

		SPConnectorResult GetNewListItems(SPContext context, string listName, SPResourcePath folderPath, Uri referrerUrl, Uri callbackUrl);

		SPConnectorResult GetUpdatedListItems(SPContext context, string listName, SPResourcePath folderPath, Uri referrerUrl, Uri callbackUrl);

		SPConnectorResult GetDeletedListItems(SPContext context, string listName, SPResourcePath folderPath, Uri referrerUrl, Uri callbackUrl);

		SPConnectorResult GetEntityValues(SPContext context, string listName, string fieldId, string queryOptions);

		SPConnectorResult ResolveEntityValue(SPContext context, string listName, string fieldId, string queryOptions);

		SPConnectorResult GetEntities(SPContext context, string listName, string entityType);

		SPConnectorResult CreateListItem(SPContext context, string listName, string itemData);

		SPConnectorResult UpdateListItem(SPContext context, string listName, string itemId, string itemData);

		SPConnectorResult SetApprovalStatus(SPContext context, string listName, string itemId, string action, string comments, string etag);
	}

	private static IConnector Connector => CompMgrRoot.CreateInstance("Microsoft.SharePoint.Connector.DataConnector") as IConnector;

	[ClientCallable(IsBeta = true)]
	internal static SPConnectorResult DeleteListItem(string listName, string itemId)
	{
		SPConnectorResult sPConnectorResult = null;
		ULS.SendTraceTag(20767700u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:DeleteListItem - Calling connector module.");
		sPConnectorResult = Connector.DeleteListItem(SPContext.Current, listName, itemId);
		ULS.SendTraceTag(20834184u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:DeleteListItem - Returning from connector module.");
		return sPConnectorResult;
	}

	[ClientCallableMethod(IsBeta = true, OperationType = OperationType.Read)]
	internal static SPConnectorResult GetTables()
	{
		SPConnectorResult sPConnectorResult = null;
		ULS.SendTraceTag(20834185u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetTables - Calling connector module.");
		sPConnectorResult = Connector.GetTables(SPContext.Current);
		ULS.SendTraceTag(20834186u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetTables - Returning from connector module.");
		return sPConnectorResult;
	}

	[ClientCallableMethod(IsBeta = true, OperationType = OperationType.Read)]
	internal static SPConnectorResult GetTableMetadata(string listName)
	{
		SPConnectorResult sPConnectorResult = null;
		ULS.SendTraceTag(21008535u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetTableMetadata - Calling connector module.");
		sPConnectorResult = Connector.GetTableMetadata(SPContext.Current, listName);
		ULS.SendTraceTag(21008536u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetTableMetadata - Returning from connector module.");
		return sPConnectorResult;
	}

	[ClientCallableMethod(IsBeta = true, OperationType = OperationType.Read)]
	internal static SPConnectorResult GetListItem(string listName, string itemId)
	{
		SPConnectorResult sPConnectorResult = null;
		ULS.SendTraceTag(21362578u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetListItem - Calling connector module.");
		sPConnectorResult = Connector.GetListItem(SPContext.Current, listName, itemId);
		ULS.SendTraceTag(21362579u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetListItem - Returning from connector module.");
		return sPConnectorResult;
	}

	[ClientCallableMethod(IsBeta = true, OperationType = OperationType.Read)]
	internal static SPConnectorResult GetListItems(string listName, string queryOptions)
	{
		SPConnectorResult sPConnectorResult = null;
		ULS.SendTraceTag(21362581u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetListItems - Calling connector module.");
		sPConnectorResult = Connector.GetListItems(SPContext.Current, listName, queryOptions);
		ULS.SendTraceTag(21362582u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetListItems - Returning from connector module.");
		return sPConnectorResult;
	}

	[ClientCallableMethod(IsBeta = true)]
	internal static SPConnectorResult GetNewListItems(string listName, SPResourcePath folderPath, Uri referrer, Uri callback)
	{
		SPConnectorResult sPConnectorResult = null;
		ULS.SendTraceTag(21362584u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetNewListItems - Calling connector module.");
		sPConnectorResult = Connector.GetNewListItems(SPContext.Current, listName, folderPath, referrer, callback);
		ULS.SendTraceTag(21362585u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetNewListItems - Returning from connector module.");
		return sPConnectorResult;
	}

	[ClientCallableMethod(IsBeta = true)]
	internal static SPConnectorResult GetUpdatedListItems(string listName, SPResourcePath folderPath, Uri referrer, Uri callback)
	{
		SPConnectorResult sPConnectorResult = null;
		ULS.SendTraceTag(21362587u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetUpdatedListItems - Calling connector module.");
		sPConnectorResult = Connector.GetUpdatedListItems(SPContext.Current, listName, folderPath, referrer, callback);
		ULS.SendTraceTag(21362588u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetUpdatedListItems - Returning from connector module.");
		return sPConnectorResult;
	}

	[ClientCallableMethod(IsBeta = true)]
	internal static SPConnectorResult GetDeletedListItems(string listName, SPResourcePath folderPath, Uri referrer, Uri callback)
	{
		SPConnectorResult sPConnectorResult = null;
		ULS.SendTraceTag(36706134u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetDeletedListItems - Calling connector module.");
		sPConnectorResult = Connector.GetDeletedListItems(SPContext.Current, listName, folderPath, referrer, callback);
		ULS.SendTraceTag(36706135u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetDeletedListItems - Returning from connector module.");
		return sPConnectorResult;
	}

	[ClientCallableMethod(IsBeta = true)]
	internal static SPConnectorResult GetEntityValues(string listName, string fieldId, string queryOptions)
	{
		SPConnectorResult sPConnectorResult = null;
		ULS.SendTraceTag(21362590u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetEntityValues - Calling connector module.");
		sPConnectorResult = Connector.GetEntityValues(SPContext.Current, listName, fieldId, queryOptions);
		ULS.SendTraceTag(21362591u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetEntityValues - Returning from connector module.");
		return sPConnectorResult;
	}

	[ClientCallableMethod(IsBeta = true)]
	internal static SPConnectorResult ResolveEntityValue(string listName, string fieldId, string queryOptions)
	{
		SPConnectorResult sPConnectorResult = null;
		ULS.SendTraceTag(34928093u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:ResolveEntityValue - Calling connector module.");
		sPConnectorResult = Connector.ResolveEntityValue(SPContext.Current, listName, fieldId, queryOptions);
		ULS.SendTraceTag(34928094u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:ResolveEntityValue - Returning from connector module.");
		return sPConnectorResult;
	}

	[ClientCallableMethod(IsBeta = true)]
	internal static SPConnectorResult GetEntities(string listName, string entityType)
	{
		SPConnectorResult sPConnectorResult = null;
		ULS.SendTraceTag(26067720u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetEntities - Calling connector module.");
		sPConnectorResult = Connector.GetEntities(SPContext.Current, listName, entityType);
		ULS.SendTraceTag(26067721u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:GetEntities - Returning from connector module.");
		return sPConnectorResult;
	}

	[ClientCallableMethod(IsBeta = true)]
	internal static SPConnectorResult CreateListItem(string listName, string itemData)
	{
		SPConnectorResult sPConnectorResult = null;
		ULS.SendTraceTag(21362593u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:CreateListItem - Calling connector module.");
		sPConnectorResult = Connector.CreateListItem(SPContext.Current, listName, itemData);
		ULS.SendTraceTag(21362594u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:CreateListItem - Returning from connector module.");
		return sPConnectorResult;
	}

	[ClientCallableMethod(IsBeta = true)]
	internal static SPConnectorResult UpdateListItem(string listName, string itemId, string itemData)
	{
		SPConnectorResult sPConnectorResult = null;
		ULS.SendTraceTag(21362624u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:UpdateListItem - Calling connector module.");
		sPConnectorResult = Connector.UpdateListItem(SPContext.Current, listName, itemId, itemData);
		ULS.SendTraceTag(21362625u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:UpdateListItem - Returning from connector module.");
		return sPConnectorResult;
	}

	[ClientCallableMethod(IsBeta = true)]
	internal static SPConnectorResult SetApprovalStatus(string listName, string itemId, string action, string comments, string etag)
	{
		SPConnectorResult sPConnectorResult = null;
		if (!SPKillSwitch.IsActivated(new Guid("B76DAD06-75CB-42E7-B649-8A3F9FBADEEA"), "07/24/2017", "Connector publish page"))
		{
			ULS.SendTraceTag(24965857u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:PublishPage - Calling connector module.");
			sPConnectorResult = Connector.SetApprovalStatus(SPContext.Current, listName, itemId, action, comments, etag);
			ULS.SendTraceTag(24965858u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:PublishPage - Returning from connector module.");
			return sPConnectorResult;
		}
		ULS.SendTraceTag(24965859u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPConnector:PublishPage - Killswitch activated.");
		throw new ResourceNotFoundException();
	}
}
