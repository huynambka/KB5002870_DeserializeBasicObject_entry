using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Web.Design;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002280 RID: 8832
	internal static class DesignerOverrides
	{
		// Token: 0x06015B18 RID: 88856 RVA: 0x0085057B File Offset: 0x0084E77B
		internal static void Initialize()
		{
			if (DesignerOverrides._initialized)
			{
				return;
			}
			DesignerOverrides.OverrideDesigner<SiteMapDataSource, SPSiteMapDataSourceDesigner>();
			DesignerOverrides.OverrideDesigner<SiteMapPath, SPSiteMapPathDesigner>();
			DesignerOverrides.OverrideDesigner<UserControl, UserControlDesigner>();
			DesignerOverrides._initialized = true;
		}

		// Token: 0x06015B19 RID: 88857 RVA: 0x0085059C File Offset: 0x0084E79C
		private static void OverrideDesigner<Class, NewDesigner>() where NewDesigner : IDesigner
		{
			TypeDescriptor.AddAttributes(typeof(Class), new Attribute[]
			{
				new DesignerAttribute(typeof(NewDesigner))
			});
		}

		// Token: 0x0400DFBB RID: 57275
		private static bool _initialized;
	}
}
