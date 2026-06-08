using System;

namespace Microsoft.SharePoint.Translation;

internal class WorkItemRecord : Record
{
	internal string DownloadPackage { get; private set; }

	internal string TranslatorName { get; private set; }

	internal TranslationType TranslationType { get; private set; }

	internal WorkItemRecordResult WorkItemResult { get; private set; }

	internal long WorkItemSize { get; private set; }

	internal WorkItemRecord(Guid workItemId, RecordOperation operation, WorkItemRecordResult result, long workItemSize = 0L, string translatorName = "", string downloadPackage = "", TranslationType translationType = TranslationType.Vendor, Exception exception = null)
		: base(workItemId.ToString(), operation, ConvertToRecordResult(result), exception)
	{
		WorkItemResult = result;
		WorkItemSize = workItemSize;
		TranslatorName = translatorName;
		TranslationType = translationType;
		DownloadPackage = downloadPackage;
	}

	internal override void Accept(RecordVisitor visitor)
	{
		visitor.Visit(this);
	}

	internal static RecordResult ConvertToRecordResult(WorkItemRecordResult result)
	{
		if (WorkItemRecordResult.ErrorBegin <= result && result <= WorkItemRecordResult.ErrorEnd)
		{
			return RecordResult.Error;
		}
		if (WorkItemRecordResult.WarningBegin <= result && result <= WorkItemRecordResult.WarningEnd)
		{
			return RecordResult.Warning;
		}
		if (WorkItemRecordResult.SuccessBegin <= result && result <= WorkItemRecordResult.SuccessEnd)
		{
			return RecordResult.Success;
		}
		return RecordResult.Error;
	}
}
