using System;

namespace Microsoft.Office.Visio.Server.Model;

internal struct EntryContext
{
	[ThreadStatic]
	public static EntryContext Current;

	public static readonly EntryContext Empty = default(EntryContext);

	private readonly VObject vobject;

	private readonly PositionTreePath treePath;

	private readonly ContextFlag flag;

	public bool IsEmpty => vobject == null;

	public VObject VObject => vobject;

	public PositionTreePath TreePath => treePath;

	public ContextFlag Flag => flag;

	public EntryContext(VObject vobject)
	{
		this.vobject = vobject;
		treePath = PositionTreePath.Empty;
		flag = ContextFlag.RecalcContext;
	}

	public EntryContext(VObject vobject, PositionTreePath treePath)
	{
		this.vobject = vobject;
		this.treePath = treePath;
		flag = ContextFlag.RecalcContext;
	}

	public EntryContext(VObject vobject, PositionTreePath treePath, ContextFlag flag)
	{
		this.vobject = vobject;
		this.treePath = treePath;
		this.flag = flag;
	}
}
