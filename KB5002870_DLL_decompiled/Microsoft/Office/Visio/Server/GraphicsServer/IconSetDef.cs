using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class IconSetDef
{
	private string defID;

	private List<IconSetRule> iconSetRules;

	internal string DefID
	{
		get
		{
			return defID;
		}
		set
		{
			defID = value;
		}
	}

	internal List<IconSetRule> IconSetRules => iconSetRules;

	internal IconSetDef()
	{
		iconSetRules = new List<IconSetRule>();
	}
}
