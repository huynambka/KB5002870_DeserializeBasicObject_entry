using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Flighting.Runtime;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPExpFeatureOnPrem : IExpFeatureClient, IExpFeatureToggle, IExpFeature
{
	private string _name = string.Empty;

	private bool _enabled;

	public string Name => _name;

	public bool Enabled => _enabled;

	public string ActiveFlight => string.Empty;

	internal SPExpFeatureOnPrem(string name, bool enabled)
	{
		_name = name;
		_enabled = enabled;
	}
}
