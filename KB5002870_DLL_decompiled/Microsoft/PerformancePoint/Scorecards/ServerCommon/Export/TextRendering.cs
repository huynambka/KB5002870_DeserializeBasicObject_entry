using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;

[Serializable]
public class TextRendering : GridDisplayElementRendering
{
	[XmlIgnore]
	public string Text
	{
		get
		{
			if (base.Range == null || base.Range.Text == null)
			{
				return null;
			}
			return base.Range.Text;
		}
	}
}
