using System;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[CLSCompliant(false)]
public sealed class DrawingElementUID
{
	public uint DrawingElementId { get; set; }

	public Guid CreationId { get; set; }
}
