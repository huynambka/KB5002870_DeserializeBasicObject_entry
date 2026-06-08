using System.ComponentModel;
using System.ComponentModel.Design;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Web.Design;

namespace Microsoft.SharePoint.WebControls;

internal static class DesignerOverrides
{
	private static bool _initialized;

	internal static void Initialize()
	{
		if (!_initialized)
		{
			OverrideDesigner<SiteMapDataSource, SPSiteMapDataSourceDesigner>();
			OverrideDesigner<SiteMapPath, SPSiteMapPathDesigner>();
			OverrideDesigner<UserControl, UserControlDesigner>();
			_initialized = true;
		}
	}

	private static void OverrideDesigner<Class, NewDesigner>() where NewDesigner : IDesigner
	{
		TypeDescriptor.AddAttributes(typeof(Class), new DesignerAttribute(typeof(NewDesigner)));
	}
}
