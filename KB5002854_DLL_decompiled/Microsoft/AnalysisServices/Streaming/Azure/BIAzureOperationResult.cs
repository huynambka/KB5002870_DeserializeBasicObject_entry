using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;

namespace Microsoft.AnalysisServices.Streaming.Azure;

internal class BIAzureOperationResult : IBIAzureOperationResult
{
	private const string c_idKey = "id";

	private const string c_messageKey = "message";

	public bool Success { get; private set; }

	public int Id { get; private set; }

	public string Message { get; private set; }

	public BIAzureOperationResult(bool success)
	{
		Success = success;
		Id = ((!success) ? (-1) : 0);
		Message = string.Empty;
	}

	public BIAzureOperationResult(string rawResult)
	{
		if (string.IsNullOrWhiteSpace(rawResult))
		{
			throw new ArgumentNullException("rawResult", "Can not be null or empty");
		}
		Dictionary<string, string> dictionary = (from s in rawResult.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries)
			select s.Split(new char[1] { '=' }, StringSplitOptions.RemoveEmptyEntries) into strArr
			where strArr.Length == 2
			select strArr).ToDictionary((string[] strArr) => strArr[0].ToLowerInvariant(), (string[] strArr) => HttpUtility.UrlDecode(strArr[1]), StringComparer.OrdinalIgnoreCase);
		if (dictionary.TryGetValue("id", out var value))
		{
			Id = int.Parse(value);
			if (dictionary.TryGetValue("message", out var value2))
			{
				Message = value2;
			}
			else
			{
				Message = string.Empty;
			}
			Success = Id == 0;
			return;
		}
		throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, "The \"{0}\" key wasn't found in the rawResult string. rawResult = {1}", new object[2] { "id", rawResult }));
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "<Success = {0}, Id = {1}, Message = {2}>", new object[3] { Success, Id, Message });
	}
}
