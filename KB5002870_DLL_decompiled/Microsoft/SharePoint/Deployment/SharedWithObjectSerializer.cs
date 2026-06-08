using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.TrackedItem;

namespace Microsoft.SharePoint.Deployment;

internal class SharedWithObjectSerializer : DeploymentSerializationSurrogate
{
	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		if (SPKillSwitch.IsActivated(new Guid("{6DAF3E53-9451-4B5B-A300-241A3972B5EA}"), "3/26/2018", "SharedWithContentImport"))
		{
			return null;
		}
		InitializeImport(info, context.Context as ImportStreamingContext);
		if (HandleDelete(obj as DeploymentObject))
		{
			return null;
		}
		InitializeLoggerObject(SPDeploymentObjectType.SharedWithObject, "ObjectUrl");
		Guid objectId = new Guid(info.GetString("WebId"));
		SPWeb web = base.ImportObjectManager.GetWeb(base.ImportObjectManager.GetTargetId(objectId));
		Guid empty = Guid.Empty;
		SPList sPList = null;
		SPListItem sPListItem = null;
		string text = null;
		Guid objectId2 = new Guid(info.GetString("ListId"));
		empty = base.ImportObjectManager.GetTargetId(objectId2);
		sPList = base.ImportObjectManager.GetList(web, empty);
		if (sPList == null)
		{
			SPException ex = new SPException(SPResource.GetString("SharedWithMigrationListNotAvailable"));
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex, throwNewException: false);
			if (base.ImportSettings.HaltOnWarning)
			{
				throw ex;
			}
			return null;
		}
		Guid objectId3 = new Guid(info.GetString("DocId"));
		Guid targetId = base.ImportObjectManager.GetTargetId(objectId3);
		sPListItem = sPList.GetItemByUniqueId(targetId);
		if (sPListItem == null)
		{
			SPException ex2 = new SPException(SPResource.GetString("SharedWithMigrationItemNotAvailable"));
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex2, throwNewException: false);
			if (base.ImportSettings.HaltOnWarning)
			{
				throw ex2;
			}
			return null;
		}
		string text2 = null;
		if (sPList.BaseType == SPBaseType.DocumentLibrary)
		{
			text = web.GetServerRelativeUrlFromUrl(sPListItem["FileRef"].ToString());
			text2 = text;
		}
		else
		{
			text2 = web.GetServerRelativeUrlFromUrl(sPListItem.Url);
		}
		base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("ImportingToUrl", text2));
		if (base.InfoHelper.Contains("SharedWithEvents"))
		{
			ArrayList sharedWithEvents = (ArrayList)info.GetValue("SharedWithEvents", typeof(ArrayList));
			ProcessSharedWithData(web, sPListItem, sharedWithEvents, context, selector, base.ImportSettings, base.ImportObjectManager, base.LoggerObject);
		}
		return null;
	}

	internal static void ProcessSharedWithData(SPWeb targetWeb, SPListItem targetListItem, ArrayList SharedWithEvents, StreamingContext context, ISurrogateSelector selector, SPImportSettings importSettings, ImportObjectManager importObjectManager, SPLoggerObject loggerObject)
	{
		if (SharedWithEvents == null)
		{
			return;
		}
		SPUser sPUser = null;
		SPUser sPUser2 = null;
		SharedWithContext[] array = new SharedWithContext[SharedWithEvents.Count];
		for (int i = 0; i < SharedWithEvents.Count; i++)
		{
			SerializationInfo info = (SerializationInfo)SharedWithEvents[i];
			SerializationInfoHelper infoHelper = new SerializationInfoHelper(info);
			SharedWithEventSerializer sharedWithEventSerializer = new SharedWithEventSerializer();
			DeploymentSharedWithEvent deploymentSharedWithEvent = (DeploymentSharedWithEvent)sharedWithEventSerializer.SetObjectData(null, info, context, selector);
			if (sPUser == null || sPUser.ID != deploymentSharedWithEvent.SharedByPrincipalId)
			{
				sPUser = importObjectManager.GetUser(infoHelper, targetWeb, "SharedById");
				if (sPUser == null)
				{
					LogThrowUserNotAvailable(importSettings, loggerObject);
					return;
				}
			}
			if (sPUser2 == null || sPUser2.ID != deploymentSharedWithEvent.SharingInitiatorPrincipalId)
			{
				sPUser2 = importObjectManager.GetUser(infoHelper, targetWeb, "SharingInitiatorId");
				if (sPUser2 == null)
				{
					LogThrowUserNotAvailable(importSettings, loggerObject);
					return;
				}
			}
			DateTime? sharedTime = deploymentSharedWithEvent.SharedTime;
			List<SPPrincipal> sharedToPrincipals = GetSharedToPrincipals(importSettings, loggerObject, deploymentSharedWithEvent);
			string message = SPResource.GetString("SharedWithImportExport", SPResource.GetString("Importing"), targetListItem.Url, sPUser.LoginName, sharedToPrincipals.ToString());
			importSettings.Logger.Log(DeploymentLogSeverity.Verbose, loggerObject, message);
			array[i] = new SharedWithContext
			{
				SharedWithEntryPointType = SharedWithEntryPointType.ContentMigration,
				SourceItem = targetListItem,
				SourceItemTimeZone = new SPTimeZone(0),
				SharedByUser = sPUser,
				SharingInitiator = sPUser,
				SharingInitiatedDateTime = sharedTime,
				SharedToPrincipals = sharedToPrincipals
			};
		}
		SPTrackedItemHelper.SendSharedWithInformation(array);
	}

	private static List<SPPrincipal> GetSharedToPrincipals(SPImportSettings importSettings, SPLoggerObject loggerObject, DeploymentSharedWithEvent sharedWithEvent)
	{
		List<SPPrincipal> list = new List<SPPrincipal>();
		if (sharedWithEvent == null)
		{
			return list;
		}
		DeploymentSharedWithMember[] sharedWithMembers = sharedWithEvent.SharedWithMembers;
		foreach (DeploymentSharedWithMember deploymentSharedWithMember in sharedWithMembers)
		{
			SPUser sPUser = (SPUser)deploymentSharedWithMember.SharedWithPrincipal;
			if (sPUser == null)
			{
				LogThrowUserNotAvailable(importSettings, loggerObject);
			}
			else
			{
				list.Add(sPUser);
			}
		}
		return list;
	}

	private static void LogThrowUserNotAvailable(SPImportSettings importSettings, SPLoggerObject loggerObject)
	{
		SPException ex = new SPException(SPResource.GetString("SharedWithMigrationUserNotAvailable"));
		importSettings.Logger.Log(DeploymentLogSeverity.Warning, loggerObject, ex, throwNewException: false);
		if (importSettings.HaltOnWarning)
		{
			throw ex;
		}
	}
}
