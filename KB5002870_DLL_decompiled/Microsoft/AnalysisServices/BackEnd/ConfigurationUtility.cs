using System;
using System.Globalization;
using System.IO;
using System.Xml;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class ConfigurationUtility
{
	private const string CONFIG_FILE_NAME = "ClientConfig.xml";

	public const string SERVER_NAME = "LocalServer";

	public const string DATABASE_NAME = "DatabaseName";

	public const string IS_IMPORT_TRACE_ENABLED = "ImportTraceEnabled";

	public const string ENABLE_TRACING = "InProcServerTraceEnabled";

	public const string TRACE_LOG_PATH = "TraceFileLogPath";

	public const string TRACE_DEFINITION_PATH = "TraceDefinitionPath";

	public const string ENABLE_NATIVE_FIELDLIST = "NativeFieldListEnabled";

	public const string ENABLE_ONLINE_EDITING = "SharePointEditingEnabled";

	public const string TEST_AUTOMATION_EXTENSIONS = "TestAutomationExtensions";

	public const string ENABLE_EXCEL_OM_CALL_TRACING = "EnableExcelOMTracing";

	public const string DISABLE_GEMINI_PROXY = "DisableGeminiProxy";

	public const string TOKENIZE_ALL_STRING_COLUMNS_ON_DATA_IMPORT = "TokenizeAllStringColumnsOnDataImport";

	private XmlDocument xmlDoc;

	internal static bool TokenizeAllStringColumnsOnDataImport;

	public ConfigurationUtility()
	{
		if (TryGetConfigFilePath(out var configPath))
		{
			xmlDoc = GetConfigXMLDOM(configPath);
		}
	}

	public bool GetConfigValue(string configName, out string configValue)
	{
		configValue = string.Empty;
		if (string.IsNullOrEmpty(configName))
		{
			return false;
		}
		try
		{
			if (xmlDoc == null)
			{
				return false;
			}
			string xpath = "//ClientConfig/" + configName;
			XmlNode xmlNode = xmlDoc.SelectSingleNode(xpath);
			if (xmlNode != null)
			{
				configValue = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(configValue))
				{
					return true;
				}
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public string EnableTracing(Server amoServer, string tracingID)
	{
		return EnableTracing(amoServer, tracingID, string.Empty);
	}

	internal string EnableTracing(Server amoServer, string tracingID, string traceLogFilePath)
	{
		string addInDirectory = StorageUtility.GetAddInDirectory();
		string traceDefinitionPath = Path.Combine(addInDirectory, "tracedefinition130.xml");
		string text = (string.IsNullOrEmpty(traceLogFilePath) ? GetTraceLogFilePath() : traceLogFilePath);
		SetTracing(amoServer, text, traceDefinitionPath, tracingID);
		return text;
	}

	internal static string GetTraceLogFilePath()
	{
		string traceFileName = GetTraceFileName();
		string text = string.Empty;
		try
		{
			text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), traceFileName);
			if (Directory.Exists(text))
			{
				text = string.Empty;
			}
		}
		catch (Exception)
		{
		}
		if (string.IsNullOrEmpty(text))
		{
			try
			{
				string text2 = Environment.GetFolderPath(Environment.SpecialFolder.System).Substring(0, 1);
				return text2 + ":\\" + traceFileName;
			}
			catch (Exception)
			{
				return traceFileName;
			}
		}
		return text;
	}

	private static string GetTraceFileName()
	{
		DateTime now = DateTime.Now;
		return string.Format(CultureInfo.InvariantCulture, "Trace_{0}{1}{2}_{3}{4}{5}.trc", now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second);
	}

	private static XmlDocument GetConfigXMLDOM(string configPath)
	{
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(configPath);
			return xmlDocument;
		}
		catch
		{
			return null;
		}
	}

	private static bool TryGetConfigFilePath(out string configPath)
	{
		configPath = string.Empty;
		try
		{
			string addInDirectory = StorageUtility.GetAddInDirectory();
			if (string.IsNullOrEmpty(addInDirectory))
			{
				return false;
			}
			configPath = Path.Combine(addInDirectory, "ClientConfig.xml");
			if (!File.Exists(configPath))
			{
				return false;
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	private void SetTracing(Server amoServer, string tracePath, string traceDefinitionPath, string tracingID)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!File.Exists(traceDefinitionPath) || amoServer == null || ((NamedComponentCollection)amoServer.Traces).ContainsName(tracingID))
			{
				return;
			}
			Trace val = amoServer.Traces.Add(tracingID);
			val.LogFileName = tracePath;
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(traceDefinitionPath);
			string xpath = "//EVENTCATEGORYLIST/EVENTCATEGORY/EVENTLIST/EVENT";
			string xpath2 = "EVENTCOLUMNLIST/EVENTCOLUMN";
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes(xpath);
			foreach (XmlNode item in xmlNodeList)
			{
				TraceEvent val2 = val.Events.Add(GetEventClass(item["ID"].InnerText));
				XmlNodeList xmlNodeList2 = item.SelectNodes(xpath2);
				foreach (XmlNode item2 in xmlNodeList2)
				{
					val2.Columns.Add(GetEventColumn(item2["ID"].InnerText));
				}
			}
			((MajorObject)val).Update();
			val.Start();
		}
		catch (Exception)
		{
		}
	}

	private TraceEventClass GetEventClass(string eventID)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		return (TraceEventClass)Enum.Parse(typeof(TraceEventClass), eventID);
	}

	private TraceColumn GetEventColumn(string columnID)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		return (TraceColumn)Enum.Parse(typeof(TraceColumn), columnID);
	}
}
