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

namespace Microsoft.SharePoint
{
	// Token: 0x02001476 RID: 5238
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPFileFragmentManager
	{
		// Token: 0x17004095 RID: 16533
		// (get) Token: 0x0600D3A2 RID: 54178 RVA: 0x0053EBB3 File Offset: 0x0053CDB3
		// (set) Token: 0x0600D3A3 RID: 54179 RVA: 0x0053EBBB File Offset: 0x0053CDBB
		public long MaxRows
		{
			get
			{
				return this.m_maxrows;
			}
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			set
			{
				if (value < 0L)
				{
					throw SPUtility.GetStandardArgumentException("value");
				}
				this.m_maxrows = value;
			}
		}

		// Token: 0x17004096 RID: 16534
		// (get) Token: 0x0600D3A4 RID: 54180 RVA: 0x0053EBD4 File Offset: 0x0053CDD4
		public long MaxSize
		{
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			get
			{
				return long.MaxValue;
			}
		}

		// Token: 0x17004097 RID: 16535
		// (get) Token: 0x0600D3A5 RID: 54181 RVA: 0x0053EBDF File Offset: 0x0053CDDF
		public long DoubleMaxSize
		{
			get
			{
				if (this.MaxSize > 4611686018427387903L)
				{
					return long.MaxValue;
				}
				return this.MaxSize * 2L;
			}
		}

		// Token: 0x17004098 RID: 16536
		// (get) Token: 0x0600D3A6 RID: 54182 RVA: 0x0053EC05 File Offset: 0x0053CE05
		public SPFile File
		{
			get
			{
				return this.m_file;
			}
		}

		// Token: 0x17004099 RID: 16537
		// (get) Token: 0x0600D3A7 RID: 54183 RVA: 0x0053EC0D File Offset: 0x0053CE0D
		public int ReadChunkSize
		{
			get
			{
				return SPUtility.GetLargeObjChunkSize();
			}
		}

		// Token: 0x1700409A RID: 16538
		// (get) Token: 0x0600D3A8 RID: 54184 RVA: 0x0053EC14 File Offset: 0x0053CE14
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

		// Token: 0x0600D3A9 RID: 54185 RVA: 0x0053EC3C File Offset: 0x0053CE3C
		public SPFileFragmentManager(SPFile file)
		{
			if (file == null)
			{
				throw SPUtility.GetStandardArgumentNullException("file");
			}
			this.m_file = file;
			this.m_maxrows = 4500L;
		}

		// Token: 0x0600D3AA RID: 54186 RVA: 0x0053EC94 File Offset: 0x0053CE94
		public SPFileFragmentPartition GetFileFragmentPartition(string applicationName)
		{
			int sqlId = (int)PartitionDefinition.Get(applicationName).SqlId;
			return new SPFileFragmentPartition(BitConverter.GetBytes(sqlId));
		}

		// Token: 0x0600D3AB RID: 54187 RVA: 0x0053ECB8 File Offset: 0x0053CEB8
		private void PermissionCheck(SPBasePermissions permMask)
		{
			if (this.File.PropertiesInitialized && permMask == this.m_readPermMask)
			{
				return;
			}
			if (permMask != (this.File.EffectiveRawPermissions & permMask))
			{
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
			}
		}

		// Token: 0x0600D3AC RID: 54188 RVA: 0x0053ECEC File Offset: 0x0053CEEC
		private SqlParameter BindDataToSqlCommand(SqlCommand cmd, string paramName, byte[] data)
		{
			SqlParameter sqlParameter = cmd.Parameters.Add(paramName, SqlDbType.VarBinary);
			sqlParameter.Value = data;
			sqlParameter.Size = ((data.Length < 8000) ? 8000 : (-1));
			return sqlParameter;
		}

		// Token: 0x0600D3AD RID: 54189 RVA: 0x0053ED28 File Offset: 0x0053CF28
		private void ResetSqlCommand(SqlCommand cmd)
		{
			cmd.Parameters.Clear();
			cmd.CommandType = CommandType.Text;
			cmd.CommandText = "\r\nSET NOCOUNT ON; SET @RET=0;";
		}

		// Token: 0x0600D3AE RID: 54190 RVA: 0x0053ED48 File Offset: 0x0053CF48
		private SqlParameter BindCommonParameters(SqlCommand cmd)
		{
			cmd.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = this.File.Web.Site.ID;
			cmd.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = this.File.Web.ID;
			cmd.Parameters.Add("@DocVersion", SqlDbType.Int).Value = this.File.DocVersion;
			cmd.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = this.File.ContentVersion;
			cmd.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = this.File.UniqueId;
			cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = this.File.Web.CurrentUser.ID;
			SqlParameter sqlParameter = cmd.Parameters.Add("@RET", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.Output;
			return sqlParameter;
		}

		// Token: 0x0600D3AF RID: 54191 RVA: 0x0053EE70 File Offset: 0x0053D070
		private static SqlDataReader ExecuteReaderForFragment(SqlSession session, SqlCommand cmd)
		{
			SqlDataReader sqlDataReader;
			using (SqlQueryData sqlQueryData = new SqlQueryData())
			{
				sqlDataReader = session.ExecuteReader(cmd, CommandBehavior.SequentialAccess, sqlQueryData, true);
			}
			return sqlDataReader;
		}

		// Token: 0x0600D3B0 RID: 54192 RVA: 0x0053EEAC File Offset: 0x0053D0AC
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

		// Token: 0x0600D3B1 RID: 54193 RVA: 0x0053EEE8 File Offset: 0x0053D0E8
		public static void HandleSqlResult(int returnValue)
		{
			if (returnValue != 0)
			{
				ULS.SendTraceTag(1718630448U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Error {0} in file fragment operation.", new object[] { returnValue });
			}
			if (returnValue <= 87)
			{
				if (returnValue <= 5)
				{
					switch (returnValue)
					{
					case 0:
						return;
					case 1:
						break;
					case 2:
						throw new FileNotFoundException();
					default:
						if (returnValue == 5)
						{
							SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
							return;
						}
						break;
					}
				}
				else
				{
					if (returnValue == 21)
					{
						throw new SPException(SPResource.GetString("FileOrFragmentOutOfSync", new object[0]), -2130575339);
					}
					switch (returnValue)
					{
					case 32:
						throw new AccessViolationException(SPResource.GetString("FileOrFragmentOutOfSync", new object[0]));
					case 33:
						throw new BadImageFormatException(SPResource.GetString("FileOrFragmentOutOfSync", new object[0]));
					default:
						if (returnValue == 87)
						{
							throw SPUtility.GetStandardArgumentException("SPFileFragmentManager");
						}
						break;
					}
				}
			}
			else if (returnValue <= 212)
			{
				if (returnValue == 164)
				{
					throw new SPQueryThrottledException();
				}
				if (returnValue == 212)
				{
					throw new UnauthorizedAccessException(SPResource.GetString("SiteLockedOrOverquota", new object[0]));
				}
			}
			else
			{
				if (returnValue == 1398)
				{
					throw new SPException(SPResource.GetString("FileOrFragmentOutOfSync", new object[0]), (int)SPWin32ErrorHelper.HresultFromWin32(1398U));
				}
				if (returnValue == 1816)
				{
					throw new SPException(SPResource.GetString("SiteLockedOrOverquota", new object[0]), -2147023080);
				}
				if (returnValue == 4317)
				{
					throw new InvalidOperationException();
				}
			}
			ULS.SendTraceTag(880441654U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Caught unrecognized error {0} in HandleSqlResult().", new object[] { returnValue });
			throw new SPException();
		}

		// Token: 0x0600D3B2 RID: 54194 RVA: 0x0053F098 File Offset: 0x0053D298
		public long GetEffectiveMax(bool doubleMax, long curSizeToWrite)
		{
			long num = (doubleMax ? this.DoubleMaxSize : this.MaxSize);
			if (num <= curSizeToWrite)
			{
				ULS.SendTraceTag(1731750713U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Trying to write {0} bytes to cell storage with max set to {1}.", new object[] { curSizeToWrite, num });
				throw new SPQueryThrottledException();
			}
			return num - curSizeToWrite;
		}

		// Token: 0x0600D3B3 RID: 54195 RVA: 0x0053F0F4 File Offset: 0x0053D2F4
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public SPFileFragmentId[] SaveOneSmallFragment(SPFileFragment frag, SPFileFragmentOperation saveOp, bool doubleMaxSize)
		{
			if (frag == null)
			{
				throw SPUtility.GetStandardArgumentNullException("frag");
			}
			this.PermissionCheck(this.m_writePermMask);
			SPFileFragmentId[] array = new SPFileFragmentId[1];
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				this.ResetSqlCommand(sqlCommand);
				SqlParameter sqlParameter = this.BindCommonParameters(sqlCommand);
				SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@PartitionForLogChange", frag.Partition);
				sqlCommand.Parameters.Add("@MaxSizeInBytes", SqlDbType.BigInt).Value = this.GetEffectiveMax(doubleMaxSize, (long)frag.Size);
				SqlCommand sqlCommand2 = sqlCommand;
				sqlCommand2.CommandText += "\r\nEXEC dbo.proc_LogChangeForFileFragments @SiteId, @WebId, @DocId, @PartitionForLogChange\r\nBEGIN TRAN\r\nEXEC @RET = dbo.proc_FileFragmentPermissionCheck @SiteId, @DocId, @UserId, @DocVersion, @ContentVersion, @PartitionForLogChange, @MaxSizeInBytes\r\nIF @RET <> 0 GOTO cleanup";
				this.SaveFragmentSmall(sqlCommand, frag, frag.Id, (saveOp == SPFileFragmentOperation.SaveByTag) ? "dbo.proc_SaveFileFragmentByTag" : "dbo.proc_SaveFileFragmentById", 0);
				SqlCommand sqlCommand3 = sqlCommand;
				sqlCommand3.CommandText += string.Format(CultureInfo.InvariantCulture, "\r\nDECLARE @quotaOrLockStatus int; SELECT @quotaOrLockStatus = dbo.fn_IsOverQuotaOrWriteLocked(@SiteId)\r\nIF @quotaOrLockStatus = 1 BEGIN SET @RET = {0}; GOTO cleanup END\r\nELSE IF @quotaOrLockStatus > 1 BEGIN SET @RET = {1}; GOTO cleanup END                    \r\nIF @QuotaChange0 <> 0 EXEC dbo.proc_QMChangeSiteDiskUsedAndContentTimestamp @SiteId, @QuotaChange0, 0{2}\r\ncleanup: IF @RET = 0 COMMIT ELSE ROLLBACK", new object[] { 1816, 212, ", @DocId" });
				this.ExecuteNonQueryAcrossTrans(this.File.Web.Site.SqlSession, sqlCommand);
				SPFileFragmentManager.HandleSqlResult((int)sqlParameter.Value);
				array[0] = new SPFileFragmentId(sqlCommand.Parameters["@NewId0"]);
			}
			return array;
		}

		// Token: 0x0600D3B4 RID: 54196 RVA: 0x0053F260 File Offset: 0x0053D460
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public SPFileFragmentId[] SaveFragments(SPFileFragment[] fragments, SPFileFragmentOperation[] saveOps)
		{
			return this.SaveFragments(fragments, saveOps, false);
		}

		// Token: 0x0600D3B5 RID: 54197 RVA: 0x0053F26C File Offset: 0x0053D46C
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public SPFileFragmentId[] SaveFragments(SPFileFragment[] fragments, SPFileFragmentOperation[] saveOps, bool doubleMaxSize)
		{
			if (fragments == null || saveOps == null || fragments.Length != saveOps.Length || fragments.Length == 0)
			{
				throw SPUtility.GetStandardArgumentNullException("fragments");
			}
			if (fragments.Length == 1 && fragments[0].Size < this.WriteChunkSize)
			{
				return this.SaveOneSmallFragment(fragments[0], saveOps[0], doubleMaxSize);
			}
			this.PermissionCheck(this.m_writePermMask);
			SPFileFragmentId[] array = new SPFileFragmentId[fragments.Length];
			PersistentSqlSession persistentSqlSession = null;
			SqlCommand sqlCommand = null;
			try
			{
				persistentSqlSession = this.File.Web.Site.CreatePersistentSqlSession();
				sqlCommand = new SqlCommand();
				this.ResetSqlCommand(sqlCommand);
				SqlParameter sqlParameter = this.BindCommonParameters(sqlCommand);
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				long num4 = 0L;
				int num5 = 0;
				while (num5 < fragments.Length && fragments[num5] != null)
				{
					num4 += (long)fragments[num5].Size;
					num5++;
				}
				SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@PartitionForLogChange", fragments[0].Partition);
				sqlCommand.Parameters.Add("@MaxSizeInBytes", SqlDbType.BigInt).Value = this.GetEffectiveMax(doubleMaxSize, num4);
				SqlCommand sqlCommand2 = sqlCommand;
				sqlCommand2.CommandText += "\r\nEXEC dbo.proc_LogChangeForFileFragments @SiteId, @WebId, @DocId, @PartitionForLogChange\r\nBEGIN TRAN\r\nEXEC @RET = dbo.proc_FileFragmentPermissionCheck @SiteId, @DocId, @UserId, @DocVersion, @ContentVersion, @PartitionForLogChange, @MaxSizeInBytes\r\nIF @RET <> 0 GOTO cleanup";
				for (int i = 0; i < fragments.Length; i++)
				{
					if (fragments[i] == null)
					{
						throw SPUtility.GetStandardArgumentNullException("fragments");
					}
					if (fragments[i].Size < this.WriteChunkSize)
					{
						this.SaveFragmentSmall(sqlCommand, fragments[i], fragments[i].Id, (saveOps[i] == SPFileFragmentOperation.SaveByTag) ? "dbo.proc_SaveFileFragmentByTag" : "dbo.proc_SaveFileFragmentById", i);
						num3 += fragments[i].Size;
						if (num3 > this.WriteChunkSize || i == fragments.Length - 1 || fragments[i + 1].Size >= this.WriteChunkSize || sqlCommand.Parameters.Count > 2000)
						{
							SqlCommand sqlCommand3 = sqlCommand;
							sqlCommand3.CommandText += "\r\ncleanup: IF @RET <> 0 ROLLBACK";
							this.ExecuteNonQueryAcrossTrans(persistentSqlSession, sqlCommand);
							SPFileFragmentManager.HandleSqlResult((int)sqlParameter.Value);
							for (int j = num2; j <= i; j++)
							{
								string text = j.ToString(CultureInfo.InvariantCulture);
								array[j] = new SPFileFragmentId(sqlCommand.Parameters["@NewId" + text]);
								int num6 = (int)sqlCommand.Parameters["@QuotaChange" + text].Value;
								num += ((fragments[j].Size > this.ReadChunkSize) ? (num6 + fragments[j].Size - this.ReadChunkSize) : num6);
							}
							num3 = 0;
							num2 = i + 1;
							this.ResetSqlCommand(sqlCommand);
							sqlParameter = this.BindCommonParameters(sqlCommand);
						}
					}
					else
					{
						int num7;
						this.SaveFragmentBig(persistentSqlSession, sqlCommand, fragments[i], fragments[i].Id, (saveOps[i] == SPFileFragmentOperation.SaveByTag) ? "dbo.proc_SaveFileFragmentByTag" : "dbo.proc_SaveFileFragmentById", i, sqlParameter, ref array, out num7);
						num += num7;
						num3 = 0;
						num2 = i + 1;
						this.ResetSqlCommand(sqlCommand);
						sqlParameter = this.BindCommonParameters(sqlCommand);
					}
				}
				this.ResetSqlCommand(sqlCommand);
				sqlParameter = this.BindCommonParameters(sqlCommand);
				sqlCommand.Parameters.Add("@QuotaChange", SqlDbType.Int).Value = num;
				SqlCommand sqlCommand4 = sqlCommand;
				sqlCommand4.CommandText += string.Format(CultureInfo.InvariantCulture, "\r\nDECLARE @quotaOrLockStatus int; SELECT @quotaOrLockStatus = dbo.fn_IsOverQuotaOrWriteLocked(@SiteId)\r\nIF @quotaOrLockStatus = 1 BEGIN SET @RET = {0}; GOTO cleanup END\r\nELSE IF @quotaOrLockStatus > 1 BEGIN SET @RET = {1}; GOTO cleanup END                    \r\nIF @QuotaChange <> 0 EXEC dbo.proc_QMChangeSiteDiskUsedAndContentTimestamp @SiteId, @QuotaChange, 0{2}\r\ncleanup: IF @RET = 0 COMMIT ELSE ROLLBACK", new object[] { 1816, 212, ", @DocId" });
				this.ExecuteNonQueryAcrossTrans(persistentSqlSession, sqlCommand);
				SPFileFragmentManager.HandleSqlResult((int)sqlParameter.Value);
			}
			finally
			{
				if (sqlCommand != null)
				{
					sqlCommand.Dispose();
				}
				if (persistentSqlSession != null)
				{
					persistentSqlSession.Dispose();
				}
			}
			return array;
		}

		// Token: 0x0600D3B6 RID: 54198 RVA: 0x0053F620 File Offset: 0x0053D820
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
				fragment.Data.Seek((long)fragment.Offset, SeekOrigin.Begin);
			}
			byte[] array;
			if (fragment.Size > this.ReadChunkSize)
			{
				array = new byte[this.ReadChunkSize];
			}
			else
			{
				array = new byte[fragment.Size];
			}
			if (array.Length != fragment.Data.Read(array, 0, array.Length))
			{
				throw new IOException(SPResource.GetString("CouldNotReadFileFragment", new object[0]));
			}
			cmd.Parameters.Add("@Size" + text + "_" + text2, SqlDbType.Int).Value = array.Length;
			this.BindDataToSqlCommand(cmd, "@Data" + text + "_" + text2, array);
			cmd.Parameters.Add("@QuotaChange" + text, SqlDbType.Int).Direction = ParameterDirection.Output;
			cmd.CommandText += string.Format(CultureInfo.InvariantCulture, "\r\nEXEC @RET = {0} @SiteId, @DocId, @DocVersion, @UserId, @Id{1}, @Partition{1}, @Tag{1}, @Data{1}_{2}, @Size{1}_{2}, @QuotaChange{1} OUTPUT, @NewId{1} OUTPUT\r\nIF @RET <> 0 GOTO cleanup", new object[] { sprocName, text, text2 });
			int num2;
			for (int i = array.Length; i < fragment.Size; i += num2)
			{
				num++;
				text2 = num.ToString(CultureInfo.InvariantCulture);
				num2 = ((i + this.ReadChunkSize > fragment.Size) ? (fragment.Size - i) : this.ReadChunkSize);
				byte[] array2 = new byte[num2];
				if (num2 != fragment.Data.Read(array2, 0, num2))
				{
					throw new IOException(SPResource.GetString("CouldNotReadFileFragment", new object[0]));
				}
				this.BindDataToSqlCommand(cmd, "@Data" + text + "_" + text2, array2);
				cmd.Parameters.Add("@Size" + text + "_" + text2, SqlDbType.Int).Value = num2;
				cmd.CommandText += string.Format(CultureInfo.InvariantCulture, "\r\nEXEC @RET = dbo.proc_AppendFileFragmentDataById @SiteId, @DocId, @DocVersion, @UserId, @Partition{0}, @NewId{0}, @Data{0}_{1}, @Size{0}_{1}\r\nIF @RET <> 0 GOTO cleanup", new object[] { text, text2 });
			}
		}

		// Token: 0x0600D3B7 RID: 54199 RVA: 0x0053F8CC File Offset: 0x0053DACC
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
				frag.Data.Seek((long)frag.Offset, SeekOrigin.Begin);
			}
			byte[] array = new byte[this.ReadChunkSize];
			if (this.ReadChunkSize != frag.Data.Read(array, 0, this.ReadChunkSize))
			{
				throw new IOException(SPResource.GetString("CouldNotReadFileFragment", new object[0]));
			}
			cmd.Parameters.Add("@Size" + text + "_" + text2, SqlDbType.Int).Value = array.Length;
			this.BindDataToSqlCommand(cmd, "@Data" + text + "_" + text2, array);
			SqlParameter sqlParameter2 = cmd.Parameters.Add("@QuotaChange" + text, SqlDbType.Int);
			sqlParameter2.Direction = ParameterDirection.Output;
			cmd.CommandText += string.Format(CultureInfo.InvariantCulture, "\r\nEXEC @RET = {0} @SiteId, @DocId, @DocVersion, @UserId, @Id{1}, @Partition{1}, @Tag{1}, @Data{1}_{2}, @Size{1}_{2}, @QuotaChange{1} OUTPUT, @NewId{1} OUTPUT\r\nIF @RET <> 0 GOTO cleanup", new object[] { sprocName, text, text2 });
			cmd.CommandText += "\r\ncleanup: IF @RET <> 0 ROLLBACK";
			this.ExecuteNonQueryAcrossTrans(session, cmd);
			SPFileFragmentManager.HandleSqlResult((int)returnVal.Value);
			newIds[returnIndex] = new SPFileFragmentId(sqlParameter);
			int num2 = (int)sqlParameter2.Value;
			int i = array.Length;
			int num3 = 0;
			while (i < frag.Size)
			{
				this.ResetSqlCommand(cmd);
				returnVal = this.BindCommonParameters(cmd);
				SPFileFragmentPartition.BindToSqlCommand(cmd, "@Partition" + text, frag.Partition);
				SPFileFragmentId.BindToSqlCommand(cmd, "@NewId" + text, newIds[returnIndex]);
				while (num3 < this.WriteChunkSize && i < frag.Size)
				{
					num++;
					text2 = num.ToString(CultureInfo.InvariantCulture);
					int num4 = ((i + this.ReadChunkSize > frag.Size) ? (frag.Size - i) : this.ReadChunkSize);
					byte[] array2 = new byte[num4];
					if (num4 != frag.Data.Read(array2, 0, num4))
					{
						throw new IOException(SPResource.GetString("CouldNotReadFileFragment", new object[0]));
					}
					this.BindDataToSqlCommand(cmd, "@Data" + text + "_" + text2, array2);
					cmd.Parameters.Add("@Size" + text + "_" + text2, SqlDbType.Int).Value = num4;
					cmd.CommandText += string.Format(CultureInfo.InvariantCulture, "\r\nEXEC @RET = dbo.proc_AppendFileFragmentDataById @SiteId, @DocId, @DocVersion, @UserId, @Partition{0}, @NewId{0}, @Data{0}_{1}, @Size{0}_{1}\r\nIF @RET <> 0 GOTO cleanup", new object[] { text, text2 });
					i += num4;
					num3 += num4;
				}
				cmd.CommandText += "\r\ncleanup: IF @RET <> 0 ROLLBACK";
				this.ExecuteNonQueryAcrossTrans(session, cmd);
				SPFileFragmentManager.HandleSqlResult((int)returnVal.Value);
				num3 = 0;
			}
			totalQuotaChange = num2 + (frag.Size - this.ReadChunkSize);
		}

