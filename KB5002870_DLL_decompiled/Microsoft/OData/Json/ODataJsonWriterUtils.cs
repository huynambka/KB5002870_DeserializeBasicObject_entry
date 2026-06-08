using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.OData.Json;

internal static class ODataJsonWriterUtils
{
	internal static void WriteError(IJsonWriter jsonWriter, Action<IEnumerable<ODataInstanceAnnotation>> writeInstanceAnnotationsDelegate, ODataError error, bool includeDebugInformation, int maxInnerErrorDepth, bool writingJsonLight)
	{
		ErrorUtils.GetErrorDetails(error, out var code, out var message);
		ODataInnerError innerError = (includeDebugInformation ? error.InnerError : null);
		WriteError(jsonWriter, code, message, error.Target, error.Details, innerError, error.GetInstanceAnnotations(), writeInstanceAnnotationsDelegate, maxInnerErrorDepth, writingJsonLight);
	}

	internal static void StartJsonPaddingIfRequired(IJsonWriter jsonWriter, ODataMessageWriterSettings settings)
	{
		if (settings.HasJsonPaddingFunction())
		{
			jsonWriter.WritePaddingFunctionName(settings.JsonPCallback);
			jsonWriter.StartPaddingFunctionScope();
		}
	}

	internal static void EndJsonPaddingIfRequired(IJsonWriter jsonWriter, ODataMessageWriterSettings settings)
	{
		if (settings.HasJsonPaddingFunction())
		{
			jsonWriter.EndPaddingFunctionScope();
		}
	}

	private static void WriteError(IJsonWriter jsonWriter, string code, string message, string target, IEnumerable<ODataErrorDetail> details, ODataInnerError innerError, IEnumerable<ODataInstanceAnnotation> instanceAnnotations, Action<IEnumerable<ODataInstanceAnnotation>> writeInstanceAnnotationsDelegate, int maxInnerErrorDepth, bool writingJsonLight)
	{
		jsonWriter.StartObjectScope();
		if (writingJsonLight)
		{
			jsonWriter.WriteName("error");
		}
		else
		{
			jsonWriter.WriteName("error");
		}
		jsonWriter.StartObjectScope();
		jsonWriter.WriteName("code");
		jsonWriter.WriteValue(code);
		jsonWriter.WriteName("message");
		jsonWriter.WriteValue(message);
		if (target != null)
		{
			jsonWriter.WriteName("target");
			jsonWriter.WriteValue(target);
		}
		if (details != null)
		{
			WriteErrorDetails(jsonWriter, details, "details");
		}
		if (innerError != null)
		{
			WriteInnerError(jsonWriter, innerError, "innererror", 0, maxInnerErrorDepth);
		}
		if (writingJsonLight)
		{
			writeInstanceAnnotationsDelegate(instanceAnnotations);
		}
		jsonWriter.EndObjectScope();
		jsonWriter.EndObjectScope();
	}

	private static void WriteErrorDetails(IJsonWriter jsonWriter, IEnumerable<ODataErrorDetail> details, string odataErrorDetailsName)
	{
		jsonWriter.WriteName(odataErrorDetailsName);
		jsonWriter.StartArrayScope();
		foreach (ODataErrorDetail item in details.Where((ODataErrorDetail d) => d != null))
		{
			jsonWriter.StartObjectScope();
			jsonWriter.WriteName("code");
			jsonWriter.WriteValue(item.ErrorCode ?? string.Empty);
			if (item.Target != null)
			{
				jsonWriter.WriteName("target");
				jsonWriter.WriteValue(item.Target);
			}
			jsonWriter.WriteName("message");
			jsonWriter.WriteValue(item.Message ?? string.Empty);
			jsonWriter.EndObjectScope();
		}
		jsonWriter.EndArrayScope();
	}

	private static void WriteInnerError(IJsonWriter jsonWriter, ODataInnerError innerError, string innerErrorPropertyName, int recursionDepth, int maxInnerErrorDepth)
	{
		ValidationUtils.IncreaseAndValidateRecursionDepth(ref recursionDepth, maxInnerErrorDepth);
		jsonWriter.WriteName(innerErrorPropertyName);
		jsonWriter.StartObjectScope();
		jsonWriter.WriteName("message");
		jsonWriter.WriteValue(innerError.Message ?? string.Empty);
		jsonWriter.WriteName("type");
		jsonWriter.WriteValue(innerError.TypeName ?? string.Empty);
		jsonWriter.WriteName("stacktrace");
		jsonWriter.WriteValue(innerError.StackTrace ?? string.Empty);
		if (innerError.InnerError != null)
		{
			WriteInnerError(jsonWriter, innerError.InnerError, "internalexception", recursionDepth, maxInnerErrorDepth);
		}
		jsonWriter.EndObjectScope();
	}
}
