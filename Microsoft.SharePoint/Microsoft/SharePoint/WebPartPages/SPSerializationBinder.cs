using System;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02003019 RID: 12313
	internal class SPSerializationBinder : SPSerializationBinderBase
	{
		// Token: 0x0601DCF9 RID: 122105 RVA: 0x00A4D5B8 File Offset: 0x00A4B7B8
		internal SPSerializationBinder(SPWebPartManager manager)
		{
			if (!manager.DisableSafeControlsCheck)
			{
				SPWeb web = manager.Web;
				this.m_safeControls = web.SafeControls;
				this.m_isAppWeb = web.IsAppWeb;
			}
		}

		// Token: 0x0601DCFA RID: 122106 RVA: 0x00A4D5F4 File Offset: 0x00A4B7F4
		protected override void IsAllowedType(Type type)
		{
			if (null != type && this.m_safeControls != null && !type.IsEnum)
			{
				string text = SPSerializationBinder.anonymousTypeRegex.Replace(type.ToString(), "<>f__AnonymousType`");
				string text2;
				bool flag = this.m_safeControls.IsSafeControl(this.m_isAppWeb, type, out text2);
				if (!SPSerializationSafeControlsAllowList.allowList.Contains(text) && (SPSerializationSafeControlsAllowList.customizedAllowList == null || !SPSerializationSafeControlsAllowList.customizedAllowList.Contains(text)))
				{
					if (flag)
					{
						ULS.SendTraceTag(537777285U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Missed type in new allowlist. Type = {0}", new object[] { text });
					}
					if (base.ControlCompatMode)
					{
						ULS.SendTraceTag(3981589U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Allowing ControlCompatMode=true object in ObjectFormatter. Type = {0}", new object[] { type.AssemblyQualifiedName });
						return;
					}
					ULS.SendTraceTag(3981590U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Allowing ControlCompatMode=false object in ObjectFormatter. Type = {0}", new object[] { type.AssemblyQualifiedName });
					throw new SafeControls.UnsafeControlException(SPResource.GetString("UnsafeControlPageParserFilterError", new object[]
					{
						type.FullName,
						(text2 == null) ? string.Empty : text2
					}));
				}
			}
		}

		// Token: 0x04018F83 RID: 102275
		private SafeControls m_safeControls;

		// Token: 0x04018F84 RID: 102276
		private bool m_isAppWeb;

		// Token: 0x04018F85 RID: 102277
		private static readonly Regex anonymousTypeRegex = new Regex("<>f__AnonymousType\\d\\d?`", RegexOptions.Compiled);
	}
}