		// Token: 0x0600D3B8 RID: 54200 RVA: 0x0053FC54 File Offset: 0x0053DE54
		public SPFileFragmentCollection GetAllFragments(SPFileFragmentPartition partition)
		{
			if (partition == null)
			{
				throw SPUtility.GetStandardArgumentNullException("partition");
			}
			this.PermissionCheck(this.m_readPermMask);
			SPFileFragmentCollection spfileFragmentCollection2;
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandText = "dbo.proc_GetFileFragmentsById";
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = this.File.Web.Site.ID;
				sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = this.File.UniqueId;
				SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
				SPFileFragmentId.BindToSqlCommand(sqlCommand, "@Id", null);
				sqlCommand.Parameters.Add("@GetAfter", SqlDbType.Bit).Value = false;
				sqlCommand.Parameters.Add("@GetOnly", SqlDbType.Bit).Value = false;
				sqlCommand.Parameters.Add("@TopRows", SqlDbType.BigInt).Value = this.MaxRows + 1L;
				sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = this.File.DocVersion;
				sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = this.File.ContentVersion;
				SPFileFragmentCollection spfileFragmentCollection = new SPFileFragmentCollection();
				using (SqlDataReader sqlDataReader = SPFileFragmentManager.ExecuteReaderForFragment(this.File.Web.Site.SqlSession, sqlCommand))
				{
					try
					{
						spfileFragmentCollection.AddFragments(this, sqlDataReader);
						SPFileFragmentManager.HandleSqlResult((int)sqlParameter.Value);
					}
					catch
					{
						spfileFragmentCollection.Dispose();
						throw;
					}
				}
				spfileFragmentCollection2 = spfileFragmentCollection;
			}
			return spfileFragmentCollection2;
		}

		// Token: 0x0600D3B9 RID: 54201 RVA: 0x0053FE78 File Offset: 0x0053E078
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
			this.PermissionCheck(this.m_readPermMask);
			PersistentSqlSession persistentSqlSession = null;
			SqlCommand sqlCommand = null;
			SPFileFragmentCollection spfileFragmentCollection = new SPFileFragmentCollection();
			try
			{
				persistentSqlSession = this.File.Web.Site.CreatePersistentSqlSession();
				sqlCommand = new SqlCommand();
				sqlCommand.CommandType = CommandType.Text;
				StringBuilder stringBuilder = new StringBuilder(200 * fragmentIds.Length);
				stringBuilder.Append("\r\nSET NOCOUNT ON; SET @RET = 0;");
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RET", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.Output;
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = this.File.Web.Site.ID;
				sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = this.File.UniqueId;
				SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
				sqlCommand.Parameters.Add("@GetAfter", SqlDbType.Bit).Value = false;
				sqlCommand.Parameters.Add("@GetOnly", SqlDbType.Bit).Value = true;
				sqlCommand.Parameters.Add("@TopRows", SqlDbType.BigInt).Value = 0;
				sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = this.File.DocVersion;
				sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = this.File.ContentVersion;
				for (int i = 0; i < fragmentIds.Length; i++)
				{
					if (fragmentIds[i] == null)
					{
						throw SPUtility.GetStandardArgumentNullException("fragmentIds");
					}
					string text = i.ToString(CultureInfo.InvariantCulture);
					SPFileFragmentId.BindToSqlCommand(sqlCommand, "@Id" + text, fragmentIds[i]);
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\nEXEC @RET = dbo.proc_GetFileFragmentsById @SiteId, @DocId, @Partition, @Id{0}, @TopRows, @GetAfter, @GetOnly, @DocVersion, @ContentVersion\r\nIF @RET <> 0 GOTO cleanup", new object[] { text });
					if (sqlCommand.Parameters.Count > 2000 || i == fragmentIds.Length - 1)
					{
						stringBuilder.Append("\r\ncleanup:");
						sqlCommand.CommandText = stringBuilder.ToString();
						using (SqlDataReader sqlDataReader = SPFileFragmentManager.ExecuteReaderForFragment(persistentSqlSession, sqlCommand))
						{
							try
							{
								spfileFragmentCollection.AddFragments(this, sqlDataReader);
								SPFileFragmentManager.HandleSqlResult((int)sqlParameter.Value);
							}
							catch
							{
								spfileFragmentCollection.Dispose();
								throw;
							}
						}
						this.ResetSqlCommand(sqlCommand);
						stringBuilder.Length = 0;
						stringBuilder.Append("\r\nSET NOCOUNT ON; SET @RET = 0;");
						sqlParameter = sqlCommand.Parameters.Add("@RET", SqlDbType.Int);
						sqlParameter.Direction = ParameterDirection.Output;
						sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = this.File.Web.Site.ID;
						sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = this.File.UniqueId;
						SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
						sqlCommand.Parameters.Add("@GetAfter", SqlDbType.Bit).Value = false;
						sqlCommand.Parameters.Add("@GetOnly", SqlDbType.Bit).Value = true;
						sqlCommand.Parameters.Add("@TopRows", SqlDbType.BigInt).Value = 0;
						sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = this.File.DocVersion;
						sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = this.File.ContentVersion;
					}
				}
			}
			finally
			{
				if (sqlCommand != null)
				{
					sqlCommand.Dispose();
				}
				if (persistentSqlSession != null)
				{
					persistentSqlSession.Dispose();
				}
			}
			return spfileFragmentCollection;
		}

		// Token: 0x0600D3BA RID: 54202 RVA: 0x0054029C File Offset: 0x0053E49C
		public SPFileFragmentCollection GetLatestFragmentsByTag(SPFileFragmentPartition partition, SPFileFragmentTag[] tags)
		{
			return this.GetLatestFragmentsByTag(partition, tags, true);
		}

		// Token: 0x0600D3BB RID: 54203 RVA: 0x005402A8 File Offset: 0x0053E4A8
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
			this.PermissionCheck(this.m_readPermMask);
			PersistentSqlSession persistentSqlSession = null;
			SqlCommand sqlCommand = null;
			SPFileFragmentCollection spfileFragmentCollection = new SPFileFragmentCollection();
			try
			{
				persistentSqlSession = this.File.Web.Site.CreatePersistentSqlSession();
				sqlCommand = new SqlCommand();
				sqlCommand.CommandType = CommandType.Text;
				StringBuilder stringBuilder = new StringBuilder(200 * tags.Length);
				stringBuilder.Append("\r\nSET NOCOUNT ON; SET @RET = 0;");
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RET", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.Output;
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = this.File.Web.Site.ID;
				sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = this.File.UniqueId;
				SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
				SPFileFragmentId.BindToSqlCommand(sqlCommand, "@AfterId", null);
				sqlCommand.Parameters.Add("@GetLatest", SqlDbType.Bit).Value = true;
				sqlCommand.Parameters.Add("@GetAfter", SqlDbType.Bit).Value = false;
				sqlCommand.Parameters.Add("@TopRows", SqlDbType.BigInt).Value = 0;
				sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = (doColdFileCheck ? this.File.DocVersion : DBNull.Value);
				sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = this.File.ContentVersion;
				for (int i = 0; i < tags.Length; i++)
				{
					string text = i.ToString(CultureInfo.InvariantCulture);
					SPFileFragmentTag.BindToSqlCommand(sqlCommand, "@Tag" + text, tags[i]);
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\nEXEC @RET = dbo.proc_GetFileFragmentsByTag @SiteId, @DocId, @Partition, @Tag{0}, @TopRows, @AfterId, @GetLatest, @GetAfter, @Docversion, @ContentVersion\r\nIF @RET <> 0 GOTO cleanup", new object[] { text });
					if (sqlCommand.Parameters.Count > 2000 || i == tags.Length - 1)
					{
						stringBuilder.Append("\r\ncleanup:");
						sqlCommand.CommandText = stringBuilder.ToString();
						using (SqlDataReader sqlDataReader = SPFileFragmentManager.ExecuteReaderForFragment(persistentSqlSession, sqlCommand))
						{
							try
							{
								spfileFragmentCollection.AddFragments(this, sqlDataReader);
								SPFileFragmentManager.HandleSqlResult((int)sqlParameter.Value);
							}
							catch
							{
								spfileFragmentCollection.Dispose();
								throw;
							}
						}
						this.ResetSqlCommand(sqlCommand);
						stringBuilder.Length = 0;
						stringBuilder.Append("\r\nSET NOCOUNT ON; SET @RET = 0;");
						sqlParameter = sqlCommand.Parameters.Add("@RET", SqlDbType.Int);
						sqlParameter.Direction = ParameterDirection.Output;
						sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = this.File.Web.Site.ID;
						sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = this.File.UniqueId;
						SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
						SPFileFragmentId.BindToSqlCommand(sqlCommand, "@AfterId", null);
						sqlCommand.Parameters.Add("@GetLatest", SqlDbType.Bit).Value = true;
						sqlCommand.Parameters.Add("@GetAfter", SqlDbType.Bit).Value = false;
						sqlCommand.Parameters.Add("@TopRows", SqlDbType.BigInt).Value = 0;
						sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = (doColdFileCheck ? this.File.DocVersion : DBNull.Value);
						sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = this.File.ContentVersion;
					}
				}
			}
			finally
			{
				if (sqlCommand != null)
				{
					sqlCommand.Dispose();
				}
				if (persistentSqlSession != null)
				{
					persistentSqlSession.Dispose();
				}
			}
			return spfileFragmentCollection;
		}

		// Token: 0x0600D3BC RID: 54204 RVA: 0x005406E0 File Offset: 0x0053E8E0
		public SPFileFragmentCollection GetAllFragmentsByTag(SPFileFragmentPartition partition, SPFileFragmentTag tag)
		{
			if (partition == null)
			{
				throw SPUtility.GetStandardArgumentNullException("partition");
			}
			this.PermissionCheck(this.m_readPermMask);
			SPFileFragmentCollection spfileFragmentCollection2;
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandText = "dbo.proc_GetFileFragmentsByTag";
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = this.File.Web.Site.ID;
				sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = this.File.UniqueId;
				SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
				SPFileFragmentTag.BindToSqlCommand(sqlCommand, "@Tag", tag);
				SPFileFragmentId.BindToSqlCommand(sqlCommand, "@AfterId", null);
				sqlCommand.Parameters.Add("@GetLatest", SqlDbType.Bit).Value = false;
				sqlCommand.Parameters.Add("@GetAfter", SqlDbType.Bit).Value = false;
				sqlCommand.Parameters.Add("@TopRows", SqlDbType.BigInt).Value = this.MaxRows + 1L;
				sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = this.File.DocVersion;
				sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = this.File.ContentVersion;
				SPFileFragmentCollection spfileFragmentCollection = new SPFileFragmentCollection();
				using (SqlDataReader sqlDataReader = SPFileFragmentManager.ExecuteReaderForFragment(this.File.Web.Site.SqlSession, sqlCommand))
				{
					try
					{
						spfileFragmentCollection.AddFragments(this, sqlDataReader);
						SPFileFragmentManager.HandleSqlResult((int)sqlParameter.Value);
					}
					catch
					{
						spfileFragmentCollection.Dispose();
						throw;
					}
				}
				spfileFragmentCollection2 = spfileFragmentCollection;
			}
			return spfileFragmentCollection2;
		}

		// Token: 0x0600D3BD RID: 54205 RVA: 0x00540910 File Offset: 0x0053EB10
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
			this.PermissionCheck(this.m_readPermMask);
			SPFileFragmentCollection spfileFragmentCollection2;
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandText = "dbo.proc_GetFileFragmentsByTag";
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = this.File.Web.Site.ID;
				sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = this.File.UniqueId;
				SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
				SPFileFragmentTag.BindToSqlCommand(sqlCommand, "@Tag", tag);
				SPFileFragmentId.BindToSqlCommand(sqlCommand, "@AfterId", afterFragmentId);
				sqlCommand.Parameters.Add("@GetLatest", SqlDbType.Bit).Value = false;
				sqlCommand.Parameters.Add("@GetAfter", SqlDbType.Bit).Value = true;
				sqlCommand.Parameters.Add("@TopRows", SqlDbType.BigInt).Value = this.MaxRows + 1L;
				sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = this.File.DocVersion;
				sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = this.File.ContentVersion;
				SPFileFragmentCollection spfileFragmentCollection = new SPFileFragmentCollection();
				using (SqlDataReader sqlDataReader = SPFileFragmentManager.ExecuteReaderForFragment(this.File.Web.Site.SqlSession, sqlCommand))
				{
					try
					{
						spfileFragmentCollection.AddFragments(this, sqlDataReader);
						SPFileFragmentManager.HandleSqlResult((int)sqlParameter.Value);
					}
					catch
					{
						spfileFragmentCollection.Dispose();
						throw;
					}
				}
				spfileFragmentCollection2 = spfileFragmentCollection;
			}
			return spfileFragmentCollection2;
		}

		// Token: 0x0600D3BE RID: 54206 RVA: 0x00540B54 File Offset: 0x0053ED54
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
			this.PermissionCheck(this.m_readPermMask);
			SPFileFragmentCollection spfileFragmentCollection2;
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandText = "dbo.proc_GetFileFragmentsById";
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = this.File.Web.Site.ID;
				sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = this.File.UniqueId;
				SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
				SPFileFragmentId.BindToSqlCommand(sqlCommand, "@Id", afterFragmentId);
				sqlCommand.Parameters.Add("@GetAfter", SqlDbType.Bit).Value = true;
				sqlCommand.Parameters.Add("@GetOnly", SqlDbType.Bit).Value = false;
				sqlCommand.Parameters.Add("@TopRows", SqlDbType.BigInt).Value = this.MaxRows + 1L;
				sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = this.File.DocVersion;
				sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = this.File.ContentVersion;
				SPFileFragmentCollection spfileFragmentCollection = new SPFileFragmentCollection();
				using (SqlDataReader sqlDataReader = SPFileFragmentManager.ExecuteReaderForFragment(this.File.Web.Site.SqlSession, sqlCommand))
				{
					try
					{
						spfileFragmentCollection.AddFragments(this, sqlDataReader);
						SPFileFragmentManager.HandleSqlResult((int)sqlParameter.Value);
					}
					catch
					{
						spfileFragmentCollection.Dispose();
						throw;
					}
				}
				spfileFragmentCollection2 = spfileFragmentCollection;
			}
			return spfileFragmentCollection2;
		}

		// Token: 0x0600D3BF RID: 54207 RVA: 0x00540D8C File Offset: 0x0053EF8C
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
			this.PermissionCheck(this.m_deletePermMask);
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.Text;
				StringBuilder stringBuilder = new StringBuilder(200 * tags.Length);
				stringBuilder.Append("\r\nSET NOCOUNT ON; DECLARE @totalQuotaChange bigint; DECLARE @thisQuotaChange bigint;\r\nSET @totalQuotaChange = 0; SET @RET = 0; BEGIN TRAN;\r\nEXEC @RET = dbo.proc_FileFragmentPermissionCheck @SiteId, @DocId, @UserId, @DocVersion, @ContentVersion, @Partition, 0\r\nIF @RET <> 0 GOTO cleanup");
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RET", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.Output;
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = this.File.Web.Site.ID;
				sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = this.File.DocVersion;
				sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = this.File.ContentVersion;
				sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = this.File.UniqueId;
				sqlCommand.Parameters.Add("@UserId", SqlDbType.Int).Value = this.File.Web.CurrentUser.ID;
				SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
				SPFileFragmentId.BindToSqlCommand(sqlCommand, "@Id", null);
				sqlCommand.Parameters.Add("@DeleteUntil", SqlDbType.Bit).Value = false;
				sqlCommand.Parameters.Add("@UpdateQuota", SqlDbType.Bit).Value = false;
				sqlCommand.Parameters.Add("@CheckPerms", SqlDbType.Bit).Value = false;
				for (int i = 0; i < tags.Length; i++)
				{
					string text = i.ToString(CultureInfo.InvariantCulture);
					SPFileFragmentTag.BindToSqlCommand(sqlCommand, "@Tag" + text, tags[i]);
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\nEXEC @RET = dbo.proc_DeleteFileFragmentsByTag @SiteId, @DocId, @DocVersion, @ContentVersion, @UserId, @Partition, @Tag{0}, @Id, @DeleteUntil, @CheckPerms, @UpdateQuota, @thisQuotaChange OUTPUT\r\nIF @RET <> 0 GOTO cleanup\r\nSET @totalQuotaChange = @totalQuotaChange + @thisQuotaChange", new object[] { text });
				}
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\nDECLARE @quotaOrLockStatus int; SELECT @quotaOrLockStatus = dbo.fn_IsOverQuotaOrWriteLocked(@SiteId);\r\nIF @quotaOrLockStatus > 1 BEGIN SET @RET = {0}; GOTO cleanup END\r\nIF @totalQuotaChange <> 0 EXEC dbo.proc_QMChangeSiteDiskUsedAndContentTimestamp @SiteId, @totalQuotaChange, 0{1}\r\ncleanup: IF @RET = 0 COMMIT ELSE ROLLBACK", new object[] { 212, ", @DocId" });
				SqlCommand sqlCommand2 = sqlCommand;
				sqlCommand2.CommandText += stringBuilder.ToString();
				this.File.Web.Site.SqlSession.ExecuteNonQuery(sqlCommand);
				SPFileFragmentManager.HandleSqlResult((int)sqlParameter.Value);
			}
		}

		// Token: 0x0600D3C0 RID: 54208 RVA: 0x00541038 File Offset: 0x0053F238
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
			this.PermissionCheck(this.m_deletePermMask);
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandText = "dbo.proc_DeleteFileFragmentsByTag";
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = this.File.Web.Site.ID;
				sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = this.File.DocVersion;
				sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = this.File.ContentVersion;
				sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = this.File.UniqueId;
				sqlCommand.Parameters.Add("@UserId", SqlDbType.Int).Value = this.File.Web.CurrentUser.ID;
				SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
				SPFileFragmentTag.BindToSqlCommand(sqlCommand, "@Tag", tag);
				SPFileFragmentId.BindToSqlCommand(sqlCommand, "@Id", untilFragmentId);
				sqlCommand.Parameters.Add("@DeleteUntil", SqlDbType.Bit).Value = true;
				sqlCommand.Parameters.Add("@CheckPerms", SqlDbType.Bit).Value = true;
				sqlCommand.Parameters.Add("@UpdateQuota", SqlDbType.Bit).Value = true;
				sqlCommand.Parameters.Add("@QuotaChange", SqlDbType.BigInt).Direction = ParameterDirection.Output;
				this.File.Web.Site.SqlSession.ExecuteNonQuery(sqlCommand);
				SPFileFragmentManager.HandleSqlResult((int)sqlParameter.Value);
			}
		}

		// Token: 0x0600D3C1 RID: 54209 RVA: 0x00541264 File Offset: 0x0053F464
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
			this.PermissionCheck(this.m_deletePermMask);
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.Text;
				StringBuilder stringBuilder = new StringBuilder(200 * fragmentIds.Length);
				stringBuilder.Append("\r\nSET NOCOUNT ON; DECLARE @totalQuotaChange bigint; DECLARE @thisQuotaChange bigint;\r\nSET @totalQuotaChange = 0; SET @RET = 0; BEGIN TRAN;\r\nEXEC @RET = dbo.proc_FileFragmentPermissionCheck @SiteId, @DocId, @UserId, @DocVersion, @ContentVersion, @Partition, 0\r\nIF @RET <> 0 GOTO cleanup");
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RET", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.Output;
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = this.File.Web.Site.ID;
				sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = this.File.DocVersion;
				sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = this.File.ContentVersion;
				sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = this.File.UniqueId;
				SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
				sqlCommand.Parameters.Add("@UserId", SqlDbType.Int).Value = this.File.Web.CurrentUser.ID;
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
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\nEXEC @RET = dbo.proc_DeleteFileFragmentsById @SiteId, @DocId, @DocVersion, @ContentVersion, @UserId, @Partition, @Id{0}, @DeleteUntil, @DeleteOnly, @CheckPerms, @UpdateQuota, @thisQuotaChange OUTPUT\r\nIF @RET <> 0 GOTO cleanup\r\nSET @totalQuotaChange = @totalQuotaChange + @thisQuotaChange", new object[] { text });
				}
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\nDECLARE @quotaOrLockStatus int; SELECT @quotaOrLockStatus = dbo.fn_IsOverQuotaOrWriteLocked(@SiteId)\r\nIF @quotaOrLockStatus > 1 BEGIN SET @RET = {0}; GOTO cleanup END\r\nIF @totalQuotaChange <> 0 EXEC dbo.proc_QMChangeSiteDiskUsedAndContentTimestamp @SiteId, @totalQuotaChange, 0{1}\r\ncleanup: IF @RET = 0 COMMIT ELSE ROLLBACK", new object[] { 212, ", @DocId" });
				SqlCommand sqlCommand2 = sqlCommand;
				sqlCommand2.CommandText += stringBuilder.ToString();
				this.File.Web.Site.SqlSession.ExecuteNonQuery(sqlCommand);
				SPFileFragmentManager.HandleSqlResult((int)sqlParameter.Value);
			}
		}

		// Token: 0x0600D3C2 RID: 54210 RVA: 0x00541538 File Offset: 0x0053F738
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
			this.PermissionCheck(this.m_deletePermMask);
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandText = "dbo.proc_DeleteFileFragmentsById";
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = this.File.Web.Site.ID;
				sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = this.File.DocVersion;
				sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = this.File.ContentVersion;
				sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = this.File.UniqueId;
				sqlCommand.Parameters.Add("@UserId", SqlDbType.Int).Value = this.File.Web.CurrentUser.ID;
				SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
				SPFileFragmentId.BindToSqlCommand(sqlCommand, "@Id", untilFragmentId);
				sqlCommand.Parameters.Add("@DeleteUntil", SqlDbType.Bit).Value = true;
				sqlCommand.Parameters.Add("@DeleteOnly", SqlDbType.Bit).Value = false;
				sqlCommand.Parameters.Add("@CheckPerms", SqlDbType.Bit).Value = true;
				sqlCommand.Parameters.Add("@UpdateQuota", SqlDbType.Bit).Value = true;
				sqlCommand.Parameters.Add("@QuotaChange", SqlDbType.BigInt).Direction = ParameterDirection.Output;
				this.File.Web.Site.SqlSession.ExecuteNonQuery(sqlCommand);
				SPFileFragmentManager.HandleSqlResult((int)sqlParameter.Value);
			}
		}

		// Token: 0x0600D3C3 RID: 54211 RVA: 0x00541774 File Offset: 0x0053F974
		public void DeleteAllFragments(SPFileFragmentPartition partition)
		{
			if (partition == null)
			{
				throw SPUtility.GetStandardArgumentNullException("partition");
			}
			this.PermissionCheck(this.m_deletePermMask);
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandText = "dbo.proc_DeleteFileFragmentsById";
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = this.File.Web.Site.ID;
				sqlCommand.Parameters.Add("@DocVersion", SqlDbType.Int).Value = this.File.DocVersion;
				sqlCommand.Parameters.Add("@ContentVersion", SqlDbType.Int).Value = this.File.ContentVersion;
				sqlCommand.Parameters.Add("@DocId", SqlDbType.UniqueIdentifier).Value = this.File.UniqueId;
				sqlCommand.Parameters.Add("@UserId", SqlDbType.Int).Value = this.File.Web.CurrentUser.ID;
				SPFileFragmentPartition.BindToSqlCommand(sqlCommand, "@Partition", partition);
				SPFileFragmentId.BindToSqlCommand(sqlCommand, "@Id", null);
				sqlCommand.Parameters.Add("@DeleteUntil", SqlDbType.Bit).Value = false;
				sqlCommand.Parameters.Add("@DeleteOnly", SqlDbType.Bit).Value = false;
				sqlCommand.Parameters.Add("@CheckPerms", SqlDbType.Bit).Value = true;
				sqlCommand.Parameters.Add("@UpdateQuota", SqlDbType.Bit).Value = true;
				sqlCommand.Parameters.Add("@QuotaChange", SqlDbType.BigInt).Direction = ParameterDirection.Output;
				this.File.Web.Site.SqlSession.ExecuteNonQuery(sqlCommand);
				SPFileFragmentManager.HandleSqlResult((int)sqlParameter.Value);
			}
		}

		// Token: 0x0400863F RID: 34367
		private SPFile m_file;

		// Token: 0x04008640 RID: 34368
		private long m_maxrows;

		// Token: 0x04008641 RID: 34369
		private SPBasePermissions m_writePermMask = SPBasePermissions.ViewListItems | SPBasePermissions.EditListItems | SPBasePermissions.Open;

		// Token: 0x04008642 RID: 34370
		private SPBasePermissions m_readPermMask = SPBasePermissions.ViewListItems | SPBasePermissions.Open;

		// Token: 0x04008643 RID: 34371
		private SPBasePermissions m_deletePermMask = SPBasePermissions.ViewListItems | SPBasePermissions.EditListItems | SPBasePermissions.Open;

		// Token: 0x04008644 RID: 34372
		internal static Guid s_Partition0 = Guid.Empty;

		// Token: 0x04008645 RID: 34373
		internal static Guid s_Partition1 = new Guid("383adc0b-e66e-4438-95e6-e39ef9720122");

		// Token: 0x04008646 RID: 34374
		internal static Guid s_Partition2 = new Guid("7808f4dd-2385-49d6-b7ce-37aca5e43602");

		// Token: 0x04008647 RID: 34375
		internal static Guid s_Partition3 = new Guid("2a965d98-08e7-41f2-ab64-9f17c2c3c497");

		// Token: 0x04008648 RID: 34376
		internal static Guid s_Partition4 = new Guid("4ec1ef13-0b47-4707-9376-3f0f10d0228d");

		// Token: 0x04008649 RID: 34377
		internal static Guid s_Partition5 = new Guid("bbd4e3c0-21b4-463d-9279-9c5a9406aa8f");

		// Token: 0x0400864A RID: 34378
		internal static Guid s_Partition6 = new Guid("134ab3f4-cdcb-4260-925a-0d02e3d25c88");
	}
}
