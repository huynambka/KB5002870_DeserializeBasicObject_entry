using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileWebTemplateSelector : SPMobileTemplateSelector
{
	public virtual string WebTypeTemplate
	{
		get
		{
			if (Web == null)
			{
				return string.Empty;
			}
			string oldValue = "Default";
			string webTemplate = Web.WebTemplate;
			return DefaultTemplateName.Replace(oldValue, webTemplate);
		}
	}

	public virtual string WebIdTemplate
	{
		get
		{
			if (Web == null)
			{
				return string.Empty;
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			string oldValue = "Default";
			string newValue = Convert.ToString(Web.WebTemplateId, invariantCulture);
			return DefaultTemplateName.Replace(oldValue, newValue);
		}
	}

	public override string TemplateName
	{
		get
		{
			string result = DefaultTemplateName;
			if (SPMobileUtility.IsValidTemplateName(WebTypeTemplate))
			{
				result = WebTypeTemplate;
			}
			else if (SPMobileUtility.IsValidTemplateName(WebIdTemplate))
			{
				result = WebIdTemplate;
			}
			return result;
		}
	}
}
