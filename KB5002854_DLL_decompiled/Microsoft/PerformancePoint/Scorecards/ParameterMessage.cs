using System;
using System.Data;
using System.Text;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class ParameterMessage : ParameterDefinition
{
	private Guid mappingId;

	private Guid dashboardItemId;

	private DataTable values;

	public Guid MappingId
	{
		get
		{
			return mappingId;
		}
		set
		{
			mappingId = value;
		}
	}

	public Guid DashboardItemId
	{
		get
		{
			return dashboardItemId;
		}
		set
		{
			dashboardItemId = value;
		}
	}

	public DataTable Values
	{
		get
		{
			return values;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			values = value;
			if (value.DataSet == null)
			{
				DataSet dataSet = new DataSet();
				dataSet.Locale = value.Locale;
				dataSet.CaseSensitive = value.CaseSensitive;
				dataSet.Namespace = value.Namespace;
				dataSet.RemotingFormat = value.RemotingFormat;
				dataSet.Tables.Add(value);
			}
		}
	}

	public override object Clone()
	{
		ParameterMessage parameterMessage = new ParameterMessage();
		parameterMessage.CopyFrom(this);
		return parameterMessage;
	}

	public virtual void CopyFrom(ParameterMessage item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		base.CopyFrom(item);
		if (item.values != null)
		{
			values = item.values.Copy();
		}
		mappingId = item.mappingId;
		dashboardItemId = item.dashboardItemId;
	}

	public override DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is ParameterMessage parameterMessage))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = base.Diff(oldValue);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("ParameterMessage_MappingId"), MappingId.ToString(), parameterMessage.MappingId.ToString());
		Helper.CheckDiff(diffCollection, ClientResources.GetString("ParameterMessage_DashboardItemId"), DashboardItemId.ToString(), parameterMessage.DashboardItemId.ToString());
		return diffCollection;
	}

	public override string CreateCacheKey()
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < Values.Rows.Count; i++)
		{
			if (i != 0)
			{
				stringBuilder.Append('_');
			}
			DataRow dataRow = Values.Rows[i];
			if (dataRow.Table.Columns.Contains(Constants.IsCalculatedMemberColumn) && string.Equals(dataRow[Constants.IsCalculatedMemberColumn] as string, "true", StringComparison.OrdinalIgnoreCase) && dataRow[Constants.CalculatedMemberExpressionColumn] is string value)
			{
				stringBuilder.Append(value);
			}
			string value2 = Values.Rows[i][base.KeyColumn].ToString();
			stringBuilder.Append(value2);
		}
		return stringBuilder.ToString();
	}
}
