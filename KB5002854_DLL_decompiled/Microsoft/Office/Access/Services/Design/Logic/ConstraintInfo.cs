using System;
using System.Globalization;
using Microsoft.Office.Access.SharedClient.Logic;

namespace Microsoft.Office.Access.Services.Design.Logic;

internal struct ConstraintInfo
{
	public string ConstraintName;

	public string ErrorMessage;

	public bool CheckData;

	public ConstraintInfo(Rule rule)
	{
		string text = (string)rule.Trigger.ParameterValues[0].Value;
		ConstraintName = string.Format(CultureInfo.InvariantCulture, "{0}_{1}_{2}", new object[3] { "CK", text, rule.Id });
		ErrorMessage = ((rule.Action.ParameterValues.Length > 0) ? Convert.ToString(rule.Action.ParameterValues[0].Value, CultureInfo.InvariantCulture) : "");
		CheckData = false;
	}
}
