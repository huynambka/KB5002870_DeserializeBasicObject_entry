using System;

namespace Microsoft.Office.Project.Conversion;

public class WorkflowStageStatusConverter : Converter<int>
{
	private static readonly string NOTSTARTED = "WORKFLOW_NOT_STARTED";

	private static readonly string WAITINGFORINPUT = "WORKFLOW_WAITING_FOR_INPUT";

	private static readonly string WAITINGFORAPPROVAL = "WORKFLOW_WAITING_FOR_APPROVAL";

	private static readonly string PROCESSING = "WORKFLOW_PROCESSING";

	private static readonly string STAGECOMPLETED = "WORKFLOW_STAGE_STATUS_COMPLETED";

	private static readonly string COMPLETEDWITHERRORS = "WORKFLOW_COMPLETED_WITH_ERRORS";

	private static readonly string WORKFLOWCOMPLETED = "WORKFLOW_STAGE_STATUS_WORKFLOW_COMPLETED";

	public WorkflowStageStatusConverter(TextConverter textConv, ResourceCache cache)
		: base(textConv, cache)
	{
	}

	public override TextConversionStatus TryParseReturnStatus(string s, out int created)
	{
		StringComparer stringComparer = StringComparer.Create(base.TextConv.LocaleCulture, ignoreCase: true);
		if (stringComparer.Equals(s, base.ResourceCache.GetString(NOTSTARTED, base.TextConv)))
		{
			created = 0;
			return TextConversionStatus.Success;
		}
		if (stringComparer.Equals(s, base.ResourceCache.GetString(WAITINGFORINPUT, base.TextConv)))
		{
			created = 1;
			return TextConversionStatus.Success;
		}
		if (stringComparer.Equals(s, base.ResourceCache.GetString(WAITINGFORAPPROVAL, base.TextConv)))
		{
			created = 2;
			return TextConversionStatus.Success;
		}
		if (stringComparer.Equals(s, base.ResourceCache.GetString(PROCESSING, base.TextConv)))
		{
			created = 3;
			return TextConversionStatus.Success;
		}
		if (stringComparer.Equals(s, base.ResourceCache.GetString(STAGECOMPLETED, base.TextConv)))
		{
			created = 4;
			return TextConversionStatus.Success;
		}
		if (stringComparer.Equals(s, base.ResourceCache.GetString(COMPLETEDWITHERRORS, base.TextConv)))
		{
			created = 5;
			return TextConversionStatus.Success;
		}
		if (stringComparer.Equals(s, base.ResourceCache.GetString(WORKFLOWCOMPLETED, base.TextConv)))
		{
			created = 6;
			return TextConversionStatus.Success;
		}
		created = -1;
		return TextConversionStatus.ParseFailure;
	}

	public override string Format(int o, int formatType)
	{
		string text = null;
		return o switch
		{
			0 => base.ResourceCache.GetString(NOTSTARTED, base.TextConv), 
			1 => base.ResourceCache.GetString(WAITINGFORINPUT, base.TextConv), 
			2 => base.ResourceCache.GetString(WAITINGFORAPPROVAL, base.TextConv), 
			3 => base.ResourceCache.GetString(PROCESSING, base.TextConv), 
			4 => base.ResourceCache.GetString(STAGECOMPLETED, base.TextConv), 
			5 => base.ResourceCache.GetString(COMPLETEDWITHERRORS, base.TextConv), 
			6 => base.ResourceCache.GetString(WORKFLOWCOMPLETED, base.TextConv), 
			_ => null, 
		};
	}
}
