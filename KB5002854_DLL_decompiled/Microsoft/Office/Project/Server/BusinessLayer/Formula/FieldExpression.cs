using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class FieldExpression : Expression
{
	private FieldInfo fieldInfo;

	public FieldInfo FieldInfo => fieldInfo;

	public override string Name => fieldInfo.Name;

	public FieldExpression(string name, int entityId, int fieldId)
		: base(ExpressionType.FieldExpression)
	{
		expressionType = ExpressionType.FieldExpression;
		fieldInfo = new FieldInfo(entityId, fieldId, name, this);
		InitDependentFields(new FieldExpression[1] { this });
	}

	public void UpdateFieldInfo(FieldInfo newFieldInfo)
	{
		fieldInfo = newFieldInfo;
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		return context.GetData(fieldInfo.EntityId, nodeId, fieldInfo.FieldId);
	}

	public override string ToString()
	{
		return "[" + Name + "]";
	}
}
