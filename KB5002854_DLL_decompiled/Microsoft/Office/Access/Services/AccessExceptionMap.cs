using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal class AccessExceptionMap
{
	internal class ExceptionMapper
	{
		internal string Template { get; private set; }

		internal AccessServerMessageId AccessExceptionId { get; private set; }

		internal ExceptionMapper(string exceptionTemplate, AccessServerMessageId accessExceptionTemplate)
		{
			AccessExceptionId = accessExceptionTemplate;
			Template = exceptionTemplate;
		}
	}

	private const string dacTemplateUnsupported = "20006: Cannot extract a DAC from database (.+) because it has(.) objects not supported in a DAC, or is missing dependencies: (.+)";

	private const string fileNotFoundWebMissing = "There is no Web named \"(.+)/_vti_bin/accsvc/ApplicationDesignService.asmx\"\\.";

	private List<ExceptionMapper> m_exceptionMap = new List<ExceptionMapper>
	{
		new ExceptionMapper("20006: Cannot extract a DAC from database (.+) because it has(.) objects not supported in a DAC, or is missing dependencies: (.+)", AccessServerMessageId.TemplateUnsupportedOrDependencies),
		new ExceptionMapper("There is no Web named \"(.+)/_vti_bin/accsvc/ApplicationDesignService.asmx\"\\.", AccessServerMessageId.WebService_SiteDoesNotExist)
	};

	internal virtual AccessServerMessageId GetAccessExceptionId(int errorNumber, string errorMessage, out IList<string> parameters)
	{
		return LookupErrorIdFromListMap(m_exceptionMap, errorMessage, out parameters);
	}

	internal static bool ExtractParameters(string templateString, string observedString, out IList<string> parameters)
	{
		Regex regex = new Regex(templateString);
		Match match = regex.Match(observedString);
		if (match.Success)
		{
			parameters = new List<string>();
			for (int i = 1; i < match.Groups.Count; i++)
			{
				string text = "Access.";
				string text2 = match.Groups[i].Value;
				int num = text2.IndexOf(text, StringComparison.Ordinal);
				if (num >= 0)
				{
					text2 = text2.Remove(num, text.Length);
				}
				parameters.Add(text2);
			}
			return true;
		}
		ULS.SendTraceTag(1337567u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "AccessExceptionMap.ExtractParameters: Observed string '{0}' does not match the template '{1}'.", observedString, templateString);
		parameters = null;
		return false;
	}

	internal static AccessServerMessageId LookupErrorIdFromListMap(List<ExceptionMapper> exceptionMap, string errorMessage, out IList<string> parameters)
	{
		foreach (ExceptionMapper item in exceptionMap)
		{
			if (new Regex(item.Template).IsMatch(errorMessage))
			{
				return ExtractParameters(item.Template, errorMessage, out parameters) ? item.AccessExceptionId : AccessServerMessageId.AccessSqlException_GenericError;
			}
		}
		parameters = null;
		return AccessServerMessageId.AccessSqlException_GenericError;
	}

	internal static AccessServerMessageId LookupErrorIdFromDictionaryMap(Dictionary<int, ExceptionMapper> exceptionMap, bool designtime, int errorNumber, string errorMessage, out IList<string> parameters)
	{
		ExceptionMapper exceptionMapper = new ExceptionMapper(string.Empty, AccessServerMessageId.AccessSqlException_GenericError);
		if (designtime && exceptionMap.ContainsKey(-errorNumber))
		{
			exceptionMapper = exceptionMap[-errorNumber];
		}
		else if (exceptionMap.ContainsKey(errorNumber))
		{
			exceptionMapper = exceptionMap[errorNumber];
		}
		if (exceptionMapper.AccessExceptionId == AccessServerMessageId.AccessSqlException_GenericError || !ExtractParameters(exceptionMapper.Template, errorMessage, out parameters))
		{
			parameters = null;
			return AccessServerMessageId.AccessSqlException_GenericError;
		}
		return exceptionMapper.AccessExceptionId;
	}
}
