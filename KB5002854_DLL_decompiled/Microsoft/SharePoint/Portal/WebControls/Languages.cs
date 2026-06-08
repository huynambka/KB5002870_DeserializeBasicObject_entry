using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class Languages
{
	internal static Dictionary<int, string> GetLanguages()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		try
		{
			SPGlobalAdmin val = new SPGlobalAdmin();
			string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("Template", SPUtility.ContextCompatibilityLevel);
			versionedGenericSetupPath = Path.Combine(versionedGenericSetupPath, val.ServerLanguage.LCID.ToString(CultureInfo.InvariantCulture));
			versionedGenericSetupPath = Path.Combine(versionedGenericSetupPath, "xml");
			versionedGenericSetupPath = Path.Combine(versionedGenericSetupPath, "rgnlstng.xml");
			using XmlTextReader xmlTextReader = new XmlTextReader(versionedGenericSetupPath);
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.Name == "Language")
				{
					try
					{
						string attribute = xmlTextReader.GetAttribute("Name");
						int key = Convert.ToInt32(xmlTextReader.GetAttribute("ID"), CultureInfo.InvariantCulture);
						dictionary.Add(key, attribute);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1681155187u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Languages: List of languages from XML returned invalid data, ignored: {0}.", ex);
					}
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1681155188u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Languages: Failed to load list of languages from XML: {0}.", ex2);
		}
		return dictionary;
	}
}
