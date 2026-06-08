using System;

namespace Microsoft.SharePoint.Linq.Rules;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
internal sealed class QueryEfficiencyAttribute : Attribute
{
	public ParameterPattern ParameterPattern { get; set; }

	public Source SourceType { get; set; }

	public ClientRows ClientRows { get; set; }

	public ServerRows ServerRows { get; set; }

	public bool HasQuery { get; set; }

	public bool HasDataContext { get; set; }

	public bool HasList { get; set; }
}
