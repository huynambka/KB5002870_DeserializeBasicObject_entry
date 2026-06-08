using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("44BCBE23-6AD5-4320-9347-EACD396123E4")]
public sealed class MeasureBinding : Binding
{
	private string measureID;

	[LocalizedDescription("PropertyDescription_MeasureBinding_MeasureID")]
	[XmlElement(IsNullable = false)]
	public string MeasureID
	{
		get
		{
			return measureID;
		}
		set
		{
			measureID = Utils.Trim(value);
		}
	}

	public MeasureBinding()
	{
	}

	public MeasureBinding(string measureId)
	{
		MeasureID = measureId;
	}

	public override Binding Clone()
	{
		return new MeasureBinding(measureID);
	}

	public override string ToString()
	{
		return MeasureID;
	}
}
