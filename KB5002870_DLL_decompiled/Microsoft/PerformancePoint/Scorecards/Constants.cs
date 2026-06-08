using System;
using System.Text.RegularExpressions;

namespace Microsoft.PerformancePoint.Scorecards;

public static class Constants
{
	public const string BuiltInIndicatorUrl = "/PPSBUILTININDICATOR";

	public const int TempFCOCacheTimeoutMinutes = 10;

	public const int OlapReportViewDataCacheTimeoutSeconds = 60;

	public const int AdomdDataSourceProviderLastDataUpdateCacheTimeoutSeconds = 5;

	public const int SpListDataSourceProviderLastDataUpdateCacheTimeoutSeconds = 5;

	public const int SpAclCacheCacheTimeoutSeconds = 5;

	public const int ListLastItemModifedDateCacheTimeoutSeconds = 10;

	public const int RealTimeCubeCacheTimeoutSeconds = 5;

	public const int AppProxyApplicationSettingValueCacheTimeoutSeconds = 1;

	public const int AnalyticChartTemplateReaderCacheTimeoutSeconds = 10;

	public const int IndicatorImagePageCacheTimeoutSeconds = 10;

	public const int ElementSupportsExportFormatCacheTimeoutMinutes = 60;

	public const int EmptyScorecardCacheTimeoutMinutes = 10;

	public const int EmptyFilterCacheTimeoutMinutes = 10;

	public const int LongQueryExecutionMilliseconds = 500;

	public const string FolderSeperator = "\\";

	public static readonly int ElementNameLength = 128;

	public static readonly int FileNameLength = 123;

	public static readonly int DisplayFolderNameLength = 255;

	public static readonly int TextLength = 1000;

	public static readonly int LongTextLength = 4000;

	public static readonly int UriLength = 2048;

	public static readonly string AboutBlankUri = "about:blank";

	public static readonly string ApplyFiltersButtonID = "5931C201-F686-47fd-990E-3E68E5A73DAE";

	public static readonly string ApplyFiltersButtonText = "ApplyFiltersButtonText";

	public static readonly string ApplyFiltersButtonDisplayCheckbox = "ApplyFiltersButtonDisplayCheckbox";

	public static readonly int ReallyLongTextLength = 32767;

	public static readonly int MinStandardIndicatorNumberOfBands = 2;

	public static readonly int MinCenteredIndicatorNumberOfBands = 4;

	public static readonly int MaxStandardIndicatorNumberOfBands = 10;

	public static readonly int MaxCenteredIndicatorNumberOfBands = 20;

	public static readonly Guid InternalProperty = new Guid("8DD07D4D87794510AFDB1F07664359BC");

	public static readonly Guid EffectiveDateProperty = new Guid("E98DD8F3125349629DF50892D7991BE2");

	public static readonly string TI_MONIKOR_GUID = "CBF7811F-BACA-46BF-BAFE-EDEE723D6EF8";

	public static readonly int MaxNoLeftSymbols = 8;

	public static readonly int MaxNoRightSymbols = 8;

	public static readonly int MaxNoShowZeroAs = 8;

	public static readonly int MaxLengthHoverText = 256;

	public static readonly int MaxAnalyticMdxParameters = 1000;

	public static readonly string PositiveInfinity = "++";

	public static readonly string NegativeInfinity = "--";

	public static readonly string TimeIntelligenceCalculatedMemberCaptionMoniker = "%%<<>>%%";

	public static readonly int V4Version = 4;

	public static readonly int V15Version = 15;

	public static readonly Guid FixedValuesDataSourceGuid = new Guid("9b48bb65-d72d-0961-a09b-b5da5502b399");

	public static readonly string FixedValuesDataSourceLocationKey = "/%%fixedvalues%%";

	public static readonly Guid PPSWebSiteFeatureGuid = new Guid("0B07A7F4-8BB8-4ec0-A31B-115732B9584D");

	public static readonly Guid PPSWebApplicationFeatureGuid = new Guid("A5AA0550-4058-483f-838F-FE5FA0CA38BB");

	public static readonly Guid PPSSiteCollectionFeatureGuid = new Guid("A1CB5B7F-E5E9-421B-915F-BF519B0760EF");

	public static readonly string NullExpression = "NULL";

	public static readonly string ScorecardIDField = "ScoreCardId";

	public static readonly string ConfiguredViewIDField = "ConfiguredViewId";

	public static readonly string ScorecardAlertIDField = "ScorecardAlertId";

	public static readonly string DeviceNameField = "DeviceName";

	public static readonly string SubscriberLocaleField = "SubscriberLocale";

	public static readonly string SubscriptionIDField = "SubscriptionId";

