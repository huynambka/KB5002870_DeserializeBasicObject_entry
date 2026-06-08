using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PI.CBSCommon;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class CubeAdmin : BusinessObject
{
	private CBSResource m_cbsResource;

	internal CubeAdmin(IPlatformContext context)
		: base(context)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		m_cbsResource = new CBSResource(context.DefaultLCID);
	}

	internal void SaveCbsStatusMessageLocalized(Guid cbsAdminGuid, CubeStatus.MessageStatus messageStatus, CubeStatus.BuildStage buildStage, CubeStatus.MessageLevel messageLevel, string msgTextID, params object[] args)
	{
		string formattedString = m_cbsResource.GetFormattedString(msgTextID, args);
		SaveCbsStatusMessage(cbsAdminGuid, messageStatus, buildStage, messageLevel, formattedString);
	}

	internal void SaveCbsStatusMessage(Guid cbsAdminGuid, CubeStatus.MessageStatus messageStatus, CubeStatus.BuildStage buildStage, CubeStatus.MessageLevel messageLevel, string cbsStatusMessage)
	{
		InsertStatusNoResult(cbsAdminGuid, (int)messageStatus, cbsStatusMessage, (int)buildStage, (int)messageLevel);
		_context.Error.SendTraceTag(947091311u, ULSCat.msoulscat_PS_ProjectCubeBuilding, ULSTraceLevel.Medium, "[CBS] Status message: " + cbsStatusMessage);
	}

	public virtual void UpdateOlapDatabaseSettings(Guid OlapDatabaseGuidCube, CubeSettingsDataSet cubeSettings)
	{
		try
		{
			if (OlapDatabaseGuidCube == Guid.Empty)
			{
				throw new CubeAdminException("UpdateOlapDatabaseSettings: OlapDatabase Guid is invalid");
			}
			CubeSettingsDataSet.CubeSettingsRow cubeSettingsRow = cubeSettings.CubeSettings[0];
			Guid wADMIN_AS_DATABASE_UID = cubeSettingsRow.WADMIN_AS_DATABASE_UID;
			if (wADMIN_AS_DATABASE_UID != OlapDatabaseGuidCube)
			{
				throw new CubeAdminException("UpdateOlapDatabaseSettings: OlapDatabase Guid doesn't match the dataset Guid");
			}
			string wADMIN_CUBE_OLAP_SERVER = cubeSettingsRow.WADMIN_CUBE_OLAP_SERVER;
			string wADMIN_CUBE_NAME = cubeSettingsRow.WADMIN_CUBE_NAME;
			string aSDatabaseDescription = string.Empty;
			string aSExtraNetAddress = string.Empty;
			if (cubeSettingsRow["WADMIN_CUBE_DESCRIPTION"] != DBNull.Value)
			{
				aSDatabaseDescription = cubeSettingsRow.WADMIN_CUBE_DESCRIPTION;
			}
			if (cubeSettingsRow["WADMIN_CUBE_EXTRANET_OLAP_SERVER"] != DBNull.Value)
			{
				aSExtraNetAddress = cubeSettingsRow.WADMIN_CUBE_EXTRANET_OLAP_SERVER;
			}
			int wADMIN_CUBE_DATE_RANGE = cubeSettingsRow.WADMIN_CUBE_DATE_RANGE;
			int wADMIN_CUBE_DATE_RANGE_PAST_NUM = cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_PAST_NUM;
			int wADMIN_CUBE_DATE_RANGE_PAST_UNIT = cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_PAST_UNIT;
			int wADMIN_CUBE_DATE_RANGE_NEXT_NUM = cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_NEXT_NUM;
			int wADMIN_CUBE_DATE_RANGE_NEXT_UNIT = cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_NEXT_UNIT;
			DateTime wADMIN_CUBE_DATE_RANGE_FROM = cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_FROM;
			DateTime wADMIN_CUBE_DATE_RANGE_TO = cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_TO;
			byte wADMIN_UPDATE_RECUR = cubeSettingsRow.WADMIN_UPDATE_RECUR;
			int wADMIN_UPDATE_FREQ_EVERY = cubeSettingsRow.WADMIN_UPDATE_FREQ_EVERY;
			int wADMIN_UPDATE_FREQ_UNIT = cubeSettingsRow.WADMIN_UPDATE_FREQ_UNIT;
			bool wADMIN_IS_DATABASE_ENABLED = cubeSettingsRow.WADMIN_IS_DATABASE_ENABLED;
			bool wADMIN_IS_DATABASE_DEFAULT = cubeSettingsRow.WADMIN_IS_DATABASE_DEFAULT;
			bool wADMIN_IS_INACTIVETASKS_ENABLED = cubeSettingsRow.WADMIN_IS_INACTIVETASKS_ENABLED;
			DateTime wADMIN_UPDATE_FREQ_START_DATE = cubeSettingsRow.WADMIN_UPDATE_FREQ_START_DATE;
			int wADMIN_UPDATE_FREQ_START_TIME = cubeSettingsRow.WADMIN_UPDATE_FREQ_START_TIME;
			SetOlapDatabaseSettings(wADMIN_AS_DATABASE_UID, wADMIN_CUBE_OLAP_SERVER, wADMIN_CUBE_NAME, aSDatabaseDescription, aSExtraNetAddress, wADMIN_CUBE_DATE_RANGE, wADMIN_CUBE_DATE_RANGE_PAST_NUM, wADMIN_CUBE_DATE_RANGE_PAST_UNIT, wADMIN_CUBE_DATE_RANGE_NEXT_NUM, wADMIN_CUBE_DATE_RANGE_NEXT_UNIT, wADMIN_CUBE_DATE_RANGE_FROM, wADMIN_CUBE_DATE_RANGE_TO, wADMIN_UPDATE_RECUR, wADMIN_UPDATE_FREQ_EVERY, wADMIN_UPDATE_FREQ_UNIT, wADMIN_IS_DATABASE_ENABLED, wADMIN_IS_DATABASE_DEFAULT, wADMIN_IS_INACTIVETASKS_ENABLED, wADMIN_UPDATE_FREQ_START_DATE, wADMIN_UPDATE_FREQ_START_TIME, IsNew: false);
			if (cubeSettings.CalculatedMembers.Count > 0)
			{
				UpdateCubeCalculatedMemberDefinition2(wADMIN_AS_DATABASE_UID, cubeSettings);
			}
			UpdateCubeFieldSettingForDimensionInternal(wADMIN_AS_DATABASE_UID, cubeSettings);
			_context.Dal.Operational.CubeAdmin.UpdateCubeFieldSettingForMeasure(wADMIN_AS_DATABASE_UID, cubeSettings, PlatformContextUtility.GetCurrentDateTime(_context));
			_context.Dal.Operational.CubeAdmin.UpdateCubeFieldSettingForGroupMeasure(wADMIN_AS_DATABASE_UID, cubeSettings, PlatformContextUtility.GetCurrentDateTime(_context));
			_context.Dal.Operational.CubeAdmin.UpdateCubeDepartmentsAssocationList(wADMIN_AS_DATABASE_UID, cubeSettings, PlatformContextUtility.GetCurrentDateTime(_context));
		}
		catch (Exception ex)
		{
			if (!_context.Error.HasErrors)
			{
				_context.Error.AddGeneralErrorTag(1919641712u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "Updating Olap database setting has failed", PSErrorID.CBSUpdateOlapDBOperationFailure, ex.Message);
			}
		}
	}

	public virtual void CreateOlapDatabase(Guid OlapDatabaseGuidCube, CubeSettingsDataSet cubeSettings)
	{
		try
		{
			if (OlapDatabaseGuidCube == Guid.Empty)
			{
				throw new CubeAdminException("OlapDatabase Guid is invalid");
			}
			CubeSettingsDataSet.CubeSettingsRow cubeSettingsRow = cubeSettings.CubeSettings[0];
			Guid wADMIN_AS_DATABASE_UID = cubeSettingsRow.WADMIN_AS_DATABASE_UID;
			if (wADMIN_AS_DATABASE_UID != OlapDatabaseGuidCube)
			{
				throw new CubeAdminException("OlapDatabase Guid doesn't match the dataset Guid");
			}
			if (_context.Dal.CubeAdmin.ReadOlapDatabasesCount() > CubeBuildingService.MAX_OLAP_DATABASES)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Maximum number of {0} OLAP database definitions would be exceeded", new object[1] { CubeBuildingService.MAX_OLAP_DATABASES });
				_context.Error.AddGeneralErrorTag(1647930482u, ULSCat.msoulscat_PS_ProjectCubeBuilding, text, PSErrorID.CBSErrorMaxOlapDatabaseCountReached, null);
				throw new CubeAdminException(text);
			}
			string wADMIN_CUBE_OLAP_SERVER = cubeSettingsRow.WADMIN_CUBE_OLAP_SERVER;
			string wADMIN_CUBE_NAME = cubeSettingsRow.WADMIN_CUBE_NAME;
			string aSDatabaseDescription = string.Empty;
			string aSExtraNetAddress = string.Empty;
			if (cubeSettingsRow["WADMIN_CUBE_DESCRIPTION"] != DBNull.Value)
			{
				aSDatabaseDescription = cubeSettingsRow.WADMIN_CUBE_DESCRIPTION;
			}
			if (cubeSettingsRow["WADMIN_CUBE_EXTRANET_OLAP_SERVER"] != DBNull.Value)
			{
				aSExtraNetAddress = cubeSettingsRow.WADMIN_CUBE_EXTRANET_OLAP_SERVER;
			}
			int wADMIN_CUBE_DATE_RANGE = cubeSettingsRow.WADMIN_CUBE_DATE_RANGE;
			int wADMIN_CUBE_DATE_RANGE_PAST_NUM = cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_PAST_NUM;
			int wADMIN_CUBE_DATE_RANGE_PAST_UNIT = cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_PAST_UNIT;
			int wADMIN_CUBE_DATE_RANGE_NEXT_NUM = cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_NEXT_NUM;
			int wADMIN_CUBE_DATE_RANGE_NEXT_UNIT = cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_NEXT_UNIT;
			DateTime wADMIN_CUBE_DATE_RANGE_FROM = cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_FROM;
			DateTime wADMIN_CUBE_DATE_RANGE_TO = cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_TO;
			byte wADMIN_UPDATE_RECUR = cubeSettingsRow.WADMIN_UPDATE_RECUR;
			int wADMIN_UPDATE_FREQ_EVERY = cubeSettingsRow.WADMIN_UPDATE_FREQ_EVERY;
			int wADMIN_UPDATE_FREQ_UNIT = cubeSettingsRow.WADMIN_UPDATE_FREQ_UNIT;
			bool wADMIN_IS_DATABASE_ENABLED = cubeSettingsRow.WADMIN_IS_DATABASE_ENABLED;
			bool wADMIN_IS_DATABASE_DEFAULT = cubeSettingsRow.WADMIN_IS_DATABASE_DEFAULT;
			bool wADMIN_IS_INACTIVETASKS_ENABLED = cubeSettingsRow.WADMIN_IS_INACTIVETASKS_ENABLED;
			DateTime wADMIN_UPDATE_FREQ_START_DATE = cubeSettingsRow.WADMIN_UPDATE_FREQ_START_DATE;
			int wADMIN_UPDATE_FREQ_START_TIME = cubeSettingsRow.WADMIN_UPDATE_FREQ_START_TIME;
			SetOlapDatabaseSettings(wADMIN_AS_DATABASE_UID, wADMIN_CUBE_OLAP_SERVER, wADMIN_CUBE_NAME, aSDatabaseDescription, aSExtraNetAddress, wADMIN_CUBE_DATE_RANGE, wADMIN_CUBE_DATE_RANGE_PAST_NUM, wADMIN_CUBE_DATE_RANGE_PAST_UNIT, wADMIN_CUBE_DATE_RANGE_NEXT_NUM, wADMIN_CUBE_DATE_RANGE_NEXT_UNIT, wADMIN_CUBE_DATE_RANGE_FROM, wADMIN_CUBE_DATE_RANGE_TO, wADMIN_UPDATE_RECUR, wADMIN_UPDATE_FREQ_EVERY, wADMIN_UPDATE_FREQ_UNIT, wADMIN_IS_DATABASE_ENABLED, wADMIN_IS_DATABASE_DEFAULT, wADMIN_IS_INACTIVETASKS_ENABLED, wADMIN_UPDATE_FREQ_START_DATE, wADMIN_UPDATE_FREQ_START_TIME, IsNew: true);
			if (cubeSettings.CalculatedMembers.Count > 0)
			{
				UpdateCubeCalculatedMemberDefinition2(wADMIN_AS_DATABASE_UID, cubeSettings);
			}
			UpdateCubeFieldSettingForDimensionInternal(wADMIN_AS_DATABASE_UID, cubeSettings);
			_context.Dal.Operational.CubeAdmin.UpdateCubeFieldSettingForMeasure(wADMIN_AS_DATABASE_UID, cubeSettings, PlatformContextUtility.GetCurrentDateTime(_context));
			_context.Dal.Operational.CubeAdmin.UpdateCubeDepartmentsAssocationList(wADMIN_AS_DATABASE_UID, cubeSettings, PlatformContextUtility.GetCurrentDateTime(_context));
			if (cubeSettings.CubeFieldSettings.Select(SelectFormatter.Select("IsIntrinsic", " 1 ", "OlapRole", ((byte)2).ToString())).Length == 0)
			{
				InitIntrinsicAttributes(wADMIN_AS_DATABASE_UID, cubeSettings, IsInCube: true);
			}
			_context.Dal.Operational.CubeAdmin.UpdateCubeFieldSettingForGroupMeasure(wADMIN_AS_DATABASE_UID, cubeSettings, PlatformContextUtility.GetCurrentDateTime(_context));
		}
		catch (Exception ex)
		{
			if (!_context.Error.HasErrors)
			{
				_context.Error.AddGeneralErrorTag(858942514u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "Creating a new Olap database setting has failed", PSErrorID.CBSCreateOlapDBOperationFailure, ex.Message);
			}
		}
	}

	internal void InitIntrinsicAttributes(Guid asDatabaseUID, CubeSettingsDataSet cubeSettingsDataSet, bool IsInCube)
	{
		if (cubeSettingsDataSet == null)
		{
			throw new CubeAdminException("InitIntrinsicAttributes: CubeSettings is null");
		}
		List<IIntrinsicAttribute> intrinsicAttributes = _context.Dal.Reporting.ReportingMetadata.GetIntrinsicAttributes(asDatabaseUID, (RdbTable)0, (IntrinsicAttributeOlapRole)2);
		foreach (IIntrinsicAttribute item in intrinsicAttributes)
		{
			if (item.GroupingTypeId != PSGroupingTypeId.GroupingTypeExcluded)
			{
				cubeSettingsDataSet.CubeFieldSettings.AddCubeFieldSettingsRow(item.AttributeTypeUID, item.EpmBaseline, Guid.Empty, item.AttributeName, string.Empty, IsInCube, (byte)item.GroupingTypeId, IsIntrinsic: true, IsLookUp: false, 0, 2, Guid.Empty);
			}
		}
	}

	internal void SetOlapDatabaseSettings(Guid asDatabaseUID, string ASServerName, string ASDBName, string ASDatabaseDescription, string ASExtraNetAddress, int dateRangeChoice, int pastNum, int pastUnit, int nextNum, int nextUnit, DateTime FromDate, DateTime ToDate, byte updateFreqChoice, int freqNumber, int freqUnit, bool IsEnabled, bool IsDefault, bool IsInactiveTasksSelected, DateTime startDate, int startTime, bool IsNew)
	{
		try
		{
			if (string.IsNullOrEmpty(ASServerName))
			{
				throw new CubeAdminException("Server name was not specified");
			}
			if (ASServerName.Length > 250)
			{
				throw new CubeAdminException("Server name is longer than 250 characters");
			}
			if (string.IsNullOrEmpty(ASDBName))
			{
				throw new CubeAdminException("Database name was not specified");
			}
			if (!IsValidDatabaseName(ASDBName))
			{
				throw new CubeAdminException("Database name contains invalid characters");
			}
			if (ASDBName.Length > 100)
			{
				throw new CubeAdminException("Database name is longer than 100 characters");
			}
			if (!string.IsNullOrEmpty(ASExtraNetAddress) && (!Uri.IsWellFormedUriString(ASExtraNetAddress, UriKind.Absolute) || (!ASExtraNetAddress.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !ASExtraNetAddress.StartsWith("https://", StringComparison.OrdinalIgnoreCase))))
			{
				throw new CubeAdminException("Extranet address is not a valid URI");
			}
			if (dateRangeChoice < 0 || dateRangeChoice > 2)
			{
				throw new CubeAdminException("Invalid date range choice");
			}
			if (pastNum < 0 || nextNum < 0)
			{
				throw new CubeAdminException("Invalid date range number specified");
			}
			if (pastUnit < 0 || pastUnit > 2 || nextUnit < 0 || nextUnit > 2)
			{
				throw new CubeAdminException("Invalid date range unit specified");
			}
			if (FromDate.Date > ToDate.Date)
			{
				throw new CubeAdminException("The from date is not before the to date");
			}
			if (updateFreqChoice < 0 || updateFreqChoice > 2)
			{
				throw new CubeAdminException("Invalid update frequency choice specified");
			}
			if (freqNumber < 0)
			{
				throw new CubeAdminException("Invalid update frequency number specified");
			}
			if (freqUnit < 0 || freqUnit > 3)
			{
				throw new CubeAdminException("Invalid update frequency unit specified");
			}
			if (startTime < 0 || startTime > 47)
			{
				throw new CubeAdminException("Invalid update start time specified");
			}
		}
		catch (CubeAdminException ex)
		{
			_context.Error.AddGeneralErrorTag(926315875u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "Updating Olap database setting has failed", PSErrorID.CBSOlapDBInvalidArguments, ex.Message);
			throw;
		}
		_context.Dal.BeginTransaction();
		try
		{
			int num = ((!IsNew) ? _context.Dal.Operational.CubeAdmin.UpdateOlapDatabaseSetting(asDatabaseUID, ASServerName, ASDBName, ASDatabaseDescription, ASExtraNetAddress, dateRangeChoice, pastNum, pastUnit, nextNum, nextUnit, FromDate, ToDate, updateFreqChoice, freqNumber, freqUnit, IsEnabled, IsDefault, IsInactiveTasksSelected, startDate, startTime, Guid.Empty) : _context.Dal.Operational.CubeAdmin.CreateOlapDatabaseSetting(asDatabaseUID, ASServerName, ASDBName, ASDatabaseDescription, ASExtraNetAddress, dateRangeChoice, pastNum, pastUnit, nextNum, nextUnit, FromDate, ToDate, updateFreqChoice, freqNumber, freqUnit, IsEnabled, IsDefault, IsInactiveTasksSelected, startDate, startTime, Guid.Empty));
			if (num < 0)
			{
				throw new CubeAdminException("The Dal method UpdateOlapDatabaseSettingNoResult returned an Error");
			}
			_context.Dal.CommitTransaction();
			Reporting reporting = new Reporting(_context);
			reporting.ReportingOlapDatabaseSettingsChanged(asDatabaseUID, IsInactiveTasksSelected);
		}
		catch (SqlException ex2)
		{
			_context.Dal.RollbackTransaction();
			_context.Error.AddGeneralErrorTag(842495024u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "Updating Olap setting has failed due to duplicate server names or connection failures", PSErrorID.CBSUpdateOlapDBOperationDuplicateOrFailure, ex2.Message);
			throw;
		}
		catch (Exception ex3)
		{
			_context.Dal.RollbackTransaction();
			_context.Error.AddGeneralErrorTag(1919641713u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "Updating Olap database setting has failed", PSErrorID.CBSUpdateOlapDBOperationFailure, ex3.Message);
			throw;
		}
	}

	private static bool IsValidOlapName(string olapObjectName)
	{
		if (string.IsNullOrEmpty(olapObjectName))
		{
			return false;
		}
		char c = olapObjectName[0];
		if (!char.IsLetter(c))
		{
			return false;
		}
		char[] anyOf = new char[27]
		{
			'.', ',', ';', '\'', '`', ':', '/', '\\', '*', '|',
			'?', '"', '&', '%', '$', '!', '-', '+', '=', '(',
			')', '[', ']', '{', '}', '>', '<'
		};
		if (olapObjectName.IndexOfAny(anyOf) >= 0)
		{
			return false;
		}
		switch (olapObjectName.ToLowerInvariant())
		{
		case "aux":
		case "clock$":
		case "com1":
		case "com2":
		case "com3":
		case "com4":
		case "com5":
		case "com6":
		case "com7":
		case "com8":
		case "com9":
		case "con":
		case "lpt1":
		case "lpt2":
		case "lpt3":
		case "lpt4":
		case "lpt5":
		case "lpt6":
		case "lpt7":
		case "lpt8":
		case "lpt9":
		case "nul":
		case "prn":
			return false;
		default:
			return true;
		}
	}

	private static bool IsValidDatabaseName(string olapDbName)
	{
		return IsValidOlapName(olapDbName);
	}

	internal static bool IsValidOlapNameForMeasure(string olapMeasureName)
	{
		return IsValidOlapName(olapMeasureName);
	}

	internal static bool IsValidOlapNameForDimension(string olapDimensionName)
	{
		return IsValidOlapName(olapDimensionName);
	}

	public bool IsCubeBuildNeeded(CubeSettingsDataSet.CubeSettingsRow cubeSettings, DateTime currentDateTime)
	{
		DateTime dateTime = cubeSettings.WADMIN_UPDATE_FREQ_START_DATE.AddMinutes(cubeSettings.WADMIN_UPDATE_FREQ_START_TIME * 30 - 480);
		DateTime wADMIN_AUTO_LAST_RUN = cubeSettings.WADMIN_AUTO_LAST_RUN;
		int wADMIN_UPDATE_FREQ_UNIT = cubeSettings.WADMIN_UPDATE_FREQ_UNIT;
		int wADMIN_UPDATE_FREQ_EVERY = cubeSettings.WADMIN_UPDATE_FREQ_EVERY;
		byte wADMIN_UPDATE_RECUR = cubeSettings.WADMIN_UPDATE_RECUR;
		if (wADMIN_UPDATE_RECUR == 1)
		{
			return false;
		}
		if (currentDateTime < dateTime)
		{
			return false;
		}
		long num = (long)currentDateTime.Subtract(dateTime).TotalMinutes;
		long num2 = wADMIN_UPDATE_FREQ_EVERY;
		switch (wADMIN_UPDATE_FREQ_UNIT)
		{
		case 0:
			num2 *= 1440;
			break;
		case 1:
			num2 *= 10080;
			break;
		case 2:
		{
			DateTime dateTime2 = dateTime.AddMonths((currentDateTime.Year - dateTime.Year) * 12 + currentDateTime.Month - dateTime.Month);
			if (dateTime2 > currentDateTime)
			{
				dateTime2 = dateTime2.AddMonths(-1);
			}
			return wADMIN_AUTO_LAST_RUN < dateTime2;
		}
		case 3:
			num2 *= 60;
			break;
		default:
			ULS.SendTraceTag(21561928u, ULSCat.msoulscat_PS_ProjectCubeBuilding, ULSTraceLevel.Medium, "[CubeSchedulingJob.cs] Invalid value in column WADMIN_UPDATE_FREQ_UNIT of table pjpub.MSP_WEB_ADMIN_CUBE");
			return false;
		case 4:
			break;
		}
		long num3 = num / num2 * num2;
		return wADMIN_AUTO_LAST_RUN < dateTime.AddMinutes(num3);
	}

	public Guid BuildOlapDatabase(Guid olapDatabaseGuid)
	{
		return BuildCube(olapDatabaseGuid, bHighPriority: true);
	}

	internal Guid BuildCube(Guid OlapDatabaseGuid, bool bHighPriority)
	{
		CubeSettingsDataSet cubeSettingsDataSet = ReadOlapDatabaseSetting(OlapDatabaseGuid);
		if (_context.Error.HasErrors)
		{
			return Guid.Empty;
		}
		CubeSettingsDataSet.CubeSettingsRow cubeSettingsRow = cubeSettingsDataSet.CubeSettings[0];
		DateTime now = DateTime.Now;
		if (!bHighPriority && !IsCubeBuildNeeded(cubeSettingsRow, now))
		{
			return Guid.Empty;
		}
		CBSRequestMessage cBSRequestMessage = new CBSRequestMessage();
		cBSRequestMessage.cbsSettingUid = cubeSettingsRow.WADMIN_AS_DATABASE_UID;
		cBSRequestMessage.ASServerName = cubeSettingsRow.WADMIN_CUBE_OLAP_SERVER;
		cBSRequestMessage.ASDBName = cubeSettingsRow.WADMIN_CUBE_NAME;
		cBSRequestMessage.ASDatabaseDescription = cubeSettingsRow.WADMIN_CUBE_DESCRIPTION;
		cBSRequestMessage.ASExtraNetAddress = cubeSettingsRow.WADMIN_CUBE_EXTRANET_OLAP_SERVER;
		cBSRequestMessage.iRangeChoice = cubeSettingsRow.WADMIN_CUBE_DATE_RANGE;
		cBSRequestMessage.iPastNum = cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_PAST_NUM;
		cBSRequestMessage.iPastUnit = cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_PAST_UNIT;
		cBSRequestMessage.iNextNum = cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_NEXT_NUM;
		cBSRequestMessage.iNextUnit = cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_NEXT_UNIT;
		cBSRequestMessage.dtFromDate = cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_FROM;
		cBSRequestMessage.dtToDate = cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_TO;
		cBSRequestMessage.bHighPriority = bHighPriority;
		DateTime dateTime = PlatformContextUtility.GetTodaysDate(_context).AddMinutes(cubeSettingsRow.WADMIN_UPDATE_FREQ_START_TIME * 30);
		TextConverter textConverter = new TextConverter(_context);
		textConverter.Date.DefaultFormat = DateFormatType.ShortDateTime;
		string @string = textConverter.Date.ToString(dateTime);
		ULSEvent.eventULS6934.Send(@string);
		Guid result = QueueCBSRequest(cBSRequestMessage);
		_context.Dal.Operational.CubeAdmin.SetLastRun(cBSRequestMessage.cbsSettingUid, PlatformContextUtility.GetCurrentDateTime(_context));
		return result;
	}

	private static CBSQueueMessage CbsRequestToCbsMessage(CBSRequestMessage cbsRequest)
	{
		CBSQueueMessage cBSQueueMessage = new CBSQueueMessage();
		cBSQueueMessage.olapDatabaseUID = cbsRequest.cbsSettingUid;
		cBSQueueMessage.ASServerName = cbsRequest.ASServerName;
		cBSQueueMessage.ASDBName = cbsRequest.ASDBName;
		cBSQueueMessage.ASDatabaseDescription = cbsRequest.ASDatabaseDescription;
		cBSQueueMessage.ASExtraNetAddress = cbsRequest.ASExtraNetAddress;
		cBSQueueMessage.iRangeChoice = cbsRequest.iRangeChoice;
		cBSQueueMessage.iPastNum = cbsRequest.iPastNum;
		cBSQueueMessage.iPastUnit = cbsRequest.iPastUnit;
		cBSQueueMessage.iNextNum = cbsRequest.iNextNum;
		cBSQueueMessage.iNextUnit = cbsRequest.iNextUnit;
		cBSQueueMessage.dtFromDate = cbsRequest.dtFromDate;
		cBSQueueMessage.dtToDate = cbsRequest.dtToDate;
		cBSQueueMessage.bHighPriority = cbsRequest.bHighPriority;
		return cBSQueueMessage;
	}

	public Guid QueueCBSRequest(CBSRequestMessage settingcbsMsg)
	{
		try
		{
			settingcbsMsg.ValidateRequest();
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(946431032u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "QueueCBSRequest call with invalid arguments", PSErrorID.CBSRequestInvalidArguments, settingcbsMsg.ToString(), ex.Message);
			return Guid.Empty;
		}
		Guid guid = PSUtility.NewSequentialUid();
		QueueSystem queueSystem = new QueueSystem(_context);
		try
		{
			CubeSettingsDataSet cubeSettingsDataSet = null;
			try
			{
				cubeSettingsDataSet = _context.Dal.Operational.CubeAdmin.ReadOlapDatabaseSetting(settingcbsMsg.cbsSettingUid);
			}
			catch (SqlException)
			{
				Guid defaultOlapDatabase = GetDefaultOlapDatabase();
				if (defaultOlapDatabase == Guid.Empty)
				{
					_context.Error.AddGeneralErrorTag(858942515u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "QueueCBSRequest failed", PSErrorID.CBSErrorReadingDefaultDatabase, "Default Olap database doesn't exist");
					return Guid.Empty;
				}
				cubeSettingsDataSet = _context.Dal.Operational.CubeAdmin.ReadOlapDatabaseSetting(defaultOlapDatabase);
			}
			CubeSettingsDataSet.CubeSettingsRow cubeSettingsRow = cubeSettingsDataSet.CubeSettings[0];
			settingcbsMsg.cbsSettingUid = cubeSettingsRow.WADMIN_AS_DATABASE_UID;
			DeleteAllStatusNoResult(settingcbsMsg.cbsSettingUid);
			Guid guid2 = PSUtility.NewSequentialUid();
			try
			{
				Sender queueSender = queueSystem.GetQueueSender();
				queueSender.RequestQueueRendezvous(guid2, QueueConstants.QueueMsgType.CBSRequest, QueueConstants.QueueMsgType.CBSRequest);
				QueueConstants.QueueMsgPriority priority = QueueConstants.QueueMsgPriority.LowPriority;
				if (settingcbsMsg.bHighPriority)
				{
					priority = QueueConstants.QueueMsgPriority.StandardPriority;
				}
				queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.CBSRequest, priority, settingcbsMsg.cbsSettingUid, guid2, guid);
				queueSender.Send(new CBSProjRendezvousMessage());
				CBSQueueMessage messageBody = CbsRequestToCbsMessage(settingcbsMsg);
				queueSender.Send(messageBody);
				queueSender.EndMessageGroup();
				_context.Error.SendEventTag(946431073u, ULSCat.msoulscat_PS_ProjectCubeBuilding, PSUlsEventID.CBSRequestQueuedInformationEvent);
				SaveCbsStatusMessageLocalized(settingcbsMsg.cbsSettingUid, CubeStatus.MessageStatus.Succeed, CubeStatus.BuildStage.Init, CubeStatus.MessageLevel.Summary, "Init_SummarySuccess");
			}
			catch (Exception ex3)
			{
				_context.Error.AddGeneralErrorTag(946431074u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "Queuing CBS request failed", PSErrorID.CBSQueueingRequestFailed, settingcbsMsg.ToString(), ex3.Message);
			}
		}
		catch
		{
			SaveCbsStatusMessageLocalized(settingcbsMsg.cbsSettingUid, CubeStatus.MessageStatus.Fail, CubeStatus.BuildStage.Done, CubeStatus.MessageLevel.Summary, "Init_SummaryFail");
		}
		return guid;
	}

	public virtual CubeFieldSettingDataSet ReadCubeFieldSettings()
	{
		CubeFieldSettingDataSet cubeFieldSettingDataSet = new CubeFieldSettingDataSet();
		CubeSettingsDataSet cubeSettingsDataSet = null;
		Guid defaultOlapDatabase = GetDefaultOlapDatabase();
		if (defaultOlapDatabase == Guid.Empty)
		{
			_context.Error.AddGeneralErrorTag(842495025u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "ReadCubeFieldSettings failed", PSErrorID.CBSErrorReadingDefaultDatabase, "Default Olap database doesn't exist");
			return null;
		}
		cubeSettingsDataSet = ReadCubeFieldSettings2(defaultOlapDatabase);
		if (cubeSettingsDataSet != null)
		{
			DataRow[] array = cubeSettingsDataSet.CubeFieldSettings.Select(SelectFormatter.Select("EntityType", ((byte)0).ToString(), "OlapRole", ((byte)1).ToString()));
			for (int i = 0; i < array.Length; i++)
			{
				CubeSettingsDataSet.CubeFieldSettingsRow cubeFieldSettingsRow = (CubeSettingsDataSet.CubeFieldSettingsRow)array[i];
				cubeFieldSettingDataSet.ProjectDimension.AddProjectDimensionRow(cubeFieldSettingsRow.PROP_UID, cubeFieldSettingsRow.PROP_ID, cubeFieldSettingsRow.ENT_TYPE_UID, cubeFieldSettingsRow.ENT_NAME, cubeFieldSettingsRow.PROP_NAME, cubeFieldSettingsRow.InCube, cubeFieldSettingsRow.PROP_TYPE, cubeFieldSettingsRow.IsIntrinsic, cubeFieldSettingsRow.IsLookUp, cubeFieldSettingsRow.PRIMARY_ENT_TYPE_UID);
			}
			DataRow[] array2 = cubeSettingsDataSet.CubeFieldSettings.Select(SelectFormatter.Select("EntityType", ((byte)1).ToString(), "OlapRole", ((byte)1).ToString()));
			for (int j = 0; j < array2.Length; j++)
			{
				CubeSettingsDataSet.CubeFieldSettingsRow cubeFieldSettingsRow2 = (CubeSettingsDataSet.CubeFieldSettingsRow)array2[j];
				cubeFieldSettingDataSet.ResourceDimension.AddResourceDimensionRow(cubeFieldSettingsRow2.PROP_UID, cubeFieldSettingsRow2.PROP_ID, cubeFieldSettingsRow2.ENT_TYPE_UID, cubeFieldSettingsRow2.ENT_NAME, cubeFieldSettingsRow2.PROP_NAME, cubeFieldSettingsRow2.InCube, cubeFieldSettingsRow2.PROP_TYPE, cubeFieldSettingsRow2.IsIntrinsic, cubeFieldSettingsRow2.IsLookUp, cubeFieldSettingsRow2.PRIMARY_ENT_TYPE_UID);
			}
			DataRow[] array3 = cubeSettingsDataSet.CubeFieldSettings.Select(SelectFormatter.Select("EntityType", ((byte)2).ToString(), "OlapRole", ((byte)1).ToString()));
			for (int k = 0; k < array3.Length; k++)
			{
				CubeSettingsDataSet.CubeFieldSettingsRow cubeFieldSettingsRow3 = (CubeSettingsDataSet.CubeFieldSettingsRow)array3[k];
				cubeFieldSettingDataSet.TaskDimension.AddTaskDimensionRow(cubeFieldSettingsRow3.PROP_UID, cubeFieldSettingsRow3.PROP_ID, cubeFieldSettingsRow3.ENT_TYPE_UID, cubeFieldSettingsRow3.ENT_NAME, cubeFieldSettingsRow3.PROP_NAME, cubeFieldSettingsRow3.InCube, cubeFieldSettingsRow3.PROP_TYPE, cubeFieldSettingsRow3.IsIntrinsic, cubeFieldSettingsRow3.IsLookUp, cubeFieldSettingsRow3.PRIMARY_ENT_TYPE_UID);
			}
			DataRow[] array4 = cubeSettingsDataSet.CubeFieldSettings.Select(SelectFormatter.Select("EntityType", ((byte)3).ToString(), "OlapRole", ((byte)1).ToString()));
			for (int l = 0; l < array4.Length; l++)
			{
				CubeSettingsDataSet.CubeFieldSettingsRow cubeFieldSettingsRow4 = (CubeSettingsDataSet.CubeFieldSettingsRow)array4[l];
				cubeFieldSettingDataSet.AssignmentDimension.AddAssignmentDimensionRow(cubeFieldSettingsRow4.PROP_UID, cubeFieldSettingsRow4.PROP_ID, cubeFieldSettingsRow4.ENT_TYPE_UID, cubeFieldSettingsRow4.ENT_NAME, cubeFieldSettingsRow4.PROP_NAME, cubeFieldSettingsRow4.InCube, cubeFieldSettingsRow4.PROP_TYPE, cubeFieldSettingsRow4.IsIntrinsic, cubeFieldSettingsRow4.IsLookUp, cubeFieldSettingsRow4.PRIMARY_ENT_TYPE_UID);
			}
			DataRow[] array5 = cubeSettingsDataSet.CubeFieldSettings.Select(SelectFormatter.Select("EntityType", ((byte)0).ToString(), "OlapRole", ((byte)2).ToString()));
			for (int m = 0; m < array5.Length; m++)
			{
				CubeSettingsDataSet.CubeFieldSettingsRow cubeFieldSettingsRow5 = (CubeSettingsDataSet.CubeFieldSettingsRow)array5[m];
				cubeFieldSettingDataSet.ProjectMeasure.AddProjectMeasureRow(cubeFieldSettingsRow5.PROP_UID, cubeFieldSettingsRow5.PROP_ID, cubeFieldSettingsRow5.ENT_TYPE_UID, cubeFieldSettingsRow5.ENT_NAME, cubeFieldSettingsRow5.PROP_NAME, cubeFieldSettingsRow5.InCube, cubeFieldSettingsRow5.PROP_TYPE, cubeFieldSettingsRow5.IsIntrinsic, cubeFieldSettingsRow5.IsLookUp, cubeFieldSettingsRow5.PRIMARY_ENT_TYPE_UID);
			}
			DataRow[] array6 = cubeSettingsDataSet.CubeFieldSettings.Select(SelectFormatter.Select("EntityType", ((byte)1).ToString(), "OlapRole", ((byte)2).ToString()));
			for (int n = 0; n < array6.Length; n++)
			{
				CubeSettingsDataSet.CubeFieldSettingsRow cubeFieldSettingsRow6 = (CubeSettingsDataSet.CubeFieldSettingsRow)array6[n];
				cubeFieldSettingDataSet.ResourceMeasure.AddResourceMeasureRow(cubeFieldSettingsRow6.PROP_UID, cubeFieldSettingsRow6.PROP_ID, cubeFieldSettingsRow6.ENT_TYPE_UID, cubeFieldSettingsRow6.ENT_NAME, cubeFieldSettingsRow6.PROP_NAME, cubeFieldSettingsRow6.InCube, cubeFieldSettingsRow6.PROP_TYPE, cubeFieldSettingsRow6.IsIntrinsic, cubeFieldSettingsRow6.IsLookUp, cubeFieldSettingsRow6.PRIMARY_ENT_TYPE_UID);
			}
			DataRow[] array7 = cubeSettingsDataSet.CubeFieldSettings.Select(SelectFormatter.Select("EntityType", ((byte)2).ToString(), "OlapRole", ((byte)2).ToString()));
			for (int num = 0; num < array7.Length; num++)
			{
				CubeSettingsDataSet.CubeFieldSettingsRow cubeFieldSettingsRow7 = (CubeSettingsDataSet.CubeFieldSettingsRow)array7[num];
				cubeFieldSettingDataSet.TaskMeasure.AddTaskMeasureRow(cubeFieldSettingsRow7.PROP_UID, cubeFieldSettingsRow7.PROP_ID, cubeFieldSettingsRow7.ENT_TYPE_UID, cubeFieldSettingsRow7.ENT_NAME, cubeFieldSettingsRow7.PROP_NAME, cubeFieldSettingsRow7.InCube, cubeFieldSettingsRow7.PROP_TYPE, cubeFieldSettingsRow7.IsIntrinsic, cubeFieldSettingsRow7.IsLookUp, cubeFieldSettingsRow7.PRIMARY_ENT_TYPE_UID);
			}
			DataRow[] array8 = cubeSettingsDataSet.CubeFieldSettings.Select(SelectFormatter.Select("EntityType", ((byte)3).ToString(), "OlapRole", ((byte)2).ToString()));
			for (int num2 = 0; num2 < array8.Length; num2++)
			{
				CubeSettingsDataSet.CubeFieldSettingsRow cubeFieldSettingsRow8 = (CubeSettingsDataSet.CubeFieldSettingsRow)array8[num2];
				cubeFieldSettingDataSet.AssignmentMeasure.AddAssignmentMeasureRow(cubeFieldSettingsRow8.PROP_UID, cubeFieldSettingsRow8.PROP_ID, cubeFieldSettingsRow8.ENT_TYPE_UID, cubeFieldSettingsRow8.ENT_NAME, cubeFieldSettingsRow8.PROP_NAME, cubeFieldSettingsRow8.InCube, cubeFieldSettingsRow8.PROP_TYPE, cubeFieldSettingsRow8.IsIntrinsic, cubeFieldSettingsRow8.IsLookUp, cubeFieldSettingsRow8.PRIMARY_ENT_TYPE_UID);
			}
		}
		return cubeFieldSettingDataSet;
	}

	private CubeSettingsDataSet ReadOlapDatabaseAssocDepartments(Guid olapDatabaseGuid)
	{
		CubeSettingsDataSet cubeSettingsDataSet = new CubeSettingsDataSet();
		DAL dal = _context.Dal;
		try
		{
			DepartmentsDataSet departmentsDataSet = dal.Operational.Admin.ReadDepartments(_context.LCID);
			if (departmentsDataSet != null)
			{
				CubeDepartmentsAssocDataSet cubeDepartmentsAssocDataSet = dal.Operational.CubeAdmin.ReadOlapDatabaseAssocDepartments(olapDatabaseGuid);
				foreach (DepartmentsDataSet.DepartmentsRow row in departmentsDataSet.Departments.Rows)
				{
					bool isSelected = cubeDepartmentsAssocDataSet.DepartmentsAssocSettings.FindByOLAP_DATABASE_UIDCUSTOM_FIELD_PROP_UIDDEPARTMENT_CF_UID(olapDatabaseGuid, CustomField.PROJECT_DEPARTMENT_MD_PROP_UID, row.DEPARTMENT_UID) != null;
					cubeSettingsDataSet.Departments.AddDepartmentsRow(CustomField.PROJECT_DEPARTMENT_MD_PROP_UID, row.DEPARTMENT_UID, isSelected);
					isSelected = cubeDepartmentsAssocDataSet.DepartmentsAssocSettings.FindByOLAP_DATABASE_UIDCUSTOM_FIELD_PROP_UIDDEPARTMENT_CF_UID(olapDatabaseGuid, CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID, row.DEPARTMENT_UID) != null;
					cubeSettingsDataSet.Departments.AddDepartmentsRow(CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID, row.DEPARTMENT_UID, isSelected);
				}
			}
			return cubeSettingsDataSet;
		}
		catch
		{
			_context.Error.AddGeneralErrorTag(880291943u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "ReadOlapDatabaseAssocDepartments failed", PSErrorID.CBSErrorReadingCubeDepartments, "Error Reading Cube Departments");
			throw;
		}
	}

	public virtual CubeSettingsDataSet ReadCubeFieldSettings2(Guid olapDatabaseGuid)
	{
		_context.Dal.BeginTransaction();
		CubeSettingsDataSet cubeSettingsDataSet = null;
		FieldsAssocSettingsDataSet fieldsAssocSettingsDataSet = null;
		try
		{
			if (olapDatabaseGuid == Guid.Empty)
			{
				throw new CubeAdminException("ReadCubeFieldSettings2: OlapDatabase Guid is invalid");
			}
			if (_context.Error.HasErrors)
			{
				return null;
			}
			DAL dal = _context.Dal;
			cubeSettingsDataSet = dal.Operational.CubeAdmin.GetCubeFieldSettings(_context.LCID);
			SuffixCustomFieldNameWithEntityName(cubeSettingsDataSet.CubeFieldSettings);
			SuffixAssignmentCustomFieldName(cubeSettingsDataSet.CubeFieldSettings);
			fieldsAssocSettingsDataSet = _context.Dal.Operational.CubeAdmin.ReadOlapDatabaseAssocFieldsSettings(olapDatabaseGuid);
			string filterExpression = SelectFormatter.Select("IS_INTRINSIC", " 0 ");
			DataRow[] array = fieldsAssocSettingsDataSet.FieldsAssocSettings.Select(filterExpression);
			for (int i = 0; i < array.Length; i++)
			{
				FieldsAssocSettingsDataSet.FieldsAssocSettingsRow fieldsAssocSettingsRow = (FieldsAssocSettingsDataSet.FieldsAssocSettingsRow)array[i];
				foreach (CubeSettingsDataSet.CubeFieldSettingsRow row in cubeSettingsDataSet.CubeFieldSettings.Rows)
				{
					if (!(fieldsAssocSettingsRow.FIELD_PROP_UID == row.PROP_UID) || fieldsAssocSettingsRow.OLAP_ROLE != row.OlapRole)
					{
						continue;
					}
					if (fieldsAssocSettingsRow.OLAP_ROLE == 1)
					{
						if ((row.EntityType == 0 && fieldsAssocSettingsRow.OLAP_ENTITY_OWNER == CubeBuildingService.CubeProjectNonTimephased) || (row.EntityType == 2 && fieldsAssocSettingsRow.OLAP_ENTITY_OWNER == CubeBuildingService.CubeTaskNonTimephased) || (row.EntityType == 3 && (fieldsAssocSettingsRow.OLAP_ENTITY_OWNER == CubeBuildingService.CubeAssignmentNonTimephased || fieldsAssocSettingsRow.OLAP_ENTITY_OWNER == CubeBuildingService.CubeAssignmentTimephased)) || (row.EntityType == 1 && (fieldsAssocSettingsRow.OLAP_ENTITY_OWNER == CubeBuildingService.CubeResourceNonTimephased || fieldsAssocSettingsRow.OLAP_ENTITY_OWNER == CubeBuildingService.CubeResourceTimephased)))
						{
							row.InCube = true;
						}
					}
					else if (fieldsAssocSettingsRow.OLAP_ROLE == 2 && ((row.EntityType == 0 && fieldsAssocSettingsRow.OLAP_ENTITY_OWNER == CubeBuildingService.CubeProjectNonTimephased) || (row.EntityType == 2 && fieldsAssocSettingsRow.OLAP_ENTITY_OWNER == CubeBuildingService.CubeTaskNonTimephased) || (row.EntityType == 3 && fieldsAssocSettingsRow.OLAP_ENTITY_OWNER == CubeBuildingService.CubeAssignmentNonTimephased) || (row.EntityType == 1 && fieldsAssocSettingsRow.OLAP_ENTITY_OWNER == CubeBuildingService.CubeResourceNonTimephased)))
					{
						row.InCube = true;
					}
				}
			}
			InitIntrinsicAttributes(olapDatabaseGuid, cubeSettingsDataSet, IsInCube: false);
			filterExpression = SelectFormatter.Select("IS_INTRINSIC", " 1 ");
			DataRow[] array2 = fieldsAssocSettingsDataSet.FieldsAssocSettings.Select(filterExpression);
			for (int j = 0; j < array2.Length; j++)
			{
				FieldsAssocSettingsDataSet.FieldsAssocSettingsRow fieldsAssocSettingsRow2 = (FieldsAssocSettingsDataSet.FieldsAssocSettingsRow)array2[j];
				foreach (CubeSettingsDataSet.CubeFieldSettingsRow row2 in cubeSettingsDataSet.CubeFieldSettings.Rows)
				{
					if (fieldsAssocSettingsRow2.FIELD_PROP_UID == row2.PROP_UID)
					{
						row2.InCube = true;
						break;
					}
				}
			}
			if (_context.Error.HasErrors)
			{
				_context.Dal.RollbackTransaction();
			}
			else
			{
				_context.Dal.CommitTransaction();
			}
		}
		catch (SqlException ex)
		{
			_context.Dal.RollbackTransaction();
			_context.Error.AddGeneralErrorTag(1987732853u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "rgPropUID", PSErrorID.CBSErrorReadingCubeFieldsSettings, "Error reading Cube Fields Settings", ex.Message);
			throw;
		}
		return cubeSettingsDataSet;
	}

	private void SuffixCustomFieldNameWithEntityName(CubeSettingsDataSet.CubeFieldSettingsDataTable customFieldsExposedAsDimensionTable)
	{
		Dictionary<Guid, string> locSuffixes = new Dictionary<Guid, string>();
		List<CubeSettingsDataSet.CubeFieldSettingsRow> list = new List<CubeSettingsDataSet.CubeFieldSettingsRow>();
		DataRow[] array = customFieldsExposedAsDimensionTable.Select(SelectFormatter.Select("OlapRole", ((byte)1).ToString()));
		for (int i = 0; i < array.Length; i++)
		{
			CubeSettingsDataSet.CubeFieldSettingsRow cubeFieldSettingsRow = (CubeSettingsDataSet.CubeFieldSettingsRow)array[i];
			string text = (string)cubeFieldSettingsRow["PROP_NAME"];
			string strA = ((Guid)cubeFieldSettingsRow["ENT_TYPE_UID"]).ToString(string.Empty, CultureInfo.InvariantCulture);
			if (string.Compare(strA, EntityCollection.Entities.AssignmentEntity.UniqueId, StringComparison.OrdinalIgnoreCase) == 0)
			{
				locSuffixes[(Guid)cubeFieldSettingsRow["PRIMARY_ENT_TYPE_UID"]] = string.Empty;
				list.Add(cubeFieldSettingsRow);
			}
			else
			{
				cubeFieldSettingsRow["PROP_NAME"] = m_cbsResource.GetLocalizedCustomFieldDimensionName((string)cubeFieldSettingsRow["ENT_NAME"], text);
			}
		}
		if (locSuffixes.Count <= 0)
		{
			return;
		}
		StringBuilder primaryEntityTypeUidCsv = new StringBuilder();
		locSuffixes.Apply(delegate(KeyValuePair<Guid, string> pair)
		{
			if (primaryEntityTypeUidCsv.Length > 0)
			{
				primaryEntityTypeUidCsv.Append(',');
			}
			primaryEntityTypeUidCsv.Append(pair.Key);
		});
		DataSet secondaryCustomFieldRdbNameSuffixes = _context.Dal.Reporting.ReportingMetadata.GetSecondaryCustomFieldRdbNameSuffixes(primaryEntityTypeUidCsv.ToString());
		secondaryCustomFieldRdbNameSuffixes.Tables[0].Rows.OfType<DataRow>().Apply(delegate(DataRow row)
		{
			locSuffixes[(Guid)row["PrimaryEntityTypeUid"]] = (string)row["CustomFieldNameSuffix"];
		});
		foreach (CubeSettingsDataSet.CubeFieldSettingsRow item in list)
		{
			string text2 = (string)item["PROP_NAME"] + locSuffixes[(Guid)item["PRIMARY_ENT_TYPE_UID"]];
			item["PROP_NAME"] = m_cbsResource.GetLocalizedCustomFieldDimensionName((string)item["ENT_NAME"], text2);
		}
	}

	private void SuffixAssignmentCustomFieldName(CubeSettingsDataSet.CubeFieldSettingsDataTable customFieldsExposedAsDimensionTable)
	{
		DataRow[] array = customFieldsExposedAsDimensionTable.Select(SelectFormatter.Select("EntityType", ((byte)3).ToString(), "OlapRole", ((byte)2).ToString()));
		for (int i = 0; i < array.Length; i++)
		{
			CubeSettingsDataSet.CubeFieldSettingsRow cubeFieldSettingsRow = (CubeSettingsDataSet.CubeFieldSettingsRow)array[i];
			string customFieldName = (string)cubeFieldSettingsRow["PROP_NAME"];
			Guid primaryEntityTypeUID = (Guid)cubeFieldSettingsRow["PRIMARY_ENT_TYPE_UID"];
			customFieldName = _context.Dal.Reporting.ReportingMetadata.GetSecondaryCustomFieldRdbName(primaryEntityTypeUID, customFieldName);
			cubeFieldSettingsRow["PROP_NAME"] = customFieldName;
		}
	}

	public virtual void UpdateCubeCalculatedMemberDefintion(CubeCalculatedMemberDataSet calculatedMembersDataset)
	{
		UpdateCubeCalculatedMemberDefinition(calculatedMembersDataset);
	}

	public virtual void UpdateCubeCalculatedMemberDefinition(CubeCalculatedMemberDataSet calculatedMembersDataset)
	{
		Guid defaultOlapDatabase = GetDefaultOlapDatabase();
		if (defaultOlapDatabase == Guid.Empty)
		{
			_context.Error.AddGeneralErrorTag(842495026u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "UpdateCubeCalculatedMemberDefinition failed", PSErrorID.CBSErrorReadingDefaultDatabase, "Default Olap database doesn't exist");
			return;
		}
		CubeSettingsDataSet cubeSettingsDataSet = new CubeSettingsDataSet();
		foreach (DataRow row in calculatedMembersDataset.CalculatedMembers.Rows)
		{
			if (row.RowState == DataRowState.Deleted)
			{
				CubeSettingsDataSet.CalculatedMembersRow calculatedMembersRow = cubeSettingsDataSet.CalculatedMembers.NewCalculatedMembersRow();
				calculatedMembersRow.UID = (Guid)row["UID", DataRowVersion.Original];
				calculatedMembersRow.CubeID = (int)row["CubeID", DataRowVersion.Original];
				calculatedMembersRow.MemberName = (string)row["MemberName", DataRowVersion.Original];
				calculatedMembersRow.MemberDefinition = (string)row["MemberDefinition", DataRowVersion.Original];
				calculatedMembersRow.IsEnabled = (bool)row["IsEnabled", DataRowVersion.Original];
				cubeSettingsDataSet.CalculatedMembers.AddCalculatedMembersRow(calculatedMembersRow);
			}
			else
			{
				cubeSettingsDataSet.CalculatedMembers.AddCalculatedMembersRow((Guid)row["UID"], (int)row["CubeID"], (string)row["MemberName"], (string)row["MemberDefinition"], (bool)row["IsEnabled"]);
			}
		}
		if (cubeSettingsDataSet.CalculatedMembers.Rows.Count > 0)
		{
			cubeSettingsDataSet.AcceptChanges();
		}
		foreach (CubeCalculatedMemberDataSet.CalculatedMembersRow row2 in calculatedMembersDataset.CalculatedMembers.Rows)
		{
			CubeSettingsDataSet.CalculatedMembersRow calculatedMembersRow3 = cubeSettingsDataSet.CalculatedMembers.FindByUID((Guid)row2["UID", (row2.RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Default]);
			if (calculatedMembersRow3 != null)
			{
				switch (row2.RowState)
				{
				case DataRowState.Added:
					calculatedMembersRow3.SetAdded();
					break;
				case DataRowState.Deleted:
					calculatedMembersRow3.Delete();
					break;
				case DataRowState.Modified:
					calculatedMembersRow3.SetModified();
					break;
				default:
					throw new CubeAdminException("CBS: UpdateCubeCalculatedMemberDefinition: Invalid RawState...");
				case DataRowState.Detached:
				case DataRowState.Unchanged:
					break;
				}
			}
		}
		UpdateCubeCalculatedMemberDefinition2(defaultOlapDatabase, cubeSettingsDataSet);
	}

	public virtual void UpdateCubeCalculatedMemberDefinition2(Guid olapDatabaseGuid, CubeSettingsDataSet calculatedMembersDataset)
	{
		try
		{
			_context.Dal.Operational.CubeAdmin.UpdateCubeCalculatedMemberDefinition(olapDatabaseGuid, calculatedMembersDataset);
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(946431075u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "UpdateCubeCalculatedMemberDefinition2 failed", PSErrorID.CBSUpdateCubeCalculatedMeasureDefintionError, ex.Message);
			_context.Error.SendTraceTag(947091312u, ULSCat.msoulscat_PS_ProjectCubeBuilding, ULSTraceLevel.Medium, "[CBS] UpdateCubeCalculatedMemberDefinition2 failed with exception: {0}", ex);
		}
	}

	public virtual void UpdateCubeFieldSettingForDimension(Guid[] Dim_Project_PropUID_Add, Guid[] Dim_Project_PropUID_Del, Guid[] Dim_Resource_PropUID_Add, Guid[] Dim_Resource_PropUID_Del, Guid[] Dim_Task_PropUID_Add, Guid[] Dim_Task_PropUID_Del, Guid[] Dim_Assignment_PropUID_Add, Guid[] Dim_Assignment_PropUID_Del)
	{
		Guid defaultOlapDatabase = GetDefaultOlapDatabase();
		if (defaultOlapDatabase == Guid.Empty)
		{
			_context.Error.AddGeneralErrorTag(842495027u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "UpdateCubeFieldSettingForDimension failed", PSErrorID.CBSErrorReadingDefaultDatabase, "Default Olap database doesn't exist");
			return;
		}
		CubeSettingsDataSet cubeSettingsDataSet = ReadOlapDatabaseSetting(defaultOlapDatabase);
		if (!_context.Error.HasErrors)
		{
			cubeSettingsDataSet = SetCubeFieldsSettingsFromListForDimension(defaultOlapDatabase, cubeSettingsDataSet, Dim_Project_PropUID_Add, Dim_Project_PropUID_Del, Dim_Resource_PropUID_Add, Dim_Resource_PropUID_Del, Dim_Task_PropUID_Add, Dim_Task_PropUID_Del, Dim_Assignment_PropUID_Add, Dim_Assignment_PropUID_Del);
			UpdateCubeFieldSettingForDimensionInternal(defaultOlapDatabase, cubeSettingsDataSet);
		}
	}

	internal CubeSettingsDataSet SetCubeFieldsSettingsFromListForDimension(Guid olapDatabaseGuid, CubeSettingsDataSet cubeSettingsDataSet, Guid[] Dim_Project_PropUID_Add, Guid[] Dim_Project_PropUID_Del, Guid[] Dim_Resource_PropUID_Add, Guid[] Dim_Resource_PropUID_Del, Guid[] Dim_Task_PropUID_Add, Guid[] Dim_Task_PropUID_Del, Guid[] Dim_Assignment_PropUID_Add, Guid[] Dim_Assignment_PropUID_Del)
	{
		CubeSettingsDataSet cubeFieldSettingsDataSetFrom = _context.Dal.Operational.CubeAdmin.SetCubeFieldsSettingsFromListForDimension(olapDatabaseGuid, Dim_Project_PropUID_Add, Dim_Project_PropUID_Del, Dim_Resource_PropUID_Add, Dim_Resource_PropUID_Del, Dim_Task_PropUID_Add, Dim_Task_PropUID_Del, Dim_Assignment_PropUID_Add, Dim_Assignment_PropUID_Del, cubeSettingsDataSet);
		string filterExpression = SelectFormatter.Select("OlapRole", ((byte)1).ToString(), "IsIntrinsic", " 0 ");
		DataRow[] array = cubeSettingsDataSet.CubeFieldSettings.Select(filterExpression);
		DataRow[] array2 = array;
		foreach (DataRow row in array2)
		{
			cubeSettingsDataSet.CubeFieldSettings.Rows.Remove(row);
		}
		CopyCubeFieldsSettingsDataSet(cubeFieldSettingsDataSetFrom, cubeSettingsDataSet);
		return cubeSettingsDataSet;
	}

	public virtual void UpdateCubeFieldSettingForMeasure(Guid[] Measure_Project_PropUID_Add, Guid[] Measure_Project_PropUID_Del, Guid[] Measure_Resource_PropUID_Add, Guid[] Measure_Resource_PropUID_Del, Guid[] Measure_Task_PropUID_Add, Guid[] Measure_Task_PropUID_Del, Guid[] Measure_Assignment_PropUID_Add, Guid[] Measure_Assignment_PropUID_Del)
	{
		Hashtable attributeUidHashTable = null;
		Guid defaultOlapDatabase = GetDefaultOlapDatabase();
		if (defaultOlapDatabase == Guid.Empty)
		{
			_context.Error.AddGeneralErrorTag(842495033u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "UpdateCubeFieldSettingForMeasure failed", PSErrorID.CBSErrorReadingDefaultDatabase, "Default Olap database doesn't exist");
			return;
		}
		CubeSettingsDataSet cubeSettingsDataSet = ReadOlapDatabaseSetting(defaultOlapDatabase);
		if (!_context.Error.HasErrors)
		{
			cubeSettingsDataSet = SetCubeFieldsSettingsFromListForMeasure(defaultOlapDatabase, cubeSettingsDataSet, Measure_Project_PropUID_Add, Measure_Project_PropUID_Del, Measure_Resource_PropUID_Add, Measure_Resource_PropUID_Del, Measure_Task_PropUID_Add, Measure_Task_PropUID_Del, Measure_Assignment_PropUID_Add, Measure_Assignment_PropUID_Del);
			_context.Dal.Operational.CubeAdmin.UpdateCubeFieldSettingForMeasure(defaultOlapDatabase, cubeSettingsDataSet, PlatformContextUtility.GetCurrentDateTime(_context));
		}
		if (!_context.Error.HasErrors)
		{
			Reporting reporting = new Reporting(_context);
			reporting.AttributeReportingSettingsChanged(defaultOlapDatabase, attributeUidHashTable);
		}
	}

	internal CubeSettingsDataSet SetCubeFieldsSettingsFromListForMeasure(Guid olapDatabaseGuid, CubeSettingsDataSet cubeSettingsDataSet, Guid[] Measure_Project_PropUID_Add, Guid[] Measure_Project_PropUID_Del, Guid[] Measure_Resource_PropUID_Add, Guid[] Measure_Resource_PropUID_Del, Guid[] Measure_Task_PropUID_Add, Guid[] Measure_Task_PropUID_Del, Guid[] Measure_Assignment_PropUID_Add, Guid[] Measure_Assignment_PropUID_Del)
	{
		CubeSettingsDataSet cubeFieldSettingsDataSetFrom = _context.Dal.Operational.CubeAdmin.SetCubeFieldsSettingsFromListForMeasure(olapDatabaseGuid, Measure_Project_PropUID_Add, Measure_Project_PropUID_Del, Measure_Resource_PropUID_Add, Measure_Resource_PropUID_Del, Measure_Task_PropUID_Add, Measure_Task_PropUID_Del, Measure_Assignment_PropUID_Add, Measure_Assignment_PropUID_Del, cubeSettingsDataSet);
		string filterExpression = SelectFormatter.Select("OlapRole", ((byte)2).ToString(), "IsIntrinsic", " 0 ");
		DataRow[] array = cubeSettingsDataSet.CubeFieldSettings.Select(filterExpression);
		DataRow[] array2 = array;
		foreach (DataRow row in array2)
		{
			cubeSettingsDataSet.CubeFieldSettings.Rows.Remove(row);
		}
		CopyCubeFieldsSettingsDataSet(cubeFieldSettingsDataSetFrom, cubeSettingsDataSet);
		return cubeSettingsDataSet;
	}

	internal static void CopyCubeFieldsSettingsDataSet(CubeSettingsDataSet cubeFieldSettingsDataSetFrom, CubeSettingsDataSet cubeFieldSettingsDataSetTo)
	{
		foreach (CubeSettingsDataSet.CubeFieldSettingsRow row in cubeFieldSettingsDataSetFrom.CubeFieldSettings.Rows)
		{
			cubeFieldSettingsDataSetTo.CubeFieldSettings.ImportRow(row);
		}
	}

	public virtual CubeCalculatedMemberDataSet ReadCalculatedMemberDefinitions()
	{
		CubeSettingsDataSet cubeSettingsDataSet = null;
		CubeCalculatedMemberDataSet cubeCalculatedMemberDataSet = new CubeCalculatedMemberDataSet();
		Guid defaultOlapDatabase = GetDefaultOlapDatabase();
		if (defaultOlapDatabase == Guid.Empty)
		{
			_context.Error.AddGeneralErrorTag(842495073u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "ReadCalculatedMemberDefinitions failed", PSErrorID.CBSErrorReadingDefaultDatabase, "Default Olap database doesn't exist");
			return null;
		}
		cubeSettingsDataSet = ReadCalculatedMemberDefinitions2(defaultOlapDatabase);
		if (cubeSettingsDataSet != null)
		{
			foreach (CubeSettingsDataSet.CalculatedMembersRow row in cubeSettingsDataSet.CalculatedMembers.Rows)
			{
				cubeCalculatedMemberDataSet.CalculatedMembers.ImportRow(row);
			}
		}
		return cubeCalculatedMemberDataSet;
	}

	public virtual CubeSettingsDataSet ReadCalculatedMemberDefinitions2(Guid olapDatabaseGuid)
	{
		CubeSettingsDataSet cubeSettingsDataSet = null;
		DAL dal = _context.Dal;
		return dal.Operational.CubeAdmin.GetCalculatedMembers(olapDatabaseGuid);
	}

	public DataSet GetASCubeSetting()
	{
		DataSet dataSet = null;
		DAL dal = _context.Dal;
		Guid defaultOlapDatabase = GetDefaultOlapDatabase();
		if (defaultOlapDatabase == Guid.Empty)
		{
			_context.Error.AddGeneralErrorTag(842495075u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "GetASCubeSetting failed", PSErrorID.CBSErrorReadingDefaultDatabase, "Default Olap database doesn't exist");
			return null;
		}
		return dal.Operational.CubeAdmin.ReadOlapDatabaseSetting(defaultOlapDatabase);
	}

	public CubeSettingsDataSet ReadOlapDatabaseSettingList()
	{
		CubeSettingsDataSet result = null;
		try
		{
			DAL dal = _context.Dal;
			result = dal.Operational.CubeAdmin.ReadOlapDatabaseSettingList();
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(1919641714u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "Reading database list setting has failed", PSErrorID.CBSOlapDatabaseReadSettingListFailed, ex.Message);
		}
		return result;
	}

	public CubeSettingsDataSet ReadOlapDatabaseSetting(Guid olapDatabaseGuid)
	{
		CubeSettingsDataSet cubeSettingsDataSet = null;
		try
		{
			DAL dal = _context.Dal;
			cubeSettingsDataSet = dal.Operational.CubeAdmin.ReadOlapDatabaseSetting(olapDatabaseGuid);
			CubeSettingsDataSet cubeSettingsDataSet2 = ReadCalculatedMemberDefinitions2(olapDatabaseGuid);
			if (cubeSettingsDataSet2 != null)
			{
				foreach (CubeSettingsDataSet.CalculatedMembersRow row3 in cubeSettingsDataSet2.CalculatedMembers.Rows)
				{
					cubeSettingsDataSet.CalculatedMembers.ImportRow(row3);
				}
			}
			CubeSettingsDataSet cubeSettingsDataSet3 = ReadCubeFieldSettings2(olapDatabaseGuid);
			if (cubeSettingsDataSet3 != null)
			{
				CopyCubeFieldsSettingsDataSet(cubeSettingsDataSet3, cubeSettingsDataSet);
			}
			CubeSettingsDataSet cubeSettingsDataSet4 = ReadOlapDatabaseAssocDepartments(olapDatabaseGuid);
			if (cubeSettingsDataSet4 != null)
			{
				foreach (CubeSettingsDataSet.DepartmentsRow department in cubeSettingsDataSet4.Departments)
				{
					cubeSettingsDataSet.Departments.ImportRow(department);
				}
			}
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(1919641715u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "Reading a database setting has failed", PSErrorID.CBSOlapDatabaseReadSettingFailed, ex.Message);
		}
		return cubeSettingsDataSet;
	}

	private static void EnsureQueryResult(int OlapErr, string FunctionName)
	{
		if (OlapErr <= 0)
		{
			switch ((CubeStatus.OlapDatabaseErrorReturn)OlapErr)
			{
			case CubeStatus.OlapDatabaseErrorReturn.OlapDbIsDefault:
				throw new CubeAdminException("CBS: " + FunctionName + ": Can't delete the current default Olap database.");
			case CubeStatus.OlapDatabaseErrorReturn.InvalidParams:
				throw new CubeAdminException("CBS: " + FunctionName + ": Invalid Guid.");
			case CubeStatus.OlapDatabaseErrorReturn.ErrorOccured:
				throw new CubeAdminException("CBS: " + FunctionName + ": Error occurred while calling the sql procedure.");
			case CubeStatus.OlapDatabaseErrorReturn.OlapDbDoesNotExist:
				throw new CubeAdminException("CBS: " + FunctionName + ": Olap database does not exist.");
			default:
				throw new CubeAdminException("CBS: " + FunctionName + ": Unidentified error occurred while calling the sql procedure.");
			case CubeStatus.OlapDatabaseErrorReturn.Success:
				break;
			}
		}
	}

	public void DeleteOlapDatabaseSetting(Guid olapDatabaseGuid)
	{
		_context.Dal.BeginTransaction();
		try
		{
			DAL dal = _context.Dal;
			int olapErr = dal.Operational.CubeAdmin.DeleteOlapDatabaseSetting(olapDatabaseGuid);
			EnsureQueryResult(olapErr, "DeleteOlapDatabaseSetting");
			DeleteReportingOlapDatabaseSettings(olapDatabaseGuid);
			_context.Dal.CommitTransaction();
		}
		catch (Exception ex)
		{
			_context.Dal.RollbackTransaction();
			_context.Error.AddGeneralErrorTag(1919641716u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "Removing a database from the list has failed", PSErrorID.CBSDeleteOlapDatabaseSetting, ex.Message);
		}
	}

	public void DeleteReportingOlapDatabaseSettings(Guid olapDatabaseGuid)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		ReportingMetadataDal reportingMetadata = _context.Dal.Reporting.ReportingMetadata;
		try
		{
			_context.Dal.BeginTransaction();
			reportingMetadata.DeleteDynamicOlapViews(olapDatabaseGuid);
			reportingMetadata.DeleteAssociationOlapSettings(olapDatabaseGuid);
			reportingMetadata.DeleteOlapDatabaseSettings(olapDatabaseGuid);
			_context.Dal.CommitTransaction();
		}
		catch (Exception ex)
		{
			try
			{
				_context.Dal.RollbackTransaction();
			}
			catch (Exception)
			{
			}
			_context.Error.SendTraceTag(846556282u, ULSCat.msoulscat_PS_ProjectCubeBuilding, ULSTraceLevel.Medium, "[CBS] Unable to delete the Olap views for Olap database {0}. Error: {1}", olapDatabaseGuid.ToString(string.Empty, CultureInfo.InvariantCulture), ex);
			throw new ReportException(string.Format("Unable to delete the Olap views for Olap database '{0)'", olapDatabaseGuid.ToString(string.Empty, CultureInfo.InvariantCulture)), ex);
		}
	}

	public void DeleteReportingOlapDatabaseDynamicViews(Guid olapDatabaseGuid)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		ReportingMetadataDal reportingMetadata = _context.Dal.Reporting.ReportingMetadata;
		try
		{
			_context.Dal.BeginTransaction();
			reportingMetadata.DeleteDynamicOlapViews(olapDatabaseGuid);
			_context.Dal.CommitTransaction();
		}
		catch (Exception ex)
		{
			try
			{
				_context.Dal.RollbackTransaction();
			}
			catch (Exception)
			{
			}
			_context.Error.SendTraceTag(3515485u, ULSCat.msoulscat_PS_ProjectCubeBuilding, ULSTraceLevel.Medium, "[CBS] Unable to delete the Olap views for Olap database {0}. Error: {1}", olapDatabaseGuid.ToString(string.Empty, CultureInfo.InvariantCulture), ex);
			throw new ReportException(string.Format("Unable to delete the Olap views for Olap database '{0)'", olapDatabaseGuid.ToString(string.Empty, CultureInfo.InvariantCulture)), ex);
		}
	}

	public Guid GetDefaultOlapDatabase()
	{
		Guid empty = Guid.Empty;
		try
		{
			DAL dal = _context.Dal;
			return dal.Operational.CubeAdmin.GetDefaultOlapDatabase();
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(1987732854u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "Getting the default database has failed", PSErrorID.CBSGetDefaultOlapDatabase, ex.Message);
			return Guid.Empty;
		}
	}

	public void SetDefaultOlapDatabase(Guid olapDatabaseGuid)
	{
		_context.Dal.BeginTransaction();
		try
		{
			DAL dal = _context.Dal;
			int olapErr = dal.Operational.CubeAdmin.SetDefaultOlapDatabase(olapDatabaseGuid);
			EnsureQueryResult(olapErr, "SetDefaultOlapDatabase");
			_context.Dal.CommitTransaction();
		}
		catch (Exception ex)
		{
			_context.Dal.RollbackTransaction();
			_context.Error.AddGeneralErrorTag(1919641718u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "Setting the default database has failed", PSErrorID.CBSSetDefaultOlapDatabase, ex.Message);
		}
	}

	private void SetTimerJob(Guid olapDatabaseGuid, bool fDeleteTimerJob)
	{
		CubeSettingsDataSet cubeSettingsDataSet = ReadOlapDatabaseSetting(olapDatabaseGuid);
		CubeSettingsDataSet.CubeSettingsRow cubeSettingsRow = cubeSettingsDataSet.CubeSettings[0];
		if (cubeSettingsRow.WADMIN_UPDATE_RECUR != 1)
		{
			_context.Dal.Operational.CubeAdmin.UpdateOlapDatabaseSetting(olapDatabaseGuid, cubeSettingsRow.WADMIN_CUBE_OLAP_SERVER, cubeSettingsRow.WADMIN_CUBE_NAME, cubeSettingsRow.WADMIN_CUBE_DESCRIPTION, cubeSettingsRow.WADMIN_CUBE_EXTRANET_OLAP_SERVER, cubeSettingsRow.WADMIN_CUBE_DATE_RANGE, cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_PAST_NUM, cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_PAST_UNIT, cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_NEXT_NUM, cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_NEXT_UNIT, cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_FROM, cubeSettingsRow.WADMIN_CUBE_DATE_RANGE_TO, cubeSettingsRow.WADMIN_UPDATE_RECUR, cubeSettingsRow.WADMIN_UPDATE_FREQ_EVERY, cubeSettingsRow.WADMIN_UPDATE_FREQ_UNIT, cubeSettingsRow.WADMIN_IS_DATABASE_ENABLED, cubeSettingsRow.WADMIN_IS_DATABASE_DEFAULT, cubeSettingsRow.WADMIN_IS_INACTIVETASKS_ENABLED, cubeSettingsRow.WADMIN_UPDATE_FREQ_START_DATE, cubeSettingsRow.WADMIN_UPDATE_FREQ_START_TIME, Guid.Empty);
		}
	}

	public void SetOlapDatabaseEnabled(Guid olapDatabaseGuid, bool isEnabled)
	{
		_context.Dal.BeginTransaction();
		try
		{
			DAL dal = _context.Dal;
			int olapErr = dal.Operational.CubeAdmin.SetOlapDatabaseEnabled(olapDatabaseGuid, isEnabled);
			EnsureQueryResult(olapErr, "SetOlapDatabaseEnabled");
			SetTimerJob(olapDatabaseGuid, !isEnabled);
			_context.Dal.CommitTransaction();
		}
		catch (Exception ex)
		{
			_context.Dal.RollbackTransaction();
			_context.Error.AddGeneralErrorTag(1919641719u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "Setting the database to be enabled has failed", PSErrorID.CBSSetOlapDatabaseEnabled, "", ex.Message);
		}
	}

	internal void DeletePriorRunStatusNoResult(Guid cubeGuid)
	{
		_context.Dal.Operational.CubeAdmin.DeletePriorRunStatus(cubeGuid);
	}

	internal void DeleteAllStatusNoResult(Guid cubeGuid)
	{
		_context.Dal.Operational.CubeAdmin.DeleteAllStatus(cubeGuid);
	}

	public DataSet GetCubeBuildStatus(Guid cubeGuid)
	{
		DataSet dataSet = null;
		DAL dal = _context.Dal;
		return dal.Operational.CubeAdmin.GetCubeBuildStatus(cubeGuid);
	}

	public DataSet GetLastStatus(Guid cubeGuid)
	{
		DataSet dataSet = null;
		DAL dal = _context.Dal;
		return dal.Operational.CubeAdmin.GetLastStatus(cubeGuid);
	}

	public DataSet GetTimeRange(Guid cubeGuid)
	{
		DataSet dataSet = null;
		DAL dal = _context.Dal;
		return dal.Operational.CubeAdmin.GetTimeRange(cubeGuid);
	}

	internal void InsertStatusNoResult(Guid cubeGuid, int msgType, string msgText, int msgGroup, int messageLevel)
	{
		DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
		_context.Dal.Operational.CubeAdmin.InsertStatus(cubeGuid, msgType, msgText, msgGroup, currentDateTime, messageLevel);
	}

	internal void MarkStatusStageEnd(Guid cubeGuid, CubeStatus.BuildStage buildStage, DateTime msgEnd)
	{
		_context.Dal.Operational.CubeAdmin.SetEndTime(cubeGuid, (int)buildStage, msgEnd);
	}

	internal void UpdateOlapDatabaseAssocFields(Guid olapDatabaseGuid, FieldsAssocSettingsDataSet fieldsAssocSettingsDataSet)
	{
		if (olapDatabaseGuid == Guid.Empty)
		{
			throw new CubeAdminException("UpdateOlapDatabaseAssocFields failed: Invalid OlapDatabaseUID");
		}
		DAL dal = _context.Dal;
		Hashtable hashtable = new Hashtable();
		DataSet dataSet = dal.CustomField.AcquireNextRevisionCounter(PSDBUtility.GuidArrayToCommaDelimitedString(hashtable));
		DataTable dataTable = dataSet.Tables[0];
		dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns[0] };
		dal.BeginTransaction();
		try
		{
			_context.Dal.Operational.CubeAdmin.InsertOlapDatabaseAssocFieldsSettings(olapDatabaseGuid, fieldsAssocSettingsDataSet);
			if (dal.Context.Error.HasErrors)
			{
				dal.RollbackTransaction();
				return;
			}
			dal.CommitTransaction();
			List<Guid> list = new List<Guid>();
			foreach (FieldsAssocSettingsDataSet.FieldsAssocSettingsRow row in fieldsAssocSettingsDataSet.FieldsAssocSettings.Rows)
			{
				list.Add(row.FIELD_PROP_UID);
			}
			RevisionCounters.AddGuidsToHashTable(hashtable, list.ToArray());
			Reporting reporting = new Reporting(_context);
			reporting.AttributeReportingSettingsChanged(olapDatabaseGuid, hashtable);
		}
		catch (Exception ex)
		{
			dal.RollbackTransaction();
			_context.Error.AddGeneralErrorTag(2020304228u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "Setting Olap Database Custom fields settings has failed", PSErrorID.CBSOlapDatabaseAssocFieldsSettings, olapDatabaseGuid.ToString(string.Empty, CultureInfo.InvariantCulture), ex.Message);
		}
	}

	internal FieldsAssocSettingsDataSet ReadOlapDatabaseAssocFields(Guid olapDatabaseGuid)
	{
		FieldsAssocSettingsDataSet result = null;
		DAL dal = _context.Dal;
		dal.BeginTransaction();
		try
		{
			result = dal.Operational.CubeAdmin.ReadOlapDatabaseAssocFieldsSettings(olapDatabaseGuid);
			dal.CommitTransaction();
		}
		catch (Exception ex)
		{
			dal.RollbackTransaction();
			_context.Error.AddGeneralErrorTag(2020304230u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "Reading the Olap Database Custom fields settings has failed", PSErrorID.CBSOlapDatabaseAssocFieldsSettings, olapDatabaseGuid.ToString(string.Empty, CultureInfo.InvariantCulture), ex.Message);
		}
		return result;
	}

	internal CubeSettingsDataSet SetCubeFieldsSettingsFromListForGroupMeasure(Guid olapDatabaseGuid, BuiltInFieldsGroup[] fieldsGrouping, CubeSettingsDataSet cubesettingsCurrent)
	{
		bool[] array = new bool[15];
		try
		{
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = false;
			}
			foreach (BuiltInFieldsGroup builtInFieldsGroup in fieldsGrouping)
			{
				array[(int)builtInFieldsGroup] = true;
			}
			string filterExpression = SelectFormatter.Select("IsIntrinsic", " 1 ", "OlapRole", ((byte)2).ToString());
			DataRow[] array2 = cubesettingsCurrent.CubeFieldSettings.Select(filterExpression);
			for (int k = 0; k < array2.Length; k++)
			{
				CubeSettingsDataSet.CubeFieldSettingsRow cubeFieldSettingsRow = (CubeSettingsDataSet.CubeFieldSettingsRow)array2[k];
				if (cubeFieldSettingsRow.PROP_TYPE == 0)
				{
					cubeFieldSettingsRow.InCube = false;
				}
				else if (cubeFieldSettingsRow.PROP_TYPE != 2 && cubeFieldSettingsRow.PROP_TYPE != 3 && cubeFieldSettingsRow.PROP_TYPE != 4)
				{
					if (cubeFieldSettingsRow.PROP_ID == -1)
					{
						cubeFieldSettingsRow.InCube = true;
					}
					else if (cubeFieldSettingsRow.PROP_ID < 15 && array[cubeFieldSettingsRow.PROP_ID])
					{
						cubeFieldSettingsRow.InCube = true;
					}
					else
					{
						cubeFieldSettingsRow.InCube = false;
					}
				}
				else if ((cubeFieldSettingsRow.PROP_TYPE == 3 && array[11]) || (cubeFieldSettingsRow.PROP_TYPE == 2 && array[13]) || (cubeFieldSettingsRow.PROP_TYPE == 4 && array[12]))
				{
					if (cubeFieldSettingsRow.PROP_ID == -1)
					{
						cubeFieldSettingsRow.InCube = true;
						continue;
					}
					if (cubeFieldSettingsRow.PROP_ID >= 15)
					{
						cubeFieldSettingsRow.InCube = false;
						throw new CubeAdminException("SetCubeFieldsSettingsFromListForGroupMeasure: Invalid entry; shouldn't reach this case");
					}
					if (array[cubeFieldSettingsRow.PROP_ID])
					{
						cubeFieldSettingsRow.InCube = true;
					}
					else
					{
						cubeFieldSettingsRow.InCube = false;
					}
				}
				else
				{
					cubeFieldSettingsRow.InCube = false;
				}
			}
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(862336874u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "Function SetCubeFieldsSettingsFromListForGroupMeasure has failed", PSErrorID.CBSSetCubeFieldsSettingsFromListForGroupMeasureFailed, ex.Message);
		}
		return cubesettingsCurrent;
	}

	private void UpdateCubeFieldSettingForDimensionInternal(Guid olapDatabaseUid, CubeSettingsDataSet cubeSettingsDataSet)
	{
		DAL dal = _context.Dal;
		bool flag = true;
		if (olapDatabaseUid == Guid.Empty)
		{
			throw new ArgumentNullException("UpdateCubeFieldSettingForDimension failed: Invalid OlapDatabaseUID");
		}
		Hashtable hashtable = new Hashtable();
		DataSet dataSet = dal.CustomField.AcquireNextRevisionCounter(PSDBUtility.GuidArrayToCommaDelimitedString(hashtable));
		DataTable dataTable = dataSet.Tables[0];
		dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns[0] };
		dal.BeginTransaction();
		try
		{
			List<AttributeOwnerPair> list = new List<AttributeOwnerPair>();
			List<AttributeOwnerPair> list2 = new List<AttributeOwnerPair>();
			FieldsAssocSettingsDataSet fieldsAssocSettingsDataSet = new FieldsAssocSettingsDataSet();
			FieldsAssocSettingsDataSet.FieldsAssocSettingsDataTable fieldsAssocSettings = fieldsAssocSettingsDataSet.FieldsAssocSettings;
			List<Guid> list3 = new List<Guid>();
			string filterExpression = "IsIntrinsic = 0 AND OlapRole = " + (byte)1;
			DataRow[] array = cubeSettingsDataSet.CubeFieldSettings.Select(filterExpression);
			for (int i = 0; i < array.Length; i++)
			{
				CubeSettingsDataSet.CubeFieldSettingsRow cubeFieldSettingsRow = (CubeSettingsDataSet.CubeFieldSettingsRow)array[i];
				Guid pROP_UID = cubeFieldSettingsRow.PROP_UID;
				list3.Add(pROP_UID);
				int revCount = 0;
				DataRow dataRow = dataTable.Rows.Find(pROP_UID);
				if (dataRow != null)
				{
					revCount = (int)dataRow[1];
				}
				if (cubeFieldSettingsRow.InCube)
				{
					dal.Operational.CustomField.GetOlapValidationInfo(pROP_UID, out var parentEntityTypeGuid, out var primaryEntityTypeUID, out var customFieldName);
					CBS_CFNames cBS_CFNames = dal.Reporting.ReportingMetadata.ValidateCustomFieldNameAsOlapDimension(pROP_UID, parentEntityTypeGuid, primaryEntityTypeUID, customFieldName);
					if (cBS_CFNames != CBS_CFNames.None)
					{
						flag = false;
						string entityName = Utils.GetEntityName(parentEntityTypeGuid);
						string entityName2 = Utils.GetEntityName(primaryEntityTypeUID);
						_context.Error.SendTraceTag(1061640u, ULSCat.msoulscat_PS_ProjectCubeBuilding, ULSTraceLevel.Medium, "[CBS] Custom field name validation for Olap dimension failed. Custom field UID: '{0}', Parent entity: {1}. Primary entity: {2}. Result: '{3}'", pROP_UID, entityName, entityName2, cBS_CFNames.ToString());
						_context.Error.AddArrayItemErrorTag(1061641u, ULSCat.msoulscat_PS_ProjectCubeBuilding, pROP_UID, "rgPropUID", PSErrorID.CBSCustomFieldCannotBeAddedAsDimension, pROP_UID);
						break;
					}
					switch (cubeFieldSettingsRow.EntityType)
					{
					case 0:
						list.Add(new AttributeOwnerPair(pROP_UID, CubeBuildingService.CubeProjectNonTimephased));
						break;
					case 1:
						list.Add(new AttributeOwnerPair(pROP_UID, CubeBuildingService.CubeResourceNonTimephased));
						list.Add(new AttributeOwnerPair(pROP_UID, CubeBuildingService.CubeResourceTimephased));
						break;
					case 2:
						list.Add(new AttributeOwnerPair(pROP_UID, CubeBuildingService.CubeTaskNonTimephased));
						break;
					case 3:
						list.Add(new AttributeOwnerPair(pROP_UID, CubeBuildingService.CubeAssignmentNonTimephased));
						list.Add(new AttributeOwnerPair(pROP_UID, CubeBuildingService.CubeAssignmentTimephased));
						break;
					}
					UpdateDimensionMaskForCustomFieldInternal(pROP_UID, cubeFieldSettingsRow.EntityType, inCube: true, revCount);
				}
				else
				{
					switch (cubeFieldSettingsRow.EntityType)
					{
					case 0:
						list2.Add(new AttributeOwnerPair(pROP_UID, CubeBuildingService.CubeProjectNonTimephased));
						break;
					case 1:
						list2.Add(new AttributeOwnerPair(pROP_UID, CubeBuildingService.CubeResourceNonTimephased));
						list2.Add(new AttributeOwnerPair(pROP_UID, CubeBuildingService.CubeResourceTimephased));
						break;
					case 2:
						list2.Add(new AttributeOwnerPair(pROP_UID, CubeBuildingService.CubeTaskNonTimephased));
						break;
					case 3:
						list2.Add(new AttributeOwnerPair(pROP_UID, CubeBuildingService.CubeAssignmentNonTimephased));
						list2.Add(new AttributeOwnerPair(pROP_UID, CubeBuildingService.CubeAssignmentTimephased));
						break;
					}
					UpdateDimensionMaskForCustomFieldInternal(pROP_UID, cubeFieldSettingsRow.EntityType, inCube: false, revCount);
				}
			}
			if (!flag)
			{
				return;
			}
			FieldsAssocSettingsDataSet fieldsAssocSettingsDataSet2 = dal.Operational.CubeAdmin.ReadOlapDatabaseAssocFieldsSettings(olapDatabaseUid);
			foreach (AttributeOwnerPair item in list2)
			{
				if (fieldsAssocSettingsDataSet2.FieldsAssocSettings.FindByOLAP_DATABASE_UIDFIELD_PROP_UIDOLAP_ROLEOLAP_ENTITY_OWNER(olapDatabaseUid, item.AttributeUid, 1, item.OlapEntityOwner) != null)
				{
					dal.Operational.CubeAdmin.DeleteOlapDatabaseAssocFieldsSetting(olapDatabaseUid, item.AttributeUid, item.OlapEntityOwner, AttributeOlapRole.Dimension);
				}
			}
			DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
			foreach (AttributeOwnerPair item2 in list)
			{
				if (fieldsAssocSettingsDataSet2.FieldsAssocSettings.FindByOLAP_DATABASE_UIDFIELD_PROP_UIDOLAP_ROLEOLAP_ENTITY_OWNER(olapDatabaseUid, item2.AttributeUid, 1, item2.OlapEntityOwner) == null)
				{
					fieldsAssocSettings.AddFieldsAssocSettingsRow(olapDatabaseUid, item2.AttributeUid, IS_INTRINSIC: false, 1, item2.OlapEntityOwner, currentDateTime, currentDateTime);
				}
			}
			dal.Operational.CubeAdmin.InsertOlapDatabaseAssocFields(olapDatabaseUid, fieldsAssocSettingsDataSet);
			if (_context.Error.HasErrors)
			{
				dal.RollbackTransaction();
				return;
			}
			dal.CommitTransaction();
			RevisionCounters.AddGuidsToHashTable(hashtable, list3.ToArray());
			Reporting reporting = new Reporting(_context);
			reporting.AttributeReportingSettingsChanged(olapDatabaseUid, hashtable);
		}
		catch (Exception)
		{
			dal.RollbackTransaction();
			throw;
		}
	}

	private void UpdateDimensionMaskForCustomFieldInternal(Guid guid, int cType, bool inCube, int revCount)
	{
		if (guid == Guid.Empty)
		{
			throw new ArgumentNullException("guid");
		}
		if (!_context.Dal.Operational.CubeAdmin.UpdateDimensionMaskForCustomField(guid, cType, inCube, revCount))
		{
			_context.Error.AddArrayItemErrorTag(1061642u, ULSCat.msoulscat_PS_ProjectCubeBuilding, guid, "rgPropUID", PSErrorID.CBSCustomFieldCannotBeAddedAsDimension, guid);
		}
	}
}
