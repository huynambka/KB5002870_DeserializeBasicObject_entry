using System;

namespace Microsoft.Office.Project.Server.Library;

[CLSCompliant(true)]
[Flags]
public enum CBS_CFNames
{
	None = 0,
	IntrinsicAttributeCollision = 1,
	IntrinsicDimensionCollision = 2,
	CustomMeasureCollision = 4,
	TooLong = 8,
	InvalidOlapName = 0x10
}
