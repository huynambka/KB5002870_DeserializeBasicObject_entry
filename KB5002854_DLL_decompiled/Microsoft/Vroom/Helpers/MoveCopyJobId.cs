using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Vroom.Helpers;

internal class MoveCopyJobId
{
	private const char ContextDelimiter = '#';

	private static readonly char[] ContextDelimiterForSplit = new char[1] { '#' };

	public string EncryptionKey { get; set; }

	public string JobId { get; set; }

	public string JobQueueUrl { get; set; }

	public void ApplyContext(string context)
	{
		try
		{
			string text = SPHttpUtility.Base64UrlDecode(context);
			string[] array = text.Split(ContextDelimiterForSplit, 2);
			EncryptionKey = array[0];
			JobQueueUrl = array[1];
		}
		catch
		{
			throw new ArgumentException("context not valid", "context");
		}
	}

	public string GenerateContext()
	{
		return SPHttpUtility.Base64UrlEncode(EncryptionKey + '#' + JobQueueUrl);
	}

	public override bool Equals(object obj)
	{
		if (!(obj is MoveCopyJobId moveCopyJobId))
		{
			return false;
		}
		if (EncryptionKey == moveCopyJobId.EncryptionKey && JobId == moveCopyJobId.JobId)
		{
			return JobQueueUrl == moveCopyJobId.JobQueueUrl;
		}
		return false;
	}

	public override int GetHashCode()
	{
		int num = 17;
		if (EncryptionKey != null)
		{
			num = num * 37 + EncryptionKey.GetHashCode();
		}
		if (JobId != null)
		{
			num = num * 37 + JobId.GetHashCode();
		}
		if (JobQueueUrl != null)
		{
			num = num * 37 + JobQueueUrl.GetHashCode();
		}
		return num;
	}
}
