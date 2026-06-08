namespace Microsoft.Office.Server.Search.RankerTuning;

public class Feature : NamedID<int>
{
	public bool IsStatic;

	public double DefaultValue;

	public int PID;

	public Feature()
	{
	}

	internal Feature(string name, int id, bool isStatic, double defaulVal, int pID)
		: base(name, id)
	{
		IsStatic = isStatic;
		DefaultValue = defaulVal;
		PID = pID;
	}

	internal Feature(Feature f)
		: base((NamedID<int>)f)
	{
		IsStatic = f.IsStatic;
		DefaultValue = f.DefaultValue;
		PID = f.PID;
	}
}
