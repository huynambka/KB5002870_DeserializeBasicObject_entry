using System;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x020010A4 RID: 4260
	internal abstract class SPClientSidePrefetchDataGenerator
	{
		// Token: 0x0600AC0A RID: 44042 RVA: 0x00453CC8 File Offset: 0x00451EC8
		internal virtual Guid[] GetPreloadedComponentIds()
		{
			return null;
		}

		// Token: 0x0600AC0B RID: 44043
		internal abstract void GetPrefetchedData(HttpResponse response);

		// Token: 0x0600AC0C RID: 44044 RVA: 0x00453CCC File Offset: 0x00451ECC
		protected static string BuildScriptBlock(string jsCode)
		{
			if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
			{
				return string.Format(CultureInfo.InvariantCulture, "<script " + CSPHelpers.FullScriptNonceAttribute + " type=\"text/javascript\">//<!--\n{0}\n//--></script>\n", new object[] { jsCode });
			}
			return string.Format(CultureInfo.InvariantCulture, "<script type=\"text/javascript\">//<!--\n{0}\n//--></script>\n", new object[] { jsCode });
		}

		// Token: 0x0600AC0D RID: 44045 RVA: 0x00453D38 File Offset: 0x00451F38
		protected static string GetInlineTimestamp(string timestampVariableName)
		{
			return string.Format(CultureInfo.InvariantCulture, "var _sp{0} = new Date();", new object[] { timestampVariableName });
		}
	}
}
