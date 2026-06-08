namespace Microsoft.AnalysisServices.BackEnd;

public abstract class DMMeasureCollectionReaderWriter
{
	internal const string SUPPORT_MEASURE_TEXT_GOAL = "Goal";

	internal const string SUPPORT_MEASURE_TEXT_STATUS = "Status";

	internal const string SUPPORT_MEASURE_TEXT_TREND = "Trend";

	protected static MdxScript GetDefaultScript(DataModelingSandboxAmo sandbox, bool createIfNotFound)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		foreach (MdxScript item in (ModelComponentCollection)sandbox.Cube.MdxScripts)
		{
			MdxScript val = item;
			if (val.DefaultScript)
			{
				return val;
			}
		}
		if (createIfNotFound)
		{
			MdxScript val2 = sandbox.Cube.MdxScripts.Add();
			val2.DefaultScript = true;
			return val2;
		}
		return null;
	}
}
