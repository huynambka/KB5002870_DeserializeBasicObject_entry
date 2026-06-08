namespace Microsoft.Office.Server.Search.WebControls;

internal abstract class SortProvider
{
	internal abstract ResultSorting GetResultSorting();

	public ResultSorting MergeSortXml(ResultSorting toolpartXml, ResultSorting backendXml)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (backendXml == null)
		{
			if (toolpartXml == null)
			{
				return new ResultSorting();
			}
			return toolpartXml;
		}
		ResultSorting resultSorting = new ResultSorting();
		foreach (SortableField sortableField2 in backendXml.SortableFields)
		{
			SortableField sortableField = toolpartXml.FieldById(sortableField2.FieldID);
			if (sortableField != null)
			{
				sortableField.IsSS14RankProfile = sortableField2.IsSS14RankProfile;
				sortableField.SupportsSortDirection = sortableField2.SupportsSortDirection;
				sortableField.Type = sortableField2.Type;
				resultSorting.SortableFields.Add(sortableField);
			}
			else
			{
				resultSorting.SortableFields.Add(sortableField2);
			}
		}
		return resultSorting;
	}
}
