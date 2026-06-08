using Microsoft.Office.Graphics;

namespace Microsoft.Office.Visio.Server.Render;

internal abstract class RObject
{
	private string name;

	protected Rect bounds;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public virtual Rect Bounds => bounds;
}