	public static readonly string NameField = "Name";

	public static readonly string DescriptionField = "Description";

	public static readonly string EmailAddressField = "EmailAddress";

	public static readonly string ConditionField = "Condition";

	public static readonly string SubjectField = "Subject";

	public static readonly string ThresholdField = "Threshold";

	public static readonly string DatasourceFileExt = ".ppsdc";

	public static readonly string SPItemIdFormat = "{0}_.000";

	public static readonly int PreferredWidth_MinValue = 0;

	public static readonly int PreferredWidth_MaxValue = 2000;

	public static readonly int PreferredHeight_MinValue = 0;

	public static readonly int PreferredHeight_MaxValue = 2000;

	public static readonly string DefaultKeyColumn = "Key";

	public static readonly string DefaultParentKeyColumn = "ParentKey";

	public static readonly string DefaultDisplayValueColumn = "DisplayValue";

	public static readonly string DefaultIsDefaultColumn = "IsDefault";

	public static readonly string MemberUniqueNameColumn = "MemberUniqueName";

	public static readonly string MemberLevelDepthColumn = "MemberLevelDepthName";

	public static readonly string MemberLevelUniqueNameColumn = "MemberLevelUniqueName";

	public static readonly string MemberDimensionUniqueNameColumn = "MemberDimensionUniqueName";

	public static readonly string MemberTypeNameColumn = "MemberTypeName";

	public static readonly string IsCalculatedMemberColumn = "IsCalculatedMemberColumn";

	public static readonly string CalculatedMemberExpressionColumn = "CalculatedMemberExpressionColumn";

	public static readonly string TimeIntelligenceFormulaColumn = "Formula";

	public static readonly string TimeIntelligenceCurrentTimeColumn = "CurrentDateTime";

	public static readonly string PostFormulaSourceColumnMoniker = "<<SourceValue>>";

	public static readonly string PostFormulaDisplayColumnMoniker = "<<DisplayValue>>";

	public static readonly string EndPoint_Page = "EndPoint_Page";

	public static readonly string EndPoint_Row = "EndPoint_Row";

	public static readonly string EndPoint_Column = "EndPoint_Column";

	public static readonly string BeginPoint_Kpi = "BeginPoint_Kpi";

	public static readonly string BeginPoint_ScorecardColumnMember = "BeginPoint_ScorecardColumnMember";

	public static readonly string BeginPoint_ScorecardRowMember = "BeginPoint_ScorecardRowMember";

	public static readonly string BeginPoint_ScorecardCell = "BeginPoint_ScorecardCell";

	public static readonly string EndPoint_URL = "EndPoint_URL";

	public static readonly string EndPoint_ScorecardCell = "EndPoint_ScorecardCell";

	public static readonly string EndPoint_Kpi = "EndPoint_Kpi";

	public static readonly string EndPoint_PASParameter = "EndPoint_PASParameter";

	public static readonly string EndPoint_TIFormula = "EndPoint_TIFormula";

	public static readonly string EndPoint_TICurrentDateTime = "EndPoint_CurrentDate-Time";

	public static readonly string EndPoint_Hierarchy = "EndPoint_Hierarchy_";

	public static readonly string EndPoint_ItemName = "ItemName";

	public static readonly string EndPoint_Filter_NonEmpty = "EndPoint_Filter_NonEmpty";

	public static readonly string MapFileName = "map.xml";

	public static readonly Regex MasterPageExpression = new Regex("(?<mp><%@\\s+Page.*MasterPageFile\\s*=\\s*\")(?<mpurl>[^\"]*)", RegexOptions.Multiline | RegexOptions.ExplicitCapture | RegexOptions.Singleline);

	public static readonly int MaxTimeIntelligenceFormula = 4096;

	public static readonly int MaxNumTabularMembers = 20000;

	public static readonly string SQLKPI_WEIGHT_ID = "SQL_2005_KPI_WEIGHT";

	public static readonly string ScorecardBeginPointColumnName_KpiId = "KpiId";

	public static readonly string ScorecardBeginPointColumnName_Cell = "CellDisplay";

	public static readonly string FilterWebPartParameterName = "FilterValues";

	public static readonly string OuterDelimiter = "{0874F91A-7AA4-44f4-98D5-D856A1163A6D}";

	public static readonly string InnerDelimiter = "{1657B459-2B94-40df-8898-3FF36D5CA474}";

	public static readonly int AliasLength = 32;

	public static readonly string DimensionColumn = "DimensionColumn";

	public static readonly string TimeFilterColumn = "TimeFilterColumn";

	public static readonly string DimensionCaptionWrapper = "DIMENSIONCAPTION";
}
