using System.Globalization;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class MdxSupportMeasure
{
	public string Name { get; private set; }

	public string MdxFormula { get; private set; }

	public MdxSupportMeasure(string name, string mdx)
	{
		Name = name;
		MdxFormula = mdx;
	}

	internal static string MdxMeasureReference(string measureName)
	{
		return string.Format(CultureInfo.InvariantCulture, "Measures.[{0}]", measureName);
	}

	internal static string DaxMeasureReference(MeasureRef measureRef)
	{
		return string.Format(CultureInfo.InvariantCulture, "'{0}'[{1}]", measureRef.TableName, SandboxNameValidators.EscapeCharacters(measureRef.MeasureName, ']'));
	}
}
