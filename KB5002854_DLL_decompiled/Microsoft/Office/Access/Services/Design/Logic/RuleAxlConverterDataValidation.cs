using System;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Design.Tables;
using Microsoft.Office.Access.Services.Expressions;
using Microsoft.Office.Access.SharedClient.Logic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Logic;

internal class RuleAxlConverterDataValidation : RuleAxlConverter
{
	public RuleAxlConverterDataValidation(Rule rule)
		: base(rule)
	{
	}

	public override XElement GenerateAxl()
	{
		if (!RuleAxlConverter.TriggerHasConditions(m_rule.Trigger))
		{
			ULS.SendTraceTag(7479321u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Unexpected, "Data Validation with no condition.");
			throw new ArgumentException("Invalid condition for Data Validation rule.");
		}
		ConstraintInfo constraintInfo = new ConstraintInfo(m_rule);
		XElement axl = new XElement(TableDefinition.CheckConstraintElement, new XAttribute(TableDefinition.AxlCheckDataAttribute, constraintInfo.CheckData), (!string.IsNullOrEmpty(constraintInfo.ErrorMessage)) ? new XAttribute(TableDefinition.AxlMessageAttribute, constraintInfo.ErrorMessage) : null, new XAttribute(TableDefinition.AxlNameAttribute, constraintInfo.ConstraintName), new XElement(TableDefinition.AxlPropertyRefElement, new XAttribute(TableDefinition.NameAttribute, GetSourceField(0))));
		return AddTriggerConditionsToAxl(axl);
	}

	private XElement AddTriggerConditionsToAxl(XElement axl)
	{
		axl.Add(ExpressionAxlBuilder.CreateTopLevelExpressionElement(ExpressionAxlBuilder.NotCondition(BuildTriggerConditions())));
		return axl;
	}
}
