using System;
using System.Data;
using System.Globalization;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class Measure : IMetadataObject
{
	private DataRow measureRow;

	private CubeDef parentCube;

	private AdomdConnection connection;

	private PropertyCollection properties;

	private string catalog;

	private string sessionId;

	private int hashCode;

	private bool hashCodeCalculated;

	internal static string measureNameColumn = "MEASURE_NAME";

	private static string descriptionColumn = "DESCRIPTION";

	internal static string uniqueNameColumn = "MEASURE_UNIQUE_NAME";

	private static string captionColumn = "MEASURE_CAPTION";

	private static string displayFolderColumn = "MEASURE_DISPLAY_FOLDER";

	private static string precisionColumn = "NUMERIC_PRECISION";

	private static string scaleColumn = "NUMERIC_SCALE";

	private static string unitsColumn = "MEASURE_UNITS";

	private static string expressionColumn = "EXPRESSION";

	public string Name => AdomdUtils.GetProperty(measureRow, measureNameColumn).ToString();

	public string UniqueName => AdomdUtils.GetProperty(measureRow, uniqueNameColumn).ToString();

	public string Caption => AdomdUtils.GetProperty(measureRow, captionColumn).ToString();

	public string DisplayFolder
	{
		get
		{
			if (!connection.IsPostYukonProvider())
			{
				throw new NotSupportedException(SR.NotSupportedByProvider);
			}
			return AdomdUtils.GetProperty(measureRow, displayFolderColumn).ToString();
		}
	}

	public string Description => AdomdUtils.GetProperty(measureRow, descriptionColumn).ToString();

	public int NumericPrecision => Convert.ToInt32(AdomdUtils.GetProperty(measureRow, precisionColumn), CultureInfo.InvariantCulture);

	public short NumericScale => Convert.ToInt16(AdomdUtils.GetProperty(measureRow, scaleColumn), CultureInfo.InvariantCulture);

	public string Units => AdomdUtils.GetProperty(measureRow, unitsColumn).ToString();

	public string Expression => AdomdUtils.GetProperty(measureRow, expressionColumn).ToString();

	public CubeDef ParentCube => parentCube;

	public PropertyCollection Properties
	{
		get
		{
			if (properties == null)
			{
				properties = new PropertyCollection(measureRow, this);
			}
			return properties;
		}
	}

	AdomdConnection IMetadataObject.Connection => connection;

	string IMetadataObject.Catalog => catalog;

	string IMetadataObject.SessionId => sessionId;

	string IMetadataObject.CubeName => ParentCube.Name;

	string IMetadataObject.UniqueName => UniqueName;

	Type IMetadataObject.Type => typeof(Measure);

	internal Measure(AdomdConnection connection, DataRow measureRow, CubeDef parentCube, string catalog, string sessionId)
	{
		this.connection = connection;
		this.measureRow = measureRow;
		this.parentCube = parentCube;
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

	public static bool operator ==(Measure o1, Measure o2)
	{
		return object.Equals(o1, o2);
	}

	public static bool operator !=(Measure o1, Measure o2)
	{
		return !(o1 == o2);
	}
}
