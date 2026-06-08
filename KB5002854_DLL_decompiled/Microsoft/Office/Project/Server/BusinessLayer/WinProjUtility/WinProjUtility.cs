using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Win32;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class WinProjUtility
{
	private const ushort s_cal_units_per_minute = 10;

	private const ushort s_secs_per_cal_unit = 6;

	public static readonly Tuple<Guid, ContainerID>[] LocalCustomFieldMetadataParameters = new Tuple<Guid, ContainerID>[5]
	{
		new Tuple<Guid, ContainerID>(WinProjConsts.TaskEntityTypeGuid, ContainerID.Assignment),
		new Tuple<Guid, ContainerID>(WinProjConsts.ResourceEntityTypeGuid, ContainerID.Assignment),
		new Tuple<Guid, ContainerID>(WinProjConsts.ResourceEntityTypeGuid, ContainerID.Resource),
		new Tuple<Guid, ContainerID>(WinProjConsts.TaskEntityTypeGuid, ContainerID.Task),
		new Tuple<Guid, ContainerID>(WinProjConsts.ProjectEntityTypeGuid, ContainerID.Project)
	};

	public static readonly Tuple<Guid, ContainerID>[] EnterpriseCustomFieldMetadataParameters = new Tuple<Guid, ContainerID>[7]
	{
		new Tuple<Guid, ContainerID>(WinProjConsts.TaskEntityTypeGuid, ContainerID.Assignment),
		new Tuple<Guid, ContainerID>(WinProjConsts.ResourceEntityTypeGuid, ContainerID.Assignment),
		new Tuple<Guid, ContainerID>(WinProjConsts.EntResourceEntityTypeGuid, ContainerID.Assignment),
		new Tuple<Guid, ContainerID>(WinProjConsts.ResourceEntityTypeGuid, ContainerID.Resource),
		new Tuple<Guid, ContainerID>(WinProjConsts.EntResourceEntityTypeGuid, ContainerID.Resource),
		new Tuple<Guid, ContainerID>(WinProjConsts.TaskEntityTypeGuid, ContainerID.Task),
		new Tuple<Guid, ContainerID>(WinProjConsts.ProjectEntityTypeGuid, ContainerID.Project)
	};

	private static readonly DateTime ZeroDate = new DateTime(1983, 12, 31, 0, 0, 0);

	internal static int GetByteCountForBoolValues(int[] pids)
	{
		if (pids == null || 0 >= pids.Length)
		{
			return 0;
		}
		return GetByteCountForBoolValues(pids.Length);
	}

	internal static int GetByteCountForBoolValues(int numPids)
	{
		int num = numPids / 8;
		if (numPids % 8 != 0)
		{
			num++;
		}
		return num;
	}

	internal static bool IsGlobalCustomField(ContainerID cntrId, int pid)
	{
		if (!CustomFields.IsTrueEnterpriseCustomField(pid))
		{
			return P11FieldInfo.IsP11EnterpriseCustomField(cntrId, pid);
		}
		return true;
	}

	internal static int GetProjectPredefinedEnterpriseCustomField(int pid)
	{
		ushort num = (ushort)(pid & 0xFFFF);
		if (32768 > num)
		{
			pid &= -2097153;
		}
		return pid;
	}

	internal static int GetProjectNormalizedEnterpriseCustomField(int pid)
	{
		ushort num = (ushort)(pid & 0xFFFF);
		pid = ((32768 <= num) ? (pid | 0x200000) : (pid & -2097153));
		return pid;
	}

	internal static VarEnum GetVarType(CustomField.LocalType cfType)
	{
		switch (cfType)
		{
		case CustomField.LocalType.Cost:
		case CustomField.LocalType.Number:
			return VarEnum.VT_R8;
		case CustomField.LocalType.Date:
		case CustomField.LocalType.FinishDate:
		case CustomField.LocalType.StartDate:
			return VarEnum.VT_UI4;
		case CustomField.LocalType.Flag:
			return VarEnum.VT_BOOL;
		case CustomField.LocalType.Duration:
			return VarEnum.VT_USERDEFINED;
		case CustomField.LocalType.Text:
			return VarEnum.VT_BSTR;
		default:
			throw new Exception("what custom field type is this? " + cfType);
		}
	}

	internal static CustomField.LocalType GetCustomFieldType(VarEnum varType)
	{
		return varType switch
		{
			VarEnum.VT_R8 => CustomField.LocalType.Number, 
			VarEnum.VT_UI4 => CustomField.LocalType.Date, 
			VarEnum.VT_BOOL => CustomField.LocalType.Flag, 
			VarEnum.VT_USERDEFINED => CustomField.LocalType.Duration, 
			VarEnum.VT_BSTR => CustomField.LocalType.Text, 
			VarEnum.VT_CLSID => CustomField.LocalType.Text, 
			_ => throw new Exception("what var type is this? " + varType), 
		};
	}

	internal static void ReadLocalCustomFieldsMetadata(WinProjTraceContext wpTraceContext, Dictionary<int, CustomFieldMetadata> cfMetadata, WinProjDal winProjDal, Guid projGuid, IEnumerable<Tuple<Guid, ContainerID>> localCustomFieldMetadataParameters)
	{
		DataSet dataSet = winProjDal.ReadSelectedLocalCustomFieldsMetadata(projGuid, localCustomFieldMetadataParameters);
		if (dataSet != null && dataSet.Tables != null && dataSet.Tables.Count > 0)
		{
			AddToCustomFieldMetadata(wpTraceContext, cfMetadata, dataSet.Tables[0], isEnterprise: false);
		}
	}

	internal static void ReadEnterpriseCustomFieldsMetadata(WinProjTraceContext wpTraceContext, Dictionary<int, CustomFieldMetadata> cfMetadata, WinProjDal winProjDal, IEnumerable<Tuple<Guid, ContainerID>> enterpriseCustomFieldMetadataParameters)
	{
		DataSet dataSet = winProjDal.Dal.Operational.WinProj.ReadSelectedGlobalCustomFieldsMetadata(enterpriseCustomFieldMetadataParameters);
		if (dataSet != null && dataSet.Tables != null && dataSet.Tables.Count > 0)
		{
			AddToCustomFieldMetadata(wpTraceContext, cfMetadata, dataSet.Tables[0], isEnterprise: true);
		}
	}

	internal static void ReadLocalAndEnterpriseCustomFieldsMetadata(WinProjTraceContext wpTraceContext, Dictionary<int, CustomFieldMetadata> cfMetadata, WinProjDal winProjDal, Guid projGuid, IEnumerable<Tuple<Guid, ContainerID>> localCustomFieldMetadataParameters, IEnumerable<Tuple<Guid, ContainerID>> enterpriseCustomFieldMetadataParameters)
	{
		DataSet dataSet = winProjDal.ReadSelectedCustomFieldsMetadata(projGuid, localCustomFieldMetadataParameters, enterpriseCustomFieldMetadataParameters);
		if (dataSet != null && dataSet.Tables != null && dataSet.Tables.Count > 1)
		{
			AddToCustomFieldMetadata(wpTraceContext, cfMetadata, dataSet.Tables[0], isEnterprise: false);
			AddToCustomFieldMetadata(wpTraceContext, cfMetadata, dataSet.Tables[1], isEnterprise: true);
		}
	}

	private static void AddToCustomFieldMetadata(WinProjTraceContext wpTraceContext, Dictionary<int, CustomFieldMetadata> cfMetadata, DataTable dt, bool isEnterprise)
	{
		if (dt.Rows == null || 0 >= dt.Rows.Count)
		{
			return;
		}
		foreach (DataRow row in dt.Rows)
		{
			Guid guid = (Guid)row["MD_PROP_UID"];
			int num = (int)row["MD_PROP_ID"];
			CustomField.LocalType propType = (CustomField.LocalType)(byte)row["MD_PROP_TYPE_ENUM"];
			int maxValues = 1;
			if (!row.IsNull("MD_PROP_MAX_VALUES"))
			{
				maxValues = (int)row["MD_PROP_MAX_VALUES"];
			}
			Guid ltGuid = Guid.Empty;
			if (!row.IsNull("MD_LOOKUP_TABLE_UID"))
			{
				ltGuid = (Guid)row["MD_LOOKUP_TABLE_UID"];
			}
			bool isWorkflowControlled = false;
			bool isMultilineText = false;
			if (isEnterprise)
			{
				if (!row.IsNull("MD_PROP_IS_WORKFLOW_CONTROLLED"))
				{
					isWorkflowControlled = (bool)row["MD_PROP_IS_WORKFLOW_CONTROLLED"];
				}
				if (!row.IsNull("MD_PROP_IS_MULTILINE_TEXT"))
				{
					isMultilineText = (bool)row["MD_PROP_IS_MULTILINE_TEXT"];
				}
			}
			ContainerID cntrId = (ContainerID)(int)row["CONTAINER_ID"];
			if (cfMetadata.ContainsKey(num))
			{
				if (wpTraceContext.ShouldTraceUnexpected)
				{
					wpTraceContext.Context.Error.SendTraceTag(959800885u, wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, wpTraceContext.GetTraceMessage("ERROR: metadata already contains pid: " + num));
				}
			}
			else
			{
				cfMetadata.Add(num, new CustomFieldMetadata(guid, num, propType, maxValues, ltGuid, cntrId, isEnterprise, isWorkflowControlled, isMultilineText));
			}
		}
	}

	internal static DateTime GetDateTime(uint winProjDateTime)
	{
		ushort days = (ushort)(winProjDateTime >> 16);
		ushort num = (ushort)(winProjDateTime & 0xFFFF);
		ushort minutes = (ushort)(num / 10);
		ushort seconds = (ushort)(num % 10 * 6);
		TimeSpan value = new TimeSpan(days, 0, minutes, seconds, 0);
		return ZeroDate.Add(value);
	}

	internal static uint GetDateTime(DateTime dateTime)
	{
		TimeSpan timeSpan = dateTime.Subtract(ZeroDate);
		ushort num = (ushort)timeSpan.Days;
		ushort num2 = (ushort)((timeSpan.Hours * 60 + timeSpan.Minutes) * 10 + timeSpan.Seconds / 6);
		return (uint)((num << 16) | num2);
	}

	internal static TimeSpan GetTimeSpan(long winProjTimeSpan)
	{
		long num = winProjTimeSpan * 10;
		return TimeSpan.FromSeconds(num);
	}

	internal static TimeSpan? GetTimeSpanNullable(long winProjTimeSpan)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (winProjTimeSpan != RelTime.op_Implicit(WinConst.s_bad_duration))
		{
			return GetTimeSpan(winProjTimeSpan);
		}
		return null;
	}

	internal static long GetTimeSpan(TimeSpan duration)
	{
		return (long)(duration.TotalSeconds / 10.0);
	}

	internal static WinProjDal GetWinProjDal(WinProjTraceContext wpTraceContext, DataStoreEnum store)
	{
		return store switch
		{
			DataStoreEnum.PublishedStore => wpTraceContext.Context.Dal.Operational.WinProj, 
			DataStoreEnum.WorkingStore => wpTraceContext.Context.Dal.Working.WinProj, 
			_ => throw new Exception("Cannot get winprojdal for store: " + store), 
		};
	}

	internal static QueueDal GetQueueDal(WinProjTraceContext wpTraceContext)
	{
		return wpTraceContext.Context.Dal.Queue;
	}

	internal static ProjectDal GetProjectDal(WinProjTraceContext wpTraceContext, DataStoreEnum store)
	{
		return GetProjectDal(wpTraceContext.Context, store);
	}

	internal static ProjectDal GetProjectDal(IPlatformContext context, DataStoreEnum store)
	{
		return store switch
		{
			DataStoreEnum.PublishedStore => context.Dal.Operational.Project, 
			DataStoreEnum.WorkingStore => context.Dal.Working.Project, 
			_ => throw new Exception("Cannot get GetProjectDal for store: " + store), 
		};
	}

	internal static Microsoft.Office.Project.Server.Library.Project.ProjectType GetProjectType(int projType)
	{
		return projType switch
		{
			0 => Microsoft.Office.Project.Server.Library.Project.ProjectType.MinRequestValue, 
			1 => Microsoft.Office.Project.Server.Library.Project.ProjectType.Template, 
			2 => Microsoft.Office.Project.Server.Library.Project.ProjectType.Global, 
			_ => (Microsoft.Office.Project.Server.Library.Project.ProjectType)projType, 
		};
	}

	internal static ProjectDataSet.ProjectDataTable GetProjectTable(bool isEGlobal, Guid projGuid, DataStoreEnum store, Microsoft.Office.Project.Server.Library.Project.ProjectType projectType, WinProjTraceContext wpTraceContext, PCSLoadData pcsLoadData)
	{
		if (pcsLoadData != null)
		{
			if (isEGlobal)
			{
				return pcsLoadData.eglobalProjectInfo.Project;
			}
			return pcsLoadData.projectInfo.Project;
		}
		ProjectDal projectDal = GetProjectDal(wpTraceContext, store);
		new ProjectDataSet();
		if (UseTaskListSyncFlagForProjectDatabaseUpgrade.IsInstalled(wpTraceContext.Context.Dal) && !KillSwitch.ProjectNeedsTaskSyncKillSwitch_IsActivated)
		{
			if (isEGlobal && ReadFromProjectWithNoLockDatabaseUpgrade.IsInstalled(wpTraceContext.Context.Dal))
			{
				return projectDal.GetBasicProjectInfoForProjectTypeWithNoLock(System.Convert.ToInt16((int)projectType)).Project;
			}
			projGuid = GetProjectGuid(wpTraceContext, projGuid, projectType);
			if (GetBasicProjectInfoWithNoLockDatabaseUpgrade.IsInstalled(wpTraceContext.Context.Dal))
			{
				switch (store)
				{
				case DataStoreEnum.PublishedStore:
					return projectDal.GetBasicProjectInfoWithNoLockPub(projGuid, null, null).Project;
				case DataStoreEnum.WorkingStore:
					return projectDal.GetBasicProjectInfoWithNoLockDraft(projGuid, null, null).Project;
				}
			}
			return projectDal.GetBasicProjectInfo(projGuid, null, null).Project;
		}
		projGuid = GetProjectGuid(wpTraceContext, projGuid, projectType);
		return projectDal.GetBasicProjectInfo_Obsolete(projGuid, null, null).Project;
	}

	internal static Guid GetProjectGuid(WinProjTraceContext wpTraceContext, Guid projGuid, Microsoft.Office.Project.Server.Library.Project.ProjectType projType)
	{
		if (Microsoft.Office.Project.Server.Library.Project.ProjectType.Global == projType)
		{
			WinProjDal winProj = wpTraceContext.Context.Dal.Operational.WinProj;
			projGuid = winProj.ProjectDal.GetEnterpriseGlobalProjectUID();
			if (Guid.Empty.Equals(projGuid))
			{
				throw new WinProjException(wpTraceContext, "Missing eglobal", PSErrorID.ProjectGlobalNotFound);
			}
		}
		return projGuid;
	}

	internal static bool AreProjectTypesCompatible(Microsoft.Office.Project.Server.Library.Project.ProjectType projType1, Microsoft.Office.Project.Server.Library.Project.ProjectType projType2)
	{
		int num = (int)projType1;
		int num2 = (int)projType2;
		if (100 <= num)
		{
			num -= 100;
		}
		if (100 <= num2)
		{
			num2 -= 100;
		}
		if (5 == num || 6 == num)
		{
			num = 0;
		}
		if (5 == num2 || 6 == num2)
		{
			num2 = 0;
		}
		return num == num2;
	}

	internal static bool CanGetDelta(WinProjTraceContext wpTraceContext, Guid projGuid, WinProjDal winProjDal, ProjectDal projectDal, WinProjVersionStampDataSet oldVersionStamp, bool isEGlobal)
	{
		if (oldVersionStamp == null)
		{
			if (wpTraceContext.ShouldTraceVerbose)
			{
				wpTraceContext.Context.Error.SendTraceTag(959800886u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Cannot get delta since previous stamp is null"));
			}
			return false;
		}
		if (isEGlobal)
		{
			if (oldVersionStamp.ProjVS == null || 0 >= oldVersionStamp.ProjVS.Rows.Count)
			{
				if (wpTraceContext.ShouldTraceVerbose)
				{
					wpTraceContext.Context.Error.SendTraceTag(959800887u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Cannot get delta since no previous eglobal version specified"));
				}
				return false;
			}
			int revRank = 0;
			int revCount = 0;
			WinProjVersionStampDataSet.ProjVSRow projVSRow = (WinProjVersionStampDataSet.ProjVSRow)oldVersionStamp.ProjVS.Rows[0];
			winProjDal.GetLatestEGlobalRevisionCounter(out revRank, out revCount);
			if (revRank != projVSRow.Rank || revCount < projVSRow.Rev)
			{
				if (wpTraceContext.ShouldTraceVerbose)
				{
					wpTraceContext.Context.Error.SendTraceTag(959800888u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Cannot get delta since eglobal ranks don't match"));
				}
				return false;
			}
			Guid[] versionStampGuids = GetVersionStampGuids(oldVersionStamp.CalVS);
			if (versionStampGuids != null && 0 < versionStampGuids.Length)
			{
				DataSet latestCalendarRevisionCounters = wpTraceContext.Context.Dal.Operational.Calendar.GetLatestCalendarRevisionCounters(PSDBUtility.GuidArrayToCommaDelimitedString(versionStampGuids));
				if (HaveRanksChanged(oldVersionStamp.CalVS, latestCalendarRevisionCounters.Tables[0]))
				{
					if (wpTraceContext.ShouldTraceVerbose)
					{
						wpTraceContext.Context.Error.SendTraceTag(959800889u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Cannot get delta since calendar ranks have changed"));
					}
					return false;
				}
				Guid[] versionStampGuids2 = GetVersionStampGuids(oldVersionStamp.LTVS);
				if (versionStampGuids2 != null && 0 < versionStampGuids2.Length)
				{
					DataSet latestLookupTableRevisionCounters = wpTraceContext.Context.Dal.LookupTable.GetLatestLookupTableRevisionCounters(PSDBUtility.GuidArrayToCommaDelimitedString(versionStampGuids2));
					if (HaveRanksChanged(oldVersionStamp.LTVS, latestLookupTableRevisionCounters.Tables[0]))
					{
						if (wpTraceContext.ShouldTraceVerbose)
						{
							wpTraceContext.Context.Error.SendTraceTag(959800930u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Cannot get delta since previous lookup table ranks have changed"));
						}
						return false;
					}
				}
				if (wpTraceContext.ShouldTraceVerbose)
				{
					wpTraceContext.Context.Error.SendTraceTag(959800931u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Can get eglobal delta since all ranks match"));
				}
				return true;
			}
			if (wpTraceContext.ShouldTraceVerbose)
			{
				wpTraceContext.Context.Error.SendTraceTag(959800929u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Cannot get delta since previous calendar version is null"));
			}
			return true;
		}
		if (0 >= oldVersionStamp.ProjVS.Count)
		{
			if (wpTraceContext.ShouldTraceVerbose)
			{
				wpTraceContext.Context.Error.SendTraceTag(959800932u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("Cannot get delta since previous stamp is null"));
			}
			return false;
		}
		WinProjVersionStampDataSet.ProjVSRow projVSRow2 = (WinProjVersionStampDataSet.ProjVSRow)oldVersionStamp.ProjVS.Rows[0];
		int revRank2 = 0;
		int revSeed = 0;
		projectDal.GetLatestRevisionCounter(projGuid, out revSeed, out revRank2);
		bool flag = projVSRow2.Rank == revRank2 && projVSRow2.Rev <= revSeed;
		if (wpTraceContext.ShouldTraceVerbose)
		{
			wpTraceContext.Context.Error.SendTraceTag(959800933u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("project rank match = " + flag));
		}
		return flag;
	}

	private static Guid[] GetVersionStampGuids(DataTable dt)
	{
		if (dt != null && dt.Rows != null && 0 < dt.Rows.Count)
		{
			Guid[] array = new Guid[dt.Rows.Count];
			for (int i = 0; i < dt.Rows.Count; i++)
			{
				ref Guid reference = ref array[i];
				reference = (Guid)dt.Rows[i]["Guid"];
			}
			return array;
		}
		return new Guid[0];
	}

	private static bool HaveRanksChanged(WinProjVersionStampDataSet.CalVSDataTable calVSdt, DataTable calCurrentRanksDt)
	{
		if (calVSdt != null && 0 < calVSdt.Count && calCurrentRanksDt != null && 0 < calCurrentRanksDt.Rows.Count && calVSdt.Count == calCurrentRanksDt.Rows.Count)
		{
			for (int i = 0; i < calCurrentRanksDt.Rows.Count; i++)
			{
				DataRow dataRow = calCurrentRanksDt.Rows[i];
				Guid guid = (Guid)dataRow["CAL_UID"];
				WinProjVersionStampDataSet.CalVSRow calVSRow = calVSdt.FindByGuid(guid);
				if (calVSRow != null && !dataRow.IsNull("CAL_CURRENT_REV_RANK") && !dataRow.IsNull("CAL_CURRENT_REV_COUNTER"))
				{
					int num = (int)dataRow["CAL_CURRENT_REV_RANK"];
					int num2 = (int)dataRow["CAL_CURRENT_REV_COUNTER"];
					if (calVSRow.Rank != num || num2 < calVSRow.Rev)
					{
						return true;
					}
					continue;
				}
				return true;
			}
			return false;
		}
		return true;
	}

	private static bool HaveRanksChanged(WinProjVersionStampDataSet.LTVSDataTable ltVSdt, DataTable ltCurrentRanksDt)
	{
		if (ltVSdt != null && 0 < ltVSdt.Count && ltCurrentRanksDt != null && 0 < ltCurrentRanksDt.Rows.Count && ltVSdt.Count == ltCurrentRanksDt.Rows.Count)
		{
			for (int i = 0; i < ltCurrentRanksDt.Rows.Count; i++)
			{
				DataRow dataRow = ltCurrentRanksDt.Rows[i];
				Guid guid = (Guid)dataRow["LT_UID"];
				WinProjVersionStampDataSet.LTVSRow lTVSRow = ltVSdt.FindByGuid(guid);
				if (lTVSRow != null && !dataRow.IsNull("LT_CURRENT_REV_RANK") && !dataRow.IsNull("LT_CURRENT_REV_COUNTER"))
				{
					int num = (int)dataRow["LT_CURRENT_REV_RANK"];
					int num2 = (int)dataRow["LT_CURRENT_REV_COUNTER"];
					if (lTVSRow.Rank != num || num2 < lTVSRow.Rev)
					{
						return true;
					}
					continue;
				}
				return true;
			}
			return false;
		}
		return true;
	}

	internal static string FromVersionStamp(WinProjVersionStampDataSet versionStamp)
	{
		string xml = versionStamp.GetXml();
		byte[] bytes = Encoding.Unicode.GetBytes(xml);
		byte[] inArray = GeneralUtility.Compress(bytes);
		return System.Convert.ToBase64String(inArray);
	}

	internal static WinProjVersionStampDataSet ToVersionStamp(WinProjTraceContext wpTraceContext, string versionStampStr)
	{
		WinProjVersionStampDataSet winProjVersionStampDataSet = new WinProjVersionStampDataSet();
		if (versionStampStr != null && 0 < versionStampStr.Length)
		{
			try
			{
				byte[] data = System.Convert.FromBase64String(versionStampStr);
				byte[] bytes = GeneralUtility.Decompress(data);
				string s = Encoding.Unicode.GetString(bytes);
				winProjVersionStampDataSet.ReadXml(new StringReader(s));
			}
			catch (Exception ex)
			{
				if (wpTraceContext.ShouldTraceHigh)
				{
					wpTraceContext.Context.Error.SendTraceTag(880436082u, wpTraceContext.TraceCategory, ULSTraceLevel.High, wpTraceContext.GetTraceMessage(ex.GetStringForULS()));
					ULS.FlushTrace();
				}
			}
		}
		return winProjVersionStampDataSet;
	}

	internal static uint ApplyMask(bool val, uint flags, uint mask)
	{
		flags = ((!val) ? (flags & ~mask) : (flags | mask));
		return flags;
	}

	internal static bool IsSupportedWinprojBuild(WinProjTraceContext wpTraceContext, string winprojBuildNumber)
	{
		if (string.IsNullOrEmpty(winprojBuildNumber))
		{
			return false;
		}
		try
		{
			ProjectVersions projectVersions = new ProjectVersions(wpTraceContext.Context);
			return projectVersions.ValidateWinProjVersion(winprojBuildNumber);
		}
		catch (Exception ex)
		{
			wpTraceContext.Context.Error.SendTraceTag(862939238u, wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, wpTraceContext.GetTraceMessage(winprojBuildNumber + ": Unable to parse: " + ex.GetStringForULS()));
			return false;
		}
	}

	internal static bool IsSupportedDataFormatVersion(IPlatformContext context, short version)
	{
		return 14 == version;
	}

	internal static decimal GetWinprojProjectVersion(short dataFormatVersion)
	{
		return GetWinprojProjectVersion(dataFormatVersion, null);
	}

	internal static decimal GetWinprojProjectVersion(short dataFormatVersion, string winprojBuildNumber)
	{
		decimal num = 0m;
		if (winprojBuildNumber != null)
		{
			System.Version version = new System.Version(winprojBuildNumber);
			num = System.Convert.ToDecimal(version.Major * 10000 + version.Build) / 1000000m;
		}
		return System.Convert.ToDecimal(dataFormatVersion) + num;
	}

	internal static IWinProjProjectData GetWinProjProjectData(System.Version winprojBuildNumber)
	{
		return WinProjProjectDataFactory.GetWinProjProjectData(winprojBuildNumber);
	}

	internal static IWinProjProjectData GetWinProjProjectData(string winprojBuildNumber)
	{
		return GetWinProjProjectData(new System.Version(winprojBuildNumber));
	}

	internal static bool IsFrontEndContainerID(ContainerID cntrId)
	{
		switch (cntrId)
		{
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
		default:
			return false;
		}
	}

	internal static bool IsBackEndContainerID(ContainerID cntrId)
	{
		return !IsFrontEndContainerID(cntrId);
	}

	internal static void FireProjectSavedEvent(WinProjTraceContext wpTraceContext, Guid projGuid, string projName)
	{
		try
		{
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(wpTraceContext.Context);
			ProjectPostEventArgs e = new ProjectPostEventArgs();
			e.ProjectName = projName;
			e.ProjectGuid = projGuid;
			serverEventManager.Project.FireSaved(wpTraceContext.Context, e);
		}
		catch (Exception)
		{
			wpTraceContext.Context.Error.AddGeneralErrorTag(959800934u, ULSCat.msoulscat_PS_ProjectServerSideEvents, PSErrorID.GeneralActionCanceledBecauseServerEventServiceNotFound.ToString(), PSErrorID.GeneralActionCanceledBecauseServerEventServiceNotFound);
			wpTraceContext.Context.Error.ClearAllErrors();
		}
	}

	internal static void FireProjectSaveFailedEvent(WinProjTraceContext wpTraceContext, Guid projGuid, string projName)
	{
		try
		{
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(wpTraceContext.Context);
			ProjectPostEventArgs e = new ProjectPostEventArgs();
			e.ProjectName = projName;
			e.ProjectGuid = projGuid;
			serverEventManager.Project.FireSaveFailed(wpTraceContext.Context, e);
		}
		catch (Exception)
		{
			wpTraceContext.Context.Error.AddGeneralErrorTag(959800935u, ULSCat.msoulscat_PS_ProjectServerSideEvents, PSErrorID.GeneralActionCanceledBecauseServerEventServiceNotFound.ToString(), PSErrorID.GeneralActionCanceledBecauseServerEventServiceNotFound);
			wpTraceContext.Context.Error.ClearAllErrors();
		}
	}

	internal static void FireProjectCreatedEvent(WinProjTraceContext wpTraceContext, Guid projGuid, string projName)
	{
		try
		{
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(wpTraceContext.Context);
			ProjectPostEventArgs e = new ProjectPostEventArgs();
			e.ProjectName = projName;
			e.ProjectGuid = projGuid;
			serverEventManager.Project.FireCreated(wpTraceContext.Context, e);
		}
		catch (Exception)
		{
			wpTraceContext.Context.Error.AddGeneralErrorTag(959800936u, ULSCat.msoulscat_PS_ProjectServerSideEvents, PSErrorID.GeneralActionCanceledBecauseServerEventServiceNotFound.ToString(), PSErrorID.GeneralActionCanceledBecauseServerEventServiceNotFound);
			wpTraceContext.Context.Error.ClearAllErrors();
		}
	}

	internal static void FireSwpProjectSaveFinish(WinProjTraceContext wpTraceContext, Guid projGuid)
	{
		try
		{
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(wpTraceContext.Context);
			if (serverEventManager == null)
			{
				wpTraceContext.Context.Error.SendTraceTag(1361101u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.High, PSErrorID.GeneralActionCanceledBecauseServerEventServiceNotFound.ToString(), PSErrorID.GeneralActionCanceledBecauseServerEventServiceNotFound);
			}
			else
			{
				UpdatedPwaProjectEventArgs e = new UpdatedPwaProjectEventArgs(projGuid);
				serverEventManager.Project.FireUpdatedPwaProject(wpTraceContext.Context, e);
			}
		}
		catch (Exception ex)
		{
			wpTraceContext.Error.SendTraceTag(1361102u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] {0}", ex);
			wpTraceContext.Error.SendTraceTag(1361103u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] FireSwpProjectSaveFinish failed on project {0}", projGuid);
			throw;
		}
	}

	internal static void FinishProjectSave(WinProjTraceContext wpTraceContext, Guid projGuid, string projName, DataStoreEnum store, Microsoft.Office.Project.Server.Library.Project.ProjectType projType, int projFlags, int revRank, int revCounter, DateTime modDate, bool isOverwriteSave, decimal winprojProjectVersion)
	{
		WinProjDal winProjDal = GetWinProjDal(wpTraceContext, store);
		ProjectDal projectDal = GetProjectDal(wpTraceContext, store);
		TaskFieldsCalculator taskFieldsCalculator = new TaskFieldsCalculator(wpTraceContext, store, projGuid);
		taskFieldsCalculator.Calculate();
		LookupTableFullValueCalculator lookupTableFullValueCalculator = new LookupTableFullValueCalculator(wpTraceContext, store, projGuid, revCounter, modDate);
		lookupTableFullValueCalculator.Calculate();
		projectDal.FixupProjectSummaryTaskUid(projGuid);
		DataSet dataSet = (isOverwriteSave ? winProjDal.GetOldProjectNotDeletedResourceGuids(projGuid, revCounter) : winProjDal.ProjectDeleteMarkedAndGetIgnoredResources(projGuid, modDate, revCounter));
		DataTable dataTable = dataSet.Tables[0];
		if (dataTable != null)
		{
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				Guid guid = (Guid)dataTable.Rows[i]["RES_UID"];
				if (wpTraceContext.ShouldTraceUnexpected)
				{
					wpTraceContext.Error.SendTraceTag(1714210u, wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, wpTraceContext.GetTraceMessage(string.Concat("After a full overwrite operation, Resource [", guid, "] was not deleted because it is still in use.")));
				}
			}
		}
		winProjDal.FinishProjectSave(projGuid, (int)projType, projFlags, revRank, revCounter, isOverwriteSave, winprojProjectVersion);
	}

	internal static void FixupAssignmentTrackingMode(WinProjTraceContext wpTraceContext, Guid projGuid, DataStoreEnum store, int revCounter, DateTime modDate)
	{
		WinProjDal winProjDal = GetWinProjDal(wpTraceContext, store);
		int projectTrackingMode = winProjDal.GetProjectTrackingMode(projGuid);
		DataSet assignmentsWithIncorrectTrackingMode = winProjDal.GetAssignmentsWithIncorrectTrackingMode(projGuid, projectTrackingMode);
		if (assignmentsWithIncorrectTrackingMode == null || assignmentsWithIncorrectTrackingMode.Tables == null || 0 >= assignmentsWithIncorrectTrackingMode.Tables.Count || assignmentsWithIncorrectTrackingMode.Tables[0] == null || assignmentsWithIncorrectTrackingMode.Tables[0].Rows == null || 0 >= assignmentsWithIncorrectTrackingMode.Tables[0].Rows.Count)
		{
			return;
		}
		int num = 0;
		int maxSqlBatchSize = wpTraceContext.Context.Dal.Operational.Admin.GetMaxSqlBatchSize();
		List<Guid> list = new List<Guid>(maxSqlBatchSize);
		for (int i = 0; i < assignmentsWithIncorrectTrackingMode.Tables[0].Rows.Count; i++)
		{
			list.Add((Guid)assignmentsWithIncorrectTrackingMode.Tables[0].Rows[i][0]);
			num++;
			if (maxSqlBatchSize <= num || assignmentsWithIncorrectTrackingMode.Tables[0].Rows.Count <= i + 1)
			{
				string assnUidCsv = PSDBUtility.GuidArrayToCommaDelimitedString(list.ToArray());
				winProjDal.FixupAssignmentTrackingMode(projGuid, projectTrackingMode, assnUidCsv, modDate, revCounter);
				num = 0;
				list.Clear();
			}
		}
	}

	internal static void UpdateGhostTasksStaleFlags(WinProjTraceContext wpTraceContext, Guid projGuid, DataStoreEnum store)
	{
		WinProjDal winProjDal = GetWinProjDal(wpTraceContext, store);
		DataSet projectsWithGhostTasks = winProjDal.GetProjectsWithGhostTasks(projGuid);
		if (projectsWithGhostTasks == null || projectsWithGhostTasks.Tables == null || 0 >= projectsWithGhostTasks.Tables.Count || projectsWithGhostTasks.Tables[0] == null || projectsWithGhostTasks.Tables[0].Rows == null || 0 >= projectsWithGhostTasks.Tables[0].Rows.Count)
		{
			return;
		}
		int num = 0;
		int maxSqlBatchSize = wpTraceContext.Context.Dal.Operational.Admin.GetMaxSqlBatchSize();
		List<Guid> list = new List<Guid>(maxSqlBatchSize);
		for (int i = 0; i < projectsWithGhostTasks.Tables[0].Rows.Count; i++)
		{
			list.Add((Guid)projectsWithGhostTasks.Tables[0].Rows[i][0]);
			num++;
			if (maxSqlBatchSize <= num || projectsWithGhostTasks.Tables[0].Rows.Count <= i + 1)
			{
				string projUidCsv = PSDBUtility.GuidArrayToCommaDelimitedString(list.ToArray());
				winProjDal.UpdateGhostTasksStaleFlags(projUidCsv);
				num = 0;
				list.Clear();
			}
		}
	}

	internal static bool ShouldValidateProjectDataOnSave(WinProjTraceContext wpTraceContext)
	{
		bool flag = WinProjConsts.ValidateDataOnSave;
		if (!flag)
		{
			return flag;
		}
		try
		{
			string name = "SOFTWARE\\Microsoft\\Office\\16.0\\MS Project\\Server\\ActiveCache";
			string name2 = "ValidateProjectDataOnSave";
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(name);
			if (registryKey != null)
			{
				object value = registryKey.GetValue(name2);
				if (value != null && registryKey.GetValueKind(name2) == RegistryValueKind.DWord)
				{
					flag = 0 != (int)value;
				}
			}
		}
		catch (Exception ex)
		{
			if (wpTraceContext.ShouldTraceHigh)
			{
				wpTraceContext.Context.Error.SendTraceTag(959800941u, wpTraceContext.TraceCategory, ULSTraceLevel.High, wpTraceContext.GetTraceMessage(ex.GetStringForULS()));
			}
		}
		if (wpTraceContext.ShouldTraceVerbose)
		{
			wpTraceContext.Context.Error.SendTraceTag(959800942u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("validateProjectDataOnSave = " + flag));
		}
		return flag;
	}

	internal static void ValidateProjectData(WinProjTraceContext wpTraceContext, Guid projGuid, DataStoreEnum store, int modRevCounter)
	{
		WinProjDal winProjDal = GetWinProjDal(wpTraceContext, store);
		if (!ShouldValidateProjectDataOnSave(wpTraceContext))
		{
			return;
		}
		int sqlCommandTimeout = wpTraceContext.Context.SqlCommandTimeout;
		wpTraceContext.Context.SqlCommandTimeout = Math.Max(300, sqlCommandTimeout);
		try
		{
			winProjDal.ValidateData("MSP_WINPROJ_VALIDATE_PROJECT_ROW", projGuid, modRevCounter);
			winProjDal.ValidateData("MSP_WINPROJ_VALIDATE_PROJECT_CALENDARS", projGuid, modRevCounter);
			winProjDal.ValidateData("MSP_WINPROJ_VALIDATE_PROJECT_RESOURCES", projGuid, modRevCounter);
			winProjDal.ValidateData("MSP_WINPROJ_VALIDATE_PROJECT_ASSIGNMENTS", projGuid, modRevCounter);
			winProjDal.ValidateData("MSP_WINPROJ_VALIDATE_PROJECT_TASKS", projGuid, modRevCounter);
			winProjDal.ValidateData("MSP_WINPROJ_VALIDATE_PROJECT_CUSTOM_FIELDS", projGuid, modRevCounter);
			winProjDal.ValidateData("MSP_WINPROJ_VALIDATE_PROJECT_LOOKUP_TABLE_VALUES", projGuid, modRevCounter);
			winProjDal.ValidateData("MSP_WINPROJ_VALIDATE_PROJECT_LOOKUP_TABLE_MASKS", projGuid, modRevCounter);
			winProjDal.ValidateData("MSP_WINPROJ_VALIDATE_PROJECT_TASK_BASELINES", projGuid, modRevCounter);
			winProjDal.ValidateData("MSP_WINPROJ_VALIDATE_PROJECT_ASSIGNMENT_BASELINES", projGuid, modRevCounter);
			winProjDal.ValidateData("MSP_WINPROJ_VALIDATE_PROJECT_RESOURCE_BASELINES", projGuid, modRevCounter);
			winProjDal.ValidateData("MSP_WINPROJ_VALIDATE_PROJECT_RESOURCE_CUSTOM_FIELD_VALUES", projGuid, modRevCounter);
			winProjDal.ValidateData("MSP_WINPROJ_VALIDATE_PROJECT_TASK_CUSTOM_FIELD_VALUES", projGuid, modRevCounter);
			winProjDal.ValidateData("MSP_WINPROJ_VALIDATE_PROJECT_ASSIGNMENT_CUSTOM_FIELD_VALUES", projGuid, modRevCounter);
		}
		catch (Exception ex)
		{
			if (wpTraceContext.ShouldTraceHigh)
			{
				wpTraceContext.Context.Error.SendTraceTag(959800943u, wpTraceContext.TraceCategory, ULSTraceLevel.High, wpTraceContext.GetTraceMessage("ERROR: Data validation error: " + ex.GetStringForULS()));
			}
			wpTraceContext.Error.AddGeneralErrorTag(959800944u, wpTraceContext.TraceCategory, "Data validation error: " + ex.Message, PSErrorID.ActiveCacheDataValidationFailed);
			throw;
		}
		finally
		{
			wpTraceContext.Context.SqlCommandTimeout = sqlCommandTimeout;
		}
	}

	internal static bool IsNullValue(Property property, object val)
	{
		if (val != null && DBNull.Value != val)
		{
			if (DbType.Binary == Metadata.GetDbType(property))
			{
				return 0 >= ((byte[])val).Length;
			}
			return false;
		}
		return true;
	}

	internal static bool IsStringType(Property property)
	{
		switch (Metadata.GetDbType(property))
		{
		case DbType.AnsiString:
		case DbType.String:
		case DbType.AnsiStringFixedLength:
		case DbType.StringFixedLength:
			return true;
		default:
			return false;
		}
	}

	internal static bool IsValidFixedSizeVarType(VarEnum varType)
	{
		switch (varType)
		{
		case VarEnum.VT_I2:
		case VarEnum.VT_I4:
		case VarEnum.VT_R8:
		case VarEnum.VT_BOOL:
		case VarEnum.VT_UI2:
		case VarEnum.VT_UI4:
		case VarEnum.VT_CLSID:
			return true;
		default:
			return false;
		}
	}

	internal static int GetSizeForVarType(VarEnum varType)
	{
		if (IsValidFixedSizeVarType(varType))
		{
			switch (varType)
			{
			case VarEnum.VT_I2:
			case VarEnum.VT_BOOL:
			case VarEnum.VT_UI2:
				return 2;
			case VarEnum.VT_I4:
			case VarEnum.VT_UI4:
				return 4;
			case VarEnum.VT_R8:
				return 8;
			case VarEnum.VT_CLSID:
				return 16;
			default:
				return int.MaxValue;
			}
		}
		return int.MaxValue;
	}

	internal static byte[] SerializeQueueMessage(WinProjTraceContext wpTraceContext, ACMessage message)
	{
		try
		{
			return ACMessageSerializer.Write(message);
		}
		catch (QueueMessageInvalidFormatException ex)
		{
			if (wpTraceContext.ShouldTraceHigh)
			{
				wpTraceContext.Context.Error.SendTraceTag(959800945u, wpTraceContext.TraceCategory, ULSTraceLevel.High, wpTraceContext.GetTraceMessage(ex.GetStringForULS()));
			}
			wpTraceContext.Error.AddGeneralErrorTag(959800946u, wpTraceContext.TraceCategory, PSErrorID.ActiveCacheInvalidQueuedMessageFormat.ToString(), PSErrorID.ActiveCacheInvalidQueuedMessageFormat);
			throw new WinProjException(wpTraceContext, ex.Message, ex, ex.Message, PSErrorID.ActiveCacheInvalidQueuedMessageFormat);
		}
		catch (QueueMessageUnsupportedVersionException ex2)
		{
			if (wpTraceContext.ShouldTraceHigh)
			{
				wpTraceContext.Context.Error.SendTraceTag(959800947u, wpTraceContext.TraceCategory, ULSTraceLevel.High, wpTraceContext.GetTraceMessage(ex2.GetStringForULS()));
			}
			wpTraceContext.Error.AddGeneralErrorTag(959800948u, wpTraceContext.TraceCategory, PSErrorID.ActiveCacheUnsupportedQueuedMessageVersion.ToString(), PSErrorID.ActiveCacheUnsupportedQueuedMessageVersion, ex2.Version);
			throw new WinProjException(wpTraceContext, ex2.Message, ex2, ex2.Message, PSErrorID.ActiveCacheUnsupportedQueuedMessageVersion, ex2.Version);
		}
		catch (QueueMessageUnsupportedDataTypeException ex3)
		{
			if (wpTraceContext.ShouldTraceHigh)
			{
				wpTraceContext.Context.Error.SendTraceTag(959800949u, wpTraceContext.TraceCategory, ULSTraceLevel.High, wpTraceContext.GetTraceMessage(ex3.GetStringForULS()));
			}
			wpTraceContext.Error.AddGeneralErrorTag(959800950u, wpTraceContext.TraceCategory, PSErrorID.ActiveCacheUnsupportedQueueDataType.ToString(), PSErrorID.ActiveCacheUnsupportedQueueDataType, ex3.DbType.ToString());
			throw new WinProjException(wpTraceContext, ex3.Message, ex3, ex3.Message, PSErrorID.ActiveCacheUnsupportedQueueDataType, ex3.DbType.ToString());
		}
		catch (QueueMessageInvalidMessageTypeException ex4)
		{
			if (wpTraceContext.ShouldTraceHigh)
			{
				wpTraceContext.Context.Error.SendTraceTag(959800951u, wpTraceContext.TraceCategory, ULSTraceLevel.High, wpTraceContext.GetTraceMessage(ex4.GetStringForULS()));
			}
			wpTraceContext.Error.AddGeneralErrorTag(959800952u, wpTraceContext.TraceCategory, PSErrorID.ActiveCacheInvalidQueuedMessageType.ToString(), PSErrorID.ActiveCacheInvalidQueuedMessageType, ex4.MessageId, ex4.MessageType.ToString());
			throw new WinProjException(wpTraceContext, ex4.Message, ex4, ex4.Message, PSErrorID.ActiveCacheInvalidQueuedMessageType, ex4.MessageId, ex4.MessageType.ToString());
		}
	}

	internal static ACMessage DeserializeQueueMessage(WinProjTraceContext wpTraceContext, int messageId, byte[] messageBytes)
	{
		try
		{
			ACMessageSerializer aCMessageSerializer = new ACMessageSerializer(wpTraceContext);
			return aCMessageSerializer.ReadFromBytes(messageId, messageBytes);
		}
		catch (QueueMessageInvalidFormatException ex)
		{
			if (wpTraceContext.ShouldTraceHigh)
			{
				wpTraceContext.Context.Error.SendTraceTag(959800953u, wpTraceContext.TraceCategory, ULSTraceLevel.High, wpTraceContext.GetTraceMessage(ex.GetStringForULS()));
			}
			wpTraceContext.Error.AddGeneralErrorTag(959800954u, wpTraceContext.TraceCategory, PSErrorID.ActiveCacheInvalidQueuedMessageFormat.ToString(), PSErrorID.ActiveCacheInvalidQueuedMessageFormat);
			throw new WinProjException(wpTraceContext, ex.Message, ex, ex.Message, PSErrorID.ActiveCacheInvalidQueuedMessageFormat);
		}
		catch (QueueMessageUnsupportedVersionException ex2)
		{
			if (wpTraceContext.ShouldTraceHigh)
			{
				wpTraceContext.Context.Error.SendTraceTag(959801136u, wpTraceContext.TraceCategory, ULSTraceLevel.High, wpTraceContext.GetTraceMessage(ex2.GetStringForULS()));
			}
			wpTraceContext.Error.AddGeneralErrorTag(959801137u, wpTraceContext.TraceCategory, PSErrorID.ActiveCacheUnsupportedQueuedMessageVersion.ToString(), PSErrorID.ActiveCacheUnsupportedQueuedMessageVersion, ex2.Version);
			throw new WinProjException(wpTraceContext, ex2.Message, ex2, ex2.Message, PSErrorID.ActiveCacheUnsupportedQueuedMessageVersion, ex2.Version);
		}
		catch (QueueMessageUnsupportedDataTypeException ex3)
		{
			if (wpTraceContext.ShouldTraceHigh)
			{
				wpTraceContext.Context.Error.SendTraceTag(959801138u, wpTraceContext.TraceCategory, ULSTraceLevel.High, wpTraceContext.GetTraceMessage(ex3.GetStringForULS()));
			}
			wpTraceContext.Error.AddGeneralErrorTag(959801139u, wpTraceContext.TraceCategory, PSErrorID.ActiveCacheUnsupportedQueueDataType.ToString(), PSErrorID.ActiveCacheUnsupportedQueueDataType, ex3.DbType.ToString());
			throw new WinProjException(wpTraceContext, ex3.Message, ex3, ex3.Message, PSErrorID.ActiveCacheUnsupportedQueueDataType, ex3.DbType.ToString());
		}
		catch (QueueMessageInvalidMessageTypeException ex4)
		{
			if (wpTraceContext.ShouldTraceHigh)
			{
				wpTraceContext.Context.Error.SendTraceTag(959801140u, wpTraceContext.TraceCategory, ULSTraceLevel.High, wpTraceContext.GetTraceMessage(ex4.GetStringForULS()));
			}
			wpTraceContext.Error.AddGeneralErrorTag(959801141u, wpTraceContext.TraceCategory, PSErrorID.ActiveCacheInvalidQueuedMessageType.ToString(), PSErrorID.ActiveCacheInvalidQueuedMessageType, ex4.MessageId, ex4.MessageType.ToString());
			throw new WinProjException(wpTraceContext, ex4.Message, ex4, ex4.Message, PSErrorID.ActiveCacheInvalidQueuedMessageType, ex4.MessageId, ex4.MessageType.ToString());
		}
	}
}
