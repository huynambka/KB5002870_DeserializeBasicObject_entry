namespace BihConsumerInterop;

internal class BehaviorPointData
{
	private int atomicOperation;

	private string stringData;

	private int? intData = null;

	private bool? boolData = null;

	private float? floatData = null;

	public int AtomicOperation => atomicOperation;

	public int? IntData => intData;

	public string String => stringData;

	public bool? BooleanData => boolData;

	public float? FloatData => floatData;

	public BehaviorPointData(int atomicOperation, int intData, string stringData, int boolData, float floatData, int isIntSet, int isStringSet, int isBoolSet, int isFloatSet)
	{
		this.atomicOperation = atomicOperation;
		if (isIntSet != 0)
		{
			this.intData = intData;
		}
		if (isStringSet != 0)
		{
			this.stringData = stringData;
		}
		if (isBoolSet != 0)
		{
			this.boolData = boolData != 0;
		}
		if (isFloatSet != 0)
		{
			this.floatData = floatData;
		}
	}
}
