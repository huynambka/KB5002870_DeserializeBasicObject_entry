using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Data;
using System.Text;

namespace Microsoft.PerformancePoint.Scorecards;

public class ParameterContainer
{
	private RepositoryLocation dataSourceLocation = new RepositoryLocation();

	private readonly MemberCollection pageFilters = new MemberCollection();

	private readonly List<MemberTransform> memberTransforms = new List<MemberTransform>();

	private string pageFiltersStr = string.Empty;

	private readonly NameValueCollection friendlyParameters = new NameValueCollection();

	private readonly BIDataContainer bidataContainer;

	private string timeIntelligenceFormula = string.Empty;

	private string timeIntelligenceCurrentTime = string.Empty;

	public NameValueCollection FriendlyParameters => friendlyParameters;

	public RepositoryLocation DataSourceLocation
	{
		get
		{
			return dataSourceLocation;
		}
		set
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			dataSourceLocation = (RepositoryLocation)((value != null) ? ((object)value.Clone()) : ((object)new RepositoryLocation()));
		}
	}

	public MemberCollection PageFilters => pageFilters;

	public List<MemberTransform> MemberTransforms => memberTransforms;

	public string PageFiltersString
	{
		get
		{
			pageFiltersStr = ((pageFilters == null || ((Collection<Member>)(object)pageFilters).Count == 0) ? string.Empty : XmlUtils.SerializeToString(XmlUtils.MemberCollectionSerializer, pageFilters));
			return pageFiltersStr;
		}
	}

	public string TimeIntelligenceCurrentTime
	{
		get
		{
			return timeIntelligenceCurrentTime;
		}
		set
		{
			timeIntelligenceCurrentTime = value;
		}
	}

	public string TimeIntelligenceFormula
	{
		get
		{
			return timeIntelligenceFormula;
		}
		set
		{
			timeIntelligenceFormula = value;
		}
	}

	public ParameterContainer(RepositoryLocation dataSourceLocation, BIDataContainer passedBIDataContainer)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		this.dataSourceLocation = dataSourceLocation;
		bidataContainer = passedBIDataContainer;
		Dictionary<string, List<object>> dictionary = new Dictionary<string, List<object>>();
		foreach (ParameterMessage parameterMessage in bidataContainer.ParameterMessages)
		{
			ParameterMapping parameterMapping = bidataContainer.GetParameterMapping(parameterMessage.MappingId);
			if (parameterMapping == null || parameterMessage.Values == null || parameterMessage.Values.Rows.Count <= 0 || !parameterMessage.Values.Columns.Contains(parameterMapping.SourceColumnName) || parameterMessage.Values.Rows[0][parameterMapping.SourceColumnName] is DBNull || string.IsNullOrEmpty((string)parameterMessage.Values.Rows[0][parameterMapping.SourceColumnName]) || !((string)parameterMessage.Values.Rows[0][parameterMapping.SourceColumnName] != "undefined"))
			{
				continue;
			}
			List<object> valuesFromMessage = GetValuesFromMessage(this.dataSourceLocation, parameterMessage, parameterMapping, parameterMessage.Values);
			string endPointUniqueName = parameterMapping.EndPointUniqueName;
			if (endPointUniqueName == Constants.EndPoint_Row || endPointUniqueName == Constants.EndPoint_Column || endPointUniqueName == Constants.EndPoint_Page || endPointUniqueName.StartsWith(Constants.EndPoint_Hierarchy, StringComparison.Ordinal))
			{
				if (valuesFromMessage != null)
				{
					if (!dictionary.ContainsKey(endPointUniqueName))
					{
						dictionary.Add(endPointUniqueName, new List<object>());
					}
					dictionary[endPointUniqueName].AddRange(valuesFromMessage);
					BuildFriendlyParameters(parameterMessage, valuesFromMessage);
				}
			}
			else if (endPointUniqueName == Constants.EndPoint_TIFormula)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (object item in valuesFromMessage)
				{
					if (!(item is string text))
					{
						continue;
					}
					string[] separator = new string[1] { Constants.InnerDelimiter };
					string[] array = text.Split(separator, StringSplitOptions.RemoveEmptyEntries);
					if (array.Length > 0)
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append(',');
						}
						stringBuilder.Append(array[0]);
						if (string.IsNullOrEmpty(TimeIntelligenceCurrentTime) && array.Length > 1)
						{
							TimeIntelligenceCurrentTime = array[1];
						}
					}
				}
				if (stringBuilder.Length > 0)
				{
					TimeIntelligenceFormula = stringBuilder.ToString();
				}
			}
			else if (endPointUniqueName == Constants.EndPoint_TICurrentDateTime && valuesFromMessage.Count > 0)
			{
				TimeIntelligenceCurrentTime = valuesFromMessage[0].ToString();
			}
		}
		if (dictionary.ContainsKey(Constants.EndPoint_Page))
		{
			pageFilters = MergeFilters(dictionary[Constants.EndPoint_Page]);
		}
		BuildMemberTransforms(dictionary);
	}

	private void BuildMemberTransforms(Dictionary<string, List<object>> endPointsDict)
	{
		if (endPointsDict.ContainsKey(Constants.EndPoint_Row))
		{
			memberTransforms.Add(BuildRowMemberTransform(endPointsDict));
		}
		if (endPointsDict.ContainsKey(Constants.EndPoint_Column))
		{
			memberTransforms.Add(BuildColumnMemberTransform(endPointsDict));
		}
		foreach (string key in endPointsDict.Keys)
		{
			if (key.StartsWith(Constants.EndPoint_Hierarchy, StringComparison.Ordinal))
			{
				memberTransforms.Add(BuildHierarchyMemberTransform(key, endPointsDict));
			}
		}
	}

	private MemberTransform BuildRowMemberTransform(Dictionary<string, List<object>> endPointsDict)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		MemberCollection val = MergeFilters(endPointsDict[Constants.EndPoint_Row]);
		MemberTransform val2 = new MemberTransform();
		val2.CustomData = val.SerializeToXml();
		val2.Type = (MemberTransformType)0;
		val2.Operation = (MemberTransformOperation)0;
		return val2;
	}

	private MemberTransform BuildColumnMemberTransform(Dictionary<string, List<object>> endPointsDict)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		MemberCollection val = MergeFilters(endPointsDict[Constants.EndPoint_Column]);
		MemberTransform val2 = new MemberTransform();
		val2.CustomData = val.SerializeToXml();
		val2.Type = (MemberTransformType)1;
		val2.Operation = (MemberTransformOperation)0;
		return val2;
	}

	private MemberTransform BuildHierarchyMemberTransform(string endPointName, Dictionary<string, List<object>> endPointsDict)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		string[] array = endPointName.Substring(endPointName.LastIndexOf('_') + 1).Split('-');
		MemberCollection val = MergeFilters(endPointsDict[endPointName]);
		MemberTransform val2 = new MemberTransform();
		val2.GroupId = array[0];
		val2.CustomData = val.SerializeToXml();
		val2.Operation = (MemberTransformOperation)0;
		if (array[1].Equals("C", StringComparison.OrdinalIgnoreCase))
		{
			val2.Type = (MemberTransformType)1;
		}
		else
		{
			val2.Type = (MemberTransformType)0;
		}
		return val2;
	}

	private void BuildFriendlyParameters(ParameterMessage paramMessage, List<object> paramMessageValues)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		foreach (MemberCollection paramMessageValue in paramMessageValues)
		{
			MemberCollection val = paramMessageValue;
			foreach (Member item in (Collection<Member>)(object)val)
			{
				string text = ((ParameterDefinition)paramMessage).DisplayName;
				if (string.IsNullOrEmpty(text))
				{
					text = item.LevelName;
				}
				friendlyParameters.Add(text, item.DisplayName);
			}
		}
	}

	internal List<object> GetValuesFromMessage(RepositoryLocation dataSourceLocation, ParameterMessage paramMessage, ParameterMapping paramMapping, DataTable valuesDataTable)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		List<object> list = new List<object>();
		string endPointUniqueName = paramMapping.EndPointUniqueName;
		if (endPointUniqueName == Constants.EndPoint_Page || endPointUniqueName == Constants.EndPoint_Row || endPointUniqueName == Constants.EndPoint_Column || endPointUniqueName.StartsWith(Constants.EndPoint_Hierarchy, StringComparison.Ordinal))
		{
			MemberCollection val = new MemberCollection();
			for (int i = 0; i < valuesDataTable.Rows.Count; i++)
			{
				DataRow dataRow = valuesDataTable.Rows[i];
				Member val2 = new Member();
				if (valuesDataTable.Columns.Contains(Constants.IsCalculatedMemberColumn) && bool.Parse(dataRow[Constants.IsCalculatedMemberColumn] as string))
				{
					val2 = (Member)new CalculatedMember();
					if (valuesDataTable.Columns.Contains(Constants.CalculatedMemberExpressionColumn))
					{
						((CalculatedMember)val2).Expression = dataRow[Constants.CalculatedMemberExpressionColumn] as string;
					}
				}
				if (valuesDataTable.Columns.Contains(Constants.MemberLevelUniqueNameColumn))
				{
					val2.LevelName = dataRow[Constants.MemberLevelUniqueNameColumn] as string;
				}
				if (valuesDataTable.Columns.Contains(Constants.MemberDimensionUniqueNameColumn))
				{
					val2.DimensionUniqueName = dataRow[Constants.MemberDimensionUniqueNameColumn] as string;
				}
				val2.UniqueName = dataRow[paramMapping.SourceColumnName] as string;
				if (valuesDataTable.Columns.Contains(((ParameterDefinition)paramMessage).DisplayColumn))
				{
					val2.Caption = dataRow[((ParameterDefinition)paramMessage).DisplayColumn] as string;
				}
				((Collection<Member>)(object)val).Add(val2);
			}
			list.Add(val);
		}
		else if (endPointUniqueName == Constants.EndPoint_TICurrentDateTime.ToString())
		{
			if (valuesDataTable.Rows.Count > 0)
			{
				list.Add(valuesDataTable.Rows[0][paramMapping.SourceColumnName] as string);
			}
		}
		else
		{
			foreach (DataRow row in valuesDataTable.Rows)
			{
				list.Add(row[paramMapping.SourceColumnName]);
			}
		}
		return list;
	}

	internal MemberCollection MergeFilters(List<object> filterColl)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MemberCollection val = new MemberCollection();
		foreach (object item in filterColl)
		{
			MemberCollection val2 = (MemberCollection)((item is MemberCollection) ? item : null);
			if (val2 != null)
			{
				val.AddRange((ICollection<Member>)val2);
			}
		}
		return val;
	}
}
