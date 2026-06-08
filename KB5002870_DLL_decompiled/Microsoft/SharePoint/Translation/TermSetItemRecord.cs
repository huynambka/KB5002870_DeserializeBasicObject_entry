using System;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Translation;

internal class TermSetItemRecord : Record
{
	internal TermSetItemRecordResult TermSetItemResult { get; private set; }

	internal bool IsTerm { get; private set; }

	internal string TermSetName { get; private set; }

	internal string TermName { get; private set; }

	internal Guid TermStoreId { get; private set; }

	internal Guid TermSetId { get; private set; }

	internal Guid TermId { get; private set; }

	internal TermSetItemRecord(TermSetItem item, RecordOperation operation, TermSetItemRecordResult result, Exception exception = null)
		: base(item.Id.ToString(), operation, ConvertToRecordResult(result), exception)
	{
		CommonUtilities.ConfirmNotNull((object)item, "item");
		TermSetItemResult = result;
		TermStoreId = item.TermStore.Id;
		Term term = item as Term;
		IsTerm = term != null;
		if (IsTerm)
		{
			TermSetId = term.TermSet.Id;
			TermSetName = term.TermSet.Name;
			TermId = term.Id;
			TermName = term.Name;
		}
		else
		{
			TermSetId = item.Id;
			TermSetName = item.Name;
			TermId = Guid.Empty;
			TermName = string.Empty;
		}
	}

	internal override void Accept(RecordVisitor visitor)
	{
		visitor.Visit(this);
	}

	internal static RecordResult ConvertToRecordResult(TermSetItemRecordResult result)
	{
		if (TermSetItemRecordResult.ErrorBegin <= result && result <= TermSetItemRecordResult.ErrorEnd)
		{
			return RecordResult.Error;
		}
		if (TermSetItemRecordResult.WarningBegin <= result && result <= TermSetItemRecordResult.WarningEnd)
		{
			return RecordResult.Warning;
		}
		if (TermSetItemRecordResult.SuccessBegin <= result && result <= TermSetItemRecordResult.SuccessEnd)
		{
			return RecordResult.Success;
		}
		return RecordResult.Error;
	}
}
