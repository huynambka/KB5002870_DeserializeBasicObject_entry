namespace Microsoft.Office.Server.Search.RankerTuning;

public class Field : NamedID<int>
{
	internal double AvgLength;

	internal int FieldID => base.ID;

	public Field()
	{
	}

	internal Field(string fieldName, int fieldID, double avgFieldLen)
		: base(fieldName, fieldID)
	{
		AvgLength = avgFieldLen;
	}

	public override string ToString()
	{
		return string.Format("AvL:{0:F2} ExB:{1}", AvgLength);
	}
}
