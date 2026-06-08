using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.BackEnd.DataModel;

public class XlCopyResult
{
	internal List<string> srcMeasures = new List<string>();

	internal List<string> destMeasures = new List<string>();

	internal List<string> skippedMeasures = new List<string>();

	internal List<string> srcModelTables = new List<string>();

	internal List<string> destModelTables = new List<string>();

	internal Dictionary<string, string> DataSourceIDMap = new Dictionary<string, string>(ObjectComparingUtil.NameComparer);

	public string[] Measures
	{
		get
		{
			List<string> list = new List<string>();
			for (int i = 0; i < srcMeasures.Count; i++)
			{
				list.Add(srcMeasures[i]);
				list.Add(destMeasures[i]);
			}
			return list.ToArray();
		}
	}

	public string[] ModelTables
	{
		get
		{
			List<string> list = new List<string>();
			for (int i = 0; i < srcModelTables.Count; i++)
			{
				list.Add(srcModelTables[i]);
				list.Add(destModelTables[i]);
			}
			return list.ToArray();
		}
	}

	public bool HasSkippedMeasures => skippedMeasures.Count() > 0;
}
