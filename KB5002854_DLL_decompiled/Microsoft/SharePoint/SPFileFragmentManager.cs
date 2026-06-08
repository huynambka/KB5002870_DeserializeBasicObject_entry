using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPFileFragmentManager
{
	private SPFile m_file;

	private long m_maxrows;

	private SPBasePermissions m_writePermMask = SPBasePermissions.ViewListItems | SPBasePermissions.EditListItems | SPBasePermissions.Open;

	private SPBasePermissions m_readPermMask = SPBasePermissions.ViewListItems | SPBasePermissions.Open;

	private SPBasePermissions m_deletePermMask = SPBasePermissions.ViewListItems | SPBasePermissions.EditListItems | SPBasePermissions.Open;

	internal static Guid s_Partition0 = Guid.Empty;

	internal static Guid s_Partition1 = new Guid("383adc0b-e66e-4438-95e6-e39ef9720122");

	internal static Guid s_Partition2 = new Guid("7808f4dd-2385-49d6-b7ce-37aca5e43602");

	internal static Guid s_Partition3 = new Guid("2a965d98-08e7-41f2-ab64-9f17c2c3c497");

	internal static Guid s_Partition4 = new Guid("4ec1ef13-0b47-4707-9376-3f0f10d0228d");

	internal static Guid s_Partition5 = new Guid("bbd4e3c0-21b4-463d-9279-9c5a9406aa8f");

	internal static Guid s_Partition6 = new Guid("134ab3f4-cdcb-4260-925a-0d02e3d25c88");

	public long MaxRows
	{
		get
		{
			return m_maxrows;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
			if (value < 0)
			{
				throw SPUtility.GetStandardArgumentException("value");
			}
			m_maxrows = value;
		}
	}

	public long MaxSize
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return long.MaxValue;
		}
	}

	public long DoubleMaxSize
	{
		get
		{
			if (MaxSize > 4611686018427387903L)
			{
				return long.MaxValue;
			}
			return MaxSize * 2;
		}
	}

	public SPFile File => m_file;

	public int ReadChunkSize => SPUtility.GetLargeObjChunkSize();

	public int WriteChunkSize
	{
		get
		{
			SPWebService contentService = SPWebService.ContentService;
			if (contentService != null)
			{
				return contentService.LargeFileChunkSize;
			}
			return 5209920;
		}
	}

	public SPFileFragmentManager(SPFile file)
	{
		if (file == null)
		{
			throw SPUtility.GetStandardArgumentNullException("file");
		}
		m_file = file;
		m_maxrows = 4500L;
	}

	public SPFileFragmentPartition GetFileFragmentPartition(string applicationName)
	{
		int sqlId = PartitionDefinition.Get(applicationName).SqlId;
		return new SPFileFragmentPartition(BitConverter.GetBytes(sqlId));
	}

	private void PermissionCheck(SPBasePermissions permMask)
	{
		if ((!File.PropertiesInitialized || permMask != m_readPermMask) && permMask != (File.EffectiveRawPermissions & permMask))
		{
			SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException());
		}
	}

	private SqlParameter BindDataToSqlCommand(SqlCommand cmd, string paramName, byte[] data)
	{
		SqlParameter sqlParameter = cmd.Parameters.Add(paramName, SqlDbType.VarBinary);
		sqlParameter.Value = data;
		sqlParameter.Size = ((data.Length < 8000) ? 8000 : (-1));
		return sqlParameter;
	}

	private void ResetSqlCommand(SqlCommand cmd)
	{
		cmd.Parameters.Clear();
		cmd.CommandType = CommandType.Text;
		cmd.CommandText = "\r\nSET NOCOUNT ON; SET @RET=0;";
	}

	private SqlParameter BindCommonParameters(SqlCommand cmd)
	{
		cmd.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = File.Web.Site.ID;
		cmd.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = File.Web.ID;
		cmd.Parameters.Add("@DocVersion", SqlDbType.Int).Value = File.DocVersion;
		cmd.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = File.ContentVersion;
		cmd.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = File.UniqueId;
		cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = File.Web.CurrentUser.ID;
		SqlParameter sqlParameter = cmd.Parameters.Add("@RET", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		return sqlParameter;
	}

	private static SqlDataReader ExecuteReaderForFragment(SqlSession session, SqlCommand cmd)
	{
		using SqlQueryData monitoringData = new SqlQueryData();
		return session.ExecuteReader(cmd, CommandBehavior.SequentialAccess, monitoringData, retryForDeadLock: true);
	}

	private void ExecuteNonQueryAcrossTrans(SqlSession session, SqlCommand cmd)
	{
		try
		{
			session.ExecuteNonQuery(cmd);
		}
		catch (SqlException ex)
		{
			if (ex.Number != 266)
			{
				throw;
			}
		}
	}

	public static void HandleSqlResult(int returnValue)
	{
		if (returnValue != 0)
		{
			ULS.SendTraceTag(1718630448u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Error {0} in file fragment operation.", returnValue);
		}
		switch (returnValue)
		{
		case 5:
			SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException());
			break;
		case 164:
			throw new SPQueryThrottledException();
		case 2:
			throw new FileNotFoundException();
		case 1816:
			throw new SPException(SPResource.GetString("SiteLockedOrOverquota"), -2147023080);
		case 212:
			throw new UnauthorizedAccessException(SPResource.GetString("SiteLockedOrOverquota"));
		case 4317:
			throw new InvalidOperationException();
		case 33:
			throw new BadImageFormatException(SPResource.GetString("FileOrFragmentOutOfSync"));
		case 32:
			throw new AccessViolationException(SPResource.GetString("FileOrFragmentOutOfSync"));
		case 87:
			throw SPUtility.GetStandardArgumentException("SPFileFragmentManager");
		case 1398:
			throw new SPException(SPResource.GetString("FileOrFragmentOutOfSync"), (int)SPWin32ErrorHelper.HresultFromWin32(1398u));
		case 21:
			throw new SPException(SPResource.GetString("FileOrFragmentOutOfSync"), -2130575339);
		default:
			ULS.SendTraceTag(880441654u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Caught unrecognized error {0} in HandleSqlResult().", returnValue);
			throw new SPException();
		case 0:
			break;
		}
	}

	public long GetEffectiveMax(bool doubleMax, long curSizeToWrite)
	{
		long num = (doubleMax ? DoubleMaxSize : MaxSize);
		if (num <= curSizeToWrite)
		{
			ULS.SendTraceTag(1731750713u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Trying to write {0} bytes to cell storage with max set to {1}.", curSizeToWrite, num);
			throw new SPQueryThrottledException();
		}
		return num - curSizeToWrite;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public SPFileFragmentId[] SaveOneSmallFragment(SPFileFragment frag, SPFileFragmentOperation saveOp, bool doubleMaxSize)
	{
		if (frag == null)
		{
			throw SPUtility.GetStandardArgumentNullException("frag");
		}
		PermissionCheck(m_writePermMask);
		SPFileFragmentId[] array = new SPFileFragmentId[1];
		using SqlCommand sqlCommand = new SqlCommand();
		ResetSqlCommand(sqlCommand);
		SqlParameter sqlParameter = BindCommonParameters(sqlCommand);
		SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@PartitionForLogChange", frag.Partition);
		sqlCommand.Parameters.Add("@MaxSizeInBytes", SqlDbType.BigInt).Value = GetEffectiveMax(doubleMaxSize, frag.Size);
		sqlCommand.CommandText += "\r\nEXEC dbo.proc_LogChangeForFileFragments @SiteId, @WebId, @DocId, @PartitionForLogChange\r\nBEGIN TRAN\r\nEXEC @RET = dbo.proc_FileFragmentPermissionCheck @SiteId, @DocId, @UserId, @DocVersion, @ContentVersion, @PartitionForLogChange, @MaxSizeInBytes\r\nIF @RET <> 0 GOTO cleanup";
		SaveFragmentSmall(sqlCommand, frag, frag.Id, (saveOp == SPFileFragmentOperation.SaveByTag) ? "dbo.proc_SaveFileFragmentByTag" : "dbo.proc_SaveFileFragmentById", 0);
		sqlCommand.CommandText += string.Format(CultureInfo.InvariantCulture, "\r\nDECLARE @quotaOrLockStatus int; SELECT @quotaOrLockStatus = dbo.fn_IsOverQuotaOrWriteLocked(@SiteId)\r\nIF @quotaOrLockStatus = 1 BEGIN SET @RET = {0}; GOTO cleanup END\r\nELSE IF @quotaOrLockStatus > 1 BEGIN SET @RET = {1}; GOTO cleanup END                    \r\nIF @QuotaChange0 <> 0 EXEC dbo.proc_QMChangeSiteDiskUsedAndContentTimestamp @SiteId, @QuotaChange0, 0{2}\r\ncleanup: IF @RET = 0 COMMIT ELSE ROLLBACK", new object[3] { 1816, 212, ", @DocId" });
		ExecuteNonQueryAcrossTrans(File.Web.Site.SqlSession, sqlCommand);
		HandleSqlResult((int)sqlParameter.Value);
		array[0] = new SPFileFragmentId(sqlCommand.Parameters["@NewId0"]);
		return array;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public SPFileFragmentId[] SaveFragments(SPFileFragment[] fragments, SPFileFragmentOperation[] saveOps)
	{
		return SaveFragments(fragments, saveOps, doubleMaxSize: false);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public SPFileFragmentId[] SaveFragments(SPFileFragment[] fragments, SPFileFragmentOperation[] saveOps, bool doubleMaxSize)
	{
		if (fragments == null || saveOps == null || fragments.Length != saveOps.Length || fragments.Length == 0)
		{
			throw SPUtility.GetStandardArgumentNullException("fragments");
		}
		if (fragments.Length == 1 && fragments[0].Size < WriteChunkSize)
		{
			return SaveOneSmallFragment(fragments[0], saveOps[0], doubleMaxSize);
		}
		PermissionCheck(m_writePermMask);
		SPFileFragmentId[] newIds = new SPFileFragmentId[fragments.Length];
		PersistentSqlSession persistentSqlSession = null;
		SqlCommand sqlCommand = null;
		try
		{
			persistentSqlSession = File.Web.Site.CreatePersistentSqlSession();
			sqlCommand = new SqlCommand();
			ResetSqlCommand(sqlCommand);
			SqlParameter sqlParameter = BindCommonParameters(sqlCommand);
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			long num4 = 0L;
			for (int i = 0; i < fragments.Length && fragments[i] != null; i++)
			{
				num4 += fragments[i].Size;
			}
			SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@PartitionForLogChange", fragments[0].Partition);
			sqlCommand.Parameters.Add("@MaxSizeInBytes", SqlDbType.BigInt).Value = GetEffectiveMax(doubleMaxSize, num4);
			sqlCommand.CommandText += "\r\nEXEC dbo.proc_LogChangeForFileFragments @SiteId, @WebId, @DocId, @PartitionForLogChange\r\nBEGIN TRAN\r\nEXEC @RET = dbo.proc_FileFragmentPermissionCheck @SiteId, @DocId, @UserId, @DocVersion, @ContentVersion, @PartitionForLogChange, @MaxSizeInBytes\r\nIF @RET <> 0 GOTO cleanup";
			for (int j = 0; j < fragments.Length; j++)
			{
				if (fragments[j] == null)
				{
					throw SPUtility.GetStandardArgumentNullException("fragments");
				}
				if (fragments[j].Size < WriteChunkSize)
				{
					SaveFragmentSmall(sqlCommand, fragments[j], fragments[j].Id, (saveOps[j] == SPFileFragmentOperation.SaveByTag) ? "dbo.proc_SaveFileFragmentByTag" : "dbo.proc_SaveFileFragmentById", j);
					num3 += fragments[j].Size;
					if (num3 > WriteChunkSize || j == fragments.Length - 1 || fragments[j + 1].Size >= WriteChunkSize || sqlCommand.Parameters.Count > 2000)
					{
						sqlCommand.CommandText += "\r\ncleanup: IF @RET <> 0 ROLLBACK";
						ExecuteNonQueryAcrossTrans(persistentSqlSession, sqlCommand);
						HandleSqlResult((int)sqlParameter.Value);
						for (int k = num2; k <= j; k++)
						{
							string text = k.ToString(CultureInfo.InvariantCulture);
							newIds[k] = new SPFileFragmentId(sqlCommand.Parameters["@NewId" + text]);
							int num5 = (int)sqlCommand.Parameters["@QuotaChange" + text].Value;
							num += ((fragments[k].Size > ReadChunkSize) ? (num5 + fragments[k].Size - ReadChunkSize) : num5);
						}
						num3 = 0;
						num2 = j + 1;
						ResetSqlCommand(sqlCommand);
						sqlParameter = BindCommonParameters(sqlCommand);
					}
				}
				else
				{
					SaveFragmentBig(persistentSqlSession, sqlCommand, fragments[j], fragments[j].Id, (saveOps[j] == SPFileFragmentOperation.SaveByTag) ? "dbo.proc_SaveFileFragmentByTag" : "dbo.proc_SaveFileFragmentById", j, sqlParameter, ref newIds, out var totalQuotaChange);
					num += totalQuotaChange;
					num3 = 0;
					num2 = j + 1;
					ResetSqlCommand(sqlCommand);
					sqlParameter = BindCommonParameters(sqlCommand);
				}
			}
			ResetSqlCommand(sqlCommand);
			sqlParameter = BindCommonParameters(sqlCommand);
			sqlCommand.Parameters.Add("@QuotaChange", SqlDbType.Int).Value = num;
			sqlCommand.CommandText += string.Format(CultureInfo.InvariantCulture, "\r\nDECLARE @quotaOrLockStatus int; SELECT @quotaOrLockStatus = dbo.fn_IsOverQuotaOrWriteLocked(@SiteId)\r\nIF @quotaOrLockStatus = 1 BEGIN SET @RET = {0}; GOTO cleanup END\r\nELSE IF @quotaOrLockStatus > 1 BEGIN SET @RET = {1}; GOTO cleanup END                    \r\nIF @QuotaChange <> 0 EXEC dbo.proc_QMChangeSiteDiskUsedAndContentTimestamp @SiteId, @QuotaChange, 0{2}\r\ncleanup: IF @RET = 0 COMMIT ELSE ROLLBACK", new object[3] { 1816, 212, ", @DocId" });
			ExecuteNonQueryAcrossTrans(persistentSqlSession, sqlCommand);
			HandleSqlResult((int)sqlParameter.Value);
			return newIds;
		}
		finally
		{
			sqlCommand?.Dispose();
			persistentSqlSession?.Dispose();
		}
	}

	private void SaveFragmentSmall(SqlCommand cmd, SPFileFragment fragment, SPFileFragmentId inputId, string sprocName, int returnIndex)
	{
		string text = returnIndex.ToString(CultureInfo.InvariantCulture);
		int num = 0;
		string text2 = num.ToString(CultureInfo.InvariantCulture);
		SPFileFragmentId.BindToSqlCommand(cmd, "@Id" + text, inputId);
		SPFileFragmentPartition.BindToSqlCommand(cmd, "@Partition" + text, fragment.Partition);
		SPFileFragmentTag.BindToSqlCommand(cmd, "@Tag" + text, fragment.Tag);
		SqlParameter sqlParameter = cmd.Parameters.Add("@NewId" + text, SqlDbType.BigInt);
		sqlParameter.Value = DBNull.Value;
		sqlParameter.Direction = ParameterDirection.InputOutput;
		if (fragment.Data.CanSeek)
		{
			fragment.Data.Seek(fragment.Offset, SeekOrigin.Begin);
		}
		byte[] array = null;
		array = ((fragment.Size <= ReadChunkSize) ? new byte[fragment.Size] : new byte[ReadChunkSize]);
		if (array.Length != fragment.Data.Read(array, 0, array.Length))
		{
			throw new IOException(SPResource.GetString("CouldNotReadFileFragment"));
		}
		cmd.Parameters.Add("@Size" + text + "_" + text2, SqlDbType.Int).Value = array.Length;
		BindDataToSqlCommand(cmd, "@Data" + text + "_" + text2, array);
		cmd.Parameters.Add("@QuotaChange" + text, SqlDbType.Int).Direction = ParameterDirection.Output;
		cmd.CommandText += string.Format(CultureInfo.InvariantCulture, "\r\nEXEC @RET = {0} @SiteId, @DocId, @DocVersion, @UserId, @Id{1}, @Partition{1}, @Tag{1}, @Data{1}_{2}, @Size{1}_{2}, @QuotaChange{1} OUTPUT, @NewId{1} OUTPUT\r\nIF @RET <> 0 GOTO cleanup", new object[3] { sprocName, text, text2 });
		int num2;
		for (int i = array.Length; i < fragment.Size; i += num2)
		{
			num++;
			text2 = num.ToString(CultureInfo.InvariantCulture);
			num2 = ((i + ReadChunkSize > fragment.Size) ? (fragment.Size - i) : ReadChunkSize);
			byte[] array2 = new byte[num2];
			if (num2 != fragment.Data.Read(array2, 0, num2))
			{
				throw new IOException(SPResource.GetString("CouldNotReadFileFragment"));
			}
			BindDataToSqlCommand(cmd, "@Data" + text + "_" + text2, array2);
			cmd.Parameters.Add("@Size" + text + "_" + text2, SqlDbType.Int).Value = num2;
			cmd.CommandText += string.Format(CultureInfo.InvariantCulture, "\r\nEXEC @RET = dbo.proc_AppendFileFragmentDataById @SiteId, @DocId, @DocVersion, @UserId, @Partition{0}, @NewId{0}, @Data{0}_{1}, @Size{0}_{1}\r\nIF @RET <> 0 GOTO cleanup", new object[2] { text, text2 });
		}
	}

	private void SaveFragmentBig(SqlSession session, SqlCommand cmd, SPFileFragment frag, SPFileFragmentId inputId, string sprocName, int returnIndex, SqlParameter returnVal, ref SPFileFragmentId[] newIds, out int totalQuotaChange)
	{
		string text = returnIndex.ToString(CultureInfo.InvariantCulture);
		int num = 0;
		string text2 = num.ToString(CultureInfo.InvariantCulture);
		SPFileFragmentId.BindToSqlCommand(cmd, "@Id" + text, inputId);
		SPFileFragmentPartition.BindToSqlCommand(cmd, "@Partition" + text, frag.Partition);
		SPFileFragmentTag.BindToSqlCommand(cmd, "@Tag" + text, frag.Tag);
		SqlParameter sqlParameter = cmd.Parameters.Add("@NewId" + text, SqlDbType.BigInt);
		sqlParameter.Value = DBNull.Value;
		sqlParameter.Direction = ParameterDirection.InputOutput;
		if (frag.Data.CanSeek)
		{
			frag.Data.Seek(frag.Offset, SeekOrigin.Begin);
		}
		byte[] array = new byte[ReadChunkSize];
		if (ReadChunkSize != frag.Data.Read(array, 0, ReadChunkSize))
		{
			throw new IOException(SPResource.GetString("CouldNotReadFileFragment"));
		}
		cmd.Parameters.Add("@Size" + text + "_" + text2, SqlDbType.Int).Value = array.Length;
		BindDataToSqlCommand(cmd, "@Data" + text + "_" + text2, array);
		SqlParameter sqlParameter2 = cmd.Parameters.Add("@QuotaChange" + text, SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.Output;
		cmd.CommandText += string.Format(CultureInfo.InvariantCulture, "\r\nEXEC @RET = {0} @SiteId, @DocId, @DocVersion, @UserId, @Id{1}, @Partition{1}, @Tag{1}, @Data{1}_{2}, @Size{1}_{2}, @QuotaChange{1} OUTPUT, @NewId{1} OUTPUT\r\nIF @RET <> 0 GOTO cleanup", new object[3] { sprocName, text, text2 });
		cmd.CommandText += "\r\ncleanup: IF @RET <> 0 ROLLBACK";
		ExecuteNonQueryAcrossTrans(session, cmd);
		HandleSqlResult((int)returnVal.Value);
		newIds[returnIndex] = new SPFileFragmentId(sqlParameter);
		int num2 = (int)sqlParameter2.Value;
		int num3 = array.Length;
		int i = 0;
		while (num3 < frag.Size)
		{
			ResetSqlCommand(cmd);
			returnVal = BindCommonParameters(cmd);
			SPFileFragmentPartition.BindToSqlCommand(cmd, "@Partition" + text, frag.Partition);
			SPFileFragmentId.BindToSqlCommand(cmd, "@NewId" + text, newIds[returnIndex]);
			int num4;
			for (; i < WriteChunkSize; i += num4)
			{
				if (num3 >= frag.Size)
				{
					break;
				}
				num++;
				text2 = num.ToString(CultureInfo.InvariantCulture);
				num4 = ((num3 + ReadChunkSize > frag.Size) ? (frag.Size - num3) : ReadChunkSize);
				byte[] array2 = new byte[num4];
				if (num4 != frag.Data.Read(array2, 0, num4))
				{
					throw new IOException(SPResource.GetString("CouldNotReadFileFragment"));
				}
				BindDataToSqlCommand(cmd, "@Data" + text + "_" + text2, array2);
				cmd.Parameters.Add("@Size" + text + "_" + text2, SqlDbType.Int).Value = num4;
				cmd.CommandText += string.Format(CultureInfo.InvariantCulture, "\r\nEXEC @RET = dbo.proc_AppendFileFragmentDataById @SiteId, @DocId, @DocVersion, @UserId, @Partition{0}, @NewId{0}, @Data{0}_{1}, @Size{0}_{1}\r\nIF @RET <> 0 GOTO cleanup", new object[2] { text, text2 });
				num3 += num4;
			}
			cmd.CommandText += "\r\ncleanup: IF @RET <> 0 ROLLBACK";
			ExecuteNonQueryAcrossTrans(session, cmd);
			HandleSqlResult((int)returnVal.Value);
			i = 0;
		}
		totalQuotaChange = num2 + (frag.Size - ReadChunkSize);
	}

	public SPFileFragmentCollection GetAllFragments(SPFileFragmentPartition partition)
	{
		if (partition == null)
		{
			throw SPUtility.GetStandardArgumentNullException("partition");
		}
		PermissionCheck(m_readPermMask);
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = "dbo.proc_GetFileFragmentsById";
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("RETURN_VALUE", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = File.Web.Site.ID;
		sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = File.UniqueId;
		SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
		SPFileFragmentId.BindToSqlCommand(sqlCommand, "@Id", null);
		sqlCommand.Parameters.Add("@GetAfter", SqlDbType.Bit).Value = false;
		sqlCommand.Parameters.Add("@GetOnly", SqlDbType.Bit).Value = false;
		sqlCommand.Parameters.Add("@TopRows", SqlDbType.BigInt).Value = MaxRows + 1;
		sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = File.DocVersion;
		sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = File.ContentVersion;
		SPFileFragmentCollection sPFileFragmentCollection = new SPFileFragmentCollection();
		using (SqlDataReader dr = ExecuteReaderForFragment(File.Web.Site.SqlSession, sqlCommand))
		{
			try
			{
				sPFileFragmentCollection.AddFragments(this, dr);
				HandleSqlResult((int)sqlParameter.Value);
			}
			catch
			{
				sPFileFragmentCollection.Dispose();
				throw;
			}
		}
		return sPFileFragmentCollection;
	}

	public SPFileFragmentCollection GetFragmentsById(SPFileFragmentPartition partition, SPFileFragmentId[] fragmentIds)
	{
		if (fragmentIds == null)
		{
			throw SPUtility.GetStandardArgumentNullException("fragmentIds");
		}
		if (partition == null)
		{
			throw SPUtility.GetStandardArgumentNullException("partition");
		}
		PermissionCheck(m_readPermMask);
		PersistentSqlSession persistentSqlSession = null;
		SqlCommand sqlCommand = null;
		SPFileFragmentCollection sPFileFragmentCollection = new SPFileFragmentCollection();
		try
		{
			persistentSqlSession = File.Web.Site.CreatePersistentSqlSession();
			sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.Text;
			StringBuilder stringBuilder = new StringBuilder(200 * fragmentIds.Length);
			stringBuilder.Append("\r\nSET NOCOUNT ON; SET @RET = 0;");
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RET", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.Output;
			sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = File.Web.Site.ID;
			sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = File.UniqueId;
			SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
			sqlCommand.Parameters.Add("@GetAfter", SqlDbType.Bit).Value = false;
			sqlCommand.Parameters.Add("@GetOnly", SqlDbType.Bit).Value = true;
			sqlCommand.Parameters.Add("@TopRows", SqlDbType.BigInt).Value = 0;
			sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = File.DocVersion;
			sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = File.ContentVersion;
			for (int i = 0; i < fragmentIds.Length; i++)
			{
				if (fragmentIds[i] == null)
				{
					throw SPUtility.GetStandardArgumentNullException("fragmentIds");
				}
				string text = i.ToString(CultureInfo.InvariantCulture);
				SPFileFragmentId.BindToSqlCommand(sqlCommand, "@Id" + text, fragmentIds[i]);
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\nEXEC @RET = dbo.proc_GetFileFragmentsById @SiteId, @DocId, @Partition, @Id{0}, @TopRows, @GetAfter, @GetOnly, @DocVersion, @ContentVersion\r\nIF @RET <> 0 GOTO cleanup", new object[1] { text });
				if (sqlCommand.Parameters.Count <= 2000 && i != fragmentIds.Length - 1)
				{
					continue;
				}
				stringBuilder.Append("\r\ncleanup:");
				sqlCommand.CommandText = stringBuilder.ToString();
				using (SqlDataReader dr = ExecuteReaderForFragment(persistentSqlSession, sqlCommand))
				{
					try
					{
						sPFileFragmentCollection.AddFragments(this, dr);
						HandleSqlResult((int)sqlParameter.Value);
					}
					catch
					{
						sPFileFragmentCollection.Dispose();
						throw;
					}
				}
				ResetSqlCommand(sqlCommand);
				stringBuilder.Length = 0;
				stringBuilder.Append("\r\nSET NOCOUNT ON; SET @RET = 0;");
				sqlParameter = sqlCommand.Parameters.Add("@RET", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.Output;
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = File.Web.Site.ID;
				sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = File.UniqueId;
				SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
				sqlCommand.Parameters.Add("@GetAfter", SqlDbType.Bit).Value = false;
				sqlCommand.Parameters.Add("@GetOnly", SqlDbType.Bit).Value = true;
				sqlCommand.Parameters.Add("@TopRows", SqlDbType.BigInt).Value = 0;
				sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = File.DocVersion;
				sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = File.ContentVersion;
			}
			return sPFileFragmentCollection;
		}
		finally
		{
			sqlCommand?.Dispose();
			persistentSqlSession?.Dispose();
		}
	}

	public SPFileFragmentCollection GetLatestFragmentsByTag(SPFileFragmentPartition partition, SPFileFragmentTag[] tags)
	{
		return GetLatestFragmentsByTag(partition, tags, doColdFileCheck: true);
	}

	internal SPFileFragmentCollection GetLatestFragmentsByTag(SPFileFragmentPartition partition, SPFileFragmentTag[] tags, bool doColdFileCheck)
	{
		if (partition == null)
		{
			throw SPUtility.GetStandardArgumentNullException("partition");
		}
		if (tags == null)
		{
			throw SPUtility.GetStandardArgumentNullException("tags");
		}
		PermissionCheck(m_readPermMask);
		PersistentSqlSession persistentSqlSession = null;
		SqlCommand sqlCommand = null;
		SPFileFragmentCollection sPFileFragmentCollection = new SPFileFragmentCollection();
		try
		{
			persistentSqlSession = File.Web.Site.CreatePersistentSqlSession();
			sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.Text;
			StringBuilder stringBuilder = new StringBuilder(200 * tags.Length);
			stringBuilder.Append("\r\nSET NOCOUNT ON; SET @RET = 0;");
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RET", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.Output;
			sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = File.Web.Site.ID;
			sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = File.UniqueId;
			SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
			SPFileFragmentId.BindToSqlCommand(sqlCommand, "@AfterId", null);
			sqlCommand.Parameters.Add("@GetLatest", SqlDbType.Bit).Value = true;
			sqlCommand.Parameters.Add("@GetAfter", SqlDbType.Bit).Value = false;
			sqlCommand.Parameters.Add("@TopRows", SqlDbType.BigInt).Value = 0;
			sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = (doColdFileCheck ? ((object)File.DocVersion) : DBNull.Value);
			sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = File.ContentVersion;
			for (int i = 0; i < tags.Length; i++)
			{
				string text = i.ToString(CultureInfo.InvariantCulture);
				SPFileFragmentTag.BindToSqlCommand(sqlCommand, "@Tag" + text, tags[i]);
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\nEXEC @RET = dbo.proc_GetFileFragmentsByTag @SiteId, @DocId, @Partition, @Tag{0}, @TopRows, @AfterId, @GetLatest, @GetAfter, @Docversion, @ContentVersion\r\nIF @RET <> 0 GOTO cleanup", new object[1] { text });
				if (sqlCommand.Parameters.Count <= 2000 && i != tags.Length - 1)
				{
					continue;
				}
				stringBuilder.Append("\r\ncleanup:");
				sqlCommand.CommandText = stringBuilder.ToString();
				using (SqlDataReader dr = ExecuteReaderForFragment(persistentSqlSession, sqlCommand))
				{
					try
					{
						sPFileFragmentCollection.AddFragments(this, dr);
						HandleSqlResult((int)sqlParameter.Value);
					}
					catch
					{
						sPFileFragmentCollection.Dispose();
						throw;
					}
				}
				ResetSqlCommand(sqlCommand);
				stringBuilder.Length = 0;
				stringBuilder.Append("\r\nSET NOCOUNT ON; SET @RET = 0;");
				sqlParameter = sqlCommand.Parameters.Add("@RET", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.Output;
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = File.Web.Site.ID;
				sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = File.UniqueId;
				SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
				SPFileFragmentId.BindToSqlCommand(sqlCommand, "@AfterId", null);
				sqlCommand.Parameters.Add("@GetLatest", SqlDbType.Bit).Value = true;
				sqlCommand.Parameters.Add("@GetAfter", SqlDbType.Bit).Value = false;
				sqlCommand.Parameters.Add("@TopRows", SqlDbType.BigInt).Value = 0;
				sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = (doColdFileCheck ? ((object)File.DocVersion) : DBNull.Value);
				sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = File.ContentVersion;
			}
			return sPFileFragmentCollection;
		}
		finally
		{
			sqlCommand?.Dispose();
			persistentSqlSession?.Dispose();
		}
	}

	public SPFileFragmentCollection GetAllFragmentsByTag(SPFileFragmentPartition partition, SPFileFragmentTag tag)
	{
		if (partition == null)
		{
			throw SPUtility.GetStandardArgumentNullException("partition");
		}
		PermissionCheck(m_readPermMask);
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = "dbo.proc_GetFileFragmentsByTag";
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("RETURN_VALUE", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = File.Web.Site.ID;
		sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = File.UniqueId;
		SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
		SPFileFragmentTag.BindToSqlCommand(sqlCommand, "@Tag", tag);
		SPFileFragmentId.BindToSqlCommand(sqlCommand, "@AfterId", null);
		sqlCommand.Parameters.Add("@GetLatest", SqlDbType.Bit).Value = false;
		sqlCommand.Parameters.Add("@GetAfter", SqlDbType.Bit).Value = false;
		sqlCommand.Parameters.Add("@TopRows", SqlDbType.BigInt).Value = MaxRows + 1;
		sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = File.DocVersion;
		sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = File.ContentVersion;
		SPFileFragmentCollection sPFileFragmentCollection = new SPFileFragmentCollection();
		using (SqlDataReader dr = ExecuteReaderForFragment(File.Web.Site.SqlSession, sqlCommand))
		{
			try
			{
				sPFileFragmentCollection.AddFragments(this, dr);
				HandleSqlResult((int)sqlParameter.Value);
			}
			catch
			{
				sPFileFragmentCollection.Dispose();
				throw;
			}
		}
		return sPFileFragmentCollection;
	}

	public SPFileFragmentCollection GetAllFragmentsByTagAfterId(SPFileFragmentPartition partition, SPFileFragmentTag tag, SPFileFragmentId afterFragmentId)
	{
		if (partition == null)
		{
			throw SPUtility.GetStandardArgumentNullException("partition");
		}
		if (afterFragmentId == null)
		{
			throw SPUtility.GetStandardArgumentNullException("afterFragmentId");
		}
		PermissionCheck(m_readPermMask);
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = "dbo.proc_GetFileFragmentsByTag";
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("RETURN_VALUE", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = File.Web.Site.ID;
		sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = File.UniqueId;
		SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
		SPFileFragmentTag.BindToSqlCommand(sqlCommand, "@Tag", tag);
		SPFileFragmentId.BindToSqlCommand(sqlCommand, "@AfterId", afterFragmentId);
		sqlCommand.Parameters.Add("@GetLatest", SqlDbType.Bit).Value = false;
		sqlCommand.Parameters.Add("@GetAfter", SqlDbType.Bit).Value = true;
		sqlCommand.Parameters.Add("@TopRows", SqlDbType.BigInt).Value = MaxRows + 1;
		sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = File.DocVersion;
		sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = File.ContentVersion;
		SPFileFragmentCollection sPFileFragmentCollection = new SPFileFragmentCollection();
		using (SqlDataReader dr = ExecuteReaderForFragment(File.Web.Site.SqlSession, sqlCommand))
		{
			try
			{
				sPFileFragmentCollection.AddFragments(this, dr);
				HandleSqlResult((int)sqlParameter.Value);
			}
			catch
			{
				sPFileFragmentCollection.Dispose();
				throw;
			}
		}
		return sPFileFragmentCollection;
	}

	public SPFileFragmentCollection GetAllFragmentsAfterId(SPFileFragmentPartition partition, SPFileFragmentId afterFragmentId)
	{
		if (afterFragmentId == null)
		{
			throw SPUtility.GetStandardArgumentNullException("afterFragmentId");
		}
		if (partition == null)
		{
			throw SPUtility.GetStandardArgumentNullException("partition");
		}
		PermissionCheck(m_readPermMask);
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = "dbo.proc_GetFileFragmentsById";
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("RETURN_VALUE", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = File.Web.Site.ID;
		sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = File.UniqueId;
		SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
		SPFileFragmentId.BindToSqlCommand(sqlCommand, "@Id", afterFragmentId);
		sqlCommand.Parameters.Add("@GetAfter", SqlDbType.Bit).Value = true;
		sqlCommand.Parameters.Add("@GetOnly", SqlDbType.Bit).Value = false;
		sqlCommand.Parameters.Add("@TopRows", SqlDbType.BigInt).Value = MaxRows + 1;
		sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = File.DocVersion;
		sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = File.ContentVersion;
		SPFileFragmentCollection sPFileFragmentCollection = new SPFileFragmentCollection();
		using (SqlDataReader dr = ExecuteReaderForFragment(File.Web.Site.SqlSession, sqlCommand))
		{
			try
			{
				sPFileFragmentCollection.AddFragments(this, dr);
				HandleSqlResult((int)sqlParameter.Value);
			}
			catch
			{
				sPFileFragmentCollection.Dispose();
				throw;
			}
		}
		return sPFileFragmentCollection;
	}

	public void DeleteFragmentsByTag(SPFileFragmentPartition partition, SPFileFragmentTag[] tags)
	{
		if (tags == null)
		{
			throw SPUtility.GetStandardArgumentNullException("tags");
		}
		if (partition == null)
		{
			throw SPUtility.GetStandardArgumentNullException("partition");
		}
		PermissionCheck(m_deletePermMask);
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		StringBuilder stringBuilder = new StringBuilder(200 * tags.Length);
		stringBuilder.Append("\r\nSET NOCOUNT ON; DECLARE @totalQuotaChange bigint; DECLARE @thisQuotaChange bigint;\r\nSET @totalQuotaChange = 0; SET @RET = 0; BEGIN TRAN;\r\nEXEC @RET = dbo.proc_FileFragmentPermissionCheck @SiteId, @DocId, @UserId, @DocVersion, @ContentVersion, @Partition, 0\r\nIF @RET <> 0 GOTO cleanup");
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RET", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = File.Web.Site.ID;
		sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = File.DocVersion;
		sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = File.ContentVersion;
		sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = File.UniqueId;
		sqlCommand.Parameters.Add("@UserId", SqlDbType.Int).Value = File.Web.CurrentUser.ID;
		SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
		SPFileFragmentId.BindToSqlCommand(sqlCommand, "@Id", null);
		sqlCommand.Parameters.Add("@DeleteUntil", SqlDbType.Bit).Value = false;
		sqlCommand.Parameters.Add("@UpdateQuota", SqlDbType.Bit).Value = false;
		sqlCommand.Parameters.Add("@CheckPerms", SqlDbType.Bit).Value = false;
		for (int i = 0; i < tags.Length; i++)
		{
			string text = i.ToString(CultureInfo.InvariantCulture);
			SPFileFragmentTag.BindToSqlCommand(sqlCommand, "@Tag" + text, tags[i]);
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\nEXEC @RET = dbo.proc_DeleteFileFragmentsByTag @SiteId, @DocId, @DocVersion, @ContentVersion, @UserId, @Partition, @Tag{0}, @Id, @DeleteUntil, @CheckPerms, @UpdateQuota, @thisQuotaChange OUTPUT\r\nIF @RET <> 0 GOTO cleanup\r\nSET @totalQuotaChange = @totalQuotaChange + @thisQuotaChange", new object[1] { text });
		}
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\nDECLARE @quotaOrLockStatus int; SELECT @quotaOrLockStatus = dbo.fn_IsOverQuotaOrWriteLocked(@SiteId);\r\nIF @quotaOrLockStatus > 1 BEGIN SET @RET = {0}; GOTO cleanup END\r\nIF @totalQuotaChange <> 0 EXEC dbo.proc_QMChangeSiteDiskUsedAndContentTimestamp @SiteId, @totalQuotaChange, 0{1}\r\ncleanup: IF @RET = 0 COMMIT ELSE ROLLBACK", new object[2] { 212, ", @DocId" });
		sqlCommand.CommandText += stringBuilder.ToString();
		File.Web.Site.SqlSession.ExecuteNonQuery(sqlCommand);
		HandleSqlResult((int)sqlParameter.Value);
	}

	public void DeleteFragmentsByTagUntilId(SPFileFragmentPartition partition, SPFileFragmentTag tag, SPFileFragmentId untilFragmentId)
	{
		if (untilFragmentId == null)
		{
			throw SPUtility.GetStandardArgumentNullException("untilFragmentId");
		}
		if (partition == null)
		{
			throw SPUtility.GetStandardArgumentNullException("partition");
		}
		PermissionCheck(m_deletePermMask);
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = "dbo.proc_DeleteFileFragmentsByTag";
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("RETURN_VALUE", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = File.Web.Site.ID;
		sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = File.DocVersion;
		sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = File.ContentVersion;
		sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = File.UniqueId;
		sqlCommand.Parameters.Add("@UserId", SqlDbType.Int).Value = File.Web.CurrentUser.ID;
		SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
		SPFileFragmentTag.BindToSqlCommand(sqlCommand, "@Tag", tag);
		SPFileFragmentId.BindToSqlCommand(sqlCommand, "@Id", untilFragmentId);
		sqlCommand.Parameters.Add("@DeleteUntil", SqlDbType.Bit).Value = true;
		sqlCommand.Parameters.Add("@CheckPerms", SqlDbType.Bit).Value = true;
		sqlCommand.Parameters.Add("@UpdateQuota", SqlDbType.Bit).Value = true;
		sqlCommand.Parameters.Add("@QuotaChange", SqlDbType.BigInt).Direction = ParameterDirection.Output;
		File.Web.Site.SqlSession.ExecuteNonQuery(sqlCommand);
		HandleSqlResult((int)sqlParameter.Value);
	}

	public void DeleteFragmentsById(SPFileFragmentPartition partition, SPFileFragmentId[] fragmentIds)
	{
		if (fragmentIds == null)
		{
			throw SPUtility.GetStandardArgumentNullException("fragmentIds");
		}
		if (partition == null)
		{
			throw SPUtility.GetStandardArgumentNullException("partition");
		}
		PermissionCheck(m_deletePermMask);
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		StringBuilder stringBuilder = new StringBuilder(200 * fragmentIds.Length);
		stringBuilder.Append("\r\nSET NOCOUNT ON; DECLARE @totalQuotaChange bigint; DECLARE @thisQuotaChange bigint;\r\nSET @totalQuotaChange = 0; SET @RET = 0; BEGIN TRAN;\r\nEXEC @RET = dbo.proc_FileFragmentPermissionCheck @SiteId, @DocId, @UserId, @DocVersion, @ContentVersion, @Partition, 0\r\nIF @RET <> 0 GOTO cleanup");
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RET", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = File.Web.Site.ID;
		sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = File.DocVersion;
		sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = File.ContentVersion;
		sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = File.UniqueId;
		SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
		sqlCommand.Parameters.Add("@UserId", SqlDbType.Int).Value = File.Web.CurrentUser.ID;
		sqlCommand.Parameters.Add("@DeleteUntil", SqlDbType.Bit).Value = false;
		sqlCommand.Parameters.Add("@DeleteOnly", SqlDbType.Bit).Value = true;
		sqlCommand.Parameters.Add("@UpdateQuota", SqlDbType.Bit).Value = false;
		sqlCommand.Parameters.Add("@CheckPerms", SqlDbType.Bit).Value = false;
		for (int i = 0; i < fragmentIds.Length; i++)
		{
			if (fragmentIds[i] == null)
			{
				throw SPUtility.GetStandardArgumentNullException("fragmentIds");
			}
			string text = i.ToString(CultureInfo.InvariantCulture);
			SPFileFragmentId.BindToSqlCommand(sqlCommand, "@Id" + text, fragmentIds[i]);
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\nEXEC @RET = dbo.proc_DeleteFileFragmentsById @SiteId, @DocId, @DocVersion, @ContentVersion, @UserId, @Partition, @Id{0}, @DeleteUntil, @DeleteOnly, @CheckPerms, @UpdateQuota, @thisQuotaChange OUTPUT\r\nIF @RET <> 0 GOTO cleanup\r\nSET @totalQuotaChange = @totalQuotaChange + @thisQuotaChange", new object[1] { text });
		}
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\nDECLARE @quotaOrLockStatus int; SELECT @quotaOrLockStatus = dbo.fn_IsOverQuotaOrWriteLocked(@SiteId)\r\nIF @quotaOrLockStatus > 1 BEGIN SET @RET = {0}; GOTO cleanup END\r\nIF @totalQuotaChange <> 0 EXEC dbo.proc_QMChangeSiteDiskUsedAndContentTimestamp @SiteId, @totalQuotaChange, 0{1}\r\ncleanup: IF @RET = 0 COMMIT ELSE ROLLBACK", new object[2] { 212, ", @DocId" });
		sqlCommand.CommandText += stringBuilder.ToString();
		File.Web.Site.SqlSession.ExecuteNonQuery(sqlCommand);
		HandleSqlResult((int)sqlParameter.Value);
	}

	public void DeleteFragmentsUntilId(SPFileFragmentPartition partition, SPFileFragmentId untilFragmentId)
	{
		if (untilFragmentId == null)
		{
			throw SPUtility.GetStandardArgumentNullException("untilFragmentId");
		}
		if (partition == null)
		{
			throw SPUtility.GetStandardArgumentNullException("partition");
		}
		PermissionCheck(m_deletePermMask);
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = "dbo.proc_DeleteFileFragmentsById";
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("RETURN_VALUE", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = File.Web.Site.ID;
		sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = File.DocVersion;
		sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = File.ContentVersion;
		sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = File.UniqueId;
		sqlCommand.Parameters.Add("@UserId", SqlDbType.Int).Value = File.Web.CurrentUser.ID;
		SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
		SPFileFragmentId.BindToSqlCommand(sqlCommand, "@Id", untilFragmentId);
		sqlCommand.Parameters.Add("@DeleteUntil", SqlDbType.Bit).Value = true;
		sqlCommand.Parameters.Add("@DeleteOnly", SqlDbType.Bit).Value = false;
		sqlCommand.Parameters.Add("@CheckPerms", SqlDbType.Bit).Value = true;
		sqlCommand.Parameters.Add("@UpdateQuota", SqlDbType.Bit).Value = true;
		sqlCommand.Parameters.Add("@QuotaChange", SqlDbType.BigInt).Direction = ParameterDirection.Output;
		File.Web.Site.SqlSession.ExecuteNonQuery(sqlCommand);
		HandleSqlResult((int)sqlParameter.Value);
	}

	public void DeleteAllFragments(SPFileFragmentPartition partition)
	{
		if (partition == null)
		{
			throw SPUtility.GetStandardArgumentNullException("partition");
		}
		PermissionCheck(m_deletePermMask);
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = "dbo.proc_DeleteFileFragmentsById";
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("RETURN_VALUE", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = File.Web.Site.ID;
		sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = File.DocVersion;
		sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = File.ContentVersion;
		sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = File.UniqueId;
		sqlCommand.Parameters.Add("@UserId", SqlDbType.Int).Value = File.Web.CurrentUser.ID;
		SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
		SPFileFragmentId.BindToSqlCommand(sqlCommand, "@Id", null);
		sqlCommand.Parameters.Add("@DeleteUntil", SqlDbType.Bit).Value = false;
		sqlCommand.Parameters.Add("@DeleteOnly", SqlDbType.Bit).Value = false;
		sqlCommand.Parameters.Add("@CheckPerms", SqlDbType.Bit).Value = true;
		sqlCommand.Parameters.Add("@UpdateQuota", SqlDbType.Bit).Value = true;
		sqlCommand.Parameters.Add("@QuotaChange", SqlDbType.BigInt).Direction = ParameterDirection.Output;
		File.Web.Site.SqlSession.ExecuteNonQuery(sqlCommand);
		HandleSqlResult((int)sqlParameter.Value);
	}
}
