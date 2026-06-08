using System;
using System.Globalization;
using System.Reflection;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.UI.WebControls;

namespace Microsoft.Office.Server.Internal.Charting.Utilities;

internal static class ResourceHelper
{
	private const string mossChartClassName = "MossChart";

	private const string intlAssemblySimpleName = "Microsoft.Office.Server.Chart.Intl";

	private const string errorFetchingIntlAssemlyName = "Error fetching the Intl Assembly Full Name";

	private static string intlAssemblyFullName;

	public static string IntlAssemblyFullName
	{
		get
		{
			if (intlAssemblyFullName == null)
			{
				Assembly executingAssembly = Assembly.GetExecutingAssembly();
				AssemblyName name = executingAssembly.GetName();
				AssemblyName assemblyName = new AssemblyName("Microsoft.Office.Server.Chart.Intl");
				assemblyName.Version = name.Version;
				assemblyName.CultureInfo = name.CultureInfo;
				assemblyName.SetPublicKeyToken(name.GetPublicKeyToken());
				intlAssemblyFullName = assemblyName.ToString();
				if (intlAssemblyFullName == null)
				{
					throw new InvalidOperationException("Error fetching the Intl Assembly Full Name");
				}
			}
			return intlAssemblyFullName;
		}
	}

	public static string GetMossChartGlobalResource(string resourceKey, string resourceName)
	{
		return GetGlobalResource("MossChart", resourceKey, resourceName);
	}

	public static string GetMossChartGlobalResource(string fullResourceKeyName)
	{
		return GetGlobalResource("MossChart", fullResourceKeyName);
	}

	public static string GetGlobalResource(string resourceClassName, string resourceKey, string resourceName)
	{
		return GetGlobalResource(resourceClassName, resourceKey + "_" + resourceName);
	}

	public static string GetGlobalResource(string resourceClassName, string fullResourceKeyName)
	{
		return (string)HttpContext.GetGlobalResourceObject(resourceClassName, fullResourceKeyName, CultureInfo.CurrentUICulture);
	}

	public static void BindListControlToEnumUsingGlobalResources(Type enumType, ListControl control, string resourceKey)
	{
		control.Items.Clear();
		string text = null;
		string[] names = Enum.GetNames(enumType);
		foreach (string text2 in names)
		{
			text = GetMossChartGlobalResource(resourceKey, text2);
			control.Items.Add(new ListItem(text, text2));
		}
	}

	public static void BindImageListControlToEnumUsingGlobalResources(Type enumType, ImageListControl control, string resourceKey)
	{
		control.Items.Clear();
		string text = null;
		string[] names = Enum.GetNames(enumType);
		foreach (string text2 in names)
		{
			text = GetMossChartGlobalResource(resourceKey, text2);
			if (enumType.Equals(typeof(Transparency)) && text2.Equals("Custom"))
			{
				control.Items.Add(new ImageListItem(text, text2, "Alfa50"));
			}
			else
			{
				control.Items.Add(new ImageListItem(text, text2, text2));
			}
		}
	}
}
