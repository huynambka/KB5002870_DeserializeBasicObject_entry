using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class CustomFieldValues
{
	private WinProjTraceContext _wpTraceContext;

	private Guid _projGuid;

	private DataStoreEnum _store;

	private DateTime _modDate;

	private int _modRevCounter;

	private P12ContainerHeader _cntrHeader;

	private WinProjDal _winProjDal;

	private Dictionary<int, CustomFieldMetadata> _cfMetadata = new Dictionary<int, CustomFieldMetadata>();

	private Guid _entityGuid;

	private Guid _sessionGuid;

	private Guid _checkOutByResUid;

	private string _sessionDescription;

	private bool _isNewProject;

	private Guid _projectOwnerGuid;

	internal Guid EntityGuid => _entityGuid;

	internal CustomFieldValues(WinProjTraceContext wpTraceContext)
	{
		_wpTraceContext = wpTraceContext;
	}

	internal void ProcessCustomFieldValues(Guid projGuid, string projName, DataStoreEnum store, Guid jobGuid, DateTime modDate, int revRank, int modRevCounter, byte[] cntrBytes, Microsoft.Office.Project.Server.Library.Project.ProjectType projectType, Guid sessionGuid, Guid checkOutByResUid, string sessionDescription, bool isNewProject, Guid projectOwnerGuid, short dataFormatVersion, string winprojBuildNumber)
	{
		_projGuid = projGuid;
		_store = store;
		_modDate = modDate;
		_modRevCounter = modRevCounter;
		_sessionGuid = sessionGuid;
		_checkOutByResUid = checkOutByResUid;
		_sessionDescription = sessionDescription;
		_isNewProject = isNewProject;
		_projectOwnerGuid = projectOwnerGuid;
		_winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, _store);
		using MemoryStream memoryStream = new MemoryStream(cntrBytes);
		using BinaryReader reader = new BinaryReader(memoryStream, Encoding.Unicode);
		P12Deserializer p12Deserializer = new P12Deserializer(_wpTraceContext, projGuid, projName, isEGlobal: false, _modDate, revRank, _modRevCounter, memoryStream, _isNewProject, _winProjDal, new WinProjSynchronousSaveProcessor(_wpTraceContext), jobGuid, null, _sessionGuid, _checkOutByResUid, _sessionDescription, projectType, _projectOwnerGuid, reader, WinProjUtility.GetWinProjProjectData(winprojBuildNumber), winprojBuildNumber);
		_cntrHeader = p12Deserializer.ReadContainerHeader();
		Guid entityTypeGuid = _cntrHeader.ContainerInfo.EntityTypeGuid;
		ReadCustomFieldMetadata(entityTypeGuid);
		if (!_cntrHeader.HasCustomData)
		{
			throw new Exception("Container does not have custom field values");
		}
		if (!_cntrHeader.HasFixedPids)
		{
			throw new Exception("Container does not have fixed pids");
		}
		if (1 != _cntrHeader.FixedPidsCount)
		{
			throw new Exception("Container does not have exactly one fixed pid");
		}
		if (_cntrHeader.HasBoolPids)
		{
			throw new Exception("Container has bool pids");
		}
		string output = string.Format(CultureInfo.InvariantCulture, "CFSB: {0} save of {1} custom field values", new object[2]
		{
			"Starting",
			_cntrHeader.ContainerID.ToString()
		});
		ULS.SendTraceTag(1680957800u, ULSCat.msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose, output);
		DateTime utcNow = DateTime.UtcNow;
		p12Deserializer.ProcessCustomFieldValuesContainerData(_cntrHeader, this);
		p12Deserializer.PostProcess(isFirstPacket: true, isLastPacket: true);
		DateTime utcNow2 = DateTime.UtcNow;
		output = string.Format(CultureInfo.InvariantCulture, "CFSB: {0} save of {1} custom field values. Total time {2} ms", new object[3]
		{
			"Finished",
			_cntrHeader.ContainerID.ToString(),
			(utcNow2 - utcNow).TotalMilliseconds
		});
		ULS.SendTraceTag(1680957801u, ULSCat.msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose, output);
	}

	internal void BeginRow()
	{
	}

	internal void EndRow()
	{
	}

	internal void AddFixedPropertyValue(Property prop, object val)
	{
		if (_cntrHeader.ContainerInfo.GuidPid == prop.WinprojPid)
		{
			_entityGuid = (Guid)val;
			return;
		}
		throw new Exception("Invalid data format");
	}

	internal List<SProcCommand> AddCFValue(CustomFieldMetadata cfmd, object propVal, object graphicalIndicator)
	{
		List<SProcCommand> list = new List<SProcCommand>(10);
		SProcCommand sProcCommand = null;
		if (propVal == null && DBNull.Value == graphicalIndicator)
		{
			sProcCommand = CreateDeleteValuesBatchItem(cfmd);
			list.Add(sProcCommand);
		}
		else if (propVal is ICollection collection)
		{
			if (1 < cfmd.MaxValues && (cfmd.ContainerID == ContainerID.Project || cfmd.ContainerID == ContainerID.Resource))
			{
				sProcCommand = CreateBatchItemForMultiValueCFValue(cfmd, collection, graphicalIndicator);
				list.Add(sProcCommand);
			}
			else
			{
				bool mayBeUpdate = true;
				if (1 < cfmd.MaxValues)
				{
					sProcCommand = CreateDeleteValuesBatchItem(cfmd);
					list.Add(sProcCommand);
					mayBeUpdate = false;
				}
				foreach (object item in collection)
				{
					sProcCommand = CreateBatchItemForNewOrUpdatedCFValue(cfmd, item, graphicalIndicator, mayBeUpdate);
					list.Add(sProcCommand);
				}
			}
		}
		else
		{
			sProcCommand = CreateBatchItemForNewOrUpdatedCFValue(cfmd, propVal, graphicalIndicator, mayBeUpdate: true);
			list.Add(sProcCommand);
		}
		return list;
	}

	internal CustomFieldMetadata GetCFMetadata(int pid)
	{
		CustomFieldMetadata result = null;
		ushort num = (ushort)(pid & 0xFFFF);
		if (_cfMetadata.ContainsKey(pid))
		{
			result = _cfMetadata[pid];
		}
		else if (32768 > num && ContainerID.Project == _cntrHeader.ContainerID)
		{
			pid = WinProjUtility.GetProjectPredefinedEnterpriseCustomField(pid);
			if (_cfMetadata.ContainsKey(pid))
			{
				result = _cfMetadata[pid];
			}
		}
		return result;
	}

	private void ReadCustomFieldMetadata(Guid entityTypeGuid)
	{
		ContainerID cntrId = ContainerID.Assignment;
		if (WinProjConsts.AssignmentEntityTypeGuid == entityTypeGuid)
		{
			cntrId = ContainerID.Assignment;
		}
		else if (WinProjConsts.ResourceEntityTypeGuid == entityTypeGuid || WinProjConsts.EntResourceEntityTypeGuid == entityTypeGuid)
		{
			cntrId = ContainerID.Resource;
		}
		else if (WinProjConsts.ProjectEntityTypeGuid == entityTypeGuid)
		{
			cntrId = ContainerID.Project;
		}
		else
		{
			if (!(WinProjConsts.TaskEntityTypeGuid == entityTypeGuid))
			{
				throw new Exception("Unsupported entity type: " + entityTypeGuid);
			}
			cntrId = ContainerID.Task;
		}
		IEnumerable<Tuple<Guid, ContainerID>> enumerable = WinProjUtility.LocalCustomFieldMetadataParameters.Where((Tuple<Guid, ContainerID> p) => p.Item2 == cntrId);
		IEnumerable<Tuple<Guid, ContainerID>> enumerable2 = WinProjUtility.EnterpriseCustomFieldMetadataParameters.Where((Tuple<Guid, ContainerID> p) => p.Item2 == cntrId);
		if (enumerable.Any() && enumerable2.Any())
		{
			WinProjUtility.ReadLocalAndEnterpriseCustomFieldsMetadata(_wpTraceContext, _cfMetadata, _winProjDal, _projGuid, enumerable, enumerable2);
			return;
		}
		throw new Exception("Unsupported entity type: " + entityTypeGuid);
	}

	private SProcCommand CreateBatchItemForMultiValueCFValue(CustomFieldMetadata cfmd, ICollection values, object graphicalIndicator)
	{
		string updateMultiValueCustomFieldValuesSPName = Metadata.GetUpdateMultiValueCustomFieldValuesSPName(cfmd.ContainerID);
		List<SProcCommand.Parameter> list = new List<SProcCommand.Parameter>(8);
		list.Add(new SProcCommand.Parameter("@PROJ_UID", _projGuid, DbType.Guid));
		if (ContainerID.Project != _cntrHeader.ContainerID)
		{
			list.Add(new SProcCommand.Parameter(Metadata.GetContainerInfo(_cntrHeader.ContainerID).GuidParamName, _entityGuid, DbType.Guid));
		}
		list.Add(new SProcCommand.Parameter("@MD_PROP_UID", cfmd.Guid, DbType.Guid));
		list.Add(new SProcCommand.Parameter("@MD_PROP_ID", cfmd.Pid, DbType.Int32));
		list.Add(new SProcCommand.Parameter("@FIELD_TYPE_ENUM", (byte)cfmd.PropertyType, DbType.Byte));
		list.Add(new SProcCommand.Parameter(_winProjDal.CreateStoredProcedureTableParameter("@CODEVALUES", PSDatabaseUtility.IEnumerableToSqlDataRecords(values, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray")));
		list.Add(new SProcCommand.Parameter("@INDICATOR_VALUE", graphicalIndicator, DbType.Int32));
		list.Add(new SProcCommand.Parameter("@MOD_REV_COUNTER", _modRevCounter, DbType.Int32));
		return new SProcCommand(updateMultiValueCustomFieldValuesSPName, list);
	}

	private SProcCommand CreateBatchItemForNewOrUpdatedCFValue(CustomFieldMetadata cfmd, object propVal, object graphicalIndicator, bool mayBeUpdate)
	{
		List<SProcCommand.Parameter> list = new List<SProcCommand.Parameter>(12);
		list.Add(new SProcCommand.Parameter("@CUSTOM_FIELD_UID", PSUtility.NewSequentialUid(), DbType.Guid));
		list.Add(new SProcCommand.Parameter("@PROJ_UID", _projGuid, DbType.Guid));
		if (ContainerID.Project != _cntrHeader.ContainerID)
		{
			list.Add(new SProcCommand.Parameter(Metadata.GetContainerInfo(_cntrHeader.ContainerID).GuidParamName, _entityGuid, DbType.Guid));
		}
		list.Add(new SProcCommand.Parameter("@MD_PROP_UID", cfmd.Guid, DbType.Guid));
		list.Add(new SProcCommand.Parameter("@MD_PROP_ID", cfmd.Pid, DbType.Int32));
		list.Add(new SProcCommand.Parameter("@FIELD_TYPE_ENUM", (byte)cfmd.PropertyType, DbType.Byte));
		list.Add(new SProcCommand.Parameter("@CREATED_DATE", _modDate, DbType.DateTime));
		list.Add(new SProcCommand.Parameter("@CREATED_REV_COUNTER", _modRevCounter, DbType.Int32));
		list.Add(new SProcCommand.Parameter("@MOD_DATE", _modDate, DbType.DateTime));
		list.Add(new SProcCommand.Parameter("@MOD_REV_COUNTER", _modRevCounter, DbType.Int32));
		list.Add(new SProcCommand.Parameter("@INDICATOR_VALUE", graphicalIndicator, DbType.Int32));
		SProcCommand.Parameter parameter = new SProcCommand.Parameter("@CODE_VALUE", DBNull.Value, DbType.Guid);
		list.Add(parameter);
		SProcCommand.Parameter parameter2 = new SProcCommand.Parameter("@NUM_VALUE", DBNull.Value, DbType.Decimal);
		list.Add(parameter2);
		SProcCommand.Parameter parameter3 = new SProcCommand.Parameter("@DATE_VALUE", DBNull.Value, DbType.DateTime);
		list.Add(parameter3);
		SProcCommand.Parameter parameter4 = new SProcCommand.Parameter("@FLAG_VALUE", DBNull.Value, DbType.Boolean);
		list.Add(parameter4);
		SProcCommand.Parameter parameter5 = new SProcCommand.Parameter("@DUR_VALUE", DBNull.Value, DbType.Int32);
		list.Add(parameter5);
		SProcCommand.Parameter parameter6 = new SProcCommand.Parameter("@DUR_FMT", DBNull.Value, DbType.Byte);
		list.Add(parameter6);
		SProcCommand.Parameter parameter7 = new SProcCommand.Parameter("@TEXT_VALUE", DBNull.Value, DbType.String);
		list.Add(parameter7);
		if (cfmd.HasLookupTable)
		{
			if (propVal != null && DBNull.Value != propVal && !(propVal is Guid))
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Expected lookup table guid as value for custom field pid ", cfmd.Pid, " but got ", propVal, " for entity ", _entityGuid), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Expected lookup table guid as value for custom field pid ", cfmd.Pid, " but got ", propVal, " for entity ", _entityGuid));
			}
			parameter.Value = propVal;
		}
		else if (CustomField.LocalType.Cost == cfmd.PropertyType || CustomField.LocalType.Number == cfmd.PropertyType)
		{
			if (propVal != null && DBNull.Value != propVal && !(propVal is decimal))
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Expected decimal as value for custom field pid ", cfmd.Pid, " but got ", propVal, " for entity ", _entityGuid), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Expected decimal as value for custom field pid ", cfmd.Pid, " but got ", propVal, " for entity ", _entityGuid));
			}
			parameter2.Value = propVal;
		}
		else if (CustomField.LocalType.Date == cfmd.PropertyType || CustomField.LocalType.StartDate == cfmd.PropertyType || CustomField.LocalType.FinishDate == cfmd.PropertyType)
		{
			if (propVal != null && DBNull.Value != propVal && !(propVal is DateTime))
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Expected datetime as value for custom field pid ", cfmd.Pid, " but got ", propVal, " for entity ", _entityGuid), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Expected datetime as value for custom field pid ", cfmd.Pid, " but got ", propVal, " for entity ", _entityGuid));
			}
			parameter3.Value = propVal;
		}
		else if (CustomField.LocalType.Flag == cfmd.PropertyType)
		{
			if (propVal != null && DBNull.Value != propVal && !(propVal is bool))
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Expected boolean as value for custom field pid ", cfmd.Pid, " but got ", propVal, " for entity ", _entityGuid), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Expected boolean as value for custom field pid ", cfmd.Pid, " but got ", propVal, " for entity ", _entityGuid));
			}
			parameter4.Value = propVal;
		}
		else if (CustomField.LocalType.Duration == cfmd.PropertyType)
		{
			if (propVal != null && DBNull.Value != propVal)
			{
				if (!(propVal is DurationValue))
				{
					throw new WinProjException(_wpTraceContext, string.Concat("Expected DurationValue as value for custom field pid ", cfmd.Pid, " but got ", propVal, " for entity ", _entityGuid), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Expected DurationValue as value for custom field pid ", cfmd.Pid, " but got ", propVal, " for entity ", _entityGuid));
				}
				DurationValue durationValue = (DurationValue)propVal;
				parameter5.Value = durationValue.DurValue;
				parameter6.Value = durationValue.DurFormat;
			}
		}
		else if (CustomField.LocalType.Text == cfmd.PropertyType)
		{
			if (propVal != null && DBNull.Value != propVal && !(propVal is string))
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Expected string as value for custom field pid ", cfmd.Pid, " but got ", propVal, " for entity ", _entityGuid), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Expected string as value for custom field pid ", cfmd.Pid, " but got ", propVal, " for entity ", _entityGuid));
			}
			parameter7.Value = propVal;
		}
		string spName = ((!mayBeUpdate) ? Metadata.GetCreateEntityCustomFieldValueSPName(_cntrHeader.ContainerID) : Metadata.GetCreateOrUpdateEntityCustomFieldValueSPName(_cntrHeader.ContainerID));
		return new SProcCommand(spName, list);
	}

	private SProcCommand CreateDeleteValuesBatchItem(CustomFieldMetadata cfmd)
	{
		List<SProcCommand.Parameter> list = new List<SProcCommand.Parameter>();
		list.Add(new SProcCommand.Parameter("@PROJ_UID", _projGuid, DbType.Guid));
		if (ContainerID.Project != _cntrHeader.ContainerID)
		{
			list.Add(new SProcCommand.Parameter(_cntrHeader.ContainerInfo.GuidParamName, _entityGuid, DbType.Guid));
		}
		list.Add(new SProcCommand.Parameter("@MD_PROP_UID", cfmd.Guid, DbType.Guid));
		list.Add(new SProcCommand.Parameter("@DELETED_DATE", _modDate, DbType.DateTime));
		list.Add(new SProcCommand.Parameter("@DELETED_REV_COUNTER", _modRevCounter, DbType.Int32));
		return new SProcCommand(Metadata.GetDeleteEntityCustomFieldValuesForPropSPName(_cntrHeader.ContainerID), list);
	}
}
