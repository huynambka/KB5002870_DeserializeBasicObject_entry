using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
[XmlRoot("ConnectionData2")]
public class ConnectionData
{
	private RepositoryLocation scorecardLocation;

	private Guid configuredViewId;

	private MemberCollection rowSlices;

	private MemberCollection columnSlices;

	private MemberCollection pageFilters;

	private string rowPath;

	private string columnPath;

	private RepositoryLocation selectedKpiLocation;

	private Guid selectedKpiMeasureId;

	private int selectedRowId = -1;

	private int selectedColumnId = -1;

	private string actualValue;

	private decimal score;

	private decimal targetValue;

	private string varianceText;

	private int inBand = -1;

	private AnnotationCommentCollection comments;

	private ScorecardNodeTypes rowType;

	private ScorecardNodeTypes columnType;

	private string propertyDisplayValue;

	private bool isTrend;

	private bool isAggregation;

	private bool isColumnHeader;

	private bool isRowHeader;

	private string aggregationDisplayName;

	[XmlAttribute]
	public string PropertyDisplayValue
	{
		get
		{
			return propertyDisplayValue;
		}
		set
		{
			propertyDisplayValue = value;
		}
	}

	[XmlElement]
	public RepositoryLocation ScorecardLocation
	{
		get
		{
			return scorecardLocation;
		}
		set
		{
			scorecardLocation = ((value == null) ? new RepositoryLocation() : value.Clone());
		}
	}

	public bool IsTrend
	{
		get
		{
			return isTrend;
		}
		set
		{
			isTrend = value;
		}
	}

	public bool IsAggregation
	{
		get
		{
			return isAggregation;
		}
		set
		{
			isAggregation = value;
		}
	}

	public bool IsColumnHeader
	{
		get
		{
			return isColumnHeader;
		}
		set
		{
			isColumnHeader = value;
		}
	}

	public bool IsRowHeader
	{
		get
		{
			return isRowHeader;
		}
		set
		{
			isRowHeader = value;
		}
	}

	public string AggregationDisplayName
	{
		get
		{
			return aggregationDisplayName;
		}
		set
		{
			aggregationDisplayName = value;
		}
	}

	public string RowPath
	{
		get
		{
			return rowPath;
		}
		set
		{
			rowPath = value;
		}
	}

	public string ColumnPath
	{
		get
		{
			return columnPath;
		}
		set
		{
			columnPath = value;
		}
	}

	[XmlAttribute]
	public string ActualValue
	{
		get
		{
			return actualValue;
		}
		set
		{
			actualValue = value;
		}
	}

	[XmlAttribute]
	public decimal Score
	{
		get
		{
			return score;
		}
		set
		{
			score = value;
		}
	}

	[XmlAttribute]
	public decimal TargetValue
	{
		get
		{
			return targetValue;
		}
		set
		{
			targetValue = value;
		}
	}

	[XmlAttribute]
	public string VarianceText
	{
		get
		{
			return varianceText;
		}
		set
		{
			varianceText = value;
		}
	}

	[XmlAttribute]
	public int InBand
	{
		get
		{
			return inBand;
		}
		set
		{
			inBand = value;
		}
	}

	[XmlArray]
	public AnnotationCommentCollection Comments
	{
		get
		{
			return comments;
		}
		set
		{
			comments = value;
		}
	}

	[XmlAttribute]
	public Guid ConfiguredViewId
	{
		get
		{
			return configuredViewId;
		}
		set
		{
			configuredViewId = value;
		}
	}

	[XmlArray]
	public MemberCollection RowSlices
	{
		get
		{
			return rowSlices;
		}
		set
		{
			rowSlices = value;
		}
	}

	[XmlArray]
	public MemberCollection ColumnSlices
	{
		get
		{
			return columnSlices;
		}
		set
		{
			columnSlices = value;
		}
	}

	[XmlArray]
	public MemberCollection PageFilters
	{
		get
		{
			return pageFilters;
		}
		set
		{
			pageFilters = value;
		}
	}

	[XmlElement]
	public RepositoryLocation SelectedKpiLocation
	{
		get
		{
			return selectedKpiLocation;
		}
		set
		{
			selectedKpiLocation = ((value == null) ? new RepositoryLocation() : value.Clone());
		}
	}

	[XmlAttribute]
	public Guid SelectedKpiMeasureId
	{
		get
		{
			return selectedKpiMeasureId;
		}
		set
		{
			selectedKpiMeasureId = value;
		}
	}

	[XmlAttribute]
	public int SelectedRowId
	{
		get
		{
			return selectedRowId;
		}
		set
		{
			selectedRowId = value;
		}
	}

	[XmlAttribute]
	public int SelectedColumnId
	{
		get
		{
			return selectedColumnId;
		}
		set
		{
			selectedColumnId = value;
		}
	}

	[XmlAttribute]
	public ScorecardNodeTypes RowType
	{
		get
		{
			return rowType;
		}
		set
		{
			rowType = value;
		}
	}

	[XmlAttribute]
	public ScorecardNodeTypes ColumnType
	{
		get
		{
			return columnType;
		}
		set
		{
			columnType = value;
		}
	}

	public bool HasRowOrColumnType(ScorecardNodeTypes type)
	{
		if (rowType != type)
		{
			return columnType == type;
		}
		return true;
	}

	public ConnectionData()
	{
		Comments = new AnnotationCommentCollection();
		ColumnSlices = new MemberCollection();
		RowSlices = new MemberCollection();
		PageFilters = new MemberCollection();
	}
}
