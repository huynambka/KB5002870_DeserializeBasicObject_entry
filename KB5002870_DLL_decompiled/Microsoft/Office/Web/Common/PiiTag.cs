namespace Microsoft.Office.Web.Common;

public class PiiTag
{
	public PiiType TagType { get; private set; }

	public string PiiData { get; private set; }

	public PiiTag(PiiType type, string data)
	{
		TagType = type;
		PiiData = data;
	}

	public override string ToString()
	{
		return PiiData;
	}
}
