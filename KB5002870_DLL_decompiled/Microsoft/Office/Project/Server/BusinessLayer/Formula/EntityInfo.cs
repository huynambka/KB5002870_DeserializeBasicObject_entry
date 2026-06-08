using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class EntityInfo
{
	private string name;

	private readonly int id;

	private Dictionary<int, FieldInfo> fieldById;

	private Dictionary<string, FieldInfo> fieldByName;

	private Dictionary<int, int> formulaFieldIds;

	private Dictionary<int, RollupType> rollupType;

	private Dictionary<int, FieldType> fieldType;

	public IEnumerable<int> FormulaFields => formulaFieldIds.Values;

	public EntityInfo(string name, int id)
	{
		this.name = name;
		this.id = id;
		fieldById = new Dictionary<int, FieldInfo>();
		fieldByName = new Dictionary<string, FieldInfo>();
		formulaFieldIds = new Dictionary<int, int>();
		rollupType = new Dictionary<int, RollupType>();
		fieldType = new Dictionary<int, FieldType>();
	}

	public FieldInfo CreateFieldInfo(string name, int fieldId, Expression formula, FieldType fieldType)
	{
		FieldInfo fieldInfo = new FieldInfo(id, fieldId, name, formula);
		fieldById[fieldId] = fieldInfo;
		fieldByName[name] = fieldInfo;
		this.fieldType[fieldId] = fieldType;
		FormulaChanged(fieldId);
		return fieldInfo;
	}

	public FieldType FormulaFieldType(int fieldId)
	{
		if (fieldType.ContainsKey(fieldId))
		{
			return fieldType[fieldId];
		}
		return FieldType.Text;
	}

	public FieldInfo GetFieldInfo(int fieldId)
	{
		return fieldById[fieldId];
	}

	public int GetField(string name)
	{
		if (!fieldByName.ContainsKey(name))
		{
			return -1;
		}
		return fieldByName[name].FieldId;
	}

	public string GetFieldName(int fieldId)
	{
		return fieldById[fieldId].Name;
	}

	public RollupType GetRollupType(int fieldId)
	{
		if (rollupType.ContainsKey(fieldId))
		{
			return rollupType[fieldId];
		}
		return RollupType.None;
	}

	public void FormulaChanged(int fieldId)
	{
		if (fieldById[fieldId].HasFormula)
		{
			formulaFieldIds[fieldId] = fieldId;
		}
		else if (formulaFieldIds.ContainsKey(fieldId))
		{
			formulaFieldIds.Remove(fieldId);
		}
	}

	public override string ToString()
	{
		return "Name = " + name + " ID = " + id;
	}
}
