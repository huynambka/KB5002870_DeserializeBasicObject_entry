using System;

namespace Microsoft.SharePoint.Translation;

internal class BatchRecord : Record
{
	internal Guid BatchId { get; private set; }

	internal BatchRecordResult BatchResult { get; private set; }

	internal string ErrorMessage { get; private set; }

	internal BatchRecord(Guid batchId, RecordOperation operation, BatchRecordResult result, string errorMessage = "", Exception exception = null)
		: base(batchId.ToString(), operation, ConvertToRecordResult(result), exception)
	{
		BatchResult = result;
		BatchId = batchId;
		ErrorMessage = errorMessage;
	}

	internal override void Accept(RecordVisitor visitor)
	{
		visitor.Visit(this);
	}

	internal static RecordResult ConvertToRecordResult(BatchRecordResult result)
	{
		if (BatchRecordResult.ErrorBegin <= result && result <= BatchRecordResult.ErrorEnd)
		{
			return RecordResult.Error;
		}
		if (BatchRecordResult.WarningBegin <= result && result <= BatchRecordResult.WarningEnd)
		{
			return RecordResult.Warning;
		}
		if (BatchRecordResult.SuccessBegin <= result && result <= BatchRecordResult.SuccessEnd)
		{
			return RecordResult.Success;
		}
		return RecordResult.Error;
	}
}
