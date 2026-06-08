using System;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.Office.Project.Server.HealthRules;

public class ProjectSiteRepairableHealthResult
{
	public ProjectSiteHealthRuleName RuleName { get; private set; }

	public DateTime TimeStamp { get; private set; }

	public string Message { get; private set; }

	public SPHealthRepairStatus Status { get; private set; }

	public ProjectSiteRepairableHealthResult(ProjectSiteHealthRuleName ruleName, SPHealthRepairStatus status, string message)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		RuleName = ruleName;
		Status = status;
		TimeStamp = DateTime.UtcNow;
		Message = message;
	}

	public override string ToString()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\nProjectSiteRepairHealthResult Status={0}", new object[1] { Status });
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " RuleName=\"{0}\"", new object[1] { RuleName });
		if (!string.IsNullOrWhiteSpace(Message))
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " Message=\"{0}\"", new object[1] { Message });
		}
		return stringBuilder.ToString();
	}
}
