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

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPRequestUsageProcessor
{
	internal static class SPUsageContext
	{
		public const int V_STSUP_MONTHS = 32;

		public const int V_STSUP_MONTH_BITS = 32;

		public const int V_STSUP_DAYS = 31;

		public const int V_STSUP_DAY_BITS = 32;

		public const int V_STSUP_VALUES = 32;

		public const int V_STSUP_MAX_WFE = 16;

		public const int V_STSUP_NUMDICTS = 7;

		public const int V_STSUP_NUMPERIODS = 2;

		public static readonly DateTime s_ReferenceDate = new DateTime(1899, 1, 1);

		public static ushort s_Yesterday;

		public static ushort s_DailyExpirationDay;

		public static ushort s_MonthlyExpirationDay;

		public static DateTime s_UtcDate;

		public static DateTime s_UtcBeginDate;

		public static DateTime s_UtcEndDate;

		public static ushort GetDayCount(DateTime date)
		{
			return (ushort)date.Subtract(s_ReferenceDate).Days;
		}

		public static void Initialize()
		{
			Initialize(DateTime.Now);
		}

		public static void Initialize(DateTime date)
		{
			s_UtcDate = ((date.Kind == DateTimeKind.Utc) ? date : date.ToUniversalTime());
			s_UtcEndDate = ((date.Kind == DateTimeKind.Utc) ? date.Date : date.Date.ToUniversalTime());
			s_UtcBeginDate = s_UtcEndDate.Subtract(TimeSpan.FromDays(1.0));
			s_Yesterday = (ushort)(GetDayCount(date) - 1);
			s_DailyExpirationDay = (ushort)(s_Yesterday - 31);
			s_MonthlyExpirationDay = (ushort)(s_Yesterday - GetDayCount(date.AddMonths(-32)));
		}
	}

	internal struct SiteWebRecord
	{
		public Guid SiteId;

		public Guid WebId;

		public string WebDirName;

		public string WebLeafName;

		public string ServerUrl;

		public bool IsEmpty
		{
			get
			{
				if (!(SiteId == Guid.Empty))
				{
					return WebId == Guid.Empty;
				}
				return true;
			}
		}

		public string ServerFullPath
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (string.IsNullOrEmpty(ServerUrl))
				{
					return string.Empty;
				}
				stringBuilder.Append(ServerUrl);
				stringBuilder.Append(RelativePath);
				return stringBuilder.ToString();
			}
		}

		public string RelativePath
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (string.IsNullOrEmpty(WebDirName) || WebDirName[0] != '/')
				{
					stringBuilder.Append('/');
				}
				stringBuilder.Append(WebDirName);
				if (string.IsNullOrEmpty(WebLeafName))
				{
					return stringBuilder.ToString();
				}
				if (stringBuilder[stringBuilder.Length - 1] != '/')
				{
					stringBuilder.Append('/');
				}
				if (WebLeafName[0] == '/')
				{
					stringBuilder.Append(WebLeafName.Substring(1));
				}
				else
				{
					stringBuilder.Append(WebLeafName);
				}
				return stringBuilder.ToString();
			}
		}

		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "Site.Id={0},Web.Id={1},Web.RelPath='{2}'", new object[3] { SiteId, WebId, RelativePath });
		}
	}

	internal sealed class SPWebUsageBlobManager
	{
		private Dictionary<int, Dictionary<string, int>> m_UsageData;

		private uint m_ProcessedCount;

		private long m_BytesConsumed;

		private SPWebUsageBlob m_OldBlob;

		private SPWebUsageBlob m_NewBlob;

		internal uint ProcessedCount => m_ProcessedCount;

		internal long BytesConsumed => m_BytesConsumed;

		internal SPWebUsageBlob OldBlob
		{
			get
			{
				return m_OldBlob;
			}
			set
			{
				m_OldBlob = value;
			}
		}

		internal SPWebUsageBlob NewBlob => m_NewBlob;

		internal SPWebUsageBlobManager()
		{
		}

		internal void ProcessRow(SqlDataReader reader, bool fLog)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			StoreKey(1, reader.GetString(0));
			StoreKey(0, reader.GetString(1));
			if (fLog)
			{
				StoreKey(4, reader.GetString(2));
			}
			StoreKey(3, reader.GetString(3));
			m_BytesConsumed += reader.GetInt32(4);
			m_ProcessedCount++;
		}

		internal void Reset()
		{
			m_ProcessedCount = 0u;
			m_BytesConsumed = 0L;
			for (int i = 0; i < 7; i++)
			{
				GetStorage(i).Clear();
			}
		}

		internal SPWebUsageBlob GenerateNewBlob()
		{
			SPWebUsageBlob sPWebUsageBlob = new SPWebUsageBlob();
			sPWebUsageBlob.Header = VUsageBlobHeader.NewHeader();
			bool flag = false;
			if (m_OldBlob != null)
			{
				m_OldBlob.Initialize();
				flag = m_OldBlob.RecordCount > 0;
			}
			for (int i = 0; i < 7; i++)
			{
				if (flag)
				{
					foreach (VUsageRecord record in m_OldBlob.GetRecords(i))
					{
						uint hitCount = GetHitCount(i, record.Key, remove: true);
						sPWebUsageBlob.AddRecord(i, hitCount, record);
					}
				}
				foreach (KeyValuePair<string, int> item in GetStorage(i))
				{
					sPWebUsageBlob.AddRecord(i, (uint)item.Value, item.Key);
				}
				ClearStorage(i);
			}
			VUsageBlobHeader header = sPWebUsageBlob.Header;
			sPWebUsageBlob.BytesConsumed = m_BytesConsumed;
			sPWebUsageBlob.BlobType = SPUsagePeriodType.day;
			if (flag)
			{
				sPWebUsageBlob.Version = m_OldBlob.Version;
				header.rolloverDayOfMonth = m_OldBlob.Header.rolloverDayOfMonth;
				header.version = m_OldBlob.Header.version;
			}
			else
			{
				sPWebUsageBlob.Version = 0;
				header.rolloverDayOfMonth = (byte)(DateTime.Now.Ticks % 27);
			}
			header.lastAccessedDay = SPUsageContext.s_Yesterday;
			sPWebUsageBlob.Header = header;
			m_NewBlob = sPWebUsageBlob;
			return sPWebUsageBlob;
		}

		private void StoreKey(int storageId, string key)
		{
			if (!string.IsNullOrEmpty(key))
			{
				Dictionary<string, int> storage = GetStorage(storageId);
				if (storage.ContainsKey(key))
				{
					storage[key]++;
				}
				else
				{
					storage[key] = 1;
				}
			}
		}

		private uint GetHitCount(int storageId, string key, bool remove)
		{
			if (string.IsNullOrEmpty(key))
			{
				return 0u;
			}
			int value = 0;
			Dictionary<string, int> storage = GetStorage(storageId);
			if (storage.TryGetValue(key, out value) && remove)
			{
				storage.Remove(key);
			}
			return (uint)value;
		}

		private Dictionary<string, int> GetStorage(int storageId)
		{
			if (storageId < 0 || storageId > 7)
			{
				throw new ArgumentOutOfRangeException("storageId");
			}
			if (m_UsageData == null)
			{
				m_UsageData = new Dictionary<int, Dictionary<string, int>>(7);
			}
			if (!m_UsageData.ContainsKey(storageId))
			{
				m_UsageData[storageId] = new Dictionary<string, int>();
			}
			return m_UsageData[storageId];
		}

		private void ClearStorage(int storageId)
		{
			if (storageId >= 0 && storageId <= 7 && m_UsageData != null)
			{
				Dictionary<string, int> value = null;
				if (m_UsageData.TryGetValue(storageId, out value))
				{
					value.Clear();
					m_UsageData.Remove(storageId);
				}
			}
		}
	}

	internal class SPWebUsageBlob
	{
		private SqlBytes m_Blob;

		private int m_Version;

		private long m_BytesConsumed;

		private SPUsagePeriodType m_BlobType;

		private VUsageBlobHeader m_Header;

		private bool m_Initialized;

		private Dictionary<int, List<VUsageRecord>> m_Records;

		private int m_RecordCount;

		internal VUsageBlobHeader Header
		{
			get
			{
				return m_Header;
			}
			set
			{
				m_Header = value;
			}
		}

		internal SPUsagePeriodType BlobType
		{
			get
			{
				return m_BlobType;
			}
			set
			{
				m_BlobType = value;
			}
		}

		internal byte[] BlobBuffer => m_Blob.Buffer;

		internal int Version
		{
			get
			{
				return m_Version;
			}
			set
			{
				m_Version = value;
			}
		}

		internal long BytesConsumed
		{
			get
			{
				return m_BytesConsumed;
			}
			set
			{
				m_BytesConsumed = value;
			}
		}

		internal int RecordCount => m_RecordCount;

		internal SPWebUsageBlob()
		{
		}

		internal void LoadFromReader(SqlDataReader reader)
		{
			if (reader == null || !reader.HasRows)
			{
				return;
			}
			if (reader.IsDBNull(0) || reader.IsDBNull(1))
			{
				m_Blob = null;
				m_Version = 0;
				return;
			}
			m_Blob = reader.GetSqlBytes(0);
			m_Version = reader.GetInt32(1);
			if (m_Blob.Length < VUsageBlobHeader.Size)
			{
				m_Blob = null;
				m_Version = 0;
			}
		}

		internal void Initialize()
		{
			if (m_Initialized)
			{
				return;
			}
			if (m_Blob == null || m_Blob.IsNull || m_Blob.Length < VUsageBlobHeader.Size)
			{
				m_RecordCount = 0;
				m_Initialized = true;
				m_Blob = null;
				return;
			}
			m_RecordCount = 0;
			try
			{
				using BinaryReader reader = new BinaryReader(m_Blob.Stream, new UTF8Encoding());
				m_Header = ReadHeader(reader);
				m_Records = new Dictionary<int, List<VUsageRecord>>();
				for (int i = 0; i < 7; i++)
				{
					VUsageRecord vUsageRecord = new VUsageRecord();
					vUsageRecord.LoadFromReader(reader);
					m_Records.Add(i, ReadRecords(reader, m_Header.cListItems[i]));
					m_RecordCount++;
				}
			}
			catch (EndOfStreamException)
			{
				m_RecordCount = 0;
			}
			m_Initialized = true;
			m_Blob = null;
		}

		internal List<VUsageRecord> GetRecords(int storageId)
		{
			if (storageId < 0 || storageId > 7)
			{
				throw new ArgumentOutOfRangeException("storageId");
			}
			if (m_Records == null)
			{
				m_Records = new Dictionary<int, List<VUsageRecord>>(7);
			}
			if (!m_Records.ContainsKey(storageId))
			{
				m_Records[storageId] = new List<VUsageRecord>();
			}
			return m_Records[storageId];
		}

		internal bool AddRecord(int storageId, uint hits, VUsageRecord oldRecord)
		{
			if (oldRecord == null || string.IsNullOrEmpty(oldRecord.Key))
			{
				return false;
			}
			if (hits == 0)
			{
				if (m_BlobType == SPUsagePeriodType.day)
				{
					if (SPUsageContext.s_DailyExpirationDay > oldRecord.Header.lastAccessedDay)
					{
						return false;
					}
				}
				else if (SPUsageContext.s_MonthlyExpirationDay > oldRecord.Header.lastAccessedDay)
				{
					return false;
				}
			}
			VUsageRecord vUsageRecord = VUsageRecord.Copy(oldRecord);
			vUsageRecord.AlignToYesterday();
			VHitVectorHeader header = vUsageRecord.Header;
			header.lastAccessedDay = SPUsageContext.s_Yesterday;
			header.bitVector |= 2147483648u;
			header.cTotal += hits;
			header.cBytes = header.GetTotalSize();
			vUsageRecord.Header = header;
			vUsageRecord.Values[0] = hits;
			List<VUsageRecord> records = GetRecords(storageId);
			if (records != null)
			{
				records.Add(vUsageRecord);
				return true;
			}
			return false;
		}

		internal bool AddRecord(int storageId, uint hits, string key)
		{
			if (string.IsNullOrEmpty(key) || hits == 0)
			{
				return false;
			}
			VUsageRecord vUsageRecord = new VUsageRecord();
			VHitVectorHeader header = VHitVectorHeader.NewHeader();
			header.cTotal = hits;
			header.cBytes = header.GetTotalSize();
			vUsageRecord.Key = key;
			vUsageRecord.Header = header;
			vUsageRecord.Values[0] = hits;
			List<VUsageRecord> records = GetRecords(storageId);
			if (records != null)
			{
				records.Add(vUsageRecord);
				return true;
			}
			return false;
		}

		internal void CopyToWriter(BinaryWriter writer)
		{
			for (int i = 0; i < VUsageBlobHeader.Size; i++)
			{
				writer.Write('\0');
			}
			for (int j = 0; j < 7; j++)
			{
				m_Header.listOffset[j] = (uint)writer.BaseStream.Position;
				VHitVectorHeader header = VHitVectorHeader.NewHeader();
				header.bitVector = uint.MaxValue;
				header.cBytes = header.GetTotalSize();
				VUsageRecord vUsageRecord = new VUsageRecord();
				vUsageRecord.Key = string.Empty;
				vUsageRecord.Header = header;
				vUsageRecord.CopyToWriter(writer);
				List<VUsageRecord> records = GetRecords(j);
				if (records == null || records.Count <= 0)
				{
					m_Header.cListItems[j] = 0u;
					continue;
				}
				m_Header.cListItems[j] = (uint)GetRecords(j).Count;
				foreach (VUsageRecord record in GetRecords(j))
				{
					record.CopyToWriter(writer);
				}
			}
			writer.BaseStream.Position = 0L;
			WriteHeader(writer);
		}

		private static VUsageBlobHeader ReadHeader(BinaryReader reader)
		{
			VUsageBlobHeader result = new VUsageBlobHeader
			{
				cBytes = reader.ReadUInt32(),
				version = reader.ReadUInt32(),
				listOffset = new uint[7]
			};
			for (int i = 0; i < 7; i++)
			{
				result.listOffset[i] = reader.ReadUInt32();
			}
			result.cListItems = new uint[7];
			for (int j = 0; j < 7; j++)
			{
				result.cListItems[j] = reader.ReadUInt32();
			}
			result.lastAccessedDay = reader.ReadUInt16();
			result.rolloverDayOfMonth = reader.ReadByte();
			result.formatVersion = reader.ReadByte();
			result.dateStamps = new ushort[16];
			for (int k = 0; k < 16; k++)
			{
				result.dateStamps[k] = reader.ReadUInt16();
			}
			return result;
		}

		private void WriteHeader(BinaryWriter writer)
		{
			writer.Write(m_Header.cBytes);
			writer.Write(m_Header.version);
			for (int i = 0; i < 7; i++)
			{
				writer.Write(m_Header.listOffset[i]);
			}
			for (int j = 0; j < 7; j++)
			{
				writer.Write(m_Header.cListItems[j]);
			}
			writer.Write(m_Header.lastAccessedDay);
			writer.Write(m_Header.rolloverDayOfMonth);
			writer.Write(m_Header.formatVersion);
			for (int k = 0; k < 16; k++)
			{
				writer.Write(m_Header.dateStamps[k]);
			}
		}

		private static List<VUsageRecord> ReadRecords(BinaryReader reader, uint count)
		{
			List<VUsageRecord> list = new List<VUsageRecord>();
			for (uint num = 0u; num < count; num++)
			{
				VUsageRecord vUsageRecord = new VUsageRecord();
				vUsageRecord.LoadFromReader(reader);
				list.Add(vUsageRecord);
			}
			return list;
		}
	}

	internal class VUsageRecord
	{
		private string m_Key;

		private VHitVectorHeader m_Header;

		private uint[] m_Values;

		internal string Key
		{
			get
			{
				return m_Key;
			}
			set
			{
				m_Key = value;
			}
		}

		internal VHitVectorHeader Header
		{
			get
			{
				return m_Header;
			}
			set
			{
				m_Header = value;
			}
		}

		internal uint[] Values
		{
			get
			{
				return m_Values;
			}
			set
			{
				m_Values = value;
			}
		}

		internal VUsageRecord()
		{
			m_Values = new uint[32];
		}

		private VUsageRecord(string key, VHitVectorHeader header, uint[] values)
		{
			m_Key = key;
			m_Header = header;
			m_Values = values;
		}

		internal void LoadFromReader(BinaryReader reader)
		{
			m_Key = ReadKey(reader);
			m_Header = ReadHeader(reader);
			LoadValues(reader);
		}

		internal void CopyToWriter(BinaryWriter writer)
		{
			WriteKey(writer);
			WriteHeader(writer);
			WriteValues(writer);
		}

		internal static VUsageRecord Copy(VUsageRecord source)
		{
			return new VUsageRecord(source.Key, source.Header, source.Values);
		}

		internal void AlignToYesterday()
		{
			int num = SPUsageContext.s_Yesterday - m_Header.lastAccessedDay;
			if (num == 0 || num <= 0)
			{
				return;
			}
			m_Header.bitVector >>= num;
			uint num2 = 0u;
			for (int num3 = 31; num3 >= 0; num3--)
			{
				if (num3 - num >= 0)
				{
					m_Values[num3] = m_Values[num3 - num];
					num2 += m_Values[num3];
				}
				else
				{
					m_Values[num3] = 0u;
				}
			}
			m_Header.cTotal = num2;
		}

		private static string ReadKey(BinaryReader reader)
		{
			List<byte> list = new List<byte>();
			long num = reader.BaseStream.Length - reader.BaseStream.Position;
			for (int i = 0; i < num; i++)
			{
				byte b = reader.ReadByte();
				if (b == 0)
				{
					break;
				}
				list.Add(b);
			}
			return ByteArrayToStr(list.ToArray());
		}

		private void WriteKey(BinaryWriter writer)
		{
			for (int i = 0; i < m_Key.Length; i++)
			{
				writer.Write(m_Key[i]);
			}
			writer.Write('\0');
		}

		private static VHitVectorHeader ReadHeader(BinaryReader reader)
		{
			return new VHitVectorHeader
			{
				cBytes = reader.ReadByte(),
				flags = reader.ReadByte(),
				lastAccessedDay = reader.ReadUInt16(),
				bitVector = reader.ReadUInt32(),
				cTotal = reader.ReadUInt32()
			};
		}

		private void WriteHeader(BinaryWriter writer)
		{
			writer.Write(m_Header.cBytes);
			writer.Write(m_Header.flags);
			writer.Write(m_Header.lastAccessedDay);
			writer.Write(m_Header.bitVector);
			writer.Write(m_Header.cTotal);
		}

		private void LoadValues(BinaryReader reader)
		{
			m_Values = new uint[32];
			if (m_Header.bitVector == 0)
			{
				return;
			}
			uint num = m_Header.bitVector;
			for (int i = 0; i < 32; i++)
			{
				if (num == 0)
				{
					break;
				}
				if ((num & (1 << 31 - i)) > 0)
				{
					num -= (uint)(1 << 31 - i);
					m_Values[i] = reader.ReadUInt32();
				}
			}
		}

		private void WriteValues(BinaryWriter writer)
		{
			if (m_Header.bitVector == 0)
			{
				return;
			}
			for (int i = 0; i < 32; i++)
			{
				if ((m_Header.bitVector & (1 << 31 - i)) > 0)
				{
					writer.Write(m_Values[i]);
				}
			}
		}

		private static string ByteArrayToStr(byte[] dBytes)
		{
			UTF8Encoding uTF8Encoding = new UTF8Encoding();
			return uTF8Encoding.GetString(dBytes);
		}
	}

	internal struct VUsageBlobHeader
	{
		public uint cBytes;

		public uint version;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
		public uint[] listOffset;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
		public uint[] cListItems;

		public ushort lastAccessedDay;

		public byte rolloverDayOfMonth;

		public byte formatVersion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public ushort[] dateStamps;

		public static int Size => Marshal.SizeOf(typeof(VUsageBlobHeader));

		public static VUsageBlobHeader NewHeader()
		{
			return new VUsageBlobHeader
			{
				listOffset = new uint[7],
				cListItems = new uint[7],
				dateStamps = new ushort[16]
			};
		}
	}

	internal struct VHitVectorHeader
	{
		public byte cBytes;

		public byte flags;

		public ushort lastAccessedDay;

		public uint bitVector;

		public uint cTotal;

		public static int Size => Marshal.SizeOf(typeof(VHitVectorHeader));

		public static VHitVectorHeader NewHeader()
		{
			return new VHitVectorHeader
			{
				flags = 2,
				lastAccessedDay = SPUsageContext.s_Yesterday,
				bitVector = 2147483648u
			};
		}

		public byte GetVectorCount()
		{
			uint num = bitVector;
			byte b = 0;
			for (int i = 0; i < 32; i++)
			{
				if (num == 0)
				{
					break;
				}
				if ((num & (1 << i)) > 0)
				{
					num -= (uint)(1 << i);
					b++;
				}
			}
			return b;
		}

		public byte GetVectorSize()
		{
			return (byte)(GetVectorCount() * 4);
		}

		public byte GetTotalSize()
		{
			return (byte)(Size + GetVectorSize());
		}
	}

	private SPRequestUsageDefinition m_RequestProvider;

	private SqlSession m_SqlSession;

	private static bool s_resetProperty;

	internal SqlSession SqlSession
	{
		get
		{
			SqlSession sqlSession = m_SqlSession;
			if (sqlSession == null)
			{
				try
				{
					SPUsageApplicationProxy sPUsageApplicationProxy = SPUsageApplicationProxy.Default;
					if (sPUsageApplicationProxy != null && sPUsageApplicationProxy.UsageDataProcessor != null)
					{
						sqlSession = (m_SqlSession = sPUsageApplicationProxy.UsageApplication.UsageDatabase.SqlSession);
					}
				}
				catch
				{
				}
			}
			return sqlSession;
		}
	}

	internal SPRequestUsageProcessor(SPRequestUsageDefinition requestProvider)
	{
		if (requestProvider == null)
		{
			throw new ArgumentNullException("requestProvider");
		}
		m_RequestProvider = requestProvider;
	}

	internal void ProcessData(DateTime today)
	{
		SPUsageContext.Initialize(today);
		s_resetProperty = true;
		List<SiteWebRecord> websWithUsageData = GetWebsWithUsageData();
		if (websWithUsageData == null || websWithUsageData.Count == 0)
		{
			ULS.SendTraceTag(963082609u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "No new usage data to process for any site between {0} and {1}.", SPUsageContext.s_UtcBeginDate, SPUsageContext.s_UtcEndDate);
			return;
		}
		foreach (SiteWebRecord item in websWithUsageData)
		{
			try
			{
				ProcessWebData(item);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(963082610u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Exception found while processing web usage data ({0}). Error: {1}", item, ex);
			}
		}
	}

	private void ProcessWebData(SiteWebRecord webRecord)
	{
		if (webRecord.IsEmpty)
		{
			return;
		}
		ULS.SendTraceTag(963082611u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Begin usage processing ({0}).", webRecord);
		SPWebUsageBlobManager sPWebUsageBlobManager = null;
		try
		{
			sPWebUsageBlobManager = new SPWebUsageBlobManager();
			FillBlobManager(webRecord, sPWebUsageBlobManager);
			sPWebUsageBlobManager.OldBlob = GetWebUsageBlob(webRecord, SPUsagePeriodType.day);
			sPWebUsageBlobManager.GenerateNewBlob();
			SaveWebUsageBlob(webRecord, sPWebUsageBlobManager.NewBlob);
			UpdateMetaInfo(webRecord, sPWebUsageBlobManager);
		}
		finally
		{
			if (sPWebUsageBlobManager != null)
			{
				sPWebUsageBlobManager.Reset();
				sPWebUsageBlobManager = null;
			}
		}
		ULS.SendTraceTag(963082612u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Ended usage processing ({0}).", webRecord);
	}

	private List<SiteWebRecord> GetWebsWithUsageData()
	{
		List<SiteWebRecord> list = new List<SiteWebRecord>();
		string cmdText = "CREATE TABLE #Partitions (PartitionId tinyint)  INSERT INTO #Partitions (PartitionId)  SELECT PartitionId from dbo.fn_PartitionIdRangeMonthly(@BeginDate, @EndDate)  SELECT DISTINCT SiteId, WebId, SiteUrl, WebUrl, ServerUrl   FROM   " + SqlSession.QuoteIdentifier(m_RequestProvider.TableName) + " as t INNER JOIN #Partitions as p ON t.PartitionID = p.PartitionID  where [LogTime] BETWEEN @BeginDate AND @EndDate DROP TABLE #Partitions;";
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.DateTime)).Value = SPUsageContext.s_UtcBeginDate;
			sqlCommand.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.DateTime)).Value = SPUsageContext.s_UtcEndDate;
			using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader != null && sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					if (!sqlDataReader.IsDBNull(0) && !sqlDataReader.IsDBNull(1))
					{
						SiteWebRecord item = new SiteWebRecord
						{
							SiteId = sqlDataReader.GetGuid(0),
							WebId = sqlDataReader.GetGuid(1)
						};
						if (!item.IsEmpty)
						{
							item.WebDirName = (sqlDataReader.IsDBNull(2) ? string.Empty : sqlDataReader.GetString(2));
							item.WebLeafName = (sqlDataReader.IsDBNull(3) ? string.Empty : sqlDataReader.GetString(3));
							item.ServerUrl = (sqlDataReader.IsDBNull(4) ? string.Empty : sqlDataReader.GetString(4));
							list.Add(item);
						}
					}
				}
			}
		}
		return list;
	}

	private void FillBlobManager(SiteWebRecord record, SPWebUsageBlobManager blobManager)
	{
		if (record.IsEmpty || blobManager == null)
		{
			return;
		}
		string cmdText = "CREATE TABLE #Partitions (PartitionId tinyint)  INSERT INTO #Partitions (PartitionId)  SELECT PartitionId from dbo.fn_PartitionIdRangeMonthly(@BeginDate, @EndDate)  SELECT UserLogin, DocumentPath, ReferrerUrl, Browser, BytesConsumed, HttpStatus, UserAgent, UserLogin  FROM " + SqlSession.QuoteIdentifier(m_RequestProvider.TableName) + " as t WITH (READPAST) INNER JOIN #Partitions as p ON t.PartitionID = p.PartitionID  WHERE WebId = @WebId AND ([LogTime] BETWEEN @BeginDate AND @EndDate) DROP TABLE #Partitions;";
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.Parameters.Add(new SqlParameter("@WebId", SqlDbType.UniqueIdentifier)).Value = record.WebId;
		sqlCommand.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.DateTime)).Value = SPUsageContext.s_UtcBeginDate;
		sqlCommand.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.DateTime)).Value = SPUsageContext.s_UtcEndDate;
		ULS.SendTraceTag(963082613u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Reading usage data from logging db (webRecord={0}).", record);
		using (SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand))
		{
			if (sqlDataReader != null && sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					bool flag = true;
					try
					{
						string url = ((sqlDataReader["DocumentPath"] == null) ? string.Empty : sqlDataReader["DocumentPath"].ToString());
						int statusCode = Convert.ToInt16(sqlDataReader["HttpStatus"], CultureInfo.InvariantCulture);
						string userAgent = ((sqlDataReader["UserAgent"] == null) ? string.Empty : sqlDataReader["UserAgent"].ToString());
						string user = ((sqlDataReader["UserLogin"] == null) ? string.Empty : sqlDataReader["UserLogin"].ToString());
						if (m_RequestProvider.FilterRequest(statusCode, url, userAgent, user))
						{
							flag = false;
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1651139125u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Getting url or statuscode failed for row. {0}", ex.Message);
					}
					if (flag)
					{
						blobManager.ProcessRow(sqlDataReader, flag);
					}
				}
			}
		}
		ULS.SendTraceTag(963082614u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Read usage data from logging db (webRecord={0}).", record);
	}

	private static SPWebUsageBlob GetWebUsageBlob(SiteWebRecord record, SPUsagePeriodType blobType)
	{
		if (record.IsEmpty)
		{
			return null;
		}
		SPWebUsageBlob sPWebUsageBlob = null;
		using SPSite sPSite = new SPSite(record.SiteId);
		if (sPSite == null)
		{
			return null;
		}
		string text = ((record.RelativePath[0] == '/') ? record.RelativePath.Substring(1) : record.RelativePath);
		int num = text.LastIndexOf('/');
		string webDirName;
		string webLeafName;
		if (num < 0)
		{
			webDirName = string.Empty;
			webLeafName = text;
		}
		else
		{
			webDirName = text.Substring(0, num);
			webLeafName = text.Substring(num + 1);
		}
		ULS.SendTraceTag(963082615u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Reading usage binary blob (webRecord={0}).", record);
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetWebUsageData(record.SiteId, webDirName, webLeafName, (byte)Convert.ToInt32(blobType, CultureInfo.InvariantCulture));
		using (SqlDataReader sqlDataReader = sPSite.ContentDatabase.SqlSession.ExecuteReader(sPSqlCommand))
		{
			if (sqlDataReader != null && sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				sPWebUsageBlob = new SPWebUsageBlob();
				sPWebUsageBlob.LoadFromReader(sqlDataReader);
			}
		}
		ULS.SendTraceTag(963082616u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Read usage binary blob (webRecord={0}).", record);
		return sPWebUsageBlob;
	}

	private static void SaveWebUsageBlob(SiteWebRecord record, SPWebUsageBlob blob)
	{
		if (record.IsEmpty || blob == null)
		{
			return;
		}
		using SPSite sPSite = new SPSite(record.SiteId);
		if (sPSite == null)
		{
			return;
		}
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		blob.CopyToWriter(binaryWriter);
		binaryWriter.Flush();
		memoryStream.Position = 0L;
		SqlBytes sqlBytes = new SqlBytes(memoryStream);
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SetWebUsageData(record.SiteId, (record.RelativePath[0] == '/') ? record.RelativePath.Substring(1) : record.RelativePath, Convert.ToInt32(blob.BlobType, CultureInfo.InvariantCulture), sqlBytes.Buffer, blob.BytesConsumed, blob.Version, (short)SPUsageContext.s_Yesterday);
		sPSite.ContentDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	private static void UpdateMetaInfo(SiteWebRecord record, SPWebUsageBlobManager blobmgr)
	{
		try
		{
			using SPSite sPSite = new SPSite(record.SiteId);
			if (sPSite == null)
			{
				return;
			}
			SPWeb web = sPSite.RootWeb;
			if (web != null)
			{
				long currValue = Convert.ToInt64(blobmgr.ProcessedCount);
				long bytesConsumed = blobmgr.BytesConsumed;
				if (s_resetProperty)
				{
					UpdateProperty(ref web, "vti_siteusagetotalvisits", currValue, append: false);
					UpdateProperty(ref web, "vti_siteusagetotalbandwidth", bytesConsumed, append: false);
					s_resetProperty = false;
				}
				else
				{
					UpdateProperty(ref web, "vti_siteusagetotalvisits", currValue, append: true);
					UpdateProperty(ref web, "vti_siteusagetotalbandwidth", bytesConsumed, append: true);
				}
				web.Properties.Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1667772532u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Updating Usage properties failed with exception: {0}(webRecord={1}).", record, ex.Message);
		}
	}

	private static void UpdateProperty(ref SPWeb web, string propertyName, long currValue, bool append)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		long num = 0L;
		if (web.Properties.ContainsKey(propertyName))
		{
			string value = web.Properties[propertyName];
			if (!string.IsNullOrEmpty(value) && append)
			{
				num = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				currValue += num;
			}
			web.Properties.Remove(propertyName);
		}
		web.Properties.Add(propertyName, currValue.ToString(CultureInfo.InvariantCulture));
	}
}
