using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02000F62 RID: 3938
	public class BusinessDataProfileTemplate : WebPartPage
	{
		// Token: 0x0600A01B RID: 40987 RVA: 0x0041147F File Offset: 0x0040F67F
		protected override void OnLoad(EventArgs e)
		{
			SPContext.Current.Web.CheckPermissions(SPBasePermissions.ViewFormPages);
			base.OnLoad(e);
		}
	}
}
