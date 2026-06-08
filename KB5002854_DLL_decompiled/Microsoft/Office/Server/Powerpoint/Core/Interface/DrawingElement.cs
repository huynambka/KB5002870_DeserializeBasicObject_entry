using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[CLSCompliant(false)]
public sealed class DrawingElement
{
	public byte[] Content { get; set; }

	public DrawingElementUID DrawingElementUID { get; set; }

	public IEnumerable<DrawingElementAlternate> Alternates { get; set; }
}
