using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint.Administration;

public static class Program
{
	private const string OutHeader = "using System;\r\nusing System.IO;\r\nusing System.Linq;\r\nusing System.Collections.Generic;\r\nusing System.Diagnostics.CodeAnalysis;\r\n \r\n#if PROJ_SHARED\r\nusing Microsoft.SharePoint.Administration;\r\nnamespace Microsoft.Office.Project.Server.Library.Slapi\r\n#else\r\nnamespace Microsoft.SharePoint.Administration\r\n#endif\r\n{\r\n    internal class GenerateSlapiLogForEvent\r\n    {\r\n        [SuppressMessage(\"Microsoft.Design\", \"CA1051:DoNotDeclareVisibleInstanceFields\")]\r\n        public string Name;\r\n        public void WriteLog(SPSimpleUsageEvent slapiEvent)\r\n        {\r\n            slapiEvent.WriteLog();\r\n        }\r\n    }\r\n\r\n    public class SPSimpleUsageEvent\r\n    {\r\n        public virtual void WriteLog()\r\n        {\r\n        }\r\n\r\n        internal static readonly HashSet<string> OnPremEvents = new HashSet<string> {";

	private const string OutFooter = "\r\n}\r\n";

	private const string scopeMonitorQueryTemplate = "#CS\r\npublic class SlapiCommonColumnExtractor : Extractor \r\n\r\n{ \r\n    private bool isEdog; \r\n    public override Schema Produces(string[] requested_columns, string[] args) \r\n    { \r\n        return new Schema(\"MachineName:String,NetworkId:string,GridFarmId:string,UserLogin:string,SiteSubscriptionId:Guid,TimestampUtc:DateTime,CorrelationId:Guid\"); \r\n    } \r\n\r\n\r\n    public override IEnumerable<Row> Extract(StreamReader reader, Row output_row, string[] args) \r\n    { \r\n        this.isEdog = false;\r\n        if(args[0].Equals(\"-edog\"))\r\n        {\r\n            this.isEdog = true;\r\n        }\r\n        char delimiter = '\\t'; \r\n        char[] charsToTrim = {'-'};\r\n        string line; \r\n\r\n        while ((line = reader.ReadLine()) != null) \r\n        { \r\n            var tokens = line.Split(delimiter); \r\n            if(tokens.Length >= 5 && tokens[1]!=\"UserLogin\")\r\n            { \r\n                bool dateIsValid = false;\r\n                try\r\n                {\r\n                    DateTime.Parse(tokens[3]);\r\n                    dateIsValid = true;\r\n                }catch{}\r\n                if(dateIsValid)\r\n                {\r\n                    output_row[5].UnsafeSet(tokens[3]);\r\n                }\r\n                output_row[0].UnsafeSet( tokens[0].Substring(0, 13));\r\n                output_row[1].UnsafeSet( tokens[0].Substring(3, 2));\r\n                if(this.isEdog == true)\r\n                {\r\n                    output_row[2].UnsafeSet(tokens[0].Substring(6, 3).Trim(charsToTrim));\r\n                }else{\r\n                    output_row[2].UnsafeSet( tokens[0].Substring(5, 4).Trim(charsToTrim));\r\n                }\r\n                output_row[3].UnsafeSet(tokens[1]);\r\n                output_row[4].UnsafeSet(tokens[2]);\r\n                output_row[5].UnsafeSet(tokens[3]);\r\n                output_row[6].UnsafeSet(tokens[4]);\r\n                yield return output_row; \r\n            }\r\n        } \r\n    } \r\n} \r\n#ENDCS\r\n\r\n#DECLARE startdate DateTime = DateTime.Now.ToUniversalTime().AddDays(-1);\r\n#DECLARE enddate DateTime = DateTime.Now.ToUniversalTime().AddDays(-1);\r\n#DECLARE start_date string = @startdate.ToString(\"yyyy-MM-dd\");\r\n#DECLARE end_date string = @enddate.ToString(\"yyyy-MM-dd\");\r\n#DECLARE DateInPathFormat string = @startdate.ToString(\"yyyy/MM/\");\r\n#DECLARE DateInLogFormat string = @startdate.ToString(\"yyyy_MM_dd\");\r\n\r\n#DECLARE SlapiMetricsRawOutput string = \"/users/DDX/SS/SlapiMetricsRaw/\" + @DateInPathFormat + \"SlapiMetricsRaw_\" + @DateInLogFormat + \".ss\";\r\n#DECLARE SlapiMetricsSummaryOutput string = \"/users/DDX/SS/SlapiMetricsSummary/\" + @DateInPathFormat  + \"SlapiMetricsSummary_\" + @DateInLogFormat + \".ss\";\r\n[InputPaths]\r\n\r\n[ExtractStatments]\r\n\r\n[SelectStaments]\r\n\r\n[SelectListStaments]\r\n\r\n[UnionStatement]\r\nWHERE Date.Date >= @startdate.Date AND  Date.Date <= @enddate.Date;\r\n\r\nOUTPUT TO SSTREAM @SlapiMetricsRawOutput;\r\n\r\n[SummaryStatement]\r\nOUTPUT TO SSTREAM @SlapiMetricsSummaryOutput;\r\n";

	private const string inputTemplate = "\r\n#DECLARE [EventName]_Input string = @\"/shares/spo.prod/local/RAW/Usage/[EventName]/?date=\" + @start_date + \"...\" + @end_date + \"&sparsestreamset=true\";\r\n#DECLARE [EventName]_Edog_Input string = @\"/shares/SharePointOnline.Dogfood.test/EDog/RAW/Usage/[EventName]/?date=\" + @start_date + \"...\" + @end_date + \"&sparsestreamset=true\";\r\n#DECLARE [EventName]_Msit_Input string = @\"/shares/spo.msit/local/RAW/Usage/[EventName]/?date=\" + @start_date + \"...\" + @end_date + \"&sparsestreamset=true\";\r\n";

