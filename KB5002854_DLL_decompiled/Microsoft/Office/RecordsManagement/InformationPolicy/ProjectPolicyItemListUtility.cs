using System;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.PolicyFeatures;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.Office.RecordsManagement.InformationPolicy;

internal class ProjectPolicyItemListUtility
{
	internal static SPList GetProjectPolicyItemList(SPSite site)
	{
		CommonUtilities.ConfirmNotNull((object)site, "site");
		SPList list = null;
		EcmCommonUrls.TryGetList(site.RootWeb, EcmCommonUrls.Id.ProjectPolicyItemList, out list);
		return list;
	}

	internal static bool IsProjectPolicyItemList(SPList list)
	{
		CommonUtilities.ConfirmNotNull((object)list, "list");
		SPResourcePath serverRelativePath = EcmCommonUrls.GetServerRelativePath(list.ParentWeb, EcmCommonUrls.Id.ProjectPolicyItemList);
		return StringComparer.OrdinalIgnoreCase.Compare(SPResourcePath.GetDecodedUrlOrDefault(list.RootFolder.ServerRelativePath), SPResourcePath.GetDecodedUrlOrDefault(serverRelativePath)) == 0;
	}

	internal static SPList CreateProjectPolicyItemList(SPSite site)
	{
		CommonUtilities.ConfirmNotNull((object)site, "site");
		SPList val = null;
		RemoveProjectPolicyItemList(site);
		SPWeb rootWeb = site.RootWeb;
		SPListCollection lists = rootWeb.Lists;
		string url = EcmCommonUrls.GetUrl(rootWeb, EcmCommonUrls.Id.ProjectPolicyItemList);
		Guid customList = WssFeatureIds.CustomList;
		Guid guid = lists.Add("$Resources:dlccore,ProjectPolicyItemListName;", "$Resources:dlccore,ProjectPolicyItemListDescription;", url, customList.ToString("D"), 100, (string)null);
		val = site.RootWeb.Lists[guid];
		val.Hidden = true;
		val.ForceCheckout = false;
		val.EnableVersioning = false;
		val.EnableFolderCreation = false;
		val.NoCrawl = true;
		SPFieldCollection fields = val.Fields;
		fields.Add(ProjectPolicyFieldNames.ProjectWebGuid, (SPFieldType)14, true);
		Expiration.EnsureFieldIndexed(fields[ProjectPolicyFieldNames.ProjectWebGuid]);
		fields.Add(ProjectPolicyFieldNames.ProjectWebUrl, (SPFieldType)11, true);
		fields.Add(ProjectPolicyFieldNames.ProjectParentWebGuid, (SPFieldType)14, true);
		fields.Add(ProjectPolicyFieldNames.ProjectCreateDate, (SPFieldType)4, true);
		fields.Add(ProjectPolicyFieldNames.ProjectCloseDate, (SPFieldType)4, false);
		fields.Add(ProjectPolicyFieldNames.ProjectExpirationDate, (SPFieldType)4, false);
		fields.Add(ProjectPolicyFieldNames.ProjectIsClosed, (SPFieldType)8, true);
		fields.Add(ProjectPolicyFieldNames.ProjectNumberOfPostpone, (SPFieldType)1, false);
		fields.Add(ProjectPolicyFieldNames.ProjectTeamMailBoxId, (SPFieldType)2, false);
		fields.Add(ProjectPolicyFieldNames.ProjectTeamMailBoxWorkItemId, (SPFieldType)14, false);
		fields.Add(rootWeb.AvailableFields[FieldId.ExpirationDate]);
		Expiration.EnsureFieldIndexed(fields[FieldId.ExpirationDate]);
		val.Update();
		return val;
	}

	internal static void RemoveProjectPolicyItemList(SPSite site)
	{
		CommonUtilities.ConfirmNotNull((object)site, "site");
		SPList projectPolicyItemList = GetProjectPolicyItemList(site);
		if (projectPolicyItemList != null)
		{
			projectPolicyItemList.Delete();
		}
	}

	private static SPQuery GetSPQueryOnWebGuid(Guid webGuid)
	{
		SPQuery camlQuery = CamlHelper.GetCamlQuery((OperationType)1, ProjectPolicyFieldNames.ProjectWebGuid, (SPFieldType)14, webGuid.ToString(), (BuiltInOrderBy)3);
		camlQuery.RowLimit = 200u;
		return camlQuery;
	}

