using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control is obsolete.  Please use Microsoft.Office.Server.Search.WebControls.PeopleRefinementWebPart instead.")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class RefineLink : Control, INamingContainer
{
	private RefineLinkModes _Modes;

	public RefineLinkModes Mode
	{
		get
		{
			return _Modes;
		}
		set
		{
			_Modes = value;
		}
	}
}
