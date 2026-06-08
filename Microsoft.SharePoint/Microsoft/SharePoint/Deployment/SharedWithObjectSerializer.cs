using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.TrackedItem;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017F9 RID: 6137
	internal class SharedWithObjectSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600FD82 RID: 64898 RVA: 0x0063C980 File Offset: 0x0063AB80
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			if (SPKillSwitch.IsActivated(new Guid("{6DAF3E53-9451-4B5B-A300-241A3972B5EA}"), "3/26/2018", "SharedWithContentImport"))
			{
				return null;
			}
			base.InitializeImport(info, context.Context as ImportStreamingContext);
			if (base.HandleDelete(obj as DeploymentObject))
			{
				return null;
			}
			base.InitializeLoggerObject(SPDeploymentObjectType.SharedWithObject, "ObjectUrl");
			Guid guid = new Guid(info.GetString("WebId"));
			SPWeb web = base.ImportObjectManager.GetWeb(base.ImportObjectManager.GetTargetId(guid));
			Guid guid2 = Guid.Empty;
			Guid guid3 = new Guid(info.GetString("ListId"));
			guid2 = base.ImportObjectManager.GetTargetId(guid3);
			SPList list = base.ImportObjectManager.GetList(web, guid2);
			if (list == null)
			{
				SPException ex = new SPException(SPResource.GetString("SharedWithMigrationListNotAvailable", new object[0]));
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex, false);
				if (base.ImportSettings.HaltOnWarning)
				{
					throw ex;
				}
				return null;
			}
			else
			{
				Guid guid4 = new Guid(info.GetString("DocId"));
				Guid targetId = base.ImportObjectManager.GetTargetId(guid4);
				SPListItem itemByUniqueId = list.GetItemByUniqueId(targetId);
				if (itemByUniqueId != null)
				{
					string text;
					if (list.BaseType == SPBaseType.DocumentLibrary)
					{
						string serverRelativeUrlFromUrl = web.GetServerRelativeUrlFromUrl(itemByUniqueId["FileRef"].ToString());
						text = serverRelativeUrlFromUrl;
					}
					else
					{
						text = web.GetServerRelativeUrlFromUrl(itemByUniqueId.Url);
					}
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("ImportingToUrl", new object[] { text }));
					if (base.InfoHelper.Contains("SharedWithEvents"))
					{
						ArrayList arrayList = (ArrayList)info.GetValue("SharedWithEvents", typeof(ArrayList));
						SharedWithObjectSerializer.ProcessSharedWithData(web, itemByUniqueId, arrayList, context, selector, base.ImportSettings, base.ImportObjectManager, base.LoggerObject);
					}
					return null;
				}
				SPException ex2 = new SPException(SPResource.GetString("SharedWithMigrationItemNotAvailable", new object[0]));
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex2, false);
				if (base.ImportSettings.HaltOnWarning)
				{
					throw ex2;
				}
				return null;
			}
		}

		// Token: 0x0600FD83 RID: 64899 RVA: 0x0063CBB4 File Offset: 0x0063ADB4
		internal static void ProcessSharedWithData(SPWeb targetWeb, SPListItem targetListItem, ArrayList SharedWithEvents, StreamingContext context, ISurrogateSelector selector, SPImportSettings importSettings, ImportObjectManager importObjectManager, SPLoggerObject loggerObject)
		{
			if (SharedWithEvents != null)
			{
				SPUser spuser = null;
				SPUser spuser2 = null;
				SharedWithContext[] array = new SharedWithContext[SharedWithEvents.Count];
				for (int i = 0; i < SharedWithEvents.Count; i++)
				{
					SerializationInfo serializationInfo = (SerializationInfo)SharedWithEvents[i];
					SerializationInfoHelper serializationInfoHelper = new SerializationInfoHelper(serializationInfo);
					SharedWithEventSerializer sharedWithEventSerializer = new SharedWithEventSerializer();
					DeploymentSharedWithEvent deploymentSharedWithEvent = (DeploymentSharedWithEvent)sharedWithEventSerializer.SetObjectData(null, serializationInfo, context, selector);
					if (spuser == null || spuser.ID != deploymentSharedWithEvent.SharedByPrincipalId)
					{
						spuser = importObjectManager.GetUser(serializationInfoHelper, targetWeb, "SharedById");
						if (spuser == null)
						{
							SharedWithObjectSerializer.LogThrowUserNotAvailable(importSettings, loggerObject);
							return;
						}
					}
					if (spuser2 == null || spuser2.ID != deploymentSharedWithEvent.SharingInitiatorPrincipalId)
					{
						spuser2 = importObjectManager.GetUser(serializationInfoHelper, targetWeb, "SharingInitiatorId");
						if (spuser2 == null)
						{
							SharedWithObjectSerializer.LogThrowUserNotAvailable(importSettings, loggerObject);
							return;
						}
					}
					DateTime? sharedTime = deploymentSharedWithEvent.SharedTime;
					List<SPPrincipal> sharedToPrincipals = SharedWithObjectSerializer.GetSharedToPrincipals(importSettings, loggerObject, deploymentSharedWithEvent);
					string @string = SPResource.GetString("SharedWithImportExport", new object[]
					{
						SPResource.GetString("Importing", new object[0]),
						targetListItem.Url,
						spuser.LoginName,
						sharedToPrincipals.ToString()
					});
					importSettings.Logger.Log(DeploymentLogSeverity.Verbose, loggerObject, @string);
					array[i] = new SharedWithContext
					{
						SharedWithEntryPointType = SharedWithEntryPointType.ContentMigration,
						SourceItem = targetListItem,
						SourceItemTimeZone = new SPTimeZone(0),
						SharedByUser = spuser,
						SharingInitiator = spuser,
						SharingInitiatedDateTime = sharedTime,
						SharedToPrincipals = sharedToPrincipals
					};
				}
				SPTrackedItemHelper.SendSharedWithInformation(array);
			}
		}

		// Token: 0x0600FD84 RID: 64900 RVA: 0x0063CD40 File Offset: 0x0063AF40
		private static List<SPPrincipal> GetSharedToPrincipals(SPImportSettings importSettings, SPLoggerObject loggerObject, DeploymentSharedWithEvent sharedWithEvent)
		{
			List<SPPrincipal> list = new List<SPPrincipal>();
			if (sharedWithEvent == null)
			{
				return list;
			}
			foreach (DeploymentSharedWithMember deploymentSharedWithMember in sharedWithEvent.SharedWithMembers)
			{
				SPUser spuser = (SPUser)deploymentSharedWithMember.SharedWithPrincipal;
				if (spuser == null)
				{
					SharedWithObjectSerializer.LogThrowUserNotAvailable(importSettings, loggerObject);
				}
				else
				{
					list.Add(spuser);
				}
			}
			return list;
		}

		// Token: 0x0600FD85 RID: 64901 RVA: 0x0063CD98 File Offset: 0x0063AF98
		private static void LogThrowUserNotAvailable(SPImportSettings importSettings, SPLoggerObject loggerObject)
		{
			SPException ex = new SPException(SPResource.GetString("SharedWithMigrationUserNotAvailable", new object[0]));
			importSettings.Logger.Log(DeploymentLogSeverity.Warning, loggerObject, ex, false);
			if (importSettings.HaltOnWarning)
			{
				throw ex;
			}
		}
	}
}
