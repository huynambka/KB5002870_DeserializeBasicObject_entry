using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.IO;
using System.Reflection;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x02002505 RID: 9477
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal class SPWorkflowAutostartEventReceiver : SPItemEventReceiver
	{
		// Token: 0x06017378 RID: 95096 RVA: 0x008DE094 File Offset: 0x008DC294
		public override void ItemAdded(SPItemEventProperties properties)
		{
			ULS.SendTraceTag(3540929U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowAutoStartEventReceiver: ItemAdded event received for list {0}, item id {1}", new object[] { properties.ListId, properties.ListItemId });
			this.AutoStartWorkflow(properties, true, false);
			properties.Status = SPEventReceiverStatus.Continue;
		}

		// Token: 0x06017379 RID: 95097 RVA: 0x008DE0EC File Offset: 0x008DC2EC
		public override void ItemUpdated(SPItemEventProperties properties)
		{
			ULS.SendTraceTag(3540930U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowAutoStartEventReceiver: ItemUpdated event received for list {0}, item id {1}", new object[] { properties.ListId, properties.ListItemId });
			string text = (string)properties.BeforeProperties["ContentTypeId"];
			string text2 = (string)properties.AfterProperties["ContentTypeId"];
			if (text != null && text2 != null && text != text2)
			{
				this.AutoStartWorkflow(properties, true, false, SPWorkflowAutostartEventReceiver.AssocType.ContentType);
				if (!properties.Versionless)
				{
					this.AutoStartWorkflow(properties, false, true, SPWorkflowAutostartEventReceiver.AssocType.List);
				}
			}
			else if (!properties.Versionless)
			{
				this.AutoStartWorkflow(properties, false, true);
			}
			properties.Status = SPEventReceiverStatus.Continue;
		}

		// Token: 0x0601737A RID: 95098 RVA: 0x008DE1A4 File Offset: 0x008DC3A4
		public override void ItemCheckedIn(SPItemEventProperties properties)
		{
			ULS.SendTraceTag(3540931U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowAutoStartEventReceiver: ItemCheckedIn event received for list {0}, item id {1}", new object[] { properties.ListId, properties.ListItemId });
			this.DelayedStartWorkflow(properties);
			properties.Status = SPEventReceiverStatus.Continue;
		}

		// Token: 0x0601737B RID: 95099 RVA: 0x008DE1F9 File Offset: 0x008DC3F9
		private void AutoStartWorkflow(SPItemEventProperties properties, bool bCreate, bool bChange)
		{
			this.AutoStartWorkflow(properties, bCreate, bChange, SPWorkflowAutostartEventReceiver.AssocType.ContentType | SPWorkflowAutostartEventReceiver.AssocType.List);
		}

		// Token: 0x0601737C RID: 95100 RVA: 0x008DEBB0 File Offset: 0x008DCDB0
		private void AutoStartWorkflow(SPItemEventProperties properties, bool bCreate, bool bChange, SPWorkflowAutostartEventReceiver.AssocType atyp)
		{
			SPUtility.ValidateFormDigest();
			SPSecurity.RunWithSystemSiteAndWeb(properties, delegate(SPSite superUserSite, SPWeb superUserWeb)
			{
				DateTime utcNow = DateTime.UtcNow;
				SPWorkflowManager workflowManager = superUserWeb.Site.WorkflowManager;
				SPList splist = superUserWeb.Lists[properties.ListId];
				SPListItem splistItem = null;
				ArrayList arrayList = new ArrayList();
				bool flag = false;
				bool flag2 = false;
				bool flag3 = true;
				SPFile spfile = null;
				if (splist.BaseType == SPBaseType.DocumentLibrary)
				{
					if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(SPWorkflowAutostartEventReceiver.usePropertyPathKillSwitch, "2/10/2017", "Use Property.Path"))
					{
						SPResourcePath spresourcePath = ((properties.AfterPath == null) ? properties.BeforePath : properties.AfterPath);
						if (!SPResourcePath.IsNullOrEmpty(spresourcePath))
						{
							spfile = superUserWeb.GetFile(spresourcePath);
						}
					}
					else
					{
						string text = ((properties.AfterUrl == null) ? properties.BeforeUrl : properties.AfterUrl);
						if (!string.IsNullOrEmpty(text))
						{
							spfile = superUserWeb.GetFile(SPResourcePath.FromNonCanonicalUrl(text));
						}
					}
					if (spfile != null)
					{
						splistItem = spfile.Item;
					}
					if (splistItem == null && bChange && !SPUtility.StsCompareStrings(properties.BeforeUrl, properties.AfterUrl))
					{
						splistItem = superUserWeb.Lists[properties.ListId].GetItemById(properties.ListItemId);
					}
					if (splistItem == null || SPUtility.IsCheckedOut(splistItem))
					{
						flag3 = false;
						splistItem = properties.ListItem;
						spfile = splistItem.File;
					}
				}
				else
				{
					splistItem = splist.GetItemById(properties.ListItemId);
				}
				if (splistItem == null)
				{
					ULS.SendTraceTag(3540932U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "AutoStartWorkflow: Not auto-starting workflows because the list item could not be found. List id {0}, Item Id {1}", new object[] { properties.ListId, properties.ListItemId });
					return;
				}
				flag = splistItem.ContentTypeId.IsChildOf(SPBuiltInContentTypeId.WorkflowTask);
				if (splistItem.ContentTypeId.IsChildOf(SPBuiltInContentTypeId.WorkflowHistory))
				{
					ULS.SendTraceTag(3540933U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "AutoStartWorkflow: Not auto-starting workflows on list {0}, item {1}, because the item is a workflow history item.", new object[] { properties.ListId, properties.ListItemId });
					return;
				}
				if (flag3)
				{
					splistItem.EnsureWorkflowInformation(true, false);
				}
				if ((atyp & SPWorkflowAutostartEventReceiver.AssocType.List) > (SPWorkflowAutostartEventReceiver.AssocType)0)
				{
					splist.WorkflowAssociations.UpdateAssociationsToLatestVersion();
					arrayList.AddRange(splist.WorkflowAssociations);
				}
				if ((atyp & SPWorkflowAutostartEventReceiver.AssocType.ContentType) > (SPWorkflowAutostartEventReceiver.AssocType)0)
				{
					SPContentType spcontentType = splist.ContentTypes[splistItem.ContentTypeId];
					if (spcontentType != null)
					{
						spcontentType.WorkflowAssociations.UpdateAssociationsToLatestVersion();
						arrayList.AddRange(spcontentType.WorkflowAssociations);
					}
				}
				foreach (object obj in arrayList)
				{
					SPWorkflowAssociation spworkflowAssociation = (SPWorkflowAssociation)obj;
					if (splistItem == null)
					{
						break;
					}
					if (spworkflowAssociation.Enabled && ((bCreate && spworkflowAssociation.AutoStartCreate) || (bChange && spworkflowAssociation.AutoStartChange)) && (!SPWorkflowNoCodeSupport.IsSignaturesRequiredAssociation(spworkflowAssociation) || SPWorkflowNoCodeSupport.IsSupportedFileTypeForSignaturesRequiredAssociation(splistItem.File)))
					{
						SPWorkflowEvent spworkflowEvent = new SPWorkflowEvent();
						spworkflowEvent.IsAutostart = true;
						spworkflowEvent.IsActivation = true;
						spworkflowEvent.RunAsUserId = properties.CurrentUserId;
						spworkflowEvent.EventType = typeof(ISharePointService).GUID;
						spworkflowEvent.EventName = "OnWorkflowActivated";
						spworkflowEvent.EventData = new object[] { spworkflowAssociation.AssociationData, null, spworkflowAssociation.AssociationData };
						try
						{
							SPWorkflowRunOptions spworkflowRunOptions = SPWorkflowRunOptions.SynchronousAllowPostpone;
							bool flag4 = false;
							bool flag5 = spworkflowAssociation.IsDeclarative && properties.CurrentUserId == 1073741823;
							bool flag6 = flag5 && !string.IsNullOrEmpty(splist.EmailAlias);
							bool flag7 = flag6 && superUserWeb.Site.WebApplication.Farm.Services.GetValue<SPWebService>().DeclarativeWorkflowAutostartOnEmailEnabled;
							bool flag8 = flag7 && spfile != null && spfile.PropertiesCore(false) != null && spfile.PropertiesCore(false).ContainsKey("vti_createdfromemail") && string.Compare(spfile.PropertiesCore(false)["vti_createdfromemail"].ToString(), "true", StringComparison.Ordinal) == 0;
							bool flag9 = flag7 && splistItem.Fields.Contains(SPBuiltInFieldId.EmailSender) && !string.IsNullOrEmpty((string)splistItem[SPBuiltInFieldId.EmailSender]);
							bool allowDeclarativeWorkflowAutostartOnEmailAsAuthor = superUserWeb.Site.WebApplication.Farm.Services.GetValue<SPWebService>().AllowDeclarativeWorkflowAutostartOnEmailAsAuthor;
							if (flag2)
							{
								splistItem = splistItem.ParentList.GetItemById(splistItem.ID);
							}
							if (flag && spworkflowAssociation.IsDeclarative && properties.CurrentUserId == 1073741823)
							{
								Guid guid = SPUtility.ObjectToGuid(splistItem[SPBuiltInFieldId.WorkflowInstanceID]);
								SPWorkflow spworkflow = new SPWorkflow(superUserWeb, guid);
								spworkflowEvent.RunAsUserId = spworkflow.Author;
							}
							else if ((flag8 || flag9) && spworkflowAssociation.IsDeclarative && properties.CurrentUserId == 1073741823 && allowDeclarativeWorkflowAutostartOnEmailAsAuthor)
							{
								spworkflowEvent.RunAsUserId = spworkflowAssociation.Author;
							}
							if (spworkflowAssociation.IsDeclarative && spworkflowEvent.RunAsUserId != 1073741823 && superUserWeb.SiteUsers.GetByIDNoThrow(spworkflowEvent.RunAsUserId) == null)
							{
								ULS.SendTraceTag(3221395U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Declarative workflow may fail to start because it was trying to impersonate the workflow author, but that user does not exist on this site.");
							}
							if (spworkflowAssociation.IsDeclarative && spworkflowEvent.RunAsUserId == 1073741823 && !flag8 && !flag9)
							{
								ULS.SendTraceTag(1647933045U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Declarative workflows cannot automatically start if the triggering action was performed by System Account. Canceling workflow auto-start. List Id: {0}, Item Id: {1}, Workflow Association Id: {2}", new object[]
								{
									properties.ListId.ToString(),
									properties.ListItemId.ToString(),
									spworkflowAssociation.Id.ToString()
								});
							}
							else if (spworkflowAssociation.IsDeclarative && properties.OriginatingUserToken != null && properties.OriginatingUserToken.IsAppAccount)
							{
								ULS.SendTraceTag(2482177U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Declarative workflows cannot automatically start if the triggering action was performed by an App-Only request. Canceling workflow auto-start. List Id: {0}, Item Id: {1}, Workflow Association Id: {2}", new object[]
								{
									properties.ListId.ToString(),
									properties.ListItemId.ToString(),
									spworkflowAssociation.Id.ToString()
								});
							}
							else
							{
								try
								{
									flag4 = spfile != null && spfile.CheckOutType != SPFile.SPCheckOutType.None && spfile.CheckedOutBy.ID != 1073741823 && spfile.LockType == SPFile.SPLockType.None;
								}
								catch (DirectoryNotFoundException)
								{
								}
								catch
								{
									if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(SPWorkflowAutostartEventReceiver.usePropertyPathKillSwitch, "2/10/2017", "Use Property.Path"))
									{
										if (properties.BeforePath != null)
										{
											spfile = superUserWeb.GetFile(properties.BeforePath);
										}
									}
									else if (properties.BeforeUrl != null)
									{
										spfile = superUserWeb.GetFile(SPResourcePath.FromNonCanonicalUrl(properties.BeforeUrl));
									}
									flag4 = spfile != null && spfile.CheckOutType != SPFile.SPCheckOutType.None && spfile.CheckedOutBy.ID != 1073741823 && spfile.LockType == SPFile.SPLockType.None;
								}
								if (flag4)
								{
									spworkflowRunOptions = (SPWorkflowRunOptions)1030;
								}
								if (bCreate)
								{
									string text2 = splistItem.Properties["WorkflowCreationPath"] as string;
									string text3 = spworkflowAssociation.Id.ToString() + ";";
									if (text2 != null && text2.Contains(text3))
									{
										throw new SPException(SPResource.GetString("RecursiveWorkflowError", new object[0]));
									}
								}
								else if (bChange)
								{
									string text4 = splistItem.Properties["WorkflowChangePath"] as string;
									string text5 = string.Concat(new object[]
									{
										spworkflowAssociation.Id.ToString(),
										',',
										splistItem.GetValue("owshiddenversion").ToString(),
										';'
									});
									if (text4 != null && text4.Contains(text5))
									{
										throw new SPException(SPResource.GetString("RecursiveWorkflowError", new object[0]));
									}
								}
								SPWorkflow spworkflow2 = workflowManager.StartWorkflowElev(splistItem, spworkflowAssociation, utcNow, spworkflowEvent, spworkflowRunOptions);
								flag2 = spworkflow2.InternalState != SPWorkflowState.NotStarted;
							}
						}
						catch (Exception ex)
						{
							SPException ex2 = ex as SPException;
							if (ex2 == null || ex2.ErrorCode != -2130575205)
							{
								ULS.SendTraceTag(926049910U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "AutoStart Workflow: {0}", new object[] { ex.ToString() });
							}
						}
					}
				}
			});
			properties.Status = SPEventReceiverStatus.Continue;
		}

		// Token: 0x0601737D RID: 95101 RVA: 0x008DEE60 File Offset: 0x008DD060
		private void DelayedStartWorkflow(SPItemEventProperties properties)
		{
			SPUtility.ValidateFormDigest();
			SPSecurity.RunWithSystemSiteAndWeb(properties, delegate(SPSite superUserSite, SPWeb superUserWeb)
			{
				SPWorkflowManager workflowManager = superUserWeb.Site.WorkflowManager;
				SPList splist = superUserWeb.Lists[properties.ListId];
				SPListItem splistItem = null;
				if (splistItem == null)
				{
					if (splist.BaseType == SPBaseType.DocumentLibrary)
					{
						SPFile spfile;
						if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(SPWorkflowAutostartEventReceiver.usePropertyPathKillSwitch, "2/10/2017", "Use Property.Path"))
						{
							SPResourcePath spresourcePath = ((properties.AfterPath == null) ? properties.BeforePath : properties.AfterPath);
							spfile = superUserWeb.GetFile(spresourcePath);
						}
						else
						{
							string text = ((properties.AfterUrl == null) ? properties.BeforeUrl : properties.AfterUrl);
							spfile = superUserWeb.GetFile(SPResourcePath.FromNonCanonicalUrl(text));
						}
						splistItem = spfile.Item;
					}
					else
					{
						splistItem = splist.GetItemById(properties.ListItemId);
					}
				}
				if (splistItem == null)
				{
					return;
				}
				splistItem.EnsureWorkflowInformation(true, false);
				SPWorkflowCollection spworkflowCollection = new SPWorkflowCollection(splistItem, SPWorkflowState.NotStarted, SPWorkflowState.Locked);
				foreach (object obj in spworkflowCollection)
				{
					SPWorkflow spworkflow = (SPWorkflow)obj;
					if (spworkflow.PendingEvents.Count <= 0)
					{
						try
						{
							SPWorkflowEvent spworkflowEvent = new SPWorkflowEvent();
							spworkflowEvent.IsActivation = true;
							spworkflowEvent.RunAsUserId = spworkflow.Author;
							spworkflowEvent.EventType = typeof(ISharePointService).GUID;
							spworkflowEvent.EventName = "OnWorkflowActivated";
							spworkflowEvent.EventData = new object[]
							{
								spworkflow.ParentAssociation.AssociationData,
								null,
								spworkflow.ParentAssociation.AssociationData
							};
							workflowManager.RunWorkflowElev(spworkflow, new Collection<SPWorkflowEvent> { spworkflowEvent }, SPWorkflowRunOptionsInternal.Synchronous | SPWorkflowRunOptionsInternal.AllowThrottle);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(929456759U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "DelayedStart Workflow: {0}", new object[] { ex.ToString() });
						}
						finally
						{
							splist.ShowWorkflowStatusFieldElev(spworkflow.ParentAssociation);
						}
					}
				}
			});
		}

		// Token: 0x0400F068 RID: 61544
		private static Guid usePropertyPathKillSwitch = new Guid("C69E711A-8577-4C61-AA1C-43CA2C78FB65");

		// Token: 0x02002506 RID: 9478
		[Flags]
		private enum AssocType
		{
			// Token: 0x0400F06A RID: 61546
			ContentType = 1,
			// Token: 0x0400F06B RID: 61547
			List = 2
		}
	}
}
