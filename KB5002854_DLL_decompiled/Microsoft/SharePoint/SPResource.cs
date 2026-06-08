using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPResource
{
	private SPResource()
	{
	}

	public static string GetString(string name, params object[] values)
	{
		return CoreResource.GetString(ResourceGroup.SharePoint, name, values);
	}

	public static string GetString(CultureInfo culture, string name, params object[] values)
	{
		return CoreResource.GetString(culture, ResourceGroup.SharePoint, name, values);
	}

	public static string GetVersionedString15(string name, params object[] values)
	{
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			name += "_15";
		}
		return CoreResource.GetString(ResourceGroup.SharePoint, name, values);
	}

	public static string GetVersionedString15(CultureInfo culture, string name, params object[] values)
	{
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			name += "_15";
		}
		return CoreResource.GetString(culture, ResourceGroup.SharePoint, name, values);
	}

	public static string GetVersionedString15(SPSite site, CultureInfo culture, string name, params object[] values)
	{
		if (site.CompatibilityLevel >= 15)
		{
			name += "_15";
		}
		return CoreResource.GetString(culture, ResourceGroup.SharePoint, name, values);
	}
}
