using System;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal class ListItemRecord : Record
{
	internal ListItemRecordResult ListItemResult { get; private set; }

	internal string ServerRelativeUrl { get; private set; }

	internal ListItemRecord(SPListItem item, RecordOperation operation, ListItemRecordResult result, Exception exception = null)
		: base((item != null) ? item.UniqueId.ToString() : string.Empty, operation, ConvertToRecordResult(result), exception)
	{
		CommonUtilities.ConfirmNotNull((object)item, "item");
		ServerRelativeUrl = CommonUtilities.ConcatUrls(item.ParentList.ParentWeb.ServerRelativeUrl, item.Url);
		ListItemResult = result;
	}

	internal override void Accept(RecordVisitor visitor)
	{
		visitor.Visit(this);
	}

	internal static RecordResult ConvertToRecordResult(ListItemRecordResult result)
	{
		if (ListItemRecordResult.ErrorBegin <= result && result <= ListItemRecordResult.ErrorEnd)
		{
			return RecordResult.Error;
		}
		if (ListItemRecordResult.WarningBegin <= result && result <= ListItemRecordResult.WarningEnd)
		{
			return RecordResult.Warning;
		}
		if (ListItemRecordResult.SuccessBegin <= result && result <= ListItemRecordResult.SuccessEnd)
		{
			return RecordResult.Success;
		}
		return RecordResult.Error;
	}
}
