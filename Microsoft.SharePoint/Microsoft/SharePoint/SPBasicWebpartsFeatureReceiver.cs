using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02003318 RID: 13080
	internal sealed class SPBasicWebpartsFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x0601EB6E RID: 125806 RVA: 0x00A8D088 File Offset: 0x00A8B288
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			SPFeature feature = properties.Feature;
			SPSite spsite = feature.Parent as SPSite;
			if (spsite != null)
			{
				if (string.Equals(upgradeActionName, "SetGroupNames", StringComparison.Ordinal))
				{
					SPBasicWebpartsFeatureReceiver.UpgradeWebPartGalleryGroups(spsite, parameters["FileNames"], parameters["GroupNames"]);
					return;
				}
				if (string.Equals(upgradeActionName, "RemoveWebPartsFromGallery", StringComparison.Ordinal))
				{
					SPBasicWebpartsFeatureReceiver.RemoveWebPartsFromGallery(spsite, parameters["WebPartNames"]);
				}
			}
		}

		// Token: 0x0601EB6F RID: 125807 RVA: 0x00A8D0F8 File Offset: 0x00A8B2F8
		internal static void UpgradeWebPartGalleryGroups(SPSite site, string fileNamesParameter, string groupNamesParameter)
		{
			string[] array = SPBasicWebpartsFeatureReceiver.ParseParameterIntoArray(fileNamesParameter);
			string[] array2 = SPBasicWebpartsFeatureReceiver.ParseParameterIntoArray(groupNamesParameter);
			if (array == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1731277684U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "fileNamesParameter", typeof(ArgumentException));
			}
			if (array2 == null || array.Length != array2.Length)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1731277685U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "groupNames", typeof(ArgumentException));
			}
			uint num = 0U;
			SPFolder spfolder = null;
			try
			{
				SPWeb rootWeb = site.RootWeb;
				num = (uint)rootWeb.UICulture.LCID;
				SPList catalog = rootWeb.GetCatalog(SPListTemplateType.WebPartCatalog);
				spfolder = catalog.RootFolder;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1731277686U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "No Web Part Gallery found for site {0}. {1}", new object[] { site.ServerRelativeUrl, ex.Message }));
			}
			if (spfolder != null)
			{
				string text = null;
				string text2 = null;
				for (int i = 0; i < array.Length; i++)
				{
					string text3 = array[i];
					if (!string.IsNullOrEmpty(text3))
					{
						SPFile spfile = null;
						if (string.CompareOrdinal(text2, array2[i]) != 0)
						{
							text2 = array2[i];
							text = SPUtility.GetLocalizedString(text2, null, num);
						}
						try
						{
							spfile = spfolder.Files[text3];
						}
						catch (ArgumentException)
						{
						}
						catch (FileNotFoundException)
						{
						}
						if (spfile != null)
						{
							string text4 = spfile.Properties["Group"] as string;
							if (text4 == null || string.CompareOrdinal(text, text4) != 0)
							{
								spfile.Properties["Group"] = text;
								try
								{
									spfile.Update();
								}
								catch (Exception ex2)
								{
									ULS.SendTraceTag(1731277687U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An error occured updating properties for file {0} in site {1}. {2}", new object[]
									{
										text3,
										site.ServerRelativeUrl,
										ex2.ToString()
									}));
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0601EB70 RID: 125808 RVA: 0x00A8D308 File Offset: 0x00A8B508
		internal static void RemoveWebPartsFromGallery(SPSite site, string webPartNamesParameter)
		{
			string[] array = SPBasicWebpartsFeatureReceiver.ParseParameterIntoArray(webPartNamesParameter);
			if (array == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(2433186U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "webPartNamesParameter", typeof(ArgumentException));
			}
			SPList catalog = site.GetCatalog(SPListTemplateType.WebPartCatalog);
			if (catalog != null)
			{
				SPListItemCollection items = catalog.Items;
				for (int i = items.Count - 1; i >= 0; i--)
				{
					string name = items[i].Name;
					if (Array.IndexOf<string>(array, name) >= 0)
					{
						items.Delete(i);
						ULS.SendTraceTag(2433187U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Deleted from WebPart Gallery: {0}", new object[] { name });
					}
				}
				return;
			}
			ULS.SendTraceTag(2433216U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "No Web Part Gallery found for site {0}", new object[] { site.ServerRelativeUrl }));
		}

		// Token: 0x0601EB71 RID: 125809 RVA: 0x00A8D3E0 File Offset: 0x00A8B5E0
		private static string[] ParseParameterIntoArray(string parameter)
		{
			string[] array = null;
			if (!string.IsNullOrEmpty(parameter))
			{
				array = parameter.Trim().Split(new char[] { '|' });
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = array[i].Trim();
				}
			}
			return array;
		}
	}
}
