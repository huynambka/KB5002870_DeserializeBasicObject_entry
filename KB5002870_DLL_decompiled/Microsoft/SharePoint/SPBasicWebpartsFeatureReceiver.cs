using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class SPBasicWebpartsFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		SPFeature feature = properties.Feature;
		if (feature.Parent is SPSite site)
		{
			if (string.Equals(upgradeActionName, "SetGroupNames", StringComparison.Ordinal))
			{
				UpgradeWebPartGalleryGroups(site, parameters["FileNames"], parameters["GroupNames"]);
			}
			else if (string.Equals(upgradeActionName, "RemoveWebPartsFromGallery", StringComparison.Ordinal))
			{
				RemoveWebPartsFromGallery(site, parameters["WebPartNames"]);
			}
		}
	}

	internal static void UpgradeWebPartGalleryGroups(SPSite site, string fileNamesParameter, string groupNamesParameter)
	{
		string[] array = ParseParameterIntoArray(fileNamesParameter);
		string[] array2 = ParseParameterIntoArray(groupNamesParameter);
		if (array == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1731277684u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "fileNamesParameter", typeof(ArgumentException));
		}
		if (array2 == null || array.Length != array2.Length)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1731277685u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "groupNames", typeof(ArgumentException));
		}
		uint language = 0u;
		SPList sPList = null;
		SPFolder sPFolder = null;
		try
		{
			SPWeb rootWeb = site.RootWeb;
			language = (uint)rootWeb.UICulture.LCID;
			sPList = rootWeb.GetCatalog(SPListTemplateType.WebPartCatalog);
			sPFolder = sPList.RootFolder;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1731277686u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "No Web Part Gallery found for site {0}. {1}", new object[2] { site.ServerRelativeUrl, ex.Message }));
		}
		if (sPFolder == null)
		{
			return;
		}
		string text = null;
		string text2 = null;
		for (int i = 0; i < array.Length; i++)
		{
			string text3 = array[i];
			if (string.IsNullOrEmpty(text3))
			{
				continue;
			}
			SPFile sPFile = null;
			if (string.CompareOrdinal(text2, array2[i]) != 0)
			{
				text2 = array2[i];
				text = SPUtility.GetLocalizedString(text2, null, language);
			}
			try
			{
				sPFile = sPFolder.Files[text3];
			}
			catch (ArgumentException)
			{
			}
			catch (FileNotFoundException)
			{
			}
			if (sPFile != null && (!(sPFile.Properties["Group"] is string strB) || string.CompareOrdinal(text, strB) != 0))
			{
				sPFile.Properties["Group"] = text;
				try
				{
					sPFile.Update();
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(1731277687u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An error occured updating properties for file {0} in site {1}. {2}", new object[3]
					{
						text3,
						site.ServerRelativeUrl,
						ex4.ToString()
					}));
				}
			}
		}
	}

	internal static void RemoveWebPartsFromGallery(SPSite site, string webPartNamesParameter)
	{
		string[] array = ParseParameterIntoArray(webPartNamesParameter);
		if (array == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(2433186u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "webPartNamesParameter", typeof(ArgumentException));
		}
		SPList catalog = site.GetCatalog(SPListTemplateType.WebPartCatalog);
		if (catalog != null)
		{
			SPListItemCollection items = catalog.Items;
			for (int num = items.Count - 1; num >= 0; num--)
			{
				string name = items[num].Name;
				if (Array.IndexOf(array, name) >= 0)
				{
					items.Delete(num);
					ULS.SendTraceTag(2433187u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Deleted from WebPart Gallery: {0}", name);
				}
			}
		}
		else
		{
			ULS.SendTraceTag(2433216u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "No Web Part Gallery found for site {0}", new object[1] { site.ServerRelativeUrl }));
		}
	}

	private static string[] ParseParameterIntoArray(string parameter)
	{
		string[] array = null;
		if (!string.IsNullOrEmpty(parameter))
		{
			array = parameter.Trim().Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = array[i].Trim();
			}
		}
		return array;
	}
}
