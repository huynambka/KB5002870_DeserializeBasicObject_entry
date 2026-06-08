using System.Collections;
using Microsoft.Office.Project.Server.DataAccessLayer;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class SingleEntity
{
	public EntityInfo[] Info;

	public Hashtable Names;

	internal TableInfo TableInfo;

	private string _tableName;

	private string[] _tableKeys;

	private void CreateTableInfo()
	{
		int num = 0;
		for (int i = 0; i < Info.Length; i++)
		{
			if (Info[i].ValidationType != ValidationType.GeneralIgnoreColumn)
			{
				num++;
			}
		}
		string[] array = new string[num];
		ValidationType[] array2 = new ValidationType[num];
		num = 0;
		for (int j = 0; j < Info.Length; j++)
		{
			if (Info[j].ValidationType != ValidationType.GeneralIgnoreColumn)
			{
				array[num] = Info[j].ColumnName;
				array2[num] = Info[j].ValidationType;
				num++;
			}
		}
		TableInfo = new TableInfo(_tableName, array, array2, _tableKeys);
	}

	public SingleEntity(EntityInfo[] info, string tableName, string[] tableKeys)
	{
		Info = info;
		_tableName = tableName;
		_tableKeys = tableKeys;
		Names = new Hashtable();
		for (int i = 0; i < info.Length; i++)
		{
			Names[Info[i].ColumnName] = i;
		}
		CreateTableInfo();
	}
}
