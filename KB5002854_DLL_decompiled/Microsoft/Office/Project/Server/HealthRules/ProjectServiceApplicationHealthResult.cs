using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Microsoft.Office.Project.Server.HealthRules;

public class ProjectServiceApplicationHealthResult
{
	public ProjectServiceApplicationHealthRuleName RuleName { get; private set; }

	public DateTime TimeStamp { get; private set; }

	public string Message { get; private set; }

	public IEnumerable<object> Results { get; private set; }

	public ProjectServiceApplicationHealthResultStatus Status { get; private set; }

	public ProjectServiceApplicationHealthResult(ProjectServiceApplicationHealthRuleName ruleName, ProjectServiceApplicationHealthResultStatus status, string message, IEnumerable<object> results)
	{
		RuleName = ruleName;
		TimeStamp = DateTime.UtcNow;
		Message = message;
		Results = results;
		Status = status;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " RuleName=\"{0}\"", new object[1] { RuleName });
		if (!string.IsNullOrWhiteSpace(Message))
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " Message=\"{0}\"", new object[1] { Message });
		}
		return stringBuilder.ToString();
	}
}
