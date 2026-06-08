using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Win32;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators.Debugging;

internal class LanguageDetectionDebug
{
	internal Regex MatchDebugFilterField;

	internal LanguageDetectionDebug(string registryPath)
	{
		bool flag = CheckPathExistsInRegistry(registryPath);
		if (registryPath != null && flag)
		{
			string valuesFromRegistry = GetValuesFromRegistry(registryPath);
			MatchDebugFilterField = new Regex(valuesFromRegistry, RegexOptions.IgnoreCase);
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(4220384u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "Language Detection Operator Debug: From RegistryPath:{0} using pattern:{1}", new object[2] { registryPath, valuesFromRegistry });
			}
		}
	}

	internal static string GetMessageId(IRecord record, int? messageId)
	{
		string text = string.Empty;
		try
		{
			if (messageId.HasValue)
			{
				text = (((IFieldTuple)record)[messageId.Value].Value as string) ?? string.Empty;
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				text = string.Format(CultureInfo.InvariantCulture, "Seq# {0}", new object[1] { record.Metadata.SequenceId });
			}
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(4220385u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "Language Detection Operator Debug: MessageId value: {0}", new object[1] { text });
			}
		}
		catch (Exception ex)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(4220386u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "Language Detection Operator Debug: threw exception on MessageId: {0}", new object[1] { ex.Message });
			}
		}
		return text;
	}

	internal static bool CheckPathExistsInRegistry(string regPath)
	{
		if (!string.IsNullOrEmpty(regPath))
		{
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(regPath);
			if (registryKey == null)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(4220387u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "Registry path '" + regPath + "' does not exist in the Local Machine registry.");
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal static string GetValuesFromRegistry(string regPath)
	{
		RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(regPath);
		if (registryKey == null)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(4220416u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "There is no value for key '" + regPath + "' in the Local Machine registry hive.");
			}
			return null;
		}
		string[] valueNames = registryKey.GetValueNames();
		return registryKey.GetValue(valueNames[0]).ToString();
	}

	internal bool IsDebugEnabled()
	{
		return MatchDebugFilterField != null;
	}

	internal bool IsMatch(string inputString)
	{
		if (IsDebugEnabled() && !string.IsNullOrEmpty(inputString))
		{
			return MatchDebugFilterField.IsMatch(inputString);
		}
		return false;
	}

	internal void LogDebugInfo(IRecord record, string info, string debugInfo, int? messageId)
	{
		string messageId2 = GetMessageId(record, messageId);
		ULS.SendTraceTag(4220417u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "Message Id: {0}, CLD output properties: {1}, Debug Information provided by Laed: {2}", new object[3] { messageId2, info, debugInfo });
	}

	internal bool IsDebugInfoEnabled(ref IRecord record, int? debugFilterField)
	{
		bool result = false;
		try
		{
			if (IsDebugEnabled() && debugFilterField.HasValue)
			{
				string text = (((IFieldTuple)record)[debugFilterField.Value].Value as string) ?? string.Empty;
				if (!string.IsNullOrEmpty(text))
				{
					result = IsMatch(text);
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
					{
						ULS.SendTraceTag(4220418u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "Language Detection Operator Debug:Filterfield value: {0}", new object[1] { text });
					}
				}
			}
		}
		catch (Exception ex)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(4220419u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "Language Detection Operator Debug: threw exception on filterfield: {0}", new object[1] { ex.Message });
			}
		}
		return result;
	}
}
