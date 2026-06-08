namespace Microsoft.AnalysisServices.Tabular.DataRefresh;

public class DataColumnOverride : ColumnOverride
{
	private DataColumn replacementDataColumn;

	public DataColumn OriginalObject { get; set; }

	internal ObjectPath OriginalObjectPath { get; set; }

	public string SourceColumn
	{
		get
		{
			return replacementDataColumn.SourceColumn;
		}
		set
		{
			replacementDataColumn.SourceColumn = value;
		}
	}

	public DataColumnOverride()
	{
		replacementDataColumn = new DataColumn();
	}

	internal override MetadataObject GetOriginalObject()
	{
		return OriginalObject;
	}

	internal override ObjectPath GetOriginalObjectPath()
	{
		return OriginalObjectPath;
	}

	internal override MetadataObject GetReplacementObject()
	{
		return replacementDataColumn;
	}

	internal override bool TryResolveOriginalObjectPath(Model model)
	{
		Utils.Verify(OriginalObjectPath != null);
		OriginalObjectPath.Normalize();
		MetadataObject metadataObject = ObjectTreeHelper.LocateObjectByPath(OriginalObjectPath, model);
		if (!(metadataObject is DataColumn))
		{
			return false;
		}
		OriginalObject = (DataColumn)metadataObject;
		return true;
	}
}
