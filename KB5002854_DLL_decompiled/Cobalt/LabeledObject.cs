namespace Cobalt;

public class LabeledObject
{
	public object Obj { get; private set; }

	public string Label { get; private set; }

	public LabeledObject(object obj, string label)
	{
		Obj = obj;
		Label = label;
	}
}
