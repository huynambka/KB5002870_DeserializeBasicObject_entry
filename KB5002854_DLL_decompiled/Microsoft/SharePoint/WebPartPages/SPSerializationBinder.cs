using System;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPSerializationBinder : SPSerializationBinderBase
{
	private SafeControls m_safeControls;

	private bool m_isAppWeb;

	private static readonly Regex anonymousTypeRegex = new Regex("<>f__AnonymousType\\d\\d?`", RegexOptions.Compiled);

	internal SPSerializationBinder(SPWebPartManager manager)
	{
		if (!manager.DisableSafeControlsCheck)
		{
			SPWeb web = manager.Web;
			m_safeControls = web.SafeControls;
			m_isAppWeb = web.IsAppWeb;
		}
	}

	protected override void IsAllowedType(Type type)
	{
		if (!(null != type) || m_safeControls == null || type.IsEnum)
		{
			return;
		}
		string text = anonymousTypeRegex.Replace(type.ToString(), "<>f__AnonymousType`");
		string unsafeErrorMessage;
		bool flag = m_safeControls.IsSafeControl(m_isAppWeb, type, out unsafeErrorMessage);
		if (!SPSerializationSafeControlsAllowList.allowList.Contains(text) && (SPSerializationSafeControlsAllowList.customizedAllowList == null || !SPSerializationSafeControlsAllowList.customizedAllowList.Contains(text)))
		{
			if (flag)
			{
				ULS.SendTraceTag(537777285u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Missed type in new allowlist. Type = {0}", text);
			}
			if (!base.ControlCompatMode)
			{
				ULS.SendTraceTag(3981590u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Allowing ControlCompatMode=false object in ObjectFormatter. Type = {0}", type.AssemblyQualifiedName);
				throw new SafeControls.UnsafeControlException(SPResource.GetString("UnsafeControlPageParserFilterError", type.FullName, (unsafeErrorMessage == null) ? string.Empty : unsafeErrorMessage));
			}
			ULS.SendTraceTag(3981589u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Allowing ControlCompatMode=true object in ObjectFormatter. Type = {0}", type.AssemblyQualifiedName);
		}
	}
}
