using System;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal sealed class WebPartPromotedField
{
	private string _name;

	private string _node;

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	public string Node
	{
		get
		{
			return _node;
		}
		set
		{
			_node = value;
		}
	}
}
