using System;
using System.Web.UI.DataVisualization.Charting;

namespace Microsoft.Office.Server.WebControls;

[Serializable]
internal class ChartImageSessionBlock : ICustomSessionBlock
{
	public ChartImageType ImageType;

	public byte[] ImageBytes;
}
