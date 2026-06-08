using System;
using System.Globalization;

namespace Microsoft.SharePoint.WorkflowActions;

public class CoercionException : ApplicationException
{
	private string MessageTag;

	private WorkflowContext Context;

	public override string Message
	{
		get
		{
			CultureInfo culture = Helper.CurrentUICulture(Context);
			return string.Format(Helper.CurrentCulture(Context), SR.GetString(culture, "CoercionFailedHistoryMessageFormat"), new object[1] { SR.GetString(culture, MessageTag) });
		}
	}

	private CoercionException()
	{
	}

	public CoercionException(WorkflowContext context, string messageTag)
	{
		Context = context;
		MessageTag = messageTag;
	}
}
