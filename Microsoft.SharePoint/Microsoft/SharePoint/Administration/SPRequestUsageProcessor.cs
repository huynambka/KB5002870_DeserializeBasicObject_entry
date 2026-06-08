using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BD9 RID: 3033
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPRequestUsageProcessor
	{
		// Token: 0x0600827C RID: 33404 RVA: 0x003A8F3D File Offset: 0x003A713D
		internal SPRequestUsageProcessor(SPRequestUsageDefinition requestProvider)
		{
			if (requestProvider == null)
			{
				throw new ArgumentNullException("requestProvider");
			}
			this.m_RequestProvider = requestProvider;
		}

		// Token: 0x170026A3 RID: 9891
		// (get) Token: 0x0600827D RID: 33405 RVA: 0x003A8F60 File Offset: 0x003A7160
		internal SqlSession SqlSession
		{
			get
			{
				SqlSession sqlSession = this.m_SqlSession;
				if (sqlSession == null)
				{
					try
					{
						SPUsageApplicationProxy @default = SPUsageApplicationProxy.Default;
						if (@default != null && @default.UsageDataProcessor != null)
						{
							sqlSession = (this.m_SqlSession = @default.UsageApplication.UsageDatabase.SqlSession);
						}
					}
					catch
					{
					}
				}
				return sqlSession;
			}
		}

		// Token: 0x0600827E RID: 33406 RVA: 0x003A8FBC File Offset: 0x003A71BC
		internal void ProcessData(DateTime today)
		{
			SPRequestUsageProcessor.SPUsageContext.Initialize(today);
			SPRequestUsageProcessor.s_resetProperty = true;
			List<SPRequestUsageProcessor.SiteWebRecord> websWithUsageData = this.GetWebsWithUsageData();
			if (websWithUsageData == null || websWithUsageData.Count == 0)
			{
				ULS.SendTraceTag(963082609U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "No new usage data to process for any site between {0} and {1}.", new object[]
				{
					SPRequestUsageProcessor.SPUsageContext.s_UtcBeginDate,
					SPRequestUsageProcessor.SPUsageContext.s_UtcEndDate
				});
				return;
			}
			foreach (SPRequestUsageProcessor.SiteWebRecord siteWebRecord in websWithUsageData)
			{
				try
				{
					this.ProcessWebData(siteWebRecord);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(963082610U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Exception found while processing web usage data ({0}). Error: {1}", new object[] { siteWebRecord, ex });
				}
			}
		}

		// Token: 0x0600827F RID: 33407 RVA: 0x003A90A4 File Offset: 0x003A72A4
		private void ProcessWebData(SPRequestUsageProcessor.SiteWebRecord webRecord)
		{
			if (webRecord.IsEmpty)
			{
				return;
			}
			ULS.SendTraceTag(963082611U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Begin usage processing ({0}).", new object[] { webRecord });
			SPRequestUsageProcessor.SPWebUsageBlobManager spwebUsageBlobManager = null;
			try
			{
				spwebUsageBlobManager = new SPRequestUsageProcessor.SPWebUsageBlobManager();
				this.FillBlobManager(webRecord, spwebUsageBlobManager);
				spwebUsageBlobManager.OldBlob = SPRequestUsageProcessor.GetWebUsageBlob(webRecord, SPUsagePeriodType.day);
				spwebUsageBlobManager.GenerateNewBlob();
				SPRequestUsageProcessor.SaveWebUsageBlob(webRecord, spwebUsageBlobManager.NewBlob);
				SPRequestUsageProcessor.UpdateMetaInfo(webRecord, spwebUsageBlobManager);
			}
			finally
			{
				if (spwebUsageBlobManager != null)
				{
					spwebUsageBlobManager.Reset();
					spwebUsageBlobManager = null;
				}
			}
			ULS.SendTraceTag(963082612U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Ended usage processing ({0}).", new object[] { webRecord });
		}

		// Token: 0x06008280 RID: 33408 RVA: 0x003A9160 File Offset: 0x003A7360
		private List<SPRequestUsageProcessor.SiteWebRecord> GetWebsWithUsageData()
		{
			List<SPRequestUsageProcessor.SiteWebRecord> list = new List<SPRequestUsageProcessor.SiteWebRecord>();
			string text = "CREATE TABLE #Partitions (PartitionId tinyint)  INSERT INTO #Partitions (PartitionId)  SELECT PartitionId from dbo.fn_PartitionIdRangeMonthly(@BeginDate, @EndDate)  SELECT DISTINCT SiteId, WebId, SiteUrl, WebUrl, ServerUrl   FROM   " + SqlSession.QuoteIdentifier(this.m_RequestProvider.TableName) + " as t INNER JOIN #Partitions as p ON t.PartitionID = p.PartitionID  where [LogTime] BETWEEN @BeginDate AND @EndDate DROP TABLE #Partitions;";
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.DateTime)).Value = SPRequestUsageProcessor.SPUsageContext.s_UtcBeginDate;
				sqlCommand.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.DateTime)).Value = SPRequestUsageProcessor.SPUsageContext.s_UtcEndDate;
				using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
				{
					if (sqlDataReader != null && sqlDataReader.HasRows)
					{
						while (sqlDataReader.Read())
						{
							if (!sqlDataReader.IsDBNull(0) && !sqlDataReader.IsDBNull(1))
							{
								SPRequestUsageProcessor.SiteWebRecord siteWebRecord = default(SPRequestUsageProcessor.SiteWebRecord);
								siteWebRecord.SiteId = sqlDataReader.GetGuid(0);
								siteWebRecord.WebId = sqlDataReader.GetGuid(1);
								if (!siteWebRecord.IsEmpty)
								{
									siteWebRecord.WebDirName = (sqlDataReader.IsDBNull(2) ? string.Empty : sqlDataReader.GetString(2));
									siteWebRecord.WebLeafName = (sqlDataReader.IsDBNull(3) ? string.Empty : sqlDataReader.GetString(3));
									siteWebRecord.ServerUrl = (sqlDataReader.IsDBNull(4) ? string.Empty : sqlDataReader.GetString(4));
									list.Add(siteWebRecord);
								}
							}
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06008281 RID: 33409 RVA: 0x003A9310 File Offset: 0x003A7510
		private void FillBlobManager(SPRequestUsageProcessor.SiteWebRecord record, SPRequestUsageProcessor.SPWebUsageBlobManager blobManager)
		{
			if (record.IsEmpty || blobManager == null)
			{
				return;
			}
			string text = "CREATE TABLE #Partitions (PartitionId tinyint)  INSERT INTO #Partitions (PartitionId)  SELECT PartitionId from dbo.fn_PartitionIdRangeMonthly(@BeginDate, @EndDate)  SELECT UserLogin, DocumentPath, ReferrerUrl, Browser, BytesConsumed, HttpStatus, UserAgent, UserLogin  FROM " + SqlSession.QuoteIdentifier(this.m_RequestProvider.TableName) + " as t WITH (READPAST) INNER JOIN #Partitions as p ON t.PartitionID = p.PartitionID  WHERE WebId = @WebId AND ([LogTime] BETWEEN @BeginDate AND @EndDate) DROP TABLE #Partitions;";
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.Parameters.Add(new SqlParameter("@WebId", SqlDbType.UniqueIdentifier)).Value = record.WebId;
				sqlCommand.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.DateTime)).Value = SPRequestUsageProcessor.SPUsageContext.s_UtcBeginDate;
				sqlCommand.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.DateTime)).Value = SPRequestUsageProcessor.SPUsageContext.s_UtcEndDate;
				ULS.SendTraceTag(963082613U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Reading usage data from logging db (webRecord={0}).", new object[] { record });
				using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
				{
					if (sqlDataReader != null && sqlDataReader.HasRows)
					{
						while (sqlDataReader.Read())
						{
							bool flag = true;
							try
							{
								string text2 = ((sqlDataReader["DocumentPath"] == null) ? string.Empty : sqlDataReader["DocumentPath"].ToString());
								int num = (int)Convert.ToInt16(sqlDataReader["HttpStatus"], CultureInfo.InvariantCulture);
								string text3 = ((sqlDataReader["UserAgent"] == null) ? string.Empty : sqlDataReader["UserAgent"].ToString());
								string text4 = ((sqlDataReader["UserLogin"] == null) ? string.Empty : sqlDataReader["UserLogin"].ToString());
								if (this.m_RequestProvider.FilterRequest(num, text2, text3, text4))
								{
									flag = false;
								}
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(1651139125U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Getting url or statuscode failed for row. {0}", new object[] { ex.Message });
							}
							if (flag)
							{
								blobManager.ProcessRow(sqlDataReader, flag);
							}
						}
					}
				}
				ULS.SendTraceTag(963082614U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Read usage data from logging db (webRecord={0}).", new object[] { record });
			}
		}

		// Token: 0x06008282 RID: 33410 RVA: 0x003A9590 File Offset: 0x003A7790
		private static SPRequestUsageProcessor.SPWebUsageBlob GetWebUsageBlob(SPRequestUsageProcessor.SiteWebRecord record, SPUsagePeriodType blobType)
		{
			if (record.IsEmpty)
			{
				return null;
			}
			SPRequestUsageProcessor.SPWebUsageBlob spwebUsageBlob = null;
			using (SPSite spsite = new SPSite(record.SiteId))
			{
				if (spsite == null)
				{
					return null;
				}
				string text = ((record.RelativePath[0] == '/') ? record.RelativePath.Substring(1) : record.RelativePath);
				int num = text.LastIndexOf('/');
				string text2;
				string text3;
				if (num < 0)
				{
					text2 = string.Empty;
					text3 = text;
				}
				else
				{
					text2 = text.Substring(0, num);
					text3 = text.Substring(num + 1);
				}
				ULS.SendTraceTag(963082615U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Reading usage binary blob (webRecord={0}).", new object[] { record });
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetWebUsageData(new Guid?(record.SiteId), text2, text3, new byte?((byte)Convert.ToInt32(blobType, CultureInfo.InvariantCulture))))
				{
					using (SqlDataReader sqlDataReader = spsite.ContentDatabase.SqlSession.ExecuteReader(spsqlCommand))
					{
						if (sqlDataReader != null && sqlDataReader.HasRows)
						{
							sqlDataReader.Read();
							spwebUsageBlob = new SPRequestUsageProcessor.SPWebUsageBlob();
							spwebUsageBlob.LoadFromReader(sqlDataReader);
						}
					}
					ULS.SendTraceTag(963082616U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Read usage binary blob (webRecord={0}).", new object[] { record });
				}
			}
			return spwebUsageBlob;
		}

		// Token: 0x06008283 RID: 33411 RVA: 0x003A9750 File Offset: 0x003A7950
		private static void SaveWebUsageBlob(SPRequestUsageProcessor.SiteWebRecord record, SPRequestUsageProcessor.SPWebUsageBlob blob)
		{
			if (record.IsEmpty || blob == null)
			{
				return;
			}
			using (SPSite spsite = new SPSite(record.SiteId))
			{
				if (spsite != null)
				{
					using (MemoryStream memoryStream = new MemoryStream())
					{
						BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
						blob.CopyToWriter(binaryWriter);
						binaryWriter.Flush();
						memoryStream.Position = 0L;
						SqlBytes sqlBytes = new SqlBytes(memoryStream);
						using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SetWebUsageData(new Guid?(record.SiteId), (record.RelativePath[0] == '/') ? record.RelativePath.Substring(1) : record.RelativePath, new int?(Convert.ToInt32(blob.BlobType, CultureInfo.InvariantCulture)), sqlBytes.Buffer, new long?(blob.BytesConsumed), new int?(blob.Version), new short?((short)SPRequestUsageProcessor.SPUsageContext.s_Yesterday)))
						{
							spsite.ContentDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
						}
					}
				}
			}
		}

		// Token: 0x06008284 RID: 33412 RVA: 0x003A988C File Offset: 0x003A7A8C
		private static void UpdateMetaInfo(SPRequestUsageProcessor.SiteWebRecord record, SPRequestUsageProcessor.SPWebUsageBlobManager blobmgr)
		{
			try
			{
				using (SPSite spsite = new SPSite(record.SiteId))
				{
					if (spsite != null)
					{
						SPWeb rootWeb = spsite.RootWeb;
						if (rootWeb != null)
						{
							long num = Convert.ToInt64(blobmgr.ProcessedCount);
							long bytesConsumed = blobmgr.BytesConsumed;
							if (SPRequestUsageProcessor.s_resetProperty)
							{
								SPRequestUsageProcessor.UpdateProperty(ref rootWeb, "vti_siteusagetotalvisits", num, false);
								SPRequestUsageProcessor.UpdateProperty(ref rootWeb, "vti_siteusagetotalbandwidth", bytesConsumed, false);
								SPRequestUsageProcessor.s_resetProperty = false;
							}
							else
							{
								SPRequestUsageProcessor.UpdateProperty(ref rootWeb, "vti_siteusagetotalvisits", num, true);
								SPRequestUsageProcessor.UpdateProperty(ref rootWeb, "vti_siteusagetotalbandwidth", bytesConsumed, true);
							}
							rootWeb.Properties.Update();
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1667772532U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Updating Usage properties failed with exception: {0}(webRecord={1}).", new object[] { record, ex.Message });
			}
		}

		// Token: 0x06008285 RID: 33413 RVA: 0x003A997C File Offset: 0x003A7B7C
		private static void UpdateProperty(ref SPWeb web, string propertyName, long currValue, bool append)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (web.Properties.ContainsKey(propertyName))
			{
				string text = web.Properties[propertyName];
				if (!string.IsNullOrEmpty(text) && append)
				{
					long num = Convert.ToInt64(text, CultureInfo.InvariantCulture);
					currValue += num;
				}
				web.Properties.Remove(propertyName);
			}
			web.Properties.Add(propertyName, currValue.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x04004963 RID: 18787
		private SPRequestUsageDefinition m_RequestProvider;

		// Token: 0x04004964 RID: 18788
		private SqlSession m_SqlSession;

		// Token: 0x04004965 RID: 18789
		private static bool s_resetProperty;

		// Token: 0x02000BDA RID: 3034
		internal static class SPUsageContext
		{
			// Token: 0x06008286 RID: 33414 RVA: 0x003A99FC File Offset: 0x003A7BFC
			public static ushort GetDayCount(DateTime date)
			{
				return (ushort)date.Subtract(SPRequestUsageProcessor.SPUsageContext.s_ReferenceDate).Days;
			}

			// Token: 0x06008287 RID: 33415 RVA: 0x003A9A1E File Offset: 0x003A7C1E
			public static void Initialize()
			{
				SPRequestUsageProcessor.SPUsageContext.Initialize(DateTime.Now);
			}

			// Token: 0x06008288 RID: 33416 RVA: 0x003A9A2C File Offset: 0x003A7C2C
			public static void Initialize(DateTime date)
			{
				SPRequestUsageProcessor.SPUsageContext.s_UtcDate = ((date.Kind == DateTimeKind.Utc) ? date : date.ToUniversalTime());
				SPRequestUsageProcessor.SPUsageContext.s_UtcEndDate = ((date.Kind == DateTimeKind.Utc) ? date.Date : date.Date.ToUniversalTime());
				SPRequestUsageProcessor.SPUsageContext.s_UtcBeginDate = SPRequestUsageProcessor.SPUsageContext.s_UtcEndDate.Subtract(TimeSpan.FromDays(1.0));
				SPRequestUsageProcessor.SPUsageContext.s_Yesterday = SPRequestUsageProcessor.SPUsageContext.GetDayCount(date) - 1;
				SPRequestUsageProcessor.SPUsageContext.s_DailyExpirationDay = SPRequestUsageProcessor.SPUsageContext.s_Yesterday - 31;
				SPRequestUsageProcessor.SPUsageContext.s_MonthlyExpirationDay = SPRequestUsageProcessor.SPUsageContext.s_Yesterday - SPRequestUsageProcessor.SPUsageContext.GetDayCount(date.AddMonths(-32));
			}

			// Token: 0x04004966 RID: 18790
			public const int V_STSUP_MONTHS = 32;

			// Token: 0x04004967 RID: 18791
			public const int V_STSUP_MONTH_BITS = 32;

			// Token: 0x04004968 RID: 18792
			public const int V_STSUP_DAYS = 31;

			// Token: 0x04004969 RID: 18793
			public const int V_STSUP_DAY_BITS = 32;

			// Token: 0x0400496A RID: 18794
			public const int V_STSUP_VALUES = 32;

			// Token: 0x0400496B RID: 18795
			public const int V_STSUP_MAX_WFE = 16;

			// Token: 0x0400496C RID: 18796
			public const int V_STSUP_NUMDICTS = 7;

			// Token: 0x0400496D RID: 18797
			public const int V_STSUP_NUMPERIODS = 2;

			// Token: 0x0400496E RID: 18798
			public static readonly DateTime s_ReferenceDate = new DateTime(1899, 1, 1);

			// Token: 0x0400496F RID: 18799
			public static ushort s_Yesterday;

			// Token: 0x04004970 RID: 18800
			public static ushort s_DailyExpirationDay;

			// Token: 0x04004971 RID: 18801
			public static ushort s_MonthlyExpirationDay;

			// Token: 0x04004972 RID: 18802
			public static DateTime s_UtcDate;

			// Token: 0x04004973 RID: 18803
			public static DateTime s_UtcBeginDate;

			// Token: 0x04004974 RID: 18804
			public static DateTime s_UtcEndDate;
		}

		// Token: 0x02000BDB RID: 3035
		internal struct SiteWebRecord
		{
			// Token: 0x170026A4 RID: 9892
			// (get) Token: 0x0600828A RID: 33418 RVA: 0x003A9ADF File Offset: 0x003A7CDF
			public bool IsEmpty
			{
				get
				{
					return this.SiteId == Guid.Empty || this.WebId == Guid.Empty;
				}
			}

			// Token: 0x170026A5 RID: 9893
			// (get) Token: 0x0600828B RID: 33419 RVA: 0x003A9B08 File Offset: 0x003A7D08
			public string ServerFullPath
			{
				get
				{
					StringBuilder stringBuilder = new StringBuilder();
					if (string.IsNullOrEmpty(this.ServerUrl))
					{
						return string.Empty;
					}
					stringBuilder.Append(this.ServerUrl);
					stringBuilder.Append(this.RelativePath);
					return stringBuilder.ToString();
				}
			}

			// Token: 0x170026A6 RID: 9894
			// (get) Token: 0x0600828C RID: 33420 RVA: 0x003A9B50 File Offset: 0x003A7D50
			public string RelativePath
			{
				get
				{
					StringBuilder stringBuilder = new StringBuilder();
					if (string.IsNullOrEmpty(this.WebDirName) || this.WebDirName[0] != '/')
					{
						stringBuilder.Append('/');
					}
					stringBuilder.Append(this.WebDirName);
					if (string.IsNullOrEmpty(this.WebLeafName))
					{
						return stringBuilder.ToString();
					}
					if (stringBuilder[stringBuilder.Length - 1] != '/')
					{
						stringBuilder.Append('/');
					}
					if (this.WebLeafName[0] == '/')
					{
						stringBuilder.Append(this.WebLeafName.Substring(1));
					}
					else
					{
						stringBuilder.Append(this.WebLeafName);
					}
					return stringBuilder.ToString();
				}
			}

			// Token: 0x0600828D RID: 33421 RVA: 0x003A9C00 File Offset: 0x003A7E00
			public override string ToString()
			{
				return string.Format(CultureInfo.InvariantCulture, "Site.Id={0},Web.Id={1},Web.RelPath='{2}'", new object[] { this.SiteId, this.WebId, this.RelativePath });
			}

			// Token: 0x04004975 RID: 18805
			public Guid SiteId;

			// Token: 0x04004976 RID: 18806
			public Guid WebId;

			// Token: 0x04004977 RID: 18807
			public string WebDirName;

			// Token: 0x04004978 RID: 18808
			public string WebLeafName;

			// Token: 0x04004979 RID: 18809
			public string ServerUrl;
		}

		// Token: 0x02000BDC RID: 3036
		internal sealed class SPWebUsageBlobManager
		{
			// Token: 0x0600828E RID: 33422 RVA: 0x003A9C49 File Offset: 0x003A7E49
			internal SPWebUsageBlobManager()
			{
			}

			// Token: 0x170026A7 RID: 9895
			// (get) Token: 0x0600828F RID: 33423 RVA: 0x003A9C51 File Offset: 0x003A7E51
			internal uint ProcessedCount
			{
				get
				{
					return this.m_ProcessedCount;
				}
			}

			// Token: 0x170026A8 RID: 9896
			// (get) Token: 0x06008290 RID: 33424 RVA: 0x003A9C59 File Offset: 0x003A7E59
			internal long BytesConsumed
			{
				get
				{
					return this.m_BytesConsumed;
				}
			}

			// Token: 0x170026A9 RID: 9897
			// (get) Token: 0x06008291 RID: 33425 RVA: 0x003A9C61 File Offset: 0x003A7E61
			// (set) Token: 0x06008292 RID: 33426 RVA: 0x003A9C69 File Offset: 0x003A7E69
			internal SPRequestUsageProcessor.SPWebUsageBlob OldBlob
			{
				get
				{
					return this.m_OldBlob;
				}
				set
				{
					this.m_OldBlob = value;
				}
			}

			// Token: 0x170026AA RID: 9898
			// (get) Token: 0x06008293 RID: 33427 RVA: 0x003A9C72 File Offset: 0x003A7E72
			internal SPRequestUsageProcessor.SPWebUsageBlob NewBlob
			{
				get
				{
					return this.m_NewBlob;
				}
			}

			// Token: 0x06008294 RID: 33428 RVA: 0x003A9C7C File Offset: 0x003A7E7C
			internal void ProcessRow(SqlDataReader reader, bool fLog)
			{
				if (reader == null)
				{
					throw new ArgumentNullException("reader");
				}
				this.StoreKey(1, reader.GetString(0));
				this.StoreKey(0, reader.GetString(1));
				if (fLog)
				{
					this.StoreKey(4, reader.GetString(2));
				}
				this.StoreKey(3, reader.GetString(3));
				this.m_BytesConsumed += (long)reader.GetInt32(4);
				this.m_ProcessedCount += 1U;
			}

			// Token: 0x06008295 RID: 33429 RVA: 0x003A9CF8 File Offset: 0x003A7EF8
			internal void Reset()
			{
				this.m_ProcessedCount = 0U;
				this.m_BytesConsumed = 0L;
				for (int i = 0; i < 7; i++)
				{
					this.GetStorage(i).Clear();
				}
			}

			// Token: 0x06008296 RID: 33430 RVA: 0x003A9D2C File Offset: 0x003A7F2C
			internal SPRequestUsageProcessor.SPWebUsageBlob GenerateNewBlob()
			{
				SPRequestUsageProcessor.SPWebUsageBlob spwebUsageBlob = new SPRequestUsageProcessor.SPWebUsageBlob();
				spwebUsageBlob.Header = SPRequestUsageProcessor.VUsageBlobHeader.NewHeader();
				bool flag = false;
				if (this.m_OldBlob != null)
				{
					this.m_OldBlob.Initialize();
					flag = this.m_OldBlob.RecordCount > 0;
				}
				for (int i = 0; i < 7; i++)
				{
					if (flag)
					{
						foreach (SPRequestUsageProcessor.VUsageRecord vusageRecord in this.m_OldBlob.GetRecords(i))
						{
							uint hitCount = this.GetHitCount(i, vusageRecord.Key, true);
							spwebUsageBlob.AddRecord(i, hitCount, vusageRecord);
						}
					}
					foreach (KeyValuePair<string, int> keyValuePair in this.GetStorage(i))
					{
						spwebUsageBlob.AddRecord(i, (uint)keyValuePair.Value, keyValuePair.Key);
					}
					this.ClearStorage(i);
				}
				SPRequestUsageProcessor.VUsageBlobHeader header = spwebUsageBlob.Header;
				spwebUsageBlob.BytesConsumed = this.m_BytesConsumed;
				spwebUsageBlob.BlobType = SPUsagePeriodType.day;
				if (flag)
				{
					spwebUsageBlob.Version = this.m_OldBlob.Version;
					header.rolloverDayOfMonth = this.m_OldBlob.Header.rolloverDayOfMonth;
					header.version = this.m_OldBlob.Header.version;
				}
				else
				{
					spwebUsageBlob.Version = 0;
					header.rolloverDayOfMonth = (byte)(DateTime.Now.Ticks % 27L);
				}
				header.lastAccessedDay = SPRequestUsageProcessor.SPUsageContext.s_Yesterday;
				spwebUsageBlob.Header = header;
				this.m_NewBlob = spwebUsageBlob;
				return spwebUsageBlob;
			}

			// Token: 0x06008297 RID: 33431 RVA: 0x003A9EDC File Offset: 0x003A80DC
			private void StoreKey(int storageId, string key)
			{
				if (string.IsNullOrEmpty(key))
				{
					return;
				}
				Dictionary<string, int> storage = this.GetStorage(storageId);
				if (storage.ContainsKey(key))
				{
					Dictionary<string, int> dictionary;
					(dictionary = storage)[key] = dictionary[key] + 1;
					return;
				}
				storage[key] = 1;
			}

			// Token: 0x06008298 RID: 33432 RVA: 0x003A9F20 File Offset: 0x003A8120
			private uint GetHitCount(int storageId, string key, bool remove)
			{
				if (string.IsNullOrEmpty(key))
				{
					return 0U;
				}
				int num = 0;
				Dictionary<string, int> storage = this.GetStorage(storageId);
				if (storage.TryGetValue(key, out num) && remove)
				{
					storage.Remove(key);
				}
				return (uint)num;
			}

			// Token: 0x06008299 RID: 33433 RVA: 0x003A9F58 File Offset: 0x003A8158
			private Dictionary<string, int> GetStorage(int storageId)
			{
				if (storageId < 0 || storageId > 7)
				{
					throw new ArgumentOutOfRangeException("storageId");
				}
				if (this.m_UsageData == null)
				{
					this.m_UsageData = new Dictionary<int, Dictionary<string, int>>(7);
				}
				if (!this.m_UsageData.ContainsKey(storageId))
				{
					this.m_UsageData[storageId] = new Dictionary<string, int>();
				}
				return this.m_UsageData[storageId];
			}

			// Token: 0x0600829A RID: 33434 RVA: 0x003A9FB8 File Offset: 0x003A81B8
			private void ClearStorage(int storageId)
			{
				if (storageId < 0 || storageId > 7)
				{
					return;
				}
				if (this.m_UsageData == null)
				{
					return;
				}
				Dictionary<string, int> dictionary = null;
				if (this.m_UsageData.TryGetValue(storageId, out dictionary))
				{
					dictionary.Clear();
					this.m_UsageData.Remove(storageId);
				}
			}

			// Token: 0x0400497A RID: 18810
			private Dictionary<int, Dictionary<string, int>> m_UsageData;

			// Token: 0x0400497B RID: 18811
			private uint m_ProcessedCount;

			// Token: 0x0400497C RID: 18812
			private long m_BytesConsumed;

			// Token: 0x0400497D RID: 18813
			private SPRequestUsageProcessor.SPWebUsageBlob m_OldBlob;

			// Token: 0x0400497E RID: 18814
			private SPRequestUsageProcessor.SPWebUsageBlob m_NewBlob;
		}

		// Token: 0x02000BDD RID: 3037
		internal class SPWebUsageBlob
		{
			// Token: 0x0600829B RID: 33435 RVA: 0x003A9FFC File Offset: 0x003A81FC
			internal SPWebUsageBlob()
			{
			}

			// Token: 0x170026AB RID: 9899
			// (get) Token: 0x0600829C RID: 33436 RVA: 0x003AA004 File Offset: 0x003A8204
			// (set) Token: 0x0600829D RID: 33437 RVA: 0x003AA00C File Offset: 0x003A820C
			internal SPRequestUsageProcessor.VUsageBlobHeader Header
			{
				get
				{
					return this.m_Header;
				}
				set
				{
					this.m_Header = value;
				}
			}

			// Token: 0x170026AC RID: 9900
			// (get) Token: 0x0600829E RID: 33438 RVA: 0x003AA015 File Offset: 0x003A8215
			// (set) Token: 0x0600829F RID: 33439 RVA: 0x003AA01D File Offset: 0x003A821D
			internal SPUsagePeriodType BlobType
			{
				get
				{
					return this.m_BlobType;
				}
				set
				{
					this.m_BlobType = value;
				}
			}

			// Token: 0x170026AD RID: 9901
			// (get) Token: 0x060082A0 RID: 33440 RVA: 0x003AA026 File Offset: 0x003A8226
			internal byte[] BlobBuffer
			{
				get
				{
					return this.m_Blob.Buffer;
				}
			}

			// Token: 0x170026AE RID: 9902
			// (get) Token: 0x060082A1 RID: 33441 RVA: 0x003AA033 File Offset: 0x003A8233
			// (set) Token: 0x060082A2 RID: 33442 RVA: 0x003AA03B File Offset: 0x003A823B
			internal int Version
			{
				get
				{
					return this.m_Version;
				}
				set
				{
					this.m_Version = value;
				}
			}

			// Token: 0x170026AF RID: 9903
			// (get) Token: 0x060082A3 RID: 33443 RVA: 0x003AA044 File Offset: 0x003A8244
			// (set) Token: 0x060082A4 RID: 33444 RVA: 0x003AA04C File Offset: 0x003A824C
			internal long BytesConsumed
			{
				get
				{
					return this.m_BytesConsumed;
				}
				set
				{
					this.m_BytesConsumed = value;
				}
			}

			// Token: 0x170026B0 RID: 9904
			// (get) Token: 0x060082A5 RID: 33445 RVA: 0x003AA055 File Offset: 0x003A8255
			internal int RecordCount
			{
				get
				{
					return this.m_RecordCount;
				}
			}

			// Token: 0x060082A6 RID: 33446 RVA: 0x003AA060 File Offset: 0x003A8260
			internal void LoadFromReader(SqlDataReader reader)
			{
				if (reader == null || !reader.HasRows)
				{
					return;
				}
				if (reader.IsDBNull(0) || reader.IsDBNull(1))
				{
					this.m_Blob = null;
					this.m_Version = 0;
					return;
				}
				this.m_Blob = reader.GetSqlBytes(0);
				this.m_Version = reader.GetInt32(1);
				if (this.m_Blob.Length < (long)SPRequestUsageProcessor.VUsageBlobHeader.Size)
				{
					this.m_Blob = null;
					this.m_Version = 0;
				}
			}

			// Token: 0x060082A7 RID: 33447 RVA: 0x003AA0D8 File Offset: 0x003A82D8
			internal void Initialize()
			{
				if (this.m_Initialized)
				{
					return;
				}
				if (this.m_Blob == null || this.m_Blob.IsNull || this.m_Blob.Length < (long)SPRequestUsageProcessor.VUsageBlobHeader.Size)
				{
					this.m_RecordCount = 0;
					this.m_Initialized = true;
					this.m_Blob = null;
					return;
				}
				this.m_RecordCount = 0;
				try
				{
					using (BinaryReader binaryReader = new BinaryReader(this.m_Blob.Stream, new UTF8Encoding()))
					{
						this.m_Header = SPRequestUsageProcessor.SPWebUsageBlob.ReadHeader(binaryReader);
						this.m_Records = new Dictionary<int, List<SPRequestUsageProcessor.VUsageRecord>>();
						for (int i = 0; i < 7; i++)
						{
							SPRequestUsageProcessor.VUsageRecord vusageRecord = new SPRequestUsageProcessor.VUsageRecord();
							vusageRecord.LoadFromReader(binaryReader);
							this.m_Records.Add(i, SPRequestUsageProcessor.SPWebUsageBlob.ReadRecords(binaryReader, this.m_Header.cListItems[i]));
							this.m_RecordCount++;
						}
					}
				}
				catch (EndOfStreamException)
				{
					this.m_RecordCount = 0;
				}
				this.m_Initialized = true;
				this.m_Blob = null;
			}

			// Token: 0x060082A8 RID: 33448 RVA: 0x003AA1E8 File Offset: 0x003A83E8
			internal List<SPRequestUsageProcessor.VUsageRecord> GetRecords(int storageId)
			{
				if (storageId < 0 || storageId > 7)
				{
					throw new ArgumentOutOfRangeException("storageId");
				}
				if (this.m_Records == null)
				{
					this.m_Records = new Dictionary<int, List<SPRequestUsageProcessor.VUsageRecord>>(7);
				}
				if (!this.m_Records.ContainsKey(storageId))
				{
					this.m_Records[storageId] = new List<SPRequestUsageProcessor.VUsageRecord>();
				}
				return this.m_Records[storageId];
			}

			// Token: 0x060082A9 RID: 33449 RVA: 0x003AA248 File Offset: 0x003A8448
			internal bool AddRecord(int storageId, uint hits, SPRequestUsageProcessor.VUsageRecord oldRecord)
			{
				if (oldRecord == null || string.IsNullOrEmpty(oldRecord.Key))
				{
					return false;
				}
				if (hits == 0U)
				{
					if (this.m_BlobType == SPUsagePeriodType.day)
					{
						if (SPRequestUsageProcessor.SPUsageContext.s_DailyExpirationDay > oldRecord.Header.lastAccessedDay)
						{
							return false;
						}
					}
					else if (SPRequestUsageProcessor.SPUsageContext.s_MonthlyExpirationDay > oldRecord.Header.lastAccessedDay)
					{
						return false;
					}
				}
				SPRequestUsageProcessor.VUsageRecord vusageRecord = SPRequestUsageProcessor.VUsageRecord.Copy(oldRecord);
				vusageRecord.AlignToYesterday();
				SPRequestUsageProcessor.VHitVectorHeader header = vusageRecord.Header;
				header.lastAccessedDay = SPRequestUsageProcessor.SPUsageContext.s_Yesterday;
				header.bitVector |= 2147483648U;
				header.cTotal += hits;
				header.cBytes = header.GetTotalSize();
				vusageRecord.Header = header;
				vusageRecord.Values[0] = hits;
				List<SPRequestUsageProcessor.VUsageRecord> records = this.GetRecords(storageId);
				if (records != null)
				{
					records.Add(vusageRecord);
					return true;
				}
				return false;
			}

			// Token: 0x060082AA RID: 33450 RVA: 0x003AA310 File Offset: 0x003A8510
			internal bool AddRecord(int storageId, uint hits, string key)
			{
				if (string.IsNullOrEmpty(key) || hits <= 0U)
				{
					return false;
				}
				SPRequestUsageProcessor.VUsageRecord vusageRecord = new SPRequestUsageProcessor.VUsageRecord();
				SPRequestUsageProcessor.VHitVectorHeader vhitVectorHeader = SPRequestUsageProcessor.VHitVectorHeader.NewHeader();
				vhitVectorHeader.cTotal = hits;
				vhitVectorHeader.cBytes = vhitVectorHeader.GetTotalSize();
				vusageRecord.Key = key;
				vusageRecord.Header = vhitVectorHeader;
				vusageRecord.Values[0] = hits;
				List<SPRequestUsageProcessor.VUsageRecord> records = this.GetRecords(storageId);
				if (records != null)
				{
					records.Add(vusageRecord);
					return true;
				}
				return false;
			}

			// Token: 0x060082AB RID: 33451 RVA: 0x003AA37C File Offset: 0x003A857C
			internal void CopyToWriter(BinaryWriter writer)
			{
				for (int i = 0; i < SPRequestUsageProcessor.VUsageBlobHeader.Size; i++)
				{
					writer.Write('\0');
				}
				for (int j = 0; j < 7; j++)
				{
					this.m_Header.listOffset[j] = (uint)writer.BaseStream.Position;
					SPRequestUsageProcessor.VHitVectorHeader vhitVectorHeader = SPRequestUsageProcessor.VHitVectorHeader.NewHeader();
					vhitVectorHeader.bitVector = uint.MaxValue;
					vhitVectorHeader.cBytes = vhitVectorHeader.GetTotalSize();
					new SPRequestUsageProcessor.VUsageRecord
					{
						Key = string.Empty,
						Header = vhitVectorHeader
					}.CopyToWriter(writer);
					List<SPRequestUsageProcessor.VUsageRecord> records = this.GetRecords(j);
					if (records == null || records.Count <= 0)
					{
						this.m_Header.cListItems[j] = 0U;
					}
					else
					{
						this.m_Header.cListItems[j] = (uint)this.GetRecords(j).Count;
						foreach (SPRequestUsageProcessor.VUsageRecord vusageRecord in this.GetRecords(j))
						{
							vusageRecord.CopyToWriter(writer);
						}
					}
				}
				writer.BaseStream.Position = 0L;
				this.WriteHeader(writer);
			}

			// Token: 0x060082AC RID: 33452 RVA: 0x003AA4A4 File Offset: 0x003A86A4
			private static SPRequestUsageProcessor.VUsageBlobHeader ReadHeader(BinaryReader reader)
			{
				SPRequestUsageProcessor.VUsageBlobHeader vusageBlobHeader = default(SPRequestUsageProcessor.VUsageBlobHeader);
				vusageBlobHeader.cBytes = reader.ReadUInt32();
				vusageBlobHeader.version = reader.ReadUInt32();
				vusageBlobHeader.listOffset = new uint[7];
				for (int i = 0; i < 7; i++)
				{
					vusageBlobHeader.listOffset[i] = reader.ReadUInt32();
				}
				vusageBlobHeader.cListItems = new uint[7];
				for (int j = 0; j < 7; j++)
				{
					vusageBlobHeader.cListItems[j] = reader.ReadUInt32();
				}
				vusageBlobHeader.lastAccessedDay = reader.ReadUInt16();
				vusageBlobHeader.rolloverDayOfMonth = reader.ReadByte();
				vusageBlobHeader.formatVersion = reader.ReadByte();
				vusageBlobHeader.dateStamps = new ushort[16];
				for (int k = 0; k < 16; k++)
				{
					vusageBlobHeader.dateStamps[k] = reader.ReadUInt16();
				}
				return vusageBlobHeader;
			}

			// Token: 0x060082AD RID: 33453 RVA: 0x003AA578 File Offset: 0x003A8778
			private void WriteHeader(BinaryWriter writer)
			{
				writer.Write(this.m_Header.cBytes);
				writer.Write(this.m_Header.version);
				for (int i = 0; i < 7; i++)
				{
					writer.Write(this.m_Header.listOffset[i]);
				}
				for (int j = 0; j < 7; j++)
				{
					writer.Write(this.m_Header.cListItems[j]);
				}
				writer.Write(this.m_Header.lastAccessedDay);
				writer.Write(this.m_Header.rolloverDayOfMonth);
				writer.Write(this.m_Header.formatVersion);
				for (int k = 0; k < 16; k++)
				{
					writer.Write(this.m_Header.dateStamps[k]);
				}
			}

			// Token: 0x060082AE RID: 33454 RVA: 0x003AA638 File Offset: 0x003A8838
			private static List<SPRequestUsageProcessor.VUsageRecord> ReadRecords(BinaryReader reader, uint count)
			{
				List<SPRequestUsageProcessor.VUsageRecord> list = new List<SPRequestUsageProcessor.VUsageRecord>();
				for (uint num = 0U; num < count; num += 1U)
				{
					SPRequestUsageProcessor.VUsageRecord vusageRecord = new SPRequestUsageProcessor.VUsageRecord();
					vusageRecord.LoadFromReader(reader);
					list.Add(vusageRecord);
				}
				return list;
			}

			// Token: 0x0400497F RID: 18815
			private SqlBytes m_Blob;

			// Token: 0x04004980 RID: 18816
			private int m_Version;

			// Token: 0x04004981 RID: 18817
			private long m_BytesConsumed;

			// Token: 0x04004982 RID: 18818
			private SPUsagePeriodType m_BlobType;

			// Token: 0x04004983 RID: 18819
			private SPRequestUsageProcessor.VUsageBlobHeader m_Header;

			// Token: 0x04004984 RID: 18820
			private bool m_Initialized;

			// Token: 0x04004985 RID: 18821
			private Dictionary<int, List<SPRequestUsageProcessor.VUsageRecord>> m_Records;

			// Token: 0x04004986 RID: 18822
			private int m_RecordCount;
		}

		// Token: 0x02000BDE RID: 3038
		internal class VUsageRecord
		{
			// Token: 0x060082AF RID: 33455 RVA: 0x003AA66C File Offset: 0x003A886C
			internal VUsageRecord()
			{
				this.m_Values = new uint[32];
			}

			// Token: 0x060082B0 RID: 33456 RVA: 0x003AA681 File Offset: 0x003A8881
			private VUsageRecord(string key, SPRequestUsageProcessor.VHitVectorHeader header, uint[] values)
			{
				this.m_Key = key;
				this.m_Header = header;
				this.m_Values = values;
			}

			// Token: 0x170026B1 RID: 9905
			// (get) Token: 0x060082B1 RID: 33457 RVA: 0x003AA69E File Offset: 0x003A889E
			// (set) Token: 0x060082B2 RID: 33458 RVA: 0x003AA6A6 File Offset: 0x003A88A6
			internal string Key
			{
				get
				{
					return this.m_Key;
				}
				set
				{
					this.m_Key = value;
				}
			}

			// Token: 0x170026B2 RID: 9906
			// (get) Token: 0x060082B3 RID: 33459 RVA: 0x003AA6AF File Offset: 0x003A88AF
			// (set) Token: 0x060082B4 RID: 33460 RVA: 0x003AA6B7 File Offset: 0x003A88B7
			internal SPRequestUsageProcessor.VHitVectorHeader Header
			{
				get
				{
					return this.m_Header;
				}
				set
				{
					this.m_Header = value;
				}
			}

			// Token: 0x170026B3 RID: 9907
			// (get) Token: 0x060082B5 RID: 33461 RVA: 0x003AA6C0 File Offset: 0x003A88C0
			// (set) Token: 0x060082B6 RID: 33462 RVA: 0x003AA6C8 File Offset: 0x003A88C8
			internal uint[] Values
			{
				get
				{
					return this.m_Values;
				}
				set
				{
					this.m_Values = value;
				}
			}

			// Token: 0x060082B7 RID: 33463 RVA: 0x003AA6D1 File Offset: 0x003A88D1
			internal void LoadFromReader(BinaryReader reader)
			{
				this.m_Key = SPRequestUsageProcessor.VUsageRecord.ReadKey(reader);
				this.m_Header = SPRequestUsageProcessor.VUsageRecord.ReadHeader(reader);
				this.LoadValues(reader);
			}

			// Token: 0x060082B8 RID: 33464 RVA: 0x003AA6F2 File Offset: 0x003A88F2
			internal void CopyToWriter(BinaryWriter writer)
			{
				this.WriteKey(writer);
				this.WriteHeader(writer);
				this.WriteValues(writer);
			}

			// Token: 0x060082B9 RID: 33465 RVA: 0x003AA709 File Offset: 0x003A8909
			internal static SPRequestUsageProcessor.VUsageRecord Copy(SPRequestUsageProcessor.VUsageRecord source)
			{
				return new SPRequestUsageProcessor.VUsageRecord(source.Key, source.Header, source.Values);
			}

			// Token: 0x060082BA RID: 33466 RVA: 0x003AA724 File Offset: 0x003A8924
			internal void AlignToYesterday()
			{
				int num = (int)(SPRequestUsageProcessor.SPUsageContext.s_Yesterday - this.m_Header.lastAccessedDay);
				if (num == 0)
				{
					return;
				}
				if (num > 0)
				{
					this.m_Header.bitVector = this.m_Header.bitVector >> num;
					uint num2 = 0U;
					for (int i = 31; i >= 0; i--)
					{
						if (i - num >= 0)
						{
							this.m_Values[i] = this.m_Values[i - num];
							num2 += this.m_Values[i];
						}
						else
						{
							this.m_Values[i] = 0U;
						}
					}
					this.m_Header.cTotal = num2;
				}
			}

			// Token: 0x060082BB RID: 33467 RVA: 0x003AA7AC File Offset: 0x003A89AC
			private static string ReadKey(BinaryReader reader)
			{
				List<byte> list = new List<byte>();
				long num = reader.BaseStream.Length - reader.BaseStream.Position;
				int num2 = 0;
				while ((long)num2 < num)
				{
					byte b = reader.ReadByte();
					if (b == 0)
					{
						break;
					}
					list.Add(b);
					num2++;
				}
				return SPRequestUsageProcessor.VUsageRecord.ByteArrayToStr(list.ToArray());
			}

			// Token: 0x060082BC RID: 33468 RVA: 0x003AA800 File Offset: 0x003A8A00
			private void WriteKey(BinaryWriter writer)
			{
				for (int i = 0; i < this.m_Key.Length; i++)
				{
					writer.Write(this.m_Key[i]);
				}
				writer.Write('\0');
			}

			// Token: 0x060082BD RID: 33469 RVA: 0x003AA83C File Offset: 0x003A8A3C
			private static SPRequestUsageProcessor.VHitVectorHeader ReadHeader(BinaryReader reader)
			{
				return new SPRequestUsageProcessor.VHitVectorHeader
				{
					cBytes = reader.ReadByte(),
					flags = reader.ReadByte(),
					lastAccessedDay = reader.ReadUInt16(),
					bitVector = reader.ReadUInt32(),
					cTotal = reader.ReadUInt32()
				};
			}

			// Token: 0x060082BE RID: 33470 RVA: 0x003AA894 File Offset: 0x003A8A94
			private void WriteHeader(BinaryWriter writer)
			{
				writer.Write(this.m_Header.cBytes);
				writer.Write(this.m_Header.flags);
				writer.Write(this.m_Header.lastAccessedDay);
				writer.Write(this.m_Header.bitVector);
				writer.Write(this.m_Header.cTotal);
			}

			// Token: 0x060082BF RID: 33471 RVA: 0x003AA8F8 File Offset: 0x003A8AF8
			private void LoadValues(BinaryReader reader)
			{
				this.m_Values = new uint[32];
				if (this.m_Header.bitVector == 0U)
				{
					return;
				}
				uint num = this.m_Header.bitVector;
				int num2 = 0;
				while (num2 < 32 && num > 0U)
				{
					if (((ulong)num & (ulong)(1L << ((31 - num2) & 31))) > 0UL)
					{
						num -= 1U << 31 - num2;
						this.m_Values[num2] = reader.ReadUInt32();
					}
					num2++;
				}
			}

			// Token: 0x060082C0 RID: 33472 RVA: 0x003AA968 File Offset: 0x003A8B68
			private void WriteValues(BinaryWriter writer)
			{
				if (this.m_Header.bitVector == 0U)
				{
					return;
				}
				for (int i = 0; i < 32; i++)
				{
					if (((ulong)this.m_Header.bitVector & (ulong)(1L << ((31 - i) & 31))) > 0UL)
					{
						writer.Write(this.m_Values[i]);
					}
				}
			}

			// Token: 0x060082C1 RID: 33473 RVA: 0x003AA9BC File Offset: 0x003A8BBC
			private static string ByteArrayToStr(byte[] dBytes)
			{
				UTF8Encoding utf8Encoding = new UTF8Encoding();
				return utf8Encoding.GetString(dBytes);
			}

			// Token: 0x04004987 RID: 18823
			private string m_Key;

			// Token: 0x04004988 RID: 18824
			private SPRequestUsageProcessor.VHitVectorHeader m_Header;

			// Token: 0x04004989 RID: 18825
			private uint[] m_Values;
		}

		// Token: 0x02000BDF RID: 3039
		internal struct VUsageBlobHeader
		{
			// Token: 0x170026B4 RID: 9908
			// (get) Token: 0x060082C2 RID: 33474 RVA: 0x003AA9D8 File Offset: 0x003A8BD8
			public static int Size
			{
				get
				{
					return Marshal.SizeOf(typeof(SPRequestUsageProcessor.VUsageBlobHeader));
				}
			}

			// Token: 0x060082C3 RID: 33475 RVA: 0x003AA9EC File Offset: 0x003A8BEC
			public static SPRequestUsageProcessor.VUsageBlobHeader NewHeader()
			{
				return new SPRequestUsageProcessor.VUsageBlobHeader
				{
					listOffset = new uint[7],
					cListItems = new uint[7],
					dateStamps = new ushort[16]
				};
			}

			// Token: 0x0400498A RID: 18826
			public uint cBytes;

			// Token: 0x0400498B RID: 18827
			public uint version;

			// Token: 0x0400498C RID: 18828
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
			public uint[] listOffset;

			// Token: 0x0400498D RID: 18829
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
			public uint[] cListItems;

			// Token: 0x0400498E RID: 18830
			public ushort lastAccessedDay;

			// Token: 0x0400498F RID: 18831
			public byte rolloverDayOfMonth;

			// Token: 0x04004990 RID: 18832
			public byte formatVersion;

			// Token: 0x04004991 RID: 18833
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
			public ushort[] dateStamps;
		}

		// Token: 0x02000BE0 RID: 3040
		internal struct VHitVectorHeader
		{
			// Token: 0x170026B5 RID: 9909
			// (get) Token: 0x060082C4 RID: 33476 RVA: 0x003AAA2A File Offset: 0x003A8C2A
			public static int Size
			{
				get
				{
					return Marshal.SizeOf(typeof(SPRequestUsageProcessor.VHitVectorHeader));
				}
			}

			// Token: 0x060082C5 RID: 33477 RVA: 0x003AAA3C File Offset: 0x003A8C3C
			public static SPRequestUsageProcessor.VHitVectorHeader NewHeader()
			{
				return new SPRequestUsageProcessor.VHitVectorHeader
				{
					flags = 2,
					lastAccessedDay = SPRequestUsageProcessor.SPUsageContext.s_Yesterday,
					bitVector = 2147483648U
				};
			}

			// Token: 0x060082C6 RID: 33478 RVA: 0x003AAA74 File Offset: 0x003A8C74
			public byte GetVectorCount()
			{
				uint num = this.bitVector;
				byte b = 0;
				int num2 = 0;
				while (num2 < 32 && num > 0U)
				{
					if (((ulong)num & (ulong)(1L << (num2 & 31))) > 0UL)
					{
						num -= 1U << num2;
						b += 1;
					}
					num2++;
				}
				return b;
			}

			// Token: 0x060082C7 RID: 33479 RVA: 0x003AAAB8 File Offset: 0x003A8CB8
			public byte GetVectorSize()
			{
				return this.GetVectorCount() * 4;
			}

			// Token: 0x060082C8 RID: 33480 RVA: 0x003AAAC3 File Offset: 0x003A8CC3
			public byte GetTotalSize()
			{
				return (byte)(SPRequestUsageProcessor.VHitVectorHeader.Size + (int)this.GetVectorSize());
			}

			// Token: 0x04004992 RID: 18834
			public byte cBytes;

			// Token: 0x04004993 RID: 18835
			public byte flags;

			// Token: 0x04004994 RID: 18836
			public ushort lastAccessedDay;

			// Token: 0x04004995 RID: 18837
			public uint bitVector;

			// Token: 0x04004996 RID: 18838
			public uint cTotal;
		}
	}
}
