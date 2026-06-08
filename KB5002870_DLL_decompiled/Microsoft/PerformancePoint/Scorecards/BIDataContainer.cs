using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;

namespace Microsoft.PerformancePoint.Scorecards;

public class BIDataContainer
{
	private readonly WebPartContext _webPartContext;

	private readonly List<ParameterMessage> _parameterMessages = new List<ParameterMessage>();

	private readonly Dictionary<Guid, ParameterMapping> _parameterMappings = new Dictionary<Guid, ParameterMapping>();

	private readonly Dictionary<string, List<object>> _parameterValuesCollection = new Dictionary<string, List<object>>();

	public WebPartContext BIDataContainerWebPartContext => _webPartContext;

	public DictionaryWrapper<string, string> ClientViewState => _webPartContext.ClientViewState;

	public List<ParameterMessage> ParameterMessages => _parameterMessages;

	public Dictionary<string, List<object>> ParameterValuesCollection => _parameterValuesCollection;

	public DictionaryWrapper<string, List<string>> ProviderParameterSelections => _webPartContext.ProviderParameterSelections;

	public List<string> InUseProviderParameterNames => _webPartContext.InUseProviderParameterNames;

	public BIDataContainer()
		: this(new WebPartContext(), isOnlyApplyWebPartContext: true)
	{
	}

	public BIDataContainer(WebPartContext webPartContext)
		: this(webPartContext, isOnlyApplyWebPartContext: false)
	{
	}

	public BIDataContainer(WebPartContext webPartContext, bool isOnlyApplyWebPartContext)
	{
		_webPartContext = webPartContext;
		if (isOnlyApplyWebPartContext)
		{
			return;
		}
		foreach (BIData filterSelection in webPartContext.FilterSelections)
		{
			ParseFilterSelection(filterSelection);
		}
		foreach (BIData legacyFilterSelection in webPartContext.LegacyFilterSelections)
		{
			ParseFilterSelection(legacyFilterSelection);
		}
	}

	private void ParseFilterSelection(BIData data)
	{
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected O, but got Unknown
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected O, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		if (data.ProviderValues.Count == 0 || string.IsNullOrEmpty(data.ValuesColumnName))
		{
			return;
		}
		int num = -1;
		DataTable dataTable = new DataTable(data.ConsumerParameter);
		dataTable.Locale = CultureInfo.InvariantCulture;
		DataTable dataTable2 = dataTable;
		foreach (IDictionary<string, object> providerValue in data.ProviderValues)
		{
			if (num == -1)
			{
				num = providerValue.Keys.Count;
				foreach (string key in providerValue.Keys)
				{
					dataTable2.Columns.Add(key);
				}
			}
			if (providerValue.Keys.Count != num)
			{
				throw new BpmDevException("Column count doesn't match!");
			}
			DataRow dataRow = dataTable2.NewRow();
			foreach (DataColumn column in dataTable2.Columns)
			{
				dataRow[column] = providerValue[column.ColumnName];
			}
			dataTable2.Rows.Add(dataRow);
		}
		ParameterMessage val = new ParameterMessage();
		val.Values = dataTable2;
		((ParameterDefinition)val).KeyColumn = data.ValuesColumnName;
		val.MappingId = Guid.NewGuid();
		((ParameterDefinition)val).DisplayColumn = data.DisplayColumnName;
		val.DashboardItemId = Guid.Empty;
		ParameterMessage val2 = val;
		_parameterMessages.Add(val2);
		ParameterMapping val3 = new ParameterMapping();
		val3.Id = val2.MappingId;
		val3.EndPointUniqueName = data.ConsumerParameter;
		val3.SourceColumnName = data.ValuesColumnName;
		val3.DashboardItemId = Guid.Empty;
		val3.ParameterUniqueName = null;
		val3.PostFormula = null;
		ParameterMapping val4 = val3;
		_parameterMappings.Add(val4.Id, val4);
		if (!_parameterValuesCollection.ContainsKey(data.ConsumerParameter))
		{
			_parameterValuesCollection.Add(data.ConsumerParameter, new List<object>());
		}
		List<object> list = _parameterValuesCollection[data.ConsumerParameter];
		foreach (IDictionary<string, object> providerValue2 in data.ProviderValues)
		{
			list.Add(providerValue2[data.ValuesColumnName]);
		}
	}

	public ParameterMapping GetParameterMapping(Guid id)
	{
		if (id == Guid.Empty || _parameterMappings.ContainsKey(id))
		{
			return _parameterMappings[id];
		}
		return null;
	}

	public string CreateCacheKey()
	{
		if (_parameterMessages == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < _parameterMessages.Count; i++)
		{
			if (i != 0)
			{
				stringBuilder.Append('_');
			}
			ParameterMessage val = _parameterMessages[i];
			ParameterMapping parameterMapping = GetParameterMapping(val.MappingId);
			if (parameterMapping != null)
			{
				stringBuilder.Append(parameterMapping.EndPointUniqueName);
				stringBuilder.Append('_');
			}
			stringBuilder.Append(((ParameterDefinition)val).CreateCacheKey());
		}
		return stringBuilder.ToString();
	}

	public void ClearSelections()
	{
		_parameterValuesCollection.Clear();
		_parameterMessages.Clear();
		_parameterMappings.Clear();
	}
}
