using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(SPVersionedPlaceHolderDesigner))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class VersionedPlaceHolder : PlaceHolder
{
	private string m_verUI = "3";

	public string UIVersion
	{
		get
		{
			return m_verUI;
		}
		set
		{
			m_verUI = value;
		}
	}

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			bool flag = base.Visible;
			if (flag)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(Context);
				if (contextWeb != null && !SPUtility.UIVersionsAreCompatible(contextWeb.UIVersion, UIVersion))
				{
					flag = false;
				}
			}
			return flag;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}
}
