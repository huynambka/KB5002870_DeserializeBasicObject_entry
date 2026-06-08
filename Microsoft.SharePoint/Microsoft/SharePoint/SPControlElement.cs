using System;
using System.Web.UI;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001324 RID: 4900
	internal class SPControlElement : SPElementDefinition, IComparable<SPControlElement>
	{
		// Token: 0x17003ADD RID: 15069
		// (get) Token: 0x0600C402 RID: 50178 RVA: 0x004F206C File Offset: 0x004F026C
		public static string RootTag
		{
			get
			{
				return "Control";
			}
		}

		// Token: 0x17003ADE RID: 15070
		// (get) Token: 0x0600C403 RID: 50179 RVA: 0x004F2073 File Offset: 0x004F0273
		public string ControlAssembly
		{
			get
			{
				return base.GetRootAttrVal("ControlAssembly");
			}
		}

		// Token: 0x17003ADF RID: 15071
		// (get) Token: 0x0600C404 RID: 50180 RVA: 0x004F2080 File Offset: 0x004F0280
		public string ControlClass
		{
			get
			{
				return base.GetRootAttrVal("ControlClass");
			}
		}

		// Token: 0x17003AE0 RID: 15072
		// (get) Token: 0x0600C405 RID: 50181 RVA: 0x004F208D File Offset: 0x004F028D
		public string ControlSrc
		{
			get
			{
				return base.GetRootAttrVal("ControlSrc");
			}
		}

		// Token: 0x17003AE1 RID: 15073
		// (get) Token: 0x0600C406 RID: 50182 RVA: 0x004F209A File Offset: 0x004F029A
		public int Sequence
		{
			get
			{
				return base.GetRootAttrAsInt32("Sequence", int.MaxValue);
			}
		}

		// Token: 0x0600C407 RID: 50183 RVA: 0x004F20AC File Offset: 0x004F02AC
		int IComparable<SPControlElement>.CompareTo(SPControlElement ctlelemOtherElement)
		{
			int sequence = ctlelemOtherElement.Sequence;
			return this.Sequence - sequence;
		}

		// Token: 0x0600C408 RID: 50184 RVA: 0x004F20C8 File Offset: 0x004F02C8
		public Control BuildCustomControl(TemplateControl tctlPage)
		{
			SPWeb spweb = ((SPContext.Current != null) ? SPContext.Current.Web : null);
			return this.BuildCustomControl(tctlPage, spweb);
		}

		// Token: 0x0600C409 RID: 50185 RVA: 0x004F20F4 File Offset: 0x004F02F4
		public Control BuildCustomControl(TemplateControl tctlPage, SPWeb web)
		{
			return SPControlElement.BuildCustomControl(tctlPage, web, this.ControlAssembly, this.ControlClass, this.ControlSrc, base.XmlDefinition, base.FeatureDefinition, base.Id);
		}

		// Token: 0x0600C40A RID: 50186 RVA: 0x004F2130 File Offset: 0x004F0330
		private static bool ValidControlAttributes(string sControlAssembly, string sControlClass, string sControlSrc, SPWeb web)
		{
			bool flag = true;
			if (string.IsNullOrEmpty(sControlAssembly) ^ string.IsNullOrEmpty(sControlClass))
			{
				flag = false;
			}
			else if (!string.IsNullOrEmpty(sControlAssembly) && !string.IsNullOrEmpty(sControlSrc))
			{
				flag = false;
			}
			if (!string.IsNullOrEmpty(sControlSrc) && web != null && !web.SafeControls.IsSafeControl(web.IsAppWeb, SPControlElement.ControlSrcServerRelativeUrl(sControlSrc)))
			{
				ULS.SendTraceTag(946614585U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "User control \"{0}\" is not in safe control list.", new object[] { sControlSrc });
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600C40B RID: 50187 RVA: 0x004F21AD File Offset: 0x004F03AD
		private static string ControlSrcServerRelativeUrl(string sControlSrc)
		{
			if (sControlSrc.StartsWith("~/"))
			{
				return sControlSrc.Substring(1);
			}
			return sControlSrc;
		}

		// Token: 0x0600C40C RID: 50188 RVA: 0x004F21C8 File Offset: 0x004F03C8
		internal static Control BuildCustomControl(TemplateControl tctlPage, string sControlAssembly, string sControlClass, string sControlSrc, XmlNode xnElementDefinition, SPFeatureDefinition featdefElement, string sElementId)
		{
			SPWeb spweb = ((SPContext.Current != null) ? SPContext.Current.Web : null);
			return SPControlElement.BuildCustomControl(tctlPage, spweb, sControlAssembly, sControlClass, sControlSrc, xnElementDefinition, featdefElement, sElementId);
		}

		// Token: 0x0600C40D RID: 50189 RVA: 0x004F21FC File Offset: 0x004F03FC
		internal static Control BuildCustomControl(TemplateControl tctlPage, SPWeb web, string sControlAssembly, string sControlClass, string sControlSrc, XmlNode xnElementDefinition, SPFeatureDefinition featdefElement, string sElementId)
		{
			Control control = null;
			if (!SPControlElement.ValidControlAttributes(sControlAssembly, sControlClass, sControlSrc, web))
			{
				string @string = SPResource.GetString("FailedToBuildCustomControl", new object[] { featdefElement.DisplayName, featdefElement.Id, sElementId, sControlSrc, sControlAssembly, sControlClass });
				ULS.SendTraceTag(946614583U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "{0}", new object[] { @string });
			}
			else
			{
				if (!string.IsNullOrEmpty(sControlAssembly) && !string.IsNullOrEmpty(sControlClass))
				{
					control = SPUtility.CreateServerControlFromAssembly(sControlAssembly, sControlClass, web);
				}
				else
				{
					if (string.IsNullOrEmpty(sControlSrc))
					{
						throw new ArgumentException(SPResource.GetString("RequiredFeatureAttribute", new object[]
						{
							"ControlSrc",
							xnElementDefinition.Name,
							featdefElement.Id.ToString()
						}));
					}
					control = SPUtility.CreateUserControlFromVirtualPath(tctlPage, SPControlElement.ControlSrcServerRelativeUrl(sControlSrc), web);
				}
				SPUtility.SetPropertiesOnControlFromXml(control, xnElementDefinition);
			}
			return control;
		}

		// Token: 0x040072F0 RID: 29424
		internal const string m_attrControlAssembly = "ControlAssembly";

		// Token: 0x040072F1 RID: 29425
		internal const string m_attrControlClass = "ControlClass";

		// Token: 0x040072F2 RID: 29426
		internal const string m_attrControlSrc = "ControlSrc";

		// Token: 0x040072F3 RID: 29427
		internal const string m_attrSequence = "Sequence";
	}
}
