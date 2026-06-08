using System;

namespace Microsoft.Office.Project.Conversion;

public class TaskModeConverter : Converter<bool>
{
	private static readonly string SCHEDULED = "TASK_MODE_SCHEDULED";

	private static readonly string MANUAL = "TASK_MODE_MANUAL";

	public TaskModeConverter(TextConverter textConv, ResourceCache cache)
		: base(textConv, cache)
	{
	}

	public override TextConversionStatus TryParseReturnStatus(string s, out bool created)
	{
		StringComparer stringComparer = StringComparer.Create(base.TextConv.LocaleCulture, ignoreCase: true);
		if (stringComparer.Equals(s, base.ResourceCache.GetString(SCHEDULED, base.TextConv)))
		{
			created = false;
			return TextConversionStatus.Success;
		}
		if (stringComparer.Equals(s, base.ResourceCache.GetString(MANUAL, base.TextConv)))
		{
			created = true;
			return TextConversionStatus.Success;
		}
		created = false;
		return TextConversionStatus.ParseFailure;
	}

	public override string Format(bool o, int formatType)
	{
		if (!o)
		{
			return base.ResourceCache.GetString(SCHEDULED, base.TextConv);
		}
		return base.ResourceCache.GetString(MANUAL, base.TextConv);
	}
}
