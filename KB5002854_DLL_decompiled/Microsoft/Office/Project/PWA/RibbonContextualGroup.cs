using System;

namespace Microsoft.Office.Project.PWA;

public class RibbonContextualGroup
{
	private RibbonContextualGroupId _Id;

	private RibbonContextualGroupCommand _Command;

	public bool NormalizeGroup { get; set; }

	public string GetId()
	{
		return _Id.GetId();
	}

	public string GetCommand()
	{
		return _Command.GetId();
	}

	public RibbonContextualGroup(RibbonContextualGroupId id, RibbonContextualGroupCommand command)
	{
		_Id = id;
		_Command = command;
	}

	private static string GetRibbonItemId(Enum ribbonItem)
	{
		return ribbonItem.ToString().Replace("_", ".");
	}
}