	private const string extractTemplate = "\r\n#IF(EXISTS(@\"/shares/spo.prod/local/RAW/Usage/[EventName]/\" + @DateInPathFormat + \"[EventName]_\" + @DateInLogFormat + \".log_bucket0\") OR EXISTS(@\"/shares/spo.prod/local/RAW/Usage/[EventName]/\" + @DateInPathFormat + \"[EventName]_\" + @DateInLogFormat + \".log_bucket1\") OR EXISTS(@\"/shares/spo.prod/local/RAW/Usage/[EventName]/\" + @DateInPathFormat + \"[EventName]_\" + @DateInLogFormat + \".log_bucket2\"))\r\n[EventName]_Data = EXTRACT * FROM @[EventName]_Input USING SlapiCommonColumnExtractor(\"-silent\");\r\n#ELSE\r\n[EventName]_Data = SELECT DateTime.Now AS TimestampUtc, \"0\" AS NetworkId,  \"0\" AS GridFarmId;\r\n#ENDIF\r\n#IF(EXISTS(@\"/shares/spo.msit/local/RAW/Usage/[EventName]/\" + @DateInPathFormat + \"[EventName]_\" + @DateInLogFormat + \".log_bucket0\") OR EXISTS(@\"/shares/spo.msit/local/RAW/Usage/[EventName]/\" + @DateInPathFormat + \"[EventName]_\" + @DateInLogFormat + \".log_bucket1\") OR EXISTS(@\"/shares/spo.msit/local/RAW/Usage/[EventName]/\" + @DateInPathFormat + \"[EventName]_\" + @DateInLogFormat + \".log_bucket2\"))\r\n[EventName]_Msit_Data = EXTRACT * FROM @[EventName]_Msit_Input USING SlapiCommonColumnExtractor(\"-silent\");\r\n#ELSE\r\n[EventName]_Msit_Data= SELECT DateTime.Now AS TimestampUtc, \"0\" AS NetworkId,  \"0\" AS GridFarmId;\r\n#ENDIF\r\n#IF(EXISTS(@\"/shares/SharePointOnline.Dogfood.test/EDog/RAW/Usage/[EventName]/\" + @DateInPathFormat + \"[EventName]_\" + @DateInLogFormat + \".log_bucket0\") OR EXISTS(@\"/shares/SharePointOnline.Dogfood.test/EDog/RAW/Usage/[EventName]/\" + @DateInPathFormat + \"[EventName]_\" + @DateInLogFormat + \".log_bucket1\"))\r\n[EventName]_Edog_Data = EXTRACT * FROM @[EventName]_Edog_Input USING SlapiCommonColumnExtractor(\"-edog\");\r\n#ELSE\r\n[EventName]_Edog_Data = SELECT DateTime.Now AS TimestampUtc, \"0\" AS NetworkId,  \"0\" AS GridFarmId;\r\n#ENDIF\r\n";

	private const string selectTemplate = "\r\n[EventName]_Counts = SELECT \"PROD\" AS Environment, TimestampUtc.Date AS [EventName]_Date,COUNT(DISTINCT NetworkId) AS [EventName]_NetworkCount, COUNT(DISTINCT GridFarmId) AS [EventName]_FarmCount, COUNT(*) AS [EventName]_RowCount FROM [EventName]_Data \r\nWHERE NetworkId != \"0\"\r\nUNION\r\nSELECT \"MSIT\" AS Environment, TimestampUtc.Date AS [EventName]_Date,COUNT(DISTINCT NetworkId) AS [EventName]_NetworkCount, COUNT(DISTINCT GridFarmId) AS [EventName]_FarmCount, COUNT(*) AS [EventName]_RowCount FROM [EventName]_Msit_Data \r\nWHERE NetworkId != \"0\"\r\nUNION\r\nSELECT \"EDOG\" AS Environment, TimestampUtc.Date AS [EventName]_Date,COUNT(DISTINCT NetworkId) AS [EventName]_NetworkCount, COUNT(DISTINCT GridFarmId) AS [EventName]_FarmCount, COUNT(*) AS [EventName]_RowCount FROM [EventName]_Edog_Data \r\nWHERE NetworkId != \"0\";\r\n";

	private const string listSelectTemplate = "\r\n[EventName]_Lists = SELECT \"[EventName]\" AS EventName, TimestampUtc.Date AS Date, NetworkId, GridFarmId, COUNT(*) AS RowCount FROM [EventName]_Data WHERE NetworkId != \"0\"\r\nUNION\r\nSELECT \"[EventName]\" AS EventName, TimestampUtc.Date AS Date, NetworkId, GridFarmId, COUNT(*) AS RowCount FROM [EventName]_Msit_Data WHERE NetworkId != \"0\"\r\nUNION\r\nSELECT \"[EventName]\" AS EventName, TimestampUtc.Date AS Date, NetworkId, GridFarmId, COUNT(*) AS RowCount FROM [EventName]_Edog_Data WHERE NetworkId != \"0\";\r\n";

	private const string listTemplate = "\r\nslapiraw = SELECT Date, EventName, GridFarmId, NetworkId, RowCount FROM [FirstEventName]_Lists";

	private const string unionTemplate = "\r\nUNION SELECT Date, EventName, GridFarmId, NetworkId, RowCount FROM [EventName]_Lists";

