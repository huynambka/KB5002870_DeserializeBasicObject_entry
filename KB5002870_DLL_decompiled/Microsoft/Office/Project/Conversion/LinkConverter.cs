using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Project.Conversion;

public sealed class LinkConverter : Converter<ITaskLink>
{
	private class TaskLink : ITaskLink
	{
		public string ProjectName { get; set; }

		public IDuration LagDuration { get; set; }

		public int? TaskId { get; set; }

		public TaskLinkType Type { get; set; }
	}

	private static readonly string FF = "LINK_ABBREV_FINISH_FINISH";

	private static readonly string FS = "LINK_ABBREV_FINISH_START";

	private static readonly string SF = "LINK_ABBREV_START_FINISH";

	private static readonly string SS = "LINK_ABBREV_START_START";

	private static readonly string PLUS = "LINK_PLUS";

	private static readonly string MINUS = "LINK_MINUS";

	private static string projectNameRegexPattern = "[^':\"<>/|?\\t.*;#]+";

	private static string dependecyRegexPattern = "^((<>\\\\)?({0})\\\\)?([0-9]+)({1}|{2}|{3}|{4})?(([\\\\{5}\\\\{6}])(.+))?$";

	private static string projNameFormatString = "{0}\\";

	private static string dependenyFormatString = "{0}{1}{2}{3}{4}";

	public LinkConverter(TextConverter textConverter, ResourceCache resCache)
		: base(textConverter, resCache)
	{
	}

	public override TextConversionStatus TryParseReturnStatus(string s, out ITaskLink created)
	{
		if (!TryParse(s, allowProjectName: true, out created))
		{
			return TextConversionStatus.ParseFailure;
		}
		return TextConversionStatus.Success;
	}

	public bool TryParse(string s, out ITaskLink created)
	{
		return TryParse(s, allowProjectName: true, out created);
	}

	public bool TryParse(string s, bool allowProjectName, out ITaskLink created)
	{
		created = null;
		bool result = false;
		if (string.IsNullOrEmpty(s))
		{
			result = true;
		}
		else
		{
			StringComparer comp = StringComparer.Create(base.TextConv.LocaleCulture, ignoreCase: true);
			Regex regex = new Regex(string.Format(CultureInfo.InvariantCulture, dependecyRegexPattern, projectNameRegexPattern, base.ResourceCache.GetString(FF, base.TextConv), base.ResourceCache.GetString(FS, base.TextConv), base.ResourceCache.GetString(SF, base.TextConv), base.ResourceCache.GetString(SS, base.TextConv), base.ResourceCache.GetString(PLUS, base.TextConv), base.ResourceCache.GetString(MINUS, base.TextConv)), (RegexOptions)(0x31 | (base.TextConv.LanguageCulture.TextInfo.IsRightToLeft ? 64 : 0)));
			Match match = regex.Match(s);
			if (match.Success && match.Groups[4].Success && (!match.Groups[1].Success || allowProjectName))
			{
				IDuration result2 = null;
				if (!match.Groups[6].Success || base.TextConv.Duration.TryParse(match.Groups[6].Value, allowPct: true, out result2))
				{
					created = new TaskLink
					{
						ProjectName = (match.Groups[1].Success ? match.Groups[3].Value : null),
						TaskId = int.Parse(match.Groups[4].Value, base.TextConv.LocaleCulture),
						Type = ((!match.Groups[5].Success) ? TaskLinkType.FinishStart : DependencyTypeFromAbbrievation(match.Groups[5].Value, comp)),
						LagDuration = (match.Groups[6].Success ? result2 : null)
					};
					result = true;
				}
			}
		}
		return result;
	}

	private TaskLinkType DependencyTypeFromAbbrievation(string abbr, StringComparer comp)
	{
		if (!comp.Equals(abbr, base.ResourceCache.GetString(SS, base.TextConv)))
		{
			if (!comp.Equals(abbr, base.ResourceCache.GetString(SF, base.TextConv)))
			{
				if (!comp.Equals(abbr, base.ResourceCache.GetString(FF, base.TextConv)))
				{
					return TaskLinkType.FinishStart;
				}
				return TaskLinkType.FinishFinish;
			}
			return TaskLinkType.StartFinish;
		}
		return TaskLinkType.StartStart;
	}

	private string GetDependencyTypeAbbrievation(ITaskLink t)
	{
		if (t.Type != TaskLinkType.StartStart)
		{
			if (t.Type != TaskLinkType.StartFinish)
			{
				if (t.Type != TaskLinkType.FinishFinish)
				{
					if (t.LagDuration == null)
					{
						return string.Empty;
					}
					return base.ResourceCache.GetString(FS, base.TextConv);
				}
				return base.ResourceCache.GetString(FF, base.TextConv);
			}
			return base.ResourceCache.GetString(SF, base.TextConv);
		}
		return base.ResourceCache.GetString(SS, base.TextConv);
	}

	public string Format(ITaskLink created, bool omitTaskId)
	{
		string text = ((created.ProjectName != null) ? string.Format(CultureInfo.InvariantCulture, projNameFormatString, new object[1] { created.ProjectName }) : string.Empty);
		return string.Format(CultureInfo.InvariantCulture, dependenyFormatString, text, (created.TaskId.HasValue && !omitTaskId) ? created.TaskId.Value.ToString(base.TextConv.LocaleCulture) : "{0}", GetDependencyTypeAbbrievation(created), (created.LagDuration != null && created.LagDuration.Value > 0) ? base.ResourceCache.GetString(PLUS, base.TextConv) : string.Empty, (created.LagDuration != null) ? base.TextConv.Duration.ToString(created.LagDuration) : string.Empty);
	}

	public override string Format(ITaskLink o, int formatType)
	{
		return Format(o, omitTaskId: false);
	}
}
