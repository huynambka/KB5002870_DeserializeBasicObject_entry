using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Calendars;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Resources;
using Microsoft.Office.Project.DataEdit.SummaryResourceAssignments;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Generated;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ResourcePlan : ResourcePlanBase
{
	public ResourcePlan(IPlatformContext context)
		: base(context)
	{
	}

	public override void CheckOutResourcePlans(Guid[] projectUids)
	{
		_context.Error.SendTraceTag(947153002u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start checkout of resource plans '{0}' by resource '{1}'.", new object[2]
		{
			PSDBUtility.GuidArrayToCommaDelimitedString(projectUids),
			_context.ResId
		}));
		if (!CheckIfResourcePlansAreSupported())
		{
			return;
		}
		if (!_context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ViewResourcePlan))
		{
			_context.Error.AddGeneralErrorTag(959788921u, ULSCat.msoulscat_PS_ProjectOperations, "CheckOutResourcePlans requires ViewResourcePlan global permission", PSErrorID.GeneralSecurityAccessDenied);
			return;
		}
		if (projectUids == null || projectUids.Length == 0)
		{
			_context.Error.AddGeneralErrorTag(947153003u, ULSCat.msoulscat_PS_ProjectOperations, "projectUids", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		for (int i = 0; i < projectUids.Length; i++)
		{
			if (!HasProjectPermission(projectUids[i], PSSecurityCategoryPermission.ManageResourcePlan))
			{
				return;
			}
			if (projectUids[i].Equals(Guid.Empty))
			{
				_context.Error.AddArrayItemErrorTag(947153004u, ULSCat.msoulscat_PS_ProjectOperations, projectUids[i], "projectUids", PSErrorID.GeneralItemDoesNotExist);
				return;
			}
		}
		if (!_context.Error.HasErrors)
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)234, (ProjectEntity)18, (ProjectAction)5);
			base.CheckOutResourcePlans(projectUids);
		}
		_context.Error.SendTraceTag(947153005u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End checkout of resource plans '{0}' by resource '{1}'.", new object[2]
		{
			PSDBUtility.GuidArrayToCommaDelimitedString(projectUids),
			_context.ResId
		}));
	}

	public void QueueCheckInResourcePlans(Guid[] projectUids, bool force, Guid[] jobUids)
	{
		_context.Error.SendTraceTag(947153006u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start {1} checkin of resource plans '{0}' by resource '{2}'.", new object[3]
		{
			PSDBUtility.GuidArrayToCommaDelimitedString(projectUids),
			force ? "force" : "",
			_context.ResId
		}));
		if (!CheckIfResourcePlansAreSupported())
		{
			return;
		}
		if (!_context.Security.AccessCheckGlobalAnyOf(new Guid[2]
		{
			PSSecurityGlobalPermission.ManageCheckIns,
			PSSecurityGlobalPermission.ViewResourcePlan
		}))
		{
			_context.Error.AddGeneralErrorTag(959788922u, ULSCat.msoulscat_PS_ProjectOperations, "QueueCheckInResourcePlans permission denied", PSErrorID.GeneralSecurityAccessDenied);
		}
		else
		{
			if (!CanCheckinResourcePlans(projectUids, force))
			{
				return;
			}
			if (projectUids == null)
			{
				_context.Error.AddGeneralErrorTag(947153007u, ULSCat.msoulscat_PS_ProjectOperations, "projectUids", PSErrorID.GeneralParameterCannotBeNull);
				return;
			}
			if (jobUids == null)
			{
				_context.Error.AddGeneralErrorTag(947350836u, ULSCat.msoulscat_PS_ProjectOperations, "jobUids", PSErrorID.GeneralParameterCannotBeNull);
				return;
			}
			if (projectUids.Length != jobUids.Length)
			{
				_context.Error.AddGeneralErrorTag(947153008u, ULSCat.msoulscat_PS_ProjectOperations, "jobUids", PSErrorID.ResourcePlanMismatchedJobList);
				return;
			}
			for (int i = 0; i < projectUids.Length; i++)
			{
				if (projectUids[i].Equals(Guid.Empty))
				{
					_context.Error.AddArrayItemErrorTag(947153009u, ULSCat.msoulscat_PS_ProjectOperations, projectUids[i], "projectUids", PSErrorID.GeneralSecurityAccessDenied);
				}
			}
			if (_context.Error.HasErrors)
			{
				return;
			}
			QueueSystem queueSystem = new QueueSystem(_context);
			for (int j = 0; j < projectUids.Length; j++)
			{
				try
				{
					Sender queueSender = queueSystem.GetQueueSender();
					queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ResourcePlanCheckIn, QueueConstants.QueueMsgPriority.StandardPriority, projectUids[j], jobUids[j]);
					queueSender.Send(new ResourcePlanCheckInMessage(projectUids[j], force));
					queueSender.EndMessageGroup();
				}
				catch (CorrelationBlockedException)
				{
					return;
				}
			}
			_context.Error.SendTraceTag(947153010u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End {1} checkin of resource plans '{0}' by resource '{2}'.", new object[3]
			{
				PSDBUtility.GuidArrayToCommaDelimitedString(projectUids),
				force ? "force" : "",
				_context.ResId
			}));
		}
	}

	public void QueueCreateResourcePlan(Guid projectUid, ResourcePlanDataSet rpds, bool timephasedFTE, bool autoCheckIn, Guid jobUid)
	{
		_context.Error.SendTraceTag(959805290u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start QueueCreateResourcePlan on project '{0}' by resource '{1}'.", new object[2] { projectUid, _context.ResId }));
		if (!CheckIfResourcePlansAreSupported())
		{
			return;
		}
		if (rpds == null)
		{
			_context.Error.AddGeneralErrorTag(947350837u, ULSCat.msoulscat_PS_ProjectOperations, "rpds", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		if (ReadResourcePlanStatus(projectUid) != Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus.Absent)
		{
			_context.Error.AddGeneralErrorTag(947153011u, ULSCat.msoulscat_PS_ProjectOperations, "projectUid", PSErrorID.ResourcePlanAlreadyExists);
		}
		Validation.CheckDataRowStatesForCreate(rpds, _context);
		if (!_context.Error.HasErrors)
		{
			QueueModifyResourcePlan(projectUid, rpds, timephasedFTE, autoCheckIn, jobUid);
		}
	}

	public ResourcePlanDataSet ReadResourcePlan(string xmlFilter, Guid projectUid, DateTime startDate, DateTime endDate, short timeScale, bool timephasedFTE, bool autoCheckOut)
	{
		_context.Error.SendTraceTag(959805291u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start ReadResourcePlan on project '{0}' by resource '{1}'.", new object[2] { projectUid, _context.ResId }));
		if (!_context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ViewResourcePlan))
		{
			_context.Error.AddGeneralErrorTag(959789153u, ULSCat.msoulscat_PS_ProjectOperations, "ReadResourcePlan requires ViewResourcePlan global permission", PSErrorID.GeneralSecurityAccessDenied);
			return null;
		}
		if (!HasProjectPermission(projectUid, PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter))
		{
			return null;
		}
		if (!Enum.IsDefined(typeof(TimeScaleClass.TimeScale), timeScale))
		{
			_context.Error.AddGeneralErrorTag(947153012u, ULSCat.msoulscat_PS_ProjectOperations, "timeScale", PSErrorID.ResourcePlanInvalidTimescale);
		}
		if (startDate < WinConst.s_min_availibility_date || startDate > WinConst.s_max_availibility_date)
		{
			_context.Error.AddGeneralErrorTag(959789154u, ULSCat.msoulscat_PS_ProjectOperations, "startDate", PSErrorID.GeneralDateNotValid);
		}
		if (endDate < WinConst.s_min_availibility_date || endDate > WinConst.s_max_availibility_date)
		{
			_context.Error.AddGeneralErrorTag(959789155u, ULSCat.msoulscat_PS_ProjectOperations, "endDate", PSErrorID.GeneralDateNotValid);
		}
		if (startDate > endDate)
		{
			_context.Error.AddGeneralErrorTag(859388016u, ULSCat.msoulscat_PS_ProjectOperations, "endDate", PSErrorID.GeneralDateNotValid);
		}
		if (_context.Error.HasErrors)
		{
			return null;
		}
		startDate = startDate.Date;
		endDate = endDate.Date.AddDays(1.0);
		SvrDataEditSRA svrDataEditSRA = new SvrDataEditSRA(_context, DataStoreEnum.WorkingStore, clearErrors: false);
		ResourcePlanDataSet resourcePlanDataSet = new ResourcePlanDataSet();
		if (!string.IsNullOrEmpty(xmlFilter))
		{
			Filter filter = CreateResourcePlanFilter(xmlFilter);
			if (_context.Error.HasErrors)
			{
				return null;
			}
			List<string> list = new List<string>();
			bool flag = false;
			foreach (Filter.FieldBase field in filter.Fields)
			{
				list.Add(Filter.FieldBase.FormatFieldName(field.TableName, field.FieldName));
				if (field.TableName == resourcePlanDataSet.PlanAssignmentCustomFields.TableName)
				{
					flag = true;
				}
			}
			if (!list.Contains(Filter.FieldBase.FormatFieldName(resourcePlanDataSet.PlanResources.TableName, "RES_NAME")))
			{
				filter.Fields.Add(new Filter.Field(resourcePlanDataSet.PlanResources.TableName, "RES_NAME"));
			}
			if (!list.Contains(Filter.FieldBase.FormatFieldName(resourcePlanDataSet.PlanResources.TableName, "ASSN_BOOKING_TYPE")))
			{
				filter.Fields.Add(new Filter.Field(resourcePlanDataSet.PlanResources.TableName, "ASSN_BOOKING_TYPE"));
			}
			if (!list.Contains(Filter.FieldBase.FormatFieldName(resourcePlanDataSet.PlanResources.TableName, "PROJ_UID")))
			{
				filter.Fields.Add(new Filter.Field(resourcePlanDataSet.PlanResources.TableName, "PROJ_UID"));
			}
			if (!list.Contains(Filter.FieldBase.FormatFieldName(resourcePlanDataSet.PlanResources.TableName, "ASSN_UID")))
			{
				filter.Fields.Add(new Filter.Field(resourcePlanDataSet.PlanResources.TableName, "ASSN_UID"));
			}
			if (flag)
			{
				foreach (DataColumn column in resourcePlanDataSet.PlanAssignmentCustomFields.Columns)
				{
					if (!list.Contains(Filter.FieldBase.FormatFieldName(resourcePlanDataSet.PlanAssignmentCustomFields.TableName, column.ColumnName)))
					{
						filter.Fields.Add(new Filter.Field(resourcePlanDataSet.PlanAssignmentCustomFields.TableName, column.ColumnName));
					}
				}
			}
			resourcePlanDataSet = new ResourcePlanDataSet();
			resourcePlanDataSet.PlanResources.ASSN_UIDColumn.ExtendedProperties.Add("Keep", true);
			resourcePlanDataSet.Utilization.ExtendedProperties.Add("Keep", true);
			foreach (DataColumn column2 in resourcePlanDataSet.Utilization.Columns)
			{
				column2.ExtendedProperties.Add("Keep", true);
			}
			resourcePlanDataSet.Dates.ExtendedProperties.Add("Keep", true);
			foreach (DataColumn column3 in resourcePlanDataSet.Dates.Columns)
			{
				column3.ExtendedProperties.Add("Keep", true);
			}
			if (list.Contains(Filter.FieldBase.FormatFieldName(resourcePlanDataSet.PlanResources.TableName, "HAS_RESPLAN_ASSN")))
			{
				resourcePlanDataSet.PlanResources.Columns.Add("HAS_RESPLAN_ASSN", typeof(bool));
			}
			new Resource(_context).AddFakeResourceColumns(resourcePlanDataSet.PlanResources, filter);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add(resourcePlanDataSet.PlanResources.TableName, FilterDal.ResourcePlanResourceViewQuery.ViewName);
			dictionary.Add(resourcePlanDataSet.PlanAssignmentCustomFields.TableName, FilterDal.ResourcePlanAssignmentCustomFieldsViewQuery.ViewName);
			try
			{
				_context.Error.SendTraceTag(959805292u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Start FilterDal.FillDataSet for ReadResourcePlan");
				DataStoreEnum store = DataStoreEnum.PublishedStore;
				using FilterDal.QueryState queryState = new FilterDal.QueryState(store, resourcePlanDataSet, filter, resourcePlanDataSet.PlanAssignmentCustomFields.TableName, dictionary, null, _context.EncodedClaims, _context.ResId, _context.Dal);
				queryState.PermUid = PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter;
				queryState.EntityUids = projectUid.ToString(string.Empty, CultureInfo.InvariantCulture);
				queryState.Factory.AddQueryTemplate(FilterDal.ResourcePlanResourceViewQuery.CreateInstance(store, _context.Dal));
				queryState.Factory.AddQueryTemplate(FilterDal.ResourcePlanAssignmentCustomFieldsViewQuery.CreateInstance(store, _context.Dal));
				FilterDal filterDal = new FilterDal(_context.Dal, store);
				filterDal.FillDataSet(queryState);
			}
			catch (ArgumentException ex)
			{
				_context.Error.AddGeneralErrorTag(947153013u, ULSCat.msoulscat_PS_ProjectOperations, ex.Message, PSErrorID.ResourcePlanFilterInvalid);
				return null;
			}
		}
		else
		{
			Guid[] array = svrDataEditSRA.ReadResourcesInResourcePlan(projectUid);
			if (array == null)
			{
				array = new Guid[1] { Guid.Empty };
			}
			ResourcePlanDal resourcePlanDal = new ResourcePlanDal(_context.Dal, DataStoreEnum.PublishedStore);
			_context.Error.SendTraceTag(959805293u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Start ReadResourcePlanTyped on published db dal");
			resourcePlanDataSet = resourcePlanDal.ReadResourcePlan(projectUid, array.ToSet(), _context.ResId, PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter);
		}
		svrDataEditSRA.AddTimephasedDataToResourcePlansDS(projectUid, resourcePlanDataSet, startDate, endDate, timeScale, timephasedFTE);
		if (autoCheckOut)
		{
			base.CheckOutResourcePlans(new Guid[1] { projectUid });
		}
		_context.Error.SendTraceTag(959805294u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End ReadResourcePlan on project '{0}' by resource '{1}'.", new object[2] { projectUid, _context.ResId }));
		return resourcePlanDataSet;
	}

	public void QueueUpdateResourcePlan(Guid projectUid, ResourcePlanDataSet rpds, bool timephasedFTE, bool autoCheckIn, Guid jobUid)
	{
		_context.Error.SendTraceTag(959805295u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start QueueUpdateResourcePlan on project '{0}' by resource '{1}'.", new object[2] { projectUid, _context.ResId }));
		if (CheckIfResourcePlansAreSupported())
		{
			QueueModifyResourcePlan(projectUid, rpds, timephasedFTE, autoCheckIn, jobUid);
		}
	}

	public void QueueDeleteResourcePlan(Guid[] projectUids, Guid[] jobUids)
	{
		_context.Error.SendTraceTag(947153014u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start deletion of resource plans '{0}' by resource '{1}'.", new object[2]
		{
			PSDBUtility.GuidArrayToCommaDelimitedString(projectUids),
			_context.ResId
		}));
		if (!CheckIfResourcePlansAreSupported())
		{
			return;
		}
		if (projectUids == null)
		{
			_context.Error.AddGeneralErrorTag(947153015u, ULSCat.msoulscat_PS_ProjectOperations, "array", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		if (jobUids == null)
		{
			_context.Error.AddGeneralErrorTag(959789156u, ULSCat.msoulscat_PS_ProjectOperations, "jobUids", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		if (projectUids.Length != jobUids.Length)
		{
			_context.Error.AddGeneralErrorTag(959789157u, ULSCat.msoulscat_PS_ProjectOperations, "jobUids", PSErrorID.ResourcePlanMismatchedJobList);
			return;
		}
		for (int i = 0; i < projectUids.Length; i++)
		{
			if (projectUids[i].Equals(Guid.Empty))
			{
				_context.Error.AddArrayItemErrorTag(947153016u, ULSCat.msoulscat_PS_ProjectOperations, projectUids[i], "projectUids", PSErrorID.GeneralSecurityAccessDenied);
			}
		}
		if (_context.Error.HasErrors)
		{
			return;
		}
		QueueSystem queueSystem = new QueueSystem(_context);
		for (int j = 0; j < projectUids.Length; j++)
		{
			try
			{
				if (HasProjectPermission(projectUids[j], PSSecurityCategoryPermission.ManageResourcePlan))
				{
					int count = _context.Error.Count;
					ValidateResourcePlanIsCheckedOut(projectUids[j]);
					if (count == _context.Error.Count)
					{
						Sender queueSender = queueSystem.GetQueueSender();
						queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ResourcePlanDelete, QueueConstants.QueueMsgPriority.StandardPriority, projectUids[j], jobUids[j]);
						queueSender.Send(new ResourcePlanDeleteMessage(projectUids[j]));
						queueSender.Send(new UpdateSRAMessage(projectUids[j]));
						queueSender.EndMessageGroup();
					}
				}
			}
			catch (CorrelationBlockedException)
			{
				break;
			}
		}
	}

	public void QueuePublishResourcePlan(Guid projectUid, Guid jobUid)
	{
		_context.Error.SendTraceTag(959805296u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start QueuePublishResourcePlan on project '{0}' by resource '{1}'.", new object[2] { projectUid, _context.ResId }));
		if (!CheckIfResourcePlansAreSupported() || !HasProjectPermission(projectUid, PSSecurityCategoryPermission.ManageResourcePlan))
		{
			return;
		}
		Project project = new Project(_context);
		if (project.GetProjectIsPublished(projectUid) != 1)
		{
			_context.Error.AddGeneralErrorTag(946106478u, ULSCat.msoulscat_PS_ProjectOperations, "All project data must be published before publishing resource plan", PSErrorID.ResourcePlanProjectPublishIncomplete);
			return;
		}
		ValidateResourcePlanIsCheckedOut(projectUid);
		if (_context.Error.HasErrors)
		{
			return;
		}
		try
		{
			QueueSystem queueSystem = new QueueSystem(_context);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ResourcePlanPublish, QueueConstants.QueueMsgPriority.StandardPriority, projectUid, jobUid);
			queueSender.Send(new ResourcePlanPrePublishEventMessage(projectUid));
			queueSender.Send(new GetPublishRevCounterResourcePlanMessage(projectUid));
			int value = 0;
			_context.Dal.Operational.ResourcePlan.PublishResourcePlan(projectUid, 0, 0, 1, ref value, out var _);
			for (int i = 0; i < value; i++)
			{
				queueSender.Send(new ResourcePlanPublishMessage(i));
			}
			queueSender.Send(new ResourcePlanPostPublishEventMessage(projectUid));
			if (!Engagement.IsResourceEngagementsFeatureEnabled(_context))
			{
				queueSender.Send(new SpawnRDSMessage(new JobTicket(PSUtility.NewSequentialUid(), _context.TrackingId, projectUid), ReportingProjectPublishType.ResourcePlanPublish));
			}
			queueSender.Send(new UpdateSRAMessage(projectUid));
			queueSender.EndMessageGroup();
		}
		catch (CorrelationBlockedException)
		{
		}
	}

	public Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus ReadResourcePlanStatus(Guid projectUid)
	{
		_context.Error.SendTraceTag(959805297u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start ReadResourcePlanStatus on project '{0}' by resource '{1}'.", new object[2] { projectUid, _context.ResId }));
		if (!CheckIfResourcePlansAreSupported())
		{
			return Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus.Absent;
		}
		if (!_context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ViewResourcePlan))
		{
			_context.Error.AddGeneralErrorTag(959789158u, ULSCat.msoulscat_PS_ProjectOperations, "ReadResourcePlanStatus requires ViewResourcePlan global permission", PSErrorID.GeneralSecurityAccessDenied);
			return Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus.Absent;
		}
		ResourcePlanDal resourcePlanDal = new ResourcePlanDal(_context.Dal, DataStoreEnum.WorkingStore);
		Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus resPlanStatus = resourcePlanDal.ReadResourcePlanStatus(projectUid);
		if (resPlanStatus == Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus.Absent && !_context.Dal.Operational.Project.CheckProjectExists(projectUid) && !_context.Dal.Working.Project.CheckProjectExists(projectUid))
		{
			_context.Error.AddGeneralErrorTag(959789159u, ULSCat.msoulscat_PS_ProjectOperations, "projectUid", PSErrorID.GeneralSecurityAccessDenied);
		}
		return resPlanStatus;
	}

	public ResourcePlanDataSet GetResourcesInPlan(Guid projectUid)
	{
		_context.Error.SendTraceTag(959805300u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start GetResourcesInPlan on project '{0}' by resource '{1}'.", new object[2] { projectUid, _context.ResId }));
		if (!_context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ViewResourcePlan))
		{
			_context.Error.AddGeneralErrorTag(959789162u, ULSCat.msoulscat_PS_ProjectOperations, "GetResourcesInPlan requires ViewResourcePlan global permission", PSErrorID.GeneralSecurityAccessDenied);
			return null;
		}
		if (!HasProjectPermission(projectUid, PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter))
		{
			return null;
		}
		SvrDataEditSRA svrDataEditSRA = new SvrDataEditSRA(_context, DataStoreEnum.WorkingStore, clearErrors: false);
		Guid[] array = svrDataEditSRA.ReadResourcesInResourcePlan(projectUid);
		if (array == null)
		{
			array = new Guid[1] { Guid.Empty };
		}
		ResourcePlanDal resourcePlanDal = new ResourcePlanDal(_context.Dal, DataStoreEnum.PublishedStore);
		return resourcePlanDal.ReadResourcePlan(projectUid, array.ToSet(), _context.ResId, PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter);
	}

	public string UpdateResourcePlan(string newResourcesJson, string removedResourcesJson, Guid projUid)
	{
		PSUtility.DeserializeObjectFromJson<Guid[]>(newResourcesJson, null, out var createdObject);
		PSUtility.DeserializeObjectFromJson<Guid[]>(removedResourcesJson, null, out var createdObject2);
		HashSet<Guid> removedResourcesHash = new HashSet<Guid>(createdObject2);
		Filter filter = new Filter();
		string tableName = (filter.FilterTableName = "PlanResources");
		filter.Fields.Add(new Filter.Field(tableName, "RES_UID"));
		filter.Fields.Add(new Filter.Field(tableName, "RES_NAME"));
		filter.Fields.Add(new Filter.Field(tableName, "RES_TYPE"));
		filter.Fields.Add(new Filter.Field(tableName, "HAS_RESPLAN_ASSN"));
		DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
		ResourcePlanDataSet resourcePlanDataSet = ReadResourcePlan(filter.GetXml(), projUid, currentDateTime, currentDateTime, 3, timephasedFTE: false, autoCheckOut: false);
		(from row in resourcePlanDataSet.PlanResources.Rows.OfType<ResourcePlanDataSet.PlanResourcesRow>()
			where removedResourcesHash.Contains(row.RES_UID)
			select row).Apply(delegate(ResourcePlanDataSet.PlanResourcesRow row)
		{
			row.Delete();
		});
		Guid[] array = createdObject;
		foreach (Guid guid in array)
		{
			if (resourcePlanDataSet.PlanResources.FindByRES_UIDPROJ_UID(guid, projUid) == null)
			{
				ResourcePlanDataSet.PlanResourcesRow planResourcesRow = resourcePlanDataSet.PlanResources.NewPlanResourcesRow();
				planResourcesRow.RES_UID = guid;
				planResourcesRow.PROJ_UID = projUid;
				try
				{
					planResourcesRow.ASSN_BOOKING_TYPE = (byte)new Resource(_context).ReadResource(guid).Resources[0].RES_BOOKING_TYPE;
				}
				catch (InvalidCastException)
				{
					planResourcesRow.ASSN_BOOKING_TYPE = 1;
				}
				planResourcesRow["Interval0"] = 0;
				resourcePlanDataSet.PlanResources.Rows.Add(planResourcesRow);
			}
		}
		try
		{
			Guid guid2 = PSUtility.NewSequentialUid();
			QueueUpdateResourcePlan(projUid, (ResourcePlanDataSet)resourcePlanDataSet.GetChanges(), timephasedFTE: false, autoCheckIn: false, guid2);
			return SerializerHelpers.SerializeWithoutCompressedGuids(guid2);
		}
		catch (CorrelationBlockedException)
		{
			return null;
		}
	}

	public decimal GetServerResPlanFTESetting()
	{
		ResourcePlanDal resourcePlanDal = new ResourcePlanDal(_context.Dal, DataStoreEnum.PublishedStore);
		return resourcePlanDal.GetServerResPlanFTESetting();
	}

	private bool CheckIfResourcePlansAreSupported()
	{
		if (Engagement.IsResourceEngagementsFeatureEnabled(_context))
		{
			_context.Error.AddGeneralErrorTag(8754337u, ULSCat.msoulscat_PS_ProjectResource, "Attempt to access unsupported resource plan feature API.", PSErrorID.ResourcePlanFeatureNotSupported);
			return false;
		}
		return true;
	}

	private bool HasResourcePermission(Guid[] resList, Guid permission)
	{
		GetSecurityWorkerObject().CheckUserObjectListPermission(permission, PSSecurityObjectType.Resource, resList);
		if (_context.Error.HasErrors)
		{
			return false;
		}
		return true;
	}

	private bool HasProjectPermission(Guid projectUid, Guid permission)
	{
		bool flag = _context.Security.AccessCheckProject(permission, projectUid);
		if (!flag)
		{
			_context.Error.AddArrayItemErrorTag(655506u, ULSCat.msoulscat_PS_ProjectSecurity, projectUid, "", PSErrorID.GeneralSecurityAccessDenied);
		}
		return flag;
	}

	private Filter CreateResourcePlanFilter(string xmlFilter)
	{
		Filter filter = new Filter();
		try
		{
			filter.ReadXml(XmlReader.Create(new StringReader(xmlFilter)));
			return filter;
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(896872761u, ULSCat.msoulscat_PS_ProjectResource, ex.Message, PSErrorID.ResourcePlanFilterInvalid);
			return null;
		}
	}

	internal bool HandleCheckinResourcePlan(Guid projectUid, bool force)
	{
		base.CheckInResourcePlans(new Guid[1] { projectUid }, force);
		if (_context.Error.HasErrors)
		{
			return false;
		}
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)234, (ProjectEntity)18, (ProjectAction)4);
		return true;
	}

	private void QueueModifyResourcePlan(Guid projectUid, ResourcePlanDataSet rpds, bool timephasedFTE, bool autoCheckIn, Guid jobUid)
	{
		_context.Error.SendTraceTag(959805302u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start QueueModifyResourcePlan on project '{0}' by resource '{1}'.", new object[2] { projectUid, _context.ResId }));
		if (ValidateResourcePlanModifications(projectUid, rpds, timephasedFTE))
		{
			try
			{
				_context.Error.SendTraceTag(959805303u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Passed validations in QueueModifyResourcePlan on project '{0}' by resource '{1}'. Putting message on the queue.", new object[2] { projectUid, _context.ResId }));
				QueueSystem queueSystem = new QueueSystem(_context);
				Sender queueSender = queueSystem.GetQueueSender();
				queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ResourcePlanSave, QueueConstants.QueueMsgPriority.StandardPriority, projectUid, jobUid);
				queueSender.Send(new ResourcePlanSaveMessage(projectUid, rpds, timephasedFTE, autoCheckIn));
				queueSender.EndMessageGroup();
			}
			catch (CorrelationBlockedException)
			{
			}
		}
	}

	internal bool HandleDeleteResourcePlan(Guid projectUid)
	{
		if (!HasProjectPermission(projectUid, PSSecurityCategoryPermission.ManageResourcePlan))
		{
			return false;
		}
		ValidateResourcePlanIsCheckedOut(projectUid);
		if (_context.Error.HasErrors)
		{
			return false;
		}
		_context.Error.SendTraceTag(959805304u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Passed validations in HandleDeleteResourcePlan on project '{0}' by resource '{1}'.", new object[2] { projectUid, _context.ResId }));
		int revRank = -1;
		int revCount = -1;
		_context.Dal.ResourcePlan.AcquireNextRevisionCounter(projectUid, out revRank, out revCount);
		DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)236, (ProjectEntity)18, (ProjectAction)9);
		ResourcePlanDal resourcePlanDal = new ResourcePlanDal(_context.Dal, DataStoreEnum.WorkingStore);
		resourcePlanDal.DeleteResourcePlan(projectUid, currentDateTime, revCount);
		ResourcePlanDal resourcePlanDal2 = new ResourcePlanDal(_context.Dal, DataStoreEnum.PublishedStore);
		resourcePlanDal2.DeleteResourcePlan(projectUid, currentDateTime, revCount);
		_context.Error.SendTraceTag(959805305u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Exiting HandleDeleteResourcePlan on project '{0}' by resource '{1}'.", new object[2] { projectUid, _context.ResId }));
		return true;
	}

	internal bool HandleModifyResourcePlan(Guid projectUid, ResourcePlanDataSet rpds, bool timephasedFTE, bool autoCheckIn)
	{
		if (!ValidateResourcePlanModifications(projectUid, rpds, timephasedFTE))
		{
			return false;
		}
		_context.Error.SendTraceTag(959805306u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Passed validations in HandleModifyResourcePlan on project '{0}' by resource '{1}'.", new object[2] { projectUid, _context.ResId }));
		FixRolledDownCfValues(rpds.PlanAssignmentCustomFields);
		if (_context.Error.HasErrors)
		{
			return false;
		}
		int revRank = -1;
		int revCount = -1;
		bool flag = ReadResourcePlanStatus(projectUid) != Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus.Absent;
		_context.Dal.ResourcePlan.AcquireNextRevisionCounter(projectUid, out revRank, out revCount);
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)236, (ProjectEntity)18, (ProjectAction)12);
		SvrDataEditSRA svrDataEditSRA = new SvrDataEditSRA(_context, DataStoreEnum.WorkingStore, clearErrors: false);
		if (!svrDataEditSRA.UpdateResourcePlan(projectUid, rpds, timephasedFTE, revRank, revCount))
		{
			_context.Error.AddGeneralErrorTag(959789163u, ULSCat.msoulscat_PS_ProjectOperations, "rpds", PSErrorID.GeneralWorkInvalid);
		}
		Guid[] assnUids = PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(rpds.PlanResources, "ASSN_UID", includeFromAddedRows: false, includeFromModifiedRows: false, includeFromDeletedRows: true, includeFromUnchangedRows: false);
		DeleteDBWork(projectUid, assnUids, revCount);
		if (autoCheckIn && flag)
		{
			base.CheckInResourcePlans(new Guid[1] { projectUid }, force: false);
		}
		else if (!autoCheckIn && !flag)
		{
			base.CheckOutResourcePlans(new Guid[1] { projectUid });
		}
		_context.Error.SendTraceTag(959805488u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Exiting HandleModifyResourcePlan on project '{0}' by resource '{1}'. HasErrors = '{2}'", new object[3]
		{
			projectUid,
			_context.ResId,
			_context.Error.HasErrors
		}));
		if (_context.Error.HasErrors)
		{
			return false;
		}
		return true;
	}

	private bool ValidateResourcePlanModifications(Guid projectUid, ResourcePlanDataSet rpds, bool timephasedFTE)
	{
		_context.Error.SendTraceTag(959805489u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start of ValidateResourcePlanModifications on project '{0}' by resource '{1}'.", new object[2] { projectUid, _context.ResId }));
		if (rpds == null)
		{
			_context.Error.AddGeneralErrorTag(896872801u, ULSCat.msoulscat_PS_ProjectOperations, "rpds", PSErrorID.GeneralParameterCannotBeNull);
			return false;
		}
		if (!ValidatePermissions(projectUid, rpds))
		{
			return false;
		}
		if (projectUid.Equals(Guid.Empty))
		{
			_context.Error.AddGeneralErrorTag(947153018u, ULSCat.msoulscat_PS_ProjectOperations, "projectUid", PSErrorID.GeneralSecurityAccessDenied);
		}
		ValidateResourcePlanIsCheckedOut(projectUid);
		ValidateUtilization(projectUid, rpds);
		ValidateResourcePlanDataSetForProjectUid(projectUid, rpds);
		ValidateAddedResources(projectUid, rpds);
		ValidateResPlanAssignmentValues(projectUid, rpds, timephasedFTE);
		ExpensiveValidations(projectUid, rpds);
		_context.Error.SendTraceTag(959805490u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End of ValidateResourcePlanModifications on project '{0}' by resource '{1}'. HasErrors = '{2}'", new object[3]
		{
			projectUid,
			_context.ResId,
			_context.Error.HasErrors
		}));
		return !_context.Error.HasErrors;
	}

	private void ValidateResourcePlanDataSetForProjectUid(Guid projectUid, ResourcePlanDataSet rpds)
	{
		bool flag = false;
		if (rpds.Utilization.Count > 0 && rpds.Utilization[0].PROJ_UID != projectUid)
		{
			flag = true;
		}
		if (!flag)
		{
			foreach (ResourcePlanDataSet.PlanAssignmentCustomFieldsRow row in rpds.PlanAssignmentCustomFields.Rows)
			{
				if (row.RowState == DataRowState.Added && row.RowState == DataRowState.Added && row.PROJ_UID != projectUid)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			foreach (ResourcePlanDataSet.PlanResourcesRow row2 in rpds.PlanResources.Rows)
			{
				if (row2.RowState == DataRowState.Added && row2.RowState == DataRowState.Added && row2.PROJ_UID != projectUid)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			_context.Error.AddGeneralErrorTag(959789164u, ULSCat.msoulscat_PS_ProjectOperations, "projectUid", PSErrorID.ResourcePlanInvalidProjectUID);
		}
	}

	private void ExpensiveValidations(Guid projectUid, ResourcePlanDataSet rpds)
	{
		if (_context.Error.HasErrors)
		{
			return;
		}
		Guid[] array = PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(rpds.PlanResources, "RES_UID", includeFromAddedRows: true, includeFromModifiedRows: false, includeFromDeletedRows: false, includeFromUnchangedRows: false);
		if (array == null || array.Length == 0)
		{
			return;
		}
		DataSet dataSet = _context.Dal.ResourcePlan.ReadResourceValidationDataByUIDList(projectUid, PSDBUtility.GuidArrayToCommaDelimitedString(array));
		if (dataSet == null || dataSet.Tables[0] == null)
		{
			return;
		}
		foreach (DataRow row in dataSet.Tables[0].Rows)
		{
			ResourcePlanDataSet.PlanResourcesRow planResourcesRow = rpds.PlanResources.FindByRES_UIDPROJ_UID((Guid)row[0], projectUid);
			if (planResourcesRow != null)
			{
				_context.Error.AddRowErrorTag(959789165u, ULSCat.msoulscat_PS_ProjectOperations, planResourcesRow, PSErrorID.ResourcePlanResourceAlreadyExists, planResourcesRow.RES_UID);
			}
		}
	}

	private bool ValidatePermissions(Guid projectUid, ResourcePlanDataSet rpds)
	{
		if (!HasProjectPermission(projectUid, PSSecurityCategoryPermission.ManageResourcePlan))
		{
			return false;
		}
		Guid[] resList = PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(rpds.PlanResources, "RES_UID", includeFromAddedRows: true, includeFromModifiedRows: false, includeFromDeletedRows: false, includeFromUnchangedRows: false);
		if (!HasResourcePermission(resList, PSSecurityCategoryPermission.AssignResource))
		{
			return false;
		}
		return true;
	}

	private void ValidateResourcePlanIsCheckedOut(Guid projectUid)
	{
		Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus resPlanStatus = ReadResourcePlanStatus(projectUid);
		if (resPlanStatus == Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus.Working || resPlanStatus == Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus.Published)
		{
			VerifyCheckedOutResourcePlans(new Guid[1] { projectUid });
		}
	}

	private void ValidateUtilization(Guid projectUid, ResourcePlanDataSet rpds)
	{
		ResourcePlanDataSet.UtilizationRow utilizationRow;
		if (rpds.Utilization.Rows.Count < 1)
		{
			utilizationRow = rpds.Utilization.NewUtilizationRow();
			utilizationRow.PROJ_UID = projectUid;
			utilizationRow.RESPLAN_UTILIZATION_TYPE = 0;
			rpds.Utilization.AddUtilizationRow(utilizationRow);
			return;
		}
		utilizationRow = (ResourcePlanDataSet.UtilizationRow)rpds.Utilization.Rows[0];
		if (!Enum.IsDefined(typeof(Microsoft.Office.Project.Server.Library.ResourcePlan.UtilizationType), utilizationRow.RESPLAN_UTILIZATION_TYPE))
		{
			_context.Error.AddRowErrorTag(947153200u, ULSCat.msoulscat_PS_ProjectOperations, utilizationRow, PSErrorID.ResourcePlanInvalidUtilizationType);
		}
		if (utilizationRow.RESPLAN_UTILIZATION_TYPE == 2 && (utilizationRow.IsRESPLAN_UTILIZATION_DATENull() || utilizationRow.RESPLAN_UTILIZATION_DATE < WinConst.s_min_date || utilizationRow.RESPLAN_UTILIZATION_DATE > WinConst.s_max_date))
		{
			_context.Error.AddRowErrorTag(946106479u, ULSCat.msoulscat_PS_ProjectOperations, utilizationRow, PSErrorID.GeneralDateNotValid, "The utilization date must fall within 1/1/1984 to 12/31/2149.");
		}
	}

	private void ValidateAddedResources(Guid projectUid, ResourcePlanDataSet rpds)
	{
		Guid[] array = PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(rpds.PlanResources, "RES_UID", includeFromAddedRows: true, includeFromModifiedRows: false, includeFromDeletedRows: false, includeFromUnchangedRows: false);
		if (array == null || array.Length == 0)
		{
			return;
		}
		ResourceDataSet resourceDataSet = _context.Dal.Resource.ReadMinimalDataByUIDList(PSDBUtility.GuidArrayToCommaDelimitedString(array));
		if (resourceDataSet == null)
		{
			return;
		}
		foreach (ResourceDataSet.ResourcesRow row in resourceDataSet.Resources.Rows)
		{
			if (row.RES_TYPE > 100)
			{
				_context.Error.AddRowErrorTag(946106480u, ULSCat.msoulscat_PS_ProjectOperations, rpds.PlanResources.FindByRES_UIDPROJ_UID(row.RES_UID, projectUid), PSErrorID.ResourcePlanInactiveResourcesDisallowed);
			}
			else if (row.RES_TYPE != 2 && row.RES_TYPE != 20)
			{
				_context.Error.AddRowErrorTag(946106481u, ULSCat.msoulscat_PS_ProjectOperations, rpds.PlanResources.FindByRES_UIDPROJ_UID(row.RES_UID, projectUid), PSErrorID.ResourcePlanInvalidResourceType);
			}
		}
		if (array.Length == resourceDataSet.Resources.Count)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (resourceDataSet.Resources.FindByRES_UID(array[i]) == null)
			{
				_context.Error.AddRowErrorTag(946106482u, ULSCat.msoulscat_PS_ProjectOperations, rpds.PlanResources.FindByRES_UIDPROJ_UID(array[i], projectUid), PSErrorID.GeneralItemDoesNotExist);
			}
		}
	}

	private void ValidateResPlanAssignmentValues(Guid projGuid, ResourcePlanDataSet rpds, bool timephasedFTE)
	{
		SvrDataEditSRA svrDataEditSRA = new SvrDataEditSRA(_context, DataStoreEnum.WorkingStore, clearErrors: false);
		int num = rpds.PlanResources.Columns.Count - rpds.Dates.Rows.Count;
		SvrDoc svrDoc = new SvrDoc(projGuid, svrDataEditSRA.DataAccess, svrDataEditSRA.global);
		CalCntr calCntr = svrDoc.GetCalCntr();
		CalNode calNode = null;
		UnitMultiplier unitMultiplier = null;
		long defaultCapacityPerDay = calCntr.GetDefaultCapacityPerDay();
		float num2 = 0f;
		foreach (ResourcePlanDataSet.PlanResourcesRow row in rpds.PlanResources.Rows)
		{
			if (row.RowState != DataRowState.Added && row.RowState != DataRowState.Modified)
			{
				continue;
			}
			if (!timephasedFTE)
			{
				RscNode rscNode = SRADoc.LoadResource(svrDoc, row.RES_UID);
				if (rscNode == null)
				{
					continue;
				}
				calNode = calCntr.FindCalNode(rscNode.calGuid);
				unitMultiplier = ReportingResourceSerializer.GetUnitMultiplier(rscNode.GetRscData());
			}
			for (int i = num; i < rpds.PlanResources.Columns.Count; i++)
			{
				if (!timephasedFTE)
				{
					DateTime startDate = rpds.Dates[i - num].StartDate;
					DateTime endDate = rpds.Dates[i - num].EndDate;
					TimeSpan timeSpan = endDate - startDate;
					if (endDate.TimeOfDay.Ticks > 0)
					{
						timeSpan = timeSpan.Add(TimeSpan.FromDays(1.0));
					}
					long num3 = CalCntr.GetCapacity(unitMultiplier, calNode, startDate, endDate);
					if (num3 == 0)
					{
						num3 = timeSpan.Days * defaultCapacityPerDay;
					}
					num2 = num3 / 100;
				}
				else
				{
					num2 = 100f;
				}
				try
				{
					if (row.IsNull(i))
					{
						row[i] = 0;
					}
					if ((float)row[i] < 0f || (float)row[i] > num2)
					{
						_context.Error.AddRowErrorTag(930112621u, ULSCat.msoulscat_PS_ProjectOperations, row, PSErrorID.GeneralWorkInvalid);
					}
				}
				catch (InvalidCastException)
				{
					_context.Error.AddRowErrorTag(959789166u, ULSCat.msoulscat_PS_ProjectOperations, row, PSErrorID.GeneralInvalidValue);
				}
			}
		}
	}

	private static void FixRolledDownCfValues(ResourcePlanDataSet.PlanAssignmentCustomFieldsDataTable cfTable)
	{
		for (int num = cfTable.Count - 1; num >= 0; num--)
		{
			ResourcePlanDataSet.PlanAssignmentCustomFieldsRow planAssignmentCustomFieldsRow = cfTable[num];
			if (planAssignmentCustomFieldsRow.RowState == DataRowState.Deleted)
			{
				if (!planAssignmentCustomFieldsRow.IsNull(cfTable.Columns["IS_ROLLED_DOWN"], DataRowVersion.Original) && (bool)planAssignmentCustomFieldsRow["IS_ROLLED_DOWN", DataRowVersion.Original])
				{
					cfTable.RemovePlanAssignmentCustomFieldsRow(planAssignmentCustomFieldsRow);
				}
			}
			else if (!planAssignmentCustomFieldsRow.IsIS_ROLLED_DOWNNull() && (bool)planAssignmentCustomFieldsRow["IS_ROLLED_DOWN"] && planAssignmentCustomFieldsRow.RowState == DataRowState.Modified)
			{
				ResourcePlanDataSet.PlanAssignmentCustomFieldsRow planAssignmentCustomFieldsRow2 = cfTable.NewPlanAssignmentCustomFieldsRow();
				planAssignmentCustomFieldsRow2.ItemArray = planAssignmentCustomFieldsRow.ItemArray;
				cfTable.RemovePlanAssignmentCustomFieldsRow(planAssignmentCustomFieldsRow);
				planAssignmentCustomFieldsRow2.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
				cfTable.AddPlanAssignmentCustomFieldsRow(planAssignmentCustomFieldsRow2);
			}
		}
	}

	private void DeleteDBWork(Guid projUid, Guid[] assnUids, int revisionCounter)
	{
		if (_context.Error.HasErrors || assnUids == null || assnUids.Length == 0)
		{
			return;
		}
		DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
		_context.Dal.BeginTransaction();
		try
		{
			_context.Dal.ResourcePlan.DeleteResourcePlanAssignments(projUid, PSDBUtility.GuidArrayToCommaDelimitedString(assnUids), currentDateTime, revisionCounter);
			_context.Dal.CommitTransaction();
		}
		catch (Exception)
		{
			_context.Dal.RollbackTransaction();
			throw;
		}
	}

	public override void DoPostCheckinActions(Guid[] resplanuids, bool force)
	{
		DoPostCheckinActions(resplanuids, _context.ResId, force);
	}

	public override void DoPostCheckinActions(Guid[] resplanuids, Guid userId, bool force)
	{
		_context.Error.SendTraceTag(959805491u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start DoPostCheckinActions of resource plans '{0}' by resource '{1}'.", new object[2]
		{
			PSDBUtility.GuidArrayToCommaDelimitedString(resplanuids),
			userId
		}));
		DeleteInvalidCustomFieldValuesForResourcePlansUids(resplanuids);
		_context.Error.SendTraceTag(959805492u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Finish DoPostCheckinActions of resource plans '{0}' by resource '{1}'.", new object[2]
		{
			PSDBUtility.GuidArrayToCommaDelimitedString(resplanuids),
			userId
		}));
	}

	private void DeleteInvalidCustomFieldValuesForResourcePlansUids(Guid[] resplanuids)
	{
		try
		{
			int revRank = 0;
			int revCount = 0;
			DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
			foreach (Guid guid in resplanuids)
			{
				_context.Dal.ResourcePlan.AcquireNextRevisionCounter(guid, out revRank, out revCount);
				_context.Dal.BeginTransaction();
				_context.Dal.ResourcePlan.DeleteCustomFieldValuesForDeletedResourceCustomFields(guid, revCount, currentDateTime);
				_context.Dal.CommitTransaction();
			}
		}
		catch (Exception)
		{
			_context.Dal.RollbackTransaction();
		}
	}
}