	private const string summaryTemplate = "\r\nSELECT Date, CheckedInCount, EdogCount, MSITCount, ProdCount\r\nFROM (SELECT DISTINCT Date AS Date, [CheckedInEventCount] AS CheckedInCount FROM slapiraw) AS CIT\r\nLEFT OUTER JOIN\r\n(SELECT Date, COUNT(DISTINCT EventName) AS ProdCount\r\n                FROM slapiraw WHERE int.Parse(GridFarmId) > 1000 AND int.Parse(GridFarmId) < 9000) AS PMT ON (CIT.Date == PMT.Date)\r\nLEFT OUTER JOIN\r\n(SELECT Date, COUNT(DISTINCT EventName) AS MSITCount\r\n                FROM slapiraw WHERE int.Parse(GridFarmId) > 9000) AS PBT ON (CIT.Date == PBT.Date)\r\nLEFT OUTER JOIN\r\n(SELECT Date, COUNT(DISTINCT EventName) AS EdogCount\r\n                FROM slapiraw WHERE int.Parse(GridFarmId) < 1000) AS EDT ON (CIT.Date == EDT.Date)\r\n;\r\n";

	private const string IPV4ScrubKindName = "IPv4Address";

	private const string IPV6ScrubKindName = "IPv6Address";

	private const string IPAddressSLAPIScrubKindName = "IPAddress";

	private const string destinationPathBase = "/local/RAW/Usage/{0}";

	private const string InternalUseComment = "\r\n/// <summary>\r\n/// For internal use only.\r\n/// </summary>\r\n";

	private static void Main(string[] args)
	{
		try
		{
			if (args.Length < 8)
			{
				throw new ArgumentException("Simple Usage Event Error: Missing argument for code generation");
			}
			string filePathName = args[0];
			string xsdPathName = args[1];
			string outFileNameForCSharp = args[2];
			string fileName = args[3];
			string sourcePath = args[4];
			string transformationPath = args[5];
			string outFileNameForScriptSharp = args[6];
			string outFileNameForSCOPE = args[7];
			Dictionary<string, List<SimpleUsagePropertySetting>> propertiesSetting = new Dictionary<string, List<SimpleUsagePropertySetting>>();
			Dictionary<string, SimpleUsageEventData> dictionary = new Dictionary<string, SimpleUsageEventData>();
			Dictionary<string, Dictionary<string, SimpleUsagePropertySetting>> eventSchema = SPSimpleUsageValidate.ValidateSimpleUsageEventSchema(filePathName, xsdPathName, propertiesSetting, dictionary);
			GenerateUploaderFile(eventSchema, propertiesSetting, fileName, sourcePath, transformationPath, dictionary);
			GenerateEventClass(eventSchema, dictionary, outFileNameForCSharp);
			if (dictionary.Count > 0)
			{
				GenerateClientEventClass(dictionary, eventSchema, outFileNameForScriptSharp);
			}
			GenerateMonitorSCOPEScript(eventSchema, outFileNameForSCOPE);
		}
		catch (Exception ex)
		{
			Console.WriteLine("SPBuildSlapiEvents : error 1: Schema Validation Failure {0} failed:", ex.Message);
		}
	}

	private static void GenerateUploaderFile(Dictionary<string, Dictionary<string, SimpleUsagePropertySetting>> eventSchema, Dictionary<string, List<SimpleUsagePropertySetting>> propertiesSetting, string fileName, string sourcePath, string transformationPath, Dictionary<string, SimpleUsageEventData> eventData)
	{
		using (TextWriter textWriter = new StreamWriter(new FileStream(fileName, FileMode.Create, FileAccess.Write)))
		{
			foreach (string key in eventSchema.Keys)
			{
				string text = string.Empty;
				string text2 = string.Empty;
				bool isHourlyReportEnabled = false;
				if (eventData.ContainsKey(key))
				{
					SimpleUsageEventData simpleUsageEventData = eventData[key];
					if (simpleUsageEventData.NoExportToCosmos)
					{
						continue;
					}
					if (!string.IsNullOrEmpty(simpleUsageEventData.UploaderTier))
					{
						text = string.Format(CultureInfo.InvariantCulture, " Tier = \"{0}\"", new object[1] { simpleUsageEventData.UploaderTier });
					}
					if (!string.IsNullOrEmpty(simpleUsageEventData.DataTransformer))
					{
						text2 = string.Format(CultureInfo.InvariantCulture, " DataTransformer = \"{0}\"", new object[1] { simpleUsageEventData.DataTransformer });
					}
					if (eventData[key].HourlyReport)
					{
						isHourlyReportEnabled = true;
					}
				}
				textWriter.Write("<UploaderLog Name = \"" + key + "\"" + text + text2);
				WriteScrubberSettings(propertiesSetting, textWriter, key, sourcePath, transformationPath, isHourlyReportEnabled);
				textWriter.WriteLine("</UploaderLog>");
				textWriter.WriteLine("");
			}
		}
		using StreamReader streamReader = new StreamReader(fileName);
		StringBuilder stringBuilder = new StringBuilder("<root>");
		stringBuilder.Append(streamReader.ReadToEnd());
		stringBuilder.Append("</root>");
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(stringBuilder.ToString());
	}

