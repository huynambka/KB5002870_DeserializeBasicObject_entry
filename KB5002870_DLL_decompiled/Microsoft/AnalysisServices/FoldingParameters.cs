using System.ComponentModel;
using System.Drawing.Design;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Editor("Microsoft.AnalysisServices.Design.FoldingParametersPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
[Guid("FBE953D4-D212-49E9-8BCA-026B457914D4")]
[TypeConverter("Microsoft.AnalysisServices.Design.FoldingParametersTypeConverter, Microsoft.AnalysisServices.Design")]
[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2008/engine/100/100")]
public sealed class FoldingParameters : Component
{
	private int foldIndex;

	private int foldCount;

	private long foldMaxCases;

	private string foldTargetAttribute;

	public int FoldIndex
	{
		get
		{
			return foldIndex;
		}
		set
		{
			foldIndex = value;
		}
	}

	public int FoldCount
	{
		get
		{
			return foldCount;
		}
		set
		{
			foldCount = value;
		}
	}

	[DefaultValue(0L)]
	public long FoldMaxCases
	{
		get
		{
			return foldMaxCases;
		}
		set
		{
			foldMaxCases = value;
		}
	}

	[XmlElement(IsNullable = false)]
	public string FoldTargetAttribute
	{
		get
		{
			return foldTargetAttribute;
		}
		set
		{
			foldTargetAttribute = value;
		}
	}

	internal static FoldingParameters ChangeValue(MiningModel obj, FoldingParameters oldValue, FoldingParameters newValue)
	{
		if (oldValue != newValue)
		{
			IContainer container = ((Component)(object)obj).Container;
			if (container != null)
			{
				if (oldValue != null)
				{
					container.Remove(oldValue);
				}
				if (newValue != null)
				{
					container.Add(newValue);
				}
			}
		}
		return newValue;
	}

	internal FoldingParameters Clone()
	{
		FoldingParameters foldingParameters = new FoldingParameters();
		foldingParameters.foldIndex = foldIndex;
		foldingParameters.foldCount = foldCount;
		foldingParameters.foldMaxCases = foldMaxCases;
		foldingParameters.foldTargetAttribute = foldTargetAttribute;
		return foldingParameters;
	}
}
