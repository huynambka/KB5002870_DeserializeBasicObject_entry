using System;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class LevelProperty : ISubordinateObject
{
	private DataRow levelPropRow;

	private Level parentLevel;

	private AdomdConnection connection;

	private int propertyOrdinal = -1;

	private int hashCode;

	private bool hashCodeCalculated;

	private static string descriptionColumn = "DESCRIPTION";

	internal static string levelPropNameColumn = "PROPERTY_NAME";

	private static string levelPropCaptionColumn = "PROPERTY_CAPTION";

	public string Name => AdomdUtils.GetProperty(levelPropRow, levelPropNameColumn).ToString();

	public string UniqueName => parentLevel.UniqueName + "." + AdomdUtils.Enquote(Name, "[", "]");

	public string Caption => AdomdUtils.GetProperty(levelPropRow, levelPropCaptionColumn).ToString();

	public string Description => AdomdUtils.GetProperty(levelPropRow, descriptionColumn).ToString();

	public Level ParentLevel => parentLevel;

	object ISubordinateObject.Parent => parentLevel;

	int ISubordinateObject.Ordinal => propertyOrdinal;

	Type ISubordinateObject.Type => typeof(LevelProperty);

	internal LevelProperty(AdomdConnection connection, DataRow levelPropRow, Level level, int propertyOrdinal)
	{
		this.connection = connection;
		this.levelPropRow = levelPropRow;
		parentLevel = level;
		this.propertyOrdinal = propertyOrdinal;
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
		return AdomdUtils.Equals(this, obj as ISubordinateObject);
	}

	public static bool operator ==(LevelProperty o1, LevelProperty o2)
	{
		return object.Equals(o1, o2);
	}

	public static bool operator !=(LevelProperty o1, LevelProperty o2)
	{
		return !(o1 == o2);
	}
}
