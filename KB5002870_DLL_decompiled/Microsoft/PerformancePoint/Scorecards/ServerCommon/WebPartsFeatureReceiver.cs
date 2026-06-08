using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

[CLSCompliant(false)]
public class WebPartsFeatureReceiver : SPFeatureReceiver
{
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		SPFeature feature = properties.Feature;
		object parent = feature.Parent;
		SPSite site = (SPSite)((parent is SPSite) ? parent : null);
		if (string.Equals(upgradeActionName, "SetImageNames", StringComparison.Ordinal))
		{
			UpgradeWebPartGalleryImages(site, parameters["FileNames"], parameters["ImageNames"]);
		}
	}

	private static void UpgradeWebPartGalleryImages(SPSite site, string fileNamesParameter, string imageNamesParameter)
	{
		string[] array = ParseParameterIntoArray(fileNamesParameter);
		string[] array2 = ParseParameterIntoArray(imageNamesParameter);
		if (array == null)
		{
			ULS.SendTraceTag(1731358055u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "fileNames is null");
			throw new ArgumentException("fileNames is null");
		}
		if (array2 == null || array.Length != array2.Length)
		{
			ULS.SendTraceTag(1731358056u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "imageNames is null");
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "imageNames is null"));
		}
		SPList val = null;
		SPFolder val2 = null;
		try
		{
			SPWeb rootWeb = site.RootWeb;
			_ = rootWeb.UICulture.LCID;
			val = rootWeb.GetCatalog((SPListTemplateType)113);
			val2 = val.RootFolder;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1731358057u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "No Web Part Gallery found for site {0}. {1}", new object[2] { site.ServerRelativeUrl, ex.Message }));
		}
		if (val2 == null)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i];
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			SPFile val3 = null;
			string text2 = array2[i];
			try
			{
				val3 = val2.Files[text];
			}
			catch (ArgumentException)
			{
			}
			catch (FileNotFoundException)
			{
			}
			if (val3 != null && (!(val3.Properties["CatalogIconImageUrl"] is string strB) || string.CompareOrdinal(text2, strB) != 0))
			{
				val3.Properties["CatalogIconImageUrl"] = text2;
				try
				{
					val3.Update();
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(1731358058u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An error occurred updating properties for file {0} in site {1}. {2}", new object[3]
					{
						text,
						site.ServerRelativeUrl,
						ex4.ToString()
					}));
				}
			}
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