	internal static SPListItem GetProjectPolicyItemWithProjectWebGuid(SPList projectPolicyItemList, Guid projectWebGuid)
	{
		SPListItem result = null;
		CommonUtilities.ConfirmNotNull((object)projectPolicyItemList, "projectPolicyItemList");
		SPQuery sPQueryOnWebGuid = GetSPQueryOnWebGuid(projectWebGuid);
		SPListItemCollection items = projectPolicyItemList.GetItems(sPQueryOnWebGuid);
		if (((SPBaseCollection)items).Count > 0)
		{
			result = items[0];
			if (((SPBaseCollection)items).Count > 1)
			{
				for (int num = ((SPBaseCollection)items).Count - 1; num > 0; num--)
				{
					((SPItem)items[num]).Delete();
				}
			}
		}
		return result;
	}

	internal static SPListItem AddProjectPolicyItem(SPList projectPolicyItemList, SPWeb web, SPContentType ct)
	{
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		SPListItem val = null;
		CommonUtilities.ConfirmNotNull((object)projectPolicyItemList, "projectPolicyItemList");
		CommonUtilities.ConfirmNotNull((object)web, "web");
		val = GetProjectPolicyItemWithProjectWebGuid(projectPolicyItemList, web.ID);
		if (val == null)
		{
			val = projectPolicyItemList.AddItem();
		}
		if (projectPolicyItemList.ContentTypes[ct.Name] == null)
		{
			projectPolicyItemList.ContentTypes.Add(ct);
			projectPolicyItemList.Update();
		}
		val[SPBuiltInFieldId.ContentType] = ct.Name;
		((SPItem)val)[ProjectPolicyFieldNames.ProjectWebGuid] = web.ID;
		((SPItem)val)[ProjectPolicyFieldNames.ProjectWebUrl] = web.ServerRelativeUrl;
		((SPItem)val)[ProjectPolicyFieldNames.ProjectParentWebGuid] = web.ParentWebId;
		((SPItem)val)[ProjectPolicyFieldNames.ProjectIsClosed] = false;
		DateTime dateTime = web.RegionalSettings.TimeZone.UTCToLocalTime(web.Created);
		((SPItem)val)[ProjectPolicyFieldNames.ProjectCreateDate] = dateTime;
		((SPItem)val)[ProjectPolicyFieldNames.ProjectNumberOfPostpone] = 0;
		((SPItem)val)[ProjectPolicyFieldNames.ProjectCloseDate] = null;
		((SPItem)val)[ProjectPolicyFieldNames.ProjectExpirationDate] = null;
		ProjectPolicy projectPolicy = ProjectPolicy.GetProjectPolicy(ct);
		DateTime dateTime2 = DateTime.MinValue;
		DateTime dateTime3 = DateTime.MinValue;
		if (projectPolicy.CloseDeleteOption == ProjectClosureDeletionOption.Delete && projectPolicy.FieldNameOnDelete == ProjectPolicyFieldNames.ProjectCreateDate)
		{
			dateTime3 = ProjectPolicy.ComputeNextDate(dateTime, projectPolicy.NumberOfTimePeriodOnDelete, projectPolicy.TimePeriodOnDelete);
			((SPItem)val)[ProjectPolicyFieldNames.ProjectExpirationDate] = dateTime3;
		}
		if (projectPolicy.CloseDeleteOption == ProjectClosureDeletionOption.CloseDelete)
		{
			dateTime2 = ProjectPolicy.ComputeNextDate(dateTime, projectPolicy.NumberOfTimePeriodOnClose, projectPolicy.TimePeriodOnClose);
			((SPItem)val)[ProjectPolicyFieldNames.ProjectCloseDate] = dateTime2;
			dateTime3 = ProjectPolicy.ComputeNextDate(dateTime2, projectPolicy.NumberOfTimePeriodOnDelete, projectPolicy.TimePeriodOnDelete);
			((SPItem)val)[ProjectPolicyFieldNames.ProjectExpirationDate] = dateTime3;
		}
		string teamMailBoxId = string.Empty;
		ProjectPolicyTeamMailBoxActionTimerJobUtility.TryGetTeamMailBoxId(web, out teamMailBoxId);
		((SPItem)val)[ProjectPolicyFieldNames.ProjectTeamMailBoxId] = teamMailBoxId;
		((SPItem)val)[ProjectPolicyFieldNames.ProjectTeamMailBoxWorkItemId] = Guid.Empty;
		((SPItem)val).Update();
		ProjectPolicy.UpdateWebProperties(web, dateTime2, dateTime3, isClosed: false, projectPolicy.Name, ((object)projectPolicy.ContentTypeId/*cast due to .constrained prefix*/).ToString());
		ProjectPolicy.EnsureWebPropertiesIndexed(web);
		return val;
	}

