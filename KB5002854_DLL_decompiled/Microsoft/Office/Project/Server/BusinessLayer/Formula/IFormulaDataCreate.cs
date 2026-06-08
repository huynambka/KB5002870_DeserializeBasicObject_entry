namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal interface IFormulaDataCreate
{
	void RegisterEntity(string name, int entityId);

	void CreateField(string name, int entityId, int fieldId);

	void CreateField(string name, int entityId, int fieldId, Expression formula, FieldType fieldType);

	FieldExpression CreateFieldExpression(int entityId, int fieldId);
}
