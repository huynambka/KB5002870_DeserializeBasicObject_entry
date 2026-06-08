using System;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class Kpi : IMetadataObject
{
	private DataRow kpiRow;

	private CubeDef parentCube;

	private AdomdConnection connection;

	private PropertyCollection propertiesCollection;

	private string catalog;

	private string sessionId;

	private int hashCode;

	private bool hashCodeCalculated;

	internal static string kpiNameColumn = "KPI_NAME";

	private static string descriptionColumn = "KPI_DESCRIPTION";

	private static string displayFolderColumn = "KPI_DISPLAY_FOLDER";

	private static string trendGraphicColumn = "KPI_TREND_GRAPHIC";

	private static string statusGraphicColumn = "KPI_STATUS_GRAPHIC";

	private static string parentKpiNameColumn = "KPI_PARENT_KPI_NAME";

	internal static string kpiCaptionColumn = "KPI_CAPTION";

	public string Name => AdomdUtils.GetProperty(kpiRow, kpiNameColumn).ToString();

	public string Description => AdomdUtils.GetProperty(kpiRow, descriptionColumn).ToString();

	public string DisplayFolder => AdomdUtils.GetProperty(kpiRow, displayFolderColumn).ToString();

	public string TrendGraphic => AdomdUtils.GetProperty(kpiRow, trendGraphicColumn).ToString();

	public string StatusGraphic => AdomdUtils.GetProperty(kpiRow, statusGraphicColumn).ToString();

	public string Caption => AdomdUtils.GetProperty(kpiRow, kpiCaptionColumn).ToString();

	public Kpi ParentKpi
	{
		get
		{
			string text = null;
			if (kpiRow.Table.Columns.Contains(parentKpiNameColumn))
			{
				text = AdomdUtils.GetProperty(kpiRow, parentKpiNameColumn) as string;
			}
			if (text == null || text.Length == 0)
			{
				return null;
			}
			return ParentCube.InternalGetSchemaObject(SchemaObjectType.ObjectTypeKpi, text) as Kpi;
		}
	}

	public CubeDef ParentCube => parentCube;

	public PropertyCollection Properties
	{
		get
		{
			if (propertiesCollection == null)
			{
				propertiesCollection = new PropertyCollection(kpiRow, this);
			}
			return propertiesCollection;
		}
	}

	AdomdConnection IMetadataObject.Connection => connection;

	string IMetadataObject.Catalog => catalog;

	string IMetadataObject.SessionId => sessionId;

	string IMetadataObject.CubeName => ParentCube.Name;

	string IMetadataObject.UniqueName => Name;

	Type IMetadataObject.Type => typeof(Kpi);

	internal Kpi(AdomdConnection connection, DataRow kpiRow, CubeDef parentCube, string catalog, string sessionId)
	{
		this.connection = connection;
		this.kpiRow = kpiRow;
		this.parentCube = parentCube;
		propertiesCollection = null;
		this.catalog = catalog;
		this.sessionId = sessionId;
	}

	public override string ToString()
	{
		return Name;
	}

	public override int GetHashCode()
	{
		if (!hashCodeCalculated)
		{
			hashCode = AdomdUtils.GetHashCode(this);
			hashCodeCalculated = true;
		}
		return hashCode;
	}

	public override bool Equals(object obj)
	{
		return AdomdUtils.Equals(this, obj as IMetadataObject);
	}

	public static bool operator ==(Kpi o1, Kpi o2)
	{
		return object.Equals(o1, o2);
	}

	public static bool operator !=(Kpi o1, Kpi o2)
	{
		return !(o1 == o2);
	}
}