	private static void WriteScrubberSettings(IReadOnlyDictionary<string, List<SimpleUsagePropertySetting>> propertiesSetting, TextWriter textWriter, string eventName, string sourcePath, string transformationPath, bool isHourlyReportEnabled)
	{
		List<SimpleUsagePropertySetting> value = null;
		bool flag = propertiesSetting.TryGetValue(eventName, out value);
		string text = (isHourlyReportEnabled ? "FileNameHour" : "FileNameDate");
		string text2 = string.Format(isHourlyReportEnabled ? "/local/RAW/Usage/{0}Hourly" : "/local/RAW/Usage/{0}", eventName);
		textWriter.Write(" Enabled = \"true\" Transformer = \"DefaultLogTransformer\" DynamicPath = \"false\" SourcePath = \"{0}{1}\"", sourcePath, eventName);
		textWriter.WriteLine(" DestinationPath = \"{3}\" FileExtension = \".usage\" RetentionDays = \"1\" TransformationPath = \"{1}{0}\" Partitioner = \"{2}\" CosmosTransformer = \"ApLogLine\" Format = \"TabSeparated\">", eventName, transformationPath, text, text2);
		if (flag && value.Count > 0 && string.Compare(value[0].Kind, "JsonPiiString", StringComparison.OrdinalIgnoreCase) == 0)
		{
			WriteSurgicalScrubberSettings(eventName, value, textWriter);
		}
		else
		{
			WriteLegacyScrubberSettings(value, textWriter);
		}
	}

