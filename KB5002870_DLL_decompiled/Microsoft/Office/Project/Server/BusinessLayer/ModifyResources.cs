using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Dal;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class ModifyResources : Resource, IDisposable
{
	private enum ModifyResourcesStage
	{
		Initialized = 0,
		Validated = 1,
		RevisionCountersAcquired = 3,
		UpdatesWrittenToDb = 4,
		RdsNotified = 6
	}

	private ModifyResourcesStage _stage;

	private ResourceDataSet _rds;

	private DataSet _DsAvailabilityAndRates;

	private DataSet _DsRevisionCounter;

	private ResourceDataSet _rdsCopy;

	private Guid[] _ResToCreate;

	private Guid[] _ResToModify;

	private Guid[] _ResToDelete;

	private ArrayList _ResToActivate;

	private ArrayList _ResToDeactivate;

	private ArrayList _ResToPureUser;

	private Hashtable _ResWithNewHireDate;

	private Hashtable _ResWithNewTerminationDate;

	private DataSet _IndependentHireDateMods;

	private DataSet _IndependentTerminationDateMods;

	private ResourceEventManager.StorePostMethodsToFire _PostMethods;

	private bool _HasValidGlobalPermission;

	private bool _ValidateOnly;

	private bool _AutoCheckIn;

	private bool _FromWinProj;

	private bool _IsMigration;

	private bool _IsPostSetup;

	private bool _isResourceSync;

	private bool _enforceRequiredCustomFields;

	private bool _validateUserFieldUpdates;

	private bool _DeleteCFValuesOnModify;

	private CalendarTableDataSet _CalendarTableDataSet;

	private CalendarDataSetAdapter _CalendarDataSet;

	private Hashtable _BaseCalendarsChangedGuids;

	private Hashtable _CalendarsChangedGuids;

	private Hashtable _CalendarsChangedData;

	private bool _disposed;

	private string _disposedMessage;

	private static List<string> _unchangeableFieldsInSharePointSecurityMode = new List<string> { "WRES_ACCOUNT", "WRES_CLAIMS_ACCOUNT", "RES_NAME", "RES_INITIALS", "RES_PHONETICS", "RES_IS_WINDOWS_USER", "WRES_EMAIL", "WRES_PASSWORD", "RES_GROUP" };

	public ResourceDataSet ResourceData
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "ModifyResources", _disposedMessage);
			if (_context.Error.HasErrors || _ResToCreate == null || _ResToCreate.Length == 0)
			{
				return new ResourceDataSet();
			}
			return _context.Dal.Resource.ReadMinimalDataByUIDList(PSDBUtility.GuidArrayToCommaDelimitedString(_ResToCreate));
		}
	}

	public IDictionary<string, SPPrincipalInfo> PrincipalInfoByAccount { get; set; }

	public Guid[] ResToModify => _ResToModify;

	public ModifyResources(IPlatformContext context, ResourceDataSet rds, bool validateOnly, bool autoCheckIn)
		: this(context, rds, validateOnly, autoCheckIn, fromWinProj: false, isMigration: false, isPostSetup: false, isResourceSync: false, validateUserFieldUpdates: true, enforceRequiredCustomFields: true)
	{
	}

	public ModifyResources(IPlatformContext context, ResourceDataSet rds, bool validateOnly, bool autoCheckIn, bool fromWinProj, bool isMigration, bool isPostSetup, bool isResourceSync, bool validateUserFieldUpdates, bool enforceRequiredCustomFields)
		: base(context)
	{
		_stage = ModifyResourcesStage.Initialized;
		_rds = rds;
		_ValidateOnly = validateOnly;
		_AutoCheckIn = autoCheckIn;
		_FromWinProj = fromWinProj;
		_IsMigration = isMigration;
		_IsPostSetup = isPostSetup;
		_isResourceSync = isResourceSync;
		_validateUserFieldUpdates = validateUserFieldUpdates;
		_enforceRequiredCustomFields = enforceRequiredCustomFields;
		InitPrivateMembers();
	}

	private void Dispose(bool disposing)
	{
		if (_disposed)
		{
			return;
		}
		if (disposing)
		{
			if (_rds != null)
			{
				_rds.Dispose();
				_rds = null;
			}
			if (_DsAvailabilityAndRates != null)
			{
				_DsAvailabilityAndRates.Dispose();
				_DsAvailabilityAndRates = null;
			}
			if (_DsRevisionCounter != null)
			{
				_DsRevisionCounter.Dispose();
				_DsRevisionCounter = null;
			}
			if (_IndependentHireDateMods != null)
			{
				_IndependentHireDateMods.Dispose();
				_IndependentHireDateMods = null;
			}
			if (_IndependentTerminationDateMods != null)
			{
				_IndependentTerminationDateMods.Dispose();
				_IndependentTerminationDateMods = null;
			}
			if (_rdsCopy != null)
			{
				_rdsCopy.Dispose();
				_rdsCopy = null;
			}
			if (_CalendarTableDataSet != null)
			{
				_CalendarTableDataSet.Dispose();
				_CalendarTableDataSet = null;
			}
		}
		_disposed = true;
		_disposedMessage = string.Format(CultureInfo.InvariantCulture, "dispose stacktrace = {0}, managed thread id = {1}", new object[2]
		{
			new StackTrace(),
			Thread.CurrentThread.ManagedThreadId
		});
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public void PerformUpdates()
	{
		_context.Error.SendTraceTag(403074u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Entering PerformUpdates");
		ThrowHelper.ThrowIfDisposed(_disposed, "ModifyResources", _disposedMessage);
		if (!ValidateModifications() || _ValidateOnly || _context.Error.HasErrors)
		{
			return;
		}
		bool flag = (_ResToCreate != null && _ResToCreate.Any()) || (_ResToDelete != null && _ResToDelete.Any()) || _ResToPureUser.Count > 0 || _ResToDeactivate.Count > 0 || _ResToActivate.Count > 0 || _FromWinProj;
		HashSet<Guid> hashSet = (from dr in _rds.Resources.OfType<ResourceDataSet.ResourcesRow>()
			select (dr.RowState != DataRowState.Deleted) ? dr.RES_UID : ((Guid)dr["RES_UID", DataRowVersion.Original]) into resUid
			where resUid != Guid.Empty
			select resUid).ToSet();
		using (new PSPermissionSynchronizerWithUserFilterScope(_context, flag ? hashSet : null))
		{
			bool flag2 = false;
			try
			{
				AcquireRevisionCounters();
				_context.Dal.BeginTransaction();
				WriteUpdatesToDB();
			}
			catch
			{
				flag2 = true;
				throw;
			}
			finally
			{
				if (_context.Dal.IsInTransaction())
				{
					if (_context.Error.HasErrors || flag2)
					{
						_context.Dal.RollbackTransaction();
					}
					else
					{
						_context.Dal.CommitTransaction();
						if (!_ValidateOnly)
						{
							if (_AutoCheckIn && _ResToModify != null && _ResToModify.Length > 0)
							{
								CheckInResources(_ResToModify, force: false);
							}
							else if (!_AutoCheckIn && _ResToCreate != null && _ResToCreate.Length > 0)
							{
								CheckOutResources(_ResToCreate);
							}
							NotifyRds();
							FireResourcePostEvents();
						}
					}
				}
			}
		}
	}

	public void FireResourcePostEvents()
	{
		_context.Error.SendTraceTag(17623110u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Entering FireResourcePostEvents");
		ThrowHelper.ThrowIfDisposed(_disposed, "ModifyResources", _disposedMessage);
		if (_PostMethods != null)
		{
			_context.Error.SendTraceTag(17623111u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Medium, "Firing post events after resource updates.");
			_PostMethods.FireAllStoredPostMethods();
		}
	}

	public bool ValidateModifications()
	{
		_context.Error.SendTraceTag(403075u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Entering ValidateModifications");
		ThrowHelper.ThrowIfDisposed(_disposed, "ModifyResources", _disposedMessage);
		_stage = ModifyResourcesStage.Validated;
		if (_rds == null)
		{
			return false;
		}
		foreach (ResourceDataSet.ResourcesRow resource in _rds.Resources)
		{
			Guid guid = ((resource.RowState == DataRowState.Deleted) ? ((Guid)resource["RES_UID", DataRowVersion.Original]) : resource.RES_UID);
			_context.Error.SendTraceTag(930112619u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "In ModifyResources. RES_UID: {0}", guid);
		}
		_ResToCreate = (from row in _rds.Resources.OfType<ResourceDataSet.ResourcesRow>()
			where row.RowState == DataRowState.Added
			select row.RES_UID).ToArray();
		_ResToDelete = (from row in _rds.Resources.OfType<ResourceDataSet.ResourcesRow>()
			where row.RowState == DataRowState.Deleted
			select row.Field<Guid>("RES_UID", DataRowVersion.Original)).ToArray();
		_ResToModify = GetResourcesToModify();
		if (_context.Error.HasErrors)
		{
			return false;
		}
		_context.Error.SendTraceTag(946106166u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Checking global permissions, calling VerifyCheckedOutResources, checking category permissions.");
		Guid[] array = ((_ResToModify == null) ? _ResToDelete : _ResToModify.Concat(_ResToDelete).ToArray());
		if (!_HasValidGlobalPermission)
		{
			_context.Error.ClearAllErrors();
			GetSecurityWorkerObject().CheckUserObjectListPermission(PSSecurityCategoryPermission.EditEnterpriseResourceData, PSSecurityObjectType.Resource, array);
		}
		if (_context.Error.HasErrors)
		{
			return false;
		}
		if (!_isResourceSync)
		{
			VerifyCheckedOutResources(array);
			if (_context.Error.HasErrors)
			{
				return false;
			}
		}
		if (!_HasValidGlobalPermission)
		{
			_context.Error.ClearAllErrors();
			bool flag = !GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.NewResource);
			if (flag)
			{
				foreach (ResourceDataSet.ResourcesRow resource2 in _rds.Resources)
				{
					if (resource2.RowState == DataRowState.Added && flag)
					{
						_context.Error.AddRowErrorTag(880424241u, ULSCat.msoulscat_PS_ProjectResource, resource2, PSErrorID.GeneralSecurityAccessDenied);
					}
				}
			}
		}
		if (_context.Error.HasErrors)
		{
			return false;
		}
		_DsAvailabilityAndRates = CreateAvailabilityAndRatesDataSet();
		_context.Error.SendTraceTag(946106167u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Beginning of validations.");
		SimpleValidations();
		ExpensiveValidations();
		_IndependentHireDateMods = CreateResourcesTable("RES_HIRE_DATE", typeof(DateTime));
		_IndependentTerminationDateMods = CreateResourcesTable("RES_TERMINATION_DATE", typeof(DateTime));
		if (!_isResourceSync)
		{
			AvailabilityAndRateTableValidations();
		}
		ValidateResourcesForDelete(_ResToDelete, "", allowDeletionOfCurrentUser: false);
		_DeleteCFValuesOnModify = _rds.Resources.Columns.IndexOf("RES_DELETE_CF_FOR_MODIFIED_RES") != -1;
		CustomFields customFields = new CustomFields(_context);
		customFields.ValidateRequiredFields = !_isResourceSync && _enforceRequiredCustomFields;
		customFields.Validate(_rds.ResourceCustomFields, "RES_UID", _rds.Resources, new Guid(EntityCollection.Entities.ResourceEntity.UniqueId), _DeleteCFValuesOnModify, _FromWinProj);
		_CalendarDataSet = new CalendarDataSetAdapter(_rds);
		_BaseCalendarsChangedGuids = new Hashtable(_CalendarDataSet.Calendars.Count);
		PreprocessedCalendarsInformation calendarsInformation = base.AdapterUtilities.PreprocessCalendarDataSet(_CalendarDataSet, _ValidateOnly, resourceCalendar: true, _BaseCalendarsChangedGuids);
		if (_IsPostSetup)
		{
			_context.Error.ClearAllErrors();
		}
		if (!_context.Error.HasErrors)
		{
			_CalendarsChangedGuids = new Hashtable(_CalendarDataSet.Calendars.Count);
			_CalendarsChangedData = new Hashtable(_CalendarDataSet.Calendars.Count);
			_CalendarTableDataSet = new CalendarAdapterUtilities(_context).CreateCalendarTableDataSet(_CalendarDataSet, calendarsInformation, _CalendarsChangedGuids, _CalendarsChangedData);
		}
		_context.Error.SendTraceTag(946106168u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Primary validations complete.  Throwing pre-events, writing to db");
		return !_context.Error.HasErrors;
	}

	public void AcquireRevisionCounters()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "ModifyResources", _disposedMessage);
		_stage = ModifyResourcesStage.RevisionCountersAcquired;
		_rdsCopy = (ResourceDataSet)_rds.Copy();
		_DsRevisionCounter = AddRevisionCounterInfoToResourceTables(_rdsCopy);
	}

	public void WriteUpdatesToDB()
	{
		_context.Error.SendTraceTag(403076u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Entering WriteUpdatesToDB");
		ThrowHelper.ThrowIfDisposed(_disposed, "ModifyResources", _disposedMessage);
		_stage = ModifyResourcesStage.UpdatesWrittenToDb;
		if (!_ValidateOnly && !_context.Error.HasErrors)
		{
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
			_PostMethods = HandlePreEventThrowing(serverEventManager, _rds, _ResToCreate, _ResToModify, _ResToDelete, "", out var eventArgs);
			if (_context.Error.HasErrors || eventArgs.Exists((IPreEventArgs parg) => parg.Cancel))
			{
				_context.Error.SendTraceTag(2154656u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Medium, "Pre Event throwing has errors. Context has Errors: {0} PreEvent args Cance:{1}", _context.Error.HasErrors, eventArgs.Exists((IPreEventArgs parg) => parg.Cancel));
				return;
			}
		}
		if (!_ValidateOnly && !_context.Error.HasErrors && _ResToDelete != null && _ResToDelete.Length > 0)
		{
			DeleteDBWork(_ResToDelete, "", _DsRevisionCounter.Tables[0], bKeepUser: false);
			RevisionCounters.RemoveDeletedElementsFromRevsionCounterDataset(_DsRevisionCounter.Tables[0], _rds.Resources, _rds.Resources.Columns["RES_UID"].Ordinal);
			RemoveDeletedElementsFromCalendarTableDataSet(_CalendarTableDataSet, _rds.Resources);
		}
		if (!_ValidateOnly && !_context.Error.HasErrors && _ResToPureUser.Count > 0)
		{
			if (_HasValidGlobalPermission)
			{
				Guid[] array = new Guid[_ResToPureUser.Count];
				for (int num = 0; num < _ResToPureUser.Count; num++)
				{
					ref Guid reference = ref array[num];
					reference = ((ResourceDataSet.ResourcesRow)_ResToPureUser[num]).RES_UID;
				}
				DeleteDBWork(array, "", _DsRevisionCounter.Tables[0], bKeepUser: true);
			}
			else
			{
				for (int num2 = 0; num2 < _ResToPureUser.Count; num2++)
				{
					_context.Error.AddRowErrorTag(946106169u, ULSCat.msoulscat_PS_ProjectResource, (ResourceDataSet.ResourcesRow)_ResToPureUser[num2], PSErrorID.GeneralSecurityAccessDenied);
				}
			}
		}
		if (!_context.Error.HasErrors && _ResToDeactivate.Count > 0)
		{
			if (_HasValidGlobalPermission)
			{
				Guid[] array2 = new Guid[_ResToDeactivate.Count];
				for (int num3 = 0; num3 < _ResToDeactivate.Count; num3++)
				{
					ref Guid reference2 = ref array2[num3];
					reference2 = ((ResourceDataSet.ResourcesRow)_ResToDeactivate[num3]).RES_UID;
				}
				DeactivateResourcesInternal(array2, _ValidateOnly, notifyRds: false);
			}
			else
			{
				for (int num4 = 0; num4 < _ResToDeactivate.Count; num4++)
				{
					_context.Error.AddRowErrorTag(926364282u, ULSCat.msoulscat_PS_ProjectResource, (ResourceDataSet.ResourcesRow)_ResToDeactivate[num4], PSErrorID.GeneralSecurityAccessDenied);
				}
			}
		}
		if (!_context.Error.HasErrors && _ResToActivate.Count > 0)
		{
			if (_HasValidGlobalPermission)
			{
				Guid[] array3 = new Guid[_ResToActivate.Count];
				for (int num5 = 0; num5 < _ResToActivate.Count; num5++)
				{
					ref Guid reference3 = ref array3[num5];
					reference3 = ((ResourceDataSet.ResourcesRow)_ResToActivate[num5]).RES_UID;
				}
				ActivateResourcesInternal(array3, _ValidateOnly, notifyRds: false);
			}
			else
			{
				for (int num6 = 0; num6 < _ResToActivate.Count; num6++)
				{
					_context.Error.AddRowErrorTag(926364513u, ULSCat.msoulscat_PS_ProjectResource, (ResourceDataSet.ResourcesRow)_ResToActivate[num6], PSErrorID.GeneralSecurityAccessDenied);
				}
			}
		}
		if (!_context.Error.HasErrors && !_ValidateOnly && Resource.DataSetHasMsxColumns(_rdsCopy))
		{
			DataTable changes = _rdsCopy.Resources.GetChanges(DataRowState.Modified);
			if (changes != null && 0 < changes.Rows.Count)
			{
				foreach (DataRow row in changes.Rows)
				{
					ResourceDataSet.ResourcesRow resourcesRow = (ResourceDataSet.ResourcesRow)row;
					if (resourcesRow != null && DataRowState.Modified == resourcesRow.RowState && !resourcesRow.IsRES_EXCHANGE_EWS_URLNull() && 2 == resourcesRow.RES_TYPE)
					{
						resourcesRow.SetRES_EXCHANGE_EWS_URLNull();
					}
				}
			}
		}
		if (!_context.Error.HasErrors && !_ValidateOnly)
		{
			ValidateResTypeAuthTypeForExchangeSync(_rdsCopy);
		}
		if (!_context.Error.HasErrors && !_ValidateOnly)
		{
			try
			{
				if (!_IsMigration && _FromWinProj)
				{
					InitializeDefaultAssignmentOwnerForNewResources(_rds);
				}
				WriteResourcesToDB(_rdsCopy, _DeleteCFValuesOnModify ? _ResToModify : null);
			}
			catch (SqlException exception)
			{
				if (!exception.IsPrimaryKeyException())
				{
					throw;
				}
				ExpensiveValidations();
				CustomFields customFields = new CustomFields(_context);
				customFields.ValidateRequiredFields = !_isResourceSync;
				customFields.Validate(_rds.ResourceCustomFields, "RES_UID", _rds.Resources, new Guid(EntityCollection.Entities.ResourceEntity.UniqueId), _DeleteCFValuesOnModify, _FromWinProj);
				base.AdapterUtilities.PreprocessCalendarDataSet(_CalendarDataSet, _ValidateOnly, resourceCalendar: true);
				_context.Error.FailIfFalseTag(880424242u, ULSCat.msoulscat_PS_ProjectResource, _context.Error.HasErrors);
			}
		}
		if (_FromWinProj && !_context.Error.HasErrors)
		{
			SetResourceAuthorizationForNewResources(_rds, _ValidateOnly, _IsMigration);
		}
		_context.Error.SendTraceTag(946106209u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Database operations complete.");
		PerformAuditLogging();
	}

	private void PerformAuditLogging()
	{
		PerformAuditLogging(_ResToCreate, (SharePointAuditOperation)229);
		PerformAuditLogging(_ResToModify, (SharePointAuditOperation)232);
	}

	private void PerformAuditLogging(Guid[] res, SharePointAuditOperation auditOperation)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (res != null && res.Length > 0)
		{
			AuditLogger.LogAudit(_context, auditOperation, (ProjectEntity)17);
		}
	}

	private void ValidateResTypeAuthTypeForExchangeSync(ResourceDataSet rds)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "ModifyResources", _disposedMessage);
		if (!Resource.DataSetHasMsxColumns(rds))
		{
			return;
		}
		bool hasCalOofColumn = rds.Resources.HasColumn("RES_CAL_OOF_EXCHANGE_SYNC");
		foreach (ResourceDataSet.ResourcesRow resource in rds.Resources)
		{
			if (resource.RowState != DataRowState.Deleted)
			{
				if (Resource.IsPureUser(resource.RES_TYPE) && resource.MsxFlagSet(hasCalOofColumn))
				{
					_context.Error.AddRowErrorTag(81999u, ULSCat.msoulscat_PS_ProjectResource, resource, PSErrorID.ResourceInvalidResourceTypeWithExchangeSync, resource.RES_UID);
				}
				if (!resource.IsRES_IS_WINDOWS_USERNull() && !resource.RES_IS_WINDOWS_USER && resource.MsxFlagSet(hasCalOofColumn))
				{
					_context.Error.AddRowErrorTag(82000u, ULSCat.msoulscat_PS_ProjectResource, resource, PSErrorID.ResourceInvalidAuthenticationTypeWithExchangeSync, resource.RES_UID);
				}
			}
		}
	}

	public void NotifyRds()
	{
		_context.Error.SendTraceTag(17623112u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Entering NotifyRds.");
		ThrowHelper.ThrowIfDisposed(_disposed, "ModifyResources", _disposedMessage);
		_stage = ModifyResourcesStage.RdsNotified;
		Dictionary<Guid, Dictionary<ReportingChangeType, ReportingResourceChangeType>> reportingMessages = GetReportingMessages();
		SendReportingMessages(reportingMessages);
	}

	private void InitPrivateMembers()
	{
		_CalendarTableDataSet = null;
		_DsAvailabilityAndRates = null;
		_ResToCreate = (_ResToModify = (_ResToDelete = null));
		_PostMethods = null;
		_ResToActivate = new ArrayList();
		_ResToDeactivate = new ArrayList();
		_ResToPureUser = new ArrayList();
		_ResWithNewHireDate = new Hashtable();
		_ResWithNewTerminationDate = new Hashtable();
		_IndependentHireDateMods = null;
		_IndependentTerminationDateMods = null;
		_HasValidGlobalPermission = GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageUsersAndGroups) || GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageActiveDirectorySettings);
		_CalendarDataSet = null;
		_BaseCalendarsChangedGuids = null;
		_CalendarsChangedGuids = null;
		_CalendarsChangedData = null;
		_DeleteCFValuesOnModify = false;
		_DsRevisionCounter = null;
	}

	private Guid[] GetResourcesToModify()
	{
		_context.Error.SendTraceTag(403077u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Entering GetResourcesToModify");
		if (_rds.ResourceRates == null || _rds.ResourceAvailabilities == null || _rds.ResourceCustomFields == null || _rds.CalendarExceptions == null)
		{
			_context.Error.AddGeneralErrorTag(1647849593u, ULSCat.msoulscat_PS_ProjectResource, "DataTable cannot be null.", PSErrorID.GeneralDataTableCannotBeNull, null);
			return null;
		}
		ArrayList arrayList = new ArrayList(4);
		arrayList.Add(_rds.ResourceRates);
		arrayList.Add(_rds.ResourceAvailabilities);
		arrayList.Add(_rds.ResourceCustomFields);
		arrayList.Add(_rds.CalendarExceptions);
		Hashtable hashtable = new Hashtable(_rds.Resources.Rows.Count);
		Hashtable hashtable2 = new Hashtable();
		HashSet<Guid> hashSet = new HashSet<Guid>();
		foreach (ResourceDataSet.ResourcesRow resource in _rds.Resources)
		{
			if (resource.RowState == DataRowState.Added)
			{
				hashtable2.Add(resource.RES_UID, null);
			}
			if (resource.RowState == DataRowState.Modified)
			{
				hashtable.Add(resource.RES_UID, null);
			}
			if (resource.RowState == DataRowState.Deleted)
			{
				hashSet.Add((Guid)resource["RES_UID", DataRowVersion.Original]);
			}
		}
		foreach (DataTable item in arrayList)
		{
			foreach (DataRow row in item.Rows)
			{
				Guid guid = ((row.RowState != DataRowState.Deleted) ? ((Guid)row["RES_UID", DataRowVersion.Current]) : ((Guid)row["RES_UID", DataRowVersion.Original]));
				if (row.RowState != DataRowState.Unchanged && !hashtable.ContainsKey(guid) && !hashtable2.ContainsKey(guid) && !hashSet.Contains(guid))
				{
					hashtable.Add(guid, null);
				}
			}
		}
		Guid[] array = new Guid[hashtable.Keys.Count];
		hashtable.Keys.CopyTo(array, 0);
		if (array.Length != 0)
		{
			return array;
		}
		return null;
	}

	private void SimpleValidations()
	{
		DataColumn friendlyName = _rds.Resources.Columns["RES_HYPERLINK_FRIENDLY_NAME"];
		DataColumn address = _rds.Resources.Columns["RES_HYPERLINK_ADDRESS"];
		DataColumn subAddress = _rds.Resources.Columns["RES_HYPERLINK_SUB_ADDRESS"];
		DataColumn[] array = new DataColumn[2]
		{
			_rds.Resources.Columns["RES_HIRE_DATE"],
			_rds.Resources.Columns["RES_TERMINATION_DATE"]
		};
		DataColumn[] array2 = new DataColumn[6]
		{
			_rds.Resources.Columns["RES_INITIALS"],
			_rds.Resources.Columns["RES_PHONETICS"],
			_rds.Resources.Columns["RES_CODE"],
			_rds.Resources.Columns["RES_GROUP"],
			_rds.Resources.Columns["RES_EXTERNAL_ID"],
			_rds.Resources.Columns["RES_COST_CENTER"]
		};
		bool flag = Resource.DataSetHasMsxColumns(_rds);
		bool hasCalOofColumn = _rds.Resources.HasColumn("RES_CAL_OOF_EXCHANGE_SYNC");
		bool flag2 = _rds.Resources.HasColumn("RES_REQUIRES_ENGAGEMENTS");
		foreach (ResourceDataSet.ResourcesRow resource in _rds.Resources)
		{
			if (resource.RowState != DataRowState.Added && resource.RowState != DataRowState.Modified && !_IsPostSetup)
			{
				continue;
			}
			resource.RES_NAME = resource.RES_NAME.Trim();
			if (resource.RowState == DataRowState.Added || _IsPostSetup)
			{
				SetResInitial(resource);
				SetResTimesheetManager(resource);
				SetResDefaultAssignmentOwner(resource);
			}
			if (!IsPureOrWorkResource(resource.RES_TYPE) && !string.IsNullOrEmpty(resource.Field<string>("WRES_ACCOUNT")))
			{
				_context.Error.AddRowErrorTag(2428936u, ULSCat.msoulscat_PS_ProjectResource, resource, PSErrorID.ResourceUserResourceCannotBeGenericResource, resource.RES_NAME);
			}
			if (resource.RES_UID.Equals(Guid.Empty) || resource.RES_UID == Microsoft.Office.Project.Server.Library.Admin.ProjectServerSystemAccountResUid)
			{
				_context.Error.AddRowErrorTag(896872756u, ULSCat.msoulscat_PS_ProjectResource, resource, PSErrorID.ResourceUIDInvalid);
			}
			if (!IsValidRES_TYPE(resource.RES_TYPE))
			{
				_context.Error.AddRowErrorTag(880424304u, ULSCat.msoulscat_PS_ProjectResource, resource, PSErrorID.GeneralInvalidColumnValue, "RES_TYPE");
			}
			if (!resource.IsWRES_EMAIL_LANGUAGENull() && !LanguageUtility.IsInstalledLcid(resource.WRES_EMAIL_LANGUAGE, _context))
			{
				_context.Error.AddRowErrorTag(880424305u, ULSCat.msoulscat_PS_ProjectResource, resource, PSErrorID.ResourceInvalidEmailLanguage, resource.RES_NAME);
			}
			if (flag && resource.MsxFlagSet(hasCalOofColumn) && 2 == resource.RES_TYPE && (resource.IsWRES_EMAILNull() || (!resource.IsWRES_EMAILNull() && string.IsNullOrEmpty(resource.WRES_EMAIL))))
			{
				_context.Error.AddRowErrorTag(926185523u, ULSCat.msoulscat_PS_ProjectResource, resource, PSErrorID.ResourceInvalidEmailWithExchangeSync, resource.RES_UID);
			}
			if (!resource.IsRES_BOOKING_TYPENull() && !IsValidBookingType(resource.RES_BOOKING_TYPE))
			{
				_context.Error.AddRowErrorTag(880424306u, ULSCat.msoulscat_PS_ProjectResource, resource, PSErrorID.GeneralInvalidColumnValue, "RES_BOOKING_TYPE");
			}
			if (!resource.IsRES_ACCRUE_ATNull() && !IsValidAccrueAt(resource.RES_ACCRUE_AT))
			{
				_context.Error.AddRowErrorTag(880424307u, ULSCat.msoulscat_PS_ProjectResource, resource, PSErrorID.GeneralInvalidColumnValue, "RES_ACCRUE_AT");
			}
			DataColumn[] array3 = array;
			foreach (DataColumn dataColumn in array3)
			{
				if (!resource.IsNull(dataColumn) && !Validate.CheckDate((DateTime)resource[dataColumn]))
				{
					_context.Error.AddRowErrorTag(880424309u, ULSCat.msoulscat_PS_ProjectResource, resource, PSErrorID.GeneralInvalidColumnValue, dataColumn.ColumnName);
				}
			}
			if (!resource.IsRES_PHONETICSNull())
			{
				resource.RES_PHONETICS = new Admin(_context).NormalizePhonetic(resource.RES_PHONETICS);
			}
			DataColumn[] array4 = array2;
			foreach (DataColumn dataColumn2 in array4)
			{
				if (!resource.IsNull(dataColumn2) && !Validate.CheckName((string)resource[dataColumn2]))
				{
					_context.Error.AddRowErrorTag(880424310u, ULSCat.msoulscat_PS_ProjectResource, resource, PSErrorID.GeneralInvalidColumnValue, dataColumn2.ColumnName);
				}
			}
			if (!resource.IsNull("RES_HIRE_DATE") && !resource.IsNull("RES_TERMINATION_DATE") && resource.RES_HIRE_DATE > resource.RES_TERMINATION_DATE)
			{
				_context.Error.AddRowErrorTag(880424311u, ULSCat.msoulscat_PS_ProjectResource, resource, PSErrorID.GeneralInvalidDateOverlap);
			}
			HyperlinkValidator hyperlinkValidator = new HyperlinkValidator(_context);
			hyperlinkValidator.ValidateAndPopulate(resource, friendlyName, address, subAddress);
			SimpleValidateMaterialResources(resource);
			SimpleValidateTimesheetManager(resource);
			SimpleValidateAssignmentOwner(resource);
			if (flag2)
			{
				SimpleValidateReqEngagementsResource(resource);
			}
		}
	}

	private void SimpleValidateReqEngagementsResource(ResourceDataSet.ResourcesRow resRow)
	{
		if (resRow != null)
		{
			bool flag = Resource.IsBudgetResource(resRow.RES_TYPE);
			if ((!Resource.IsWorkResource(resRow.RES_TYPE) || flag) && !resRow.IsRES_REQUIRES_ENGAGEMENTSNull() && resRow.RES_REQUIRES_ENGAGEMENTS)
			{
				_context.Error.AddRowErrorTag(5564249u, ULSCat.msoulscat_PS_ProjectResource, resRow, PSErrorID.GeneralInvalidColumnValue, "RES_REQUIRES_ENGAGEMENTS");
			}
		}
	}

	private void SetResInitial(ResourceDataSet.ResourcesRow resRow)
	{
		if (resRow != null && resRow.IsRES_INITIALSNull())
		{
			resRow.RES_INITIALS = Resource.GetInitialsFromResourceName(resRow.RES_NAME);
		}
	}

	private void SetResTimesheetManager(ResourceDataSet.ResourcesRow resRow)
	{
		if (resRow != null && (resRow.IsRES_TIMESHEET_MGR_UIDNull() || resRow.RES_TIMESHEET_MGR_UID.Equals(Guid.Empty)) && (resRow.RES_TYPE == 1 || resRow.RES_TYPE == 2))
		{
			resRow.RES_TIMESHEET_MGR_UID = resRow.RES_UID;
		}
	}

	private void SetResDefaultAssignmentOwner(ResourceDataSet.ResourcesRow resRow)
	{
		if (resRow != null && (resRow.IsRES_DEF_ASSN_OWNERNull() || resRow.RES_DEF_ASSN_OWNER.Equals(Guid.Empty)) && resRow.RES_TYPE == 2)
		{
			resRow.RES_DEF_ASSN_OWNER = resRow.RES_UID;
		}
	}

	private void SimpleValidateTimesheetManager(ResourceDataSet.ResourcesRow resRow)
	{
		if (resRow == null)
		{
			return;
		}
		if (!resRow.IsRES_TIMESHEET_MGR_UIDNull() && !IsPureOrWorkResource(resRow.RES_TYPE))
		{
			_context.Error.AddRowErrorTag(909338992u, ULSCat.msoulscat_PS_ProjectResource, resRow, PSErrorID.ResourceCannotSetTimesheetManagerOnSpecifiedResource);
		}
		else if (!resRow.IsRES_TIMESHEET_MGR_UIDNull() && resRow.RES_TIMESHEET_MGR_UID != resRow.RES_UID)
		{
			ResourceDataSet.ResourcesRow resourcesRow = _rds.Resources.FindByRES_UID(resRow.RES_TIMESHEET_MGR_UID);
			if (resourcesRow != null)
			{
				if (Resource.IsInactivated(resourcesRow))
				{
					_context.Error.AddRowErrorTag(942815594u, ULSCat.msoulscat_PS_ProjectResource, resRow, PSErrorID.ResourceInvalidTimesheetManager);
				}
			}
			else if (!_context.Dal.Resource.IsHumanResource(resRow.RES_TIMESHEET_MGR_UID, includeInactive: false))
			{
				_context.Error.AddRowErrorTag(942815595u, ULSCat.msoulscat_PS_ProjectResource, resRow, PSErrorID.ResourceInvalidTimesheetManager);
			}
		}
		else if (resRow.IsRES_TIMESHEET_MGR_UIDNull() && IsPureOrWorkResource(resRow.RES_TYPE))
		{
			resRow.RES_TIMESHEET_MGR_UID = resRow.RES_UID;
		}
	}

	private void SimpleValidateAssignmentOwner(ResourceDataSet.ResourcesRow resRow)
	{
		if (resRow == null)
		{
			return;
		}
		if (!resRow.IsRES_DEF_ASSN_OWNERNull() && !CanHaveDefaultAssignmentOwner(resRow.RES_TYPE))
		{
			_context.Error.AddRowErrorTag(913780784u, ULSCat.msoulscat_PS_ProjectResource, resRow, PSErrorID.ResourceCannotSetAssignmentOwnerOnSpecifiedResource);
		}
		else if (!resRow.IsRES_DEF_ASSN_OWNERNull())
		{
			ResourceDataSet.ResourcesRow resourcesRow = _rds.Resources.FindByRES_UID(resRow.RES_DEF_ASSN_OWNER);
			if (resourcesRow != null)
			{
				int num = (resourcesRow.RES_UID.Equals(resRow.RES_UID) ? (resRow.RES_TYPE % 100) : resourcesRow.RES_TYPE);
				if (num != 2 && num != 1)
				{
					_context.Error.AddRowErrorTag(959937124u, ULSCat.msoulscat_PS_ProjectResource, resRow, PSErrorID.ResourceInvalidAssignmentOwner);
				}
			}
			else if (!_context.Dal.Resource.IsHumanResource(resRow.RES_DEF_ASSN_OWNER, includeInactive: false))
			{
				_context.Error.AddRowErrorTag(959937125u, ULSCat.msoulscat_PS_ProjectResource, resRow, PSErrorID.ResourceInvalidAssignmentOwner);
			}
		}
		else if (resRow.IsRES_DEF_ASSN_OWNERNull() && IsPureOrWorkResource(resRow.RES_TYPE))
		{
			resRow.RES_DEF_ASSN_OWNER = resRow.RES_UID;
		}
	}

	private void SimpleValidateMaterialResources(ResourceDataSet.ResourcesRow resRow)
	{
		if (resRow == null)
		{
			return;
		}
		if (Resource.IsMaterialResource(resRow))
		{
			if ((!resRow.IsWRES_EMAILNull() && resRow.WRES_EMAIL.Length > 0) || !resRow.IsWRES_EMAIL_LANGUAGENull())
			{
				_context.Error.AddRowErrorTag(880424312u, ULSCat.msoulscat_PS_ProjectResource, resRow, PSErrorID.ResourceNonWorkResourceWithEMailInvalid, resRow.RES_NAME);
			}
			if (!resRow.IsRES_MATERIAL_LABELNull() && !Validate.CheckName(resRow.RES_MATERIAL_LABEL))
			{
				_context.Error.AddRowErrorTag(880424313u, ULSCat.msoulscat_PS_ProjectResource, resRow, PSErrorID.GeneralInvalidColumnValue, "RES_MATERIAL_LABEL");
			}
		}
		else
		{
			if (!resRow.IsRES_MATERIAL_LABELNull() && resRow.RES_MATERIAL_LABEL.Length > 0)
			{
				_context.Error.AddRowErrorTag(880424496u, ULSCat.msoulscat_PS_ProjectResource, resRow, PSErrorID.ResourceNonMaterialResourceCannotHaveMaterialLabel);
			}
			if (!resRow.IsWRES_EMAILNull() && !Validate.CheckName(resRow.WRES_EMAIL))
			{
				_context.Error.AddRowErrorTag(880424497u, ULSCat.msoulscat_PS_ProjectResource, resRow, PSErrorID.GeneralInvalidColumnValue, "WRES_EMAIL");
			}
		}
	}

	private void ExpensiveValidations()
	{
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Expected O, but got Unknown
		//IL_0574: Unknown result type (might be due to invalid IL or missing references)
		//IL_057e: Expected O, but got Unknown
		//IL_076a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0774: Expected O, but got Unknown
		//IL_0853: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Expected O, but got Unknown
		if (!GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageUsersAndGroups))
		{
			foreach (ResourceDataSet.ResourceCustomFieldsRow resourceCustomField in _rds.ResourceCustomFields)
			{
				if ((resourceCustomField.RowState == DataRowState.Added || resourceCustomField.RowState == DataRowState.Modified) && !resourceCustomField.IsMD_PROP_UIDNull() && resourceCustomField.MD_PROP_UID == CustomField.RBS_MD_PROP_UID && !resourceCustomField.IsCODE_VALUENull() && !_context.Dal.Resource.CheckRBSValue(resourceCustomField.RES_UID, _context.ResId, resourceCustomField.CODE_VALUE))
				{
					_context.Error.AddRowErrorTag(913269090u, ULSCat.msoulscat_PS_ProjectResource, resourceCustomField, PSErrorID.ResourceInvalidRbsValue);
				}
			}
		}
		HashSet<Guid> hashSet = (from dr in _rds.Resources.OfType<ResourceDataSet.ResourcesRow>()
			where dr.RowState == DataRowState.Added || dr.RowState == DataRowState.Modified
			select dr.RES_UID).ToSet();
		if (!hashSet.Any())
		{
			return;
		}
		ResourceDataSet resourceDataSet = new ResourceDataSet();
		if (!resourceDataSet.Resources.Columns.Contains("RES_AVAILABILITY"))
		{
			resourceDataSet.Resources.Columns.Add("RES_AVAILABILITY", typeof(byte[]));
		}
		if (!_rds.Resources.Columns.Contains("RES_AVAILABILITY"))
		{
			_rds.Resources.Columns.Add("RES_AVAILABILITY", typeof(byte[]));
		}
		if (!resourceDataSet.Resources.Columns.Contains("RES_RATES_TABLE"))
		{
			resourceDataSet.Resources.Columns.Add("RES_RATES_TABLE", typeof(byte[]));
		}
		if (!_rds.Resources.Columns.Contains("RES_RATES_TABLE"))
		{
			_rds.Resources.Columns.Add("RES_RATES_TABLE", typeof(byte[]));
		}
		resourceDataSet = _context.Dal.Resource.ReadValidationDataByUidList(hashSet);
		DataTable dataTable = null;
		DataTable dataTable2 = null;
		DataColumn column = null;
		DataColumn column2 = null;
		DataColumn dataColumn = null;
		DataColumn column3 = null;
		DataColumn column4 = null;
		DataColumn stdRateCol = null;
		DataColumn ovtRateCol = null;
		DataColumn costPerUseCol = null;
		if (_FromWinProj)
		{
			dataTable = _DsAvailabilityAndRates.Tables["Availability"];
			column = dataTable.Columns["RES_UID"];
			column2 = dataTable.Columns["RES_AVAILABILITY"];
			dataColumn = dataTable.Columns["RES_MAX_UNITS"];
			dataTable2 = _DsAvailabilityAndRates.Tables["Rates"];
			column3 = dataTable2.Columns["RES_UID"];
			column4 = dataTable2.Columns["RES_RATES_TABLE"];
			stdRateCol = dataTable2.Columns["RES_STD_RATE"];
			ovtRateCol = dataTable2.Columns["RES_OVT_RATE"];
			costPerUseCol = dataTable2.Columns["RES_COST_PER_USE"];
		}
		foreach (ResourceDataSet.ResourcesRow resource in _rds.Resources)
		{
			if (resource.RowState != DataRowState.Added && resource.RowState != DataRowState.Modified)
			{
				continue;
			}
			bool flag = false;
			if (resource.RowState == DataRowState.Added)
			{
				flag = true;
				if (resourceDataSet.Resources.FindByRES_UID(resource.RES_UID) != null)
				{
					_context.Error.AddRowErrorTag(880424296u, ULSCat.msoulscat_PS_ProjectResource, resource, PSErrorID.ResourceAlreadyExists, resource.RES_UID);
					continue;
				}
				if (_context.Dal.Resource.ResUidIsInShadowTable(resource.RES_UID))
				{
					_context.Error.AddRowErrorTag(926364514u, ULSCat.msoulscat_PS_ProjectResource, resource, PSErrorID.ResourceUIDInvalid);
				}
				if (!resource.IsNull("RES_AVAILABILITY"))
				{
					if (!_FromWinProj)
					{
						_context.Error.AddRowErrorTag(926364515u, ULSCat.msoulscat_PS_ProjectResource, resource, PSErrorID.GeneralSecurityAccessDenied, "Cannot set RES_AVAILABILITY column through PSI.  Use ResourceAvailabilities in ResourceDataSet instead.");
					}
					else
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow[column] = resource.RES_UID;
						byte[] array = (byte[])(dataRow[column2] = (byte[])resource["RES_AVAILABILITY"]);
						CacheAvailabilityForResCenter(dataRow, dataColumn, new ByteArray(array));
						dataTable.Rows.Add(dataRow);
					}
				}
				if (!resource.IsNull("RES_RATES_TABLE"))
				{
					if (!_FromWinProj)
					{
						_context.Error.AddRowErrorTag(926364516u, ULSCat.msoulscat_PS_ProjectResource, resource, PSErrorID.GeneralSecurityAccessDenied, "Cannot set RES_RATES_TABLE column through PSI.  Use ResourceRates in ResourceDataSet instead.");
					}
					else
					{
						DataRow dataRow2 = dataTable2.NewRow();
						dataRow2[column3] = resource.RES_UID;
						byte[] array2 = (byte[])(dataRow2[column4] = (byte[])resource["RES_RATES_TABLE"]);
						CacheRatesForResCenter(dataRow2, stdRateCol, ovtRateCol, costPerUseCol, new ByteArray(array2));
						dataTable2.Rows.Add(dataRow2);
					}
				}
				ValidateAdditionsInSharePointSecurityMode(resource);
			}
			else if (resource.RowState == DataRowState.Modified)
			{
				ResourceDataSet.ResourcesRow resourcesRow2 = resourceDataSet.Resources.FindByRES_UID(resource.RES_UID);
				_context.Error.FailIfFalseTag(880424297u, ULSCat.msoulscat_PS_ProjectResource, resourcesRow2 != null);
				bool flag2 = resource.IsUser();
				bool flag3 = resourcesRow2.IsUser();
				if ((resourcesRow2.RES_TYPE != resource.RES_TYPE || flag2 != flag3) && !SwitchTypeAllowed(resourcesRow2.RES_TYPE, resource.RES_TYPE, flag3, flag2))
				{
					_context.Error.AddRowErrorTag(896872755u, ULSCat.msoulscat_PS_ProjectResource, resource, PSErrorID.ResourceCannotChangeExistingResourceType);
				}
				if (resource.IsNull("RES_AVAILABILITY"))
				{
					if (_FromWinProj)
					{
						DataRow dataRow3 = dataTable.NewRow();
						dataRow3[column] = resource.RES_UID;
						dataRow3[column2] = null;
						dataRow3[dataColumn] = 10000;
						dataTable.Rows.Add(dataRow3);
					}
				}
				else if (resourcesRow2.IsNull("RES_AVAILABILITY") || !ByteArrayCompare((byte[])resource["RES_AVAILABILITY"], (byte[])resourcesRow2["RES_AVAILABILITY"]))
				{
					if (!_FromWinProj)
					{
						_context.Error.AddRowErrorTag(926364517u, ULSCat.msoulscat_PS_ProjectResource, resource, PSErrorID.GeneralSecurityAccessDenied, "Cannot set RES_AVAILABILITY column through PSI.  Use ResourceAvailabilities in ResourceDataSet instead.");
					}
					else
					{
						DataRow dataRow4 = dataTable.NewRow();
						dataRow4[column] = resource.RES_UID;
						byte[] array3 = (byte[])(dataRow4[column2] = (byte[])resource["RES_AVAILABILITY"]);
						CacheAvailabilityForResCenter(dataRow4, dataColumn, new ByteArray(array3));
						dataTable.Rows.Add(dataRow4);
					}
				}
				if (!resource.IsNull("RES_RATES_TABLE") && (resourcesRow2.IsNull("RES_RATES_TABLE") || !ByteArrayCompare((byte[])resource["RES_RATES_TABLE"], (byte[])resourcesRow2["RES_RATES_TABLE"])))
				{
					if (!_FromWinProj)
					{
						_context.Error.AddRowErrorTag(926364518u, ULSCat.msoulscat_PS_ProjectResource, resource, PSErrorID.GeneralSecurityAccessDenied, "Cannot set RES_RATES_TABLE column through PSI.  Use ResourceRates in ResourceDataSet instead.");
					}
					else
					{
						DataRow dataRow5 = dataTable2.NewRow();
						dataRow5[column3] = resource.RES_UID;
						byte[] array4 = (byte[])(dataRow5[column4] = (byte[])resource["RES_RATES_TABLE"]);
						CacheRatesForResCenter(dataRow5, stdRateCol, ovtRateCol, costPerUseCol, new ByteArray(array4));
						dataTable2.Rows.Add(dataRow5);
					}
				}
				bool flag4 = Resource.IsInactivated(resourcesRow2);
				bool flag5 = Resource.IsInactivated(resource);
				if (flag4 && !flag5)
				{
					_ResToActivate.Add(resource);
				}
				else if (flag5 && !flag4)
				{
					_ResToDeactivate.Add(resource);
				}
				if (Resource.IsPureUser(resource.RES_TYPE) && Resource.IsWorkResource(resourcesRow2.RES_TYPE))
				{
					_ResToPureUser.Add(resource);
				}
				if (resourcesRow2.IsRES_HIRE_DATENull() != resource.IsRES_HIRE_DATENull() || (!resourcesRow2.IsRES_HIRE_DATENull() && resourcesRow2.RES_HIRE_DATE != resource.RES_HIRE_DATE))
				{
					_ResWithNewHireDate.Add(resource.RES_UID, null);
				}
				if (resourcesRow2.IsRES_TERMINATION_DATENull() != resource.IsRES_TERMINATION_DATENull() || (!resourcesRow2.IsRES_TERMINATION_DATENull() && resourcesRow2.RES_TERMINATION_DATE != resource.RES_TERMINATION_DATE))
				{
					_ResWithNewTerminationDate.Add(resource.RES_UID, null);
				}
				if (!resourcesRow2.RES_NAME.Equals(resource.RES_NAME))
				{
					flag = true;
				}
				ValidateModificationsInSharePointSecurityMode(resourcesRow2, resource);
			}
			if (flag)
			{
				ValidateResourceName(resource);
			}
		}
	}

	private void ValidateAdditionsInSharePointSecurityMode(ResourceDataSet.ResourcesRow res)
	{
		if (new Security(_context).SecurityMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint && _validateUserFieldUpdates && res.IsUser())
		{
			_context.Error.AddRowErrorTag(296408u, ULSCat.msoulscat_PS_ProjectResource, res, PSErrorID.ResourceUnsupportedUserUpdateInSharePointSecurityMode, res.RES_NAME);
			_context.Error.SendTraceTag(296409u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Monitorable, "User creation is unsupported in SharePoint Security Mode; resource={0}", PIIUtility.FormatForPIIScrub(res.RES_NAME));
		}
	}

	private void ValidateModificationsInSharePointSecurityMode(ResourceDataSet.ResourcesRow resExisting, ResourceDataSet.ResourcesRow res)
	{
		if (new Security(_context).SecurityMode != Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint || !_validateUserFieldUpdates || !resExisting.IsUser())
		{
			return;
		}
		IEnumerable<string> enumerable = _unchangeableFieldsInSharePointSecurityMode.Where((string f) => resExisting.Table.Columns.Contains(f) && res.Table.Columns.Contains(f));
		foreach (string item in enumerable)
		{
			if (!resExisting.Field<object>(item).Equals(res.Field<object>(item)))
			{
				_context.Error.AddRowErrorTag(296410u, ULSCat.msoulscat_PS_ProjectResource, res, PSErrorID.ResourceUnsupportedUserUpdateInSharePointSecurityMode, res.RES_NAME);
				_context.Error.SendTraceTag(296411u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Monitorable, "Unsupported user update in SharePoint Security Mode; resource={0}, column={1}", PIIUtility.FormatForPIIScrub(res.RES_NAME), item);
			}
		}
	}

	private static void RemoveDeletedElementsFromCalendarTableDataSet(CalendarTableDataSet calendarTableDataSet, ResourceDataSet.ResourcesDataTable resourceDataTable)
	{
		DataRowCollection rows = calendarTableDataSet.Calendars.Rows;
		DataRowCollection rows2 = resourceDataTable.Rows;
		DataColumn column = resourceDataTable.Columns["RES_UID"];
		for (int i = 0; i < rows2.Count; i++)
		{
			if (rows2[i].RowState == DataRowState.Deleted && rows2[i][column, DataRowVersion.Original] != DBNull.Value)
			{
				DataRow[] array = calendarTableDataSet.Calendars.Select(string.Concat("CAL_UID='", rows2[i][column, DataRowVersion.Original], "'"), "", DataViewRowState.Deleted);
				if (array != null && array.Length > 0)
				{
					rows.Remove(array[0]);
				}
			}
		}
	}

	private void InitializeDefaultAssignmentOwnerForNewResources(ResourceDataSet rds)
	{
		(from r in rds.Resources.AsEnumerable()
			where r.RowState == DataRowState.Added
			where r.Field<int>("RES_TYPE") == 0
			select r).Apply(delegate(DataRow r)
		{
			r.SetField("RES_DEF_ASSN_OWNER", r.Field<Guid>("RES_UID"));
		});
		(from r in rds.Resources.AsEnumerable()
			where r.RowState == DataRowState.Added
			where r.IsNull("RES_TIMESHEET_MGR_UID")
			where r.Field<int>("RES_TYPE") != 2 && r.Field<int>("RES_TYPE") != 1
			select r).Apply(delegate(DataRow r)
		{
			r.SetField("RES_TIMESHEET_MGR_UID", r.Field<Guid>("RES_UID"));
		});
	}

	private void SetResourceAuthorizationForNewResources(ResourceDataSet rds, bool validateOnly, bool isMigration)
	{
		ResourceAuthorizationDataSet resourceAuthorizationDataSet = new ResourceAuthorizationDataSet();
		foreach (ResourceDataSet.ResourcesRow resource in rds.Resources)
		{
			if (resource.RowState == DataRowState.Added && !resource.IsWRES_ACCOUNTNull() && !string.IsNullOrEmpty(resource.WRES_ACCOUNT))
			{
				ResourceAuthorizationDataSet.ResourcesRow resourcesRow2 = resourceAuthorizationDataSet.Resources.NewResourcesRow();
				resourcesRow2.RES_UID = resource.RES_UID;
				resourcesRow2.RES_IS_WINDOWS_USER = true;
				resourcesRow2.WRES_ACCOUNT = resource.WRES_ACCOUNT;
				resourceAuthorizationDataSet.Resources.AddResourcesRow(resourcesRow2);
				ResourceAuthorizationDataSet.GlobalPermissionsRow globalPermissionsRow = resourceAuthorizationDataSet.GlobalPermissions.NewGlobalPermissionsRow();
				globalPermissionsRow.RES_UID = resource.RES_UID;
				globalPermissionsRow.WSEC_FEA_ACT_UID = PSSecurityGlobalPermission.LogOn;
				globalPermissionsRow.WSEC_ALLOW = true;
				resourceAuthorizationDataSet.GlobalPermissions.AddGlobalPermissionsRow(globalPermissionsRow);
			}
		}
		Guid[] array = PSDBUtility.ExtractArrayOfPrimaryKeysFromDataTable(rds.Resources, includeFromAddedRows: false, includeFromModifiedRows: true, includeFromDeletedRows: false, includeFromUnchangedRows: false);
		if (array != null && array.Length > 0)
		{
			DataSet dataSet = _context.Dal.Resource.ReadSpecifiedUserSummaries(PSDBUtility.GuidArrayToCommaDelimitedString(array));
			if (dataSet != null)
			{
				int ordinal = dataSet.Tables[0].Columns["WRES_ACCOUNT"].Ordinal;
				int ordinal2 = dataSet.Tables[0].Columns["RES_UID"].Ordinal;
				foreach (DataRow row in dataSet.Tables[0].Rows)
				{
					ResourceDataSet.ResourcesRow resourcesRow3 = rds.Resources.FindByRES_UID((Guid)row[ordinal2]);
					if (resourcesRow3 == null)
					{
						continue;
					}
					if (resourcesRow3.IsWRES_ACCOUNTNull() || string.IsNullOrEmpty(resourcesRow3.WRES_ACCOUNT))
					{
						if (row[ordinal] != DBNull.Value && !string.IsNullOrEmpty((string)row[ordinal]))
						{
							ResourceAuthorizationDataSet.ResourcesRow resourcesRow4 = resourceAuthorizationDataSet.Resources.NewResourcesRow();
							resourcesRow4.RES_UID = resourcesRow3.RES_UID;
							resourceAuthorizationDataSet.Resources.AddResourcesRow(resourcesRow4);
							resourceAuthorizationDataSet.AcceptChanges();
							resourcesRow4.RES_IS_WINDOWS_USER = false;
							resourcesRow4.WRES_ACCOUNT = "";
						}
					}
					else if (row[ordinal] == DBNull.Value || resourcesRow3.WRES_ACCOUNT != (string)row[ordinal])
					{
						ResourceAuthorizationDataSet.ResourcesRow resourcesRow5 = resourceAuthorizationDataSet.Resources.NewResourcesRow();
						resourcesRow5.RES_UID = resourcesRow3.RES_UID;
						resourceAuthorizationDataSet.Resources.AddResourcesRow(resourcesRow5);
						resourceAuthorizationDataSet.AcceptChanges();
						resourcesRow5.RES_IS_WINDOWS_USER = true;
						resourcesRow5.WRES_ACCOUNT = resourcesRow3.WRES_ACCOUNT;
					}
				}
			}
		}
		if (resourceAuthorizationDataSet.Resources.Count != 0)
		{
			SetResourceAuthorizationInternal(resourceAuthorizationDataSet, validateOnly, isMigration, updateRevisionCounters: false, notifyRds: false, null, _isResourceSync);
		}
	}

	private static bool IsValidRES_TYPE(int restype)
	{
		if (restype == -1 || restype == -4 || restype == -3 || restype == -2)
		{
			return false;
		}
		if (restype < 100)
		{
			return Enum.IsDefined(typeof(Microsoft.Office.Project.Server.Library.Resource.Type), restype);
		}
		return Enum.IsDefined(typeof(Microsoft.Office.Project.Server.Library.Resource.Type), restype - 100);
	}

	private static bool IsValidBookingType(int bookingtype)
	{
		return Enum.IsDefined(typeof(Microsoft.Office.Project.Server.Library.Resource.BookingType), bookingtype);
	}

	private static bool IsValidAccrueAt(int accrueat)
	{
		return Enum.IsDefined(typeof(Microsoft.Office.Project.Server.Library.Resource.AccrueAt), accrueat);
	}

	private bool SwitchTypeAllowed(int resTypeOld, int resTypeNew, bool isUserOld, bool isUserNew)
	{
		if (Resource.IsWorkResource(resTypeOld) && Resource.IsPureUser(resTypeNew))
		{
			return false;
		}
		if (Resource.IsWorkResource(resTypeOld) || Resource.IsPureUser(resTypeOld))
		{
			if (Resource.IsMaterialResource(resTypeNew) || Resource.IsCostResource(resTypeNew))
			{
				return false;
			}
		}
		else if (Resource.IsMaterialResource(resTypeOld))
		{
			if (Resource.IsWorkResource(resTypeNew) || Resource.IsPureUser(resTypeNew) || Resource.IsCostResource(resTypeNew))
			{
				return false;
			}
		}
		else if (Resource.IsCostResource(resTypeOld) && (Resource.IsWorkResource(resTypeNew) || Resource.IsPureUser(resTypeNew) || Resource.IsMaterialResource(resTypeNew)))
		{
			return false;
		}
		if ((Resource.IsBudgetResource(resTypeOld) && !Resource.IsBudgetResource(resTypeNew)) || (!Resource.IsBudgetResource(resTypeOld) && Resource.IsBudgetResource(resTypeNew)))
		{
			return false;
		}
		if (GetSecurityWorkerObject().SecurityMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint && _validateUserFieldUpdates && isUserOld != isUserNew)
		{
			return false;
		}
		return true;
	}

	private static bool IsPureOrWorkResource(int resType)
	{
		resType %= 100;
		if (resType == 1 || resType == 2)
		{
			return true;
		}
		return false;
	}

	private static bool CanHaveDefaultAssignmentOwner(int resType)
	{
		resType %= 100;
		if (resType == 1 || resType == 2 || resType == 21)
		{
			return true;
		}
		return false;
	}

	private static bool ByteArrayCompare(byte[] obj1, byte[] obj2)
	{
		if (obj1 == null || obj2 == null)
		{
			return false;
		}
		if (obj1.Length != obj2.Length)
		{
			return false;
		}
		for (int i = 0; i < obj1.Length; i++)
		{
			if (obj1[i] != obj2[i])
			{
				return false;
			}
		}
		return true;
	}

	private static DataSet CreateAvailabilityAndRatesDataSet()
	{
		DataSet dataSet = new DataSet();
		DataTable dataTable = dataSet.Tables.Add("Availability");
		dataTable.Columns.Add("RES_UID", typeof(Guid));
		dataTable.Columns.Add("RES_AVAILABILITY", typeof(byte[]));
		dataTable.Columns.Add("RES_MAX_UNITS", typeof(double));
		DataTable dataTable2 = dataSet.Tables.Add("Rates");
		dataTable2.Columns.Add("RES_UID", typeof(Guid));
		dataTable2.Columns.Add("RES_RATES_TABLE", typeof(byte[]));
		dataTable2.Columns.Add("RES_STD_RATE", typeof(double));
		dataTable2.Columns.Add("RES_OVT_RATE", typeof(double));
		dataTable2.Columns.Add("RES_COST_PER_USE", typeof(double));
		dataSet.Locale = CultureInfo.InvariantCulture;
		return dataSet;
	}

	private void AvailabilityAndRateTableValidations()
	{
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_061d: Expected O, but got Unknown
		//IL_0a74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7b: Expected O, but got Unknown
		//IL_0828: Unknown result type (might be due to invalid IL or missing references)
		//IL_082f: Expected O, but got Unknown
		ISet<Guid> set = (_ResToDelete ?? new Guid[0]).ToSet();
		Hashtable hashtable = new Hashtable();
		foreach (ResourceDataSet.ResourceAvailabilitiesRow resourceAvailability in _rds.ResourceAvailabilities)
		{
			if (resourceAvailability.RowState != DataRowState.Added && resourceAvailability.RowState != DataRowState.Modified && resourceAvailability.RowState != DataRowState.Deleted && !_IsPostSetup)
			{
				continue;
			}
			Guid guid = (Guid)resourceAvailability["RES_UID", (resourceAvailability.RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Default];
			ResourceDataSet.ResourcesRow resourcesRow = _rds.Resources.FindByRES_UID(guid);
			if (!set.Contains(guid))
			{
				if (resourcesRow != null && Resource.IsMaterialResource(resourcesRow))
				{
					_context.Error.AddRowErrorTag(880424498u, ULSCat.msoulscat_PS_ProjectResource, resourceAvailability, PSErrorID.ResourceMaterialResourceCannotHaveCertainFields);
				}
				if (!hashtable.ContainsKey(guid))
				{
					hashtable.Add(guid, new ArrayList());
				}
				((ArrayList)hashtable[guid]).Add(resourceAvailability);
			}
		}
		if (_context.Error.HasErrors)
		{
			return;
		}
		foreach (Guid key in _ResWithNewHireDate.Keys)
		{
			if (!hashtable.ContainsKey(key))
			{
				hashtable.Add(key, new ArrayList());
			}
		}
		foreach (Guid key2 in _ResWithNewTerminationDate.Keys)
		{
			if (!hashtable.ContainsKey(key2))
			{
				hashtable.Add(key2, new ArrayList());
			}
		}
		if (_context.Error.HasErrors)
		{
			return;
		}
		Hashtable hashtable2 = new Hashtable();
		foreach (ResourceDataSet.ResourceRatesRow resourceRate in _rds.ResourceRates)
		{
			if (resourceRate.RowState != DataRowState.Added && resourceRate.RowState != DataRowState.Modified && resourceRate.RowState != DataRowState.Deleted && !_IsPostSetup)
			{
				continue;
			}
			Guid guid4 = (Guid)resourceRate["RES_UID", (resourceRate.RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Default];
			ResourceDataSet.ResourcesRow resourcesRow2 = _rds.Resources.FindByRES_UID(guid4);
			if (!set.Contains(guid4))
			{
				if (resourcesRow2 != null && Resource.IsCostResource(resourcesRow2.RES_TYPE))
				{
					_context.Error.AddRowErrorTag(896872757u, ULSCat.msoulscat_PS_ProjectResource, resourceRate, PSErrorID.ResourceCannotSetRateOnCostResource);
				}
				if (resourceRate.RowState == DataRowState.Deleted && resourceRate.IsNull(_rds.ResourceRates.RES_RATE_EFFECTIVE_DATEColumn, DataRowVersion.Original))
				{
					_context.Error.AddRowErrorTag(21008654u, ULSCat.msoulscat_PS_ProjectResource, resourceRate, PSErrorID.GeneralInvalidOperation);
				}
				if (!hashtable2.ContainsKey(guid4))
				{
					hashtable2.Add(guid4, new ArrayList());
				}
				((ArrayList)hashtable2[guid4]).Add(resourceRate);
			}
		}
		if (_context.Error.HasErrors)
		{
			return;
		}
		DataSet dataSet = null;
		if (hashtable.Count > 0 || hashtable2.Count > 0)
		{
			dataSet = _context.Dal.Resource.GetAvailAndRateTableBlobs(PSDBUtility.GuidArrayToCommaDelimitedString(hashtable), PSDBUtility.GuidArrayToCommaDelimitedString(hashtable2));
			if (_context.Error.HasErrors)
			{
				return;
			}
		}
		DataTable dataTable = _DsAvailabilityAndRates.Tables["Availability"];
		DataColumn column = dataTable.Columns["RES_UID"];
		DataColumn column2 = dataTable.Columns["RES_AVAILABILITY"];
		DataColumn maxUnitsCol = dataTable.Columns["RES_MAX_UNITS"];
		DataTable dataTable2 = _DsAvailabilityAndRates.Tables["Rates"];
		DataColumn column3 = dataTable2.Columns["RES_UID"];
		DataColumn column4 = dataTable2.Columns["RES_RATES_TABLE"];
		DataColumn stdRateCol = dataTable2.Columns["RES_STD_RATE"];
		DataColumn ovtRateCol = dataTable2.Columns["RES_OVT_RATE"];
		DataColumn costPerUseCol = dataTable2.Columns["RES_COST_PER_USE"];
		foreach (Guid key3 in hashtable.Keys)
		{
			ArrayList arrayList = (ArrayList)hashtable[key3];
			DataRow[] array = null;
			DataRow dataRow = null;
			if (dataSet != null)
			{
				array = dataSet.Tables["Availability"].Select(string.Concat("RES_UID = '", key3, "'"));
				_context.Error.FailIfFalseTag(880424499u, ULSCat.msoulscat_PS_ProjectResource, array == null || array.Length < 2);
				if (array != null && array.Length > 0)
				{
					dataRow = array[0];
				}
			}
			ResourceDataSet.ResourcesRow resourcesRow3 = _rds.Resources.FindByRES_UID(key3);
			if (resourcesRow3 == null && dataRow != null && Resource.IsMaterialResource((short)dataRow["RES_TYPE"]))
			{
				_context.Error.AddRowErrorTag(880424500u, ULSCat.msoulscat_PS_ProjectResource, (DataRow)arrayList[0], PSErrorID.ResourceMaterialResourceCannotHaveCertainFields);
			}
			else if (!_FromWinProj)
			{
				ByteArray ba = null;
				if (dataRow != null && !dataRow.IsNull("RES_AVAILABILITY"))
				{
					ba = new ByteArray((byte[])dataRow["RES_AVAILABILITY"]);
				}
				MergeAvailabilityTableChangesIntoBlob(ref ba, (ArrayList)hashtable[key3], _rds, _ResWithNewHireDate.Contains(key3) || (resourcesRow3 != null && (resourcesRow3.RowState == DataRowState.Added || _IsPostSetup) && !resourcesRow3.IsRES_HIRE_DATENull()), _ResWithNewTerminationDate.Contains(key3) || (resourcesRow3 != null && (resourcesRow3.RowState == DataRowState.Added || _IsPostSetup) && !resourcesRow3.IsRES_TERMINATION_DATENull()), resourcesRow3, _IndependentHireDateMods, _IndependentTerminationDateMods, key3);
				if (!_context.Error.HasErrors && ba != null)
				{
					DataRow dataRow2 = dataTable.NewRow();
					dataRow2[column] = key3;
					dataRow2[column2] = ba.Data;
					CacheAvailabilityForResCenter(dataRow2, maxUnitsCol, ba);
					dataTable.Rows.Add(dataRow2);
				}
			}
		}
		if (!_FromWinProj)
		{
			foreach (ResourceDataSet.ResourcesRow resource in _rds.Resources)
			{
				if ((resource.RowState != DataRowState.Added && !_IsPostSetup) || Resource.IsMaterialResource(resource))
				{
					continue;
				}
				DataRow[] array2 = dataTable.Select(string.Concat("RES_UID = '", resource.RES_UID, "'"));
				_context.Error.FailIfFalseTag(880424501u, ULSCat.msoulscat_PS_ProjectResource, array2 == null || array2.Length < 2);
				if (array2 == null || array2.Length == 0)
				{
					ByteArray val = null;
					if (resource.Table.Columns["RES_AVAILABILITY"] != null && !resource.IsNull("RES_AVAILABILITY"))
					{
						val = new ByteArray((byte[])resource["RES_AVAILABILITY"]);
					}
					else
					{
						val = null;
						MergeAvailabilityTableChangesIntoBlob(ref val, new ArrayList(), _rds, hasNewHireDate: true, hasNewTerminationDate: true, resource, _IndependentHireDateMods, _IndependentTerminationDateMods, resource.RES_UID);
					}
					if (!_context.Error.HasErrors && val != null)
					{
						DataRow dataRow3 = dataTable.NewRow();
						dataRow3[column] = resource.RES_UID;
						dataRow3[column2] = val.Data;
						CacheAvailabilityForResCenter(dataRow3, maxUnitsCol, val);
						dataTable.Rows.Add(dataRow3);
					}
				}
			}
		}
		foreach (Guid key4 in hashtable2.Keys)
		{
			ArrayList arrayList2 = (ArrayList)hashtable2[key4];
			DataRow[] array3 = null;
			DataRow dataRow4 = null;
			if (dataSet != null)
			{
				array3 = dataSet.Tables["Rates"].Select(string.Concat("RES_UID = '", key4, "'"));
				_context.Error.FailIfFalseTag(880424502u, ULSCat.msoulscat_PS_ProjectResource, array3 == null || array3.Length < 2);
				if (array3.Length == 1)
				{
					dataRow4 = array3[0];
				}
			}
			ResourceDataSet.ResourcesRow resourcesRow5 = _rds.Resources.FindByRES_UID(key4);
			if ((resourcesRow5 != null && Resource.IsCostResource(resourcesRow5.RES_TYPE)) || (resourcesRow5 == null && dataRow4 != null && Resource.IsCostResource((short)dataRow4["RES_TYPE"])))
			{
				for (int i = 0; i < arrayList2.Count; i++)
				{
					ResourceDataSet.ResourceRatesRow dr = (ResourceDataSet.ResourceRatesRow)arrayList2[i];
					_context.Error.AddRowErrorTag(896872758u, ULSCat.msoulscat_PS_ProjectResource, dr, PSErrorID.ResourceCannotSetRateOnCostResource);
				}
				continue;
			}
			bool isMaterialRes = (resourcesRow5 != null && Resource.IsMaterialResource(resourcesRow5)) || (resourcesRow5 == null && dataRow4 != null && Resource.IsMaterialResource((short)dataRow4["RES_TYPE"]));
			ByteArray ba2 = null;
			if (dataRow4 != null && !dataRow4.IsNull("RES_RATES_TABLE"))
			{
				ba2 = new ByteArray((byte[])dataRow4["RES_RATES_TABLE"]);
			}
			MergeRatesTableIntoBlob(ref ba2, (ArrayList)hashtable2[key4], isMaterialRes);
			if (!_context.Error.HasErrors && ba2 != null)
			{
				DataRow dataRow5 = dataTable2.NewRow();
				dataRow5[column3] = key4;
				dataRow5[column4] = ba2.Data;
				CacheRatesForResCenter(dataRow5, stdRateCol, ovtRateCol, costPerUseCol, ba2);
				dataTable2.Rows.Add(dataRow5);
			}
		}
	}

	private static DataSet CreateResourcesTable(string extraColumnName, Type extraColumnType)
	{
		DataSet dataSet = new DataSet();
		DataTable dataTable = dataSet.Tables.Add("MSP_RESOURCES");
		dataTable.Columns.Add("RES_UID", typeof(Guid));
		dataTable.Columns.Add(extraColumnName, extraColumnType);
		dataSet.Locale = CultureInfo.InvariantCulture;
		return dataSet;
	}

	private void CacheAvailabilityForResCenter(DataRow availRow, DataColumn maxUnitsCol, ByteArray ba)
	{
		CturUnits availabilityContour = ByteArrayConvert.GetAvailabilityContour(ba);
		if (availabilityContour != null)
		{
			UnitsSeg unitsSeg = availabilityContour.FindSegByDate(PlatformContextUtility.GetCurrentDateTime(_context));
			if (unitsSeg != null)
			{
				availRow[maxUnitsCol] = unitsSeg.Value;
			}
		}
	}

	private void CacheRatesForResCenter(DataRow rateRow, DataColumn stdRateCol, DataColumn ovtRateCol, DataColumn costPerUseCol, ByteArray ba)
	{
		uint[] ratesTablePIDs = DalDataAccess.RatesTablePIDs;
		for (int i = 0; i < ratesTablePIDs.Length; i++)
		{
			CturRate costRateTable = ByteArrayConvert.GetCostRateTable(ba, ratesTablePIDs[i]);
			if (costRateTable != null)
			{
				RateSeg rateSeg = costRateTable.FindSegByDate(PlatformContextUtility.GetCurrentDateTime(_context));
				if (rateSeg != null)
				{
					rateRow[stdRateCol] = rateSeg.rateStd;
					rateRow[ovtRateCol] = rateSeg.rateOvt;
					rateRow[costPerUseCol] = rateSeg.costPerUse;
					break;
				}
			}
		}
	}

	private DataSet AddRevisionCounterInfoToResourceTables(ResourceDataSet rds)
	{
		Hashtable hashtable = new Hashtable();
		DataTable dataTable = _DsAvailabilityAndRates.Tables["Availability"];
		DataTable dataTable2 = _IndependentHireDateMods.Tables[0];
		DataTable dataTable3 = _IndependentTerminationDateMods.Tables[0];
		DataTable dataTable4 = _CalendarTableDataSet.Tables[0];
		int ordinal = rds.Resources.Columns["RES_UID"].Ordinal;
		int ordinal2 = rds.ResourceCustomFields.Columns["RES_UID"].Ordinal;
		int ordinal3 = dataTable4.Columns["CAL_UID"].Ordinal;
		int ordinal4 = dataTable.Columns["RES_UID"].Ordinal;
		int ordinal5 = dataTable2.Columns["RES_UID"].Ordinal;
		int ordinal6 = dataTable3.Columns["RES_UID"].Ordinal;
		RevisionCounters.AddGuidsToHashTable(hashtable, rds.Resources, ordinal);
		RevisionCounters.AddGuidsToHashTable(hashtable, rds.ResourceCustomFields, ordinal2);
		RevisionCounters.AddGuidsToHashTable(hashtable, dataTable4, ordinal3);
		RevisionCounters.AddGuidsToHashTable(hashtable, dataTable, ordinal4);
		RevisionCounters.AddGuidsToHashTable(hashtable, dataTable2, ordinal5);
		RevisionCounters.AddGuidsToHashTable(hashtable, dataTable3, ordinal6);
		DataSet dataSet = AcquireNextRevisionCounter(PSDBUtility.GuidArrayToCommaDelimitedString(hashtable));
		DataTable dtRevisionCounter = null;
		if (dataSet.Tables.Count > 0)
		{
			dtRevisionCounter = dataSet.Tables[0];
		}
		RevisionCounters.MergeRevisionCounterDataSet(rds.Resources, dtRevisionCounter, ordinal);
		RevisionCounters.MergeRevisionCounterDataSet(rds.ResourceCustomFields, dtRevisionCounter, ordinal2);
		RevisionCounters.MergeRevisionCounterDataSet(dataTable4, dtRevisionCounter, ordinal3);
		RevisionCounters.MergeRevisionCounterDataSet(dataTable, dtRevisionCounter, ordinal4);
		RevisionCounters.MergeRevisionCounterDataSet(dataTable2, dtRevisionCounter, ordinal5);
		RevisionCounters.MergeRevisionCounterDataSet(dataTable3, dtRevisionCounter, ordinal6);
		return dataSet;
	}

	private void WriteResourcesToDB(ResourceDataSet rds, Guid[] resGuidsForCFValuesToDelete)
	{
		DataTable dataTable = _DsRevisionCounter.Tables[0];
		if (resGuidsForCFValuesToDelete != null && resGuidsForCFValuesToDelete.Length > 0)
		{
			DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
			int ordinal = dataTable.Columns["REV_NEXT_SEED"].Ordinal;
			foreach (Guid guid in resGuidsForCFValuesToDelete)
			{
				DataRow dataRow = dataTable.Rows.Find(guid);
				if (dataRow != null)
				{
					_context.Dal.Resource.DeleteResourceCustomFields_Published(guid, currentDateTime, (int)dataRow[ordinal]);
				}
			}
		}
		_context.Dal.Resource.WriteResourcesViaADONET(rds, _FromWinProj);
		_context.Dal.Resource.WriteAvailabilityAndRatesOnly(_DsAvailabilityAndRates, _IndependentHireDateMods, _IndependentTerminationDateMods);
		if (rds.Tables.Contains("Calendars") || rds.Tables.Contains("CalendarExceptions"))
		{
			_context.Dal.Operational.Project.WriteCalendarsViaADONET(_CalendarTableDataSet);
		}
		RevisionCounters.PrepareToSetCurrentRevCounter(dataTable, "RES_CURRENT_REV_COUNTER", "RES_CURRENT_REV_RANK");
		SetCurrentResourceRevisionCounter(dataTable);
	}

	private Dictionary<Guid, Dictionary<ReportingChangeType, ReportingResourceChangeType>> GetReportingMessages()
	{
		Dictionary<Guid, Dictionary<ReportingChangeType, ReportingResourceChangeType>> dictionary = new Dictionary<Guid, Dictionary<ReportingChangeType, ReportingResourceChangeType>>();
		HashSet<Guid> hashSet = (from row in _rds.ResourceCustomFields.OfType<ResourceDataSet.ResourceCustomFieldsRow>()
			where row.RowState != DataRowState.Unchanged
			select row).ToSet((ResourceDataSet.ResourceCustomFieldsRow row) => (row.RowState != DataRowState.Deleted) ? row.RES_UID : ((Guid)row["RES_UID", DataRowVersion.Original]));
		HashSet<Guid> hashSet2 = (from row in _rds.ResourceRates.OfType<ResourceDataSet.ResourceRatesRow>()
			where row.RowState != DataRowState.Unchanged
			select row).ToSet((ResourceDataSet.ResourceRatesRow row) => (row.RowState != DataRowState.Deleted) ? row.RES_UID : ((Guid)row["RES_UID", DataRowVersion.Original]));
		HashSet<Guid> hashSet3 = (from row in _rds.CalendarExceptions.OfType<ResourceDataSet.CalendarExceptionsRow>()
			where row.RowState != DataRowState.Unchanged
			select row).ToSet((ResourceDataSet.CalendarExceptionsRow row) => (row.RowState != DataRowState.Deleted) ? row.RES_UID : ((Guid)row["RES_UID", DataRowVersion.Original]));
		foreach (ResourceDataSet.ResourcesRow resource in _rds.Resources)
		{
			Guid key = ((resource.RowState == DataRowState.Deleted) ? ((Guid)resource["RES_UID", DataRowVersion.Original]) : resource.RES_UID);
			ReportingChangeType reportingChangeType = (ReportingChangeType)0;
			ReportingResourceChangeType reportingResourceChangeType = (ReportingResourceChangeType)0;
			switch (resource.RowState)
			{
			case DataRowState.Added:
				reportingChangeType = ReportingChangeType.Add;
				reportingResourceChangeType |= ReportingResourceChangeType.NonTimephasedChange;
				break;
			case DataRowState.Deleted:
				reportingChangeType = ReportingChangeType.Delete;
				reportingResourceChangeType |= ReportingResourceChangeType.All;
				break;
			case DataRowState.Modified:
				reportingChangeType = ReportingChangeType.Alter;
				reportingResourceChangeType |= ReportingResourceChangeType.NonTimephasedChange;
				break;
			case DataRowState.Unchanged:
				if (hashSet.Contains(resource.RES_UID) || hashSet2.Contains(resource.RES_UID) || hashSet3.Contains(resource.RES_UID))
				{
					reportingChangeType = ReportingChangeType.Alter;
					reportingResourceChangeType |= ReportingResourceChangeType.NonTimephasedChange;
				}
				break;
			case DataRowState.Detached:
				_context.Error.FailNowTag(880424289u, ULSCat.msoulscat_PS_ProjectResource);
				break;
			}
			if (resource.RowState != DataRowState.Deleted && ((_FromWinProj ? (_DsAvailabilityAndRates.Tables["Availability"].Rows.Count > 0) : resource.GetResourceAvailabilitiesRows().Any((ResourceDataSet.ResourceAvailabilitiesRow availabilityRow) => availabilityRow.RowState != DataRowState.Unchanged)) || (_CalendarsChangedGuids != null && _CalendarsChangedGuids.ContainsKey(resource.RES_UID)) || (_BaseCalendarsChangedGuids != null && _BaseCalendarsChangedGuids.ContainsKey(resource.RES_UID)) || (_CalendarsChangedData != null && _CalendarsChangedData.ContainsKey(resource.RES_UID)) || _ResWithNewHireDate.ContainsKey(resource.RES_UID) || _ResWithNewTerminationDate.ContainsKey(resource.RES_UID)))
			{
				reportingResourceChangeType |= ReportingResourceChangeType.TimePhasedCapacity;
				if (resource.RowState == DataRowState.Unchanged)
				{
					reportingChangeType = ReportingChangeType.Alter;
				}
			}
			if (reportingChangeType > (ReportingChangeType)0)
			{
				Dictionary<ReportingChangeType, ReportingResourceChangeType> dictionary2 = (dictionary.ContainsKey(key) ? dictionary[key] : new Dictionary<ReportingChangeType, ReportingResourceChangeType>());
				if (dictionary2.ContainsKey(reportingChangeType))
				{
					dictionary2[reportingChangeType] |= reportingResourceChangeType;
				}
				else
				{
					dictionary2.Add(reportingChangeType, reportingResourceChangeType);
				}
				if (dictionary.ContainsKey(key))
				{
					dictionary[key] = dictionary2;
				}
				else
				{
					dictionary.Add(key, dictionary2);
				}
			}
		}
		foreach (DataTable table in _DsAvailabilityAndRates.Tables)
		{
			foreach (DataRow row in table.Rows)
			{
				Guid guid = (Guid)row["RES_UID"];
				if (_rds.Resources.FindByRES_UID(guid) == null)
				{
					ReportingChangeType reportingChangeType = (ReportingChangeType)0;
					ReportingResourceChangeType reportingResourceChangeType = (ReportingResourceChangeType)0;
					switch (row.RowState)
					{
					case DataRowState.Added:
						reportingChangeType = ReportingChangeType.Add;
						break;
					case DataRowState.Deleted:
						reportingChangeType = ReportingChangeType.Delete;
						break;
					case DataRowState.Modified:
						reportingChangeType = ReportingChangeType.Alter;
						break;
					case DataRowState.Detached:
						_context.Error.FailNowTag(946106218u, ULSCat.msoulscat_PS_ProjectResource);
						break;
					}
					reportingResourceChangeType = ((!(table.TableName == "Availability")) ? (reportingResourceChangeType | ReportingResourceChangeType.NonTimephasedChange) : (reportingResourceChangeType | ReportingResourceChangeType.TimePhasedCapacity));
					Dictionary<ReportingChangeType, ReportingResourceChangeType> dictionary3 = (dictionary.ContainsKey(guid) ? dictionary[guid] : new Dictionary<ReportingChangeType, ReportingResourceChangeType>());
					if (dictionary3.ContainsKey(reportingChangeType))
					{
						dictionary3[reportingChangeType] |= reportingResourceChangeType;
					}
					else
					{
						dictionary3.Add(reportingChangeType, reportingResourceChangeType);
					}
					if (dictionary.ContainsKey(guid))
					{
						dictionary[guid] = dictionary3;
					}
					else
					{
						dictionary.Add(guid, dictionary3);
					}
				}
			}
		}
		return dictionary;
	}

	private void SendReportingMessages(Dictionary<Guid, Dictionary<ReportingChangeType, ReportingResourceChangeType>> messages)
	{
		if (messages == null || messages.Count == 0)
		{
			return;
		}
		_context.Error.SendTraceTag(959788919u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Medium, "Notify the reporting store about resource updates.");
		using (BatchQueueNotification.GetInstance(_context))
		{
			foreach (KeyValuePair<Guid, Dictionary<ReportingChangeType, ReportingResourceChangeType>> message in messages)
			{
				Dictionary<ReportingChangeType, ReportingResourceChangeType> value = message.Value;
				if (value.ContainsKey(ReportingChangeType.Delete))
				{
					QueueSystem.SendReportingResourceChanged(_context, message.Key, value[ReportingChangeType.Delete], ReportingChangeType.Delete);
				}
				else if (value.ContainsKey(ReportingChangeType.Add))
				{
					QueueSystem.SendReportingResourceChanged(_context, message.Key, value[ReportingChangeType.Add], ReportingChangeType.Add);
				}
				else if (value.ContainsKey(ReportingChangeType.Alter))
				{
					QueueSystem.SendReportingResourceChanged(_context, message.Key, value[ReportingChangeType.Alter], ReportingChangeType.Alter);
				}
			}
		}
	}
}