	internal static Guid GetProjectWebGuidProperty(SPListItem item)
	{
		string input = ((SPItem)item)[ProjectPolicyFieldNames.ProjectWebGuid] as string;
		Guid result = Guid.Empty;
		if (!Guid.TryParse(input, out result))
		{
			result = Guid.Empty;
		}
		return result;
	}

	internal static string GetProjectWebUrlProperty(SPListItem item)
	{
		return CommonUtilities.GetUrlProperty((SPItem)(object)item, ProjectPolicyFieldNames.ProjectWebUrl);
	}

	internal static Guid GetProjectParentWebGuidProperty(SPListItem item)
	{
		string g = ((SPItem)item)[ProjectPolicyFieldNames.ProjectParentWebGuid] as string;
		return new Guid(g);
	}

	internal static DateTime GetProjectCreateDateProperty(SPListItem item)
	{
		object obj = ((SPItem)item)[ProjectPolicyFieldNames.ProjectCreateDate];
		return (DateTime)obj;
	}

	internal static DateTime? GetDateTimeFieldValue(SPListItem item, string fieldName)
	{
		DateTime? result = null;
		object obj = ((SPItem)item)[fieldName];
		if (obj != null)
		{
			result = (DateTime)obj;
		}
		return result;
	}

	internal static DateTime? GetProjectCloseDateProperty(SPListItem item)
	{
		return GetDateTimeFieldValue(item, ProjectPolicyFieldNames.ProjectCloseDate);
	}

	internal static DateTime? GetProjectExpirationDateProperty(SPListItem item)
	{
		return GetDateTimeFieldValue(item, ProjectPolicyFieldNames.ProjectExpirationDate);
	}

	internal static bool GetProjectIsClosedProperty(SPListItem item)
	{
		object obj = ((SPItem)item)[ProjectPolicyFieldNames.ProjectIsClosed];
		return (bool)obj;
	}

	internal static int GetProjectNumberOfPostpone(SPListItem item)
	{
		object obj = ((SPItem)item)[ProjectPolicyFieldNames.ProjectNumberOfPostpone];
		return (int)obj;
	}

	internal static string GetProjectTeamMailBoxId(SPListItem item)
	{
		return ((SPItem)item)[ProjectPolicyFieldNames.ProjectTeamMailBoxId] as string;
	}

	internal static Guid GetProjectTeamMailBoxWorkItemId(SPListItem item)
	{
		string g = ((SPItem)item)[ProjectPolicyFieldNames.ProjectTeamMailBoxWorkItemId] as string;
		return new Guid(g);
	}

