using System;
using System.Data;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class ParameterMapping : ICloneable, IDiffable
{
	private string endPointUniqueName;

	private Guid id;

	private string sourceColumnName = string.Empty;

	private Guid dashboardItemId;

	private string parameterUniqueName;

	private string postFormula;

	private DataTable conditionalData;

	private bool isConditionalDataEnabled;

	private bool _isDefaultVisibility;

	[XmlAttribute]
	public string EndPointUniqueName
	{
		get
		{
			return endPointUniqueName;
		}
		set
		{
			endPointUniqueName = value;
		}
	}

	[XmlAttribute]
	public Guid Id
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
		}
	}

	[XmlAttribute]
	public string SourceColumnName
	{
		get
		{
			return sourceColumnName;
		}
		set
		{
			sourceColumnName = value;
		}
	}

	[XmlAttribute]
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

	[XmlAttribute]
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

	[XmlAttribute]
	public string PostFormula
	{
		get
		{
			return postFormula;
		}
		set
		{
			postFormula = value;
		}
	}

	public DataTable ConditionalData
	{
		get
		{
			return conditionalData;
		}
		set
		{
			conditionalData = value;
		}
	}

	[XmlAttribute]
	public bool IsConditionalDataEnabled
	{
		get
		{
			return isConditionalDataEnabled;
		}
		set
		{
			isConditionalDataEnabled = value;
		}
	}

	[XmlAttribute]
	public bool IsDefaultVisibility
	{
		get
		{
			return _isDefaultVisibility;
		}
		set
		{
			_isDefaultVisibility = value;
		}
	}

	public object Clone()
	{
		ParameterMapping parameterMapping = new ParameterMapping();
		parameterMapping.Id = Id;
		parameterMapping.EndPointUniqueName = EndPointUniqueName;
		parameterMapping.SourceColumnName = SourceColumnName;
		parameterMapping.DashboardItemId = DashboardItemId;
		parameterMapping.ParameterUniqueName = ParameterUniqueName;
		parameterMapping.PostFormula = PostFormula;
		if (conditionalData != null)
		{
			parameterMapping.ConditionalData = ConditionalData.Copy();
		}
		parameterMapping.IsConditionalDataEnabled = IsConditionalDataEnabled;
		parameterMapping.IsDefaultVisibility = IsDefaultVisibility;
		return parameterMapping;
	}

	public DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is ParameterMapping parameterMapping))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		Helper.CheckDiff(diffCollection, ClientResources.GetString("ParameterMapping_EndPointUniqueName"), EndPointUniqueName, parameterMapping.EndPointUniqueName);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("ParameterMapping_Id"), Id, parameterMapping.Id);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("ParameterMapping_SourceColumnName"), SourceColumnName, parameterMapping.SourceColumnName);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("ParameterMapping_DashboardItemId"), DashboardItemId, parameterMapping.DashboardItemId);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("ParameterMapping_ParameterUniqueName"), ParameterUniqueName, parameterMapping.ParameterUniqueName);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("ParameterMapping_PostFormula"), PostFormula, parameterMapping.PostFormula);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("ParameterMapping_IsConditionalDataEnabled"), IsConditionalDataEnabled, parameterMapping.IsConditionalDataEnabled);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("ParameterMapping_IsDefaultVisibility"), IsDefaultVisibility, parameterMapping.IsDefaultVisibility);
		return diffCollection;
	}

	public string CreateCacheKey()
	{
		return SourceColumnName + '_' + PostFormula;
	}
}
