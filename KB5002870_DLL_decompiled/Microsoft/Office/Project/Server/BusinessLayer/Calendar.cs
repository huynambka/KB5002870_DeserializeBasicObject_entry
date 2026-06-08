using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Xml;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Generated;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class Calendar : CalendarBase
{
	private CalendarAdapterUtilities adapterUtilities;

	private CalendarAdapterUtilities AdapterUtilities
	{
		get
		{
			if (adapterUtilities == null)
			{
				adapterUtilities = new CalendarAdapterUtilities(_context);
			}
			return adapterUtilities;
		}
	}

	public Guid StandardCalendarGuid => AdapterUtilities.StandardCalendarGuid;

	public Calendar(IPlatformContext context)
		: base(context)
	{
	}

	public override void CheckOutCalendars(Guid[] array)
	{
		_context.Error.SendTraceTag(913732727u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, $"Start checkout of calendars '{PSDBUtility.GuidArrayToCommaDelimitedString(array)}' by resource '{_context.ResId}'.");
		if (array == null)
		{
			_context.Error.AddGeneralErrorTag(959787620u, ULSCat.msoulscat_PS_ProjectServerGeneral, "array", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		base.CheckOutCalendars(array);
		_context.Error.SendTraceTag(913732728u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, $"End checkout of calendars '{PSDBUtility.GuidArrayToCommaDelimitedString(array)}' by resource '{_context.ResId}'.");
	}

	public override void CheckInCalendars(Guid[] array, bool force)
	{
		_context.Error.SendTraceTag(913732729u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, string.Format("Start {1} checkin of calendars '{0}' by resource '{2}'.", PSDBUtility.GuidArrayToCommaDelimitedString(array), force ? "force" : "", _context.ResId));
		if (array == null)
		{
			_context.Error.AddGeneralErrorTag(959787621u, ULSCat.msoulscat_PS_ProjectServerGeneral, "array", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		base.CheckInCalendars(array, force);
		if (force && !_context.Error.HasErrors)
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)206, (ProjectEntity)4, (ProjectAction)11);
		}
		_context.Error.SendTraceTag(913732730u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, string.Format("End {1} checkin of calendars '{0}' by resource '{2}'.", PSDBUtility.GuidArrayToCommaDelimitedString(array), force ? "force" : "", _context.ResId));
	}

	public void CreateCalendars(CalendarDataSet calendarDataSet, bool validateOnly, bool autoCheckIn)
	{
		_context.Error.SendTraceTag(913732912u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, $"Start create calendars by resource '{_context.ResId}'.");
		try
		{
			Validation.CheckDataRowStatesForCreate(calendarDataSet, _context);
			if (_context.Error.HasErrors)
			{
				return;
			}
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)203, (ProjectEntity)4, (ProjectAction)7);
			ModifyCalendars(calendarDataSet, validateOnly, autoCheckIn);
		}
		finally
		{
			calendarDataSet?.Dispose();
		}
		_context.Error.SendTraceTag(913732913u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, $"End create calendars by resource '{_context.ResId}'.");
	}

	public void DeleteCalendars(Guid[] calendarGuids)
	{
		_context.Error.SendTraceTag(913732914u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, $"Start delete calendars '{PSDBUtility.GuidArrayToCommaDelimitedString(calendarGuids)}' by resource '{_context.ResId}'.");
		if (calendarGuids == null)
		{
			_context.Error.AddGeneralErrorTag(959787622u, ULSCat.msoulscat_PS_ProjectServerGeneral, "array", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		if (calendarGuids.Length > 0)
		{
			using CalendarDataSet calendarDataSet = new CalendarDataSet();
			foreach (Guid cAL_UID in calendarGuids)
			{
				CalendarDataSet.CalendarsRow calendarsRow = calendarDataSet.Calendars.NewCalendarsRow();
				calendarsRow.CAL_UID = cAL_UID;
				calendarsRow.CAL_NAME = "";
				calendarDataSet.Calendars.AddCalendarsRow(calendarsRow);
				calendarsRow.AcceptChanges();
				calendarsRow.Delete();
			}
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)203, (ProjectEntity)4, (ProjectAction)9);
			ModifyCalendars(calendarDataSet, validateOnly: false, autoCheckIn: false);
		}
		_context.Error.SendTraceTag(913732915u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, $"End delete calendars '{PSDBUtility.GuidArrayToCommaDelimitedString(calendarGuids)}' by resource '{_context.ResId}'.");
	}

	public CalendarDataSet ListCalendars()
	{
		bool flag = false;
		if (!new Security(_context).CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageEnterpriseCalendars) && !new Security(_context).CheckUserGlobalPermission(PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional) && !new Security(_context).CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageUsersAndGroups) && !new Security(_context).CheckUserGlobalPermission(PSSecurityGlobalPermission.NewResource))
		{
			Guid[] resourcesResCanViewByViewID = GetSecurityWorkerObject().GetResourcesResCanViewByViewID(PSSecurityCategoryPermission.EditEnterpriseResourceData, Guid.Empty, getEntOnly: false);
			_context.Error.ClearAllGeneralErrors();
			if (resourcesResCanViewByViewID.Length == 0)
			{
				_context.Error.AddGeneralErrorTag(926315833u, ULSCat.msoulscat_PS_ProjectCalendars, "User does not have permission to read the list of calendars", PSErrorID.GeneralSecurityAccessDenied);
				return null;
			}
		}
		CalendarFieldTracker calendarFieldTracker = new CalendarFieldTracker();
		calendarFieldTracker.AddField(CalendarFields.CalendarsCAL_UID);
		calendarFieldTracker.AddField(CalendarFields.CalendarsCAL_NAME);
		calendarFieldTracker.AddField(CalendarFields.CalendarsCAL_IS_STANDARD_CAL);
		calendarFieldTracker.AddField(CalendarFields.CalendarsCAL_CHECKOUTBY);
		CalendarTableDataSet calendarTableDataSet = _context.Dal.Operational.Project.CalGetFullBaseCalendarInformation();
		PhysicalCalendarsDataTableAdapter physicalCalendarTable = new PhysicalCalendarsDataTableAdapter(calendarTableDataSet.Calendars);
		return ConvertPhysicalToLogicalDataSet(physicalCalendarTable, calendarFieldTracker);
	}

	public DataSet ReadCalendar(string calendarUniqueId, bool autoCheckOut)
	{
		Guid[] array = new Guid[1]
		{
			new Guid(calendarUniqueId)
		};
		if (autoCheckOut)
		{
			CheckOutCalendars(array);
		}
		return _context.Dal.Operational.Project.ReadEnterpriseCalendars(array, isBaseCalendar: true);
	}

	public CalendarDataSet ReadCalendarsForCurrentUser(string filterXml)
	{
		if (_context.Security.AccessCheckGlobalAnyOf(new Guid[3]
		{
			PSSecurityGlobalPermission.ManageUsersAndGroups,
			PSSecurityGlobalPermission.ManageEnterpriseCalendars,
			PSSecurityGlobalPermission.NewResource
		}))
		{
			_context.Error.SendTraceTag(16853004u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Medium, "ReadCalendarsForCurrentUser: High-privileged user");
			return ReadCalendars(filterXml, autoCheckOut: false);
		}
		_context.Error.SendTraceTag(16853005u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Medium, "ReadCalendarsForCurrentUser: Low-privileged user");
		HashSet<Guid> securityTrimmedProjectUIDs = GetSecurityWorkerObject().GetSecurityTrimmedProjectUIDs(null, PSSecurityCategoryPermission.OpenProject);
		DataSet calendarsByProjectUIDList = _context.Dal.Operational.Calendar.GetCalendarsByProjectUIDList(securityTrimmedProjectUIDs);
		HashSet<Guid> hashSet = (from r in calendarsByProjectUIDList.Tables[0].AsEnumerable()
			select r.Field<Guid>("CAL_UID")).ToSet();
		hashSet.UnionWith(GetSecurityWorkerObject().GetResourceResCanViewWithAllResourceCategoryPermission());
		if (hashSet.Count != 0)
		{
			return ReadCalendarsInternal(filterXml, autoCheckOut: false, hashSet);
		}
		return new CalendarDataSet();
	}

	public CalendarDataSet ReadCalendars(string xmlFilter, bool autoCheckOut)
	{
		return ReadCalendarsInternal(xmlFilter, autoCheckOut, null);
	}

	private CalendarDataSet ReadCalendarsInternal(string xmlFilter, bool autoCheckOut, HashSet<Guid> calendarUids)
	{
		Filter filter = new Filter();
		if (string.IsNullOrEmpty(xmlFilter))
		{
			_context.Error.AddGeneralErrorTag(896825463u, ULSCat.msoulscat_PS_ProjectCalendars, "The filter parameter cannot be empty.  You must at least specify the table and fields to return.", PSErrorID.CalendarFilterInvalid);
			return null;
		}
		try
		{
			filter.ReadXml(XmlReader.Create(new StringReader(xmlFilter)));
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(896825464u, ULSCat.msoulscat_PS_ProjectCalendars, ex.Message, PSErrorID.CalendarFilterInvalid);
			return null;
		}
		Filter.FieldCollection fields = filter.Fields;
		CalendarFieldTracker calendarFieldTracker = new CalendarFieldTracker();
		for (int i = 0; i < fields.Count; i++)
		{
			calendarFieldTracker.AddField(fields[i].TableName, fields[i].FieldName);
		}
		calendarFieldTracker.AddField(CalendarFields.CalendarsCAL_UID);
		if (calendarFieldTracker.CheckForFieldInCalendarDataSetCalendarExceptions)
		{
			calendarFieldTracker.AddField(CalendarFields.CalendarExceptionsCAL_UID);
		}
		string text = "Calendars";
		Filter filter2 = new Filter();
		filter2.FilterTableName = text;
		Filter.FieldOperator fieldOperator = new Filter.FieldOperator(Filter.FieldOperationType.Equal, "CAL_IS_BASE_CAL", true);
		if (filter.Criteria != null)
		{
			filter2.Criteria = new Filter.LogicalOperator(Filter.LogicalOperationType.And, fieldOperator, filter.Criteria);
		}
		else
		{
			filter2.Criteria = fieldOperator;
		}
		filter2.OrderBy.AddRange(filter.OrderBy);
		filter2.Fields.Add(new Filter.Field(text, "CAL_UID"));
		filter2.Fields.Add(new Filter.Field(text, "CAL_IS_BASE_CAL"));
		if (calendarFieldTracker.CheckForField(CalendarFields.CalendarsCAL_NAME))
		{
			filter2.Fields.Add(new Filter.Field(text, "CAL_NAME"));
		}
		if (calendarFieldTracker.CheckForField(CalendarFields.CalendarsCAL_IS_STANDARD_CAL))
		{
			filter2.Fields.Add(new Filter.Field(text, "CAL_IS_STANDARD_CAL"));
		}
		if (calendarFieldTracker.CheckForField(CalendarFields.CalendarsCAL_CHECKOUTDATE))
		{
			filter2.Fields.Add(new Filter.Field(text, "CAL_CHECKOUTDATE"));
		}
		if (calendarFieldTracker.CheckForField(CalendarFields.CalendarsCAL_CHECKOUTBY))
		{
			filter2.Fields.Add(new Filter.Field(text, "CAL_CHECKOUTBY"));
		}
		if (calendarFieldTracker.CheckForField(CalendarFields.CalendarsCREATED_DATE))
		{
			filter2.Fields.Add(new Filter.Field(text, "CREATED_DATE"));
		}
		if (calendarFieldTracker.CheckForField(CalendarFields.CalendarsMOD_DATE))
		{
			filter2.Fields.Add(new Filter.Field(text, "MOD_DATE"));
		}
		if (calendarFieldTracker.CheckForFieldInCalendarDataSetCalendarExceptions)
		{
			filter2.Fields.Add(new Filter.Field(text, "CAL_INFO"));
		}
		CalendarDataSet calendarDataSet = null;
		using (CalendarTableDataSet calendarTableDataSet = new CalendarTableDataSet())
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add(calendarTableDataSet.Calendars.TableName, "MSP_CALENDARS");
			try
			{
				_context.Error.SendTraceTag(947350640u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Verbose, "Start FilterDal.FillDataSet for ReadCalendars");
				DataStoreEnum dataStoreEnum = DataStoreEnum.PublishedStore;
				using FilterDal.QueryState queryState = new FilterDal.QueryState(dataStoreEnum, calendarTableDataSet, filter2, sessionProvider: _context.Dal, primaryCustomFieldTableLogicalName: null, tableNamesMap: dictionary, joins: null, encodedClaims: null, resUid: Guid.Empty);
				FilterDal filterDal = new FilterDal(_context.Dal, dataStoreEnum);
				filterDal.FillDataSet(queryState);
				if (calendarUids != null)
				{
					HashSet<Guid> baseCalendars = ((calendarUids.Count == 0) ? new HashSet<Guid>() : (from r in _context.Dal.Operational.Project.ReadEnterpriseCalendars(calendarUids.ToArray(), isBaseCalendar: false).Tables[0].AsEnumerable()
						select r.Field<Guid>("CAL_BASE_UID")).ToSet());
					(from r in calendarTableDataSet.Calendars.OfType<CalendarTableDataSet.CalendarsRow>()
						where !baseCalendars.Contains(r.CAL_UID)
						select r).Apply(delegate(CalendarTableDataSet.CalendarsRow r)
					{
						r.Delete();
					});
					calendarTableDataSet.AcceptChanges();
				}
				calendarDataSet = ConvertPhysicalToLogicalDataSet(new PhysicalCalendarsDataTableAdapter(calendarTableDataSet.Calendars), calendarFieldTracker);
			}
			catch (ArgumentException ex2)
			{
				_context.Error.AddGeneralErrorTag(959787623u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex2.Message, PSErrorID.CalendarFilterInvalid);
				return null;
			}
		}
		if (_context.Error.HasErrors)
		{
			return null;
		}
		if (autoCheckOut)
		{
			CheckOutCalendars(PSDBUtility.ExtractArrayOfPrimaryKeysFromDataTable(calendarDataSet.Calendars, includeFromAddedRows: true, includeFromModifiedRows: true, includeFromDeletedRows: true, includeFromUnchangedRows: true));
		}
		return calendarDataSet;
	}

	public void UpdateCalendars(CalendarDataSet calendarDataSet, bool validateOnly, bool autoCheckIn)
	{
		_context.Error.SendTraceTag(913732916u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, $"Start update calendars by resource '{_context.ResId}'.");
		try
		{
			ModifyCalendars(calendarDataSet, validateOnly, autoCheckIn);
		}
		finally
		{
			calendarDataSet?.Dispose();
		}
		_context.Error.SendTraceTag(913732917u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, $"End update calendars by resource '{_context.ResId}'.");
	}

	public void WriteCalendar(DataSet calendarTableDataSet, bool autoCheckIn)
	{
		if (calendarTableDataSet.Tables.Count != 1)
		{
			throw new ArgumentException("", "calendarTableDataSet");
		}
		calendarTableDataSet.Tables[0].PrimaryKey = new DataColumn[1] { calendarTableDataSet.Tables[0].Columns["CAL_UID"] };
		Guid[] array = PSDBUtility.ExtractArrayOfPrimaryKeysFromDataTable(calendarTableDataSet.Tables[0], includeFromAddedRows: false, includeFromModifiedRows: true, includeFromDeletedRows: true, includeFromUnchangedRows: true);
		ArrayList arrayList = new ArrayList(array.Length);
		using (DataSet dataSet = _context.Dal.Operational.Project.ReadEnterpriseCalendars(array, isBaseCalendar: true))
		{
			if (dataSet.Tables.Count == 1)
			{
				PhysicalCalendarsDataTableAdapter physicalCalendarsDataTableAdapter = new PhysicalCalendarsDataTableAdapter(dataSet.Tables[0]);
				PhysicalCalendarsDataTableAdapter physicalCalendarsDataTableAdapter2 = new PhysicalCalendarsDataTableAdapter(calendarTableDataSet.Tables[0]);
				for (int i = 0; i < physicalCalendarsDataTableAdapter2.Count; i++)
				{
					PhysicalCalendarsDataRowAdapter physicalCalendarsDataRowAdapter = physicalCalendarsDataTableAdapter2[i];
					switch (physicalCalendarsDataRowAdapter.RowState)
					{
					default:
						_context.Error.AddRowErrorTag(880375652u, ULSCat.msoulscat_PS_ProjectCalendars, physicalCalendarsDataRowAdapter, PSErrorID.GeneralInvalidDataRowState);
						break;
					case DataRowState.Modified:
						arrayList.Add(physicalCalendarsDataRowAdapter.CAL_UID);
						break;
					case DataRowState.Unchanged:
					{
						bool flag = true;
						for (int j = 0; j < physicalCalendarsDataTableAdapter.Count; j++)
						{
							PhysicalCalendarsDataRowAdapter physicalCalendarsDataRowAdapter2 = physicalCalendarsDataTableAdapter[j];
							if (physicalCalendarsDataRowAdapter2.CAL_UID.Equals(physicalCalendarsDataRowAdapter.CAL_UID))
							{
								flag = false;
								break;
							}
						}
						if (flag)
						{
							physicalCalendarsDataRowAdapter.SetAdded();
							break;
						}
						arrayList.Add(physicalCalendarsDataRowAdapter.CAL_UID);
						physicalCalendarsDataRowAdapter.SetModified();
						break;
					}
					case DataRowState.Added:
						break;
					}
					if (physicalCalendarsDataRowAdapter.RowState == DataRowState.Added)
					{
						using CalendarTableDataSet calendarTableDataSet2 = _context.Dal.Operational.Project.ReadMatchingCalendarInfo(physicalCalendarsDataRowAdapter.CAL_NAME);
						CalendarTableDataSet.CalendarsDataTable calendars = calendarTableDataSet2.Calendars;
						if (calendars != null)
						{
							for (int k = 0; k < calendars.Count; k++)
							{
								if (!calendars[k].CAL_UID.Equals(physicalCalendarsDataRowAdapter.CAL_UID))
								{
									_context.Error.AddRowErrorTag(926315873u, ULSCat.msoulscat_PS_ProjectCalendars, physicalCalendarsDataRowAdapter, PSErrorID.GeneralDuplicatedNames, string.Empty);
									break;
								}
							}
						}
					}
					if (!physicalCalendarsDataRowAdapter.IsCAL_INFONull() && physicalCalendarsDataRowAdapter.CAL_INFO.Length == 0)
					{
						physicalCalendarsDataRowAdapter.CAL_INFO = null;
					}
					physicalCalendarsDataRowAdapter.CAL_IS_BASE_CAL = true;
				}
			}
		}
		if (_context.Error.HasErrors)
		{
			return;
		}
		VerifyCheckedOutCalendars((Guid[])arrayList.ToArray(typeof(Guid)));
		if (_context.Error.HasErrors)
		{
			return;
		}
		PhysicalCalendarsDataTableAdapter physicalCalendarsDataTableAdapter3 = new PhysicalCalendarsDataTableAdapter(calendarTableDataSet.Tables[0]);
		int count = physicalCalendarsDataTableAdapter3.Count;
		for (int l = 0; l < count; l++)
		{
			ProjectErrorInformation errorInformation = null;
			_context.Dal.Operational.Dataedit.GetCalendarDataFromDataRow(physicalCalendarsDataTableAdapter3, l, ref errorInformation);
			Validation.LogErrorInformation(physicalCalendarsDataTableAdapter3[l], _context, errorInformation);
		}
		if (_context.Error.HasErrors)
		{
			return;
		}
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		List<IPreEventArgs> retPreEventArgs;
		CalendarEventManager.StorePostMethodsToFire storePostMethodsToFire = HandlePreEventThrowing(calendarTableDataSet, serverEventManager, out retPreEventArgs);
		if (_context.Error.HasErrors || retPreEventArgs.Exists((IPreEventArgs parg) => parg.Cancel))
		{
			_context.Error.SendTraceTag(2154651u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Medium, "Pre Event throwing has errors. Context has Errors: {0} PreEvent args Cancel:{1}", _context.Error.HasErrors, retPreEventArgs.Exists((IPreEventArgs parg) => parg.Cancel));
		}
		else
		{
			WriteCalendarTableDataSet(calendarTableDataSet, autoCheckIn, null);
			if (!_context.Error.HasErrors)
			{
				storePostMethodsToFire.FireAllStoredPostMethods();
			}
		}
	}

	private CalendarDataSet ConvertPhysicalToLogicalDataSet(PhysicalCalendarsDataTableAdapter physicalCalendarTable, CalendarFieldTracker logicalFieldsTracker)
	{
		CalendarDataSet calendarDataSet = new CalendarDataSet();
		CalendarDataSetAdapter calendarDataSetAdapter = new CalendarDataSetAdapter(calendarDataSet);
		calendarDataSetAdapter.SetTracker(logicalFieldsTracker);
		AdapterUtilities.ConvertPhysicalToLogicalDataSet(physicalCalendarTable, calendarDataSetAdapter, isBaseCalendar: true);
		return calendarDataSet;
	}

	private CalendarEventManager.StorePostMethodsToFire HandlePreEventThrowing(DataSet calendarDataSet, ServerEventManager sem, out List<IPreEventArgs> retPreEventArgs)
	{
		CalendarEventManager.StorePostMethodsToFire storePostMethodsToFire = new CalendarEventManager.StorePostMethodsToFire(_context, sem.Calendar);
		retPreEventArgs = new List<IPreEventArgs>();
		Guid[] array = PSDBUtility.ExtractArrayOfPrimaryKeysFromDataTable(calendarDataSet.Tables[0], includeFromAddedRows: false, includeFromModifiedRows: false, includeFromDeletedRows: true, includeFromUnchangedRows: false);
		bool flag = false;
		bool flag2 = false;
		foreach (DataRow row in calendarDataSet.Tables[0].Rows)
		{
			if (row.RowState == DataRowState.Added)
			{
				flag = true;
			}
			if (row.RowState == DataRowState.Modified)
			{
				flag2 = true;
			}
			if (flag && flag2)
			{
				break;
			}
		}
		if (flag)
		{
			CalendarPreEventArgs e = new CalendarPreEventArgs(calendarDataSet);
			retPreEventArgs.Add(sem.Calendar.FireCreating(_context, e));
			CalendarPostEventArgs args = new CalendarPostEventArgs(calendarDataSet);
			storePostMethodsToFire.AddPostMethod(CalendarEventManager.CalendarPostEventMethods.FireCreated, args);
		}
		if (flag2)
		{
			CalendarPreEventArgs e2 = new CalendarPreEventArgs(calendarDataSet);
			retPreEventArgs.Add(sem.Calendar.FireChanging(_context, e2));
			CalendarPostEventArgs args2 = new CalendarPostEventArgs(calendarDataSet);
			storePostMethodsToFire.AddPostMethod(CalendarEventManager.CalendarPostEventMethods.FireChanged, args2);
		}
		if (array != null && array.Length > 0)
		{
			CalendarDeletePreEventArgs e3 = new CalendarDeletePreEventArgs(array);
			retPreEventArgs.Add(sem.Calendar.FireDeleting(_context, e3));
			CalendarDeletePostEventArgs args3 = new CalendarDeletePostEventArgs(array);
			storePostMethodsToFire.AddPostMethod(CalendarEventManager.CalendarPostEventMethods.FireDeleted, args3);
		}
		return storePostMethodsToFire;
	}

	private void ModifyCalendars(CalendarDataSet calendarDataSet, bool validateOnly, bool autoCheckIn)
	{
		CalendarTableDataSet calendarTableDataSet = null;
		ServerEventManager serverEventManager = null;
		CalendarEventManager.StorePostMethodsToFire storePostMethodsToFire = null;
		try
		{
			CalendarDataSetAdapter calendarDataSetAdapter = new CalendarDataSetAdapter(calendarDataSet);
			Guid[] array = PSDBUtility.ExtractArrayOfPrimaryKeysFromDataTable(calendarDataSet.Calendars, includeFromAddedRows: false, includeFromModifiedRows: true, includeFromDeletedRows: true, includeFromUnchangedRows: true);
			VerifyCheckedOutCalendars(array);
			if (_context.Error.HasErrors)
			{
				return;
			}
			PreprocessedCalendarsInformation calendarsInformation = AdapterUtilities.PreprocessCalendarDataSet(calendarDataSetAdapter, validateOnly, resourceCalendar: false);
			if (_context.Error.HasErrors)
			{
				return;
			}
			calendarTableDataSet = new CalendarAdapterUtilities(_context).CreateCalendarTableDataSet(calendarDataSetAdapter, calendarsInformation);
			bool flag = false;
			if (!_context.Error.HasErrors && !validateOnly)
			{
				serverEventManager = ServerEventManager.GetServerEventManager(_context);
				storePostMethodsToFire = HandlePreEventThrowing(calendarDataSet, serverEventManager, out var retPreEventArgs);
				flag = retPreEventArgs.Exists((IPreEventArgs parg) => parg.Cancel);
				if (_context.Error.HasErrors || flag)
				{
					_context.Error.SendTraceTag(2154652u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Medium, "Pre Event throwing has errors. Context has Errors: {0} PreEvent args Cancel:{1}", _context.Error.HasErrors, flag);
				}
			}
			calendarsInformation = null;
			if (!_context.Error.HasErrors && !validateOnly && !flag)
			{
				WriteCalendarTableDataSet(calendarTableDataSet, autoCheckIn, calendarDataSetAdapter);
			}
			if (!_context.Error.HasErrors && serverEventManager != null && storePostMethodsToFire != null && !flag)
			{
				storePostMethodsToFire.FireAllStoredPostMethods();
			}
		}
		finally
		{
			if (calendarDataSet != null)
			{
				calendarDataSet.Dispose();
				calendarDataSet = null;
			}
			if (calendarTableDataSet != null)
			{
				calendarTableDataSet.Dispose();
				calendarTableDataSet = null;
			}
		}
	}

	private DataSet AddRevisionCounterInfoToCalendarTables(DataSet calendarTableDataSet)
	{
		DataTable dataTable = calendarTableDataSet.Tables[0];
		int count = dataTable.Rows.Count;
		if (count == 0)
		{
			return null;
		}
		int ordinal = dataTable.Columns["CAL_UID"].Ordinal;
		Guid[] array = new Guid[count];
		for (int i = 0; i < count; i++)
		{
			if (dataTable.Rows[i].RowState == DataRowState.Modified || dataTable.Rows[i].RowState == DataRowState.Added)
			{
				ref Guid reference = ref array[i];
				reference = (Guid)dataTable.Rows[i][ordinal];
			}
		}
		DataSet dataSet = AcquireNextRevisionCounter(array);
		DataTable dataTable2 = null;
		if (dataSet.Tables.Count > 0)
		{
			dataTable2 = dataSet.Tables[0];
			dataTable2.PrimaryKey = new DataColumn[1] { dataTable2.Columns[0] };
		}
		RevisionCounters.MergeRevisionCounterDataSet(dataTable, dataTable2, ordinal);
		RevisionCounters.RemoveDeletedElementsFromRevsionCounterDataset(dataTable2, dataTable, ordinal);
		return dataSet;
	}

	public DataSet AcquireNextRevisionCounter(Guid[] calendars)
	{
		using DAL dAL = DAL.GetInstanceWithReadWriteAccess(_context);
		return dAL.Operational.Calendar.AcquireNextCalendarRevisionCounter(calendars);
	}

	public void SetCurrentResourceRevisionCounter(DataTable currentRevisionCounterTable)
	{
		_context.Dal.Operational.Calendar.WriteCurrentRevisionCounter(currentRevisionCounterTable);
	}

	public void WriteCalendarTableDataSet(DataSet calendarTableDataSetOriginal, bool autoCheckIn, CalendarDataSetAdapter calendarDataSetAdapter)
	{
		if (calendarTableDataSetOriginal.Tables[0].Rows.Count == 0)
		{
			return;
		}
		DataSet dataSet = calendarTableDataSetOriginal.Copy();
		DataSet dataSet2 = AddRevisionCounterInfoToCalendarTables(dataSet);
		_context.Dal.BeginTransaction();
		try
		{
			try
			{
				_context.Dal.Operational.Project.WriteCalendarsViaADONET(dataSet);
				if (dataSet2.Tables.Count > 0)
				{
					RevisionCounters.PrepareToSetCurrentRevCounter(dataSet2.Tables[0], "CAL_CURRENT_REV_COUNTER", "CAL_CURRENT_REV_RANK");
					SetCurrentResourceRevisionCounter(dataSet2.Tables[0]);
				}
			}
			catch (SqlException exception)
			{
				if (!exception.IsPrimaryKeyException())
				{
					throw;
				}
				if (calendarDataSetAdapter != null)
				{
					AdapterUtilities.PreprocessCalendarDataSet(calendarDataSetAdapter, validateOnly: false, resourceCalendar: false);
				}
				_context.Error.FailIfFalseTag(880375654u, ULSCat.msoulscat_PS_ProjectCalendars, _context.Error.HasErrors);
			}
			if (!_context.Error.HasErrors)
			{
				if (autoCheckIn)
				{
					Guid[] array = PSDBUtility.ExtractArrayOfPrimaryKeysFromDataTable(dataSet.Tables[0], includeFromAddedRows: false, includeFromModifiedRows: true, includeFromDeletedRows: false, includeFromUnchangedRows: false);
					base.CheckInCalendars(array, force: false);
				}
				else
				{
					Guid[] array2 = PSDBUtility.ExtractArrayOfPrimaryKeysFromDataTable(dataSet.Tables[0], includeFromAddedRows: true, includeFromModifiedRows: false, includeFromDeletedRows: false, includeFromUnchangedRows: true);
					base.CheckOutCalendars(array2);
				}
			}
		}
		finally
		{
			if (!_context.Error.HasErrors)
			{
				_context.Dal.CommitTransaction();
				PhysicalCalendarsDataTableAdapter physicalCalendarsDataTableAdapter = new PhysicalCalendarsDataTableAdapter(dataSet.Tables[0]);
				for (int i = 0; i < physicalCalendarsDataTableAdapter.Count; i++)
				{
					PhysicalCalendarsDataRowAdapter physicalCalendarsDataRowAdapter = physicalCalendarsDataTableAdapter[i];
					bool flag = false;
					if (physicalCalendarsDataRowAdapter.RowState == DataRowState.Deleted)
					{
						physicalCalendarsDataRowAdapter.RejectChanges();
						flag = true;
					}
					QueueSystem.SendBaseCalendarChanged(_context, physicalCalendarsDataTableAdapter[i].CAL_UID);
					if (flag)
					{
						physicalCalendarsDataRowAdapter.Delete();
					}
				}
			}
			else
			{
				_context.Dal.RollbackTransaction();
			}
		}
	}
}
