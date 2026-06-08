using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200068E RID: 1678
	[Guid("f30ffb65-5972-4e33-923f-5f0acf79b2c4")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPUsageProvider : SPUsageDefinition, ILoggingProvider
	{
		// Token: 0x06004222 RID: 16930 RVA: 0x0020E393 File Offset: 0x0020C593
		protected SPUsageProvider()
		{
		}

		// Token: 0x06004223 RID: 16931 RVA: 0x0020E39B File Offset: 0x0020C59B
		protected SPUsageProvider(SPFarm farm)
			: base(farm)
		{
			base.DaysToKeepDetailedData = 7U;
			base.DaysToKeepUsageFiles = 5U;
		}

		// Token: 0x06004224 RID: 16932 RVA: 0x0020E3B2 File Offset: 0x0020C5B2
		protected SPUsageProvider(SPFarm farm, string instance)
			: base(farm, instance)
		{
			base.DaysToKeepDetailedData = 7U;
			base.DaysToKeepUsageFiles = 5U;
		}

		// Token: 0x06004225 RID: 16933 RVA: 0x0020E3CC File Offset: 0x0020C5CC
		protected static T TryGetValueOrDefault<T>(string col, SPUsageProvider.TryParse<T> parser) where T : new()
		{
			T t = ((default(T) == null) ? new T() : default(T));
			parser(col, out t);
			return t;
		}

		// Token: 0x06004226 RID: 16934 RVA: 0x0020E408 File Offset: 0x0020C608
		protected DateTime TryGetDateTime(string col)
		{
			DateTime dateTime = default(DateTime);
			if (!DateTime.TryParseExact(col, "yyyy-MM-dd HH:mm:ss.fff", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None, out dateTime))
			{
				ULS.SendTraceTag(2650304U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "{0}.TryGetDateTime(string) failed to convert ({1}) to DateTime type.", new object[] { this.TypeName, col });
			}
			return dateTime;
		}

		// Token: 0x06004227 RID: 16935 RVA: 0x0020E460 File Offset: 0x0020C660
		protected static object DeserializeBase64String(string str)
		{
			if (string.IsNullOrEmpty(str))
			{
				return null;
			}
			byte[] array = Convert.FromBase64String(str);
			object obj;
			using (MemoryStream memoryStream = new MemoryStream(array))
			{
				obj = SPUsageProvider.formatter.Deserialize(memoryStream);
			}
			return obj;
		}

		// Token: 0x1700123B RID: 4667
		// (get) Token: 0x06004228 RID: 16936 RVA: 0x0020E4B0 File Offset: 0x0020C6B0
		// (set) Token: 0x06004229 RID: 16937 RVA: 0x0020E4B8 File Offset: 0x0020C6B8
		public override uint DaysToKeepDetailedData
		{
			get
			{
				return base.DaysToKeepDetailedData;
			}
			set
			{
				if (value < 0U || value > 31U)
				{
					throw new ArgumentOutOfRangeException("value", value, SPResource.GetString("ValueOutOfRange", new object[] { "DaysToKeepDetailedData", 0, 31 }));
				}
				if (base.DaysToKeepDetailedData != value)
				{
					this.m_UpdateRetentionPolicy = true;
					base.DaysToKeepDetailedData = value;
				}
			}
		}

		// Token: 0x0600422A RID: 16938 RVA: 0x0020E524 File Offset: 0x0020C724
		public override void ImportEntries(IEnumerator<SPUsageEntry> usageEntries)
		{
			if (usageEntries == null)
			{
				return;
			}
			SPUsageApplicationProxy @default = SPUsageApplicationProxy.Default;
			if (@default == null)
			{
				ULS.SendTraceTag(943023714U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Failed to find a valid usage application proxy in the current context.");
				throw new InvalidOperationException(SPResource.GetString("SPUsageApplicationProxyNotFoundExceptionMessage", new object[0]));
			}
			int num = @default.UsageApplication.UsageInsertionTimeOut;
			if (num > 0 && num < 2147483)
			{
				num -= num / 10;
			}
			else
			{
				num = 810;
			}
			using (new SPMonitoredScope("Entries Import Scope", (uint)(num * 1000), new ISPScopedPerformanceMonitor[0]))
			{
				@default.UsageDataProcessor.BulkWriteEntries(this, usageEntries);
			}
		}

		// Token: 0x0600422B RID: 16939 RVA: 0x0020E5D8 File Offset: 0x0020C7D8
		public override void Update()
		{
			if (this.m_UpdateRetentionPolicy && base.WasCreated)
			{
				this.UpdateProviderRetentionPolicy();
				this.m_UpdateRetentionPolicy = false;
			}
			base.Update();
		}

		// Token: 0x0600422C RID: 16940 RVA: 0x0020E600 File Offset: 0x0020C800
		internal void CreateIndex(string indexName, IList<SPColumnDefinition> columns)
		{
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandText = "dbo.prc_EnsureIndexHelper";
				sqlCommand.Parameters.Add(new SqlParameter("@TypeName", SqlDbType.NVarChar, 100)).Value = this.TableName;
				sqlCommand.Parameters.Add(new SqlParameter("@IndexName", SqlDbType.NVarChar)).Value = indexName;
				StringBuilder stringBuilder = new StringBuilder();
				foreach (SPColumnDefinition spcolumnDefinition in columns)
				{
					stringBuilder.Append(spcolumnDefinition.Name);
					if (spcolumnDefinition.IndexInASC)
					{
						stringBuilder.Append(" ASC,");
					}
					else
					{
						stringBuilder.Append(" DESC,");
					}
				}
				sqlCommand.Parameters.Add(new SqlParameter("@Columns", SqlDbType.NVarChar, 3000)).Value = stringBuilder.ToString();
				ULS.SendTraceTag(2373276U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Create Index for Usage Report with name ({0}) columns ({1}).", new object[]
				{
					indexName,
					stringBuilder.ToString()
				});
				try
				{
					SqlSession sqlSession = base.UsageApplication.UsageDatabase.SqlSession;
					sqlSession.ExecuteNonQuery(sqlCommand);
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(2373277U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Create Index failed with {0}.", new object[] { ex.Message });
				}
			}
		}

		// Token: 0x0600422D RID: 16941 RVA: 0x0020E7C0 File Offset: 0x0020C9C0
		private void UpdateProviderRetentionPolicy()
		{
			SPUsageApplicationProxy @default = SPUsageApplicationProxy.Default;
			if (@default == null)
			{
				ULS.SendTraceTag(1630876208U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Failed to find a valid usage application proxy in the current context.");
				throw new InvalidOperationException(SPResource.GetString("SPUsageApplicationProxyNotFoundExceptionMessage", new object[0]));
			}
			@default.UsageDataProcessor.UpdateRetentionPolicy(this);
		}

		// Token: 0x1700123C RID: 4668
		// (get) Token: 0x0600422E RID: 16942
		public abstract string TableName { get; }

		// Token: 0x1700123D RID: 4669
		// (get) Token: 0x0600422F RID: 16943 RVA: 0x0020E814 File Offset: 0x0020CA14
		// (set) Token: 0x06004230 RID: 16944 RVA: 0x0020E81D File Offset: 0x0020CA1D
		public byte RetentionPeriod
		{
			get
			{
				return (byte)this.DaysToKeepDetailedData;
			}
			set
			{
				this.DaysToKeepDetailedData = (uint)value;
			}
		}

		// Token: 0x1700123E RID: 4670
		// (get) Token: 0x06004231 RID: 16945 RVA: 0x0020E826 File Offset: 0x0020CA26
		public virtual bool ProvisionSchema
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700123F RID: 4671
		// (get) Token: 0x06004232 RID: 16946
		public abstract IList<SPColumnDefinition> Columns { get; }

		// Token: 0x06004233 RID: 16947 RVA: 0x0020E829 File Offset: 0x0020CA29
		public virtual void OnProvisioning()
		{
		}

		// Token: 0x06004234 RID: 16948 RVA: 0x0020E82B File Offset: 0x0020CA2B
		public virtual void OnUnprovisioning()
		{
		}

		// Token: 0x06004235 RID: 16949 RVA: 0x0020E82D File Offset: 0x0020CA2D
		public virtual int ExecuteNonQuery(SqlCommand command)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004236 RID: 16950 RVA: 0x0020E834 File Offset: 0x0020CA34
		public virtual SqlDataReader ExecuteReader(SqlCommand command)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004237 RID: 16951 RVA: 0x0020E83B File Offset: 0x0020CA3B
		public virtual void CreateTable(string tableName, IList<SPColumnDefinition> columnDefs)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004238 RID: 16952 RVA: 0x0020E842 File Offset: 0x0020CA42
		public virtual void WriteDataRowToServer(string tableName, IList<SPColumnDefinition> columns, DateTime logTime, string machineName, params object[] row)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004239 RID: 16953 RVA: 0x0020E84C File Offset: 0x0020CA4C
		public object[] ParseLogFileCommonEntry(string[] cols)
		{
			object[] array = new object[SPUsageEntry.CommonColumnCount];
			int num = 0;
			array[num] = SPUsageProvider.TryGetValueOrDefault<Guid>(cols[num++], new SPUsageProvider.TryParse<Guid>(Guid.TryParse));
			array[num] = string.Copy(cols[num++]);
			array[num] = SPUsageProvider.TryGetValueOrDefault<Guid>(cols[num++], new SPUsageProvider.TryParse<Guid>(Guid.TryParse));
			array[num] = this.TryGetDateTime(cols[num++]);
			array[num] = SPUsageProvider.TryGetValueOrDefault<Guid>(cols[num++], new SPUsageProvider.TryParse<Guid>(Guid.TryParse));
			return array;
		}

		// Token: 0x0600423A RID: 16954 RVA: 0x0020E8EC File Offset: 0x0020CAEC
		public virtual object[] ParseLogFileEntry(string line)
		{
			string[] array = null;
			try
			{
				if (this.Columns == null || this.Columns.Count == 0)
				{
					return null;
				}
				array = line.Split(new char[] { '\t' });
				if (array.Length != this.Columns.Count + SPUsageEntry.CommonColumnCount)
				{
					ULS.SendTraceTag(857998U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Bad log file entry: ", new object[] { line });
					return null;
				}
			}
			catch (NotImplementedException)
			{
				return null;
			}
			object[] array2 = new object[array.Length];
			object[] array3 = this.ParseLogFileCommonEntry(array);
			array3.CopyTo(array2, 0);
			int commonColumnCount = SPUsageEntry.CommonColumnCount;
			foreach (SPColumnDefinition spcolumnDefinition in this.Columns)
			{
				switch (spcolumnDefinition.Type)
				{
				case SqlDbType.BigInt:
					array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<long>(array[commonColumnCount++], new SPUsageProvider.TryParse<long>(long.TryParse));
					continue;
				case SqlDbType.Binary:
				case SqlDbType.Image:
				case SqlDbType.Timestamp:
				case SqlDbType.VarBinary:
					array2[commonColumnCount] = Convert.FromBase64String(array[commonColumnCount++]);
					continue;
				case SqlDbType.Bit:
					array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<bool>(array[commonColumnCount++], new SPUsageProvider.TryParse<bool>(bool.TryParse));
					continue;
				case SqlDbType.Char:
				case SqlDbType.NChar:
				case SqlDbType.NText:
				case SqlDbType.NVarChar:
				case SqlDbType.Text:
				case SqlDbType.VarChar:
				case SqlDbType.Xml:
					array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
					continue;
				case SqlDbType.DateTime:
				case SqlDbType.SmallDateTime:
				case SqlDbType.Date:
				case SqlDbType.DateTime2:
					array2[commonColumnCount] = this.TryGetDateTime(array[commonColumnCount++]);
					continue;
				case SqlDbType.Decimal:
				case SqlDbType.Money:
				case SqlDbType.SmallMoney:
					array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<decimal>(array[commonColumnCount++], new SPUsageProvider.TryParse<decimal>(decimal.TryParse));
					continue;
				case SqlDbType.Float:
					array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<double>(array[commonColumnCount++], new SPUsageProvider.TryParse<double>(double.TryParse));
					continue;
				case SqlDbType.Int:
					array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<int>(array[commonColumnCount++], new SPUsageProvider.TryParse<int>(int.TryParse));
					continue;
				case SqlDbType.Real:
					array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<float>(array[commonColumnCount++], new SPUsageProvider.TryParse<float>(float.TryParse));
					continue;
				case SqlDbType.UniqueIdentifier:
					array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], new SPUsageProvider.TryParse<Guid>(Guid.TryParse));
					continue;
				case SqlDbType.SmallInt:
					array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<short>(array[commonColumnCount++], new SPUsageProvider.TryParse<short>(short.TryParse));
					continue;
				case SqlDbType.TinyInt:
					array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<byte>(array[commonColumnCount++], new SPUsageProvider.TryParse<byte>(byte.TryParse));
					continue;
				case SqlDbType.Variant:
				case SqlDbType.Udt:
				case SqlDbType.Structured:
					array2[commonColumnCount] = SPUsageProvider.DeserializeBase64String(array[commonColumnCount++]);
					continue;
				case SqlDbType.Time:
					array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<TimeSpan>(array[commonColumnCount++], new SPUsageProvider.TryParse<TimeSpan>(TimeSpan.TryParse));
					continue;
				case SqlDbType.DateTimeOffset:
					array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<DateTimeOffset>(array[commonColumnCount++], new SPUsageProvider.TryParse<DateTimeOffset>(DateTimeOffset.TryParse));
					continue;
				}
				throw new NotImplementedException();
			}
			return array2;
		}

		// Token: 0x0600423B RID: 16955 RVA: 0x0020EC8C File Offset: 0x0020CE8C
		internal static void EnsureUsageProviders()
		{
			SPUsageService local = SPUsageService.Local;
			if (null != local)
			{
				foreach (SPServiceApplication spserviceApplication in local.Applications)
				{
					try
					{
						SPUsageApplication spusageApplication = spserviceApplication as SPUsageApplication;
						if (spusageApplication != null)
						{
							spusageApplication.ProvisionProviders(false);
						}
					}
					catch
					{
						ULS.SendTraceTag(17319560U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Skipping ensuring UsageApplication");
					}
				}
			}
		}

		// Token: 0x0600423C RID: 16956
		public abstract SPUsageEntry ParseLogFileEntry(object[] value);

		// Token: 0x04002A77 RID: 10871
		private bool m_UpdateRetentionPolicy;

		// Token: 0x04002A78 RID: 10872
		private static BinaryFormatter formatter = new BinaryFormatter();

		// Token: 0x0200068F RID: 1679
		// (Invoke) Token: 0x0600423F RID: 16959
		protected delegate bool TryParse<T>(string col, out T t);
	}
}
