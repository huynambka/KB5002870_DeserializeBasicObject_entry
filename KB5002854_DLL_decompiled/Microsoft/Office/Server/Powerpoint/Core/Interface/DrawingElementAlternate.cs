using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[CLSCompliant(false)]
public sealed class DrawingElementAlternate
{
	public IEnumerable<DrawingElement> Adds { get; set; }

	public IEnumerable<DrawingElement> Replaces { get; set; }

	public IEnumerable<DrawingElement> Renders { get; set; }

	public IEnumerable<DrawingElementUID> Deletes { get; set; }

	public string Label { get; set; }

	public bool IsOriginalAlternate { get; set; }
}
