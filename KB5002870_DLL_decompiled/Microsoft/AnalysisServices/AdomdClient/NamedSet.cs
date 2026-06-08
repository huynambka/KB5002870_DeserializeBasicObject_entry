using System;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class NamedSet : IMetadataObject
{
	internal const string namedsetNameColumn = "SET_NAME";

	private const string descriptionColumn = "DESCRIPTION";

	private const string expressionColumn = "EXPRESSION";

	private const string captionColumn = "SET_CAPTION";

	private const string displayFolderColumn = "SET_DISPLAY_FOLDER";

	private DataRow namedSetRow;

	private CubeDef parentCube;

	private AdomdConnection connection;

	private PropertyCollection propertiesCollection;

	private string catalog;

	private string sessionId;

	private int hashCode;

	private bool hashCodeCalculated;

	public string Name => AdomdUtils.GetProperty(namedSetRow, "SET_NAME").ToString();

	public string Description => AdomdUtils.GetProperty(namedSetRow, "DESCRIPTION").ToString();

	public string Expression => AdomdUtils.GetProperty(namedSetRow, "EXPRESSION").ToString();

	public string Caption
	{
		get
		{
			if (!namedSetRow.Table.Columns.Contains("SET_CAPTION"))
			{
				throw new NotSupportedException(SR.NotSupportedByProvider);
			}
			return AdomdUtils.GetProperty(namedSetRow, "SET_CAPTION").ToString();
		}
	}

	public string DisplayFolder
	{
		get
		{
			if (!namedSetRow.Table.Columns.Contains("SET_DISPLAY_FOLDER"))
			{
				throw new NotSupportedException(SR.NotSupportedByProvider);
			}
			return AdomdUtils.GetProperty(namedSetRow, "SET_DISPLAY_FOLDER").ToString();
		}
	}

	public CubeDef ParentCube => parentCube;

	public PropertyCollection Properties
	{
		get
		{
			if (propertiesCollection == null)
			{
				propertiesCollection = new PropertyCollection(namedSetRow, this);
			}
			return propertiesCollection;
		}
	}

	AdomdConnection IMetadataObject.Connection => connection;

	string IMetadataObject.Catalog => catalog;

	string IMetadataObject.SessionId => sessionId;

	string IMetadataObject.CubeName => ParentCube.Name;

	string IMetadataObject.UniqueName => Name;

	Type IMetadataObject.Type => typeof(NamedSet);

	internal NamedSet(AdomdConnection connection, DataRow namedSetRow, CubeDef parentCube, string catalog, string sessionId)
	{
		this.connection = connection;
		this.namedSetRow = namedSetRow;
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

	public static bool operator ==(NamedSet o1, NamedSet o2)
	{
		return object.Equals(o1, o2);
	}

	public static bool operator !=(NamedSet o1, NamedSet o2)
	{
		return !(o1 == o2);
	}
}
