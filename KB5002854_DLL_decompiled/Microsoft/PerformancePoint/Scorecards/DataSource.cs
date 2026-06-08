using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class DataSource : FirstClassElement, ICloneable, IDiffable, IEquatable<DataSource>, ICustomizableFCO
{
	public enum MemberRelationship
	{
		Parent,
		FirstSibling,
		PrevMember,
		NextMember,
		LastSibling,
		FirstChild,
		LastChild,
		CurrentMember
	}

	private static List<string> nativeDataSources;

	private string sourceName = "";

	private string serverName = "";

	private string databaseName = "";

	private string cubeName = "";

	private string cubeDisplayName = string.Empty;

	private string formattingDimensionName = string.Empty;

	private string formattingDimensionDisplayName = string.Empty;

	private DimensionTypeEnum formattingDimensionType = DimensionTypeEnum.Other;

	private string connectionString = "";

	private string roles = "";

	private int minutesToCache = 10;

	private bool useConnectionString;

	private ConnectionContext connectionContext = ConnectionContext.ConnectAsSharedUser;

	private bool passUserNameAsAdomdCustomData;

	private bool readOnly;

	private int serverMajorVersion;

	private string customData;

	private string customTimeIntelligenceSettings;

	private DataTableMapping dataTableMapping = new DataTableMapping();

	private string _targetApplicationId = string.Empty;

	private static Regex pattern;

	[XmlAttribute]
	public virtual string SourceName
	{
		get
		{
			return sourceName;
		}
		set
		{
			sourceName = value;
		}
	}

	[XmlAttribute]
	public string ServerName
	{
		get
		{
			return serverName;
		}
		set
		{
			serverName = value;
		}
	}

	[XmlAttribute]
	public string DatabaseName
	{
		get
		{
			return databaseName;
		}
		set
		{
			databaseName = value;
		}
	}

	[XmlAttribute]
	public string CubeName
	{
		get
		{
			return cubeName;
		}
		set
		{
			cubeName = value;
		}
	}

	[XmlAttribute]
	public string CubeDisplayName
	{
		get
		{
			if (!string.IsNullOrEmpty(cubeDisplayName))
			{
				return cubeDisplayName;
			}
			return cubeName;
		}
		set
		{
			cubeDisplayName = value;
		}
	}

	[XmlAttribute]
	public string FormattingDimensionName
	{
		get
		{
			return formattingDimensionName;
		}
		set
		{
			formattingDimensionName = value;
		}
	}

	[XmlAttribute]
	public string FormattingDimensionDisplayName
	{
		get
		{
			if (!string.IsNullOrEmpty(formattingDimensionDisplayName))
			{
				return formattingDimensionDisplayName;
			}
			return formattingDimensionName;
		}
		set
		{
			formattingDimensionDisplayName = value;
		}
	}

	[XmlAttribute]
	public DimensionTypeEnum FormattingDimensionType
	{
		get
		{
			return formattingDimensionType;
		}
		set
		{
			formattingDimensionType = value;
		}
	}

	[XmlAttribute]
	public string ConnectionString
	{
		get
		{
			return connectionString;
		}
		set
		{
			connectionString = value;
		}
	}

	[XmlAttribute]
	public string Roles
	{
		get
		{
			return roles;
		}
		set
		{
			roles = value;
		}
	}

	[XmlAttribute]
	public bool UseConnectionString
	{
		get
		{
			return useConnectionString;
		}
		set
		{
			useConnectionString = value;
		}
	}

	[XmlAttribute]
	public ConnectionContext ConnectionContext
	{
		get
		{
			return connectionContext;
		}
		set
		{
			connectionContext = value;
		}
	}

	[XmlAttribute]
	public bool PassUserNameAsAdomdCustomData
	{
		get
		{
			return passUserNameAsAdomdCustomData;
		}
		set
		{
			passUserNameAsAdomdCustomData = value;
		}
	}

	[XmlAttribute]
	public bool ReadOnly
	{
		get
		{
			return readOnly;
		}
		set
		{
			readOnly = value;
		}
	}

	[XmlAttribute]
	public int MinutesToCache
	{
		get
		{
			return minutesToCache;
		}
		set
		{
			minutesToCache = value;
		}
	}

	[XmlIgnore]
	public DateTime CacheExpiration
	{
		get
		{
			if (MinutesToCache <= 0)
			{
				return DateTime.MinValue;
			}
			return DateTime.UtcNow + TimeSpan.FromMinutes(MinutesToCache);
		}
	}

	[XmlAttribute]
	public virtual int ServerMajorVersion
	{
		get
		{
			return serverMajorVersion;
		}
		set
		{
			serverMajorVersion = value;
		}
	}

	[XmlElement]
	public virtual string CustomData
	{
		get
		{
			return customData;
		}
		set
		{
			customData = value;
		}
	}

	[XmlAttribute]
	public virtual string SubTypeId
	{
		get
		{
			return SourceName;
		}
		set
		{
			SourceName = value;
		}
	}

	[XmlElement]
	public virtual string CustomTimeIntelligenceSettings
	{
		get
		{
			return customTimeIntelligenceSettings;
		}
		set
		{
			customTimeIntelligenceSettings = value;
		}
	}

	[XmlElement]
	public virtual DataTableMapping DataTableMapping
	{
		get
		{
			return dataTableMapping;
		}
		set
		{
			dataTableMapping = value;
		}
	}

	[XmlAttribute]
	public virtual string TargetApplicationId
	{
		get
		{
			return _targetApplicationId;
		}
		set
		{
			_targetApplicationId = value;
		}
	}

	public bool IsGemini
	{
		get
		{
			if (SourceName == "ADOMD.NET" && UseConnectionString && !string.IsNullOrEmpty(ConnectionString))
			{
				Match match = pattern.Match(ConnectionString);
				return match.Success;
			}
			return false;
		}
	}

	static DataSource()
	{
		nativeDataSources = new List<string>();
		pattern = new Regex("(^|;)\\s*data(\\s)?source\\s*=[^=;]*\\.xls.\\s*($|;)", RegexOptions.IgnoreCase);
		nativeDataSources.Add("ADOMD.NET");
		nativeDataSources.Add("ExcelServicesWorkbook");
		nativeDataSources.Add("ExcelWorkbook");
		nativeDataSources.Add("ODBC");
		nativeDataSources.Add("SpListDataSource");
		nativeDataSources.Add("SqlTabularDataSource");
	}

	public DataSource()
	{
		sourceName = "";
		base.ContentType = FCOContentType.PpsDataSource;
	}

	public DataSource(string sourceName)
	{
		this.sourceName = sourceName;
		base.ContentType = FCOContentType.PpsDataSource;
	}

	public static DataSource CreateNew()
	{
		return new DataSource();
	}

	public override List<RepositoryLocation> GetChildFCOLocations()
	{
		return new List<RepositoryLocation>();
	}

	public override object Clone()
	{
		DataSource dataSource = new DataSource();
		dataSource.CopyFrom(this);
		return dataSource;
	}

	public override void CopyFrom(Element element)
	{
		base.CopyFrom(element);
		if (element is DataSource dataSource)
		{
			SourceName = dataSource.SourceName;
			ServerName = dataSource.ServerName;
			DatabaseName = dataSource.DatabaseName;
			CubeName = dataSource.CubeName;
			FormattingDimensionName = dataSource.FormattingDimensionName;
			FormattingDimensionDisplayName = dataSource.FormattingDimensionDisplayName;
			FormattingDimensionType = dataSource.FormattingDimensionType;
			ConnectionString = dataSource.ConnectionString;
			Roles = dataSource.Roles;
			UseConnectionString = dataSource.UseConnectionString;
			ReadOnly = dataSource.ReadOnly;
			ServerMajorVersion = dataSource.ServerMajorVersion;
			minutesToCache = dataSource.minutesToCache;
			cubeDisplayName = dataSource.cubeDisplayName;
			customData = dataSource.CustomData;
			customTimeIntelligenceSettings = dataSource.CustomTimeIntelligenceSettings;
			dataTableMapping = new DataTableMapping(dataSource.dataTableMapping);
			ConnectionContext = dataSource.ConnectionContext;
			PassUserNameAsAdomdCustomData = dataSource.PassUserNameAsAdomdCustomData;
			TargetApplicationId = dataSource.TargetApplicationId;
		}
	}

	public override DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is DataSource dataSource))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = base.Diff(oldValue);
		Helper.CheckDiff(diffCollection, Helper.GetString("DataSource_SourceName_Name", Helper.GetCurrentUICulture()), SourceName, dataSource.SourceName);
		Helper.CheckDiff(diffCollection, Helper.GetString("DataSource_ServerName", Helper.GetCurrentUICulture()), ServerName, dataSource.ServerName);
		Helper.CheckDiff(diffCollection, Helper.GetString("DataSource_DatabaseName", Helper.GetCurrentUICulture()), DatabaseName, dataSource.DatabaseName);
		Helper.CheckDiff(diffCollection, Helper.GetString("DataSource_CubeName", Helper.GetCurrentUICulture()), CubeName, dataSource.CubeName);
		if (useConnectionString)
		{
			Helper.CheckDiff(diffCollection, Helper.GetString("DataSource_ConnectionString", Helper.GetCurrentUICulture()), ConnectionString, dataSource.ConnectionString);
		}
		Helper.CheckDiff(diffCollection, Helper.GetString("DataSource_UseConnectionString_Name", Helper.GetCurrentUICulture()), UseConnectionString, dataSource.UseConnectionString);
		Helper.CheckDiff(diffCollection, Helper.GetString("DataSource_ReadOnly", Helper.GetCurrentUICulture()), ReadOnly, dataSource.ReadOnly);
		Helper.CheckDiff(diffCollection, Helper.GetString("DataSource_Roles", Helper.GetCurrentUICulture()), Roles, dataSource.Roles);
		Helper.CheckDiff(diffCollection, Helper.GetString("DataSource_MinutesToCache", Helper.GetCurrentUICulture()), MinutesToCache, dataSource.MinutesToCache);
		Helper.CheckDiff(diffCollection, Helper.GetString("DataSource_CubeDisplayName", Helper.GetCurrentUICulture()), CubeDisplayName, dataSource.CubeDisplayName);
		Helper.CheckDiff(diffCollection, Helper.GetString("DataSource_FormattingDimensionName", Helper.GetCurrentUICulture()), FormattingDimensionName, dataSource.FormattingDimensionName);
		Helper.CheckDiff(diffCollection, Helper.GetString("DataSource_FormattingDimensionDisplayName", Helper.GetCurrentUICulture()), FormattingDimensionDisplayName, dataSource.FormattingDimensionDisplayName);
		Helper.CheckDiff(diffCollection, Helper.GetString("DataSource_FormattingDimensionType", Helper.GetCurrentUICulture()), FormattingDimensionType, dataSource.FormattingDimensionType);
		Helper.CheckDiff(diffCollection, Helper.GetString("DataSource_DataTableMapping", Helper.GetCurrentUICulture()), DataTableMapping, dataSource.DataTableMapping);
		Helper.CheckDiff(diffCollection, Helper.GetString("DataSource_CustomData", Helper.GetCurrentUICulture()), CustomData, dataSource.CustomData);
		Helper.CheckDiff(diffCollection, Helper.GetString("DataSource_CustomTimeIntelligenceSettings", Helper.GetCurrentUICulture()), CustomTimeIntelligenceSettings, dataSource.CustomTimeIntelligenceSettings);
		Helper.CheckDiff(diffCollection, Helper.GetString("DataSource_TargetApplicationId", Helper.GetCurrentUICulture()), TargetApplicationId, dataSource.TargetApplicationId);
		return diffCollection;
	}

	public override void Validate()
	{
		base.Validate();
		Helper.ValidateIntField(minutesToCache, 0, int.MinValue, int.MaxValue, "MinutesToCache", GetType().ToString(), Location, Helper.GetString("ErrorCode_InvalidDataSource", Helper.GetCurrentUICulture()), ErrorCode.InvalidDataSource);
		Helper.ValidateStringFieldLength(cubeName, "CubeName", GetType().ToString(), Location, Helper.GetString("ErrorCode_InvalidAdomdDataSource", Helper.GetCurrentUICulture()), ErrorCode.InvalidTextLength, Constants.TextLength);
		Helper.ValidateStringFieldLength(serverName, "ServerName", GetType().ToString(), Location, Helper.GetString("ErrorCode_InvalidAdomdDataSource", Helper.GetCurrentUICulture()), ErrorCode.InvalidTextLength, Constants.TextLength);
		Helper.ValidateStringFieldLength(databaseName, "DatabaseName", GetType().ToString(), Location, Helper.GetString("ErrorCode_InvalidAdomdDataSource", Helper.GetCurrentUICulture()), ErrorCode.InvalidTextLength, Constants.TextLength);
		Helper.ValidateStringFieldLength(connectionString, "ConnectionString", GetType().ToString(), Location, Helper.GetString("ErrorCode_InvalidAdomdDataSource", Helper.GetCurrentUICulture()), ErrorCode.InvalidTextLength, Constants.LongTextLength * 2);
		Helper.ValidateStringFieldLength(roles, "Roles", GetType().ToString(), Location, Helper.GetString("ErrorCode_InvalidDataSource", Helper.GetCurrentUICulture()), ErrorCode.InvalidTextLength, Constants.TextLength);
		Helper.ValidateStringFieldLength(sourceName, "SourceName", GetType().ToString(), Location, Helper.GetString("ErrorCode_InvalidDataSource", Helper.GetCurrentUICulture()), ErrorCode.InvalidTextLength, Constants.TextLength);
		Helper.ValidateStringFieldComplete(sourceName, "SourceName", GetType().ToString(), Location, Helper.GetString("ErrorCode_InvalidDataSource", Helper.GetCurrentUICulture()), ErrorCode.InvalidDataSource);
		Helper.ValidateStringFieldLength(TargetApplicationId, "TargetApplicationId", GetType().ToString(), Location, Helper.GetString("ErrorCode_InvalidDataSource", Helper.GetCurrentUICulture()), ErrorCode.InvalidTextLength, Constants.TextLength);
	}

	public QueryResult RunQuery(KpiMeasureCollection kpiMeasures, MemberCollection pageFilters, string tiCurrentDateTime, string tiFormula, TupleCollection memberSlices, IGlobalCache localCache)
	{
		IDataSourceProvider dataSource = DataSourceRegistry.GetDataSource(this);
		if (dataSource == null)
		{
			string message = string.Format(CultureInfo.CurrentCulture, Helper.GetString("ErrorCode_DataSource_NotRegistered", Helper.GetCurrentUICulture()), new object[1] { sourceName });
			throw new NotSupportedException(message);
		}
		return dataSource.RunQuery(kpiMeasures, pageFilters, tiCurrentDateTime, tiFormula, memberSlices, localCache);
	}

	public static bool IsNativeFCO(string subTypeId)
	{
		if (!string.IsNullOrEmpty(subTypeId))
		{
			return nativeDataSources.Contains(subTypeId);
		}
		return false;
	}

	public bool Equals(DataSource other)
	{
		if (other != null)
		{
			return Equals((FirstClassElement)other);
		}
		return false;
	}
}
