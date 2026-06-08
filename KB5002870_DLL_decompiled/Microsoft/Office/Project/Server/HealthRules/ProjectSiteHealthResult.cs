using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Administration.SiteHealth;

namespace Microsoft.Office.Project.Server.HealthRules;

public class ProjectSiteHealthResult
{
	public ProjectSiteHealthRuleName RuleName { get; private set; }

	public DateTime TimeStamp { get; private set; }

	public string Message { get; private set; }

	public SPSiteHealthStatusType Status { get; private set; }

	public IEnumerable<object> Results { get; private set; }

	public ProjectSiteHealthResult(ProjectSiteHealthRuleName ruleName, SPSiteHealthStatusType status, string message)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		RuleName = ruleName;
		Status = status;
		TimeStamp = DateTime.UtcNow;
		Message = message;
	}

	public ProjectSiteHealthResult(ProjectSiteHealthRuleName ruleName, SPSiteHealthStatusType status, string message, IEnumerable<object> results)
		: this(ruleName, status, message)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Results = results;
	}

	public override string ToString()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\nProjectSiteHealthResult Status={0}", new object[1] { Status });
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " RuleName=\"{0}\"", new object[1] { RuleName });
		if (!string.IsNullOrWhiteSpace(Message))
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " Message=\"{0}\"", new object[1] { Message });
		}
		return stringBuilder.ToString();
	}
}
