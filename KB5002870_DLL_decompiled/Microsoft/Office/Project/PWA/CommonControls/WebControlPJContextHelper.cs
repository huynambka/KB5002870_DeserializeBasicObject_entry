using System;
using System.Diagnostics;
using System.Web.UI;
using Microsoft.Office.Project.PWA.WebParts;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.PWA.CommonControls;

internal class WebControlPJContextHelper
{
	internal static PJContext GetPJContextForWebControl(Control control, out bool found)
	{
		PJContext pJContext = null;
		found = false;
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		Control control2 = ((!(control is PWAPart)) ? control.Parent : control);
		while (control2 != null && !(control2 is PWAPart))
		{
			control2 = control2.Parent;
		}
		if (control2 is PWAPart pWAPart2)
		{
			pJContext = pWAPart2.PjContext;
			if (pJContext == null)
			{
				pJContext = PJContext.Current;
				ULS.SendTraceTag(5837639u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "An unexpected use of PJContext.Current was encountered");
				ULS.SendTraceTag(5837640u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, new StackTrace(fNeedFileInfo: true).ToString());
			}
			else
			{
				found = true;
			}
		}
		else
		{
			pJContext = PJContext.Current;
			ULS.SendTraceTag(6158108u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "A use of PJContext.Current was encountered outside of a PWA Web Part");
		}
		return pJContext;
	}
}