	private static void WriteLegacyScrubberSettings(IList<SimpleUsagePropertySetting> settings, TextWriter textWriter)
	{
		textWriter.WriteLine("<PIISettings>");
		textWriter.WriteLine("<PIISetting ColumnIndex = \"1\" Kind = \"ULSMessage\" SearchStrategy = \"Scanning\" ReplacementStrategy = \"HashAndEncrypt\" HandlerConfigPath = \"C:\\Datacenter\\Datamining\\Cosmos\\ULSMessageHandlerConfig.xml\" />");
		if (settings != null && settings.Count > 0)
		{
			foreach (SimpleUsagePropertySetting setting in settings)
			{
				if (string.Compare(setting.Kind, "IPAddress", CultureInfo.InvariantCulture, CompareOptions.Ordinal) == 0)
				{
					if (string.Compare(setting.SearchStrategy, "Scanning", CultureInfo.InvariantCulture, CompareOptions.Ordinal) != 0)
					{
						throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "SLapiEvents.Xml : IPAddress PII setting does not support {0} SearchStrategy. Please specify Scanning as SearchStrategy", new object[1] { setting.SearchStrategy }));
					}
					string text = "<PIISetting ColumnIndex = \"" + setting.ColumnIndex + "\" Kind = \"IPv4Address";
					text = ((!string.IsNullOrEmpty(setting.SearchStrategy)) ? string.Format(CultureInfo.InvariantCulture, "{0}\" SearchStrategy = \"Scanning\" ReplacementStrategy = \"{1}\" />", new object[2] { text, "Unknown" }) : (text + "\" />"));
					textWriter.WriteLine(text);
					string text2 = "<PIISetting ColumnIndex = \"" + setting.ColumnIndex + "\" Kind = \"IPv6Address";
					text2 = ((!string.IsNullOrEmpty(setting.SearchStrategy)) ? string.Format(CultureInfo.InvariantCulture, "{0}\" SearchStrategy = \"Scanning\" ReplacementStrategy = \"{1}\" />", new object[2] { text2, setting.ReplacementStrategy }) : (text2 + "\" />"));
					textWriter.WriteLine(text2);
				}
				else
				{
					string text3 = "<PIISetting ColumnIndex = \"" + setting.ColumnIndex + "\" Kind = \"" + setting.Kind;
					text3 = ((!string.IsNullOrEmpty(setting.SearchStrategy)) ? string.Format(CultureInfo.InvariantCulture, "{0}\" SearchStrategy = \"{1}\" ReplacementStrategy = \"{2}\" HandlerConfigPath = \"C:\\Datacenter\\Datamining\\Cosmos\\ULSMessageHandlerConfig.xml\" />", new object[3] { text3, setting.SearchStrategy, setting.ReplacementStrategy }) : (text3 + "\" />"));
					textWriter.WriteLine(text3);
				}
			}
		}
		textWriter.WriteLine("</PIISettings>");
	}

	private static void WriteSurgicalScrubberSettings(string eventName, IList<SimpleUsagePropertySetting> settings, TextWriter textWriter)
	{
		textWriter.WriteLine("\t<!-- This slapi event stream requires surgical scrubber to work, hence we need to use this type of configuration instead of the Legacy PIISettings -->");
		textWriter.WriteLine("\t<Parser Type=\"DelimitedString\" Delimiter=\"&#x9;\">");
		textWriter.WriteLine("\t  <Filter Type=\"RecordStartsWith\" CompareToValue=\"FarmId&#x9;UserLogin&#x9;SiteSubscriptionId&#x9;TimestampUtc&#x9;CorrelationId\" RunBeforeParsing=\"True\" Action=\"SkipIfTrue\" />");
		textWriter.WriteLine("\t  <ProcessingGroup>");
		textWriter.WriteLine("\t      <Processor FieldIndex=\"1\">");
		textWriter.WriteLine("\t          <Parser Type=\"DelimitedString\" Delimiter=\"|\">");
		textWriter.WriteLine("\t              <Processor FieldIndex=\"2\">");
		textWriter.WriteLine("\t                  <Parser Type=\"DelimitedString\" Delimiter=\"@\">");
		textWriter.WriteLine("\t                      <Processor FieldIndex=\"0\" ReplacementStrategy=\"HashAndEncrypt\"/>");
		textWriter.WriteLine("\t                  </Parser>");
		textWriter.WriteLine("\t              </Processor>");
		textWriter.WriteLine("\t          </Parser>");
		textWriter.WriteLine("\t      </Processor>");
		textWriter.WriteLine("\t  </ProcessingGroup>");
		foreach (SimpleUsagePropertySetting setting in settings)
		{
			textWriter.WriteLine("\t  <ProcessingGroup>");
			if (string.Compare(eventName, "UserEngagement", StringComparison.OrdinalIgnoreCase) == 0)
			{
				textWriter.WriteLine("\t    <Filter Type=\"FieldEqualsValue\" Action=\"ScrubIfTrue\" FieldIndex=\"12\" CompareToValue=\"UserEngagementPii\" />");
				textWriter.WriteLine("\t    <Filter Type=\"FieldEqualsValue\" Action=\"ScrubIfTrue\" FieldIndex=\"12\" CompareToValue=\"UserEngagementWithBag\" />");
			}
			textWriter.WriteLine("\t    <Processor FieldIndex=\"{0}\">", setting.ColumnIndex);
			textWriter.WriteLine("\t      <Parser Type=\"{0}\" ReplacementStrategy=\"{1}\">", setting.Kind, setting.ReplacementStrategy);
			textWriter.WriteLine("\t        <Processor FieldName=\"&lt;*&gt;\" ReplacementStrategy=\"{0}\" />", setting.ReplacementStrategy);
			textWriter.WriteLine("\t      </Parser>");
			textWriter.WriteLine("\t    </Processor>");
			textWriter.WriteLine("\t  </ProcessingGroup>");
		}
		textWriter.WriteLine("\t</Parser>");
	}

	private static void GenerateEventClass(Dictionary<string, Dictionary<string, SimpleUsagePropertySetting>> eventSchema, Dictionary<string, SimpleUsageEventData> eventData, string outFileNameForCSharp)
	{
		using TextWriter textWriter = new StreamWriter(new FileStream(outFileNameForCSharp, FileMode.Create, FileAccess.Write));
		textWriter.Write("using System;\r\nusing System.IO;\r\nusing System.Linq;\r\nusing System.Collections.Generic;\r\nusing System.Diagnostics.CodeAnalysis;\r\n \r\n#if PROJ_SHARED\r\nusing Microsoft.SharePoint.Administration;\r\nnamespace Microsoft.Office.Project.Server.Library.Slapi\r\n#else\r\nnamespace Microsoft.SharePoint.Administration\r\n#endif\r\n{\r\n    internal class GenerateSlapiLogForEvent\r\n    {\r\n        [SuppressMessage(\"Microsoft.Design\", \"CA1051:DoNotDeclareVisibleInstanceFields\")]\r\n        public string Name;\r\n        public void WriteLog(SPSimpleUsageEvent slapiEvent)\r\n        {\r\n            slapiEvent.WriteLog();\r\n        }\r\n    }\r\n\r\n    public class SPSimpleUsageEvent\r\n    {\r\n        public virtual void WriteLog()\r\n        {\r\n        }\r\n\r\n        internal static readonly HashSet<string> OnPremEvents = new HashSet<string> {");
		bool flag = true;
		foreach (KeyValuePair<string, SimpleUsageEventData> eventDatum in eventData)
		{
			if (eventDatum.Value.OnPrem)
			{
				if (!flag)
				{
					textWriter.Write(", ");
				}
				textWriter.Write("\"" + eventDatum.Key + "\"");
				flag = false;
			}
		}
		textWriter.WriteLine("};\r\n    }");
		foreach (string key in eventSchema.Keys)
		{
			if (eventData.ContainsKey(key) && eventData[key].IsClientGenerated)
			{
				continue;
			}
			string text = "internal";
			if (eventData.ContainsKey(key) && eventData[key].IsPublic)
			{
				text = "public";
			}
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			StringBuilder stringBuilder3 = new StringBuilder();
			StringBuilder stringBuilder4 = new StringBuilder();
			textWriter.WriteLine("\r\n/// <summary>\r\n/// For internal use only.\r\n/// </summary>\r\n" + text + " class " + key + ": SPSimpleUsageEvent {");
			Dictionary<string, SimpleUsagePropertySetting> dictionary = eventSchema[key];
			string text2 = "p";
			foreach (string key2 in dictionary.Keys)
			{
				textWriter.WriteLine("internal " + dictionary[key2].PropertyType + " " + key2 + ";");
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "myProperties.Add(\"");
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, key2);
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\", this.");
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, key2);
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ");");
				stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, "myProperties.Add(\"");
				stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, key2);
				stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, "\", ");
				stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, text2 + key2);
				stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, ");");
				stringBuilder3.AppendFormat(CultureInfo.InvariantCulture, dictionary[key2].PropertyType);
				stringBuilder3.AppendFormat(CultureInfo.InvariantCulture, " ");
				stringBuilder3.AppendFormat(CultureInfo.InvariantCulture, text2 + key2);
				stringBuilder3.AppendFormat(CultureInfo.InvariantCulture, ",");
				stringBuilder4.AppendFormat(CultureInfo.InvariantCulture, "this.");
				stringBuilder4.AppendFormat(CultureInfo.InvariantCulture, key2);
				stringBuilder4.AppendFormat(CultureInfo.InvariantCulture, "=");
				stringBuilder4.AppendFormat(CultureInfo.InvariantCulture, text2 + key2);
				stringBuilder4.AppendFormat(CultureInfo.InvariantCulture, ";");
			}
			textWriter.WriteLine("\r\n/// <summary>\r\n/// For internal use only.\r\n/// </summary>\r\npublic " + key + "(");
			string text3 = stringBuilder3.ToString();
			text3 = text3.Substring(0, text3.Length - 1);
			textWriter.Write(text3 + ")");
			textWriter.Write("{");
			textWriter.Write(stringBuilder4);
			textWriter.Write("}");
			textWriter.WriteLine("internal " + key + "(){}");
			textWriter.WriteLine("\r\n/// <summary>\r\n/// For internal use only.\r\n/// </summary>\r\ninternal Dictionary<string, object> PropertyDictionary { get { ");
			textWriter.WriteLine("    Dictionary<string, object> myProperties = new Dictionary<string, object>();");
			textWriter.WriteLine("    " + stringBuilder.ToString());
			textWriter.WriteLine("    return myProperties;");
			textWriter.WriteLine("}}");
			textWriter.WriteLine("\r\n/// <summary>\r\n/// For internal use only.\r\n/// </summary>\r\npublic override void WriteLog() {");
			textWriter.WriteLine("SPSimpleUsageEventLog.WriteLog(\"" + key + "\", this.PropertyDictionary);");
			textWriter.WriteLine("}");
			textWriter.WriteLine("\r\n/// <summary>\r\n/// For internal use only.\r\n/// </summary>\r\npublic static void WriteLog(");
			textWriter.WriteLine(text3);
			textWriter.WriteLine(") { Dictionary<string, object> myProperties = new Dictionary<string, object>();");
			textWriter.WriteLine(stringBuilder2.ToString());
			textWriter.WriteLine("SPSimpleUsageEventLog.WriteLog(\"" + key + "\", myProperties);");
			textWriter.WriteLine("}");
			textWriter.WriteLine("}");
		}
		textWriter.WriteLine("\r\n}\r\n");
	}

	private static void GenerateClientEventClass(Dictionary<string, SimpleUsageEventData> eventData, Dictionary<string, Dictionary<string, SimpleUsagePropertySetting>> eventSchema, string outFileNameForScriptSharp)
	{
		using TextWriter textWriter = new StreamWriter(new FileStream(outFileNameForScriptSharp, FileMode.Create, FileAccess.Write));
		textWriter.WriteLine("using System;\r\nnamespace SP.SlapiInternal \r\n{\r\n");
		foreach (string key in eventData.Keys)
		{
			string text = "internal";
			if (eventData.ContainsKey(key) && eventData[key].IsPublic)
			{
				text = "public";
			}
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			StringBuilder stringBuilder3 = new StringBuilder();
			StringBuilder stringBuilder4 = new StringBuilder();
			Dictionary<string, SimpleUsagePropertySetting> dictionary = eventSchema[key];
			string text2 = "p";
			string empty = string.Empty;
			stringBuilder3.AppendLine("\r\n/// <summary>\r\n/// For internal use only.\r\n/// </summary>\r\n" + text + " class " + key + "{");
			foreach (string key2 in dictionary.Keys)
			{
				stringBuilder3.AppendLine("[PreserveCase]");
				empty = dictionary[key2].PropertyType;
				if (!string.IsNullOrEmpty(dictionary[key2].EnumName) && dictionary[key2].EnumMaxRange > -1 && !string.IsNullOrEmpty(dictionary[key2].EnumValue))
				{
					stringBuilder4.AppendLine("[PreserveCase]");
					stringBuilder4.AppendLine("public enum " + dictionary[key2].EnumName + "{");
					string[] array = dictionary[key2].EnumValue.Split(',');
					for (int i = 0; i < array.Length; i++)
					{
						stringBuilder4.AppendLine("[PreserveCase]");
						if (i == array.Length - 1)
						{
							string value = array[i] + " = " + i;
							stringBuilder4.AppendLine(value);
							continue;
						}
						stringBuilder4.AppendLine(array[i] + " = " + i + ",");
					}
					stringBuilder4.AppendLine("}");
				}
				if (empty.Equals("datetime", StringComparison.OrdinalIgnoreCase))
				{
					empty = "EcmaDate";
				}
				stringBuilder3.AppendLine("public " + empty + " " + key2 + ";");
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, empty);
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " ");
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, text2 + key2);
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ",");
				stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, "this.");
				stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, key2);
				stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, "=");
				stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, text2 + key2);
				stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, ";");
			}
			textWriter.WriteLine(stringBuilder4);
			textWriter.WriteLine(stringBuilder3);
			textWriter.WriteLine("\r\n/// <summary>\r\n/// For internal use only.\r\n/// </summary>\r\npublic " + key + "(");
			string text3 = stringBuilder.ToString();
			text3 = text3.Substring(0, text3.Length - 1);
			textWriter.Write(text3 + ")");
			textWriter.Write("{");
			textWriter.Write(stringBuilder2);
			textWriter.Write("}");
			textWriter.WriteLine("[AlternateSignature]");
			textWriter.WriteLine("public extern " + key + "();");
			textWriter.WriteLine("}");
			textWriter.WriteLine(string.Empty);
		}
		textWriter.WriteLine("}");
	}

	private static void GenerateMonitorSCOPEScript(Dictionary<string, Dictionary<string, SimpleUsagePropertySetting>> eventSchema, string outFileNameForSCOPE)
	{
		using TextWriter textWriter = new StreamWriter(new FileStream(outFileNameForSCOPE, FileMode.Create, FileAccess.Write));
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		StringBuilder stringBuilder3 = new StringBuilder();
		StringBuilder stringBuilder4 = new StringBuilder();
		StringBuilder stringBuilder5 = new StringBuilder();
		string text = string.Empty;
		foreach (string key in eventSchema.Keys)
		{
			stringBuilder.Append("\r\n#DECLARE [EventName]_Input string = @\"/shares/spo.prod/local/RAW/Usage/[EventName]/?date=\" + @start_date + \"...\" + @end_date + \"&sparsestreamset=true\";\r\n#DECLARE [EventName]_Edog_Input string = @\"/shares/SharePointOnline.Dogfood.test/EDog/RAW/Usage/[EventName]/?date=\" + @start_date + \"...\" + @end_date + \"&sparsestreamset=true\";\r\n#DECLARE [EventName]_Msit_Input string = @\"/shares/spo.msit/local/RAW/Usage/[EventName]/?date=\" + @start_date + \"...\" + @end_date + \"&sparsestreamset=true\";\r\n".Replace("[EventName]", key));
			stringBuilder2.Append("\r\n#IF(EXISTS(@\"/shares/spo.prod/local/RAW/Usage/[EventName]/\" + @DateInPathFormat + \"[EventName]_\" + @DateInLogFormat + \".log_bucket0\") OR EXISTS(@\"/shares/spo.prod/local/RAW/Usage/[EventName]/\" + @DateInPathFormat + \"[EventName]_\" + @DateInLogFormat + \".log_bucket1\") OR EXISTS(@\"/shares/spo.prod/local/RAW/Usage/[EventName]/\" + @DateInPathFormat + \"[EventName]_\" + @DateInLogFormat + \".log_bucket2\"))\r\n[EventName]_Data = EXTRACT * FROM @[EventName]_Input USING SlapiCommonColumnExtractor(\"-silent\");\r\n#ELSE\r\n[EventName]_Data = SELECT DateTime.Now AS TimestampUtc, \"0\" AS NetworkId,  \"0\" AS GridFarmId;\r\n#ENDIF\r\n#IF(EXISTS(@\"/shares/spo.msit/local/RAW/Usage/[EventName]/\" + @DateInPathFormat + \"[EventName]_\" + @DateInLogFormat + \".log_bucket0\") OR EXISTS(@\"/shares/spo.msit/local/RAW/Usage/[EventName]/\" + @DateInPathFormat + \"[EventName]_\" + @DateInLogFormat + \".log_bucket1\") OR EXISTS(@\"/shares/spo.msit/local/RAW/Usage/[EventName]/\" + @DateInPathFormat + \"[EventName]_\" + @DateInLogFormat + \".log_bucket2\"))\r\n[EventName]_Msit_Data = EXTRACT * FROM @[EventName]_Msit_Input USING SlapiCommonColumnExtractor(\"-silent\");\r\n#ELSE\r\n[EventName]_Msit_Data= SELECT DateTime.Now AS TimestampUtc, \"0\" AS NetworkId,  \"0\" AS GridFarmId;\r\n#ENDIF\r\n#IF(EXISTS(@\"/shares/SharePointOnline.Dogfood.test/EDog/RAW/Usage/[EventName]/\" + @DateInPathFormat + \"[EventName]_\" + @DateInLogFormat + \".log_bucket0\") OR EXISTS(@\"/shares/SharePointOnline.Dogfood.test/EDog/RAW/Usage/[EventName]/\" + @DateInPathFormat + \"[EventName]_\" + @DateInLogFormat + \".log_bucket1\"))\r\n[EventName]_Edog_Data = EXTRACT * FROM @[EventName]_Edog_Input USING SlapiCommonColumnExtractor(\"-edog\");\r\n#ELSE\r\n[EventName]_Edog_Data = SELECT DateTime.Now AS TimestampUtc, \"0\" AS NetworkId,  \"0\" AS GridFarmId;\r\n#ENDIF\r\n".Replace("[EventName]", key));
			stringBuilder3.Append("\r\n[EventName]_Counts = SELECT \"PROD\" AS Environment, TimestampUtc.Date AS [EventName]_Date,COUNT(DISTINCT NetworkId) AS [EventName]_NetworkCount, COUNT(DISTINCT GridFarmId) AS [EventName]_FarmCount, COUNT(*) AS [EventName]_RowCount FROM [EventName]_Data \r\nWHERE NetworkId != \"0\"\r\nUNION\r\nSELECT \"MSIT\" AS Environment, TimestampUtc.Date AS [EventName]_Date,COUNT(DISTINCT NetworkId) AS [EventName]_NetworkCount, COUNT(DISTINCT GridFarmId) AS [EventName]_FarmCount, COUNT(*) AS [EventName]_RowCount FROM [EventName]_Msit_Data \r\nWHERE NetworkId != \"0\"\r\nUNION\r\nSELECT \"EDOG\" AS Environment, TimestampUtc.Date AS [EventName]_Date,COUNT(DISTINCT NetworkId) AS [EventName]_NetworkCount, COUNT(DISTINCT GridFarmId) AS [EventName]_FarmCount, COUNT(*) AS [EventName]_RowCount FROM [EventName]_Edog_Data \r\nWHERE NetworkId != \"0\";\r\n".Replace("[EventName]", key));
			stringBuilder4.Append("\r\n[EventName]_Lists = SELECT \"[EventName]\" AS EventName, TimestampUtc.Date AS Date, NetworkId, GridFarmId, COUNT(*) AS RowCount FROM [EventName]_Data WHERE NetworkId != \"0\"\r\nUNION\r\nSELECT \"[EventName]\" AS EventName, TimestampUtc.Date AS Date, NetworkId, GridFarmId, COUNT(*) AS RowCount FROM [EventName]_Msit_Data WHERE NetworkId != \"0\"\r\nUNION\r\nSELECT \"[EventName]\" AS EventName, TimestampUtc.Date AS Date, NetworkId, GridFarmId, COUNT(*) AS RowCount FROM [EventName]_Edog_Data WHERE NetworkId != \"0\";\r\n".Replace("[EventName]", key));
			if (string.IsNullOrEmpty(text))
			{
				text = key;
			}
			else
			{
				stringBuilder5.Append("\r\nUNION SELECT Date, EventName, GridFarmId, NetworkId, RowCount FROM [EventName]_Lists".Replace("[EventName]", key));
			}
		}
		string newValue = "\r\nslapiraw = SELECT Date, EventName, GridFarmId, NetworkId, RowCount FROM [FirstEventName]_Lists".Replace("[FirstEventName]", text) + stringBuilder5.ToString();
		string newValue2 = "\r\nSELECT Date, CheckedInCount, EdogCount, MSITCount, ProdCount\r\nFROM (SELECT DISTINCT Date AS Date, [CheckedInEventCount] AS CheckedInCount FROM slapiraw) AS CIT\r\nLEFT OUTER JOIN\r\n(SELECT Date, COUNT(DISTINCT EventName) AS ProdCount\r\n                FROM slapiraw WHERE int.Parse(GridFarmId) > 1000 AND int.Parse(GridFarmId) < 9000) AS PMT ON (CIT.Date == PMT.Date)\r\nLEFT OUTER JOIN\r\n(SELECT Date, COUNT(DISTINCT EventName) AS MSITCount\r\n                FROM slapiraw WHERE int.Parse(GridFarmId) > 9000) AS PBT ON (CIT.Date == PBT.Date)\r\nLEFT OUTER JOIN\r\n(SELECT Date, COUNT(DISTINCT EventName) AS EdogCount\r\n                FROM slapiraw WHERE int.Parse(GridFarmId) < 1000) AS EDT ON (CIT.Date == EDT.Date)\r\n;\r\n".Replace("[CheckedInEventCount]", eventSchema.Keys.Count.ToString(CultureInfo.InvariantCulture));
		string value = "#CS\r\npublic class SlapiCommonColumnExtractor : Extractor \r\n\r\n{ \r\n    private bool isEdog; \r\n    public override Schema Produces(string[] requested_columns, string[] args) \r\n    { \r\n        return new Schema(\"MachineName:String,NetworkId:string,GridFarmId:string,UserLogin:string,SiteSubscriptionId:Guid,TimestampUtc:DateTime,CorrelationId:Guid\"); \r\n    } \r\n\r\n\r\n    public override IEnumerable<Row> Extract(StreamReader reader, Row output_row, string[] args) \r\n    { \r\n        this.isEdog = false;\r\n        if(args[0].Equals(\"-edog\"))\r\n        {\r\n            this.isEdog = true;\r\n        }\r\n        char delimiter = '\\t'; \r\n        char[] charsToTrim = {'-'};\r\n        string line; \r\n\r\n        while ((line = reader.ReadLine()) != null) \r\n        { \r\n            var tokens = line.Split(delimiter); \r\n            if(tokens.Length >= 5 && tokens[1]!=\"UserLogin\")\r\n            { \r\n                bool dateIsValid = false;\r\n                try\r\n                {\r\n                    DateTime.Parse(tokens[3]);\r\n                    dateIsValid = true;\r\n                }catch{}\r\n                if(dateIsValid)\r\n                {\r\n                    output_row[5].UnsafeSet(tokens[3]);\r\n                }\r\n                output_row[0].UnsafeSet( tokens[0].Substring(0, 13));\r\n                output_row[1].UnsafeSet( tokens[0].Substring(3, 2));\r\n                if(this.isEdog == true)\r\n                {\r\n                    output_row[2].UnsafeSet(tokens[0].Substring(6, 3).Trim(charsToTrim));\r\n                }else{\r\n                    output_row[2].UnsafeSet( tokens[0].Substring(5, 4).Trim(charsToTrim));\r\n                }\r\n                output_row[3].UnsafeSet(tokens[1]);\r\n                output_row[4].UnsafeSet(tokens[2]);\r\n                output_row[5].UnsafeSet(tokens[3]);\r\n                output_row[6].UnsafeSet(tokens[4]);\r\n                yield return output_row; \r\n            }\r\n        } \r\n    } \r\n} \r\n#ENDCS\r\n\r\n#DECLARE startdate DateTime = DateTime.Now.ToUniversalTime().AddDays(-1);\r\n#DECLARE enddate DateTime = DateTime.Now.ToUniversalTime().AddDays(-1);\r\n#DECLARE start_date string = @startdate.ToString(\"yyyy-MM-dd\");\r\n#DECLARE end_date string = @enddate.ToString(\"yyyy-MM-dd\");\r\n#DECLARE DateInPathFormat string = @startdate.ToString(\"yyyy/MM/\");\r\n#DECLARE DateInLogFormat string = @startdate.ToString(\"yyyy_MM_dd\");\r\n\r\n#DECLARE SlapiMetricsRawOutput string = \"/users/DDX/SS/SlapiMetricsRaw/\" + @DateInPathFormat + \"SlapiMetricsRaw_\" + @DateInLogFormat + \".ss\";\r\n#DECLARE SlapiMetricsSummaryOutput string = \"/users/DDX/SS/SlapiMetricsSummary/\" + @DateInPathFormat  + \"SlapiMetricsSummary_\" + @DateInLogFormat + \".ss\";\r\n[InputPaths]\r\n\r\n[ExtractStatments]\r\n\r\n[SelectStaments]\r\n\r\n[SelectListStaments]\r\n\r\n[UnionStatement]\r\nWHERE Date.Date >= @startdate.Date AND  Date.Date <= @enddate.Date;\r\n\r\nOUTPUT TO SSTREAM @SlapiMetricsRawOutput;\r\n\r\n[SummaryStatement]\r\nOUTPUT TO SSTREAM @SlapiMetricsSummaryOutput;\r\n".Replace("[InputPaths]", stringBuilder.ToString()).Replace("[ExtractStatments]", stringBuilder2.ToString()).Replace("[SelectStaments]", stringBuilder3.ToString())
			.Replace("[SelectListStaments]", stringBuilder4.ToString())
			.Replace("[UnionStatement]", newValue)
			.Replace("[SummaryStatement]", newValue2);
		textWriter.WriteLine(value);
	}
}
