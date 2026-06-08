using System;
using System.Web.UI;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPControlElement : SPElementDefinition, IComparable<SPControlElement>
{
	internal const string m_attrControlAssembly = "ControlAssembly";

	internal const string m_attrControlClass = "ControlClass";

	internal const string m_attrControlSrc = "ControlSrc";

	internal const string m_attrSequence = "Sequence";

	public static string RootTag => "Control";

	public string ControlAssembly => GetRootAttrVal("ControlAssembly");

	public string ControlClass => GetRootAttrVal("ControlClass");

	public string ControlSrc => GetRootAttrVal("ControlSrc");

	public int Sequence => GetRootAttrAsInt32("Sequence", int.MaxValue);

	int IComparable<SPControlElement>.CompareTo(SPControlElement ctlelemOtherElement)
	{
		int sequence = ctlelemOtherElement.Sequence;
		return Sequence - sequence;
	}

	public Control BuildCustomControl(TemplateControl tctlPage)
	{
		SPWeb web = ((SPContext.Current != null) ? SPContext.Current.Web : null);
		return BuildCustomControl(tctlPage, web);
	}

	public Control BuildCustomControl(TemplateControl tctlPage, SPWeb web)
	{
		return BuildCustomControl(tctlPage, web, ControlAssembly, ControlClass, ControlSrc, base.XmlDefinition, base.FeatureDefinition, base.Id);
	}

	private static bool ValidControlAttributes(string sControlAssembly, string sControlClass, string sControlSrc, SPWeb web)
	{
		bool result = true;
		if (string.IsNullOrEmpty(sControlAssembly) ^ string.IsNullOrEmpty(sControlClass))
		{
			result = false;
		}
		else if (!string.IsNullOrEmpty(sControlAssembly) && !string.IsNullOrEmpty(sControlSrc))
		{
			result = false;
		}
		if (!string.IsNullOrEmpty(sControlSrc) && web != null && !web.SafeControls.IsSafeControl(web.IsAppWeb, ControlSrcServerRelativeUrl(sControlSrc)))
		{
			ULS.SendTraceTag(946614585u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "User control \"{0}\" is not in safe control list.", sControlSrc);
			result = false;
		}
		return result;
	}

	private static string ControlSrcServerRelativeUrl(string sControlSrc)
	{
		if (sControlSrc.StartsWith("~/"))
		{
			return sControlSrc.Substring(1);
		}
		return sControlSrc;
	}

	internal static Control BuildCustomControl(TemplateControl tctlPage, string sControlAssembly, string sControlClass, string sControlSrc, XmlNode xnElementDefinition, SPFeatureDefinition featdefElement, string sElementId)
	{
		SPWeb web = ((SPContext.Current != null) ? SPContext.Current.Web : null);
		return BuildCustomControl(tctlPage, web, sControlAssembly, sControlClass, sControlSrc, xnElementDefinition, featdefElement, sElementId);
	}

	internal static Control BuildCustomControl(TemplateControl tctlPage, SPWeb web, string sControlAssembly, string sControlClass, string sControlSrc, XmlNode xnElementDefinition, SPFeatureDefinition featdefElement, string sElementId)
	{
		Control control = null;
		if (!ValidControlAttributes(sControlAssembly, sControlClass, sControlSrc, web))
		{
			string text = SPResource.GetString("FailedToBuildCustomControl", featdefElement.DisplayName, featdefElement.Id, sElementId, sControlSrc, sControlAssembly, sControlClass);
			ULS.SendTraceTag(946614583u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "{0}", text);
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
					throw new ArgumentException(SPResource.GetString("RequiredFeatureAttribute", "ControlSrc", xnElementDefinition.Name, featdefElement.Id.ToString()));
				}
				control = SPUtility.CreateUserControlFromVirtualPath(tctlPage, ControlSrcServerRelativeUrl(sControlSrc), web);
			}
			SPUtility.SetPropertiesOnControlFromXml(control, xnElementDefinition);
		}
		return control;
	}
}
