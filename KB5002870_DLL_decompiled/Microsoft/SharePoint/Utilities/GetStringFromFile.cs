using System;
using System.IO;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

public static class GetStringFromFile
{
	public static string GetStringFromResource(string resourceName)
	{
		try
		{
			using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
			using StreamReader streamReader = new StreamReader(stream);
			return streamReader.ReadToEnd();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(539349015u, ULSCat.msoulscat_Unknown, ULSTraceLevel.High, "Read embedded resource failed, ex: {0}", ex.Message);
			throw;
		}
	}
}
