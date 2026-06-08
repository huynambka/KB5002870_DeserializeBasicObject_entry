using System.Globalization;
using System.IO;
using System.Reflection;
using System.Resources;

namespace Microsoft.AnalysisServices.Common;

public static class SatelliteAssembly
{
	public static Assembly GetClientSatelliteAssembly(Assembly assembly, CultureInfo culture)
	{
		CultureInfo neutralResourceCultureInfo = GetNeutralResourceCultureInfo(assembly);
		Assembly assembly2 = null;
		while (culture != CultureInfo.InvariantCulture && assembly2 == null)
		{
			if (neutralResourceCultureInfo.Equals(culture))
			{
				assembly2 = assembly;
				continue;
			}
			try
			{
				assembly2 = assembly.GetSatelliteAssembly(culture);
			}
			catch (FileNotFoundException)
			{
			}
			catch (FileLoadException)
			{
			}
			if (assembly2 == null)
			{
				culture = culture.Parent;
			}
		}
		if (assembly2 == null)
		{
			assembly2 = assembly;
		}
		return assembly2;
	}

	private static CultureInfo GetNeutralResourceCultureInfo(Assembly assembly)
	{
		CultureInfo result = CultureInfo.InvariantCulture;
		object[] customAttributes = assembly.GetCustomAttributes(typeof(NeutralResourcesLanguageAttribute), inherit: false);
		if (customAttributes.Length > 0 && customAttributes[0] is NeutralResourcesLanguageAttribute neutralResourcesLanguageAttribute)
		{
			result = new CultureInfo(neutralResourcesLanguageAttribute.CultureName);
		}
		return result;
	}
}
