using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.JsonUtilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class Driver : BusinessObject
{
	public Driver(IPlatformContext context)
		: base(context)
	{
	}

	public void CreateDriver(DriverDataSet dsDriver)
	{
		_context.Error.SendTraceTag(1919641720u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering CreateDriver"));
		if (ValidateDriverDataSet(dsDriver, forAdd: true))
		{
			SetupDriverDataSet(dsDriver);
			DriverDal driver = _context.Dal.Operational.Driver;
			try
			{
				AuditLogger.LogAudit(_context, (SharePointAuditOperation)211, (ProjectEntity)1);
				driver.UpdateDriversViaADONET(dsDriver);
			}
			catch (Exception ex)
			{
				_context.Error.AddGeneralErrorTag(1919641721u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ex.Message, PSErrorID.OptimizerCannotCreateDriver, null);
			}
			_context.Error.SendTraceTag(1919641722u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving CreateDriver"));
		}
	}

	public DriverDataSet ReadDriverList()
	{
		_context.Error.SendTraceTag(1919641953u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering ReadDriverList"));
		DriverDataSet allDrivers = _context.Dal.Operational.Driver.GetAllDrivers();
		_context.Error.SendTraceTag(1919641954u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving ReadDriverList"));
		return allDrivers;
	}

	public DriverDataSet ReadDriverImpactStatements(Guid[] driverUidList)
	{
		_context.Error.SendTraceTag(1651403316u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering GetDriverImpactStatements"));
		DriverDataSet driverImpactStatements = _context.Dal.Operational.Driver.GetDriverImpactStatements(PSDBUtility.GuidArrayToCommaDelimitedString(driverUidList));
		_context.Error.SendTraceTag(1651403317u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving GetDriverImpactStatements"));
		return driverImpactStatements;
	}

	public DriverDataSet ReadDriver(Guid driverUid)
	{
		_context.Error.SendTraceTag(1919641955u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, "Entering ReadDriver for driver {0}", driverUid);
		DriverDataSet driver = _context.Dal.Operational.Driver.GetDriver(driverUid);
		if (driver == null || driver.Driver == null || driver.Driver.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(1919641956u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "Driver", PSErrorID.GeneralItemDoesNotExist);
		}
		_context.Error.SendTraceTag(1919641957u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, "Leaving ReadDriver for driver {0}", driverUid);
		DriverDataSet driver2 = _context.Dal.Operational.Driver.GetDriver(driverUid);
		_context.Error.SendTraceTag(1919641958u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, "Leaving ReadDriver for driver {0}", driverUid);
		return driver2;
	}

	public void DeleteDrivers(Guid[] driverUids)
	{
		_context.Error.SendTraceTag(1919641959u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, "Entering DeleteDrivers");
		ValidateDriversForDelete(driverUids);
		if (!_context.Error.HasErrors)
		{
			_context.Dal.BeginTransaction();
			try
			{
				AuditLogger.LogAudit(_context, (SharePointAuditOperation)211, (ProjectEntity)1);
				_context.Dal.Operational.Driver.DeleteDrivers(PSDBUtility.GuidArrayToCommaDelimitedString(driverUids));
				_context.Dal.CommitTransaction();
			}
			catch (Exception ex)
			{
				_context.Dal.RollbackTransaction();
				_context.Error.AddGeneralErrorTag(1919641960u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ex.Message, PSErrorID.OptimizerCannotDeleteDriver, string.Empty, string.Empty, string.Empty, string.Empty);
			}
			_context.Error.SendTraceTag(1919641961u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, "Leaving DeleteDrivers");
		}
	}

	public DriverDataSet UpdateDriver(DriverDataSet dsDriver)
	{
		_context.Error.SendTraceTag(1919641962u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering UpdateDriver"));
		if (dsDriver.Driver.Count == 0 || !ValidateDriverDataSet(dsDriver, forAdd: false))
		{
			return dsDriver;
		}
		try
		{
			SetupDriverDataSet(dsDriver);
			DriverDal driver = _context.Dal.Operational.Driver;
			DriverDataSet driverDataSet = ReadDriver(dsDriver.Driver[0].DRIVER_UID);
			for (int num = dsDriver.DriverImpactStatements.Count - 1; num >= 0; num--)
			{
				DriverDataSet.DriverImpactStatementsRow driverImpactStatementsRow = dsDriver.DriverImpactStatements[num];
				if (driverDataSet.DriverImpactStatements.FindByDRIVER_UIDPROJECT_IMPACT_CF_UIDLT_STRUCT_UID(driverImpactStatementsRow.DRIVER_UID, driverImpactStatementsRow.PROJECT_IMPACT_CF_UID, driverImpactStatementsRow.LT_STRUCT_UID) != null)
				{
					if (driverImpactStatementsRow.DESCRIPTION.Trim().Length == 0 && driverImpactStatementsRow.RowState != DataRowState.Deleted)
					{
						driverImpactStatementsRow.AcceptChanges();
						driverImpactStatementsRow.Delete();
					}
					else
					{
						driverImpactStatementsRow.AcceptChanges();
						driverImpactStatementsRow.SetModified();
					}
				}
				else if (driverImpactStatementsRow.DESCRIPTION.Trim().Length == 0 && driverImpactStatementsRow.RowState != DataRowState.Deleted)
				{
					driverImpactStatementsRow.Delete();
				}
			}
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)211, (ProjectEntity)1);
			driver.UpdateDriversViaADONET(dsDriver);
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(1919641963u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ex.Message, PSErrorID.OptimizerCannotUpdateDriver, null);
		}
		dsDriver.AcceptChanges();
		_context.Error.SendTraceTag(1919641964u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving UpdateDriver"));
		return dsDriver;
	}

	public DriverPrioritizationDataSet ReadPrioritization(Guid prioritizationUid)
	{
		_context.Error.SendTraceTag(1919641970u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, "Entering ReadPrioritization for prioritizationUid = {0}", prioritizationUid);
		DriverPrioritizationDataSet driverPrioritizationDataSet = _context.Dal.Operational.Driver.ReadPrioritizationSession(prioritizationUid);
		if (driverPrioritizationDataSet == null || driverPrioritizationDataSet.Prioritization == null || driverPrioritizationDataSet.Prioritization.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(1919641971u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "PrioritizationSession", PSErrorID.GeneralItemDoesNotExist);
		}
		_context.Error.SendTraceTag(1919641972u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, "Leaving ReadPrioritization for prioritizationUid = {0}", prioritizationUid);
		return driverPrioritizationDataSet;
	}

	public DriverPrioritizationDataSet CreatePrioritization(DriverPrioritizationDataSet driverPrioritizationDataSet)
	{
		_context.Error.SendTraceTag(1919641973u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, "Entering CreatePrioritization");
		if (!ValidateDriverPrioritizationDataSet(driverPrioritizationDataSet, forAdd: true, out var PrioritizationEntriesChanged, out var DriverRelationsChanged))
		{
			return driverPrioritizationDataSet;
		}
		try
		{
			SetupDriverPrioritizationDataSet(driverPrioritizationDataSet);
			if (PrioritizationEntriesChanged || DriverRelationsChanged)
			{
				CalculateDriverPriorities(driverPrioritizationDataSet);
			}
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)211, (ProjectEntity)2);
			_context.Dal.Operational.Driver.UpdateDriverPrioritizationSessionsViaADONET(driverPrioritizationDataSet);
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(1919641974u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ex.Message, PSErrorID.OptimizerCannotCreatePrioritization, null);
		}
		driverPrioritizationDataSet.AcceptChanges();
		_context.Error.SendTraceTag(1919641975u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, "Leaving CreatePrioritization");
		return driverPrioritizationDataSet;
	}

	public void DeletePrioritizations(Guid[] prioritizationUids)
	{
		_context.Error.SendTraceTag(1919641976u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, "Entering DeletePrioritizations");
		if (ValidateDriverPrioritizationForDelete(prioritizationUids))
		{
			_context.Dal.BeginTransaction();
			try
			{
				AuditLogger.LogAudit(_context, (SharePointAuditOperation)211, (ProjectEntity)2);
				_context.Dal.Operational.Driver.DeletePrioritizationSessions(PSDBUtility.GuidArrayToCommaDelimitedString(prioritizationUids));
				_context.Dal.CommitTransaction();
			}
			catch (Exception ex)
			{
				_context.Dal.RollbackTransaction();
				_context.Error.AddGeneralErrorTag(1919641977u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ex.Message, PSErrorID.OptimizerCannotDeletePrioritization, null);
			}
			_context.Error.SendTraceTag(1919641978u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, "Leaving DeletePrioritizations");
		}
	}

	public DriverPrioritizationDataSet UpdatePrioritization(DriverPrioritizationDataSet driverPrioritizationDataSet)
	{
		_context.Error.SendTraceTag(1919642209u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, "Entering UpdatePrioritization");
		bool PrioritizationEntriesChanged = false;
		bool DriverRelationsChanged = false;
		if (!ValidateDriverPrioritizationDataSet(driverPrioritizationDataSet, forAdd: false, out PrioritizationEntriesChanged, out DriverRelationsChanged))
		{
			return driverPrioritizationDataSet;
		}
		try
		{
			SetupDriverPrioritizationDataSet(driverPrioritizationDataSet);
			if (PrioritizationEntriesChanged || DriverRelationsChanged)
			{
				CalculateDriverPriorities(driverPrioritizationDataSet);
			}
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)211, (ProjectEntity)2);
			_context.Dal.Operational.Driver.UpdateDriverPrioritizationSessionsViaADONET(driverPrioritizationDataSet);
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(1919642210u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ex.Message, PSErrorID.OptimizerCannotUpdatePrioritization, null);
		}
		driverPrioritizationDataSet.AcceptChanges();
		_context.Error.SendTraceTag(1919642211u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, "Leaving UpdatePrioritization");
		return driverPrioritizationDataSet;
	}

	public DriverPrioritizationDataSet ReadPrioritizationList()
	{
		_context.Error.SendTraceTag(1919642212u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, "Entering ReadPrioritizationList");
		DriverPrioritizationDataSet result = _context.Dal.Operational.Driver.ReadPrioritizationSessionList();
		_context.Error.SendTraceTag(1919642213u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, "Leaving ReadPrioritizationList");
		return result;
	}

	private bool ValidateDriverDataSet(DriverDataSet ds, bool forAdd)
	{
		if (ds == null)
		{
			_context.Error.AddGeneralErrorTag(1919642219u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "driver", PSErrorID.GeneralParameterCannotBeNull);
			return false;
		}
		if (ds.Driver == null || ds.DriverImpactStatements == null)
		{
			_context.Error.AddGeneralErrorTag(1919642220u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "driver", PSErrorID.GeneralDataTableCannotBeNull);
			return false;
		}
		try
		{
			ds.EnforceConstraints = true;
		}
		catch (ConstraintException ex)
		{
			_context.Error.AddGeneralErrorTag(1919642221u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ex.Message, PSErrorID.GeneralDatasetConstraints);
			return false;
		}
		DriverDataSet.DriverDataTable driver = _context.Dal.Operational.Driver.GetAllDrivers().Driver;
		ValidateDrivers(ds, forAdd, driver);
		ValidateDriverImpactStatements(ds, forAdd);
		ValidateDriverDepartments(ds, forAdd);
		return !_context.Error.HasErrors;
	}

	private void ValidateDriverDepartments(DriverDataSet ds, bool forAdd)
	{
		DepartmentsDataSet departmentsDataSet = _context.Dal.Operational.Admin.ReadDepartments(_context.LCID);
		foreach (DriverDataSet.DriverDepartmentsRow row in ds.DriverDepartments.Rows)
		{
			if (forAdd && (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Modified))
			{
				_context.Error.AddGeneralErrorTag(880245348u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "DriverDepartments", PSErrorID.GeneralOnlyInsertsAllowed, null);
			}
			else if (row.RowState != DataRowState.Unchanged && row.RowState != DataRowState.Deleted && departmentsDataSet != null && departmentsDataSet.Departments.FindByDEPARTMENT_UID(row.DEPARTMENT_UID) == null)
			{
				_context.Error.AddRowErrorTag(880245349u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "DEPARTMENT_UID", PSErrorID.OptimizerInvalidDepartmentUid);
			}
		}
	}

	private void ValidateDrivers(DriverDataSet ds, bool forAdd, DriverDataSet.DriverDataTable existingDrivers)
	{
		if (ds.Driver.Rows.Count > 1)
		{
			_context.Error.AddGeneralErrorTag(1919642222u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "Drivers", forAdd ? PSErrorID.OptimizerCannotCreateMultipleDrivers : PSErrorID.OptimizerCannotUpdateMultipleDrivers, null);
			return;
		}
		foreach (DriverDataSet.DriverRow item in ds.Driver)
		{
			if (item.RowState == DataRowState.Unchanged)
			{
				continue;
			}
			if (item.RowState == DataRowState.Deleted)
			{
				_context.Error.AddGeneralErrorTag(1919642223u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "Drivers", PSErrorID.GeneralOnlyUpdatesAllowed, null);
				continue;
			}
			if (forAdd && item.RowState == DataRowState.Modified)
			{
				_context.Error.AddGeneralErrorTag(1919642224u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "Drivers", PSErrorID.GeneralOnlyInsertsAllowed, null);
				continue;
			}
			if (!forAdd && existingDrivers.FindByDRIVER_UID(item.DRIVER_UID) == null)
			{
				_context.Error.AddRowErrorTag(1919642225u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, item, "DRIVER_UID", PSErrorID.OptimizerInvalidDriverUid);
			}
			if (!_context.Dal.Operational.Driver.CheckDuplicateDriverName(item.DRIVER_NAME, forAdd ? Guid.Empty : item.DRIVER_UID))
			{
				_context.Error.AddRowErrorTag(1919642226u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, item, "DRIVER_NAME", PSErrorID.GeneralDuplicatedNames, item.DRIVER_NAME);
			}
			if (item.DRIVER_NAME.Length == 0)
			{
				_context.Error.AddRowErrorTag(1919642227u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, item, "DRIVER_NAME", PSErrorID.GeneralNameCannotBeBlank);
			}
			if (item.DRIVER_NAME.Length > 255)
			{
				_context.Error.AddRowErrorTag(1919642228u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, item, "DRIVER_NAME", PSErrorID.GeneralNameTooLong);
			}
			if (!item.IsDRIVER_DESCRIPTIONNull() && item.DRIVER_DESCRIPTION.Length > 1000)
			{
				_context.Error.AddRowErrorTag(1919642229u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, item, "DRIVER_DESCRIPTION", PSErrorID.GeneralDescTooLong);
			}
		}
	}

	private void ValidateDriverImpactStatements(DriverDataSet ds, bool forAdd)
	{
		foreach (DriverDataSet.DriverImpactStatementsRow row in ds.DriverImpactStatements.Rows)
		{
			if (forAdd && (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Modified))
			{
				_context.Error.AddGeneralErrorTag(1919642230u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "DriverImpactStatements", PSErrorID.GeneralOnlyInsertsAllowed, null);
			}
			else if (row.RowState != DataRowState.Unchanged && row.RowState != DataRowState.Deleted)
			{
				if (row.PROJECT_IMPACT_CF_UID != CustomField.PROJECT_IMPACT_MD_PROP_UID)
				{
					_context.Error.AddRowErrorTag(1919642231u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, row, "PROJECT_IMPACT_CF_UID", PSErrorID.OptimizerInvalidCustomFieldUid);
				}
				if (Guid.Empty.Equals(LookupTables.IsValidProjectImpact(row.LT_STRUCT_UID)))
				{
					_context.Error.AddRowErrorTag(1919642232u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, row, "LT_STRUCT_UID", PSErrorID.OptimizerInvalidProjectImpactValue);
				}
				if (!row.IsDESCRIPTIONNull() && row.DESCRIPTION.Length > 1000)
				{
					_context.Error.AddRowErrorTag(1919642233u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, row, "DESCRIPTION", PSErrorID.GeneralDescTooLong);
				}
			}
		}
	}

	private void ValidateDriversForDelete(Guid[] driverUids)
	{
		using (DriverDataSet driverDataSet = _context.Dal.Operational.Driver.GetAllDrivers())
		{
			if (driverDataSet == null || driverDataSet.Driver == null || driverDataSet.Driver.Count == 0)
			{
				_context.Error.AddGeneralErrorTag(1919642234u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "Driver", PSErrorID.GeneralItemDoesNotExist);
				return;
			}
			foreach (Guid dRIVER_UID in driverUids)
			{
				if (driverDataSet.Driver.FindByDRIVER_UID(dRIVER_UID) == null)
				{
					_context.Error.AddGeneralErrorTag(1919642465u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "driver", PSErrorID.GeneralItemDoesNotExist, null);
				}
			}
		}
		using DataSet dataSet = _context.Dal.Operational.Driver.GetPrioritizationsForDriver(driverUids);
		if (dataSet == null || dataSet.Tables.Count <= 0 || dataSet.Tables[0].Rows.Count <= 0)
		{
			return;
		}
		foreach (DataRow row in dataSet.Tables[0].Rows)
		{
			_context.Error.AddRowErrorTag(1919642466u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, row, PSErrorID.OptimizerCannotDeleteDriver, (Guid)row["DRIVER_UID"], row["DRIVER_NAME"].ToString(), (Guid)row["PRIORITIZATION_UID"], row["PRIORITIZATION_NAME"].ToString());
		}
	}

	private void SetupDriverDataSet(DriverDataSet ds)
	{
		Guid resId = _context.ResId;
		foreach (DriverDataSet.DriverRow row in ds.Driver.Rows)
		{
			if (row.RowState != DataRowState.Deleted && row.RowState != DataRowState.Unchanged)
			{
				if (row.RowState == DataRowState.Added)
				{
					Guid cREATED_BY_RES_UID = (row.LAST_UPDATED_BY_RES_UID = resId);
					row.CREATED_BY_RES_UID = cREATED_BY_RES_UID;
				}
				else if (row.RowState == DataRowState.Modified)
				{
					row.LAST_UPDATED_BY_RES_UID = resId;
				}
			}
		}
	}

	public Guid[] GetDriverUidsWithProjectImpactValues()
	{
		_context.Error.SendTraceTag(930691129u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering GetDriverUidsWithProjectImpactValues"));
		Guid[] array = null;
		DataSet driverUidsWithProjectImpactValues = _context.Dal.Operational.Driver.GetDriverUidsWithProjectImpactValues();
		if (driverUidsWithProjectImpactValues != null)
		{
			DataTable dataTable = driverUidsWithProjectImpactValues.Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				array = new Guid[dataTable.Rows.Count];
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					DataRow dataRow = dataTable.Rows[i];
					ref Guid reference = ref array[i];
					reference = (Guid)dataRow[0];
				}
			}
		}
		_context.Error.SendTraceTag(930691169u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving GetDriverUidsWithProjectImpactValues"));
		return array;
	}

	private void ValidateDriverRelations(DriverPrioritizationDataSet ds, bool forAdd, List<Guid> prioritizationUidList, out bool DriverRelationsChanged)
	{
		DriverRelationsChanged = false;
		if (ds.DriverRelations.GetChanges() == null)
		{
			return;
		}
		for (int num = ds.DriverRelations.Rows.Count - 1; num >= 0; num--)
		{
			DriverPrioritizationDataSet.DriverRelationsRow driverRelationsRow = ds.DriverRelations[num];
			if (driverRelationsRow.RowState != DataRowState.Unchanged)
			{
				DriverRelationsChanged = true;
				if (forAdd && (driverRelationsRow.RowState == DataRowState.Deleted || driverRelationsRow.RowState == DataRowState.Modified))
				{
					_context.Error.AddGeneralErrorTag(1919642467u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "DriverRelations", PSErrorID.GeneralOnlyInsertsAllowed, null);
				}
				else
				{
					Guid item = ((driverRelationsRow.RowState == DataRowState.Deleted) ? new Guid(driverRelationsRow[ds.PrioritizationEntries.PRIORITIZATION_UIDColumn.ColumnName, DataRowVersion.Original].ToString()) : driverRelationsRow.PRIORITIZATION_UID);
					if (!prioritizationUidList.Contains(item))
					{
						prioritizationUidList.Add(item);
					}
					if (driverRelationsRow.RowState != DataRowState.Deleted)
					{
						if (!LookupTables.IsValidRelativeImportance(driverRelationsRow.LT_STRUCT_UID))
						{
							_context.Error.AddRowErrorTag(1919642468u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, driverRelationsRow, "LT_STRUCT_UID", PSErrorID.OptimizerInvalidRelativeImportanceValue, null);
						}
						DataRow[] array = ds.DriverRelations.Select("DRIVER1_UID = '" + driverRelationsRow.DRIVER2_UID.ToString(string.Empty, CultureInfo.InvariantCulture) + "' AND DRIVER2_UID = '" + driverRelationsRow.DRIVER1_UID.ToString(string.Empty, CultureInfo.InvariantCulture) + "'");
						if (array.Length == 0)
						{
							ds.DriverRelations.AddDriverRelationsRow(driverRelationsRow.PRIORITIZATION_UID, driverRelationsRow.DRIVER2_UID, driverRelationsRow.DRIVER1_UID, LookupTables.GetRelativeImportanceComplement(driverRelationsRow.LT_STRUCT_UID));
						}
						else
						{
							DriverPrioritizationDataSet.DriverRelationsRow driverRelationsRow2 = array[0] as DriverPrioritizationDataSet.DriverRelationsRow;
							if (driverRelationsRow.LT_STRUCT_UID != LookupTables.GetRelativeImportanceComplement(driverRelationsRow2.LT_STRUCT_UID))
							{
								_context.Error.AddRowErrorTag(1919642469u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, driverRelationsRow, "LT_STRUCT_UID", PSErrorID.OptimizerDriverRelationsInvalidInversedValue, null);
							}
						}
					}
				}
			}
		}
	}

	private bool ValidateDriverPrioritizationDataSet(DriverPrioritizationDataSet ds, bool forAdd, out bool PrioritizationEntriesChanged, out bool DriverRelationsChanged)
	{
		PrioritizationEntriesChanged = false;
		DriverRelationsChanged = false;
		if (ds == null)
		{
			_context.Error.AddGeneralErrorTag(1919642470u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "driver prioritization", PSErrorID.GeneralParameterCannotBeNull);
			return false;
		}
		if (ds.DriverRelations == null || ds.Prioritization == null || ds.PrioritizationEntries == null)
		{
			_context.Error.AddGeneralErrorTag(1919642471u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "driver prioritization", PSErrorID.GeneralDataTableCannotBeNull);
			return false;
		}
		int num = (from dr in ds.PrioritizationEntries.Rows.OfType<DataRow>()
			where dr.RowState != DataRowState.Deleted
			select dr).Count();
		if (num > 15)
		{
			_context.Error.AddGeneralErrorTag(1651336249u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "driver prioritization", PSErrorID.OptimizerTooManyDriversInPrioritization);
			return false;
		}
		if (forAdd)
		{
			DriverPrioritizationDataSet.PrioritizationEntriesDataTable prioritizationEntries = ds.PrioritizationEntries;
			foreach (DriverPrioritizationDataSet.PrioritizationEntriesRow item in prioritizationEntries)
			{
				Driver driver = new Driver(_context);
				DriverDataSet driverDataSet = driver.ReadDriver(item.DRIVER_UID);
				DriverDataSet.DriverRow driverRow = driverDataSet.Driver[0];
				if (!driverRow.DRIVER_IS_ACTIVE)
				{
					_context.Error.AddGeneralErrorTag(946564964u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "driver prioritization", PSErrorID.OptimizerCannotCreatePrioritizationUsingInactiveDrivers);
					return false;
				}
			}
		}
		DriverPrioritizationDataSet.PrioritizationRow prioritizationRow = (DriverPrioritizationDataSet.PrioritizationRow)ds.Prioritization.Rows[0];
		if (!forAdd && !prioritizationRow.PRIORITIZATION_IS_MANUAL.Equals(prioritizationRow[ds.Prioritization.PRIORITIZATION_IS_MANUALColumn.ColumnName, DataRowVersion.Original]))
		{
			_context.Error.AddGeneralErrorTag(946564965u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "driver prioritization", PSErrorID.OptimizerCannotChangePrioritizationType);
			return false;
		}
		try
		{
			ds.EnforceConstraints = true;
		}
		catch (ConstraintException ex)
		{
			_context.Error.AddGeneralErrorTag(1919642472u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ex.Message, PSErrorID.GeneralDatasetConstraints);
			return false;
		}
		List<Guid> list = new List<Guid>();
		ValidatePrioritizationSessions(ds, forAdd, list);
		ValidatePrioritizationEntries(ds, forAdd, list, out PrioritizationEntriesChanged);
		ValidateDriverRelations(ds, forAdd, list, out DriverRelationsChanged);
		if (list.Count > 0 && !ValidatePrioritizationUidList(list.ToArray()))
		{
			_context.Error.AddGeneralErrorTag(1919642473u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "Prioritization", PSErrorID.OptimizerCannotEditPrioritization, null);
		}
		return !_context.Error.HasErrors;
	}

	private void CalculateDriverPriorities(DriverPrioritizationDataSet driverPrioritizationDataSet)
	{
		try
		{
			DataView defaultView = driverPrioritizationDataSet.PrioritizationEntries.DefaultView;
			defaultView.Sort = "PRIORITIZATION_UID";
			DataView defaultView2 = driverPrioritizationDataSet.DriverRelations.DefaultView;
			defaultView2.Sort = "PRIORITIZATION_UID";
			foreach (DriverPrioritizationDataSet.PrioritizationRow item in driverPrioritizationDataSet.Prioritization)
			{
				DataRowView[] array = defaultView.FindRows(item.PRIORITIZATION_UID);
				DataRowView[] array2 = defaultView2.FindRows(item.PRIORITIZATION_UID);
				if (array2.Length <= 0 || array2.Length != array.Length * (array.Length - 1))
				{
					continue;
				}
				double consistencyRatio = 0.0;
				List<double> list = new List<double>(driverPrioritizationDataSet.PrioritizationEntries.Count);
				OptimizerMain optimizerMain = new OptimizerMain(_context, item.PRIORITIZATION_UID, driverPrioritizationDataSet);
				try
				{
					optimizerMain.CalculatePriorities(1, null, out consistencyRatio, out var _, list);
				}
				catch (FileNotFoundException ex)
				{
					_context.Error.AddGeneralErrorTag(1919642477u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ex.Message, PSErrorID.OptimizerCannotLoadOptimizationEngine);
					throw;
				}
				catch (FileLoadException ex2)
				{
					_context.Error.AddGeneralErrorTag(1919642478u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ex2.Message, PSErrorID.OptimizerCannotLoadOptimizationEngine);
					throw;
				}
				if (consistencyRatio < 0.0)
				{
					consistencyRatio = 0.0;
				}
				else if (consistencyRatio > 1.0)
				{
					consistencyRatio = 1.0;
				}
				item.CONSISTENCY_RATIO = 1.0 - consistencyRatio;
				defaultView.Sort = "DRIVER_UID";
				int num = 0;
				for (int i = 0; i < defaultView.Count; i++)
				{
					if (defaultView[i].Row is DriverPrioritizationDataSet.PrioritizationEntriesRow prioritizationEntriesRow && item.PRIORITIZATION_UID.CompareTo(prioritizationEntriesRow.PRIORITIZATION_UID) == 0)
					{
						if (num < list.Count)
						{
							prioritizationEntriesRow.DRIVER_PRIORITY = list[num++];
						}
						if (num == list.Count)
						{
							break;
						}
					}
				}
			}
		}
		catch (Exception ex3)
		{
			_context.Error.AddGeneralErrorTag(1919642475u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ex3.Message, PSErrorID.OptimizerCannotCalculateDriverPriorities);
			throw;
		}
	}

	private bool ValidateDriverPrioritizationForDelete(Guid[] prioritizationUids)
	{
		using (DriverPrioritizationDataSet driverPrioritizationDataSet = _context.Dal.Operational.Driver.ReadPrioritizationSessionList())
		{
			foreach (Guid pRIORITIZATION_UID in prioritizationUids)
			{
				if (driverPrioritizationDataSet.Prioritization.FindByPRIORITIZATION_UID(pRIORITIZATION_UID) == null)
				{
					_context.Error.AddGeneralErrorTag(1919642479u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "prioritization", PSErrorID.GeneralItemDoesNotExist, null);
				}
			}
		}
		if (!ValidatePrioritizationUidList(prioritizationUids))
		{
			_context.Error.AddGeneralErrorTag(1919642480u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "Prioritization", PSErrorID.OptimizerCannotDeletePrioritization, null);
		}
		return !_context.Error.HasErrors;
	}

	private bool ValidatePrioritizationUidList(Guid[] prioritizationUids)
	{
		using AnalysisDataSet analysisDataSet = _context.Dal.Operational.Optimizer.ReadAnalysisAndSolutionList();
		return analysisDataSet.Analysis.Select(string.Format(CultureInfo.InvariantCulture, "'{0}' LIKE '*'+CONVERT(ISNULL(PRIORITIZATION_UID,'00000000-0000-0000-0000-000000000000'), System.String)+'*'", new object[1] { PSDBUtility.GuidArrayToCommaDelimitedString(prioritizationUids) })).Length == 0;
	}

	private void ValidatePrioritizationSessions(DriverPrioritizationDataSet ds, bool forAdd, List<Guid> prioritizationUidList)
	{
		if (ds.Prioritization.GetChanges() == null)
		{
			return;
		}
		if (ds.Prioritization.Rows.Count > 1)
		{
			_context.Error.AddGeneralErrorTag(1919642481u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "PrioritizationSessions", forAdd ? PSErrorID.OptimizerCannotCreateMultiplePrioritizations : PSErrorID.OptimizerCannotUpdateMultiplePrioritizations, null);
			return;
		}
		DepartmentsDataSet departmentsDataSet = _context.Dal.Operational.Admin.ReadDepartments(_context.LCID);
		CustomFieldDataSet.CustomFieldsDataTable customFields = _context.Dal.CustomField.ReadCustomFieldsByEntityUid(Microsoft.Office.Project.Server.Library.Optimizer.RELATIVE_IMPORTANCE_ENTITY_UID).CustomFields;
		foreach (DriverPrioritizationDataSet.PrioritizationRow row in ds.Prioritization.Rows)
		{
			if (row.RowState == DataRowState.Unchanged)
			{
				continue;
			}
			if (row.RowState == DataRowState.Deleted)
			{
				_context.Error.AddGeneralErrorTag(1919642482u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "PrioritizationSessions", PSErrorID.GeneralOnlyUpdatesAllowed, null);
				continue;
			}
			if (forAdd && row.RowState == DataRowState.Modified)
			{
				_context.Error.AddGeneralErrorTag(1919642483u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "PrioritizationSessions", PSErrorID.GeneralOnlyInsertsAllowed, null);
				continue;
			}
			if (!row.IsDEPARTMENT_UIDNull() && departmentsDataSet != null && departmentsDataSet.Departments.FindByDEPARTMENT_UID(row.DEPARTMENT_UID) == null)
			{
				_context.Error.AddRowErrorTag(880245350u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "DEPARTMENT_UID", PSErrorID.OptimizerInvalidDepartmentUid);
			}
			if (!_context.Dal.Operational.Driver.CheckDuplicatePrioritizationName(row.PRIORITIZATION_NAME, forAdd ? Guid.Empty : row.PRIORITIZATION_UID))
			{
				_context.Error.AddRowErrorTag(1919642484u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, row, "PRIORITIZATION_NAME", PSErrorID.GeneralDuplicatedNames, row.PRIORITIZATION_NAME);
			}
			if (row.PRIORITIZATION_NAME.Length == 0)
			{
				_context.Error.AddRowErrorTag(1919642485u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, row, "PRIORITIZATION_NAME", PSErrorID.GeneralNameCannotBeBlank);
			}
			if (row.PRIORITIZATION_NAME.Length > 255)
			{
				_context.Error.AddRowErrorTag(1919642486u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, row, "PRIORITIZATION_NAME", PSErrorID.GeneralNameTooLong);
			}
			if (!row.IsPRIORITIZATION_DESCRIPTIONNull() && row.PRIORITIZATION_DESCRIPTION.Length > 1000)
			{
				_context.Error.AddRowErrorTag(1919642487u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, row, "PRIORITIZATION_DESCRIPTION", PSErrorID.GeneralDescTooLong);
			}
			CustomFieldDataSet.CustomFieldsRow customFieldsRow = customFields.FindByMD_PROP_UID(row.RELATIVE_IMPORTANCE_CF_UID);
			if (customFieldsRow == null)
			{
				_context.Error.AddRowErrorTag(1919642488u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, row, "RELATIVE_IMPORTANCE_CF_UID", PSErrorID.OptimizerInvalidCustomFieldUid);
			}
			if (!forAdd && !row.CONSISTENCY_RATIO.Equals(row[ds.Prioritization.CONSISTENCY_RATIOColumn.ColumnName, DataRowVersion.Original]))
			{
				_context.Error.AddRowErrorTag(1919642489u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, row, "CONSISTENCY_RATIO", PSErrorID.GeneralReadOnlyColumn);
			}
			if (!forAdd && !prioritizationUidList.Contains(row.PRIORITIZATION_UID) && !row.RELATIVE_IMPORTANCE_CF_UID.Equals(row[ds.Prioritization.RELATIVE_IMPORTANCE_CF_UIDColumn.ColumnName, DataRowVersion.Original]))
			{
				prioritizationUidList.Add(row.PRIORITIZATION_UID);
			}
		}
	}

	private void ValidatePrioritizationEntries(DriverPrioritizationDataSet ds, bool forAdd, List<Guid> prioritizationUidList, out bool PrioritizationEntriesChanged)
	{
		PrioritizationEntriesChanged = false;
		DriverDataSet.DriverDataTable driver = _context.Dal.Operational.Driver.GetAllDrivers().Driver;
		bool pRIORITIZATION_IS_MANUAL = ds.Prioritization[0].PRIORITIZATION_IS_MANUAL;
		foreach (DriverPrioritizationDataSet.PrioritizationEntriesRow row in ds.PrioritizationEntries.Rows)
		{
			if (row.RowState == DataRowState.Unchanged)
			{
				continue;
			}
			PrioritizationEntriesChanged = true;
			if (forAdd && (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Modified))
			{
				_context.Error.AddGeneralErrorTag(1919642490u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "PrioritizationEntries", PSErrorID.GeneralOnlyInsertsAllowed, null);
				continue;
			}
			Guid item = ((row.RowState == DataRowState.Deleted) ? new Guid(row[ds.PrioritizationEntries.PRIORITIZATION_UIDColumn.ColumnName, DataRowVersion.Original].ToString()) : row.PRIORITIZATION_UID);
			if (!prioritizationUidList.Contains(item))
			{
				prioritizationUidList.Add(item);
			}
			if (row.RowState != DataRowState.Deleted)
			{
				if (driver.FindByDRIVER_UID(row.DRIVER_UID) == null)
				{
					_context.Error.AddRowErrorTag(1919642721u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, row, "DRIVER_UID", PSErrorID.OptimizerInvalidDriverUid);
				}
				if (!pRIORITIZATION_IS_MANUAL && !forAdd && row.RowState != DataRowState.Added && !row.DRIVER_PRIORITY.Equals(row[ds.PrioritizationEntries.DRIVER_PRIORITYColumn.ColumnName, DataRowVersion.Original]))
				{
					_context.Error.AddRowErrorTag(1919642722u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, row, "DRIVER_PRIORITY", PSErrorID.OptimizerCannotSpecifyPriorityValuesForCalculatedPrioritizations);
				}
			}
		}
	}

	private void SetupDriverPrioritizationDataSet(DriverPrioritizationDataSet ds)
	{
		Guid resId = _context.ResId;
		foreach (DriverPrioritizationDataSet.PrioritizationRow row in ds.Prioritization.Rows)
		{
			if (row.PRIORITIZATION_IS_MANUAL)
			{
				ds = NormalizePriorityValuesInternal(ds);
			}
			if (row.RowState != DataRowState.Deleted && row.RowState != DataRowState.Unchanged)
			{
				if (row.RowState == DataRowState.Added)
				{
					Guid cREATED_BY_RES_UID = (row.LAST_UPDATED_BY_RES_UID = resId);
					row.CREATED_BY_RES_UID = cREATED_BY_RES_UID;
				}
				else if (row.RowState == DataRowState.Modified)
				{
					row.LAST_UPDATED_BY_RES_UID = resId;
				}
			}
		}
	}

	public string NormalizePriorityValuesJSON(Guid prioritizationUid, Guid[] keyUids, double[] percentValues, string[] percentValuesLocalized)
	{
		_context.Error.SendTraceTag(946564966u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, "Entering NormalizePriorityValuesJSON");
		if (!ValidatePriorityValuesJSON(keyUids, percentValues, percentValuesLocalized))
		{
			return string.Empty;
		}
		double sum = percentValues.Sum();
		TextConverter tx = new TextConverter(_context);
		int idx = 0;
		var enumerable = keyUids.Select(delegate(Guid key)
		{
			double num = percentValues[idx++] / sum * 100.0;
			string percentageLocalized = tx.Percent.ToString(num);
			return new
			{
				key = key,
				percentageValue = num,
				percentageLocalized = percentageLocalized
			};
		});
		_context.Error.SendTraceTag(946564968u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, "Leaving NormalizePriorityValuesJSON");
		return Serializer.Shared.SerializeToJson((object)enumerable);
	}

	private DriverPrioritizationDataSet NormalizePriorityValuesInternal(DriverPrioritizationDataSet driverPrioritizationDataSet)
	{
		bool flag = false;
		double num = 0.0;
		foreach (DriverPrioritizationDataSet.PrioritizationEntriesRow prioritizationEntry in driverPrioritizationDataSet.PrioritizationEntries)
		{
			if (prioritizationEntry.RowState != DataRowState.Deleted && !prioritizationEntry.IsDRIVER_PRIORITYNull())
			{
				num += prioritizationEntry.DRIVER_PRIORITY;
				flag = true;
			}
		}
		if (!flag)
		{
			return driverPrioritizationDataSet;
		}
		if (num == 0.0)
		{
			_context.Error.AddGeneralErrorTag(946564967u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "PrioritizationValues", PSErrorID.OptimizerCannotNormalizePriorityValues, null);
			return null;
		}
		foreach (DriverPrioritizationDataSet.PrioritizationEntriesRow prioritizationEntry2 in driverPrioritizationDataSet.PrioritizationEntries)
		{
			if (prioritizationEntry2.RowState != DataRowState.Deleted && !prioritizationEntry2.IsDRIVER_PRIORITYNull())
			{
				prioritizationEntry2.DRIVER_PRIORITY /= num;
			}
		}
		return driverPrioritizationDataSet;
	}

	public void UpdatePriorityValuesManual(Guid prioritizationUid, Guid[] keyUids, double[] percentValues, string[] percentValuesLocalized)
	{
		_context.Error.SendTraceTag(525319u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, "Entering UpdatePriorityValuesManual");
		if (!ValidatePriorityValuesJSON(keyUids, percentValues, percentValuesLocalized))
		{
			return;
		}
		DriverPrioritizationDataSet driverPrioritizationDataSet = ReadPrioritization(prioritizationUid);
		for (int i = 0; i < keyUids.Length; i++)
		{
			Guid dRIVER_UID = keyUids[i];
			double num = percentValues[i];
			DriverPrioritizationDataSet.PrioritizationEntriesRow prioritizationEntriesRow = driverPrioritizationDataSet.PrioritizationEntries.FindByPRIORITIZATION_UIDDRIVER_UID(prioritizationUid, dRIVER_UID);
			if (prioritizationEntriesRow != null)
			{
				if (!string.IsNullOrWhiteSpace(percentValuesLocalized[i]))
				{
					prioritizationEntriesRow.DRIVER_PRIORITY = num / 100.0;
				}
				else
				{
					prioritizationEntriesRow.SetDRIVER_PRIORITYNull();
				}
			}
		}
		UpdatePrioritization(driverPrioritizationDataSet);
		_context.Error.SendTraceTag(525320u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, ULSTraceLevel.Verbose, "Leaving UpdatePriorityValuesManual");
	}

	private bool ValidatePriorityValuesJSON(Guid[] keyUids, double[] percentValues, string[] percentValuesLocalized)
	{
		if (keyUids == null || keyUids.Length == 0)
		{
			_context.Error.AddGeneralErrorTag(525321u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "Driver unique Ids cannot be null or empty", PSErrorID.GeneralParameterCannotBeNull);
		}
		if (percentValues == null || percentValues.Length == 0)
		{
			_context.Error.AddGeneralErrorTag(525322u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "Driver percent values cannot be null or empty", PSErrorID.GeneralParameterCannotBeNull);
		}
		if (percentValuesLocalized == null || percentValuesLocalized.Length == 0)
		{
			_context.Error.AddGeneralErrorTag(525323u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "Driver localized values cannot be null or empty", PSErrorID.GeneralParameterCannotBeNull);
		}
		if (keyUids.Length != percentValues.Length || percentValues.Length != percentValuesLocalized.Length)
		{
			_context.Error.AddGeneralErrorTag(525324u, ULSCat.msoulscat_PS_PortfolioStrategyDrivers, "Mismatch in the length of driver unique ids, percent values and percent localized values", PSErrorID.GeneralRequestInvalidParameter);
		}
		return !_context.Error.HasErrors;
	}
}
