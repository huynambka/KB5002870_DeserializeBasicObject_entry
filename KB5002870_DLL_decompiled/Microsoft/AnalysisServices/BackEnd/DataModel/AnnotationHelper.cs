namespace Microsoft.AnalysisServices.BackEnd.DataModel;

public static class AnnotationHelper
{
	public static void SetAnnotation(DataModelingTable table, string key, string value)
	{
		table.SetMgAnnotationAndUpdate(key, value);
	}

	public static void RemoveAnnotation(DataModelingTable table, string key)
	{
		table.SetMgAnnotationAndUpdate(key, null);
	}
}
