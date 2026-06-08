namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal struct FieldInfo
{
	private readonly int entityId;

	private readonly string name;

	private readonly int fieldId;

	private Expression formula;

	public int EntityId => entityId;

	public string Name => name;

	public int FieldId => fieldId;

	public Expression Formula => formula;

	public bool HasFormula => formula != null;

	public void AttachFormula(Expression formula)
	{
		this.formula = formula;
	}

	public FieldInfo(int entityId, int id, Expression formula)
		: this(entityId, id, null, formula)
	{
	}

	public FieldInfo(int entityId, int id, string name, Expression formula)
	{
		this.entityId = entityId;
		this.name = name;
		fieldId = id;
		this.formula = formula;
	}

	public override string ToString()
	{
		return (string.IsNullOrEmpty(name) ? "" : ("Name = " + name)) + " ID = " + fieldId + ", Entity = " + entityId + (HasFormula ? (", Formula = " + formula.ToString()) : "");
	}

	public static bool operator ==(FieldInfo field1, FieldInfo field2)
	{
		return field1.Equals(field2);
	}

	public static bool operator !=(FieldInfo field1, FieldInfo field2)
	{
		return !field1.Equals(field2);
	}

	public override bool Equals(object obj)
	{
		if (obj != null && obj is FieldInfo)
		{
			return Equals((FieldInfo)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return 101 * entityId.GetHashCode() + fieldId.GetHashCode();
	}

	public int CompareTo(FieldInfo fieldInfo)
	{
		int num = entityId.CompareTo(fieldInfo.entityId);
		if (num != 0)
		{
			return num;
		}
		return fieldId.CompareTo(fieldInfo.fieldId);
	}

	public bool Equals(FieldInfo fieldInfo)
	{
		if (entityId == fieldInfo.entityId)
		{
			return fieldId == fieldInfo.fieldId;
		}
		return false;
	}
}
