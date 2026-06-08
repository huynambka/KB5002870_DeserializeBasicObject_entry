using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.IO;
using System.Reflection;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPWorkflowAutostartEventReceiver : SPItemEventReceiver
{
	[Flags]
	private enum AssocType
	{
		ContentType = 1,
		List = 2
	}

	private static Guid usePropertyPathKillSwitch = new Guid("C69E711A-8577-4C61-AA1C-43CA2C78FB65");

	public override void ItemAdded(SPItemEventProperties properties)
	{
		ULS.SendTraceTag(3540929u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowAutoStartEventReceiver: ItemAdded event received for list {0}, item id {1}", properties.ListId, properties.ListItemId);
		AutoStartWorkflow(properties, bCreate: true, bChange: false);
		properties.Status = SPEventReceiverStatus.Continue;
	}

	public override void ItemUpdated(SPItemEventProperties properties)
	{
		ULS.SendTraceTag(3540930u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowAutoStartEventReceiver: ItemUpdated event received for list {0}, item id {1}", properties.ListId, properties.ListItemId);
		string text = (string)properties.BeforeProperties["ContentTypeId"];
		string text2 = (string)properties.AfterProperties["ContentTypeId"];
		if (text != null && text2 != null && text != text2)
		{
			AutoStartWorkflow(properties, bCreate: true, bChange: false, AssocType.ContentType);
			if (!properties.Versionless)
			{
				AutoStartWorkflow(properties, bCreate: false, bChange: true, AssocType.List);
			}
		}
		else if (!properties.Versionless)
		{
			AutoStartWorkflow(properties, bCreate: false, bChange: true);
		}
		properties.Status = SPEventReceiverStatus.Continue;
	}

	public override void ItemCheckedIn(SPItemEventProperties properties)
	{
		ULS.SendTraceTag(3540931u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowAutoStartEventReceiver: ItemCheckedIn event received for list {0}, item id {1}", properties.ListId, properties.ListItemId);
		DelayedStartWorkflow(properties);
		properties.Status = SPEventReceiverStatus.Continue;
	}

	private void AutoStartWorkflow(SPItemEventProperties properties, bool bCreate, bool bChange)
	{
		AutoStartWorkflow(properties, bCreate, bChange, AssocType.ContentType | AssocType.List);
	}

	private void AutoStartWorkflow(SPItemEventProperties properties, bool bCreate, bool bChange, AssocType atyp)
	{
		SPUtility.ValidateFormDigest();
		SPSecurity.RunWithSystemSiteAndWeb(properties, delegate(SPSite superUserSite, SPWeb superUserWeb)
		{
			DateTime utcNow = DateTime.UtcNow;
			SPWorkflowManager workflowManager = superUserWeb.Site.WorkflowManager;
			SPList sPList = superUserWeb.Lists[properties.ListId];
			SPListItem sPListItem = null;
			ArrayList arrayList = new ArrayList();
			bool flag = false;
			bool flag2 = false;
			bool flag3 = true;
			SPFile sPFile = null;
			if (sPList.BaseType == SPBaseType.DocumentLibrary)
			{
				if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(usePropertyPathKillSwitch, "2/10/2017", "Use Property.Path"))
				{
					SPResourcePath path = ((properties.AfterPath == null) ? properties.BeforePath : properties.AfterPath);
					if (!SPResourcePath.IsNullOrEmpty(path))
					{
						sPFile = superUserWeb.GetFile(path);
					}
				}
				else
				{
					string text = ((properties.AfterUrl == null) ? properties.BeforeUrl : properties.AfterUrl);
					if (!string.IsNullOrEmpty(text))
					{
						sPFile = superUserWeb.GetFile(SPResourcePath.FromNonCanonicalUrl(text));
					}
				}
				if (sPFile != null)
				{
					sPListItem = sPFile.Item;
				}
				if (sPListItem == null && bChange && !SPUtility.StsCompareStrings(properties.BeforeUrl, properties.AfterUrl))
				{
					sPListItem = superUserWeb.Lists[properties.ListId].GetItemById(properties.ListItemId);
				}
				if (sPListItem == null || SPUtility.IsCheckedOut(sPListItem))
				{
					flag3 = false;
					sPListItem = properties.ListItem;
					sPFile = sPListItem.File;
				}
			}
			else
			{
				sPListItem = sPList.GetItemById(properties.ListItemId);
			}
			if (sPListItem == null)
			{
				ULS.SendTraceTag(3540932u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "AutoStartWorkflow: Not auto-starting workflows because the list item could not be found. List id {0}, Item Id {1}", properties.ListId, properties.ListItemId);
			}
			else
			{
				flag = sPListItem.ContentTypeId.IsChildOf(SPBuiltInContentTypeId.WorkflowTask);
				if (!sPListItem.ContentTypeId.IsChildOf(SPBuiltInContentTypeId.WorkflowHistory))
				{
					if (flag3)
					{
						sPListItem.EnsureWorkflowInformation(retrieveAssociations: true, retrieveWorkflows: false);
					}
					if ((atyp & AssocType.List) > (AssocType)0)
					{
						sPList.WorkflowAssociations.UpdateAssociationsToLatestVersion();
						arrayList.AddRange(sPList.WorkflowAssociations);
					}
					if ((atyp & AssocType.ContentType) > (AssocType)0)
					{
						SPContentType sPContentType = sPList.ContentTypes[sPListItem.ContentTypeId];
						if (sPContentType != null)
						{
							sPContentType.WorkflowAssociations.UpdateAssociationsToLatestVersion();
							arrayList.AddRange(sPContentType.WorkflowAssociations);
						}
					}
					{
						foreach (SPWorkflowAssociation item in arrayList)
						{
							if (sPListItem == null)
							{
								break;
							}
							if (item.Enabled && ((bCreate && item.AutoStartCreate) || (bChange && item.AutoStartChange)) && (!SPWorkflowNoCodeSupport.IsSignaturesRequiredAssociation(item) || SPWorkflowNoCodeSupport.IsSupportedFileTypeForSignaturesRequiredAssociation(sPListItem.File)))
							{
								SPWorkflowEvent sPWorkflowEvent = new SPWorkflowEvent
								{
									IsAutostart = true,
									IsActivation = true,
									RunAsUserId = properties.CurrentUserId,
									EventType = typeof(ISharePointService).GUID,
									EventName = "OnWorkflowActivated",
									EventData = new object[3] { item.AssociationData, null, item.AssociationData }
								};
								try
								{
									SPWorkflowRunOptions runOptions = SPWorkflowRunOptions.SynchronousAllowPostpone;
									bool flag4 = false;
									bool flag5 = item.IsDeclarative && properties.CurrentUserId == 1073741823 && !string.IsNullOrEmpty(sPList.EmailAlias) && superUserWeb.Site.WebApplication.Farm.Services.GetValue<SPWebService>().DeclarativeWorkflowAutostartOnEmailEnabled;
									bool flag6 = flag5 && sPFile != null && sPFile.PropertiesCore(throwException: false) != null && sPFile.PropertiesCore(throwException: false).ContainsKey("vti_createdfromemail") && string.Compare(sPFile.PropertiesCore(throwException: false)["vti_createdfromemail"].ToString(), "true", StringComparison.Ordinal) == 0;
									bool flag7 = flag5 && sPListItem.Fields.Contains(SPBuiltInFieldId.EmailSender) && !string.IsNullOrEmpty((string)sPListItem[SPBuiltInFieldId.EmailSender]);
									bool allowDeclarativeWorkflowAutostartOnEmailAsAuthor = superUserWeb.Site.WebApplication.Farm.Services.GetValue<SPWebService>().AllowDeclarativeWorkflowAutostartOnEmailAsAuthor;
									if (flag2)
									{
										sPListItem = sPListItem.ParentList.GetItemById(sPListItem.ID);
									}
									if (flag && item.IsDeclarative && properties.CurrentUserId == 1073741823)
									{
										Guid workflowInstanceId = SPUtility.ObjectToGuid(sPListItem[SPBuiltInFieldId.WorkflowInstanceID]);
										SPWorkflow sPWorkflow = new SPWorkflow(superUserWeb, workflowInstanceId);
										sPWorkflowEvent.RunAsUserId = sPWorkflow.Author;
									}
									else if ((flag6 || flag7) && item.IsDeclarative && properties.CurrentUserId == 1073741823 && allowDeclarativeWorkflowAutostartOnEmailAsAuthor)
									{
										sPWorkflowEvent.RunAsUserId = item.Author;
									}
									if (item.IsDeclarative && sPWorkflowEvent.RunAsUserId != 1073741823 && superUserWeb.SiteUsers.GetByIDNoThrow(sPWorkflowEvent.RunAsUserId) == null)
									{
										ULS.SendTraceTag(3221395u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Declarative workflow may fail to start because it was trying to impersonate the workflow author, but that user does not exist on this site.");
									}
									if (item.IsDeclarative && sPWorkflowEvent.RunAsUserId == 1073741823 && !flag6 && !flag7)
									{
										ULS.SendTraceTag(1647933045u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Declarative workflows cannot automatically start if the triggering action was performed by System Account. Canceling workflow auto-start. List Id: {0}, Item Id: {1}, Workflow Association Id: {2}", properties.ListId.ToString(), properties.ListItemId.ToString(), item.Id.ToString());
									}
									else if (item.IsDeclarative && properties.OriginatingUserToken != null && properties.OriginatingUserToken.IsAppAccount)
									{
										ULS.SendTraceTag(2482177u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Declarative workflows cannot automatically start if the triggering action was performed by an App-Only request. Canceling workflow auto-start. List Id: {0}, Item Id: {1}, Workflow Association Id: {2}", properties.ListId.ToString(), properties.ListItemId.ToString(), item.Id.ToString());
									}
									else
									{
										try
										{
											flag4 = sPFile != null && sPFile.CheckOutType != SPFile.SPCheckOutType.None && sPFile.CheckedOutBy.ID != 1073741823 && sPFile.LockType == SPFile.SPLockType.None;
										}
										catch (DirectoryNotFoundException)
										{
										}
										catch
										{
											if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(usePropertyPathKillSwitch, "2/10/2017", "Use Property.Path"))
											{
												if (properties.BeforePath != null)
												{
													sPFile = superUserWeb.GetFile(properties.BeforePath);
												}
											}
											else if (properties.BeforeUrl != null)
											{
												sPFile = superUserWeb.GetFile(SPResourcePath.FromNonCanonicalUrl(properties.BeforeUrl));
											}
											flag4 = sPFile != null && sPFile.CheckOutType != SPFile.SPCheckOutType.None && sPFile.CheckedOutBy.ID != 1073741823 && sPFile.LockType == SPFile.SPLockType.None;
										}
										if (flag4)
										{
											runOptions = (SPWorkflowRunOptions)1030;
										}
										if (bCreate)
										{
											string text2 = sPListItem.Properties["WorkflowCreationPath"] as string;
											string value = item.Id.ToString() + ";";
											if (text2 != null && text2.Contains(value))
											{
												throw new SPException(SPResource.GetString("RecursiveWorkflowError"));
											}
										}
										else if (bChange)
										{
											string text3 = sPListItem.Properties["WorkflowChangePath"] as string;
											string value2 = item.Id.ToString() + ',' + sPListItem.GetValue("owshiddenversion").ToString() + ';';
											if (text3 != null && text3.Contains(value2))
											{
												throw new SPException(SPResource.GetString("RecursiveWorkflowError"));
											}
										}
										SPWorkflow sPWorkflow2 = workflowManager.StartWorkflowElev(sPListItem, item, utcNow, sPWorkflowEvent, runOptions);
										flag2 = sPWorkflow2.InternalState != SPWorkflowState.NotStarted;
									}
								}
								catch (Exception ex2)
								{
									if (!(ex2 is SPException { ErrorCode: -2130575205 }))
									{
										ULS.SendTraceTag(926049910u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "AutoStart Workflow: {0}", ex2.ToString());
									}
								}
							}
						}
						return;
					}
				}
				ULS.SendTraceTag(3540933u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "AutoStartWorkflow: Not auto-starting workflows on list {0}, item {1}, because the item is a workflow history item.", properties.ListId, properties.ListItemId);
			}
		});
		properties.Status = SPEventReceiverStatus.Continue;
	}

	private void DelayedStartWorkflow(SPItemEventProperties properties)
	{
		SPUtility.ValidateFormDigest();
		SPSecurity.RunWithSystemSiteAndWeb(properties, delegate(SPSite superUserSite, SPWeb superUserWeb)
		{
			SPWorkflowManager workflowManager = superUserWeb.Site.WorkflowManager;
			SPList sPList = superUserWeb.Lists[properties.ListId];
			SPListItem sPListItem = null;
			SPFile sPFile = null;
			if (sPListItem == null)
			{
				if (sPList.BaseType == SPBaseType.DocumentLibrary)
				{
					if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(usePropertyPathKillSwitch, "2/10/2017", "Use Property.Path"))
					{
						SPResourcePath path = ((properties.AfterPath == null) ? properties.BeforePath : properties.AfterPath);
						sPFile = superUserWeb.GetFile(path);
					}
					else
					{
						string url = ((properties.AfterUrl == null) ? properties.BeforeUrl : properties.AfterUrl);
						sPFile = superUserWeb.GetFile(SPResourcePath.FromNonCanonicalUrl(url));
					}
					sPListItem = sPFile.Item;
				}
				else
				{
					sPListItem = sPList.GetItemById(properties.ListItemId);
				}
			}
			if (sPListItem == null)
			{
				return;
			}
			sPListItem.EnsureWorkflowInformation(retrieveAssociations: true, retrieveWorkflows: false);
			SPWorkflowCollection sPWorkflowCollection = new SPWorkflowCollection(sPListItem, SPWorkflowState.NotStarted, SPWorkflowState.Locked);
			foreach (SPWorkflow item2 in sPWorkflowCollection)
			{
				if (item2.PendingEvents.Count <= 0)
				{
					try
					{
						SPWorkflowEvent item = new SPWorkflowEvent
						{
							IsActivation = true,
							RunAsUserId = item2.Author,
							EventType = typeof(ISharePointService).GUID,
							EventName = "OnWorkflowActivated",
							EventData = new object[3]
							{
								item2.ParentAssociation.AssociationData,
								null,
								item2.ParentAssociation.AssociationData
							}
						};
						workflowManager.RunWorkflowElev(item2, new Collection<SPWorkflowEvent> { item }, SPWorkflowRunOptionsInternal.Synchronous | SPWorkflowRunOptionsInternal.AllowThrottle);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(929456759u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "DelayedStart Workflow: {0}", ex.ToString());
					}
					finally
					{
						sPList.ShowWorkflowStatusFieldElev(item2.ParentAssociation);
					}
				}
			}
		});
	}
}
