namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MiningValue
{
	private MiningValueType valueType;

	private object objValue;

	private int index;

	public MiningValueType ValueType => valueType;

	public object Value => objValue;

	public int Index => index;

	internal MiningValue()
	{
		valueType = MiningValueType.PreRenderedString;
	}

	internal MiningValue(MiningValueType valueType, int index, object objValue)
	{
		this.valueType = valueType;
		this.index = index;
		this.objValue = objValue;
	}

	public override string ToString()
	{
		if (objValue != null)
		{
			return objValue.ToString();
		}
		return string.Empty;
	}
}
