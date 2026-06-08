using System;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal abstract class Record
{
	internal string UniqueId { get; private set; }

	internal RecordOperation Operation { get; private set; }

	internal RecordResult Result { get; private set; }

	internal DateTime UtcTimeStamp { get; private set; }

	internal Exception Exception { get; private set; }

	protected Record(string uniqueId, RecordOperation operation, RecordResult result, Exception exception = null)
	{
		CommonUtilities.ConfirmNotNullOrEmptyString(uniqueId, "uniqueId");
		UniqueId = uniqueId;
		Operation = operation;
		Result = result;
		Exception = exception;
		UtcTimeStamp = DateTime.UtcNow;
	}

	internal virtual void Accept(RecordVisitor visitor)
	{
		visitor.Visit(this);
	}
}