	internal static void UpdateProjectPolicyItemOnProjectPolicyChange(SPWeb web, SPListItem item, ProjectPolicy projectPolicy)
	{
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		DateTime? projectCloseDateProperty = GetProjectCloseDateProperty(item);
		DateTime? projectExpirationDateProperty = GetProjectExpirationDateProperty(item);
		bool projectIsClosedProperty = GetProjectIsClosedProperty(item);
		int projectNumberOfPostpone = GetProjectNumberOfPostpone(item);
		DateTime projectCreateDateProperty = GetProjectCreateDateProperty(item);
		DateTime dateTime = (projectIsClosedProperty ? projectCloseDateProperty.Value : DateTime.MinValue);
		DateTime? dateTime2 = projectCloseDateProperty;
		DateTime? dateTime3 = projectExpirationDateProperty;
		if (projectPolicy.CloseDeleteOption == ProjectClosureDeletionOption.CloseDelete || projectPolicy.CloseDeleteOption == ProjectClosureDeletionOption.Workflow)
		{
			if (!projectIsClosedProperty)
			{
				dateTime = ProjectPolicy.ComputeNextDate(projectCreateDateProperty, projectPolicy.NumberOfTimePeriodOnClose, projectPolicy.TimePeriodOnClose);
				dateTime2 = dateTime;
				flag |= projectCloseDateProperty != dateTime2;
				((SPItem)item)[ProjectPolicyFieldNames.ProjectCloseDate] = dateTime2;
			}
			dateTime3 = ProjectPolicy.ComputeNextDate(dateTime, projectPolicy.NumberOfTimePeriodOnDelete, projectPolicy.TimePeriodOnDelete);
			flag |= projectExpirationDateProperty != dateTime3;
			((SPItem)item)[ProjectPolicyFieldNames.ProjectExpirationDate] = dateTime3;
		}
		else if (projectPolicy.CloseDeleteOption == ProjectClosureDeletionOption.Delete)
		{
			if (!projectIsClosedProperty)
			{
				dateTime2 = null;
				flag |= projectCloseDateProperty.HasValue;
				((SPItem)item)[ProjectPolicyFieldNames.ProjectCloseDate] = null;
			}
			dateTime3 = ((projectPolicy.FieldNameOnDelete == ProjectPolicyFieldNames.ProjectCreateDate) ? new DateTime?(ProjectPolicy.ComputeNextDate(projectCreateDateProperty, projectPolicy.NumberOfTimePeriodOnDelete, projectPolicy.TimePeriodOnDelete)) : ((!projectIsClosedProperty) ? ((DateTime?)null) : new DateTime?(ProjectPolicy.ComputeNextDate(dateTime, projectPolicy.NumberOfTimePeriodOnDelete, projectPolicy.TimePeriodOnDelete))));
			flag |= projectExpirationDateProperty != dateTime3;
			((SPItem)item)[ProjectPolicyFieldNames.ProjectExpirationDate] = dateTime3;
		}
		else
		{
			if (!projectIsClosedProperty)
			{
				dateTime2 = null;
				flag |= projectCloseDateProperty.HasValue;
				((SPItem)item)[ProjectPolicyFieldNames.ProjectCloseDate] = null;
			}
			dateTime3 = null;
			flag |= projectExpirationDateProperty.HasValue;
			((SPItem)item)[ProjectPolicyFieldNames.ProjectExpirationDate] = null;
		}
		if (projectNumberOfPostpone != 0)
		{
			((SPItem)item)[ProjectPolicyFieldNames.ProjectNumberOfPostpone] = 0;
			flag = true;
		}
		if (flag)
		{
			((SPItem)item).Update();
		}
		ProjectPolicy.UpdateWebProperties(web, (!dateTime2.HasValue) ? DateTime.MinValue : dateTime2.Value, (!dateTime3.HasValue) ? DateTime.MinValue : dateTime3.Value, projectIsClosedProperty, projectPolicy.Name, ((object)projectPolicy.ContentTypeId/*cast due to .constrained prefix*/).ToString());
	}

