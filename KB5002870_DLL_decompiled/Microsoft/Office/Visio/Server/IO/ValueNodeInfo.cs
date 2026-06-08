using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.IO;

internal class ValueNodeInfo
{
	internal ValueNode ValueNode { get; set; }

	internal MetaProperty ColorMetaProperty { get; set; }

	internal MetaProperty AlphaMetaProperty { get; set; }

	internal int Index { get; set; }

	internal GradientType GradientType { get; set; }

	internal bool isLineGradient { get; set; }
}
