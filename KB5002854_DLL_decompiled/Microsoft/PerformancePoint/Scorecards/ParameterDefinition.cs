using System;
using System.Data;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class ParameterDefinition : ICloneable, IDiffable
{
	private DataTable displayValues;

	private string customDefinition;

	private string parameterUniqueName;

	private string parameterProviderId;

	private string displayName;

	private BeginPointEmitterType emitterType;

	private string keyColumn;

	private string parentKeyColumn;

	private string displayColumn;

	private string isDefaultColumn;

	private string defaultPostFormula;

	public string ParameterUniqueName
	{
		get
		{
			return parameterUniqueName;
		}
		set
		{
			parameterUniqueName = value;
		}
	}

	public DataTable DisplayValues
	{
		get
		{
			return displayValues;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			displayValues = value;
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

	public string CustomDefinition
	{
		get
		{
			return customDefinition;
		}
		set
		{
			customDefinition = value;
		}
	}

	public string ParameterProviderId
	{
		get
		{
			return parameterProviderId;
		}
		set
		{
			parameterProviderId = value;
		}
	}

	public string DisplayName
	{
		get
		{
			return displayName;
		}
		set
		{
			displayName = value;
		}
	}

	public BeginPointEmitterType EmitterType
	{
		get
		{
			return emitterType;
		}
		set
		{
			emitterType = value;
		}
	}

	public string KeyColumn
	{
		get
		{
			return keyColumn;
		}
		set
		{
			keyColumn = value;
		}
	}

	public string ParentKeyColumn
	{
		get
		{
			return parentKeyColumn;
		}
		set
		{
			parentKeyColumn = value;
		}
	}

	public string DisplayColumn
	{
		get
		{
			return displayColumn;
		}
		set
		{
			displayColumn = value;
		}
	}

	public string IsDefaultColumn
	{
		get
		{
			return isDefaultColumn;
		}
		set
		{
			isDefaultColumn = value;
		}
	}

	public string DefaultPostFormula
	{
		get
		{
			return defaultPostFormula;
		}
		set
		{
			defaultPostFormula = value;
		}
	}

	public ParameterDefinition()
	{
		keyColumn = Constants.DefaultKeyColumn;
		parentKeyColumn = Constants.DefaultParentKeyColumn;
		displayColumn = Constants.DefaultDisplayValueColumn;
		isDefaultColumn = Constants.DefaultIsDefaultColumn;
		defaultPostFormula = string.Empty;
	}

	public virtual object Clone()
	{
		ParameterDefinition parameterDefinition = new ParameterDefinition();
		parameterDefinition.CopyFrom(this);
		return parameterDefinition;
	}

	public virtual void CopyFrom(ParameterDefinition item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (item.displayValues != null)
		{
			displayValues = item.displayValues.Copy();
		}
		customDefinition = item.customDefinition;
		parameterUniqueName = item.parameterUniqueName;
		parameterProviderId = item.parameterProviderId;
		displayName = item.displayName;
		emitterType = item.emitterType;
		keyColumn = item.keyColumn;
		parentKeyColumn = item.parentKeyColumn;
		displayColumn = item.displayColumn;
		isDefaultColumn = item.isDefaultColumn;
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is ParameterDefinition parameterDefinition))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		Helper.CheckDiff(diffCollection, ClientResources.GetString("ParameterDefinition_ParameterUniqueName"), ParameterUniqueName, parameterDefinition.ParameterUniqueName);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("ParameterDefinition_CustomDefinition"), CustomDefinition, parameterDefinition.CustomDefinition);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("ParameterDefinition_ParameterProviderId"), ParameterProviderId, parameterDefinition.ParameterProviderId);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("ParameterDefinition_DisplayName"), DisplayName, parameterDefinition.DisplayName);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("ParameterDefinition_EmitterType"), EmitterType, parameterDefinition.EmitterType);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("ParameterDefinition_KeyColumn"), KeyColumn, parameterDefinition.KeyColumn);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("ParameterDefinition_ParentKeyColumn"), ParentKeyColumn, parameterDefinition.ParentKeyColumn);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("ParameterDefinition_DisplayColumn"), DisplayColumn, parameterDefinition.DisplayColumn);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("ParameterDefinition_IsDefaultColumn"), IsDefaultColumn, parameterDefinition.IsDefaultColumn);
		if (displayValues != null)
		{
			if (parameterDefinition.DisplayValues == null || displayValues.Columns.Count != parameterDefinition.displayValues.Columns.Count)
			{
				diffCollection.Add(new Diff(ClientResources.GetString("ParameterDefinition_DisplayValues"), ClientResources.GetString("NewValue"), displayValues.TableName));
			}
			else
			{
				foreach (DataColumn column in displayValues.Columns)
				{
					if (!parameterDefinition.DisplayValues.Columns.Contains(column.ColumnName))
					{
						diffCollection.Add(new Diff(ClientResources.GetString("ParameterDefinition_DisplayValues"), ClientResources.GetString("NewValue"), column.ColumnName));
						break;
					}
				}
			}
		}
		return diffCollection;
	}

	public virtual string CreateCacheKey()
	{
		return customDefinition + "_" + displayName + "_" + defaultPostFormula;
	}
}
