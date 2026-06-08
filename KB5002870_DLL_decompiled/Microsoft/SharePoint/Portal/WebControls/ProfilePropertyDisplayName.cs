using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[DefaultProperty("DisplayName")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[ToolboxData("<{0}:ProfilePropertyDisplayName runat=server></{0}:ProfilePropertyDisplayName>")]
public class ProfilePropertyDisplayName : Label
{
	private string m_strPropName;

	[Bindable(true)]
	[Category("Appearance")]
	[DefaultValue("")]
	public string DisplayName
	{
		get
		{
			ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(Page);
			try
			{
				return HttpUtility.HtmlEncode(profilePropertyLoader.DisplayName(m_strPropName));
			}
			catch (PropertyNotDefinedException)
			{
				return HttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2035));
			}
			catch
			{
				return string.Empty;
			}
		}
	}

	public override string Text
	{
		get
		{
			return DisplayName;
		}
		set
		{
		}
	}

	public string PropertyName
	{
		get
		{
			return m_strPropName;
		}
		set
		{
			m_strPropName = value;
		}
	}
}
