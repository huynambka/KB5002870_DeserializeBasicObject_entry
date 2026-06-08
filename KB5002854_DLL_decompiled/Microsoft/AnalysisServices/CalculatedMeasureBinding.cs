using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("736F7D74-F634-4c89-BB36-55DF50EF64A0")]
public sealed class CalculatedMeasureBinding : Binding
{
	private string measureName;

	[LocalizedDescription("PropertyDescription_CalculatedMeasureBinding_MeasureName")]
	[XmlElement(IsNullable = false)]
	public string MeasureName
	{
		get
		{
			return measureName;
		}
		set
		{
			measureName = Utils.Trim(value);
		}
	}

	public CalculatedMeasureBinding()
	{
	}

	public CalculatedMeasureBinding(string measureName)
	{
		MeasureName = measureName;
	}

	public override Binding Clone()
	{
		return new CalculatedMeasureBinding(measureName);
	}
}