	internal static void UpdateProjectPolicyItemsOnProjectPolicyChange(SPSite site, ProjectPolicy projectPolicy)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		Guid siteId = site.ID;
		Guid siteSubscriptionId = ProjectPolicyTeamMailBoxActionTimerJobUtility.GetSiteSubscriptionId(site);
		SPList projectPolicyItemList = GetProjectPolicyItemList(site);
		SPContentTypeId ctid = projectPolicy.ContentTypeId;
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessListItems(projectPolicyItemList, delegate(SPListItem item)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			SPContentTypeId contentTypeId = item.ContentTypeId;
			if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(ctid))
			{
				Guid projectWebGuidProperty = GetProjectWebGuidProperty(item);
				try
				{
					SPWeb val = site.OpenWeb(projectWebGuidProperty);
					try
					{
						UpdateProjectPolicyItemOnProjectPolicyChange(val, item, projectPolicy);
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7222412u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Fail to update project policy item on web: {0}, site: {1}, tenant: {2}. Exception: {3}", projectWebGuidProperty.ToString(), siteId.ToString(), siteSubscriptionId.ToString(), ex);
				}
			}
		}, null);
	}

	internal static bool IsProjectPolicyInUse(SPList projectPolicyItemList, ProjectPolicy projectPolicy)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeId ctid = projectPolicy.ContentTypeId;
		bool isInUse = false;
		ContentIterator ci = new ContentIterator();
		ci.ProcessListItems(projectPolicyItemList, delegate(SPListItem item)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			SPContentTypeId contentTypeId = item.ContentTypeId;
			if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(ctid))
			{
				isInUse = true;
				ci.Cancel = true;
			}
		}, null);
		return isInUse;
	}

	internal static void CloseProjectItems(SPSite site, SPList projectPolicyItemList)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		ContentIterator contentIterator = new ContentIterator();
		DateTime now = DateTime.Now;
		Guid siteId = site.ID;
		Guid siteSubscriptionId = ProjectPolicyTeamMailBoxActionTimerJobUtility.GetSiteSubscriptionId(site);
		contentIterator.ProcessListItems(projectPolicyItemList, delegate(SPListItem item)
		{
			DateTime? projectCloseDateProperty = GetProjectCloseDateProperty(item);
			bool projectIsClosedProperty = GetProjectIsClosedProperty(item);
			Guid empty = Guid.Empty;
			if (projectCloseDateProperty.HasValue && DateTime.Compare(projectCloseDateProperty.Value, now) <= 0 && !projectIsClosedProperty)
			{
				((SPItem)item)[ProjectPolicyFieldNames.ProjectIsClosed] = true;
				empty = GetProjectWebGuidProperty(item);
				try
				{
					SPWeb val = site.OpenWeb(empty);
					try
					{
						string teamMailBoxId = string.Empty;
						if (ProjectPolicyTeamMailBoxActionTimerJobUtility.TryGetTeamMailBoxId(val, out teamMailBoxId))
						{
							string url = val.Url;
							string currentPayLoad = ProjectPolicyTeamMailBoxActionTimerJobUtility.TeamMailBoxIdToPayLoad(url, teamMailBoxId);
							ProjectPolicyTeamMailBoxActionWorkItem pptmbawi = new ProjectPolicyTeamMailBoxActionWorkItem(ProjectPolicyTeamMailBoxActionOption.CloseTeamMailBox, 0, empty, siteId, siteSubscriptionId, currentPayLoad);
							Guid guid = ProjectPolicyTeamMailBoxActionTimerJobUtility.SubmitTeamMailBoxWorkItem(site, pptmbawi);
							ULS.SendTraceTag(1385819u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Successfully submit a timer job with id {0} to close the Team Mail Box associated with the web at {1}.", guid, url);
							((SPItem)item)[ProjectPolicyFieldNames.ProjectTeamMailBoxWorkItemId] = guid;
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7222413u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Fail to get project team mailbox work item in web: {0}, site: {1}, tenant: {2}. Exception: {3}", empty.ToString(), siteId.ToString(), siteSubscriptionId.ToString(), ex);
					return;
				}
				((SPItem)item).Update();
				ULS.SendTraceTag(17149963u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Check if site {0} should be set to ReadOnly", site.Url);
				SPContentType contentType = item.ContentType;
				ProjectPolicy projectPolicy = ProjectPolicy.GetProjectPolicy(contentType);
				if (projectPolicy.CloseToReadOnly)
				{
					SPWeb val2 = site.OpenWeb(empty);
					try
					{
						if (val2.IsRootWeb)
						{
							ULS.SendTraceTag(17149964u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Locking site {0} to ReadOnly", site.Url);
							ProjectPolicy.LockSiteAsArchived(site);
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
			}
		}, null);
	}

	internal static void CloseProject(SPWeb web, SPListItem item)
	{
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected O, but got Unknown
		CodeToRun val = null;
		if (GetProjectIsClosedProperty(item))
		{
			return;
		}
		DateTime now = DateTime.Now;
		((SPItem)item)[ProjectPolicyFieldNames.ProjectCloseDate] = now;
		((SPItem)item)[ProjectPolicyFieldNames.ProjectIsClosed] = true;
		SPContentType contentType = item.ContentType;
		ProjectPolicy projectPolicy = ProjectPolicy.GetProjectPolicy(contentType);
		DateTime dateTime = DateTime.MaxValue;
		int projectNumberOfPostpone = GetProjectNumberOfPostpone(item);
		if (projectPolicy.CloseDeleteOption != ProjectClosureDeletionOption.NoCloseDelete && projectPolicy.FieldNameOnDelete == ProjectPolicyFieldNames.ProjectCloseDate && projectNumberOfPostpone == 0)
		{
			dateTime = ProjectPolicy.ComputeNextDate(now, projectPolicy.NumberOfTimePeriodOnDelete, projectPolicy.TimePeriodOnDelete);
			((SPItem)item)[ProjectPolicyFieldNames.ProjectExpirationDate] = dateTime;
		}
		string teamMailBoxId = string.Empty;
		if (ProjectPolicyTeamMailBoxActionTimerJobUtility.TryGetTeamMailBoxId(web, out teamMailBoxId))
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CloseSiteMailbox", TaggingUtilities.ReserveTag(21630984u), TaggingUtilities.ReserveTag(21630985u), TaggingUtilities.ReserveTag(21630986u), (SPLogType)0);
			SPSite site = web.Site;
			Guid iD = site.ID;
			Guid iD2 = web.ID;
			string url = web.Url;
			Guid siteSubscriptionId = ProjectPolicyTeamMailBoxActionTimerJobUtility.GetSiteSubscriptionId(site);
			string currentPayLoad = ProjectPolicyTeamMailBoxActionTimerJobUtility.TeamMailBoxIdToPayLoad(url, teamMailBoxId);
			ProjectPolicyTeamMailBoxActionWorkItem pptmbawi = new ProjectPolicyTeamMailBoxActionWorkItem(ProjectPolicyTeamMailBoxActionOption.CloseTeamMailBox, 0, iD2, iD, siteSubscriptionId, currentPayLoad);
			Guid guid = ProjectPolicyTeamMailBoxActionTimerJobUtility.SubmitTeamMailBoxWorkItemInElevatedMode(iD, pptmbawi);
			ULS.SendTraceTag(1385820u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Successfully submit a timer job with id {0} to close the Team Mail Box associated with the web at {1}.", guid, url);
			sPReliabilityMonitor.Success();
			((SPItem)item)[ProjectPolicyFieldNames.ProjectTeamMailBoxWorkItemId] = guid;
		}
		SPWeb rootWeb = web.Site.RootWeb;
		if (val == null)
		{
			val = (CodeToRun)delegate
			{
				((SPItem)item).Update();
			};
		}
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(rootWeb, val);
		ProjectPolicy.UpdateWebProperties(web, now, dateTime, isClosed: true);
		if (projectPolicy.CloseToReadOnly && web.IsRootWeb)
		{
			ProjectPolicy.LockSiteAsArchived(web.Site);
		}
	}

	internal static void OpenProject(SPWeb web, SPListItem item)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Expected O, but got Unknown
		if (!GetProjectIsClosedProperty(item))
		{
			return;
		}
		CodeToRun val = null;
		SPContentType contentType = item.ContentType;
		ProjectPolicy projectPolicy = ProjectPolicy.GetProjectPolicy(contentType);
		SPSite val2 = null;
		SPWeb val3 = null;
		SPListItem currentItem = null;
		bool flag = false;
		try
		{
			if (projectPolicy.CloseToReadOnly && web.IsRootWeb && web.Site.Archived)
			{
				ProjectPolicy.UnlockArchivedSite(web.Site);
				flag = true;
			}
			if (flag)
			{
				val2 = new SPSite(web.Site.ID);
				val3 = val2.OpenWeb(web.ID);
				SPList projectPolicyItemList = GetProjectPolicyItemList(val2);
				currentItem = GetProjectPolicyItemWithProjectWebGuid(projectPolicyItemList, val3.ID);
			}
			else
			{
				val3 = web;
				currentItem = item;
			}
			((SPItem)currentItem)[ProjectPolicyFieldNames.ProjectCloseDate] = null;
			((SPItem)currentItem)[ProjectPolicyFieldNames.ProjectIsClosed] = false;
			DateTime deleteDate = DateTime.MaxValue;
			if (projectPolicy.CloseDeleteOption != ProjectClosureDeletionOption.NoCloseDelete && projectPolicy.FieldNameOnDelete == ProjectPolicyFieldNames.ProjectCloseDate)
			{
				deleteDate = DateTime.MinValue;
				((SPItem)currentItem)[ProjectPolicyFieldNames.ProjectExpirationDate] = null;
				((SPItem)currentItem)[ProjectPolicyFieldNames.ProjectNumberOfPostpone] = 0;
			}
			Expiration.ClearRetentionInformation(currentItem);
			string teamMailBoxId = string.Empty;
			if (ProjectPolicyTeamMailBoxActionTimerJobUtility.TryGetTeamMailBoxId(val3, out teamMailBoxId))
			{
				using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("OpenSiteMailbox", TaggingUtilities.ReserveTag(21630987u), TaggingUtilities.ReserveTag(21630988u), TaggingUtilities.ReserveTag(21630989u), (SPLogType)0);
				SPSite site = val3.Site;
				Guid iD = site.ID;
				Guid iD2 = val3.ID;
				string url = val3.Url;
				Guid siteSubscriptionId = ProjectPolicyTeamMailBoxActionTimerJobUtility.GetSiteSubscriptionId(site);
				string currentPayLoad = ProjectPolicyTeamMailBoxActionTimerJobUtility.TeamMailBoxIdToPayLoad(url, teamMailBoxId);
				ProjectPolicyTeamMailBoxActionWorkItem pptmbawi = new ProjectPolicyTeamMailBoxActionWorkItem(ProjectPolicyTeamMailBoxActionOption.OpenTeamMailBox, 0, iD2, iD, siteSubscriptionId, currentPayLoad);
				Guid guid = ProjectPolicyTeamMailBoxActionTimerJobUtility.SubmitTeamMailBoxWorkItemInElevatedMode(iD, pptmbawi);
				ULS.SendTraceTag(1385821u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Successfully submit a timer job with id {0} to open the Team Mail Box associated with the web at {1}.", guid, url);
				sPReliabilityMonitor.Success();
				((SPItem)currentItem)[ProjectPolicyFieldNames.ProjectTeamMailBoxWorkItemId] = guid;
			}
			SPWeb rootWeb = val3.Site.RootWeb;
			if (val == null)
			{
				val = (CodeToRun)delegate
				{
					((SPItem)currentItem).Update();
				};
			}
			CmsSecurityUtilities.RunWithAllowUnsafeUpdates(rootWeb, val);
			ProjectPolicy.UpdateWebProperties(val3, DateTime.MinValue, deleteDate, isClosed: false);
		}
		finally
		{
			if (flag)
			{
				if (val3 != null)
				{
					val3.Close();
				}
				if (val2 != null)
				{
					val2.Close();
				}
			}
		}
	}

	internal static void PostponeProject(SPWeb web, SPListItem item)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected O, but got Unknown
		DateTime? projectExpirationDateProperty = GetProjectExpirationDateProperty(item);
		if (!projectExpirationDateProperty.HasValue)
		{
			return;
		}
		CodeToRun val = null;
		SPContentType contentType = item.ContentType;
		ProjectPolicy projectPolicy = ProjectPolicy.GetProjectPolicy(contentType);
		SPSite val2 = null;
		SPWeb val3 = null;
		SPListItem currentItem = null;
		bool flag = false;
		try
		{
			if (projectPolicy.CloseToReadOnly && web.IsRootWeb && web.Site.Archived)
			{
				ProjectPolicy.UnlockArchivedSite(web.Site);
				flag = true;
			}
			if (flag)
			{
				val2 = new SPSite(web.Site.ID);
				val3 = val2.OpenWeb(web.ID);
				SPList projectPolicyItemList = GetProjectPolicyItemList(val2);
				currentItem = GetProjectPolicyItemWithProjectWebGuid(projectPolicyItemList, val3.ID);
			}
			else
			{
				val3 = web;
				currentItem = item;
			}
			DateTime dateTime = ProjectPolicy.ComputeNextDate(projectExpirationDateProperty.Value, projectPolicy.NumberOfTimePeriodOnPostpone, projectPolicy.TimePeriodOnPostpone);
			bool projectIsClosedProperty = GetProjectIsClosedProperty(currentItem);
			int projectNumberOfPostpone = GetProjectNumberOfPostpone(currentItem);
			((SPItem)currentItem)[ProjectPolicyFieldNames.ProjectExpirationDate] = dateTime;
			((SPItem)currentItem)[ProjectPolicyFieldNames.ProjectNumberOfPostpone] = projectNumberOfPostpone + 1;
			SPWeb rootWeb = val3.Site.RootWeb;
			if (val == null)
			{
				val = (CodeToRun)delegate
				{
					((SPItem)currentItem).Update();
				};
			}
			CmsSecurityUtilities.RunWithAllowUnsafeUpdates(rootWeb, val);
			ProjectPolicy.UpdateWebProperties(val3, DateTime.MaxValue, dateTime, projectIsClosedProperty);
			if (flag)
			{
				ProjectPolicy.LockSiteAsArchived(val2);
			}
		}
		finally
		{
			if (flag)
			{
				if (val3 != null)
				{
					val3.Close();
				}
				if (val2 != null)
				{
					val2.Close();
				}
			}
		}
	}
}
