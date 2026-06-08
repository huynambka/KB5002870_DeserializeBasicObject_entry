using System.Security.Permissions;
using Microsoft.Office.Server.Search.Extended.Administration.Common;

namespace Microsoft.Office.Server.Search.Extended.Administration.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class AdminListToolBar
{
	private string _text;

	private string _navigateUrl;

	private images _imageUrl;

	public string Text => _text;

	public string NavigateLink => _navigateUrl;

	public images ImageUrl => _imageUrl;

	public AdminListToolBar(string text, string navigateLink, images imageUrl)
	{
		_text = text;
		_navigateUrl = navigateLink;
		_imageUrl = imageUrl;
	}
}
