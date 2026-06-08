using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.DataEdit.SummaryResourceAssignments;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Project.Server.Capabilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class WinProj : BusinessObject
{
	private const string SystemDotWebConfigSectionGroup = "system.web";

	private const string HttpRuntimeConfigSection = "httpRuntime";

	private static Guid ProjectPermissionInsertedProjects_KillSwitch = new Guid("e7ce2776-cc26-4ff9-96db-de77042e053a");

	private WinProjSecurity _securityWorkerObject;

	public static bool TaskBoardSupportEnabled(IPlatformContext context)
	{
		if (Flighting.IsFlightEnabled(context, ExpFeatureId.ProjectServer_WinProjTaskBoardSupport))
		{
			return AddBackendContainersToDraftDBDatabaseUpgrade.IsInstalled(context.Dal);
		}
		return false;
	}

	public WinProj(IPlatformContext context)
		: base(context)
	{
		Metadata.initialize(context);
	}

	public void Ping()
	{
	}

	public short[] GetSupportedDataFormatVersions()
	{
		return new short[1] { 14 };
	}

	public bool IsMyFailedSaveJobBlockingCorrelation(Guid projectGuid)
	{
		WinProjTraceContext winProjTraceContext = new WinProjTraceContext(_context, ULSCat.msoulscat_PS_ActiveCache, Guid.Empty, null, Guid.Empty, projectGuid);
		if (winProjTraceContext.ShouldTraceVerbose)
		{
			_context.Error.SendTraceTag(1635086444u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage(string.Concat("Enter IsMyFailedSaveJobBlockingCorrelation(", projectGuid, ")")));
		}
		bool result = false;
		try
		{
			QueueSystem queueSystem = new QueueSystem(_context);
			DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
			QueueStatusDataSet queueStatusDataSet = queueSystem.ReadProjectJobStatus(new Guid[1] { projectGuid }, new QueueConstants.QueueMsgType[1] { QueueConstants.QueueMsgType.ACProjectSave }, new QueueConstants.JobState[1] { QueueConstants.JobState.Failed }, currentDateTime.AddDays(-365.0), currentDateTime.AddDays(2.0), 1, includeWaitTime: false, QueueConstants.SortColumn.CorrelationGUID, QueueConstants.SortOrder.Ascending);
			if (queueStatusDataSet != null && queueStatusDataSet.Status != null && queueStatusDataSet.Status.Rows != null && queueStatusDataSet.Status.Count > 0)
			{
				result = true;
			}
		}
		catch (Exception ex)
		{
			if (winProjTraceContext.ShouldTraceMonitorable)
			{
				_context.Error.SendTraceTag(880435763u, winProjTraceContext.TraceCategory, ULSTraceLevel.Monitorable, winProjTraceContext.GetTraceMessage(ex.GetStringForULS()));
				ULS.FlushTrace();
			}
			throw;
		}
		finally
		{
			if (winProjTraceContext.ShouldTraceVerbose)
			{
				_context.Error.SendTraceTag(1635086445u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage(string.Concat("Exit IsMyFailedSaveJobBlockingCorrelation(", projectGuid, ")")));
			}
		}
		return result;
	}

	public QueueStatusDataSet GetQueuedJobStatus(Guid[] jobGuids, Guid[] correlationGuids, bool includeWaitTime)
	{
		WinProjTraceContext winProjTraceContext = new WinProjTraceContext(_context, ULSCat.msoulscat_PS_ActiveCache, Guid.Empty, null, Guid.Empty, Guid.Empty);
		if (winProjTraceContext.ShouldTraceVerbose)
		{
			string text = "";
			if (jobGuids != null)
			{
				text += "JobGuids: ";
				for (int i = 0; i < jobGuids.Length; i++)
				{
					text += jobGuids[i].ToString(string.Empty, CultureInfo.InvariantCulture);
				}
			}
			if (correlationGuids != null)
			{
				text += " CorrelationGuids: ";
				for (int j = 0; j < correlationGuids.Length; j++)
				{
					text += correlationGuids[j].ToString(string.Empty, CultureInfo.InvariantCulture);
				}
			}
			_context.Error.SendTraceTag(1635086446u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage("Enter GetQueuedJobStatus(" + text + ")"));
		}
		QueueStatusDataSet result = null;
		try
		{
			QueueSystem queueSystem = new QueueSystem(_context);
			result = queueSystem.ReadJobStatusSimple(jobGuids, correlationGuids, includeWaitTime);
		}
		catch (SqlException ex)
		{
			_context.Error.AddGeneralErrorTag(927380u, winProjTraceContext.TraceCategory, winProjTraceContext.GetTraceMessage(ex.ToString()), PSErrorID.ActiveCacheNullQueuedMessage);
		}
		catch (Exception ex2)
		{
			if (winProjTraceContext.ShouldTraceMonitorable)
			{
				_context.Error.SendTraceTag(1635086447u, winProjTraceContext.TraceCategory, ULSTraceLevel.Monitorable, winProjTraceContext.GetTraceMessage(ex2.GetStringForULS()));
				ULS.FlushTrace();
			}
			throw;
		}
		finally
		{
			if (winProjTraceContext.ShouldTraceVerbose)
			{
				_context.Error.SendTraceTag(1635086448u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage("Exit GetQueuedJobStatus"));
			}
		}
		return result;
	}

	public Guid GetEGlobalProjectGuid()
	{
		WinProjTraceContext winProjTraceContext = new WinProjTraceContext(_context, ULSCat.msoulscat_PS_ActiveCache, Guid.Empty, null, Guid.Empty, Guid.Empty);
		Guid empty = Guid.Empty;
		try
		{
			return Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectGuid(winProjTraceContext, Guid.Empty, Microsoft.Office.Project.Server.Library.Project.ProjectType.Global);
		}
		catch (WinProjDal.WinProjDalException ex)
		{
			if (winProjTraceContext.ShouldTraceMonitorable)
			{
				_context.Error.SendTraceTag(880435764u, winProjTraceContext.TraceCategory, ULSTraceLevel.Monitorable, winProjTraceContext.GetTraceMessage(ex.GetStringForULS()));
				ULS.FlushTrace();
			}
		}
		catch (WinProjException ex2)
		{
			if (winProjTraceContext.ShouldTraceMonitorable)
			{
				_context.Error.SendTraceTag(880435765u, winProjTraceContext.TraceCategory, ULSTraceLevel.Monitorable, winProjTraceContext.GetTraceMessage(ex2.GetStringForULS()));
				ULS.FlushTrace();
			}
		}
		catch (Exception ex3)
		{
			if (winProjTraceContext.ShouldTraceMonitorable)
			{
				_context.Error.SendTraceTag(880435766u, winProjTraceContext.TraceCategory, ULSTraceLevel.Monitorable, winProjTraceContext.GetTraceMessage(ex3.GetStringForULS()));
				ULS.FlushTrace();
			}
			throw;
		}
		return Guid.Empty;
	}

	private static void AddKeyAndValueToDataTable<T>(DataTable dt, string columnName, T value)
	{
		dt.Columns.Add(columnName, typeof(T));
		dt.Rows[0][columnName] = value;
	}

	public DataSet GetWinProjInitializationData()
	{
		ISqlBatchRequest sqlBatchRequest = _context.Dal.GetSqlBatchRequest("GetWinProjInitializationData");
		BatchResultForQuery<DataSet> batchResultForQuery = _context.Dal.Operational.Admin.ReadServerVersion(sqlBatchRequest);
		BatchResultForQuery<DataSet> winProjInitializationData = _context.Dal.Operational.WinProj.GetWinProjInitializationData(sqlBatchRequest, _context.ResId);
		sqlBatchRequest.ProcessRequests();
		DataSet dataSet = winProjInitializationData.DataSet;
		AddKeyAndValueToDataTable(dataSet.Tables[0], "RES_CAN_BUILD_TEAM_ON_NEW_PROJECT", _context.Security.GetGlobalPermissions().Contains(PSSecurityGlobalPermission.BuildTeamOnNewProject));
		AddKeyAndValueToDataTable(dataSet.Tables[0], "RES_CAN_SAVE_UNPROTECTED_BASELINE", _context.Security.GetGlobalPermissions().Contains(PSSecurityGlobalPermission.SaveUnprotectedBaseline));
		AddKeyAndValueToDataTable(dataSet.Tables[1], "PROJECT_SERVER_SPSITE_ID", _context.Site.ID);
		System.Version version = new System.Version(batchResultForQuery.DataSet.Tables[0].Rows[0][0].ToString());
		AddKeyAndValueToDataTable(dataSet.Tables[1], "WADMIN_VERSION_MAJOR", (byte)version.Major);
		AddKeyAndValueToDataTable(dataSet.Tables[1], "WADMIN_VERSION_MINOR", (byte)version.Minor);
		AddKeyAndValueToDataTable(dataSet.Tables[1], "WADMIN_VERSION_BUILD", version.Build * 10000 + version.Revision);
		AddKeyAndValueToDataTable(dataSet.Tables[1], "WADMIN_VERSION_REVISION", (byte)0);
		AddCapabilitiesToDataSet(dataSet);
		dataSet.AcceptChanges();
		return dataSet;
	}

	private void AddCapabilitiesToDataSet(DataSet ds)
	{
		ProjectServerCapabilityCollection projectServerCapabilityCollection = new ProjectServerCapabilityCollection(_context);
		IEnumerable<ProjectServerCapability> enabledCapabilities = projectServerCapabilityCollection.GetEnabledCapabilities();
		IEnumerable<string> values = enabledCapabilities.Select((ProjectServerCapability capability) => capability.Id.ToString());
		string value = string.Join(",", values);
		AddKeyAndValueToDataTable(ds.Tables[1], "CAPABILITY_IDS", value);
	}

	public WinProjProjectLookupTableValuesDataSet GetProjectLookupTableValues(int customFieldPropId, int lcid, DataStoreEnum dataStore, Guid sessionGuid, string sessionDescr)
	{
		WinProjTraceContext winProjTraceContext = new WinProjTraceContext(_context, ULSCat.msoulscat_PS_ActiveCache, sessionGuid, sessionDescr, Guid.Empty, Guid.Empty);
		try
		{
			CustomFieldDataSet customFieldDataSet = _context.Dal.Operational.WinProj.ReadEnterpriseCustomFieldForPropId(customFieldPropId);
			CustomFieldDataSet.CustomFieldsDataTable customFields = customFieldDataSet.CustomFields;
			if (customFields.Rows == null || 1 != customFields.Count)
			{
				_context.Error.AddGeneralErrorTag(1635086449u, ULSCat.msoulscat_PS_ProjectGlobal, PSErrorID.CustomFieldNonExistentPID.ToString(), PSErrorID.CustomFieldNonExistentPID);
				return null;
			}
			CustomFieldDataSet.CustomFieldsRow customFieldsRow = (CustomFieldDataSet.CustomFieldsRow)customFields.Rows[0];
			if (!WinProjConsts.ProjectEntityTypeGuid.Equals(customFieldsRow.MD_ENT_TYPE_UID))
			{
				_context.Error.AddGeneralErrorTag(1635086450u, ULSCat.msoulscat_PS_ProjectGlobal, PSErrorID.CustomFieldInvalidEntityUID.ToString(), PSErrorID.CustomFieldInvalidEntityUID);
				return null;
			}
			if (customFieldsRow.IsMD_LOOKUP_TABLE_UIDNull())
			{
				_context.Error.AddGeneralErrorTag(1635086451u, ULSCat.msoulscat_PS_ProjectGlobal, PSErrorID.CustomFieldInvalidEntityUID.ToString(), PSErrorID.CustomFieldInvalidType);
				return null;
			}
			WinProjDal winProjDal = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetWinProjDal(winProjTraceContext, dataStore);
			WinProjProjectLookupTableValuesDataSet winProjProjectLookupTableValuesDataSet = winProjDal.ReadProjectLookupTableValuesForPropGuid(customFieldsRow.MD_PROP_UID, lcid);
			WinProjProjectLookupTableValuesDataSet.WinProjProjectLookupTableValuesDataTable winProjProjectLookupTableValues = winProjProjectLookupTableValuesDataSet.WinProjProjectLookupTableValues;
			if (0 < winProjProjectLookupTableValues.Count)
			{
				Security security = new Security(_context);
				Guid[] allProjectsResCanAccess = security.GetAllProjectsResCanAccess(PSSecurityCategoryPermission.OpenProject, null);
				if (allProjectsResCanAccess == null || 0 >= allProjectsResCanAccess.Length)
				{
					winProjProjectLookupTableValues.Clear();
				}
				else
				{
					Dictionary<Guid, object> dictionary = new Dictionary<Guid, object>(allProjectsResCanAccess.Length);
					for (int i = 0; i < allProjectsResCanAccess.Length; i++)
					{
						dictionary.Add(allProjectsResCanAccess[i], null);
					}
					for (int num = winProjProjectLookupTableValues.Count - 1; num >= 0; num--)
					{
						WinProjProjectLookupTableValuesDataSet.WinProjProjectLookupTableValuesRow winProjProjectLookupTableValuesRow = winProjProjectLookupTableValues[num];
						if (!dictionary.ContainsKey(winProjProjectLookupTableValuesRow.PROJ_UID))
						{
							winProjProjectLookupTableValues.RemoveWinProjProjectLookupTableValuesRow(winProjProjectLookupTableValuesRow);
						}
					}
				}
			}
			winProjProjectLookupTableValuesDataSet.AcceptChanges();
			return winProjProjectLookupTableValuesDataSet;
		}
		catch (WinProjDal.WinProjDalException ex)
		{
			if (winProjTraceContext.ShouldTraceMonitorable)
			{
				_context.Error.SendTraceTag(1635086452u, winProjTraceContext.TraceCategory, ULSTraceLevel.Monitorable, winProjTraceContext.GetTraceMessage(ex.GetStringForULS()));
				ULS.FlushTrace();
			}
		}
		catch (WinProjException ex2)
		{
			if (winProjTraceContext.ShouldTraceMonitorable)
			{
				_context.Error.SendTraceTag(1635086453u, winProjTraceContext.TraceCategory, ULSTraceLevel.Monitorable, winProjTraceContext.GetTraceMessage(ex2.GetStringForULS()));
				ULS.FlushTrace();
			}
		}
		catch (Exception ex3)
		{
			if (winProjTraceContext.ShouldTraceMonitorable)
			{
				_context.Error.SendTraceTag(1635086454u, winProjTraceContext.TraceCategory, ULSTraceLevel.Monitorable, winProjTraceContext.GetTraceMessage(ex3.GetStringForULS()));
				ULS.FlushTrace();
			}
			throw;
		}
		finally
		{
			if (winProjTraceContext.ShouldTraceVerbose)
			{
				_context.Error.SendTraceTag(1635086455u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage(string.Concat("Exit GetProjectLookupTableValues(", customFieldPropId, ", ", dataStore, ", ", sessionGuid, ", ", sessionDescr, ")")));
			}
		}
		return null;
	}

	public int GetProposedJobWaitTime(QueueConstants.QueueMsgType messageType)
	{
		int num = 0;
		WinProjTraceContext winProjTraceContext = new WinProjTraceContext(_context, ULSCat.msoulscat_PS_ActiveCache, Guid.Empty, null, Guid.Empty, Guid.Empty);
		try
		{
			QueueSystem queueSystem = new QueueSystem(_context);
			return queueSystem.GetProposedJobWaitTime(PSUtility.NewSequentialUid(), messageType);
		}
		catch (Exception ex)
		{
			if (winProjTraceContext.ShouldTraceMonitorable)
			{
				_context.Error.SendTraceTag(1635086456u, winProjTraceContext.TraceCategory, ULSTraceLevel.Monitorable, winProjTraceContext.GetTraceMessage(ex.GetStringForULS()));
				ULS.FlushTrace();
			}
			throw;
		}
	}

	public ProjectDataSet GetAllProjects(DataStoreEnum dataStore)
	{
		new Project(_context);
		ProjectDataSet ds1 = ReadProjectStatus(Guid.Empty, dataStore, null, 0);
		ProjectDataSet dataSet = ReadProjectStatus(Guid.Empty, dataStore, null, 6);
		ProjectDataSet dataSet2 = ReadProjectStatus(Guid.Empty, dataStore, null, 5);
		ds1.Merge(dataSet);
		ds1.Merge(dataSet2);
		DataRow[] source = (from r in ds1.Project.AsEnumerable()
			where r.Field<int>("PROJ_STATUS") != 0 || !r.Field<bool>("PROJ_CAN_READ")
			select r).ToArray();
		source.AsEnumerable().Apply(delegate(DataRow r)
		{
			ds1.Project.RemoveProjectRow((ProjectDataSet.ProjectRow)r);
		});
		ds1.AcceptChanges();
		return ds1;
	}

	internal static bool IsBackendBinaryContainer(ContainerID containerId)
	{
		if (containerId != ContainerID.Sprint)
		{
			return containerId == ContainerID.BoardColumn;
		}
		return true;
	}

	public void PreSaveProject2(ref Guid projGuid, string projName, int projType, bool isNewProj, Guid sessionGuid, string sessionDescr, string oldVersionStampStr, bool overwriteProject, bool isResubmit, Guid winprojJobGuid, short dataFormatVersion, string winprojBuildNumber, out Guid jobGuid, out string newVersionStampStr, out int chunkSize)
	{
		bool isPcs = false;
		bool synchronous = false;
		PreSaveProjectInternal(ref projGuid, projName, projType, isNewProj, sessionGuid, _context.ResId, sessionDescr, oldVersionStampStr, overwriteProject, isResubmit, winprojJobGuid, dataFormatVersion, winprojBuildNumber, out jobGuid, out newVersionStampStr, out chunkSize, isPcs, synchronous);
	}

	public void PreSaveProjectInternal(ref Guid projGuid, string projName, int projType, bool isNewProj, Guid sessionGuid, Guid checkOutByResUid, string sessionDescr, string oldVersionStampStr, bool overwriteProject, bool isResubmit, Guid winprojJobGuid, short dataFormatVersion, string winprojBuildNumber, out Guid jobGuid, out string newVersionStampStr, out int chunkSize, bool isPcs, bool synchronous)
	{
		DateTime utcNow = DateTime.UtcNow;
		if (Guid.Empty == winprojJobGuid)
		{
			jobGuid = PSUtility.NewSequentialUid();
		}
		else
		{
			jobGuid = winprojJobGuid;
		}
		newVersionStampStr = null;
		bool flag = true;
		bool flag2 = false;
		WinProjDal winProjDal = null;
		WinProjTraceContext winProjTraceContext = new WinProjTraceContext(_context, ULSCat.msoulscat_PS_ActiveCacheSave, sessionGuid, sessionDescr, jobGuid, projGuid);
		ULS.ShipAssertTag(6911382u, ULSCat.msoulscat_PS_ProjectServerGeneral, !_context.Error.HasErrors, "_context must not have errors");
		if (winProjTraceContext.ShouldTraceMedium)
		{
			_context.Error.SendTraceTag(1635086457u, winProjTraceContext.TraceCategory, ULSTraceLevel.Medium, winProjTraceContext.GetTraceMessage(string.Concat("Enter PreSaveProject(", projGuid, ", ", projType, ", ", isNewProj, ", ", sessionGuid, ", ", sessionDescr, ", ", overwriteProject, ", ", isResubmit, ", ", winprojJobGuid, ")")));
		}
		if (isPcs)
		{
			chunkSize = 1048576;
		}
		else
		{
			chunkSize = GetChunkSize(winProjTraceContext);
		}
		if (_context.IsReadOnly)
		{
			_context.Error.AddGeneralErrorTag(628034u, winProjTraceContext.TraceCategory, PSErrorID.GeneralDalDatabaseIsReadOnly.ToString(), PSErrorID.GeneralDalDatabaseIsReadOnly);
			_context.Error.SendTraceTag(927381u, winProjTraceContext.TraceCategory, ULSTraceLevel.High, winProjTraceContext.GetTraceMessage("Can't Pre-Save project since server is in RO mode"));
			ULS.FlushTrace();
			return;
		}
		if (!Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.IsSupportedDataFormatVersion(_context, dataFormatVersion))
		{
			_context.Error.AddGeneralErrorTag(862938995u, winProjTraceContext.TraceCategory, PSErrorID.ActiveCacheUnsupportedDataFormatVersion.ToString(), PSErrorID.ActiveCacheUnsupportedDataFormatVersion, dataFormatVersion);
			return;
		}
		if (!isPcs && !Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.IsSupportedWinprojBuild(winProjTraceContext, winprojBuildNumber))
		{
			_context.Error.AddGeneralErrorTag(862938996u, winProjTraceContext.TraceCategory, PSErrorID.ActiveCacheUnsupportedProjectProfessionalVersion.ToString(), PSErrorID.ActiveCacheUnsupportedProjectProfessionalVersion, winprojBuildNumber);
			return;
		}
		_context.Error.SendTraceTag(1713425u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, "Enter PreSaveProject:: project = " + projGuid);
		try
		{
			if (projName == null || 0 >= projName.Length)
			{
				_context.Error.AddGeneralErrorTag(1635086458u, winProjTraceContext.TraceCategory, PSErrorID.ProjectNameInvalid.ToString(), PSErrorID.ProjectNameInvalid, projName);
				throw new WinProjException(winProjTraceContext, PSErrorID.ProjectNameInvalid.ToString(), PSErrorID.ProjectNameInvalid, projName);
			}
			if (Guid.Empty == sessionGuid)
			{
				_context.Error.AddGeneralErrorTag(1635086689u, winProjTraceContext.TraceCategory, PSErrorID.CICOInvalidSessionGuid.ToString(), PSErrorID.CICOInvalidSessionGuid);
				throw new WinProjException(winProjTraceContext, PSErrorID.CICOInvalidSessionGuid.ToString(), PSErrorID.CICOInvalidSessionGuid);
			}
			bool flag3 = true;
			Microsoft.Office.Project.Server.Library.Project.ProjectType projectType = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectType(projType);
			if (Microsoft.Office.Project.Server.Library.Project.ProjectType.Global != projectType && projectType != Microsoft.Office.Project.Server.Library.Project.ProjectType.MinRequestValue && Microsoft.Office.Project.Server.Library.Project.ProjectType.Template != projectType)
			{
				throw new WinProjException(winProjTraceContext, PSErrorID.ProjectTypeInvalid.ToString(), PSErrorID.ProjectTypeInvalid);
			}
			bool flag4 = Microsoft.Office.Project.Server.Library.Project.ProjectType.Global == projectType;
			bool flag5 = Microsoft.Office.Project.Server.Library.Project.ProjectType.Template == projectType;
			DataStoreEnum dataStoreEnum = (flag4 ? DataStoreEnum.PublishedStore : DataStoreEnum.WorkingStore);
			winProjDal = ((DataStoreEnum.PublishedStore == dataStoreEnum) ? _context.Dal.Operational.WinProj : _context.Dal.Working.WinProj);
			if (!isNewProj)
			{
				projGuid = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectGuid(winProjTraceContext, projGuid, projectType);
				winProjTraceContext.ProjectGuid = projGuid;
			}
			ProjectDal projectDal = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectDal(winProjTraceContext, dataStoreEnum);
			ProjectDataSet projectDataSet = new ProjectDataSet();
			projectDataSet = ((!UseTaskListSyncFlagForProjectDatabaseUpgrade.IsInstalled(_context.Dal) || KillSwitch.ProjectNeedsTaskSyncKillSwitch_IsActivated) ? projectDal.GetBasicProjectInfo_Obsolete(projGuid, null, null) : ((!GetBasicProjectInfoWithNoLockDatabaseUpgrade.IsInstalled(_context.Dal)) ? projectDal.GetBasicProjectInfo(projGuid, null, null) : GetBasicProjectInfoWithNoLock(projectDal, dataStoreEnum, projGuid, null, null)));
			ProjectDataSet.ProjectDataTable project = projectDataSet.Project;
			bool flag6 = 0 < project.Rows.Count;
			if (flag5)
			{
				GetSecurityWorker(winProjTraceContext).SaveProjectTemplate();
			}
			else if (flag4)
			{
				GetSecurityWorker(winProjTraceContext).SaveEGlobalProject();
			}
			else if (isNewProj)
			{
				GetSecurityWorker(winProjTraceContext).CreateNewProject();
			}
			else
			{
				GetSecurityWorker(winProjTraceContext).SaveProject(projGuid);
			}
			if (isNewProj)
			{
				if (flag6 && !flag4)
				{
					if (!overwriteProject && !isResubmit)
					{
						throw new WinProjException(winProjTraceContext, PSErrorID.ProjectAlreadyExists.ToString(), PSErrorID.ProjectAlreadyExists, projGuid);
					}
					ProjectDataSet.ProjectRow projectRow = project[0];
					flag3 = projName != projectRow.PROJ_NAME;
				}
				if (flag4)
				{
					CheckRegistryKeyForNewEglobal(winProjTraceContext);
				}
			}
			else
			{
				ValidateProjectForSave(projectDataSet, projGuid, sessionGuid, checkOutByResUid, projectType, winProjTraceContext);
				ProjectDataSet.ProjectRow projectRow2 = project[0];
				flag3 = projName != projectRow2.PROJ_NAME;
			}
			if (flag3 && (!flag4 || !isNewProj) && winProjDal.ProjectDal.CheckProjectNameExists(projName, projGuid))
			{
				throw new WinProjException(winProjTraceContext, PSErrorID.ProjectNameAlreadyExists.ToString(), PSErrorID.ProjectNameAlreadyExists, projName);
			}
			WinProjVersionStampDataSet winProjVersionStampDataSet = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.ToVersionStamp(winProjTraceContext, oldVersionStampStr);
			if (winProjTraceContext.ShouldTraceVerbose)
			{
				_context.Error.SendTraceTag(1635086690u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage(string.Concat("PreSaveProject ", projGuid, ", old version stamp = ", winProjVersionStampDataSet.GetXml(), ")")));
			}
			WinProjVersionStampDataSet.ProjVSRow projVSRow = null;
			if (0 >= winProjVersionStampDataSet.ProjVS.Count)
			{
				if (!isNewProj && !flag4 && winProjTraceContext.ShouldTraceUnexpected)
				{
					_context.Error.SendTraceTag(880435769u, winProjTraceContext.TraceCategory, ULSTraceLevel.Unexpected, winProjTraceContext.GetTraceMessage("PreSave receiving a non-NewProj type while there is no previous version specified for project update for project:" + projGuid));
					ULS.FlushTrace();
				}
				projVSRow = winProjVersionStampDataSet.ProjVS.NewProjVSRow();
				winProjVersionStampDataSet.ProjVS.AddProjVSRow(projVSRow);
			}
			else
			{
				projVSRow = (WinProjVersionStampDataSet.ProjVSRow)winProjVersionStampDataSet.ProjVS.Rows[0];
			}
			DateTime dateTime = PSDBUtility.SqlNow();
			int revCount = 0;
			int revRank = 0;
			if (isNewProj)
			{
				if (flag4)
				{
					winProjDal.DeleteEGlobalProject(deleteProjectRow: true, deleteFrontEndObjects: true, deleteCalendars: true);
				}
				if (flag4 || !flag6)
				{
					int projType2 = projType + 100;
					string projSessionDescription = sessionDescr;
					if (sessionDescr == null)
					{
						projSessionDescription = "";
					}
					winProjDal.CreatePlaceholderProjectRow(projGuid, projName, projType2, _context.ResId, sessionGuid, projSessionDescription, wprojAdminProject: false, 1, 1);
					flag2 = true;
				}
				if (!flag4 && (!flag6 || overwriteProject))
				{
					_context.Error.SendTraceTag(20714574u, winProjTraceContext.TraceCategory, ULSTraceLevel.Medium, "PreSave updating project owner - ProjectUID:{0} newOwner:{1} ", projGuid, _context.ResId);
					CreateOrUpdateProjectOwnerWithRetry(winProjTraceContext, projGuid, _context.ResId);
					winProjDal.SetProjectOwner(projGuid, _context.ResId);
				}
			}
			if (!flag4)
			{
				CancelCorrelationIfSendIncompleteSaveJobs(winProjTraceContext, projGuid);
				if (_context.Error.HasErrors)
				{
					return;
				}
			}
			if (flag4)
			{
				winProjDal.AcquireNextEGlobalRevisionCounter(out revRank, out revCount);
			}
			else
			{
				projectDal.AcquireNextRevisionCounter(projGuid, out revRank, out revCount);
			}
			projVSRow.Guid = projGuid;
			projVSRow.Rank = revRank;
			projVSRow.Rev = revCount;
			projVSRow.Date = dateTime.Ticks;
			winProjVersionStampDataSet.AcceptChanges();
			newVersionStampStr = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.FromVersionStamp(winProjVersionStampDataSet);
			if (winProjTraceContext.ShouldTraceVerbose)
			{
				_context.Error.SendTraceTag(1635086691u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage(string.Concat("PreSaveProject ", projGuid, ", new version stamp = ", winProjVersionStampDataSet.GetXml(), ")")));
			}
			if (!flag4)
			{
				WinProjSaveProcessorFactory.GetSaveProcessor(winProjTraceContext);
			}
			else
			{
				isPcs = false;
				synchronous = false;
				WinProjSaveProcessorFactory.GetSaveProcessor(winProjTraceContext);
			}
			if (!synchronous)
			{
				WinProjSaveQueue queue = WinProjSaveQueue.GetQueue(projGuid, jobGuid, winProjTraceContext);
				if (overwriteProject || isResubmit)
				{
					if (winProjTraceContext.ShouldTraceHigh)
					{
						_context.Error.SendTraceTag(1635086692u, winProjTraceContext.TraceCategory, ULSTraceLevel.High, winProjTraceContext.GetTraceMessage(string.Concat("Cancelling correlation ", projGuid, " as save is an overwrite or resubmit.")));
					}
					queue.CancelExistingJobs();
				}
				QueueConstants.QueueMsgType jobType = ((!isPcs || synchronous) ? QueueConstants.QueueMsgType.ACProjectSave : QueueConstants.QueueMsgType.ScheduleWebPartSave);
				queue.CreateJob(jobType);
			}
			flag = false;
		}
		catch (Exception ex)
		{
			flag = true;
			if (!HandleWinProjDatabaseWriteException(winProjTraceContext, ex))
			{
				throw;
			}
		}
		finally
		{
			ULS.ShipAssertTag(6911383u, ULSCat.msoulscat_PS_ProjectServerGeneral, !_context.Error.HasErrors, "_context must not have errors in finally block");
			if ((flag || _context.Error.HasErrors) && flag2 && winProjDal != null)
			{
				try
				{
					winProjDal.DeleteOrphanProject(projGuid);
				}
				catch (Exception ex2)
				{
					if (winProjTraceContext.ShouldTraceMonitorable)
					{
						_context.Error.SendTraceTag(1635086693u, winProjTraceContext.TraceCategory, ULSTraceLevel.Monitorable, winProjTraceContext.GetTraceMessage(ex2.GetStringForULS()));
						ULS.FlushTrace();
					}
				}
			}
			DateTime utcNow2 = DateTime.UtcNow;
			if (winProjTraceContext.ShouldTraceVerbose)
			{
				_context.Error.SendTraceTag(1635086694u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage(string.Concat("Exit PreSaveProject(", projGuid, ", ", projType, ", ", isNewProj, ", ", sessionGuid, ", ", sessionDescr, ", ", overwriteProject, ", ", isResubmit, ", ", winprojJobGuid, ", ", jobGuid, ", ", chunkSize, "): time = ", utcNow2 - utcNow)));
			}
			TimeSpan timeSpan = utcNow2 - utcNow;
			if (winProjTraceContext.ShouldTracePerf && timeSpan > WinProjConsts.PerfLogTimeSpan)
			{
				_context.Error.SendTraceTag(880435812u, winProjTraceContext.TraceCategory, winProjTraceContext.PerfTraceLevel, winProjTraceContext.GetTraceMessage("ActiveCache PERF: \t PreSaveProject: \t " + (utcNow2 - utcNow).TotalMilliseconds.ToString("F4")));
			}
			_context.Error.SendTraceTag(1713426u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, "Leave PreSaveProject");
		}
	}

	public void PostSaveProject2(Guid projGuid, string projName, int projType, bool isNewProj, Guid jobGuid, Guid sessionGuid, string sessionDescr, string newVersionStamp, int projFlags, Guid[] insertedProjects, bool overwriteProject, short dataFormatVersion, string winprojBuildNumber)
	{
		bool isPcs = false;
		bool synchronous = false;
		PostSaveProjectInternal(projGuid, projName, projType, isNewProj, jobGuid, sessionGuid, _context.ResId, sessionDescr, newVersionStamp, projFlags, insertedProjects, overwriteProject, dataFormatVersion, winprojBuildNumber, isPcs, synchronous, keepWriteLock: false);
	}

	public void PostSaveProjectInternal(Guid projGuid, string projName, int projType, bool isNewProj, Guid jobGuid, Guid sessionGuid, Guid checkOutByResUid, string sessionDescr, string newVersionStamp, int projFlags, Guid[] insertedProjects, bool overwriteProject, short dataFormatVersion, string winprojBuildNumber, bool isPcs, bool synchronous, bool keepWriteLock)
	{
		DateTime utcNow = DateTime.UtcNow;
		WinProjTraceContext winProjTraceContext = new WinProjTraceContext(_context, ULSCat.msoulscat_PS_ActiveCacheSave, sessionGuid, sessionDescr, jobGuid, projGuid);
		if (winProjTraceContext.ShouldTraceMedium)
		{
			_context.Error.SendTraceTag(1635086695u, winProjTraceContext.TraceCategory, ULSTraceLevel.Medium, winProjTraceContext.GetTraceMessage(string.Concat("Enter PostSaveProject(", projGuid, ", ", projType, ", ", isNewProj, ", ", jobGuid, ", ", sessionGuid, ", ", sessionDescr, ", ", projFlags.ToString("X"), ", ", overwriteProject, ")")));
		}
		bool flag = false;
		bool flag2 = false;
		bool isOverwrite = overwriteProject;
		if (_context.IsReadOnly)
		{
			_context.Error.AddGeneralErrorTag(927384u, winProjTraceContext.TraceCategory, PSErrorID.GeneralDalDatabaseIsReadOnly.ToString(), PSErrorID.GeneralDalDatabaseIsReadOnly);
			_context.Error.SendTraceTag(927385u, winProjTraceContext.TraceCategory, ULSTraceLevel.High, winProjTraceContext.GetTraceMessage("Can't Post-Save project since server is in RO mode"));
			ULS.FlushTrace();
			return;
		}
		if (!Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.IsSupportedDataFormatVersion(_context, dataFormatVersion))
		{
			_context.Error.AddGeneralErrorTag(862938998u, winProjTraceContext.TraceCategory, PSErrorID.ActiveCacheUnsupportedDataFormatVersion.ToString(), PSErrorID.ActiveCacheUnsupportedDataFormatVersion, dataFormatVersion);
			return;
		}
		if (!isPcs && !Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.IsSupportedWinprojBuild(winProjTraceContext, winprojBuildNumber))
		{
			_context.Error.AddGeneralErrorTag(862938999u, winProjTraceContext.TraceCategory, PSErrorID.ActiveCacheUnsupportedProjectProfessionalVersion.ToString(), PSErrorID.ActiveCacheUnsupportedProjectProfessionalVersion, winprojBuildNumber);
			return;
		}
		WinProjVersionStampDataSet winProjVersionStampDataSet = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.ToVersionStamp(winProjTraceContext, newVersionStamp);
		if (winProjTraceContext.ShouldTraceVerbose)
		{
			_context.Error.SendTraceTag(1635086696u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage(string.Concat("PostSaveProject ", projGuid, ", new version stamp = ", winProjVersionStampDataSet.GetXml(), ")")));
		}
		if (0 >= winProjVersionStampDataSet.ProjVS.Count)
		{
			_context.Error.AddGeneralErrorTag(880435813u, winProjTraceContext.TraceCategory, PSErrorID.ActiveCacheInvalidVersionStampForSave.ToString(), PSErrorID.ActiveCacheInvalidVersionStampForSave);
			return;
		}
		WinProjVersionStampDataSet.ProjVSRow projVSRow = (WinProjVersionStampDataSet.ProjVSRow)winProjVersionStampDataSet.ProjVS.Rows[0];
		DateTime modDate = new DateTime(projVSRow.Date);
		int rank = projVSRow.Rank;
		int rev = projVSRow.Rev;
		_context.Error.SendTraceTag(1713427u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, "Enter PostSaveProject:: project = " + projGuid);
		try
		{
			Microsoft.Office.Project.Server.Library.Project.ProjectType projectType = GetProjectType(projType);
			if (Microsoft.Office.Project.Server.Library.Project.ProjectType.Global != projectType && projectType != Microsoft.Office.Project.Server.Library.Project.ProjectType.MinRequestValue && Microsoft.Office.Project.Server.Library.Project.ProjectType.Template != projectType)
			{
				throw new WinProjException(winProjTraceContext, PSErrorID.ProjectTypeInvalid.ToString(), PSErrorID.ProjectTypeInvalid);
			}
			bool flag3 = Microsoft.Office.Project.Server.Library.Project.ProjectType.Global == projectType;
			bool flag4 = Microsoft.Office.Project.Server.Library.Project.ProjectType.Template == projectType;
			if (flag4)
			{
				GetSecurityWorker(winProjTraceContext).SaveProjectTemplate();
			}
			else if (flag3)
			{
				GetSecurityWorker(winProjTraceContext).SaveEGlobalProject();
				if (isNewProj)
				{
					CheckRegistryKeyForNewEglobal(winProjTraceContext);
				}
			}
			else if (isNewProj)
			{
				GetSecurityWorker(winProjTraceContext).CreateNewProject();
			}
			else
			{
				GetSecurityWorker(winProjTraceContext).SaveProject(projGuid);
			}
			DataStoreEnum dataStore = GetDataStore(flag3);
			WinProjDal dal = GetDal(dataStore, _context);
			ProjectDal projectDal = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectDal(winProjTraceContext, dataStore);
			ProjectDataSet projectDataSet = new ProjectDataSet();
			projectDataSet = ((!UseTaskListSyncFlagForProjectDatabaseUpgrade.IsInstalled(_context.Dal)) ? projectDal.GetBasicProjectInfo_Obsolete(projGuid, null, null) : ((!GetBasicProjectInfoWithNoLockDatabaseUpgrade.IsInstalled(_context.Dal)) ? projectDal.GetBasicProjectInfo(projGuid, null, null) : GetBasicProjectInfoWithNoLock(projectDal, dataStore, projGuid, null, null)));
			ProjectDataSet.ProjectDataTable project = projectDataSet.Project;
			ValidateProjectForSave(projectDataSet, projGuid, sessionGuid, checkOutByResUid, projectType, winProjTraceContext);
			ProjectDataSet.ProjectRow projectRow = project[0];
			if (100 > projectRow.PROJ_TYPE && !flag4 && !flag3)
			{
				GetSecurityWorker(winProjTraceContext).SaveProject(projGuid);
			}
			string sessionDescription = (string)projectRow["PROJ_SESSION_DESCRIPTION"];
			if (flag3)
			{
				synchronous = true;
				isPcs = false;
			}
			Guid resId = _context.ResId;
			string childrenProjGuidCSV = GetChildrenProjGuidCSV(winProjTraceContext, _context, insertedProjects);
			SerializableProjectPostSaveData serializableProjectPostSaveData = new SerializableProjectPostSaveData(projGuid, projName, isNewProj, jobGuid, sessionGuid, checkOutByResUid, projFlags, overwriteProject, dataFormatVersion, winprojBuildNumber, keepWriteLock, flag3, sessionDescription, modDate, rank, rev, isOverwrite, projType, resId, childrenProjGuidCSV, isPcs, synchronous);
			if (synchronous)
			{
				PostSaveProjectData(serializableProjectPostSaveData, winProjTraceContext);
			}
			else
			{
				WinProjSaveQueue queue = WinProjSaveQueue.GetQueue(projGuid, jobGuid, winProjTraceContext);
				queue.SaveFinalChunkAndCommitJob(serializableProjectPostSaveData);
			}
			QueueOtherPostSaveJobs(projGuid, isNewProj, flag3, isPcs, dal, projectType, _context);
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)(isNewProj ? 215 : 218), (ProjectEntity)13);
		}
		catch (Exception ex)
		{
			flag = true;
			if (!HandleWinProjDatabaseWriteException(winProjTraceContext, ex))
			{
				throw;
			}
		}
		finally
		{
			if (flag2)
			{
				try
				{
					_context.Dal.RollbackTransaction();
					flag2 = false;
				}
				catch (Exception ex2)
				{
					if (winProjTraceContext.ShouldTraceMonitorable)
					{
						_context.Error.SendTraceTag(1635086701u, winProjTraceContext.TraceCategory, ULSTraceLevel.Monitorable, winProjTraceContext.GetTraceMessage(ex2.GetStringForULS()));
						ULS.FlushTrace();
					}
				}
			}
			if (flag || _context.Error.HasErrors)
			{
				Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.FireProjectSaveFailedEvent(winProjTraceContext, projGuid, projName);
			}
			if (winProjTraceContext.ShouldTraceVerbose)
			{
				_context.Error.SendTraceTag(1635086702u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage(string.Concat("Exit PostSaveProject(", projGuid, ", ", projType, ", ", isNewProj, ", ", jobGuid, ", ", sessionGuid, ", ", sessionDescr, ", ", projFlags.ToString("X"), ", ", overwriteProject, ")")));
			}
			DateTime utcNow2 = DateTime.UtcNow;
			TimeSpan timeSpan = utcNow2 - utcNow;
			if (winProjTraceContext.ShouldTracePerf && timeSpan > WinProjConsts.PerfLogTimeSpan)
			{
				_context.Error.SendTraceTag(880435817u, winProjTraceContext.TraceCategory, winProjTraceContext.PerfTraceLevel, winProjTraceContext.GetTraceMessage("ActiveCache PERF: \t PostSaveProject: \t " + (utcNow2 - utcNow).TotalMilliseconds.ToString("F4")));
			}
			_context.Error.SendTraceTag(1713428u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, "Leave PostSaveProject");
		}
	}

	private static void QueueOtherPostSaveJobs(Guid projGuid, bool isNewProj, bool isEGlobal, bool isPcs, WinProjDal winProjDal, Microsoft.Office.Project.Server.Library.Project.ProjectType projectType, IPlatformContext platformContext)
	{
		if (isEGlobal && isNewProj)
		{
			SyncResourcesInReportingDB(platformContext);
		}
		if (!isPcs && !CheckProjectHasEPT(projGuid, platformContext) && IsProjectTypeValidForEPT(projectType))
		{
			StartWorkflowForProject(projGuid, platformContext);
		}
	}

	internal static void PostSaveProjectData(SerializableProjectPostSaveData serializableProjectPostSaveData, WinProjTraceContext wpTraceContext)
	{
		DataStoreEnum dataStore = GetDataStore(serializableProjectPostSaveData.IsEGlobal);
		IPlatformContext context = wpTraceContext.Context;
		WinProjDal dal = GetDal(dataStore, context);
		Guid projectOwner = dal.GetProjectOwner(serializableProjectPostSaveData.ProjGuid);
		Microsoft.Office.Project.Server.Library.Project.ProjectType projectType = GetProjectType(serializableProjectPostSaveData.ProjType);
		IWinProjSaveProcessor saveProcessor = WinProjSaveProcessorFactory.GetSaveProcessor(wpTraceContext);
		saveProcessor.UpdateWriteLock(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CheckOutByResUid, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
		if (serializableProjectPostSaveData.IsEGlobal)
		{
			if (serializableProjectPostSaveData.IsOverwrite)
			{
				saveProcessor.DeleteOldProjectFrontEnds(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
			}
			saveProcessor.FinishEnterpriseGlobalProjectUpdate(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
		}
		else
		{
			saveProcessor.DeleteOldProjectLookupTableMasks(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
			saveProcessor.DeleteOldProjectLookupTables(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
			saveProcessor.DeleteOldProjectCustomFields(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
			if (serializableProjectPostSaveData.IsOverwrite)
			{
				saveProcessor.DeleteOldProjectLookupTableStructures(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
				saveProcessor.DeleteOldProjectProjectCustomFieldValues(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
				saveProcessor.DeleteOldTaskCustomFieldValues(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
				saveProcessor.DeleteOldAssignmentCustomFieldValues(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
				saveProcessor.DeleteOldProjectResourceCustomFieldValues(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
				saveProcessor.DeleteOldProjectAssignmentBaselines(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
				saveProcessor.DeleteOldProjectTaskBaselines(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
				saveProcessor.DeleteOldProjectResourceBaselines(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
				saveProcessor.DeleteOldProjectAssignments(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
				saveProcessor.DeleteOldProjectLinks(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
				saveProcessor.DeleteOldProjectResources(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
				saveProcessor.DeleteOldProjectTasks(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
				saveProcessor.DeleteOldProjectCalendars(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
				saveProcessor.DeleteOldProjectFrontEnds(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
			}
			saveProcessor.FixupAssignmentTrackingMode(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
			if (GetAllUpdateHierarchiesDatabaseUpgrade.IsInstalled(dal.Dal))
			{
				dal.UpdateProjectHierarchies(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ChildrenProjGuidsCSV, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.ModDate);
			}
			else
			{
				dal.UpdateProjectHierarchies_Obsolete(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ChildrenProjGuidsCSV, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.ModDate);
			}
			saveProcessor.FixupProjectHierarchies(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
			if (!string.IsNullOrEmpty(serializableProjectPostSaveData.ChildrenProjGuidsCSV))
			{
				saveProcessor.FixupInsertedProjectTypes(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
			}
			if (serializableProjectPostSaveData.IsNewProj)
			{
				ProjectDal projectDal = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectDal(wpTraceContext, dataStore);
				ProjectDataSet projectDataSet = projectDal.ReadProject(serializableProjectPostSaveData.ProjGuid, 1);
				if (projectDataSet.Project.HasColumn("PROJ_IDENTIFIER"))
				{
					Guid eNTERPRISE_PROJECT_TYPE_UID = Project.GetDefaultEPT(context).ENTERPRISE_PROJECT_TYPE_UID;
					string projIdentifier = Project.GenerateProjectIdentifier(eNTERPRISE_PROJECT_TYPE_UID, context);
					saveProcessor.UpdateProjectIdentifier(serializableProjectPostSaveData.ProjGuid, projIdentifier, dataStore);
				}
			}
			saveProcessor.RollupStaleFlagsToMaster(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
			saveProcessor.UpdateGhostTasksStaleFlags(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
			saveProcessor.FinishProjectSave(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner, serializableProjectPostSaveData.ProjFlags, Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetWinprojProjectVersion(serializableProjectPostSaveData.DataFormatVersion, serializableProjectPostSaveData.WinprojBuildNumber));
			if (!serializableProjectPostSaveData.KeepWriteLock)
			{
				saveProcessor.ReleaseWriteLock(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
			}
			if (serializableProjectPostSaveData.IsNewProj)
			{
				saveProcessor.FireProjectCreatedEvent(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
			}
			else if (serializableProjectPostSaveData.IsPcs && !serializableProjectPostSaveData.Synchronous)
			{
				saveProcessor.FireSwpProjectSaveFinish(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
			}
			else
			{
				saveProcessor.FireProjectSavedEvent(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
			}
			if (Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.ShouldValidateProjectDataOnSave(wpTraceContext))
			{
				saveProcessor.ValidateProjectData(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
			}
			if (serializableProjectPostSaveData.IsOverwrite)
			{
				saveProcessor.BreakLinkFromTaskListToDocLibMpp(serializableProjectPostSaveData.ProjGuid, serializableProjectPostSaveData.ProjName, dataStore, serializableProjectPostSaveData.CallerResId, serializableProjectPostSaveData.SessionGuid, serializableProjectPostSaveData.SessionDescription, serializableProjectPostSaveData.JobGuid, projectType, serializableProjectPostSaveData.ModDate, serializableProjectPostSaveData.ProjRevRank, serializableProjectPostSaveData.ProjRevCounter, serializableProjectPostSaveData.IsOverwrite, serializableProjectPostSaveData.IsNewProj, projectOwner);
			}
		}
		WinProjPerfmon.GetInstance().ProjectSaved(serializableProjectPostSaveData.IsNewProj || serializableProjectPostSaveData.OverwriteProject);
	}

	private string GetChildrenProjGuidCSV(WinProjTraceContext wpTraceContext, IPlatformContext platformContext, Guid[] insertedProjects)
	{
		if (insertedProjects != null && 0 < insertedProjects.Length && wpTraceContext.ShouldTraceVerbose)
		{
			platformContext.Error.SendTraceTag(1635086697u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Input inserted Projects: "));
			for (int i = 0; i < insertedProjects.Length; i++)
			{
				platformContext.Error.SendTraceTag(1635086698u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage(i + ": " + insertedProjects[i]));
			}
		}
		if (!SPKillSwitch.IsActivated(ProjectPermissionInsertedProjects_KillSwitch, "6/14/2017", "ProjectServer_ProjectPermissionInsertedProjects"))
		{
			return PSDBUtility.GuidArrayToCommaDelimitedString(insertedProjects.Distinct().ToArray());
		}
		Guid[] array = GetSecurityWorker(wpTraceContext).SecurityWorker.FilterUserObjectListPermission(PSSecurityCategoryPermission.OpenProject, PSSecurityObjectType.Project, insertedProjects);
		string result = string.Empty;
		Dictionary<Guid, object> dictionary = new Dictionary<Guid, object>(insertedProjects.Length);
		for (int j = 0; j < insertedProjects.Length; j++)
		{
			if (!Guid.Empty.Equals(insertedProjects[j]))
			{
				dictionary[insertedProjects[j]] = null;
			}
		}
		insertedProjects = new Guid[dictionary.Count];
		dictionary.Keys.CopyTo(insertedProjects, 0);
		if (wpTraceContext.ShouldTraceVerbose)
		{
			platformContext.Error.SendTraceTag(1635086699u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Allowed inserted Projects: "));
			for (int k = 0; k < array.Length; k++)
			{
				platformContext.Error.SendTraceTag(1635086700u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage(k + ": " + array[k]));
			}
		}
		if (array != null && 0 < array.Length)
		{
			result = PSDBUtility.GuidArrayToCommaDelimitedString(array);
		}
		return result;
	}

	private static void StartWorkflowForProject(Guid projGuid, IPlatformContext platformContext)
	{
		QueueSystem queueSystem = new QueueSystem(platformContext);
		try
		{
			Guid guid = PSUtility.NewSequentialUid();
			ProjectUsageLogging.ProjectUsageLogTag(6051660u, ULSCat.msoulscat_PS_ActiveCacheSave, platformContext, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Project, "WinProj", projGuid, "JobUID", guid);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.WorkflowStartWorkflow, QueueConstants.QueueMsgPriority.StandardPriority, projGuid, guid);
			queueSender.Send(new WorkflowStartWorkflowMessage(projGuid, Workflow.SaveServiceCredentials(), Guid.Empty));
			queueSender.EndMessageGroup();
		}
		catch (Exception ex)
		{
			platformContext.Error.SendTraceTag(1969973875u, ULSCat.msoulscat_PS_ActiveCacheSave, ULSTraceLevel.Monitorable, "{0}", "Enqueue of Start Workflow failed for project: " + projGuid);
			platformContext.Error.SendTraceTag(1969974131u, ULSCat.msoulscat_PS_ActiveCacheSave, ULSTraceLevel.Monitorable, "{0}", ex);
			throw;
		}
	}

	private static bool CheckProjectHasEPT(Guid projGuid, IPlatformContext platformContext)
	{
		WorkflowDataSet workflowInstanceForProject = platformContext.Dal.Operational.Workflow.GetWorkflowInstanceForProject(projGuid);
		if (workflowInstanceForProject.WorkflowInstance.Count == 0)
		{
			return false;
		}
		return true;
	}

	private static bool IsProjectTypeValidForEPT(Microsoft.Office.Project.Server.Library.Project.ProjectType projectType)
	{
		if (projectType == Microsoft.Office.Project.Server.Library.Project.ProjectType.MinRequestValue || projectType == Microsoft.Office.Project.Server.Library.Project.ProjectType.InsertedProject || projectType == Microsoft.Office.Project.Server.Library.Project.ProjectType.MasterProject || projectType == Microsoft.Office.Project.Server.Library.Project.ProjectType.LightWeightProject)
		{
			return true;
		}
		return false;
	}

	public void SaveProject2(Guid projGuid, string projName, int projType, bool isNewProj, Guid jobGuid, Guid sessionGuid, string sessionDescr, bool isFirstPacket, bool isLastPacket, string newVersionStamp, short dataFormatVersion, bool isDataCompressed, byte[] projectData, string winprojBuildNumber)
	{
		bool isPcs = false;
		bool synchronous = false;
		SaveProjectInternal(projGuid, projName, projType, isNewProj, jobGuid, sessionGuid, _context.ResId, sessionDescr, isFirstPacket, isLastPacket, newVersionStamp, dataFormatVersion, isDataCompressed, projectData, winprojBuildNumber, isPcs, synchronous);
	}

	public void SaveProjectInternal(Guid projGuid, string projName, int projType, bool isNewProj, Guid jobGuid, Guid sessionGuid, Guid checkOutByResUid, string sessionDescr, bool isFirstPacket, bool isLastPacket, string newVersionStamp, short dataFormatVersion, bool isDataCompressed, byte[] projectData, string winprojBuildNumber, bool isPcs, bool synchronous)
	{
		DateTime utcNow = DateTime.UtcNow;
		WinProjTraceContext winProjTraceContext = new WinProjTraceContext(_context, ULSCat.msoulscat_PS_ActiveCacheSave, sessionGuid, sessionDescr, jobGuid, projGuid);
		if (winProjTraceContext.ShouldTraceMedium)
		{
			_context.Error.SendTraceTag(1635086703u, winProjTraceContext.TraceCategory, ULSTraceLevel.Medium, winProjTraceContext.GetTraceMessage(string.Concat("Enter SaveProject(", projGuid, ", ", projType, ", ", isNewProj, ", ", jobGuid, ", ", sessionGuid, ", ", sessionDescr, ", ", isFirstPacket, ", ", isLastPacket, ", ", dataFormatVersion, ", ", isDataCompressed, ")")));
		}
		bool flag = false;
		if (_context.IsReadOnly)
		{
			_context.Error.AddGeneralErrorTag(927388u, winProjTraceContext.TraceCategory, PSErrorID.GeneralDalDatabaseIsReadOnly.ToString(), PSErrorID.GeneralDalDatabaseIsReadOnly);
			_context.Error.SendTraceTag(927389u, winProjTraceContext.TraceCategory, ULSTraceLevel.High, winProjTraceContext.GetTraceMessage("Can't Save project since server is in RO mode"));
			ULS.FlushTrace();
			return;
		}
		if (!Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.IsSupportedDataFormatVersion(_context, dataFormatVersion))
		{
			_context.Error.AddGeneralErrorTag(880435818u, winProjTraceContext.TraceCategory, PSErrorID.ActiveCacheUnsupportedDataFormatVersion.ToString(), PSErrorID.ActiveCacheUnsupportedDataFormatVersion, dataFormatVersion);
			return;
		}
		if (!isPcs && !Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.IsSupportedWinprojBuild(winProjTraceContext, winprojBuildNumber))
		{
			_context.Error.AddGeneralErrorTag(862939001u, winProjTraceContext.TraceCategory, PSErrorID.ActiveCacheUnsupportedProjectProfessionalVersion.ToString(), PSErrorID.ActiveCacheUnsupportedProjectProfessionalVersion, winprojBuildNumber);
			return;
		}
		if (projectData == null)
		{
			_context.Error.AddGeneralErrorTag(880435820u, winProjTraceContext.TraceCategory, PSErrorID.ActiveCacheInvalidDataSize.ToString(), PSErrorID.ActiveCacheInvalidDataSize, 0);
			return;
		}
		if (10 > projectData.Length || int.MaxValue <= projectData.Length)
		{
			_context.Error.AddGeneralErrorTag(880435821u, winProjTraceContext.TraceCategory, PSErrorID.ActiveCacheInvalidDataSize.ToString(), PSErrorID.ActiveCacheInvalidDataSize, projectData.Length);
			return;
		}
		_context.Error.SendTraceTag(1713429u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, "Enter SaveProject:: project = " + projGuid);
		try
		{
			Microsoft.Office.Project.Server.Library.Project.ProjectType projectType = GetProjectType(projType);
			if (Microsoft.Office.Project.Server.Library.Project.ProjectType.Global != projectType && projectType != Microsoft.Office.Project.Server.Library.Project.ProjectType.MinRequestValue && Microsoft.Office.Project.Server.Library.Project.ProjectType.Template != projectType)
			{
				throw new WinProjException(winProjTraceContext, PSErrorID.ProjectTypeInvalid.ToString(), PSErrorID.ProjectTypeInvalid);
			}
			bool isEGlobal = GetIsEGlobal(projectType);
			bool flag2 = Microsoft.Office.Project.Server.Library.Project.ProjectType.Template == projectType;
			if (flag2)
			{
				GetSecurityWorker(winProjTraceContext).SaveProjectTemplate();
			}
			else if (isEGlobal)
			{
				GetSecurityWorker(winProjTraceContext).SaveEGlobalProject();
				if (isNewProj)
				{
					CheckRegistryKeyForNewEglobal(winProjTraceContext);
				}
			}
			else if (isNewProj)
			{
				GetSecurityWorker(winProjTraceContext).CreateNewProject();
			}
			else
			{
				GetSecurityWorker(winProjTraceContext).SaveProject(projGuid);
			}
			WinProjVersionStampDataSet winProjVersionStampDataSet = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.ToVersionStamp(winProjTraceContext, newVersionStamp);
			if (winProjTraceContext.ShouldTraceVerbose)
			{
				_context.Error.SendTraceTag(1635086704u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage(string.Concat("SaveProject ", projGuid, ", new version stamp = ", winProjVersionStampDataSet.GetXml(), ")")));
			}
			if (0 >= winProjVersionStampDataSet.ProjVS.Count)
			{
				_context.Error.AddGeneralErrorTag(880435819u, winProjTraceContext.TraceCategory, PSErrorID.ActiveCacheInvalidVersionStampForSave.ToString(), PSErrorID.ActiveCacheInvalidVersionStampForSave);
				return;
			}
			WinProjVersionStampDataSet.ProjVSRow projVSRow = (WinProjVersionStampDataSet.ProjVSRow)winProjVersionStampDataSet.ProjVS.Rows[0];
			DateTime modDate = new DateTime(projVSRow.Date);
			int rank = projVSRow.Rank;
			int rev = projVSRow.Rev;
			DataStoreEnum dataStore = GetDataStore(isEGlobal);
			WinProjDal dal = GetDal(dataStore, _context);
			ProjectDal projectDal = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectDal(winProjTraceContext, dataStore);
			ProjectDataSet projectDataSet = new ProjectDataSet();
			projectDataSet = ((!UseTaskListSyncFlagForProjectDatabaseUpgrade.IsInstalled(_context.Dal)) ? projectDal.GetBasicProjectInfo_Obsolete(projGuid, null, null) : ((!GetBasicProjectInfoWithNoLockDatabaseUpgrade.IsInstalled(_context.Dal)) ? projectDal.GetBasicProjectInfo(projGuid, null, null) : GetBasicProjectInfoWithNoLock(projectDal, dataStore, projGuid, null, null)));
			ProjectDataSet.ProjectDataTable project = projectDataSet.Project;
			ValidateProjectForSave(projectDataSet, projGuid, sessionGuid, checkOutByResUid, projectType, winProjTraceContext);
			ProjectDataSet.ProjectRow projectRow = project[0];
			if (100 > projectRow.PROJ_TYPE && !flag2 && !isEGlobal)
			{
				GetSecurityWorker(winProjTraceContext).SaveProject(projGuid);
			}
			string pROJ_SESSION_DESCRIPTION = projectRow.PROJ_SESSION_DESCRIPTION;
			Guid projectOwner = dal.GetProjectOwner(projGuid);
			string existingProjectName = (string)projectRow["PROJ_NAME"];
			if (isEGlobal)
			{
				synchronous = true;
				isPcs = false;
			}
			Guid resId = _context.ResId;
			SerializableProjectSaveData serializableProjectSaveData = new SerializableProjectSaveData(projGuid, projName, isNewProj, jobGuid, sessionGuid, checkOutByResUid, isFirstPacket, isLastPacket, dataFormatVersion, isDataCompressed, projectData, winprojBuildNumber, isPcs, modDate, rank, rev, pROJ_SESSION_DESCRIPTION, projectOwner, existingProjectName, projType, resId);
			if (!_context.Error.HasErrors)
			{
				bool projNeedsTaskListSync = !UseTaskListSyncFlagForProjectDatabaseUpgrade.IsInstalled(_context.Dal) || KillSwitch.ProjectNeedsTaskSyncKillSwitch_IsActivated || projectRow.IsNull("SYNC_TASKS_TO_TASKLIST") || (bool)projectRow["SYNC_TASKS_TO_TASKLIST"];
				if (synchronous)
				{
					SaveProjectData(serializableProjectSaveData, winProjTraceContext, projNeedsTaskListSync);
					return;
				}
				WinProjSaveQueue queue = WinProjSaveQueue.GetQueue(projGuid, jobGuid, winProjTraceContext);
				queue.AddSaveChunkToJob(serializableProjectSaveData);
			}
		}
		catch (Exception ex)
		{
			flag = true;
			if (!HandleWinProjDatabaseWriteException(winProjTraceContext, ex))
			{
				throw;
			}
		}
		finally
		{
			if (flag || _context.Error.HasErrors)
			{
				Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.FireProjectSaveFailedEvent(winProjTraceContext, projGuid, projName);
			}
			if (winProjTraceContext.ShouldTraceVerbose)
			{
				_context.Error.SendTraceTag(1635086710u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage(string.Concat("Exit SaveProject(", projGuid, ", ", projType, ", ", isNewProj, ", ", jobGuid, ", ", sessionGuid, ", ", sessionDescr, ", ", isFirstPacket, ", ", isLastPacket, ", ", dataFormatVersion, ", ", isDataCompressed, ")")));
			}
			DateTime utcNow2 = DateTime.UtcNow;
			TimeSpan timeSpan = utcNow2 - utcNow;
			if (winProjTraceContext.ShouldTracePerf && timeSpan > WinProjConsts.PerfLogTimeSpan)
			{
				_context.Error.SendTraceTag(880435826u, winProjTraceContext.TraceCategory, winProjTraceContext.PerfTraceLevel, winProjTraceContext.GetTraceMessage("ActiveCache PERF: \t SaveProject: \t " + (utcNow2 - utcNow).TotalMilliseconds.ToString("F4")));
			}
			_context.Error.SendTraceTag(1713430u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, "Leave SaveProject");
		}
	}

	private static WinProjDal GetDal(DataStoreEnum store, IPlatformContext platformContext)
	{
		if (DataStoreEnum.PublishedStore != store)
		{
			return platformContext.Dal.Working.WinProj;
		}
		return platformContext.Dal.Operational.WinProj;
	}

	private static DataStoreEnum GetDataStore(bool isEGlobal)
	{
		if (!isEGlobal)
		{
			return DataStoreEnum.WorkingStore;
		}
		return DataStoreEnum.PublishedStore;
	}

	private static bool GetIsEGlobal(Microsoft.Office.Project.Server.Library.Project.ProjectType projectType)
	{
		return Microsoft.Office.Project.Server.Library.Project.ProjectType.Global == projectType;
	}

	private static Microsoft.Office.Project.Server.Library.Project.ProjectType GetProjectType(int projType)
	{
		return Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectType(projType);
	}

	internal static void SaveProjectData(SerializableProjectSaveData serializableProjectSaveData, WinProjTraceContext traceContext, bool projNeedsTaskListSync)
	{
		ULS.ShipAssertTag(6911384u, ULSCat.msoulscat_PS_ProjectServerGeneral, serializableProjectSaveData != null, "serializableProjectSaveData must not be null");
		ULS.ShipAssertTag(6911385u, ULSCat.msoulscat_PS_ProjectServerGeneral, traceContext != null, "traceContext must not be null");
		IPlatformContext platformContext = traceContext.Context;
		ULS.ShipAssertTag(6911386u, ULSCat.msoulscat_PS_ProjectServerGeneral, platformContext != null, "platformContext must not be null");
		ULS.ShipAssertTag(6911387u, ULSCat.msoulscat_PS_ProjectServerGeneral, !platformContext.Error.HasErrors, "Should not be errors in platformContext (beginning of SaveProjectData). {0}", platformContext.Error.GetAllErrorsXmlString());
		Microsoft.Office.Project.Server.Library.Project.ProjectType projectType = GetProjectType(serializableProjectSaveData.ProjType);
		bool isEGlobal = GetIsEGlobal(projectType);
		DataStoreEnum dataStore = GetDataStore(isEGlobal);
		WinProjDal dal = GetDal(dataStore, platformContext);
		IWinProjSaveProcessor saveProcessor = WinProjSaveProcessorFactory.GetSaveProcessor(traceContext);
		if (serializableProjectSaveData.IsDataCompressed)
		{
			if (traceContext.ShouldTraceVerbose)
			{
				platformContext.Error.SendTraceTag(1635086705u, traceContext.TraceCategory, ULSTraceLevel.Verbose, traceContext.GetTraceMessage("Compressed data size = " + serializableProjectSaveData.ProjectData.Length));
			}
			serializableProjectSaveData.ProjectData = GeneralUtility.Decompress(serializableProjectSaveData.ProjectData);
		}
		if (traceContext.ShouldTraceVerbose)
		{
			platformContext.Error.SendTraceTag(1635086706u, traceContext.TraceCategory, ULSTraceLevel.Verbose, traceContext.GetTraceMessage("Decompressed data size = " + serializableProjectSaveData.ProjectData.Length));
		}
		using MemoryStream memoryStream = new MemoryStream(serializableProjectSaveData.ProjectData);
		using BinaryReader reader = new BinaryReader(memoryStream, Encoding.Unicode);
		P12Deserializer p12Deserializer = new P12Deserializer(traceContext, serializableProjectSaveData.ProjGuid, serializableProjectSaveData.ProjName, isEGlobal, serializableProjectSaveData.ModDate, serializableProjectSaveData.ProjRevRank, serializableProjectSaveData.ProjRevCounter, memoryStream, serializableProjectSaveData.IsNewProj, dal, saveProcessor, serializableProjectSaveData.JobGuid, null, serializableProjectSaveData.SessionGuid, serializableProjectSaveData.CheckOutByResUid, serializableProjectSaveData.SessionDescription, projectType, serializableProjectSaveData.ProjectOwner, reader, Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetWinProjProjectData(serializableProjectSaveData.WinprojBuildNumber), serializableProjectSaveData.WinprojBuildNumber);
		P12StreamHeader p12StreamHeader = p12Deserializer.ReadStreamHeader();
		if (!Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.IsSupportedDataFormatVersion(platformContext, p12StreamHeader.Version))
		{
			platformContext.Error.AddGeneralErrorTag(880435822u, traceContext.TraceCategory, PSErrorID.ActiveCacheUnsupportedDataFormatVersion.ToString(), PSErrorID.ActiveCacheUnsupportedDataFormatVersion, p12StreamHeader.Version);
			throw new WinProjException(traceContext, PSErrorID.ActiveCacheUnsupportedDataFormatVersion.ToString(), PSErrorID.ActiveCacheUnsupportedDataFormatVersion, p12StreamHeader.Version);
		}
		bool shouldOverwriteProject = p12StreamHeader.ShouldOverwriteProject;
		if (shouldOverwriteProject && traceContext.ShouldTraceHigh)
		{
			platformContext.Error.SendTraceTag(858942513u, traceContext.TraceCategory, ULSTraceLevel.High, traceContext.GetTraceMessage("overwriting Project"));
		}
		p12Deserializer.OverwriteProject = shouldOverwriteProject;
		if (serializableProjectSaveData.IsFirstPacket)
		{
			saveProcessor.FailIfNotCheckedOut(serializableProjectSaveData.ProjGuid, serializableProjectSaveData.ProjName, dataStore, serializableProjectSaveData.CheckOutByResUid, serializableProjectSaveData.SessionGuid, serializableProjectSaveData.SessionDescription, serializableProjectSaveData.JobGuid, projectType, serializableProjectSaveData.ModDate, serializableProjectSaveData.ProjRevRank, serializableProjectSaveData.ProjRevCounter, shouldOverwriteProject, serializableProjectSaveData.IsNewProj, serializableProjectSaveData.ProjectOwner);
			if (isEGlobal)
			{
				Guid backupProjGuid = PSUtility.NewSequentialUid();
				saveProcessor.StartEnterpriseGlobalProjectUpdate(serializableProjectSaveData.ProjGuid, serializableProjectSaveData.ProjName, dataStore, serializableProjectSaveData.CallerResId, serializableProjectSaveData.SessionGuid, serializableProjectSaveData.SessionDescription, serializableProjectSaveData.JobGuid, projectType, serializableProjectSaveData.ModDate, serializableProjectSaveData.ProjRevRank, serializableProjectSaveData.ProjRevCounter, shouldOverwriteProject, serializableProjectSaveData.IsNewProj, serializableProjectSaveData.ProjectOwner, backupProjGuid, serializableProjectSaveData.ModDate, Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetWinprojProjectVersion(p12StreamHeader.Version, serializableProjectSaveData.WinprojBuildNumber));
			}
			saveProcessor.AcquireWriteLock(serializableProjectSaveData.ProjGuid, serializableProjectSaveData.ProjName, dataStore, serializableProjectSaveData.CheckOutByResUid, serializableProjectSaveData.SessionGuid, serializableProjectSaveData.SessionDescription, serializableProjectSaveData.JobGuid, projectType, serializableProjectSaveData.ModDate, serializableProjectSaveData.ProjRevRank, serializableProjectSaveData.ProjRevCounter, shouldOverwriteProject, serializableProjectSaveData.IsNewProj, serializableProjectSaveData.ProjectOwner, getPendingLock: true);
			ULS.ShipAssertTag(6911388u, ULSCat.msoulscat_PS_ProjectServerGeneral, !platformContext.Error.HasErrors, "Should not be errors in platformContext (middle of SaveProjectFromQueue). {0}", platformContext.Error.GetAllErrorsXmlString());
			if (!isEGlobal)
			{
				saveProcessor.StartProjectSave(serializableProjectSaveData.ProjGuid, serializableProjectSaveData.ProjName, dataStore, serializableProjectSaveData.CallerResId, serializableProjectSaveData.SessionGuid, serializableProjectSaveData.SessionDescription, serializableProjectSaveData.JobGuid, projectType, serializableProjectSaveData.ModDate, serializableProjectSaveData.ProjRevRank, serializableProjectSaveData.ProjRevCounter, shouldOverwriteProject, serializableProjectSaveData.IsNewProj, serializableProjectSaveData.ProjectOwner, Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetWinprojProjectVersion(p12StreamHeader.Version, serializableProjectSaveData.WinprojBuildNumber));
				if (serializableProjectSaveData.ProjName == null || 0 >= serializableProjectSaveData.ProjName.Length)
				{
					throw new WinProjException(traceContext, PSErrorID.ProjectNameInvalid.ToString(), PSErrorID.ProjectNameInvalid, serializableProjectSaveData.ProjName);
				}
				if (serializableProjectSaveData.ProjName != serializableProjectSaveData.ExistingProjectName)
				{
					if (dal.ProjectDal.CheckProjectNameExists(serializableProjectSaveData.ProjName, serializableProjectSaveData.ProjGuid))
					{
						throw new WinProjException(traceContext, PSErrorID.ProjectNameAlreadyExists.ToString(), PSErrorID.ProjectNameAlreadyExists, serializableProjectSaveData.ProjName);
					}
					saveProcessor.SetProjectName(serializableProjectSaveData.ProjGuid, serializableProjectSaveData.ProjName, dataStore, serializableProjectSaveData.CallerResId, serializableProjectSaveData.SessionGuid, serializableProjectSaveData.SessionDescription, serializableProjectSaveData.JobGuid, projectType, serializableProjectSaveData.ModDate, serializableProjectSaveData.ProjRevRank, serializableProjectSaveData.ProjRevCounter, shouldOverwriteProject, serializableProjectSaveData.IsNewProj, serializableProjectSaveData.ProjectOwner);
				}
			}
		}
		else
		{
			saveProcessor.UpdateWriteLock(serializableProjectSaveData.ProjGuid, serializableProjectSaveData.ProjName, dataStore, serializableProjectSaveData.CheckOutByResUid, serializableProjectSaveData.SessionGuid, serializableProjectSaveData.SessionDescription, serializableProjectSaveData.JobGuid, projectType, serializableProjectSaveData.ModDate, serializableProjectSaveData.ProjRevRank, serializableProjectSaveData.ProjRevCounter, shouldOverwriteProject, serializableProjectSaveData.IsNewProj, serializableProjectSaveData.ProjectOwner);
		}
		p12Deserializer.PreProcess(serializableProjectSaveData.IsFirstPacket, serializableProjectSaveData.IsLastPacket);
		Dictionary<Guid, object> dictionary = new Dictionary<Guid, object>();
		bool flag = false;
		while (memoryStream.Position < memoryStream.Length)
		{
			P12ContainerHeader p12ContainerHeader = p12Deserializer.ReadContainerHeader();
			ContainerID containerID = p12ContainerHeader.ContainerID;
			dictionary.Clear();
			flag = ShouldCheckIfNewOrUpdated(shouldOverwriteProject, containerID, traceContext);
			if (isEGlobal)
			{
				if (ContainerID.Project == containerID || (!serializableProjectSaveData.IsNewProj && Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.IsFrontEndContainerID(containerID)) || (serializableProjectSaveData.IsNewProj && (containerID == ContainerID.Calendar || ContainerID.EnterpriseCalendar == containerID)))
				{
					p12Deserializer.PreReadContainerData(p12ContainerHeader);
				}
				else
				{
					if (traceContext.ShouldTraceVerbose)
					{
						platformContext.Error.SendTraceTag(1635086708u, traceContext.TraceCategory, ULSTraceLevel.Verbose, traceContext.GetTraceMessage("********** Ignoring container for eglobal save: " + containerID));
					}
					memoryStream.Seek(p12ContainerHeader.ContainerEndOffset, SeekOrigin.Begin);
				}
			}
			else
			{
				p12Deserializer.PreReadContainerData(p12ContainerHeader);
			}
			if (flag && !p12ContainerHeader.HasCustomData)
			{
				GetExistingObjectGuids(dal, serializableProjectSaveData.ProjGuid, containerID, dictionary, traceContext);
			}
			int num = 0;
			Dictionary<int, Guid> listItemMappings = new Dictionary<int, Guid>();
			if (containerID == ContainerID.Task && projNeedsTaskListSync)
			{
				Project.TryRunActionWithProjectWorkspaceWeb(platformContext, serializableProjectSaveData.ProjGuid, delegate(SPWeb web)
				{
					//IL_002a: Unknown result type (might be due to invalid IL or missing references)
					//IL_0030: Expected O, but got Unknown
					SPList taskList = AdminProjectSiteAllocator.GetTaskList(web);
					if (taskList != null)
					{
						if (!taskList.IsThrottled)
						{
							foreach (SPListItem item in (SPBaseCollection)taskList.Items)
							{
								SPListItem val = item;
								listItemMappings.Add(((SPItem)val).ID, val.UniqueId);
							}
							return;
						}
						platformContext.Error.SendTraceTag(25264722u, traceContext.TraceCategory, ULSTraceLevel.High, "Cannot enumerate over list as it has too many items");
					}
				});
			}
			while (memoryStream.Position < p12ContainerHeader.ContainerEndOffset)
			{
				p12Deserializer.PreReadRow(p12ContainerHeader);
				Row row = p12Deserializer.ReadNextRow(p12ContainerHeader, listItemMappings);
				if (isEGlobal && containerID == ContainerID.Calendar)
				{
					row.ContainerID = ContainerID.EnterpriseCalendar;
				}
				if (flag && row.GetRowType() == Row.RowType.New)
				{
					if (dictionary.ContainsKey(row.Guid))
					{
						row.SetRowType(Row.RowType.Updated);
					}
					else
					{
						row.SetRowType(Row.RowType.New);
					}
				}
				p12Deserializer.PostReadRow(p12ContainerHeader, row);
				p12Deserializer.ProcessRow(row);
				num++;
			}
			if (traceContext.ShouldTraceVerbose)
			{
				platformContext.Error.SendTraceTag(1635086709u, traceContext.TraceCategory, ULSTraceLevel.Verbose, traceContext.GetTraceMessage(string.Concat("Processed ", num, " rows for container ", containerID, " with flags ", p12ContainerHeader.Flags.ToString("X"))));
			}
			if (!isEGlobal || ContainerID.Project == containerID || (!serializableProjectSaveData.IsNewProj && Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.IsFrontEndContainerID(containerID)) || (serializableProjectSaveData.IsNewProj && (containerID == ContainerID.Calendar || ContainerID.EnterpriseCalendar == containerID)))
			{
				p12Deserializer.PostReadContainerData(p12ContainerHeader);
			}
			dictionary.Clear();
		}
		p12Deserializer.PostProcess(serializableProjectSaveData.IsFirstPacket, serializableProjectSaveData.IsLastPacket);
		ULS.ShipAssertTag(6911389u, ULSCat.msoulscat_PS_ProjectServerGeneral, !platformContext.Error.HasErrors, "Should not be errors in platformContext (end of SaveProjectFromQueue). {0}", platformContext.Error.GetAllErrorsXmlString());
	}

	public DataSet GetProjectServerSettings(Guid projUid)
	{
		DataSet projectServerSettings = _context.Dal.Operational.Admin.GetProjectServerSettings(_context.EncodedClaims, _context.ResId, projUid);
		PrjAdminResourceManager.LocalizeColumns(projectServerSettings.Tables[0], _context, "WSEC_GRP_NAME");
		return projectServerSettings;
	}

	public string PreReadProject(Guid projGuid, int projType, int datastore, bool checkout, bool isCheckedOutEglobal, Guid sessionGuid, string sessionDescr, uint flags, int lcid, short dataFormatVersion, string winprojBuildNumber, out bool isCheckedOut)
	{
		PreReadProjectDataSet preReadProjectDataSet = PreReadProjectInternal(projGuid, projType, datastore, checkout, isCheckedOutEglobal, sessionGuid, sessionDescr, flags, lcid, dataFormatVersion, winprojBuildNumber);
		if (preReadProjectDataSet == null)
		{
			isCheckedOut = false;
			return null;
		}
		isCheckedOut = preReadProjectDataSet.PreReadTable[0].CheckedOut;
		return preReadProjectDataSet.PreReadTable[0].ServerVersionStamp;
	}

	public PreReadProjectDataSet PreReadProject2(Guid projGuid, int projType, int datastore, bool checkout, bool isCheckedOutEglobal, Guid sessionGuid, string sessionDescr, uint flags, int lcid, short dataFormatVersion, string winprojBuildNumber)
	{
		return PreReadProjectInternal(projGuid, projType, datastore, checkout, isCheckedOutEglobal, sessionGuid, sessionDescr, flags, lcid, dataFormatVersion, winprojBuildNumber);
	}

	internal PreReadProjectDataSet PreReadProjectInternal(Guid projGuid, int projType, int datastore, bool checkout, bool isCheckedOutEglobal, Guid sessionGuid, string sessionDescr, uint flags, int lcid, short dataFormatVersion, string winprojBuildNumber, bool keepWriteLock = false, bool isCallingFromPCS = false, PCSLoadData pcsLoadData = null)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("WinProj - PreReadProject2");
		try
		{
			bool flag = false;
			DateTime utcNow = DateTime.UtcNow;
			WinProjTraceContext winProjTraceContext = new WinProjTraceContext(_context, ULSCat.msoulscat_PS_ActiveCacheLoad, sessionGuid, sessionDescr, Guid.Empty, projGuid);
			if (winProjTraceContext.ShouldTraceMedium)
			{
				_context.Error.SendTraceTag(1635086711u, winProjTraceContext.TraceCategory, ULSTraceLevel.Medium, winProjTraceContext.GetTraceMessage(string.Concat("Enter PreReadProject(", projGuid, ", ", projType, ", ", datastore, ", ", checkout, ", ", isCheckedOutEglobal, ", ", sessionGuid, ", ", sessionDescr, ", ", flags, ", ", lcid, ")")));
			}
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			if (!Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.IsSupportedDataFormatVersion(_context, dataFormatVersion))
			{
				_context.Error.AddGeneralErrorTag(862939184u, winProjTraceContext.TraceCategory, PSErrorID.ActiveCacheUnsupportedDataFormatVersion.ToString(), PSErrorID.ActiveCacheUnsupportedDataFormatVersion, dataFormatVersion);
				return null;
			}
			if (!isCallingFromPCS && !Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.IsSupportedWinprojBuild(winProjTraceContext, winprojBuildNumber))
			{
				_context.Error.AddGeneralErrorTag(862939185u, winProjTraceContext.TraceCategory, PSErrorID.ActiveCacheUnsupportedProjectProfessionalVersion.ToString(), PSErrorID.ActiveCacheUnsupportedProjectProfessionalVersion, winprojBuildNumber);
				return null;
			}
			_context.Error.SendTraceTag(1713431u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, "Enter PreReadProject:: project = " + projGuid);
			try
			{
				Microsoft.Office.Project.Server.Library.Project.ProjectType projectType = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectType(projType);
				if (Microsoft.Office.Project.Server.Library.Project.ProjectType.Global != projectType && projectType != Microsoft.Office.Project.Server.Library.Project.ProjectType.MinRequestValue && Microsoft.Office.Project.Server.Library.Project.ProjectType.Template != projectType)
				{
					throw new WinProjException(winProjTraceContext, PSErrorID.ProjectTypeInvalid.ToString(), PSErrorID.ProjectTypeInvalid);
				}
				flag3 = Microsoft.Office.Project.Server.Library.Project.ProjectType.Global == projectType;
				bool flag5 = Microsoft.Office.Project.Server.Library.Project.ProjectType.Template == projectType;
				if (!isCallingFromPCS)
				{
					if (flag5)
					{
						GetSecurityWorker(winProjTraceContext).OpenProjectTemplate();
					}
					else if (flag3)
					{
						GetSecurityWorker(winProjTraceContext).OpenEGlobalProject();
					}
					else
					{
						GetSecurityWorker(winProjTraceContext).OpenProject(projGuid);
					}
				}
				ProjectDataSet.ProjectDataTable projectTable = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectTable(flag3, projGuid, (DataStoreEnum)datastore, projectType, winProjTraceContext, pcsLoadData);
				if (0 >= projectTable.Rows.Count)
				{
					throw new WinProjException(winProjTraceContext, PSErrorID.ProjectDoesNotExist.ToString(), PSErrorID.ProjectDoesNotExist, projGuid);
				}
				projGuid = projectTable[0].PROJ_UID;
				ProjectDataSet.ProjectRow projectRow = projectTable[0];
				if (!Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.AreProjectTypesCompatible(projectType, (Microsoft.Office.Project.Server.Library.Project.ProjectType)projectRow.PROJ_TYPE))
				{
					winProjTraceContext.Error.AddGeneralErrorTag(1635086712u, winProjTraceContext.TraceCategory, PSErrorID.ActiveCacheProjectTypeMismatch.ToString(), PSErrorID.ActiveCacheProjectTypeMismatch);
					throw new WinProjException(winProjTraceContext, PSErrorID.ActiveCacheProjectTypeMismatch.ToString(), PSErrorID.ActiveCacheProjectTypeMismatch);
				}
				if (datastore == 0 || 1 == datastore)
				{
					if (checkout)
					{
						if (!projectRow.IsNull("PROJ_CHECKOUTBY"))
						{
							if (!projectRow.PROJ_CHECKOUTBY.Equals(_context.ResId))
							{
								throw new WinProjException(winProjTraceContext, PSErrorID.CICOCheckedOutToOtherUser.ToString(), PSErrorID.CICOCheckedOutToOtherUser);
							}
							if (sessionGuid != projectRow.PROJ_SESSION_UID)
							{
								throw new WinProjException(winProjTraceContext, PSErrorID.CICOCheckedOutInOtherSession.ToString(), PSErrorID.CICOCheckedOutInOtherSession);
							}
							flag = true;
						}
						else if (!_context.IsReadOnly)
						{
							if (Guid.Empty.Equals(sessionGuid))
							{
								throw new WinProjException(winProjTraceContext, PSErrorID.CICOInvalidSessionGuid.ToString(), PSErrorID.CICOInvalidSessionGuid, projGuid, null);
							}
							if (!flag3)
							{
								GetSecurityWorker(winProjTraceContext).SaveProject(projGuid);
							}
							else
							{
								GetSecurityWorker(winProjTraceContext).SaveEGlobalProject();
							}
							flag = CheckoutProject(projGuid, sessionGuid, sessionDescr, projType, winProjTraceContext, !projectRow.PROJ_IS_TASK_LIST);
							if (!flag)
							{
								winProjTraceContext.Context.Error.SendTraceTag(1893335u, winProjTraceContext.TraceCategory, ULSTraceLevel.Unexpected, winProjTraceContext.GetTraceMessage("Checking out Project=" + projGuid.ToString("D", CultureInfo.InvariantCulture) + " has failed while server is not in Read-only mode."));
							}
						}
						else
						{
							_context.Error.SendTraceTag(927392u, winProjTraceContext.TraceCategory, ULSTraceLevel.Medium, winProjTraceContext.GetTraceMessage("Not Checking out project since the server is in read-only mode"));
						}
					}
					if (pcsLoadData == null && !_context.IsReadOnly)
					{
						Project project = new Project(_context);
						if (keepWriteLock && !flag3)
						{
							project.UpdateWriteLock(projGuid, _context.ResId, sessionGuid, (DataStoreEnum)datastore, ignoreCheckout: true);
						}
						else
						{
							project.AcquireReadLock(projGuid, (DataStoreEnum)datastore);
							flag2 = true;
						}
					}
					if (_context.Error.HasErrors)
					{
						return null;
					}
				}
				WinProjVersionStampDataSet winProjVersionStampDataSet = new WinProjVersionStampDataSet();
				int revRank = 0;
				int revCount = 0;
				DateTime dateTime = (DateTime)projectRow["MOD_DATE"];
				WinProjVersionStampDataSet.ProjVSRow projVSRow = winProjVersionStampDataSet.ProjVS.NewProjVSRow();
				winProjVersionStampDataSet.ProjVS.AddProjVSRow(projVSRow);
				if (!flag3)
				{
					projVSRow.Guid = projGuid;
					projVSRow.Rank = (int)projectRow["PROJ_CURRENT_REV_RANK"];
					projVSRow.Rev = (int)projectRow["PROJ_CURRENT_REV_COUNTER"];
					projVSRow.Date = dateTime.Ticks;
				}
				else
				{
					WinProjDal winProjDal = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetWinProjDal(winProjTraceContext, (DataStoreEnum)datastore);
					DataSet dataSet = null;
					DataSet dataSet2 = null;
					DataSet dataSet3 = null;
					if (pcsLoadData != null)
					{
						dataSet = pcsLoadData.calendarRevisionCounters;
						dataSet2 = pcsLoadData.lookupTableRevisionCounters;
						dataSet3 = pcsLoadData.customFieldRevisionCounters;
						revRank = pcsLoadData.eglobalRank;
						revCount = pcsLoadData.eglobalRevision;
					}
					else
					{
						winProjDal.GetLatestEGlobalRevisionCounter(out revRank, out revCount);
						ISqlBatchRequest sqlBatchRequest = _context.Dal.GetSqlBatchRequest("Read Counters for EGlobal");
						BatchResultForQuery<DataSet> latestBaseCalendarRevisionCounters = winProjDal.GetLatestBaseCalendarRevisionCounters(sqlBatchRequest);
						BatchResultForQuery<DataSet> latestLookupTableRevisionCounters = winProjDal.GetLatestLookupTableRevisionCounters(sqlBatchRequest, lcid);
						BatchResultForQuery<DataSet> latestCustomFieldRevisionCounters = winProjDal.GetLatestCustomFieldRevisionCounters(sqlBatchRequest);
						sqlBatchRequest.ProcessRequests();
						dataSet = latestBaseCalendarRevisionCounters.DataSet;
						dataSet2 = latestLookupTableRevisionCounters.DataSet;
						dataSet3 = latestCustomFieldRevisionCounters.DataSet;
					}
					projVSRow.Guid = projGuid;
					projVSRow.Rank = revRank;
					projVSRow.Rev = revCount;
					projVSRow.Date = dateTime.Ticks;
					if (!isCheckedOutEglobal)
					{
						DataTable dataTable = dataSet.Tables[0];
						if (dataTable != null)
						{
							for (int i = 0; i < dataTable.Rows.Count; i++)
							{
								DataRow dataRow = dataTable.Rows[i];
								WinProjVersionStampDataSet.CalVSRow calVSRow = winProjVersionStampDataSet.CalVS.NewCalVSRow();
								winProjVersionStampDataSet.CalVS.AddCalVSRow(calVSRow);
								calVSRow.Guid = (Guid)dataRow["CAL_UID"];
								calVSRow.Rank = (int)dataRow["CAL_CURRENT_REV_RANK"];
								calVSRow.Rev = (int)dataRow["CAL_CURRENT_REV_COUNTER"];
							}
						}
						DataTable dataTable2 = dataSet2.Tables[0];
						if (dataTable2 != null)
						{
							for (int j = 0; j < dataTable2.Rows.Count; j++)
							{
								DataRow dataRow2 = dataTable2.Rows[j];
								WinProjVersionStampDataSet.LTVSRow lTVSRow = winProjVersionStampDataSet.LTVS.NewLTVSRow();
								winProjVersionStampDataSet.LTVS.AddLTVSRow(lTVSRow);
								lTVSRow.Guid = (Guid)dataRow2["LT_UID"];
								lTVSRow.Rank = (int)dataRow2["LT_CURRENT_REV_RANK"];
								lTVSRow.Rev = (int)dataRow2["LT_CURRENT_REV_COUNTER"];
								lTVSRow.LCID = (int)dataRow2["LT_LCID"];
							}
						}
						DataTable dataTable3 = dataSet3.Tables[0];
						if (dataTable3 != null)
						{
							for (int k = 0; k < dataTable3.Rows.Count; k++)
							{
								DataRow dataRow3 = dataTable3.Rows[k];
								WinProjVersionStampDataSet.CFVSRow cFVSRow = winProjVersionStampDataSet.CFVS.NewCFVSRow();
								winProjVersionStampDataSet.CFVS.AddCFVSRow(cFVSRow);
								cFVSRow.Guid = (Guid)dataRow3["MD_PROP_UID"];
								cFVSRow.Rank = (int)dataRow3["MD_PROP_CURRENT_REV_RANK"];
								cFVSRow.Rev = (int)dataRow3["MD_PROP_CURRENT_REV_COUNTER"];
							}
						}
					}
				}
				winProjVersionStampDataSet.AcceptChanges();
				PreReadProjectDataSet preReadProjectDataSet = new PreReadProjectDataSet();
				PreReadProjectDataSet.PreReadTableRow preReadTableRow = preReadProjectDataSet.PreReadTable.NewPreReadTableRow();
				if (flag3)
				{
					preReadTableRow.GlobalLastModified = projectRow.PROJ_LAST_SAVED;
				}
				else
				{
					ProjectDataSet.ProjectDataTable projectDataTable = null;
					if (pcsLoadData != null)
					{
						projectDataTable = pcsLoadData.eglobalProjectInfo.Project;
					}
					else
					{
						ProjectDal projectDal = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectDal(winProjTraceContext, DataStoreEnum.PublishedStore);
						projectDataTable = ((!UseTaskListSyncFlagForProjectDatabaseUpgrade.IsInstalled(_context.Dal)) ? projectDal.GetBasicProjectInfo_Obsolete(Guid.Empty, null, 2).Project : ((!GetBasicProjectInfoWithNoLockDatabaseUpgrade.IsInstalled(_context.Dal)) ? projectDal.GetBasicProjectInfo(Guid.Empty, null, 2).Project : GetBasicProjectInfoWithNoLock(projectDal, DataStoreEnum.PublishedStore, Guid.Empty, null, 2).Project));
					}
					if (projectDataTable.Rows.Count <= 0)
					{
						throw new WinProjException(winProjTraceContext, PSErrorID.ProjectDoesNotExist.ToString(), PSErrorID.ProjectDoesNotExist, projGuid);
					}
					ProjectDataSet.ProjectRow projectRow2 = projectDataTable[0];
					preReadTableRow.GlobalLastModified = projectRow2.PROJ_LAST_SAVED;
				}
				Guid guid = (projectRow.IsWSTS_SERVER_UIDNull() ? Guid.Empty : projectRow.WSTS_SERVER_UID);
				string text = (projectRow.IsWPROJ_STS_SUBWEB_NAMENull() ? "" : projectRow.WPROJ_STS_SUBWEB_NAME);
				if (guid == Guid.Empty || string.IsNullOrEmpty(text))
				{
					preReadTableRow.ProjectWorkspaceUrl = "";
				}
				else
				{
					string wssServerRootUrlFromWssServerUid = new SharePointWrapper(_context).GetWssServerRootUrlFromWssServerUid(guid);
					preReadTableRow.ProjectWorkspaceUrl = SPUtility.ConcatUrls(wssServerRootUrlFromWssServerUid, text);
				}
				preReadTableRow.ServerVersionStamp = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.FromVersionStamp(winProjVersionStampDataSet);
				if (pcsLoadData != null)
				{
					preReadTableRow.CanSaveProtectedBaseline = pcsLoadData.canSaveProtectedBaseline;
				}
				else
				{
					preReadTableRow.CanSaveProtectedBaseline = _context.Security.AccessCheckProject(PSSecurityCategoryPermission.SaveProtectedBaseline, projGuid);
				}
				preReadTableRow.CheckedOut = flag;
				preReadProjectDataSet.PreReadTable.Rows.Add(preReadTableRow);
				preReadProjectDataSet.AcceptChanges();
				if (winProjTraceContext.ShouldTraceVerbose)
				{
					_context.Error.SendTraceTag(1635086713u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage(string.Concat("PreReadProject ", projGuid, ", version stamp = ", winProjVersionStampDataSet.GetXml(), ")")));
				}
				return preReadProjectDataSet;
			}
			catch (Exception ex)
			{
				flag4 = true;
				if (!HandleWinProjDatabaseWriteException(winProjTraceContext, ex))
				{
					throw;
				}
			}
			finally
			{
				if (flag4 || _context.Error.HasErrors)
				{
					if (flag2 && !_context.IsReadOnly)
					{
						Project project2 = new Project(_context);
						project2.ReleaseReadLock(projGuid, (DataStoreEnum)datastore);
					}
					if (flag)
					{
						try
						{
							if (flag3)
							{
								ProjectMain.CheckinProject(_context, _context.ResId, projGuid, sessionGuid, force: false, DataStoreEnum.PublishedStore);
							}
							else
							{
								Project project3 = new Project(_context);
								project3.QueueCheckInProject(PSUtility.NewSequentialUid(), projGuid, force: false, sessionGuid, sessionDescr);
							}
						}
						catch (Exception ex2)
						{
							if (winProjTraceContext.ShouldTraceMonitorable)
							{
								_context.Error.SendTraceTag(880435830u, winProjTraceContext.TraceCategory, ULSTraceLevel.Monitorable, winProjTraceContext.GetTraceMessage(ex2.ToString()));
								ULS.FlushTrace();
							}
						}
					}
				}
				if (winProjTraceContext.ShouldTraceVerbose)
				{
					_context.Error.SendTraceTag(1635086714u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage(string.Concat("Exit PreReadProject(", projGuid, ", ", projType, ", ", datastore, ", ", checkout, ", ", isCheckedOutEglobal, ", ", sessionGuid, ", ", sessionDescr, ", ", flags, ", ", lcid, ")")));
				}
				DateTime utcNow2 = DateTime.UtcNow;
				TimeSpan timeSpan = utcNow2 - utcNow;
				WinProjPerfmon.GetInstance().AddProjectOpenTime((long)timeSpan.TotalMilliseconds);
				if (winProjTraceContext.ShouldTracePerf && timeSpan > WinProjConsts.PerfLogTimeSpan)
				{
					_context.Error.SendTraceTag(880435831u, winProjTraceContext.TraceCategory, winProjTraceContext.PerfTraceLevel, winProjTraceContext.GetTraceMessage("ActiveCache PERF: \t PreReadProject: \t " + (utcNow2 - utcNow).TotalMilliseconds.ToString("F4")));
				}
				_context.Error.SendTraceTag(1713432u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, "Leave PreReadProject");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return null;
	}

	public void PostReadProject2(Guid projGuid, int projType, int datastore, Guid sessionGuid, string sessionDescr, short dataFormatVersion, string winprojBuildNumber)
	{
		PostReadProjectInternal(projGuid, projType, datastore, sessionGuid, sessionDescr, dataFormatVersion, winprojBuildNumber);
	}

	internal void PostReadProjectInternal(Guid projGuid, int projType, int datastore, Guid sessionGuid, string sessionDescr, short dataFormatVersion, string winprojBuildNumber, bool keepWriteLock = false, bool isCallingFromPCS = false, PCSLoadData pcsLoadData = null)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("WinProj - PostReadProject2");
		try
		{
			DateTime utcNow = DateTime.UtcNow;
			WinProjTraceContext winProjTraceContext = new WinProjTraceContext(_context, ULSCat.msoulscat_PS_ActiveCacheLoad, sessionGuid, sessionDescr, Guid.Empty, projGuid);
			if (winProjTraceContext.ShouldTraceMedium)
			{
				_context.Error.SendTraceTag(1635086945u, winProjTraceContext.TraceCategory, ULSTraceLevel.Medium, winProjTraceContext.GetTraceMessage(string.Concat("Enter PostReadProject(", projGuid, ", ", projType, ", ", datastore, ", ", sessionGuid, ", ", sessionDescr, ")")));
			}
			if (!Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.IsSupportedDataFormatVersion(_context, dataFormatVersion))
			{
				_context.Error.AddGeneralErrorTag(862939187u, winProjTraceContext.TraceCategory, PSErrorID.ActiveCacheUnsupportedDataFormatVersion.ToString(), PSErrorID.ActiveCacheUnsupportedDataFormatVersion, dataFormatVersion);
				return;
			}
			if (!isCallingFromPCS && !Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.IsSupportedWinprojBuild(winProjTraceContext, winprojBuildNumber))
			{
				_context.Error.AddGeneralErrorTag(862939188u, winProjTraceContext.TraceCategory, PSErrorID.ActiveCacheUnsupportedProjectProfessionalVersion.ToString(), PSErrorID.ActiveCacheUnsupportedProjectProfessionalVersion, winprojBuildNumber);
				return;
			}
			_context.Error.SendTraceTag(1713433u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, "Enter PostReadProject:: project = " + projGuid);
			try
			{
				Microsoft.Office.Project.Server.Library.Project.ProjectType projectType = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectType(projType);
				if (Microsoft.Office.Project.Server.Library.Project.ProjectType.Global != projectType && projectType != Microsoft.Office.Project.Server.Library.Project.ProjectType.MinRequestValue && Microsoft.Office.Project.Server.Library.Project.ProjectType.Template != projectType)
				{
					throw new WinProjException(winProjTraceContext, PSErrorID.ProjectTypeInvalid.ToString(), PSErrorID.ProjectTypeInvalid);
				}
				bool flag = Microsoft.Office.Project.Server.Library.Project.ProjectType.Global == projectType;
				bool flag2 = Microsoft.Office.Project.Server.Library.Project.ProjectType.Template == projectType;
				if (!isCallingFromPCS)
				{
					if (flag2)
					{
						GetSecurityWorker(winProjTraceContext).OpenProjectTemplate();
					}
					else if (flag)
					{
						GetSecurityWorker(winProjTraceContext).OpenEGlobalProject();
					}
					else
					{
						GetSecurityWorker(winProjTraceContext).OpenProject(projGuid);
					}
				}
				ProjectDal projectDal = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectDal(winProjTraceContext, (DataStoreEnum)datastore);
				ISqlBatchRequest sqlBatchRequest = winProjTraceContext.Context.Dal.GetSqlBatchRequest("Batch PostReadProject data read and update/release locks calls");
				BatchResultForQuery<ProjectDataSet> batchResultForQuery = null;
				if (pcsLoadData != null)
				{
					projGuid = ((!flag) ? pcsLoadData.projectInfo.Project[0].PROJ_UID : pcsLoadData.eglobalProjectInfo.Project[0].PROJ_UID);
				}
				else
				{
					projGuid = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectGuid(winProjTraceContext, projGuid, projectType);
					if (UseTaskListSyncFlagForProjectDatabaseUpgrade.IsInstalled(_context.Dal))
					{
						if (flag && ReadFromProjectWithNoLockDatabaseUpgrade.IsInstalled(_context.Dal))
						{
							batchResultForQuery = projectDal.GetBasicProjectInfoForProjectTypeWithNoLock(sqlBatchRequest, System.Convert.ToInt16(projType));
						}
						else if (GetBasicProjectInfoWithNoLockDatabaseUpgrade.IsInstalled(_context.Dal))
						{
							switch (datastore)
							{
							case 1:
								batchResultForQuery = projectDal.GetBasicProjectInfoWithNoLockPub(sqlBatchRequest, projGuid, null, null);
								break;
							case 0:
								batchResultForQuery = projectDal.GetBasicProjectInfoWithNoLockDraft(sqlBatchRequest, projGuid, null, null);
								break;
							}
						}
						else
						{
							batchResultForQuery = projectDal.GetBasicProjectInfo(sqlBatchRequest, projGuid, null, null);
						}
					}
					else
					{
						batchResultForQuery = projectDal.GetBasicProjectInfo_Obsolete(sqlBatchRequest, projGuid, null, null);
					}
				}
				if ((datastore == 0 || 1 == datastore) && pcsLoadData == null && !_context.IsReadOnly)
				{
					Project project = new Project(_context);
					if (keepWriteLock && !flag)
					{
						BatchResultForQuery<DataSet> batchResultForQuery2 = projectDal.UpdateWriteLock(sqlBatchRequest, projGuid, _context.ResId, sessionGuid, acquireWritePendingLock: false, ignoreCheckOut: true);
						sqlBatchRequest.ProcessRequests();
						project.CheckWriteLockForDataSet(batchResultForQuery2.DataSet, projGuid, _context.ResId, sessionGuid, (DataStoreEnum)datastore, ignoreCheckout: true);
					}
					else
					{
						BatchResultForQuery<DataSet> batchResultForQuery3 = projectDal.ReleaseReadLock(sqlBatchRequest, projGuid);
						sqlBatchRequest.ProcessRequests();
						project.CheckReadLockForDataSet(batchResultForQuery3.DataSet, projGuid, (DataStoreEnum)datastore);
						if (_context.Error.HasErrors && _context.Error.LastError == PSErrorID.ProjectHasNoReadLock)
						{
							_context.Error.ClearAllErrors();
							_context.Error.SendTraceTag(2155138u, winProjTraceContext.TraceCategory, ULSTraceLevel.High, winProjTraceContext.GetTraceMessage(PSErrorID.ProjectHasNoReadLock.ToString()));
							ULS.FlushTrace();
						}
					}
				}
				if (sqlBatchRequest.IsBatchPending)
				{
					sqlBatchRequest.ProcessRequests();
				}
				ProjectDataSet.ProjectDataTable projectDataTable = null;
				projectDataTable = ((pcsLoadData == null) ? batchResultForQuery.DataSet.Project : ((!flag) ? pcsLoadData.projectInfo.Project : pcsLoadData.eglobalProjectInfo.Project));
				if (0 >= projectDataTable.Rows.Count)
				{
					throw new WinProjException(winProjTraceContext, PSErrorID.ProjectDoesNotExist.ToString(), PSErrorID.ProjectDoesNotExist, projGuid);
				}
				ProjectDataSet.ProjectRow projectRow = projectDataTable[0];
				if (!Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.AreProjectTypesCompatible(projectType, (Microsoft.Office.Project.Server.Library.Project.ProjectType)projectRow.PROJ_TYPE))
				{
					winProjTraceContext.Error.AddGeneralErrorTag(1635086946u, winProjTraceContext.TraceCategory, PSErrorID.ActiveCacheProjectTypeMismatch.ToString(), PSErrorID.ActiveCacheProjectTypeMismatch);
					throw new WinProjException(winProjTraceContext, PSErrorID.ActiveCacheProjectTypeMismatch.ToString(), PSErrorID.ActiveCacheProjectTypeMismatch);
				}
			}
			catch (WinProjDal.WinProjDalException ex)
			{
				if (winProjTraceContext.ShouldTraceMonitorable)
				{
					_context.Error.SendTraceTag(880435832u, winProjTraceContext.TraceCategory, ULSTraceLevel.Monitorable, winProjTraceContext.GetTraceMessage(ex.GetStringForULS()));
					ULS.FlushTrace();
				}
			}
			catch (WinProjException ex2)
			{
				if (winProjTraceContext.ShouldTraceMonitorable)
				{
					_context.Error.SendTraceTag(880435833u, winProjTraceContext.TraceCategory, ULSTraceLevel.Monitorable, winProjTraceContext.GetTraceMessage(ex2.GetStringForULS()));
					ULS.FlushTrace();
				}
			}
			catch (SqlException ex3)
			{
				_context.Error.AddGeneralErrorTag(927395u, winProjTraceContext.TraceCategory, winProjTraceContext.GetTraceMessage(ex3.GetStringForULS()), PSErrorID.ActiveCacheGeneralSQLException);
			}
			catch (Exception ex4)
			{
				if (winProjTraceContext.ShouldTraceMonitorable)
				{
					_context.Error.SendTraceTag(880435834u, winProjTraceContext.TraceCategory, ULSTraceLevel.Monitorable, winProjTraceContext.GetTraceMessage(ex4.GetStringForULS()));
					ULS.FlushTrace();
				}
				throw;
			}
			finally
			{
				if (winProjTraceContext.ShouldTraceVerbose)
				{
					_context.Error.SendTraceTag(1635086947u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage(string.Concat("Exit PostReadProject(", projGuid, ", ", projType, ", ", datastore, ", ", sessionGuid, ", ", sessionDescr, ")")));
				}
				DateTime utcNow2 = DateTime.UtcNow;
				TimeSpan timeSpan = utcNow2 - utcNow;
				WinProjPerfmon.GetInstance().ProjectOpenCompleted((long)timeSpan.TotalMilliseconds);
				if (winProjTraceContext.ShouldTracePerf && timeSpan > WinProjConsts.PerfLogTimeSpan)
				{
					_context.Error.SendTraceTag(880436016u, winProjTraceContext.TraceCategory, winProjTraceContext.PerfTraceLevel, winProjTraceContext.GetTraceMessage("ActiveCache PERF: \t PostReadProject: \t " + (utcNow2 - utcNow).TotalMilliseconds.ToString("F4")));
				}
				_context.Error.SendTraceTag(1713434u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, "Leave PostReadProject");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public byte[][] ReadProjectCoreData(Guid projGuid, int projType, int datastore, string oldVersionStampStr, short dataFormatVersion, ushort[] containerIds, int lcid, Guid sessionGuid, string sessionDescr, bool isDataCompressed, string winprojBuildNumber, bool forceSendAll)
	{
		MemoryStream data = ReadProjectCoreDataInternal(projGuid, projType, datastore, oldVersionStampStr, dataFormatVersion, containerIds, lcid, sessionGuid, sessionDescr, isDataCompressed, winprojBuildNumber, forceSendAll);
		return ChunkData(data);
	}

	public byte[] ReadProjectCoreData2(Guid projGuid, int projType, int datastore, string oldVersionStampStr, short dataFormatVersion, ushort[] containerIds, int lcid, Guid sessionGuid, string sessionDescr, bool isDataCompressed, string winprojBuildNumber, bool forceSendAll)
	{
		MemoryStream memoryStream = ReadProjectCoreDataInternal(projGuid, projType, datastore, oldVersionStampStr, dataFormatVersion, containerIds, lcid, sessionGuid, sessionDescr, isDataCompressed, winprojBuildNumber, forceSendAll);
		return memoryStream.ToArray();
	}

	internal MemoryStream ReadProjectCoreDataInternal(Guid projGuid, int projType, int datastore, string oldVersionStampStr, short dataFormatVersion, ushort[] containerIds, int lcid, Guid sessionGuid, string sessionDescr, bool isDataCompressed, string winprojBuildNumber, bool forceSendAll, bool isCallingFromPCS = false, PCSLoadData pcsLoadData = null)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("WinProj - ReadProjectCoreData2");
		try
		{
			DateTime utcNow = DateTime.UtcNow;
			WinProjTraceContext winProjTraceContext = new WinProjTraceContext(_context, ULSCat.msoulscat_PS_ActiveCacheLoad, sessionGuid, sessionDescr, Guid.Empty, projGuid);
			if (winProjTraceContext.ShouldTraceMedium)
			{
				_context.Error.SendTraceTag(1635086948u, winProjTraceContext.TraceCategory, ULSTraceLevel.Medium, winProjTraceContext.GetTraceMessage(string.Concat("Enter ReadProjectCoreData(", projGuid, ", ", projType, ", ", datastore, ", ", dataFormatVersion, ", ", lcid, ", ", sessionGuid, ", ", sessionDescr, ", ", isDataCompressed, ")")));
			}
			if (!Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.IsSupportedDataFormatVersion(_context, dataFormatVersion))
			{
				_context.Error.AddGeneralErrorTag(862939190u, winProjTraceContext.TraceCategory, PSErrorID.ActiveCacheUnsupportedDataFormatVersion.ToString(), PSErrorID.ActiveCacheUnsupportedDataFormatVersion, dataFormatVersion);
				return null;
			}
			if (!isCallingFromPCS && !Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.IsSupportedWinprojBuild(winProjTraceContext, winprojBuildNumber))
			{
				_context.Error.AddGeneralErrorTag(862939191u, winProjTraceContext.TraceCategory, PSErrorID.ActiveCacheUnsupportedProjectProfessionalVersion.ToString(), PSErrorID.ActiveCacheUnsupportedProjectProfessionalVersion, winprojBuildNumber);
				return null;
			}
			_context.Error.SendTraceTag(1713435u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, "Enter ReadProjectCoreData:: project = " + projGuid);
			try
			{
				if (containerIds == null || 0 >= containerIds.Length)
				{
					return null;
				}
				Microsoft.Office.Project.Server.Library.Project.ProjectType projectType = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectType(projType);
				if (Microsoft.Office.Project.Server.Library.Project.ProjectType.Global != projectType && projectType != Microsoft.Office.Project.Server.Library.Project.ProjectType.MinRequestValue && Microsoft.Office.Project.Server.Library.Project.ProjectType.Template != projectType)
				{
					throw new WinProjException(winProjTraceContext, PSErrorID.ProjectTypeInvalid.ToString(), PSErrorID.ProjectTypeInvalid);
				}
				bool flag = Microsoft.Office.Project.Server.Library.Project.ProjectType.Global == projectType;
				bool flag2 = Microsoft.Office.Project.Server.Library.Project.ProjectType.Template == projectType;
				if (!isCallingFromPCS)
				{
					if (flag2)
					{
						GetSecurityWorker(winProjTraceContext).OpenProjectTemplate();
					}
					else if (flag)
					{
						GetSecurityWorker(winProjTraceContext).OpenEGlobalProject();
					}
					else
					{
						GetSecurityWorker(winProjTraceContext).OpenProject(projGuid);
					}
				}
				WinProjDal winProjDal = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetWinProjDal(winProjTraceContext, (DataStoreEnum)datastore);
				ProjectDal projectDal = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectDal(winProjTraceContext, (DataStoreEnum)datastore);
				ProjectDataSet.ProjectDataTable projectTable = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectTable(flag, projGuid, (DataStoreEnum)datastore, projectType, winProjTraceContext, pcsLoadData);
				if (0 >= projectTable.Rows.Count)
				{
					throw new WinProjException(winProjTraceContext, PSErrorID.ProjectDoesNotExist.ToString(), PSErrorID.ProjectDoesNotExist, projGuid);
				}
				projGuid = projectTable[0].PROJ_UID;
				ProjectDataSet.ProjectRow projectRow = projectTable[0];
				bool pROJ_IS_TASK_LIST = projectRow.PROJ_IS_TASK_LIST;
				if (!Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.AreProjectTypesCompatible(projectType, (Microsoft.Office.Project.Server.Library.Project.ProjectType)projectRow.PROJ_TYPE))
				{
					winProjTraceContext.Error.AddGeneralErrorTag(1635086950u, winProjTraceContext.TraceCategory, PSErrorID.ActiveCacheProjectTypeMismatch.ToString(), PSErrorID.ActiveCacheProjectTypeMismatch);
					throw new WinProjException(winProjTraceContext, PSErrorID.ActiveCacheProjectTypeMismatch.ToString(), PSErrorID.ActiveCacheProjectTypeMismatch);
				}
				WinProjVersionStampDataSet winProjVersionStampDataSet = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.ToVersionStamp(winProjTraceContext, oldVersionStampStr);
				if (winProjTraceContext.ShouldTraceVerbose)
				{
					_context.Error.SendTraceTag(1635086951u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage(string.Concat("ReadProjectCoreData ", projGuid, ", old version stamp = ", winProjVersionStampDataSet.GetXml(), ")")));
				}
				bool flag3 = !projectRow.IsNull("PROJ_EXT_EDITED") && (bool)projectRow["PROJ_EXT_EDITED"];
				bool flag4 = false;
				if (!flag && winProjVersionStampDataSet != null && winProjVersionStampDataSet.ProjVS != null && winProjVersionStampDataSet.ProjVS.Rows != null && winProjVersionStampDataSet.ProjVS.Rows.Count > 0 && winProjVersionStampDataSet.ProjVS.Rows[0] != null)
				{
					WinProjVersionStampDataSet.ProjVSRow projVSRow = (WinProjVersionStampDataSet.ProjVSRow)winProjVersionStampDataSet.ProjVS.Rows[0];
					int revRank = -1;
					int revSeed = -2;
					if (projectTable.Columns.Contains("PROJ_CURRENT_REV_RANK") && projectTable.Columns.Contains("PROJ_CURRENT_REV_COUNTER"))
					{
						revRank = (int)projectRow["PROJ_CURRENT_REV_RANK"];
						revSeed = (int)projectRow["PROJ_CURRENT_REV_COUNTER"];
					}
					else
					{
						projectDal.GetLatestRevisionCounter(projGuid, out revSeed, out revRank);
					}
					flag4 = projVSRow.Rank == revRank && projVSRow.Rev == revSeed;
				}
				bool flag5 = false;
				flag5 = !forceSendAll && (flag || !flag3 || flag4) && Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.CanGetDelta(winProjTraceContext, projGuid, winProjDal, projectDal, winProjVersionStampDataSet, flag);
				if (!flag5)
				{
					if (winProjTraceContext.ShouldTraceMedium)
					{
						_context.Error.SendTraceTag(1635086952u, winProjTraceContext.TraceCategory, ULSTraceLevel.Medium, winProjTraceContext.GetTraceMessage(string.Concat("Doing full load of project ", projGuid, ", type ", projectType)));
					}
				}
				else if (winProjTraceContext.ShouldTraceVerbose)
				{
					_context.Error.SendTraceTag(1635086953u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage("Send Delta = " + flag5));
				}
				WinProjPerfmon.GetInstance().ProjectOpened(!flag5);
				int modRevCounter = -2;
				if (flag5)
				{
					WinProjVersionStampDataSet.ProjVSRow projVSRow2 = (WinProjVersionStampDataSet.ProjVSRow)winProjVersionStampDataSet.ProjVS.Rows[0];
					modRevCounter = projVSRow2.Rev;
				}
				P12Serializer p12Serializer = new P12Serializer(winProjTraceContext, _context);
				MemoryStream memoryStream = new MemoryStream();
				Stream stream = memoryStream;
				if (isDataCompressed)
				{
					stream = new DeflateStream(memoryStream, CompressionMode.Compress, leaveOpen: true);
				}
				BinaryWriter binaryWriter = new BinaryWriter(stream, Encoding.Unicode);
				P12StreamHeader streamHeader = p12Serializer.GetStreamHeader(flag5, flag3, dataFormatVersion);
				p12Serializer.WriteStreamHeader(streamHeader, binaryWriter);
				List<string> list = new List<string>(2 * containerIds.Length);
				List<ContainerProcessingInfo> list2 = new List<ContainerProcessingInfo>(2 * containerIds.Length);
				Dictionary<ContainerID, object> dictionary = new Dictionary<ContainerID, object>(containerIds.Length);
				for (int i = 0; i < containerIds.Length; i++)
				{
					dictionary.Add((ContainerID)containerIds[i], null);
				}
				Dictionary<ContainerID, int> dictionary2 = new Dictionary<ContainerID, int>();
				if (!flag)
				{
					int taskMaxUniqueId;
					int resourceMaxUniqueId;
					if (pcsLoadData != null)
					{
						taskMaxUniqueId = pcsLoadData.taskMaxUID;
						resourceMaxUniqueId = pcsLoadData.resourceMaxUID;
					}
					else
					{
						winProjDal.GetProjectTaskAndResMaxUniqueId(projGuid, out taskMaxUniqueId, out resourceMaxUniqueId);
					}
					dictionary2.Add(ContainerID.Task, taskMaxUniqueId);
					dictionary2.Add(ContainerID.Resource, resourceMaxUniqueId);
				}
				using (IProjectServerDataReader dataReader = ReadProjectCoreDataFromDal(winProjDal, projGuid, modRevCounter, dictionary, flag5, flag, list, list2))
				{
					p12Serializer.SerializeProjectData("Core", projGuid, dataReader, list, list2, flag5, isCoreData: true, null, null, GetSecurityWorker(winProjTraceContext), binaryWriter, Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetWinProjProjectData(winprojBuildNumber), flag ? null : dictionary2, pROJ_IS_TASK_LIST);
				}
				if (flag)
				{
					if (dictionary.ContainsKey(ContainerID.Calendar))
					{
						Guid[] calUids = new Guid[0];
						int[] calRevCounters = new int[0];
						if (flag5)
						{
							GetBaseCalendarGuidsAndRevCounters(winProjVersionStampDataSet.CalVS, out calUids, out calRevCounters);
						}
						list.Clear();
						list2.Clear();
						using IProjectServerDataReader dataReader2 = ReadEnterpriseBaseCalendars(winProjDal, calUids, calRevCounters, flag5, list, list2);
						p12Serializer.SerializeProjectData(ContainerID.Calendar.ToString(), projGuid, dataReader2, list, list2, flag5, isCoreData: true, null, null, GetSecurityWorker(winProjTraceContext), binaryWriter, Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetWinProjProjectData(winprojBuildNumber), null, pROJ_IS_TASK_LIST);
					}
					if (dictionary.ContainsKey(ContainerID.LookupTable) || dictionary.ContainsKey(ContainerID.LookupTableMask))
					{
						Guid[] ltUids = new Guid[0];
						int[] ltRevCounters = new int[0];
						int[] ltLcids = new int[0];
						list.Clear();
						list2.Clear();
						using IProjectServerDataReader dataReader3 = ReadEnterpriseLookupTables(winProjDal, ltUids, ltRevCounters, ltLcids, lcid, getLookupTableValues: false, dictionary.ContainsKey(ContainerID.LookupTableMask), dictionary.ContainsKey(ContainerID.LookupTable), getDeletions: false, list, list2);
						p12Serializer.SerializeProjectData(ContainerID.LookupTable.ToString(), projGuid, dataReader3, list, list2, sendDelta: false, isCoreData: true, null, null, GetSecurityWorker(winProjTraceContext), binaryWriter, Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetWinProjProjectData(winprojBuildNumber), null, pROJ_IS_TASK_LIST);
					}
					if (dictionary.ContainsKey(ContainerID.LookupTableStructure))
					{
						Guid[] ltUids2 = new Guid[0];
						int[] ltRevCounters2 = new int[0];
						int[] ltLcids2 = new int[0];
						if (flag5)
						{
							GetLookupTableGuidsAndRevCounters(winProjVersionStampDataSet.LTVS, out ltUids2, out ltRevCounters2, out ltLcids2);
						}
						list.Clear();
						list2.Clear();
						using IProjectServerDataReader dataReader4 = ReadEnterpriseLookupTables(winProjDal, ltUids2, ltRevCounters2, ltLcids2, lcid, getLookupTableValues: true, getLookupTableMasks: false, getLookupTables: false, flag5, list, list2);
						p12Serializer.SerializeProjectData(ContainerID.LookupTableStructure.ToString(), projGuid, dataReader4, list, list2, flag5, isCoreData: true, null, null, GetSecurityWorker(winProjTraceContext), binaryWriter, Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetWinProjProjectData(winprojBuildNumber), null, pROJ_IS_TASK_LIST);
					}
					if (dictionary.ContainsKey(ContainerID.CustomField))
					{
						modRevCounter = -2;
						list.Clear();
						list2.Clear();
						using IProjectServerDataReader dataReader5 = ReadEnterpriseCustomFields(winProjDal, null, list, list2);
						p12Serializer.SerializeProjectData(ContainerID.CustomField.ToString(), projGuid, dataReader5, list, list2, sendDelta: false, isCoreData: true, null, null, GetSecurityWorker(winProjTraceContext), binaryWriter, Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetWinProjProjectData(winprojBuildNumber), null, pROJ_IS_TASK_LIST);
					}
				}
				binaryWriter.Flush();
				if (isDataCompressed)
				{
					stream.Flush();
					stream.Close();
				}
				if (winProjTraceContext.ShouldTraceVerbose && memoryStream != null)
				{
					_context.Error.SendTraceTag(1635086954u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage(string.Concat("ReadProjectCoreData ", projGuid, ", data size = ", memoryStream.Length)));
				}
				return memoryStream;
			}
			catch (WinProjDal.WinProjDalException ex)
			{
				if (winProjTraceContext.ShouldTraceMonitorable)
				{
					_context.Error.SendTraceTag(880436017u, winProjTraceContext.TraceCategory, ULSTraceLevel.Monitorable, winProjTraceContext.GetTraceMessage(ex.GetStringForULS()));
					ULS.FlushTrace();
				}
			}
			catch (WinProjException ex2)
			{
				if (winProjTraceContext.ShouldTraceMonitorable)
				{
					_context.Error.SendTraceTag(880436018u, winProjTraceContext.TraceCategory, ULSTraceLevel.Monitorable, winProjTraceContext.GetTraceMessage(ex2.GetStringForULS()));
					ULS.FlushTrace();
				}
			}
			catch (SqlException ex3)
			{
				_context.Error.AddGeneralErrorTag(927424u, winProjTraceContext.TraceCategory, winProjTraceContext.GetTraceMessage(ex3.GetStringForULS()), PSErrorID.ActiveCacheGeneralSQLException);
			}
			catch (Exception ex4)
			{
				if (winProjTraceContext.ShouldTraceMonitorable)
				{
					_context.Error.SendTraceTag(880436019u, winProjTraceContext.TraceCategory, ULSTraceLevel.Monitorable, winProjTraceContext.GetTraceMessage(ex4.GetStringForULS()));
					ULS.FlushTrace();
				}
				throw;
			}
			finally
			{
				if (winProjTraceContext.ShouldTraceVerbose)
				{
					_context.Error.SendTraceTag(1635086955u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage(string.Concat("Exit ReadProjectCoreData(", projGuid, ", ", projType, ", ", datastore, ", ", dataFormatVersion, ", ", lcid, ", ", sessionGuid, ", ", sessionDescr, ", ", isDataCompressed, ")")));
				}
				DateTime utcNow2 = DateTime.UtcNow;
				TimeSpan timeSpan = utcNow2 - utcNow;
				WinProjPerfmon.GetInstance().AddProjectOpenTime((long)timeSpan.TotalMilliseconds);
				if (winProjTraceContext.ShouldTracePerf && timeSpan > WinProjConsts.PerfLogTimeSpan)
				{
					_context.Error.SendTraceTag(880436020u, winProjTraceContext.TraceCategory, winProjTraceContext.PerfTraceLevel, winProjTraceContext.GetTraceMessage("ActiveCache PERF: \t ReadProjectCoreData: \t " + (utcNow2 - utcNow).TotalMilliseconds.ToString("F4")));
				}
				_context.Error.SendTraceTag(1713436u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, "Leave ReadProjectCoreData");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return null;
	}

	internal byte[][] ChunkData(MemoryStream data)
	{
		long num = data.Length / 4194304 + 1;
		byte[][] array = new byte[num][];
		for (long num2 = 0L; num2 < num; num2++)
		{
			long num3 = 4194304L;
			if (num2 == num - 1)
			{
				num3 = data.Length % 4194304;
			}
			array[num2] = new byte[num3];
			int num4 = (int)(num2 * 4194304);
			data.Seek(num4, SeekOrigin.Begin);
			data.Read(array[num2], 0, (int)num3);
		}
		return array;
	}

	public byte[][] ReadProjectNonCoreData(Guid projGuid, int projType, int datastore, string oldVersionStampStr, short dataFormatVersion, ushort[] containerIds, int lcid, Guid sessionGuid, string sessionDescr, bool isDataCompressed, string winprojBuildNumber, bool forceSendAll)
	{
		MemoryStream data = ReadProjectNonCoreDataInternal(projGuid, projType, datastore, oldVersionStampStr, dataFormatVersion, containerIds, lcid, sessionGuid, sessionDescr, isDataCompressed, winprojBuildNumber, forceSendAll);
		return ChunkData(data);
	}

	public byte[] ReadProjectNonCoreData2(Guid projGuid, int projType, int datastore, string oldVersionStampStr, short dataFormatVersion, ushort[] containerIds, int lcid, Guid sessionGuid, string sessionDescr, bool isDataCompressed, string winprojBuildNumber, bool forceSendAll)
	{
		MemoryStream memoryStream = ReadProjectNonCoreDataInternal(projGuid, projType, datastore, oldVersionStampStr, dataFormatVersion, containerIds, lcid, sessionGuid, sessionDescr, isDataCompressed, winprojBuildNumber, forceSendAll);
		return memoryStream.ToArray();
	}

	internal MemoryStream ReadProjectNonCoreDataInternal(Guid projGuid, int projType, int datastore, string oldVersionStampStr, short dataFormatVersion, ushort[] containerIds, int lcid, Guid sessionGuid, string sessionDescr, bool isDataCompressed, string winprojBuildNumber, bool forceSendAll, bool isCallingFromPCS = false, PCSLoadData pcsLoadData = null)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("WinProj - ReadProjectNonCoreData2");
		try
		{
			DateTime utcNow = DateTime.UtcNow;
			WinProjTraceContext winProjTraceContext = new WinProjTraceContext(_context, ULSCat.msoulscat_PS_ActiveCacheLoad, sessionGuid, sessionDescr, Guid.Empty, projGuid);
			if (winProjTraceContext.ShouldTraceMedium)
			{
				_context.Error.SendTraceTag(1635086956u, winProjTraceContext.TraceCategory, ULSTraceLevel.Medium, winProjTraceContext.GetTraceMessage(string.Concat("Enter ReadProjectNonCoreData(", projGuid, ", ", projType, ", ", datastore, ", ", dataFormatVersion, ", ", lcid, ", ", sessionGuid, ", ", sessionDescr, ", ", isDataCompressed, ")")));
			}
			if (!Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.IsSupportedDataFormatVersion(_context, dataFormatVersion))
			{
				_context.Error.AddGeneralErrorTag(862939193u, winProjTraceContext.TraceCategory, PSErrorID.ActiveCacheUnsupportedDataFormatVersion.ToString(), PSErrorID.ActiveCacheUnsupportedDataFormatVersion, dataFormatVersion);
				return null;
			}
			if (!isCallingFromPCS && !Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.IsSupportedWinprojBuild(winProjTraceContext, winprojBuildNumber))
			{
				_context.Error.AddGeneralErrorTag(862939233u, winProjTraceContext.TraceCategory, PSErrorID.ActiveCacheUnsupportedProjectProfessionalVersion.ToString(), PSErrorID.ActiveCacheUnsupportedProjectProfessionalVersion, winprojBuildNumber);
				return null;
			}
			_context.Error.SendTraceTag(1713437u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, "Enter ReadProjectNonCoreData:: project = " + projGuid);
			try
			{
				if (containerIds == null || 0 >= containerIds.Length)
				{
					return null;
				}
				Microsoft.Office.Project.Server.Library.Project.ProjectType projectType = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectType(projType);
				if (Microsoft.Office.Project.Server.Library.Project.ProjectType.Global != projectType && projectType != Microsoft.Office.Project.Server.Library.Project.ProjectType.MinRequestValue && Microsoft.Office.Project.Server.Library.Project.ProjectType.Template != projectType)
				{
					throw new WinProjException(winProjTraceContext, PSErrorID.ProjectTypeInvalid.ToString(), PSErrorID.ProjectTypeInvalid);
				}
				bool flag = Microsoft.Office.Project.Server.Library.Project.ProjectType.Global == projectType;
				bool flag2 = Microsoft.Office.Project.Server.Library.Project.ProjectType.Template == projectType;
				if (!isCallingFromPCS)
				{
					if (flag2)
					{
						GetSecurityWorker(winProjTraceContext).OpenProjectTemplate();
					}
					else if (flag)
					{
						GetSecurityWorker(winProjTraceContext).OpenEGlobalProject();
					}
					else
					{
						GetSecurityWorker(winProjTraceContext).OpenProject(projGuid);
					}
				}
				WinProjDal winProjDal = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetWinProjDal(winProjTraceContext, (DataStoreEnum)datastore);
				ProjectDal projectDal = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectDal(winProjTraceContext, (DataStoreEnum)datastore);
				ProjectDataSet.ProjectDataTable projectTable = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectTable(flag, projGuid, (DataStoreEnum)datastore, projectType, winProjTraceContext, pcsLoadData);
				if (0 >= projectTable.Rows.Count)
				{
					throw new WinProjException(winProjTraceContext, PSErrorID.ProjectDoesNotExist.ToString(), PSErrorID.ProjectDoesNotExist, projGuid);
				}
				projGuid = projectTable[0].PROJ_UID;
				ProjectDataSet.ProjectRow projectRow = projectTable[0];
				bool pROJ_IS_TASK_LIST = projectRow.PROJ_IS_TASK_LIST;
				if (!Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.AreProjectTypesCompatible(projectType, (Microsoft.Office.Project.Server.Library.Project.ProjectType)projectRow.PROJ_TYPE))
				{
					winProjTraceContext.Error.AddGeneralErrorTag(1635086958u, winProjTraceContext.TraceCategory, PSErrorID.ActiveCacheProjectTypeMismatch.ToString(), PSErrorID.ActiveCacheProjectTypeMismatch);
					throw new WinProjException(winProjTraceContext, PSErrorID.ActiveCacheProjectTypeMismatch.ToString(), PSErrorID.ActiveCacheProjectTypeMismatch);
				}
				WinProjVersionStampDataSet winProjVersionStampDataSet = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.ToVersionStamp(winProjTraceContext, oldVersionStampStr);
				if (winProjTraceContext.ShouldTraceVerbose)
				{
					_context.Error.SendTraceTag(1635086959u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage(string.Concat("ReadProjectNonCoreData ", projGuid, ", old version stamp = ", winProjVersionStampDataSet.GetXml(), ")")));
				}
				bool flag3 = !projectRow.IsNull("PROJ_EXT_EDITED") && (bool)projectRow["PROJ_EXT_EDITED"];
				bool flag4 = false;
				if (!flag && winProjVersionStampDataSet != null && winProjVersionStampDataSet.ProjVS != null && winProjVersionStampDataSet.ProjVS.Rows != null && winProjVersionStampDataSet.ProjVS.Rows.Count > 0 && winProjVersionStampDataSet.ProjVS.Rows[0] != null)
				{
					WinProjVersionStampDataSet.ProjVSRow projVSRow = (WinProjVersionStampDataSet.ProjVSRow)winProjVersionStampDataSet.ProjVS.Rows[0];
					int revRank = -1;
					int revSeed = -2;
					if (projectTable.Columns.Contains("PROJ_CURRENT_REV_RANK") && projectTable.Columns.Contains("PROJ_CURRENT_REV_COUNTER"))
					{
						revRank = (int)projectRow["PROJ_CURRENT_REV_RANK"];
						revSeed = (int)projectRow["PROJ_CURRENT_REV_COUNTER"];
					}
					else
					{
						projectDal.GetLatestRevisionCounter(projGuid, out revSeed, out revRank);
					}
					flag4 = projVSRow.Rank == revRank && projVSRow.Rev == revSeed;
				}
				bool flag5 = false;
				flag5 = !forceSendAll && (flag || !flag3 || flag4) && Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.CanGetDelta(winProjTraceContext, projGuid, winProjDal, projectDal, winProjVersionStampDataSet, flag);
				if (!flag5)
				{
					if (winProjTraceContext.ShouldTraceMedium)
					{
						_context.Error.SendTraceTag(1635086960u, winProjTraceContext.TraceCategory, ULSTraceLevel.Medium, winProjTraceContext.GetTraceMessage(string.Concat("Doing full load of project ", projGuid, ", type ", projectType)));
					}
				}
				else if (winProjTraceContext.ShouldTraceVerbose)
				{
					_context.Error.SendTraceTag(1635086961u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage("Send Delta = " + flag5));
				}
				int modRevCounter = -2;
				if (flag5)
				{
					WinProjVersionStampDataSet.ProjVSRow projVSRow2 = (WinProjVersionStampDataSet.ProjVSRow)winProjVersionStampDataSet.ProjVS.Rows[0];
					modRevCounter = projVSRow2.Rev;
				}
				P12Serializer p12Serializer = new P12Serializer(winProjTraceContext, _context);
				MemoryStream memoryStream = new MemoryStream();
				Stream stream = memoryStream;
				if (isDataCompressed)
				{
					stream = new DeflateStream(memoryStream, CompressionMode.Compress, leaveOpen: true);
				}
				BinaryWriter binaryWriter = new BinaryWriter(stream, Encoding.Unicode);
				P12StreamHeader streamHeader = p12Serializer.GetStreamHeader(flag5, flag3, dataFormatVersion);
				p12Serializer.WriteStreamHeader(streamHeader, binaryWriter);
				List<string> list = new List<string>(2 * containerIds.Length);
				List<ContainerProcessingInfo> list2 = new List<ContainerProcessingInfo>(2 * containerIds.Length);
				Dictionary<ContainerID, object> dictionary = new Dictionary<ContainerID, object>(containerIds.Length);
				for (int i = 0; i < containerIds.Length; i++)
				{
					dictionary.Add((ContainerID)containerIds[i], null);
				}
				if (!flag)
				{
					Dictionary<int, CustomFieldMetadata> customFieldMetadata = GetCustomFieldMetadata(winProjTraceContext, winProjDal, projGuid);
					using (IProjectServerDataReader dataReader = ReadProjectNonCoreData(winProjDal, projGuid, modRevCounter, dictionary, getCustomFieldValues: true, getBaselines: true, flag5, list, list2, bcmMode: false))
					{
						p12Serializer.SerializeProjectData("NonEGlobalNonCore", projGuid, dataReader, list, list2, flag5, isCoreData: false, customFieldMetadata, null, GetSecurityWorker(winProjTraceContext), binaryWriter, Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetWinProjProjectData(winprojBuildNumber), null, pROJ_IS_TASK_LIST);
					}
					if (dictionary.ContainsKey(ContainerID.LookupTableStructure))
					{
						list.Clear();
						list2.Clear();
						dictionary.Clear();
						dictionary.Add(ContainerID.LookupTableStructure, null);
						using IProjectServerDataReader dataReader2 = ReadProjectCoreDataFromDal(winProjDal, projGuid, modRevCounter, dictionary, flag5, flag, list, list2);
						p12Serializer.SerializeProjectData("NonEGlobal" + ContainerID.LookupTableStructure, projGuid, dataReader2, list, list2, flag5, isCoreData: true, null, null, GetSecurityWorker(winProjTraceContext), binaryWriter, Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetWinProjProjectData(winprojBuildNumber), null, pROJ_IS_TASK_LIST);
					}
				}
				else if (dictionary.ContainsKey(ContainerID.LookupTableStructure))
				{
					Guid[] ltUids = new Guid[0];
					int[] ltRevCounters = new int[0];
					int[] ltLcids = new int[0];
					if (flag5)
					{
						GetLookupTableGuidsAndRevCounters(winProjVersionStampDataSet.LTVS, out ltUids, out ltRevCounters, out ltLcids);
					}
					list.Clear();
					list2.Clear();
					list.Clear();
					list2.Clear();
					using IProjectServerDataReader dataReader3 = ReadEnterpriseLookupTables(winProjDal, ltUids, ltRevCounters, ltLcids, lcid, getLookupTableValues: true, getLookupTableMasks: false, getLookupTables: false, flag5, list, list2);
					p12Serializer.SerializeProjectData(ContainerID.LookupTableStructure.ToString(), projGuid, dataReader3, list, list2, flag5, isCoreData: true, null, null, GetSecurityWorker(winProjTraceContext), binaryWriter, Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetWinProjProjectData(winprojBuildNumber), null, pROJ_IS_TASK_LIST);
				}
				binaryWriter.Flush();
				if (isDataCompressed)
				{
					stream.Flush();
					stream.Close();
				}
				memoryStream.Flush();
				if (winProjTraceContext.ShouldTraceVerbose && memoryStream != null)
				{
					_context.Error.SendTraceTag(1635086962u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage(string.Concat("ReadProjectNonCoreData ", projGuid, ", data size = ", memoryStream.Length)));
				}
				return memoryStream;
			}
			catch (WinProjDal.WinProjDalException ex)
			{
				if (winProjTraceContext.ShouldTraceMonitorable)
				{
					_context.Error.SendTraceTag(880436021u, winProjTraceContext.TraceCategory, ULSTraceLevel.Monitorable, winProjTraceContext.GetTraceMessage(ex.GetStringForULS()));
					ULS.FlushTrace();
				}
			}
			catch (WinProjException ex2)
			{
				if (winProjTraceContext.ShouldTraceMonitorable)
				{
					_context.Error.SendTraceTag(880436022u, winProjTraceContext.TraceCategory, ULSTraceLevel.Monitorable, winProjTraceContext.GetTraceMessage(ex2.GetStringForULS()));
					ULS.FlushTrace();
				}
			}
			catch (SqlException ex3)
			{
				_context.Error.AddGeneralErrorTag(927425u, winProjTraceContext.TraceCategory, winProjTraceContext.GetTraceMessage(ex3.GetStringForULS()), PSErrorID.ActiveCacheGeneralSQLException);
			}
			catch (Exception ex4)
			{
				if (winProjTraceContext.ShouldTraceMonitorable)
				{
					_context.Error.SendTraceTag(880436023u, winProjTraceContext.TraceCategory, ULSTraceLevel.Monitorable, winProjTraceContext.GetTraceMessage(ex4.GetStringForULS()));
					ULS.FlushTrace();
				}
				throw;
			}
			finally
			{
				if (winProjTraceContext.ShouldTraceVerbose)
				{
					_context.Error.SendTraceTag(1635086963u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage(string.Concat("Exit ReadProjectNonCoreData(", projGuid, ", ", projType, ", ", datastore, ", ", dataFormatVersion, ", ", lcid, ", ", sessionGuid, ", ", sessionDescr, ", ", isDataCompressed, ")")));
				}
				DateTime utcNow2 = DateTime.UtcNow;
				TimeSpan timeSpan = utcNow2 - utcNow;
				WinProjPerfmon.GetInstance().AddProjectOpenTime((long)timeSpan.TotalMilliseconds);
				if (winProjTraceContext.ShouldTracePerf && timeSpan > WinProjConsts.PerfLogTimeSpan)
				{
					_context.Error.SendTraceTag(880436024u, winProjTraceContext.TraceCategory, winProjTraceContext.PerfTraceLevel, winProjTraceContext.GetTraceMessage("ActiveCache PERF: \t ReadProjectNonCoreData: \t " + (utcNow2 - utcNow).TotalMilliseconds.ToString("F4")));
				}
				_context.Error.SendTraceTag(1713438u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, "Leave ReadProjectNonCoreData");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return null;
	}

	public void CheckInProject(Guid projGuid, Guid sessionGuid, string sessionDescr, Guid jobGuid, int projType)
	{
		WinProjTraceContext winProjTraceContext = new WinProjTraceContext(_context, ULSCat.msoulscat_PS_ActiveCache, sessionGuid, sessionDescr, Guid.Empty, projGuid);
		if (Guid.Empty == projGuid)
		{
			throw new WinProjException(winProjTraceContext, PSErrorID.ProjectNotFound.ToString(), PSErrorID.ProjectNotFound);
		}
		if (winProjTraceContext.ShouldTraceVerbose)
		{
			_context.Error.SendTraceTag(1635086964u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage(string.Concat("Enter CheckInProject(", projGuid, ", ", sessionGuid, ", ", sessionDescr, ", ", jobGuid, ", ", projType, ")")));
		}
		if (_context.IsReadOnly)
		{
			_context.Error.AddGeneralErrorTag(628035u, winProjTraceContext.TraceCategory, PSErrorID.GeneralDalDatabaseIsReadOnly.ToString(), PSErrorID.GeneralDalDatabaseIsReadOnly);
			_context.Error.SendTraceTag(927426u, winProjTraceContext.TraceCategory, ULSTraceLevel.High, winProjTraceContext.GetTraceMessage("Can't Check-in project since server is in RO mode"));
			ULS.FlushTrace();
			return;
		}
		try
		{
			Microsoft.Office.Project.Server.Library.Project.ProjectType projectType = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectType(projType);
			if (Microsoft.Office.Project.Server.Library.Project.ProjectType.Global != projectType && projectType != Microsoft.Office.Project.Server.Library.Project.ProjectType.MinRequestValue && Microsoft.Office.Project.Server.Library.Project.ProjectType.Template != projectType)
			{
				throw new WinProjException(winProjTraceContext, PSErrorID.ProjectTypeInvalid.ToString(), PSErrorID.ProjectTypeInvalid);
			}
			bool flag = Microsoft.Office.Project.Server.Library.Project.ProjectType.Global == projectType;
			DataStoreEnum store = (flag ? DataStoreEnum.PublishedStore : DataStoreEnum.WorkingStore);
			projGuid = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectGuid(winProjTraceContext, projGuid, projectType);
			ProjectMain.VerifyProjectCheckedOut(_context, _context.ResId, projGuid, sessionGuid, store, ignoreUser: false, ignoreSession: false);
			if (_context.Error.HasErrors)
			{
				PSErrorID lastError = _context.Error.LastError;
				throw new WinProjException(winProjTraceContext, lastError.ToString(), lastError);
			}
			if (flag)
			{
				GetSecurityWorker(winProjTraceContext).SaveEGlobalProject();
				ProjectMain.CheckinProject(_context, _context.ResId, projGuid, sessionGuid, force: false, DataStoreEnum.PublishedStore);
			}
			else
			{
				Project project = new Project(_context);
				project.QueueCheckInProject(jobGuid, projGuid, force: false, sessionGuid, sessionDescr);
			}
		}
		catch (Exception ex)
		{
			if (!HandleWinProjDatabaseWriteException(winProjTraceContext, ex))
			{
				throw;
			}
		}
		finally
		{
			if (winProjTraceContext.ShouldTraceVerbose)
			{
				_context.Error.SendTraceTag(1635086965u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage(string.Concat("Exit CheckInProject(", projGuid, ", ", sessionGuid, ", ", sessionDescr, ", ", jobGuid, ", ", projType, ")")));
			}
		}
	}

	public byte[] ReadEnterpriseResourceAndSRAData2(Guid projGuid, short dataFormatVersion, Guid sessionGuid, string sessionDescr, bool isDataCompressed, int flags, string winprojBuildNumber, ref ResourceRevCountersDataSet resCounters, out Guid[] projGuidsNoPermission, out Guid[] resGuidsRolledOver)
	{
		return ReadEnterpriseResourceAndSRADataInternal(projGuid, dataFormatVersion, sessionGuid, sessionDescr, isDataCompressed, flags, winprojBuildNumber, ref resCounters, out projGuidsNoPermission, out resGuidsRolledOver);
	}

	internal byte[] ReadEnterpriseResourceAndSRADataInternal(Guid projGuid, short dataFormatVersion, Guid sessionGuid, string sessionDescr, bool isDataCompressed, int flags, string winprojBuildNumber, ref ResourceRevCountersDataSet resCounters, out Guid[] projGuidsNoPermission, out Guid[] resGuidsRolledOver, bool isCallingFromPCS = false)
	{
		DateTime utcNow = DateTime.UtcNow;
		WinProjTraceContext winProjTraceContext = new WinProjTraceContext(_context, ULSCat.msoulscat_PS_ActiveCacheEntResLoad, sessionGuid, sessionDescr, Guid.Empty, projGuid);
		if (winProjTraceContext.ShouldTraceMedium)
		{
			_context.Error.SendTraceTag(1635086966u, winProjTraceContext.TraceCategory, ULSTraceLevel.Medium, winProjTraceContext.GetTraceMessage(string.Concat("Enter ReadEnterpriseResourceAndSRAData(", projGuid, ", ", sessionGuid, ", ", sessionDescr, ", ", isDataCompressed, ", ", flags.ToString("X"), ")")));
		}
		byte[] result = null;
		projGuidsNoPermission = null;
		resGuidsRolledOver = null;
		if (!Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.IsSupportedDataFormatVersion(_context, dataFormatVersion))
		{
			_context.Error.AddGeneralErrorTag(1635086967u, winProjTraceContext.TraceCategory, PSErrorID.ActiveCacheUnsupportedDataFormatVersion.ToString(), PSErrorID.ActiveCacheUnsupportedDataFormatVersion, dataFormatVersion);
			return null;
		}
		if (!isCallingFromPCS && !Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.IsSupportedWinprojBuild(winProjTraceContext, winprojBuildNumber))
		{
			_context.Error.AddGeneralErrorTag(862939235u, winProjTraceContext.TraceCategory, PSErrorID.ActiveCacheUnsupportedProjectProfessionalVersion.ToString(), PSErrorID.ActiveCacheUnsupportedProjectProfessionalVersion, winprojBuildNumber);
			return null;
		}
		bool flag = 0 != (flags & 1);
		bool flag2 = 0 != (flags & 2);
		bool flag3 = 0 != (flags & 4);
		bool flag4 = 0 != (flags & 8);
		if (flag4 && (flag2 || flag3))
		{
			throw new InvalidOperationException("Cannot load all project SRAs together with a server sra or a project sra");
		}
		_context.Error.SendTraceTag(1713439u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, "Enter ReadEnterpriseResourceAndSRAData:: project = " + projGuid);
		try
		{
			if (resCounters == null)
			{
				throw new WinProjException(winProjTraceContext, "Null input resource revision counters data set", PSErrorID.ActiveCacheInvalidDataFormat, "Null input resource revision counters data set");
			}
			ResourceRevCountersDataSet.ResourceRevCountersDataTable resourceRevCounters = resCounters.ResourceRevCounters;
			if (0 >= resourceRevCounters.Count)
			{
				throw new WinProjException(winProjTraceContext, "Empty input resource revision counters data set", PSErrorID.ActiveCacheInvalidDataFormat, "Empty input resource revision counters data set");
			}
			List<Guid> list = new List<Guid>(resourceRevCounters.Count);
			Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>();
			Dictionary<Guid, int> dictionary2 = new Dictionary<Guid, int>();
			Dictionary<Guid, int> dictionary3 = new Dictionary<Guid, int>();
			Dictionary<Guid, int> dictionary4 = new Dictionary<Guid, int>();
			Dictionary<Guid, int> dictionary5 = new Dictionary<Guid, int>();
			Dictionary<Guid, int> dictionary6 = new Dictionary<Guid, int>();
			Dictionary<Guid, object> dictionary7 = new Dictionary<Guid, object>();
			Dictionary<Guid, object> dictionary8 = new Dictionary<Guid, object>();
			for (int i = 0; i < resourceRevCounters.Count; i++)
			{
				ResourceRevCountersDataSet.ResourceRevCountersRow resourceRevCountersRow = resourceRevCounters[i];
				list.Add(resourceRevCountersRow.RES_UID);
				if (!resourceRevCountersRow.IsRES_RANKNull())
				{
					dictionary[list[i]] = resourceRevCountersRow.RES_RANK;
				}
				if (!resourceRevCountersRow.IsRES_REV_COUNTERNull())
				{
					dictionary2[list[i]] = resourceRevCountersRow.RES_REV_COUNTER;
				}
				if (!resourceRevCountersRow.IsRES_SRA_RANKNull())
				{
					dictionary3[list[i]] = resourceRevCountersRow.RES_SRA_RANK;
				}
				if (!resourceRevCountersRow.IsRES_SRA_REV_COUNTERNull())
				{
					dictionary4[list[i]] = resourceRevCountersRow.RES_SRA_REV_COUNTER;
				}
				if (!resourceRevCountersRow.IsPROJ_SRA_RANKNull())
				{
					dictionary5[list[i]] = resourceRevCountersRow.PROJ_SRA_RANK;
				}
				if (!resourceRevCountersRow.IsPROJ_SRA_REV_COUNTERNull())
				{
					dictionary6[list[i]] = resourceRevCountersRow.PROJ_SRA_REV_COUNTER;
				}
			}
			WinProjDal winProj = _context.Dal.Operational.WinProj;
			bool sendDelta = true;
			P12Serializer p12Serializer = new P12Serializer(winProjTraceContext, _context);
			MemoryStream memoryStream = new MemoryStream();
			Stream stream = memoryStream;
			if (isDataCompressed)
			{
				stream = new DeflateStream(memoryStream, CompressionMode.Compress, leaveOpen: true);
			}
			BinaryWriter binaryWriter = new BinaryWriter(stream, Encoding.Unicode);
			P12StreamHeader streamHeader = p12Serializer.GetStreamHeader(sendDelta, isExternallyEdited: false, dataFormatVersion);
			p12Serializer.WriteStreamHeader(streamHeader, binaryWriter);
			Dictionary<Guid, int> dictionary9 = new Dictionary<Guid, int>();
			Dictionary<Guid, int> dictionary10 = new Dictionary<Guid, int>();
			Dictionary<Guid, int> dictionary11 = new Dictionary<Guid, int>();
			Dictionary<Guid, int> dictionary12 = new Dictionary<Guid, int>();
			List<Guid> list2 = new List<Guid>();
			List<Guid> list3 = new List<Guid>();
			Guid[] array = null;
			if (isCallingFromPCS)
			{
				array = list.ToArray();
			}
			else
			{
				List<Guid> list4 = new List<Guid>();
				int num = list.Count;
				Guid[] array2 = new Guid[500];
				while (num > 0)
				{
					if (num >= 500)
					{
						list.CopyTo(list.Count - num, array2, 0, 500);
					}
					else
					{
						array2 = new Guid[num];
						list.CopyTo(list.Count - num, array2, 0, num);
					}
					list4.AddRange(GetSecurityWorker(winProjTraceContext).SecurityWorker.FilterUserObjectListPermission(PSSecurityCategoryPermission.ViewEnterpriseResourceData, PSSecurityObjectType.Resource, array2));
					num -= 500;
				}
				array = new Guid[list4.Count];
				list4.CopyTo(array);
				list4.Clear();
			}
			DataSet dataSet = winProj.ReadEnterpriseResourceTypes(list.ToSet());
			if (dataSet != null && dataSet.Tables != null && 0 < dataSet.Tables.Count && dataSet.Tables[0] != null && dataSet.Tables[0].Rows != null && 0 < dataSet.Tables[0].Rows.Count)
			{
				Dictionary<Guid, object> dictionary13 = new Dictionary<Guid, object>(array.Length);
				for (int j = 0; j < array.Length; j++)
				{
					dictionary13[array[j]] = null;
				}
				DataTable dataTable = dataSet.Tables[0];
				for (int k = 0; k < dataTable.Rows.Count; k++)
				{
					DataRow dataRow = dataTable.Rows[k];
					if (1 >= (short)dataRow["RES_TYPE"])
					{
						dictionary13.Remove((Guid)dataRow["RES_UID"]);
					}
				}
				array = new Guid[dictionary13.Count];
				dictionary13.Keys.CopyTo(array, 0);
			}
			if (array != null && 0 < array.Length)
			{
				if (flag)
				{
					DataSet latestEnterpriseResourceRevisionCounters = winProj.GetLatestEnterpriseResourceRevisionCounters(array.ToSet());
					if (latestEnterpriseResourceRevisionCounters != null && latestEnterpriseResourceRevisionCounters.Tables != null && 0 < latestEnterpriseResourceRevisionCounters.Tables.Count && latestEnterpriseResourceRevisionCounters.Tables[0] != null && latestEnterpriseResourceRevisionCounters.Tables[0].Rows != null)
					{
						DataTable dataTable2 = latestEnterpriseResourceRevisionCounters.Tables[0];
						for (int l = 0; l < dataTable2.Rows.Count; l++)
						{
							DataRow dataRow2 = dataTable2.Rows[l];
							Guid guid = (Guid)dataRow2["RES_UID"];
							int num2 = (int)dataRow2["RES_CURRENT_REV_RANK"];
							int num3 = (int)dataRow2["RES_CURRENT_REV_COUNTER"];
							dictionary9[guid] = num2;
							dictionary10[guid] = num3;
							if (!dictionary.ContainsKey(guid) || num2 > dictionary[guid] || !dictionary2.ContainsKey(guid) || num3 > dictionary2[guid])
							{
								list2.Add(guid);
							}
							if (dictionary.ContainsKey(guid) && num2 > dictionary[guid])
							{
								dictionary7[guid] = null;
								dictionary[guid] = -2;
								dictionary2[guid] = -2;
							}
						}
					}
				}
				if (flag3 || flag2)
				{
					DataSet latestServerSRARevisionCounters = winProj.GetLatestServerSRARevisionCounters(array.ToSet());
					if (latestServerSRARevisionCounters != null && latestServerSRARevisionCounters.Tables != null && 0 < latestServerSRARevisionCounters.Tables.Count && latestServerSRARevisionCounters.Tables[0] != null && latestServerSRARevisionCounters.Tables[0].Rows != null)
					{
						DataTable dataTable3 = latestServerSRARevisionCounters.Tables[0];
						for (int m = 0; m < dataTable3.Rows.Count; m++)
						{
							DataRow dataRow3 = dataTable3.Rows[m];
							Guid guid2 = (Guid)dataRow3["RES_UID"];
							int num4 = (int)dataRow3["MOD_REV_RANK"];
							int num5 = (int)dataRow3["MOD_REV_COUNTER"];
							dictionary11[guid2] = num4;
							dictionary12[guid2] = num5;
							if ((flag2 && (!dictionary3.ContainsKey(guid2) || num4 > dictionary3[guid2] || !dictionary4.ContainsKey(guid2) || num5 > dictionary4[guid2])) || (flag3 && (!dictionary5.ContainsKey(guid2) || num4 > dictionary5[guid2] || !dictionary6.ContainsKey(guid2) || num5 > dictionary6[guid2])))
							{
								list3.Add(guid2);
							}
						}
					}
				}
				else if (flag4)
				{
					list3.AddRange(array);
				}
				if (flag)
				{
					List<string> list5 = new List<string>(4);
					List<ContainerProcessingInfo> list6 = new List<ContainerProcessingInfo>(4);
					list5.Add("MSP_CALENDARS");
					list6.Add(new ContainerProcessingInfo(ContainerID.EnterpriseCalendar, DataRowState.Modified));
					list5.Add("MSP_RESOURCES");
					list6.Add(new ContainerProcessingInfo(ContainerID.EnterpriseResource, DataRowState.Modified));
					list5.Add("MSP_RES_CUSTOM_FIELD_VALUES_SHADOW");
					list6.Add(new ContainerProcessingInfo(ContainerID.EnterpriseResource, DataRowState.Deleted));
					list5.Add("MSP_RES_CUSTOM_FIELD_VALUES");
					list6.Add(new ContainerProcessingInfo(ContainerID.EnterpriseResource, DataRowState.Modified));
					Dictionary<int, CustomFieldMetadata> customFields = null;
					if (0 < list2.Count)
					{
						customFields = GetEnterpriseResourceCustomFieldMetadata(winProjTraceContext, winProj);
					}
					using IProjectServerDataReader dataReader = ReadEnterpriseResourcesWithRetry(winProjTraceContext, list2, dictionary2);
					p12Serializer.SerializeProjectData(ContainerID.EnterpriseResource.ToString(), Guid.Empty, dataReader, list5, list6, sendDelta, isCoreData: true, customFields, null, GetSecurityWorker(winProjTraceContext), binaryWriter, Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetWinProjProjectData(winprojBuildNumber), null, isInVisibilityMode: false);
				}
				if (flag3 || flag2 || flag4)
				{
					List<string> list7 = new List<string>(2);
					List<ContainerProcessingInfo> list8 = new List<ContainerProcessingInfo>(2);
					list7.Add("MSP_ASSN_ENTERPRISE_SHADOW");
					list8.Add(new ContainerProcessingInfo(ContainerID.EnterpriseAssignment, DataRowState.Deleted));
					list7.Add("MSP_ASSN_ENTERPRISE");
					list8.Add(new ContainerProcessingInfo(ContainerID.EnterpriseAssignment, DataRowState.Modified));
					if (flag3 || flag2)
					{
						bool flag5 = true;
						if (flag3 && !GetSecurityWorker(winProjTraceContext).CheckOpenProject(projGuid))
						{
							dictionary8[projGuid] = null;
							flag5 = false;
						}
						Guid guid3 = Guid.Empty;
						Guid guid4 = Guid.Empty;
						if (flag2)
						{
							guid3 = SRADoc.serverSRAProjGuid;
							guid4 = SRADoc.serverSRAProjGuid;
						}
						if (flag3 && flag5)
						{
							guid4 = projGuid;
							if (Guid.Empty.Equals(guid3))
							{
								guid3 = guid4;
							}
						}
						using IProjectServerDataReader dataReader2 = ReadSummaryResourceAssignmentsForTwoProjectsWithRetry(winProjTraceContext, guid3, guid4, list3);
						p12Serializer.SerializeProjectData("NonSRA " + ContainerID.EnterpriseAssignment, Guid.Empty, dataReader2, list7, list8, sendDelta, isCoreData: true, null, null, GetSecurityWorker(winProjTraceContext), binaryWriter, Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetWinProjProjectData(winprojBuildNumber), null, isInVisibilityMode: false);
					}
					else if (flag4)
					{
						using (IProjectServerDataReader dataReader3 = ReadSummaryResourceAssignmentsForAllProjectsWithRetry(winProjTraceContext, list3))
						{
							p12Serializer.SerializeProjectData(ContainerID.EnterpriseAssignment.ToString(), Guid.Empty, dataReader3, list7, list8, sendDelta, isCoreData: true, null, null, GetSecurityWorker(winProjTraceContext), binaryWriter, Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetWinProjProjectData(winprojBuildNumber), null, isInVisibilityMode: false);
						}
						GetProjectsWithNoPermissionsForSRAWithRetry(winProjTraceContext, list3, dictionary8);
					}
				}
			}
			RebuildResourceCountersDataSet(resCounters, dictionary7, flags, list.ToArray(), array, dataSet, list2, list3, dictionary9, dictionary10, dictionary11, dictionary12);
			if (0 < dictionary7.Count)
			{
				resGuidsRolledOver = new Guid[dictionary7.Count];
				dictionary7.Keys.CopyTo(resGuidsRolledOver, 0);
			}
			if (0 < dictionary8.Count)
			{
				projGuidsNoPermission = new Guid[dictionary8.Count];
				dictionary8.Keys.CopyTo(projGuidsNoPermission, 0);
			}
			binaryWriter.Flush();
			if (isDataCompressed)
			{
				stream.Flush();
				stream.Close();
			}
			memoryStream.Flush();
			result = memoryStream.ToArray();
		}
		catch (WinProjDal.WinProjDalException ex)
		{
			if (winProjTraceContext.ShouldTraceMonitorable)
			{
				_context.Error.SendTraceTag(880436067u, winProjTraceContext.TraceCategory, ULSTraceLevel.Monitorable, winProjTraceContext.GetTraceMessage(ex.GetStringForULS()));
				ULS.FlushTrace();
			}
		}
		catch (WinProjException ex2)
		{
			if (winProjTraceContext.ShouldTraceMonitorable)
			{
				_context.Error.SendTraceTag(880436068u, winProjTraceContext.TraceCategory, ULSTraceLevel.Monitorable, winProjTraceContext.GetTraceMessage(ex2.GetStringForULS()));
				ULS.FlushTrace();
			}
		}
		catch (Exception ex3)
		{
			if (winProjTraceContext.ShouldTraceMonitorable)
			{
				_context.Error.SendTraceTag(880436069u, winProjTraceContext.TraceCategory, ULSTraceLevel.Monitorable, winProjTraceContext.GetTraceMessage(ex3.GetStringForULS()));
				ULS.FlushTrace();
			}
			throw;
		}
		finally
		{
			if (winProjTraceContext.ShouldTraceVerbose)
			{
				_context.Error.SendTraceTag(1635086968u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, winProjTraceContext.GetTraceMessage(string.Concat("Exit ReadEnterpriseResourceAndSRAData(", projGuid, ", ", sessionGuid, ", ", sessionDescr, ", ", isDataCompressed, ", ", flags.ToString("X"), ")")));
			}
			DateTime utcNow2 = DateTime.UtcNow;
			TimeSpan timeSpan = utcNow2 - utcNow;
			if (winProjTraceContext.ShouldTracePerf && timeSpan > WinProjConsts.PerfLogTimeSpan)
			{
				_context.Error.SendTraceTag(1635086969u, winProjTraceContext.TraceCategory, winProjTraceContext.PerfTraceLevel, winProjTraceContext.GetTraceMessage("ActiveCache PERF: \t ReadEnterpriseResourceAndSRAData: \t " + (utcNow2 - utcNow).TotalMilliseconds.ToString("F4")));
			}
			_context.Error.SendTraceTag(1713440u, winProjTraceContext.TraceCategory, ULSTraceLevel.Verbose, "Leave ReadEnterpriseResourceAndSRAData");
		}
		return result;
	}

	public ResourceDataSet UpdateResources(ResourceDataSet rds, bool validateOnly, bool autoCheckIn, bool isMigration)
	{
		if (rds == null)
		{
			_context.Error.AddGeneralErrorTag(1635086970u, ULSCat.msoulscat_PS_ProjectResource, "rds", PSErrorID.GeneralParameterCannotBeNull);
			return null;
		}
		bool fromWinProj = true;
		using ModifyResources modifyResources = new ModifyResources(_context, rds, validateOnly, autoCheckIn, fromWinProj, isMigration, isPostSetup: false, isResourceSync: false, validateUserFieldUpdates: true, enforceRequiredCustomFields: true);
		modifyResources.PerformUpdates();
		return modifyResources.ResourceData;
	}

	public int UpgradePlaceholder()
	{
		return 1;
	}

	public void SyncReportingDBWithGlobalData(ReportingDBSynchronizationPhase syncPhase)
	{
		ReportSynchronizeGlobalDataWithRDBEx messageBody = new ReportSynchronizeGlobalDataWithRDBEx(syncPhase, isPartOfRefresh: false);
		QueueSystem queueSystem = new QueueSystem(_context);
		Sender queueSender = queueSystem.GetQueueSender();
		queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ReportingSyncGlobalData, QueueConstants.QueueMsgPriority.MediumLowPriority, PSUtility.NewSequentialUid());
		queueSender.Send(messageBody);
		queueSender.EndMessageGroup();
	}

	internal void SyncReportingDBWithGlobalDataHelper(ReportingDBSynchronizationPhase syncPhase)
	{
		switch (syncPhase)
		{
		case ReportingDBSynchronizationPhase.CustomFields:
			SyncCustomFieldsInReportingDB();
			break;
		case ReportingDBSynchronizationPhase.LookupTables:
			SyncLookupTablesInReportingDB();
			break;
		case ReportingDBSynchronizationPhase.Resources:
			SyncResourcesInReportingDB(_context);
			break;
		default:
			throw new ArgumentException($"SyncReportingDBWithGlobalData called with an invalid value for parameter syncPhase: {syncPhase.ToString()}");
		}
	}

	private void SyncCustomFieldsInReportingDB()
	{
		DataSet enterpriseCustomFieldGuids = _context.Dal.Metadata.GetEnterpriseCustomFieldGuids();
		if (enterpriseCustomFieldGuids == null || enterpriseCustomFieldGuids.Tables == null || 0 >= enterpriseCustomFieldGuids.Tables.Count || enterpriseCustomFieldGuids.Tables[0] == null || enterpriseCustomFieldGuids.Tables[0].Rows == null || 0 >= enterpriseCustomFieldGuids.Tables[0].Rows.Count)
		{
			return;
		}
		foreach (DataRow row in enterpriseCustomFieldGuids.Tables[0].Rows)
		{
			Guid guid = (Guid)row[0];
			if (!CustomField.IsBuiltInCustomField(guid))
			{
				QueueSystem.SendReportingCustomFieldMetadataChange(_context, guid, ReportingChangeType.Add);
			}
			else if (CustomField.RBS_MD_PROP_UID == guid)
			{
				int num = (int)row["CREATED_REV_COUNTER"];
				int num2 = (int)row["MOD_REV_COUNTER"];
				if (num < num2)
				{
					QueueSystem.SendReportingCustomFieldMetadataChange(_context, guid, ReportingChangeType.Alter);
				}
			}
		}
	}

	private void SyncLookupTablesInReportingDB()
	{
		DataSet enterpriseLookupTableGuids = _context.Dal.LookupTable.GetEnterpriseLookupTableGuids();
		if (enterpriseLookupTableGuids == null || enterpriseLookupTableGuids.Tables == null || 0 >= enterpriseLookupTableGuids.Tables.Count || enterpriseLookupTableGuids.Tables[0] == null || enterpriseLookupTableGuids.Tables[0].Rows == null || 0 >= enterpriseLookupTableGuids.Tables[0].Rows.Count)
		{
			return;
		}
		foreach (DataRow row in enterpriseLookupTableGuids.Tables[0].Rows)
		{
			Guid lookupTableUID = (Guid)row[0];
			QueueSystem.SendReportingLookupTableChange(_context, lookupTableUID, ReportingChangeType.Add, ReportingLookupTableChange.All);
		}
	}

	private static void SyncResourcesInReportingDB(IPlatformContext platformContext)
	{
		ReportingItemsListDataSet existingEnterpriseResourcesList = platformContext.Dal.Resource.GetExistingEnterpriseResourcesList();
		ReportingItemsListDataSet existingResourcesList = platformContext.Dal.Reporting.ReportingResource.GetExistingResourcesList();
		for (int i = 0; i < existingEnterpriseResourcesList.ItemsList.Count; i++)
		{
			ReportingItemsListDataSet.ItemsListRow itemsListRow = existingEnterpriseResourcesList.ItemsList[i];
			ReportingItemsListDataSet.ItemsListRow itemsListRow2 = existingResourcesList.ItemsList.FindByItemUID(itemsListRow.ItemUID);
			if (itemsListRow2 == null || itemsListRow2.CreatedRevisionCounter != itemsListRow.CreatedRevisionCounter || itemsListRow2.ModifiedRevisionCounter != itemsListRow.ModifiedRevisionCounter)
			{
				QueueSystem.SendReportingResourceChanged(platformContext, itemsListRow.ItemUID, ReportingResourceChangeType.All, ReportingChangeType.Add);
			}
		}
	}

	public virtual WinprojURLsDataSet GetWinprojURLs()
	{
		return GetWinprojURLs2(simpleUI: true);
	}

	public virtual WinprojURLsDataSet GetWinprojURLs2(bool simpleUI)
	{
		return GetWinprojURLs3(simpleUI, Guid.Empty);
	}

	public virtual WinprojURLsDataSet GetWinprojURLs3(bool simpleUI, Guid projUid)
	{
		WinprojURLsDataSet winprojURLsDataSet = new WinprojURLsDataSet();
		WinprojURLsDataSet.WinprojURLsRow row = winprojURLsDataSet.WinprojURLs.NewWinprojURLsRow();
		string layoutsFolder = PsSharePointUtils.GetWssLayoutsFolder(_context.Site);
		string text = string.Empty;
		if (_context.PWAWebId != Guid.Empty)
		{
			SPWeb val = _context.Site.OpenWeb(_context.PWAWebId);
			try
			{
				Uri uri = new Uri(val.Url);
				text = uri.AbsoluteUri;
				if (!text.EndsWith("/"))
				{
					text += "/";
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		row.PORTFOLIO_ANALYZER_URL = string.Empty;
		row.TIMESHEETS_URL = "";
		row.GLOBAL_DOCUMENTS_URL = layoutsFolder + "/viewlsts.aspx?BaseType=1";
		string text2 = (simpleUI ? "?SimpleUI=15" : string.Empty);
		if (string.IsNullOrEmpty(text))
		{
			row.PROJECT_CENTER_URL = string.Empty;
			row.RESOURCE_CENTER_URL = string.Empty;
			row.APPROVALS_URL = string.Empty;
			row.STATUS_REPORTS_URL = string.Empty;
			row.GLOBAL_ISSUES_URL = string.Empty;
			row.GLOBAL_RISKS_URL = string.Empty;
			row.PROJECT_DETAILS_URL = string.Empty;
		}
		else
		{
			row.PROJECT_CENTER_URL = text + "projects.aspx" + text2;
			row.RESOURCE_CENTER_URL = text + "resources.aspx" + text2;
			row.APPROVALS_URL = text + "approvals.aspx" + text2;
			row.STATUS_REPORTS_URL = layoutsFolder + "/pwa/statusreports/srhome.aspx" + text2;
			row.GLOBAL_ISSUES_URL = text + "IssuesAndRisks.aspx" + text2;
			row.GLOBAL_RISKS_URL = text + "IssuesAndRisks.aspx" + text2;
			row.PROJECT_DETAILS_URL = text + "ProjectDrillDown.aspx" + text2;
		}
		if (_context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
		{
			row.PROJECT_PERMISSIONS_URL = layoutsFolder + "/pwa/views/ProjectPermissions.aspx" + text2;
		}
		else
		{
			row.PROJECT_PERMISSIONS_URL = string.Empty;
			if (projUid != Guid.Empty)
			{
				Project.RunActionWithProjectWorkspaceWeb(_context, projUid, delegate
				{
					row.PROJECT_PERMISSIONS_URL = layoutsFolder + "/user.aspx";
				});
			}
		}
		winprojURLsDataSet.WinprojURLs.AddWinprojURLsRow(row);
		return winprojURLsDataSet;
	}

	public ProjectDataSet ReadProjectStatus(Guid projGuid, DataStoreEnum dataStore, string projName, int projType)
	{
		ProjectDataSet projectDataSet = null;
		string text = projName;
		Project project = new Project(_context);
		if (!project.IsDataStoreValid(dataStore))
		{
			return null;
		}
		if (!Guid.Empty.Equals(projGuid))
		{
			Security security = new Security(_context);
			if (!security.CheckUserGlobalPermission(PSSecurityGlobalPermission.ViewProjectCenter) && !security.CheckUserObjectPermission(projGuid, PSSecurityObjectType.Project, PSSecurityCategoryPermission.OpenProject))
			{
				_context.Error.AddGeneralErrorTag(8971227u, ULSCat.msoulscat_Unknown, "Access Denied.", PSErrorID.GeneralSecurityAccessDenied);
				return null;
			}
		}
		try
		{
			ProjectDal projectDal = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectDal(_context, dataStore);
			projectDataSet = ((!UseTaskListSyncFlagForProjectDatabaseUpgrade.IsInstalled(_context.Dal)) ? projectDal.GetBasicProjectInfo_Obsolete(projGuid, projName, System.Convert.ToInt16(projType)) : ((ReadFromProjectWithNoLockDatabaseUpgrade.IsInstalled(_context.Dal) && Guid.Empty.Equals(projGuid) && string.IsNullOrEmpty(projName)) ? projectDal.GetBasicProjectInfoForProjectTypeWithNoLock(System.Convert.ToInt16(projType)) : ((!GetBasicProjectInfoWithNoLockDatabaseUpgrade.IsInstalled(_context.Dal)) ? projectDal.GetBasicProjectInfo(projGuid, projName, System.Convert.ToInt16(projType)) : GetBasicProjectInfoWithNoLock(projectDal, dataStore, projGuid, projName, System.Convert.ToInt16(projType)))));
			if (projectDataSet.Project.Rows.Count <= 0 && !string.IsNullOrEmpty(projName))
			{
				projName = WebUtility.UrlDecode(projName);
				if (projName != text)
				{
					new ProjectDataSet();
					projectDataSet = ((!UseTaskListSyncFlagForProjectDatabaseUpgrade.IsInstalled(_context.Dal) || KillSwitch.ProjectNeedsTaskSyncKillSwitch_IsActivated) ? projectDal.GetBasicProjectInfo_Obsolete(projGuid, projName, System.Convert.ToInt16(projType)) : ((2 == projType && ReadFromProjectWithNoLockDatabaseUpgrade.IsInstalled(_context.Dal)) ? projectDal.GetBasicProjectInfoForProjectTypeWithNoLock(System.Convert.ToInt16(projType)) : ((!GetBasicProjectInfoWithNoLockDatabaseUpgrade.IsInstalled(_context.Dal)) ? projectDal.GetBasicProjectInfo(projGuid, projName, System.Convert.ToInt16(projType)) : GetBasicProjectInfoWithNoLock(projectDal, dataStore, projGuid, projName, System.Convert.ToInt16(projType)))));
				}
			}
			ProjectDataSet.ProjectDataTable project2 = projectDataSet.Project;
			project2.Columns.Add("PROJ_STATUS", typeof(int));
			project2.Columns.Remove("PROJ_EXT_EDITED");
			project2.Columns.Remove("MOD_DATE");
			project2.Columns.Remove("CREATED_REV_COUNTER");
			project2.Columns.Remove("MOD_REV_COUNTER");
			project2.Columns.Remove("PROJ_CURRENT_REV_RANK");
			project2.Columns.Remove("PROJ_CURRENT_REV_COUNTER");
			if (0 >= project2.Rows.Count)
			{
				ProjectDataSet.ProjectRow projectRow = project2.NewProjectRow();
				projectRow.PROJ_UID = projGuid;
				projectRow.PROJ_NAME = text;
				projectRow.PROJ_TYPE = projType;
				projectRow["PROJ_STATUS"] = 1000;
				project2.AddProjectRow(projectRow);
			}
			else
			{
				project2.Columns.Add("PROJ_CAN_READ", typeof(bool));
				project2.Columns.Add("PROJ_CAN_EDIT", typeof(bool));
				project2.Columns.Add("PROJ_CHECKEDOUT", typeof(bool));
				project2.Columns.Add("PROJ_CHECKEDOUT_TO_YOU", typeof(bool));
				project2.Columns.Add("PROJ_CAN_BUILD_TEAM", typeof(bool));
				project2.Columns.Add("PROJ_IS_SERVER_READONLY", typeof(bool));
				Project.AddVisibilityColumns(project2);
				bool readOnly = project2.PROJ_CHECKOUTBYColumn.ReadOnly;
				project2.PROJ_CHECKOUTBYColumn.ReadOnly = false;
				bool readOnly2 = project2.PROJ_CHECKOUTDATEColumn.ReadOnly;
				project2.PROJ_CHECKOUTDATEColumn.ReadOnly = false;
				bool readOnly3 = project2.PROJ_SESSION_UIDColumn.ReadOnly;
				project2.PROJ_SESSION_UIDColumn.ReadOnly = false;
				bool readOnly4 = project2.PROJ_SESSION_DESCRIPTIONColumn.ReadOnly;
				project2.PROJ_SESSION_DESCRIPTIONColumn.ReadOnly = false;
				bool readOnly5 = project2.CREATED_DATEColumn.ReadOnly;
				project2.CREATED_DATEColumn.ReadOnly = false;
				bool readOnly6 = project2.PROJ_LAST_SAVEDColumn.ReadOnly;
				project2.PROJ_LAST_SAVEDColumn.ReadOnly = false;
				Dictionary<Guid, object> dictionary = new Dictionary<Guid, object>(project2.Count);
				Dictionary<Guid, object> dictionary2 = new Dictionary<Guid, object>(project2.Count);
				Dictionary<Guid, object> dictionary3 = new Dictionary<Guid, object>(project2.Count);
				if (Guid.Empty.Equals(projGuid) && string.IsNullOrEmpty(text))
				{
					ISet<Guid> set = null;
					set = ((!AddReadProjectListByTypeDatabaseUpgrade.IsInstalled(_context.Dal)) ? (from row in projectDal.ReadProjectList().Project.OfType<ProjectDataSet.ProjectRow>()
						select row.PROJ_UID).ToSet() : ((!GetAllProjectsForWinProjWithNoLockDatabaseUpgrade.IsInstalled(_context.Dal)) ? (from row in projectDal.ReadProjectListByType(projType).Project.OfType<ProjectDataSet.ProjectRow>()
						select row.PROJ_UID).ToSet() : (from row in projectDal.ReadProjectListByTypeWithNoLock(projType).Project.OfType<ProjectDataSet.ProjectRow>()
						select row.PROJ_UID).ToSet()));
					IDictionary<Guid, PermissionBitmask> projectPermissions = _context.Security.GetProjectPermissions(set);
					if (2 != projType && 1 != projType)
					{
						Guid[] array = (from p in projectPermissions
							where p.Value[PSSecurityCategoryPermission.OpenProject] || p.Value[PSSecurityCategoryPermission.ViewProjectSummaryInProjectCenter] || p.Value[PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter]
							select p.Key).ToArray();
						if (array != null && 0 < array.Length)
						{
							Guid[] array2 = array;
							foreach (Guid key in array2)
							{
								dictionary[key] = null;
							}
						}
						array = (from p in projectPermissions
							where p.Value[PSSecurityCategoryPermission.SaveProject]
							select p.Key).ToArray();
						if (array != null && 0 < array.Length)
						{
							Guid[] array3 = array;
							foreach (Guid key2 in array3)
							{
								dictionary2[key2] = null;
							}
						}
						array = (from p in projectPermissions
							where p.Value[PSSecurityCategoryPermission.BuildTeamOnProject]
							select p.Key).ToArray();
						if (array != null && 0 < array.Length)
						{
							Guid[] array4 = array;
							foreach (Guid key3 in array4)
							{
								dictionary3[key3] = null;
							}
						}
					}
				}
				else
				{
					Guid guid = (Guid)project2.Rows[0]["PROJ_UID"];
					Microsoft.Office.Project.Server.Library.Project.ProjectType projectType = (Microsoft.Office.Project.Server.Library.Project.ProjectType)(int)project2.Rows[0]["PROJ_TYPE"];
					if (Microsoft.Office.Project.Server.Library.Project.ProjectType.Global != projectType && Microsoft.Office.Project.Server.Library.Project.ProjectType.Template != projectType)
					{
						PermissionBitmask projectPermissions2 = _context.Security.GetProjectPermissions(guid);
						if (projectPermissions2[PSSecurityCategoryPermission.OpenProject] || projectPermissions2[PSSecurityCategoryPermission.ViewProjectSummaryInProjectCenter] || projectPermissions2[PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter])
						{
							dictionary[guid] = null;
						}
						if (projectPermissions2[PSSecurityCategoryPermission.SaveProject])
						{
							dictionary2[guid] = null;
						}
						if (projectPermissions2[PSSecurityCategoryPermission.BuildTeamOnProject])
						{
							dictionary3[guid] = null;
						}
					}
				}
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				PermissionBitmask globalPermissions = _context.Security.GetGlobalPermissions();
				flag2 = globalPermissions[PSSecurityGlobalPermission.OpenProjectTemplate];
				flag = globalPermissions[PSSecurityGlobalPermission.SaveProjectTemplate];
				flag3 = globalPermissions[PSSecurityGlobalPermission.ManageWorkflow];
				List<ProjectDataSet.ProjectRow> list = new List<ProjectDataSet.ProjectRow>();
				foreach (ProjectDataSet.ProjectRow row in project2.Rows)
				{
					row["PROJ_STATUS"] = 0;
					Microsoft.Office.Project.Server.Library.Project.ProjectType pROJ_TYPE = (Microsoft.Office.Project.Server.Library.Project.ProjectType)row.PROJ_TYPE;
					if (Microsoft.Office.Project.Server.Library.Project.ProjectType.Global == pROJ_TYPE)
					{
						PermissionBitmask globalPermissions2 = _context.Security.GetGlobalPermissions();
						if (globalPermissions2[PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional])
						{
							dictionary[row.PROJ_UID] = null;
						}
						if (globalPermissions2[PSSecurityGlobalPermission.SaveEnterpriseGlobal])
						{
							dictionary2[row.PROJ_UID] = null;
						}
					}
					else if (Microsoft.Office.Project.Server.Library.Project.ProjectType.Template == pROJ_TYPE)
					{
						if (flag2 || flag3)
						{
							dictionary[row.PROJ_UID] = null;
						}
						if (flag)
						{
							dictionary2[row.PROJ_UID] = null;
						}
					}
					if (!dictionary.ContainsKey(row.PROJ_UID))
					{
						if (1 == project2.Rows.Count)
						{
							foreach (DataColumn column in project2.Columns)
							{
								if (project2.Columns["PROJ_UID"] == column)
								{
									row[column] = projGuid;
									continue;
								}
								if (project2.Columns["PROJ_NAME"] == column)
								{
									row[column] = text;
									continue;
								}
								if (project2.Columns["PROJ_TYPE"] == column)
								{
									row[column] = projType;
									continue;
								}
								if (project2.Columns["PROJ_STATUS"] == column)
								{
									row[column] = 20010;
									continue;
								}
								if (project2.Columns["PROJ_CAN_READ"] == column)
								{
									row[column] = false;
									continue;
								}
								bool readOnly7 = column.ReadOnly;
								column.ReadOnly = false;
								row[column] = DBNull.Value;
								column.ReadOnly = readOnly7;
							}
						}
						else
						{
							list.Add(row);
						}
					}
					else
					{
						row["PROJ_CAN_READ"] = true;
						row["PROJ_CHECKEDOUT"] = !row.IsNull("PROJ_CHECKOUTBY");
						row["PROJ_CAN_EDIT"] = dictionary2.ContainsKey(row.PROJ_UID);
						row["PROJ_CAN_BUILD_TEAM"] = (bool)row["PROJ_CAN_EDIT"] || dictionary3.ContainsKey(row.PROJ_UID);
						row["PROJ_IS_SERVER_READONLY"] = _context.IsReadOnly;
						if ((bool)row["PROJ_CHECKEDOUT"])
						{
							Guid g = (Guid)row["PROJ_CHECKOUTBY"];
							row["PROJ_CHECKEDOUT_TO_YOU"] = _context.ResId.Equals(g);
						}
						if (row.PROJ_IS_TASK_LIST)
						{
							project.SetVisibilityModeColumns(row);
						}
					}
				}
				project2.PROJ_CHECKOUTBYColumn.ReadOnly = readOnly;
				project2.PROJ_CHECKOUTDATEColumn.ReadOnly = readOnly2;
				project2.PROJ_SESSION_UIDColumn.ReadOnly = readOnly3;
				project2.PROJ_SESSION_DESCRIPTIONColumn.ReadOnly = readOnly4;
				project2.CREATED_DATEColumn.ReadOnly = readOnly5;
				project2.PROJ_LAST_SAVEDColumn.ReadOnly = readOnly6;
				for (int num4 = 0; num4 < list.Count; num4++)
				{
					project2.RemoveProjectRow(list[num4]);
				}
			}
			projectDataSet.AcceptChanges();
			return projectDataSet;
		}
		catch (SqlException ex)
		{
			_context.Error.SendTraceTag(8971228u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "Encountered SqlException when calling readProjectStatus for Project Guid {0} with error:{1}", projGuid, ex);
			throw;
		}
		catch (Exception ex2)
		{
			_context.Error.SendTraceTag(8971229u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Failed to ReadProject status for project {0} with error:{1}", projGuid, ex2);
			throw;
		}
	}

	private ProjectDataSet GetBasicProjectInfoWithNoLock(ProjectDal projectDal, DataStoreEnum store, Guid projUid, string projName, short? projType)
	{
		return store switch
		{
			DataStoreEnum.PublishedStore => projectDal.GetBasicProjectInfoWithNoLockPub(projUid, projName, projType), 
			DataStoreEnum.WorkingStore => projectDal.GetBasicProjectInfoWithNoLockDraft(projUid, projName, projType), 
			_ => new ProjectDataSet(), 
		};
	}

	private void CancelCorrelationIfSendIncompleteSaveJobs(WinProjTraceContext wpTraceContext, Guid projGuid)
	{
		QueueSystem queueSystem = new QueueSystem(_context);
		int unprocessedJobCountSimple = queueSystem.GetUnprocessedJobCountSimple(projGuid, QueueConstants.JobState.SendIncomplete, QueueConstants.QueueMsgType.ACProjectSave);
		if (0 < unprocessedJobCountSimple && !wpTraceContext.Error.HasErrors)
		{
			if (wpTraceContext.ShouldTraceHigh)
			{
				_context.Error.SendTraceTag(1635087201u, wpTraceContext.TraceCategory, ULSTraceLevel.High, wpTraceContext.GetTraceMessage(string.Concat("Cancelling correlation ", projGuid, " as it has ", unprocessedJobCountSimple, " send incomplete winproj save jobs.")));
			}
			PSError pSError = new PSError();
			pSError.AddGeneralErrorTag(2467081u, wpTraceContext.TraceCategory, null, PSErrorID.ActiveCacheIncompleteJobSendCanceled);
			queueSystem.CancelCorrelation(projGuid, cancelSendIncompleteJobs: true, pSError);
		}
	}

	private bool CheckoutProject(Guid projGuid, Guid sessionGuid, string sessionDescription, int projType, WinProjTraceContext wpTraceContext, bool ignoreDocLibMpps)
	{
		Microsoft.Office.Project.Server.Library.Project.ProjectType projectType = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectType(projType);
		if (Microsoft.Office.Project.Server.Library.Project.ProjectType.Global != projectType && projectType != Microsoft.Office.Project.Server.Library.Project.ProjectType.MinRequestValue && Microsoft.Office.Project.Server.Library.Project.ProjectType.Template != projectType)
		{
			throw new WinProjException(wpTraceContext, PSErrorID.ProjectTypeInvalid.ToString(), PSErrorID.ProjectTypeInvalid);
		}
		if (Microsoft.Office.Project.Server.Library.Project.ProjectType.Global == projectType)
		{
			ProjectMain.CheckoutProject(_context, _context.ResId, projGuid, sessionGuid, sessionDescription, DataStoreEnum.PublishedStore);
		}
		else
		{
			Project project = new Project(_context);
			project.CheckOutProject(projGuid, sessionGuid, sessionDescription, bypassOwnerValidation: false, ignoreDocLibMpps, ignoreExistence: true, projectType);
		}
		if (_context.Error.HasErrors)
		{
			switch (_context.Error.LastError)
			{
			case PSErrorID.CICOAlreadyCheckedOutInSameSession:
				_context.Error.ClearAllErrors();
				return true;
			case PSErrorID.CICOCannotCheckOutVisibilityModeProjectWithMppInDocLib:
				return false;
			default:
			{
				PSErrorID lastError = _context.Error.LastError;
				_context.Error.ClearAllErrors();
				throw new WinProjException(wpTraceContext, lastError.ToString(), lastError);
			}
			}
		}
		return true;
	}

	private int GetChunkSize(WinProjTraceContext wpTraceContext)
	{
		int num = 100000;
		int num2 = 4096;
		long num3 = (long)((double)(num2 * 1024) * 0.5);
		num = (int)((num3 <= int.MaxValue) ? num3 : int.MaxValue);
		if (wpTraceContext.ShouldTraceVerbose)
		{
			_context.Error.SendTraceTag(1635087202u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Chunk size = " + num));
		}
		return num;
	}

	private WinProjSecurity GetSecurityWorker(WinProjTraceContext wpTraceContext)
	{
		if (_securityWorkerObject == null)
		{
			_securityWorkerObject = new WinProjSecurity(wpTraceContext);
		}
		return _securityWorkerObject;
	}

	private static IProjectServerDataReader ReadEnterpriseBaseCalendars(WinProjDal winProjDal, Guid[] calUids, int[] calRevCounters, bool getDeletions, List<string> tableNameList, List<ContainerProcessingInfo> resultSets)
	{
		if (getDeletions)
		{
			tableNameList.Add("MSP_CALENDARS_SHADOW");
			resultSets.Add(new ContainerProcessingInfo(ContainerID.Calendar, DataRowState.Deleted));
		}
		tableNameList.Add("MSP_CALENDARS");
		resultSets.Add(new ContainerProcessingInfo(ContainerID.Calendar, DataRowState.Modified));
		return winProjDal.ReadEnterpriseBaseCalendars(PSDBUtility.GuidArrayToCommaDelimitedString(calUids), PSDBUtility.IntArrayToCommaDelimitedString(calRevCounters), getDeletions);
	}

	private static IProjectServerDataReader ReadEnterpriseCustomFields(WinProjDal winProjDal, string language, List<string> tableNameList, List<ContainerProcessingInfo> resultSets)
	{
		tableNameList.Add("MSP_CUSTOM_FIELDS");
		resultSets.Add(new ContainerProcessingInfo(ContainerID.CustomField, DataRowState.Modified));
		if (ReadFromProjectWithNoLockDatabaseUpgrade.IsInstalled(winProjDal.Dal))
		{
			return winProjDal.ReadEnterpriseCustomFieldsNoLock(new Guid[5]
			{
				WinProjConsts.ProjectEntityTypeGuid,
				WinProjConsts.AssignmentEntityTypeGuid,
				WinProjConsts.ResourceEntityTypeGuid,
				WinProjConsts.EntResourceEntityTypeGuid,
				WinProjConsts.TaskEntityTypeGuid
			}.ToSet());
		}
		return winProjDal.ReadEnterpriseCustomFields_Obsolete(new Guid[5]
		{
			WinProjConsts.ProjectEntityTypeGuid,
			WinProjConsts.AssignmentEntityTypeGuid,
			WinProjConsts.ResourceEntityTypeGuid,
			WinProjConsts.EntResourceEntityTypeGuid,
			WinProjConsts.TaskEntityTypeGuid
		}.ToSet());
	}

	private static IProjectServerDataReader ReadEnterpriseLookupTables(WinProjDal winProjDal, Guid[] ltUids, int[] ltRevCounters, int[] ltLcids, int lcid, bool getLookupTableValues, bool getLookupTableMasks, bool getLookupTables, bool getDeletions, List<string> tableNameList, List<ContainerProcessingInfo> resultSets)
	{
		if (getDeletions && getLookupTableValues)
		{
			tableNameList.Add("MSP_LOOKUP_TABLE_STRUCTURES_SHADOW");
			resultSets.Add(new ContainerProcessingInfo(ContainerID.LookupTableStructure, DataRowState.Deleted));
		}
		if (getLookupTables)
		{
			tableNameList.Add("MSP_LOOKUP_TABLES");
			resultSets.Add(new ContainerProcessingInfo(ContainerID.LookupTable, DataRowState.Modified));
		}
		if (getLookupTableMasks)
		{
			tableNameList.Add("MSP_LOOKUP_TABLE_MASK_STRUCTURES");
			resultSets.Add(new ContainerProcessingInfo(ContainerID.LookupTableMask, DataRowState.Modified));
		}
		if (getLookupTableValues)
		{
			tableNameList.Add("MSP_LOOKUP_TABLE_STRUCTURES");
			resultSets.Add(new ContainerProcessingInfo(ContainerID.LookupTableStructure, DataRowState.Modified));
		}
		return winProjDal.ReadEnterpriseLookupTables(getLookupTableValues, getLookupTableMasks, getLookupTables, getDeletions, PSDBUtility.GuidArrayToCommaDelimitedString(ltUids), PSDBUtility.IntArrayToCommaDelimitedString(ltRevCounters), PSDBUtility.IntArrayToCommaDelimitedString(ltLcids), lcid);
	}

	private static IProjectServerDataReader ReadProjectNonCoreData(WinProjDal winProjDal, Guid projGuid, int modRevCounter, Dictionary<ContainerID, object> cntrIdMap, bool getCustomFieldValues, bool getBaselines, bool getDeletions, List<string> tableNameList, List<ContainerProcessingInfo> resultSets, bool bcmMode)
	{
		if (getCustomFieldValues)
		{
			if (cntrIdMap.ContainsKey(ContainerID.Project))
			{
				if (getDeletions)
				{
					tableNameList.Add("MSP_PROJ_CUSTOM_FIELD_VALUES_SHADOW");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.Project, DataRowState.Deleted));
				}
				tableNameList.Add("MSP_PROJ_CUSTOM_FIELD_VALUES");
				resultSets.Add(new ContainerProcessingInfo(ContainerID.Project, DataRowState.Modified));
			}
			if (cntrIdMap.ContainsKey(ContainerID.Resource))
			{
				if (getDeletions)
				{
					tableNameList.Add("MSP_PROJ_RES_CUSTOM_FIELD_VALUES_SHADOW");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.Resource, DataRowState.Deleted));
				}
				tableNameList.Add("MSP_PROJ_RES_CUSTOM_FIELD_VALUES");
				resultSets.Add(new ContainerProcessingInfo(ContainerID.Resource, DataRowState.Modified));
			}
			if (cntrIdMap.ContainsKey(ContainerID.Task))
			{
				if (getDeletions)
				{
					tableNameList.Add("MSP_TASK_CUSTOM_FIELD_VALUES_SHADOW");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.Task, DataRowState.Deleted));
				}
				tableNameList.Add("MSP_TASK_CUSTOM_FIELD_VALUES");
				resultSets.Add(new ContainerProcessingInfo(ContainerID.Task, DataRowState.Modified));
			}
			if (cntrIdMap.ContainsKey(ContainerID.Assignment))
			{
				if (getDeletions)
				{
					tableNameList.Add("MSP_ASSN_CUSTOM_FIELD_VALUES_SHADOW");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.Assignment, DataRowState.Deleted));
				}
				tableNameList.Add("MSP_ASSN_CUSTOM_FIELD_VALUES");
				resultSets.Add(new ContainerProcessingInfo(ContainerID.Assignment, DataRowState.Modified));
			}
		}
		if (getBaselines)
		{
			if (cntrIdMap.ContainsKey(ContainerID.Resource))
			{
				if (getDeletions)
				{
					tableNameList.Add("MSP_PROJECT_RESOURCE_BASELINES_SHADOW");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.Resource, DataRowState.Deleted));
				}
				tableNameList.Add("MSP_PROJECT_RESOURCE_BASELINES");
				resultSets.Add(new ContainerProcessingInfo(ContainerID.Resource, DataRowState.Modified));
			}
			if (cntrIdMap.ContainsKey(ContainerID.Task))
			{
				if (getDeletions)
				{
					tableNameList.Add("MSP_TASK_BASELINES_SHADOW");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.Task, DataRowState.Deleted));
				}
				tableNameList.Add("MSP_TASK_BASELINES");
				resultSets.Add(new ContainerProcessingInfo(ContainerID.Task, DataRowState.Modified));
			}
			if (cntrIdMap.ContainsKey(ContainerID.Assignment))
			{
				if (getDeletions)
				{
					tableNameList.Add("MSP_ASSIGNMENT_BASELINES_SHADOW");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.Assignment, DataRowState.Deleted));
				}
				tableNameList.Add("MSP_ASSIGNMENT_BASELINES");
				resultSets.Add(new ContainerProcessingInfo(ContainerID.Assignment, DataRowState.Modified));
			}
		}
		if (TaskBoardSupportEnabled(winProjDal.Dal.Context))
		{
			List<Guid> list = new List<Guid>();
			if (cntrIdMap.ContainsKey(ContainerID.Sprint))
			{
				tableNameList.Add("MSP_BACKEND_CONTAINERS");
				resultSets.Add(new ContainerProcessingInfo(ContainerID.Sprint, DataRowState.Modified));
				list.Add(EntityCollection.Entities.SprintEntity.Uid);
			}
			if (cntrIdMap.ContainsKey(ContainerID.BoardColumn))
			{
				tableNameList.Add("MSP_BACKEND_CONTAINERS");
				resultSets.Add(new ContainerProcessingInfo(ContainerID.BoardColumn, DataRowState.Modified));
				list.Add(EntityCollection.Entities.BoardColumnEntity.Uid);
			}
			return winProjDal.ReadProjectNonCoreDataForProject(projGuid, modRevCounter, cntrIdMap, getCustomFieldValues, getBaselines, getDeletions, bcmMode, list);
		}
		return winProjDal.ReadNonCoreDataForProject(projGuid, modRevCounter, cntrIdMap.ContainsKey(ContainerID.Project), cntrIdMap.ContainsKey(ContainerID.Resource), cntrIdMap.ContainsKey(ContainerID.Task), cntrIdMap.ContainsKey(ContainerID.Assignment), getDeletions, getBaselines, 11, getCustomFieldValues, bcmMode);
	}

	private static IProjectServerDataReader ReadProjectCoreDataFromDal(WinProjDal winProjDal, Guid projGuid, int modRevCounter, Dictionary<ContainerID, object> cntrIdMap, bool getDeletions, bool isEGlobal, List<string> tableNameList, List<ContainerProcessingInfo> resultSets)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("WinProj - ReadProjectCoreDataFromDal", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			Dictionary<ContainerID, Guid> dictionary = new Dictionary<ContainerID, Guid>(10);
			if (getDeletions)
			{
				if (!isEGlobal)
				{
					if (cntrIdMap.ContainsKey(ContainerID.LookupTableStructure))
					{
						tableNameList.Add("MSP_PROJECT_LOOKUP_TABLE_STRUCTURES_SHADOW");
						resultSets.Add(new ContainerProcessingInfo(ContainerID.LookupTableStructure, DataRowState.Deleted));
					}
					if (cntrIdMap.ContainsKey(ContainerID.Link))
					{
						tableNameList.Add("MSP_LINKS_SHADOW");
						resultSets.Add(new ContainerProcessingInfo(ContainerID.Link, DataRowState.Deleted));
					}
					if (cntrIdMap.ContainsKey(ContainerID.Assignment))
					{
						tableNameList.Add("MSP_ASSIGNMENTS_SHADOW");
						resultSets.Add(new ContainerProcessingInfo(ContainerID.Assignment, DataRowState.Deleted));
					}
					if (cntrIdMap.ContainsKey(ContainerID.Task))
					{
						tableNameList.Add("MSP_TASKS_SHADOW");
						resultSets.Add(new ContainerProcessingInfo(ContainerID.Task, DataRowState.Deleted));
					}
					if (cntrIdMap.ContainsKey(ContainerID.Resource))
					{
						tableNameList.Add("MSP_PROJECT_RESOURCES_SHADOW");
						resultSets.Add(new ContainerProcessingInfo(ContainerID.Resource, DataRowState.Deleted));
					}
					if (cntrIdMap.ContainsKey(ContainerID.Calendar))
					{
						tableNameList.Add("MSP_PROJECT_CALENDARS_SHADOW");
						resultSets.Add(new ContainerProcessingInfo(ContainerID.Calendar, DataRowState.Deleted));
					}
				}
				if (cntrIdMap.ContainsKey(ContainerID.EditDB))
				{
					tableNameList.Add("MSP_PROJECT_FRONT_END_SHADOW");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.EditDB, DataRowState.Deleted));
				}
				if (cntrIdMap.ContainsKey(ContainerID.Map))
				{
					tableNameList.Add("MSP_PROJECT_FRONT_END_SHADOW");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.Map, DataRowState.Deleted));
				}
				if (cntrIdMap.ContainsKey(ContainerID.UDM))
				{
					tableNameList.Add("MSP_PROJECT_FRONT_END_SHADOW");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.UDM, DataRowState.Deleted));
				}
				if (cntrIdMap.ContainsKey(ContainerID.VBA))
				{
					tableNameList.Add("MSP_PROJECT_FRONT_END_SHADOW");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.VBA, DataRowState.Deleted));
				}
				if (cntrIdMap.ContainsKey(ContainerID.Table))
				{
					tableNameList.Add("MSP_PROJECT_FRONT_END_SHADOW");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.Table, DataRowState.Deleted));
				}
				if (cntrIdMap.ContainsKey(ContainerID.View))
				{
					tableNameList.Add("MSP_PROJECT_FRONT_END_SHADOW");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.View, DataRowState.Deleted));
				}
				if (cntrIdMap.ContainsKey(ContainerID.Filter))
				{
					tableNameList.Add("MSP_PROJECT_FRONT_END_SHADOW");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.Filter, DataRowState.Deleted));
				}
				if (cntrIdMap.ContainsKey(ContainerID.Report))
				{
					tableNameList.Add("MSP_PROJECT_FRONT_END_SHADOW");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.Report, DataRowState.Deleted));
				}
				if (cntrIdMap.ContainsKey(ContainerID.Group))
				{
					tableNameList.Add("MSP_PROJECT_FRONT_END_SHADOW");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.Group, DataRowState.Deleted));
				}
				if (cntrIdMap.ContainsKey(ContainerID.Commandbar))
				{
					tableNameList.Add("MSP_PROJECT_FRONT_END_SHADOW");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.Commandbar, DataRowState.Deleted));
				}
				if (cntrIdMap.ContainsKey(ContainerID.Drawing))
				{
					tableNameList.Add("MSP_PROJECT_FRONT_END_SHADOW");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.Drawing, DataRowState.Deleted));
				}
			}
			if (cntrIdMap.ContainsKey(ContainerID.Project))
			{
				tableNameList.Add("MSP_PROJECTS");
				resultSets.Add(new ContainerProcessingInfo(ContainerID.Project, DataRowState.Modified));
			}
			if (!isEGlobal)
			{
				if (cntrIdMap.ContainsKey(ContainerID.LookupTable))
				{
					tableNameList.Add("MSP_PROJECT_LOOKUP_TABLES");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.LookupTable, DataRowState.Modified));
				}
				if (cntrIdMap.ContainsKey(ContainerID.LookupTableMask))
				{
					tableNameList.Add("MSP_PROJECT_LOOKUP_TABLE_MASKS");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.LookupTableMask, DataRowState.Modified));
				}
				if (cntrIdMap.ContainsKey(ContainerID.LookupTableStructure))
				{
					tableNameList.Add("MSP_PROJECT_LOOKUP_TABLE_STRUCTURES");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.LookupTableStructure, DataRowState.Modified));
				}
				if (cntrIdMap.ContainsKey(ContainerID.CustomField))
				{
					tableNameList.Add("MSP_PROJECT_CUSTOM_FIELDS");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.CustomField, DataRowState.Modified));
				}
				if (cntrIdMap.ContainsKey(ContainerID.Calendar))
				{
					tableNameList.Add("MSP_PROJECT_CALENDARS");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.Calendar, DataRowState.Modified));
				}
				if (cntrIdMap.ContainsKey(ContainerID.Resource))
				{
					tableNameList.Add("MSP_PROJECT_RESOURCES");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.Resource, DataRowState.Modified));
				}
				if (cntrIdMap.ContainsKey(ContainerID.Task))
				{
					tableNameList.Add("MSP_TASKS");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.Task, DataRowState.Modified));
				}
				if (cntrIdMap.ContainsKey(ContainerID.Assignment))
				{
					tableNameList.Add("MSP_ASSIGNMENTS");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.Assignment, DataRowState.Modified));
				}
				if (cntrIdMap.ContainsKey(ContainerID.Link))
				{
					tableNameList.Add("MSP_LINKS");
					resultSets.Add(new ContainerProcessingInfo(ContainerID.Link, DataRowState.Modified));
				}
			}
			if (cntrIdMap.ContainsKey(ContainerID.EditDB))
			{
				tableNameList.Add("MSP_PROJECT_FRONT_END");
				resultSets.Add(new ContainerProcessingInfo(ContainerID.EditDB, DataRowState.Modified));
				dictionary.Add(ContainerID.EditDB, WinProjConsts.EditDBEntityTypeGuid);
			}
			else
			{
				dictionary.Add(ContainerID.EditDB, Guid.Empty);
			}
			if (cntrIdMap.ContainsKey(ContainerID.Map))
			{
				tableNameList.Add("MSP_PROJECT_FRONT_END");
				resultSets.Add(new ContainerProcessingInfo(ContainerID.Map, DataRowState.Modified));
				dictionary.Add(ContainerID.Map, WinProjConsts.MapEntityTypeGuid);
			}
			else
			{
				dictionary.Add(ContainerID.Map, Guid.Empty);
			}
			if (cntrIdMap.ContainsKey(ContainerID.UDM))
			{
				tableNameList.Add("MSP_PROJECT_FRONT_END");
				resultSets.Add(new ContainerProcessingInfo(ContainerID.UDM, DataRowState.Modified));
				dictionary.Add(ContainerID.UDM, WinProjConsts.UDMEntityTypeGuid);
			}
			else
			{
				dictionary.Add(ContainerID.UDM, Guid.Empty);
			}
			if (cntrIdMap.ContainsKey(ContainerID.VBA))
			{
				tableNameList.Add("MSP_PROJECT_FRONT_END");
				resultSets.Add(new ContainerProcessingInfo(ContainerID.VBA, DataRowState.Modified));
				dictionary.Add(ContainerID.VBA, WinProjConsts.VBAEntityTypeGuid);
			}
			else
			{
				dictionary.Add(ContainerID.VBA, Guid.Empty);
			}
			if (cntrIdMap.ContainsKey(ContainerID.Table))
			{
				tableNameList.Add("MSP_PROJECT_FRONT_END");
				resultSets.Add(new ContainerProcessingInfo(ContainerID.Table, DataRowState.Modified));
				dictionary.Add(ContainerID.Table, WinProjConsts.TableEntityTypeGuid);
			}
			else
			{
				dictionary.Add(ContainerID.Table, Guid.Empty);
			}
			if (cntrIdMap.ContainsKey(ContainerID.View))
			{
				tableNameList.Add("MSP_PROJECT_FRONT_END");
				resultSets.Add(new ContainerProcessingInfo(ContainerID.View, DataRowState.Modified));
				dictionary.Add(ContainerID.View, WinProjConsts.ViewEntityTypeGuid);
			}
			else
			{
				dictionary.Add(ContainerID.View, Guid.Empty);
			}
			if (cntrIdMap.ContainsKey(ContainerID.Filter))
			{
				tableNameList.Add("MSP_PROJECT_FRONT_END");
				resultSets.Add(new ContainerProcessingInfo(ContainerID.Filter, DataRowState.Modified));
				dictionary.Add(ContainerID.Filter, WinProjConsts.FilterEntityTypeGuid);
			}
			else
			{
				dictionary.Add(ContainerID.Filter, Guid.Empty);
			}
			if (cntrIdMap.ContainsKey(ContainerID.Report))
			{
				tableNameList.Add("MSP_PROJECT_FRONT_END");
				resultSets.Add(new ContainerProcessingInfo(ContainerID.Report, DataRowState.Modified));
				dictionary.Add(ContainerID.Report, WinProjConsts.ReportEntityTypeGuid);
			}
			else
			{
				dictionary.Add(ContainerID.Report, Guid.Empty);
			}
			if (cntrIdMap.ContainsKey(ContainerID.Group))
			{
				tableNameList.Add("MSP_PROJECT_FRONT_END");
				resultSets.Add(new ContainerProcessingInfo(ContainerID.Group, DataRowState.Modified));
				dictionary.Add(ContainerID.Group, WinProjConsts.GroupEntityTypeGuid);
			}
			else
			{
				dictionary.Add(ContainerID.Group, Guid.Empty);
			}
			if (cntrIdMap.ContainsKey(ContainerID.Commandbar))
			{
				tableNameList.Add("MSP_PROJECT_FRONT_END");
				resultSets.Add(new ContainerProcessingInfo(ContainerID.Commandbar, DataRowState.Modified));
				dictionary.Add(ContainerID.Commandbar, WinProjConsts.CommandBarEntityTypeGuid);
			}
			else
			{
				dictionary.Add(ContainerID.Commandbar, Guid.Empty);
			}
			if (cntrIdMap.ContainsKey(ContainerID.Drawing))
			{
				tableNameList.Add("MSP_PROJECT_FRONT_END");
				resultSets.Add(new ContainerProcessingInfo(ContainerID.Drawing, DataRowState.Modified));
				dictionary.Add(ContainerID.Drawing, WinProjConsts.DrawingEntityTypeGuid);
			}
			else
			{
				dictionary.Add(ContainerID.Drawing, Guid.Empty);
			}
			return winProjDal.ReadCoreDataForProject(projGuid, modRevCounter, cntrIdMap.ContainsKey(ContainerID.Project), cntrIdMap.ContainsKey(ContainerID.Calendar), cntrIdMap.ContainsKey(ContainerID.Resource), cntrIdMap.ContainsKey(ContainerID.Task), cntrIdMap.ContainsKey(ContainerID.Assignment), cntrIdMap.ContainsKey(ContainerID.Link), cntrIdMap.ContainsKey(ContainerID.LookupTableStructure), cntrIdMap.ContainsKey(ContainerID.LookupTableMask), cntrIdMap.ContainsKey(ContainerID.LookupTable), cntrIdMap.ContainsKey(ContainerID.CustomField), dictionary[ContainerID.EditDB], dictionary[ContainerID.Map], dictionary[ContainerID.UDM], dictionary[ContainerID.VBA], dictionary[ContainerID.Table], dictionary[ContainerID.View], dictionary[ContainerID.Filter], dictionary[ContainerID.Report], dictionary[ContainerID.Group], dictionary[ContainerID.Commandbar], dictionary[ContainerID.Drawing], getDeletions);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void ValidateProjectForSave(ProjectDataSet projDataSet, Guid projGuid, Guid sessionGuid, Guid resUid, Microsoft.Office.Project.Server.Library.Project.ProjectType projectType, WinProjTraceContext wpTraceContext)
	{
		if (projDataSet == null || projDataSet.Project == null || 0 >= projDataSet.Project.Count)
		{
			throw new WinProjException(wpTraceContext, PSErrorID.ProjectDoesNotExist.ToString(), PSErrorID.ProjectDoesNotExist, projGuid);
		}
		ProjectDataSet.ProjectRow projectRow = projDataSet.Project[0];
		if (projectRow.IsNull("PROJ_CHECKOUTBY"))
		{
			throw new WinProjException(wpTraceContext, PSErrorID.CICONotCheckedOut.ToString(), PSErrorID.CICONotCheckedOut);
		}
		if (!projectRow.PROJ_CHECKOUTBY.Equals(resUid))
		{
			throw new WinProjException(wpTraceContext, PSErrorID.CICOCheckedOutToOtherUser.ToString(), PSErrorID.CICOCheckedOutToOtherUser);
		}
		if (sessionGuid != projectRow.PROJ_SESSION_UID)
		{
			throw new WinProjException(wpTraceContext, PSErrorID.CICOCheckedOutInOtherSession.ToString(), PSErrorID.CICOCheckedOutInOtherSession);
		}
		if (!Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.AreProjectTypesCompatible(projectType, (Microsoft.Office.Project.Server.Library.Project.ProjectType)projectRow.PROJ_TYPE))
		{
			wpTraceContext.Error.AddGeneralErrorTag(1635087203u, wpTraceContext.TraceCategory, PSErrorID.ActiveCacheProjectTypeMismatch.ToString(), PSErrorID.ActiveCacheProjectTypeMismatch);
			throw new WinProjException(wpTraceContext, PSErrorID.ActiveCacheProjectTypeMismatch.ToString(), PSErrorID.ActiveCacheProjectTypeMismatch);
		}
	}

	private static bool ShouldCheckIfNewOrUpdated(bool overwriteProject, ContainerID cntrId, WinProjTraceContext wpTraceContext)
	{
		if (overwriteProject)
		{
			switch (cntrId)
			{
			case ContainerID.Calendar:
			case ContainerID.Task:
			case ContainerID.Resource:
			case ContainerID.Assignment:
			case ContainerID.Link:
			case ContainerID.LookupTableStructure:
			case ContainerID.EditDB:
			case ContainerID.Map:
			case ContainerID.UDM:
			case ContainerID.VBA:
			case ContainerID.Table:
			case ContainerID.View:
			case ContainerID.Filter:
			case ContainerID.Report:
			case ContainerID.Group:
			case ContainerID.Commandbar:
			case ContainerID.Drawing:
				return true;
			case ContainerID.EnterpriseCalendar:
				return false;
			case ContainerID.EnterpriseResource:
			case ContainerID.EnterpriseAssignment:
				throw new WinProjException(wpTraceContext, "Invalid container id for save: " + cntrId, PSErrorID.ActiveCacheInvalidDataFormat, "Invalid container id for save: " + cntrId);
			case ContainerID.CustomField:
			case ContainerID.LookupTable:
			case ContainerID.LookupTableMask:
			case ContainerID.Sprint:
			case ContainerID.BoardColumn:
				return false;
			case ContainerID.Project:
				return false;
			default:
				throw new WinProjException(wpTraceContext, "Unknown container id for save: " + cntrId, PSErrorID.ActiveCacheInvalidDataFormat, "Unknown container id for save: " + cntrId);
			}
		}
		return false;
	}

	private static void GetExistingObjectGuids(WinProjDal winProjDal, Guid projGuid, ContainerID cntrId, Dictionary<Guid, object> exsitingCntrObjects, WinProjTraceContext wpTraceContext)
	{
		DataSet dataSet = null;
		dataSet = cntrId switch
		{
			ContainerID.Assignment => winProjDal.GetProjectAssignmentGuids(projGuid), 
			ContainerID.Calendar => winProjDal.GetProjectCalendarGuids(projGuid), 
			ContainerID.Commandbar => winProjDal.GetProjectFrontEndObjectGuids(projGuid, WinProjConsts.CommandBarEntityTypeGuid), 
			ContainerID.Drawing => winProjDal.GetProjectFrontEndObjectGuids(projGuid, WinProjConsts.DrawingEntityTypeGuid), 
			ContainerID.EditDB => winProjDal.GetProjectFrontEndObjectGuids(projGuid, WinProjConsts.EditDBEntityTypeGuid), 
			ContainerID.Filter => winProjDal.GetProjectFrontEndObjectGuids(projGuid, WinProjConsts.FilterEntityTypeGuid), 
			ContainerID.Group => winProjDal.GetProjectFrontEndObjectGuids(projGuid, WinProjConsts.GroupEntityTypeGuid), 
			ContainerID.Link => winProjDal.GetProjectLinkGuids(projGuid), 
			ContainerID.LookupTableStructure => winProjDal.GetProjectLookupTableStructureGuids(projGuid), 
			ContainerID.Map => winProjDal.GetProjectFrontEndObjectGuids(projGuid, WinProjConsts.MapEntityTypeGuid), 
			ContainerID.Report => winProjDal.GetProjectFrontEndObjectGuids(projGuid, WinProjConsts.ReportEntityTypeGuid), 
			ContainerID.Resource => winProjDal.GetProjectResourceGuids(projGuid), 
			ContainerID.Table => winProjDal.GetProjectFrontEndObjectGuids(projGuid, WinProjConsts.TableEntityTypeGuid), 
			ContainerID.Task => winProjDal.GetProjectTaskGuids(projGuid), 
			ContainerID.UDM => winProjDal.GetProjectFrontEndObjectGuids(projGuid, WinProjConsts.UDMEntityTypeGuid), 
			ContainerID.VBA => winProjDal.GetProjectFrontEndObjectGuids(projGuid, WinProjConsts.VBAEntityTypeGuid), 
			ContainerID.View => winProjDal.GetProjectFrontEndObjectGuids(projGuid, WinProjConsts.ViewEntityTypeGuid), 
			_ => throw new WinProjException(wpTraceContext, "Unsupported container " + cntrId, PSErrorID.ActiveCacheInvalidDataFormat, "Unsupported container " + cntrId), 
		};
		if (dataSet == null || 0 >= dataSet.Tables.Count)
		{
			throw new InvalidOperationException("Null or empty dataset?");
		}
		DataTable dataTable = dataSet.Tables[0];
		for (int i = 0; i < dataTable.Rows.Count; i++)
		{
			DataRow dataRow = dataTable.Rows[i];
			exsitingCntrObjects.Add((Guid)dataRow[0], null);
		}
	}

	private static void GetBaseCalendarGuidsAndRevCounters(WinProjVersionStampDataSet.CalVSDataTable calVSDt, out Guid[] calUids, out int[] calRevCounters)
	{
		if (calVSDt != null && 0 < calVSDt.Count)
		{
			calUids = new Guid[calVSDt.Count];
			calRevCounters = new int[calVSDt.Count];
			for (int i = 0; i < calVSDt.Count; i++)
			{
				WinProjVersionStampDataSet.CalVSRow calVSRow = (WinProjVersionStampDataSet.CalVSRow)calVSDt.Rows[i];
				ref Guid reference = ref calUids[i];
				reference = calVSRow.Guid;
				calRevCounters[i] = calVSRow.Rev;
			}
		}
		else
		{
			calUids = new Guid[0];
			calRevCounters = new int[0];
		}
	}

	private static void GetLookupTableGuidsAndRevCounters(WinProjVersionStampDataSet.LTVSDataTable ltVSDt, out Guid[] ltUids, out int[] ltRevCounters, out int[] ltLcids)
	{
		if (ltVSDt != null && 0 < ltVSDt.Count)
		{
			ltUids = new Guid[ltVSDt.Count];
			ltRevCounters = new int[ltVSDt.Count];
			ltLcids = new int[ltVSDt.Count];
			for (int i = 0; i < ltVSDt.Count; i++)
			{
				WinProjVersionStampDataSet.LTVSRow lTVSRow = (WinProjVersionStampDataSet.LTVSRow)ltVSDt.Rows[i];
				ref Guid reference = ref ltUids[i];
				reference = lTVSRow.Guid;
				ltRevCounters[i] = lTVSRow.Rev;
				ltLcids[i] = lTVSRow.LCID;
			}
		}
		else
		{
			ltUids = new Guid[0];
			ltRevCounters = new int[0];
			ltLcids = new int[0];
		}
	}

	private static Dictionary<int, CustomFieldMetadata> GetCustomFieldMetadata(WinProjTraceContext wpTraceContext, WinProjDal winProjDal, Guid projGuid)
	{
		Dictionary<int, CustomFieldMetadata> dictionary = new Dictionary<int, CustomFieldMetadata>();
		Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.ReadLocalAndEnterpriseCustomFieldsMetadata(wpTraceContext, dictionary, winProjDal, projGuid, Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.LocalCustomFieldMetadataParameters, Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.EnterpriseCustomFieldMetadataParameters);
		return dictionary;
	}

	private static Dictionary<int, CustomFieldMetadata> GetEnterpriseResourceCustomFieldMetadata(WinProjTraceContext wpTraceContext, WinProjDal winProjDal)
	{
		Dictionary<int, CustomFieldMetadata> dictionary = new Dictionary<int, CustomFieldMetadata>();
		Tuple<Guid, ContainerID>[] enterpriseCustomFieldMetadataParameters = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.EnterpriseCustomFieldMetadataParameters.Where((Tuple<Guid, ContainerID> p) => p.Item2 == ContainerID.Resource).ToArray();
		Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.ReadEnterpriseCustomFieldsMetadata(wpTraceContext, dictionary, winProjDal, enterpriseCustomFieldMetadataParameters);
		return dictionary;
	}

	private void CheckRegistryKeyForNewEglobal(WinProjTraceContext wpTraceContext)
	{
		try
		{
			string name = "SOFTWARE\\Microsoft\\Office\\16.0\\MS Project\\CreateGlobal";
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(name);
			if (registryKey == null)
			{
				if (wpTraceContext.ShouldTraceMonitorable)
				{
					_context.Error.SendTraceTag(880435767u, wpTraceContext.TraceCategory, ULSTraceLevel.Monitorable, wpTraceContext.GetTraceMessage("CreateGlobal regkey not found"));
				}
				throw new WinProjException(wpTraceContext, PSErrorID.GeneralSecurityAccessDenied.ToString(), PSErrorID.GeneralSecurityAccessDenied);
			}
		}
		catch (Exception ex)
		{
			if (ex is WinProjException)
			{
				throw;
			}
			if (wpTraceContext.ShouldTraceMonitorable)
			{
				_context.Error.SendTraceTag(880435768u, wpTraceContext.TraceCategory, ULSTraceLevel.Monitorable, wpTraceContext.GetTraceMessage(ex.GetStringForULS()));
				ULS.FlushTrace();
			}
			throw new WinProjException(wpTraceContext, ex, PSErrorID.GeneralSecurityAccessDenied.ToString(), PSErrorID.GeneralSecurityAccessDenied);
		}
	}

	private void CreateOrUpdateProjectOwnerWithRetry(WinProjTraceContext wpTraceContext, Guid projGuid, Guid resGuid)
	{
		for (int i = 0; i < 5; i++)
		{
			try
			{
				wpTraceContext.Context.Dal.Operational.Project.CreateOrUpdateProjectOwnerForSecurity(projGuid, resGuid);
				break;
			}
			catch (Exception ex)
			{
				if (i < 4)
				{
					if (wpTraceContext.ShouldTraceMonitorable)
					{
						_context.Error.SendTraceTag(1635087204u, wpTraceContext.TraceCategory, ULSTraceLevel.Monitorable, wpTraceContext.GetTraceMessage(ex.GetStringForULS()));
					}
					continue;
				}
				throw;
			}
		}
	}

	private IProjectServerDataReader ReadEnterpriseResourcesWithRetry(WinProjTraceContext wpTraceContext, List<Guid> resGuids, Dictionary<Guid, int> resRevCountersIn)
	{
		IProjectServerDataReader result = null;
		Guid[] array = resGuids.ToArray();
		int[] array2 = new int[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			Guid key = array[i];
			array2[i] = (resRevCountersIn.ContainsKey(key) ? resRevCountersIn[key] : (-2));
		}
		string resUidList = PSDBUtility.GuidArrayToCommaDelimitedString(array);
		string resRevCountersList = PSDBUtility.IntArrayToCommaDelimitedString(array2);
		for (int j = 0; j < 5; j++)
		{
			try
			{
				result = wpTraceContext.Context.Dal.Operational.WinProj.ReadEnterpriseResources(resUidList, resRevCountersList);
			}
			catch (Exception ex)
			{
				if (j < 4)
				{
					if (wpTraceContext.ShouldTraceMonitorable)
					{
						_context.Error.SendTraceTag(1635087205u, wpTraceContext.TraceCategory, ULSTraceLevel.Monitorable, wpTraceContext.GetTraceMessage(ex.GetStringForULS()));
					}
					continue;
				}
				throw;
			}
			break;
		}
		return result;
	}

	private IProjectServerDataReader ReadSummaryResourceAssignmentsForTwoProjectsWithRetry(WinProjTraceContext wpTraceContext, Guid projGuid1, Guid projGuid2, List<Guid> resGuids)
	{
		IProjectServerDataReader result = null;
		for (int i = 0; i < 5; i++)
		{
			try
			{
				result = wpTraceContext.Context.Dal.Operational.WinProj.ReadSummaryResourceAssignmentsForTwoProjects(projGuid1, projGuid2, resGuids.ToSet());
			}
			catch (Exception ex)
			{
				if (i < 4)
				{
					if (wpTraceContext.ShouldTraceMonitorable)
					{
						_context.Error.SendTraceTag(1635087206u, wpTraceContext.TraceCategory, ULSTraceLevel.Monitorable, wpTraceContext.GetTraceMessage(ex.GetStringForULS()));
					}
					continue;
				}
				throw;
			}
			break;
		}
		return result;
	}

	private IProjectServerDataReader ReadSummaryResourceAssignmentsForAllProjectsWithRetry(WinProjTraceContext wpTraceContext, List<Guid> resGuids)
	{
		IProjectServerDataReader result = null;
		for (int i = 0; i < 5; i++)
		{
			try
			{
				result = wpTraceContext.Context.Dal.Operational.WinProj.ReadSummaryResourceAssignmentsForAllProjects(wpTraceContext.EncodedClaims, wpTraceContext.ResId, resGuids.ToSet());
			}
			catch (Exception ex)
			{
				if (i < 4)
				{
					if (wpTraceContext.ShouldTraceMonitorable)
					{
						_context.Error.SendTraceTag(1635087207u, wpTraceContext.TraceCategory, ULSTraceLevel.Monitorable, wpTraceContext.GetTraceMessage(ex.GetStringForULS()));
					}
					continue;
				}
				throw;
			}
			break;
		}
		return result;
	}

	private void GetProjectsWithNoPermissionsForSRAWithRetry(WinProjTraceContext wpTraceContext, List<Guid> resGuids, Dictionary<Guid, object> disallowedProjects)
	{
		Guid[] enumerable = resGuids.ToArray();
		for (int i = 0; i < 5; i++)
		{
			try
			{
				DataSet projectsWithNoPermissionsForSRA = wpTraceContext.Context.Dal.Operational.WinProj.GetProjectsWithNoPermissionsForSRA(wpTraceContext.EncodedClaims, wpTraceContext.ResId, enumerable.ToSet());
				if (projectsWithNoPermissionsForSRA != null && projectsWithNoPermissionsForSRA.Tables != null && 0 < projectsWithNoPermissionsForSRA.Tables.Count && projectsWithNoPermissionsForSRA.Tables[0] != null && projectsWithNoPermissionsForSRA.Tables[0].Rows != null)
				{
					DataTable dataTable = projectsWithNoPermissionsForSRA.Tables[0];
					for (int j = 0; j < dataTable.Rows.Count; j++)
					{
						DataRow dataRow = dataTable.Rows[j];
						disallowedProjects[(Guid)dataRow["PROJ_UID"]] = null;
					}
				}
				break;
			}
			catch (Exception ex)
			{
				if (i < 4)
				{
					if (wpTraceContext.ShouldTraceMonitorable)
					{
						_context.Error.SendTraceTag(1635087208u, wpTraceContext.TraceCategory, ULSTraceLevel.Monitorable, wpTraceContext.GetTraceMessage(ex.GetStringForULS()));
					}
					continue;
				}
				throw;
			}
		}
	}

	private static void RebuildResourceCountersDataSet(ResourceRevCountersDataSet resCounters, Dictionary<Guid, object> rolledOverResources, int flags, Guid[] resGuids, Guid[] resGuidsAllowed, DataSet resTypesDataSet, List<Guid> resourcesToLoad, List<Guid> SRAToLoad, Dictionary<Guid, int> resRanksCurrent, Dictionary<Guid, int> resRevCountersCurrent, Dictionary<Guid, int> resSRARanksCurrent, Dictionary<Guid, int> resSRARevCountersCurrent)
	{
		bool flag = 0 != (flags & 8);
		Dictionary<Guid, object> dictionary = new Dictionary<Guid, object>(resGuidsAllowed.Length);
		for (int i = 0; i < resGuidsAllowed.Length; i++)
		{
			dictionary[resGuidsAllowed[i]] = null;
		}
		Dictionary<Guid, object> dictionary2 = new Dictionary<Guid, object>();
		Dictionary<Guid, object> dictionary3 = new Dictionary<Guid, object>(resGuids.Length);
		if (resTypesDataSet != null && resTypesDataSet.Tables != null && 0 < resTypesDataSet.Tables.Count && resTypesDataSet.Tables[0] != null && resTypesDataSet.Tables[0].Rows != null)
		{
			DataTable dataTable = resTypesDataSet.Tables[0];
			for (int j = 0; j < dataTable.Rows.Count; j++)
			{
				DataRow dataRow = dataTable.Rows[j];
				Guid key = (Guid)dataRow["RES_UID"];
				dictionary3[key] = null;
				if (1 >= (short)dataRow["RES_TYPE"])
				{
					dictionary2[key] = null;
				}
			}
		}
		Dictionary<Guid, object> dictionary4 = new Dictionary<Guid, object>(resourcesToLoad.Count);
		for (int k = 0; k < resourcesToLoad.Count; k++)
		{
			dictionary4[resourcesToLoad[k]] = null;
		}
		Dictionary<Guid, object> dictionary5 = new Dictionary<Guid, object>(SRAToLoad.Count);
		for (int l = 0; l < SRAToLoad.Count; l++)
		{
			dictionary5[SRAToLoad[l]] = null;
		}
		ResourceRevCountersDataSet.ResourceRevCountersDataTable resourceRevCounters = resCounters.ResourceRevCounters;
		resourceRevCounters.Clear();
		foreach (Guid guid in resGuids)
		{
			if (!dictionary.ContainsKey(guid))
			{
				ResourceRevCountersDataSet.ResourceRevCountersRow resourceRevCountersRow = resourceRevCounters.NewResourceRevCountersRow();
				resourceRevCountersRow.RES_UID = guid;
				resourceRevCounters.AddResourceRevCountersRow(resourceRevCountersRow);
				if (dictionary2.ContainsKey(guid))
				{
					resourceRevCountersRow.RES_STATUS = 2000;
				}
				else if (!dictionary3.ContainsKey(guid))
				{
					resourceRevCountersRow.RES_STATUS = 2000;
				}
				else
				{
					resourceRevCountersRow.RES_STATUS = 20010;
				}
				resourceRevCountersRow.SetRES_RANKNull();
				resourceRevCountersRow.SetRES_REV_COUNTERNull();
				resourceRevCountersRow.SetRES_SRA_RANKNull();
				resourceRevCountersRow.SetRES_SRA_REV_COUNTERNull();
				resourceRevCountersRow.SetPROJ_SRA_RANKNull();
				resourceRevCountersRow.SetPROJ_SRA_REV_COUNTERNull();
				rolledOverResources[guid] = null;
			}
			else if (dictionary4.ContainsKey(guid) || (dictionary5.ContainsKey(guid) && !flag))
			{
				ResourceRevCountersDataSet.ResourceRevCountersRow resourceRevCountersRow2 = resourceRevCounters.NewResourceRevCountersRow();
				resourceRevCountersRow2.RES_UID = guid;
				resourceRevCounters.AddResourceRevCountersRow(resourceRevCountersRow2);
				resourceRevCountersRow2.RES_STATUS = 0;
				if (dictionary4.ContainsKey(guid))
				{
					resourceRevCountersRow2.RES_RANK = resRanksCurrent[guid];
					resourceRevCountersRow2.RES_REV_COUNTER = resRevCountersCurrent[guid];
				}
				if (dictionary5.ContainsKey(guid) && !flag)
				{
					resourceRevCountersRow2.RES_SRA_RANK = resSRARanksCurrent[guid];
					resourceRevCountersRow2.RES_SRA_REV_COUNTER = resSRARevCountersCurrent[guid];
				}
				resourceRevCountersRow2.SetPROJ_SRA_RANKNull();
				resourceRevCountersRow2.SetPROJ_SRA_REV_COUNTERNull();
			}
		}
		resCounters.AcceptChanges();
	}

	private bool HandleWinProjDatabaseWriteException(WinProjTraceContext wpTraceContext, Exception ex)
	{
		if (ex is WinProjDal.WinProjDalException)
		{
			if (wpTraceContext.ShouldTraceMonitorable)
			{
				_context.Error.SendTraceTag(880435827u, wpTraceContext.TraceCategory, ULSTraceLevel.Monitorable, wpTraceContext.GetTraceMessage(ex.GetStringForULS()));
				ULS.FlushTrace();
			}
			return true;
		}
		if (ex is WinProjException)
		{
			if (wpTraceContext.ShouldTraceMonitorable)
			{
				_context.Error.SendTraceTag(880435828u, wpTraceContext.TraceCategory, ULSTraceLevel.Monitorable, wpTraceContext.GetTraceMessage(ex.GetStringForULS()));
				ULS.FlushTrace();
			}
			return true;
		}
		if (ex is SqlException && (ex as SqlException).IsReadOnlyException())
		{
			return true;
		}
		ULS.SendExceptionTag(1397708u, wpTraceContext.TraceCategory, ex);
		return false;
	}
}
