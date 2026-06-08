using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "uploadSession", RequiredRight = ResourceRight.None, ServerTypeId = "9A31CFA5-7FAB-4926-86B8-01ECBDBC6C42", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class UploadSession
{
	private string m_uploadUrl;

	private DateTime m_expirationDateTime;

	private List<string> m_nextExpectedRanges;

	private FileSystemItem m_item;

	private static readonly Guid TruncateDateTimeToMillisecondKillSwitch = Guid.Parse("98AEFEB3-0DE5-4072-BC6F-2F0539A1E24F");

	[ClientCallable(Name = "uploadUrl", RequiredRight = ResourceRight.None)]
	public string UploadUrl => m_uploadUrl;

	[ClientCallable(Name = "expirationDateTime", RequiredRight = ResourceRight.None)]
	public DateTime ExpirationDateTime
	{
		get
		{
			if (FeatureHelper.Instance.IsKilled(TruncateDateTimeToMillisecondKillSwitch, "11/30/2017", "TruncateDateTimeToMillisecondKillSwitch"))
			{
				return m_expirationDateTime;
			}
			return m_expirationDateTime.TruncateToMillisecondGranularity();
		}
	}

	[ClientCallable(Name = "nextExpectedRanges", RequiredRight = ResourceRight.None)]
	public List<string> NextExpectedRanges => m_nextExpectedRanges;

	internal UploadSession(DateTime expirationDateTime, IReadOnlyList<Range> nextExpectedRanges)
		: this(null, expirationDateTime)
	{
		List<string> list = new List<string>();
		foreach (Range nextExpectedRange in nextExpectedRanges)
		{
			if (FeatureHelper.Instance.IsKilled(FileServiceConstants.AllowDeferredCommitKillSwitch, "04/04/2018", "AllowDeferredCommitKillSwitch") || nextExpectedRange.Min != nextExpectedRange.Max)
			{
				list.Add(nextExpectedRange.Min + "-" + (nextExpectedRange.Max - 1));
			}
		}
		m_nextExpectedRanges = list;
	}

	internal UploadSession(string uploadUrl, DateTime expirationDateTime, List<string> nextExpectedRanges)
		: this(uploadUrl, expirationDateTime)
	{
		m_nextExpectedRanges = nextExpectedRanges;
	}

	internal UploadSession(string uploadUrl, DateTime expirationDateTime)
	{
		m_uploadUrl = uploadUrl;
		m_expirationDateTime = expirationDateTime;
	}

	internal UploadSession(FileSystemItem item)
	{
		m_item = item;
	}
}
