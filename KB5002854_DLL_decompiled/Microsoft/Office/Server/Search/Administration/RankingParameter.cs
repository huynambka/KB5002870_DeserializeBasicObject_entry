using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class RankingParameter
{
	private string _name;

	private float _value;

	private RankParamCollection parent;

	public string Name => _name;

	public float Value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = value;
			parent.parent.UpdateRankingParameter(_name, _value);
		}
	}

	internal RankingParameter(RankParamCollection parent, string name, float value)
	{
		this.parent = parent;
		_name = name.ToLowerInvariant();
		_value = value;
	}
}
