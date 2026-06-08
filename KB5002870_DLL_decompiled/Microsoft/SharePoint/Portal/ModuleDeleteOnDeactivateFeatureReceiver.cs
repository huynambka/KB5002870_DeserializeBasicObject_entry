using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ModuleDeleteOnDeactivateFeatureReceiver : SPFeatureReceiver
{
	private SPLog m_log;

	private SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(((object)this).GetType());
			}
			return m_log;
		}
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		SPFeature feature = properties.Feature;
		SPFeatureDefinition definition = properties.Definition;
		object parent = feature.Parent;
		if (parent == null)
		{
			ULS.SendTraceTag(946433141u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "ModuleDeleteOnDeactivateFeatureReceiver attempted to uninstall all modules from feature {0} but could not determine the scope of this feature because its Parent property was not set.", new object[1] { feature.DefinitionId }));
			return;
		}
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			SPSite val2 = (SPSite)((parent is SPSite) ? parent : null);
			if (val2 != null)
			{
				val = val2.RootWeb;
			}
		}
		if (val == null)
		{
			ULS.SendTraceTag(946433142u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "ModuleDeleteOnDeactivateFeatureReceiver attempted to uninstall all modules from feature {0} but the scope at which this feature was activated ({1}) is neither a site nor a web.", new object[2] { feature.DefinitionId, parent }));
			return;
		}
		foreach (SPElementDefinition item in (IEnumerable)definition.GetElementDefinitions(CultureInfo.InvariantCulture))
		{
			SPElementDefinition val3 = item;
			if (string.Compare(val3.ElementType, "Module", StringComparison.OrdinalIgnoreCase) == 0)
			{
				DeleteFilesFromModule(val, feature, val3);
			}
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	private static void DeleteFilesFromModule(SPWeb web, SPFeature feature, SPElementDefinition moduleDef)
	{
		XmlNode xmlDefinition = moduleDef.XmlDefinition;
		if (string.Compare(xmlDefinition.Name, "Module", StringComparison.OrdinalIgnoreCase) != 0)
		{
			ULS.SendTraceTag(946433144u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "ModuleDeleteOnDeactivateFeatureReceiver attempted to delete all files from an SPElementDefinition which is does not appear to be a Module. The root tag name of the SPElementDefinition was \"{0}\". The parent SPFeature is {0}.", new object[1] { xmlDefinition.Name }));
			return;
		}
		string attribute = GetAttribute(feature, xmlDefinition, "Url", expected: true);
		if (attribute == null)
		{
			return;
		}
		string text = web.Url.TrimEnd('/') + "/" + attribute.TrimEnd('/');
		foreach (XmlNode childNode in xmlDefinition.ChildNodes)
		{
			if (string.Compare(childNode.Name, "File", StringComparison.OrdinalIgnoreCase) == 0)
			{
				string attribute2 = GetAttribute(feature, childNode, "Url", expected: true);
				if (attribute2 != null)
				{
					DeleteFile(web, text + "/" + attribute2);
				}
			}
		}
	}

	private static void DeleteFile(SPWeb web, string fileUrl)
	{
		try
		{
			SPFile file = web.GetFile(fileUrl);
			file.Delete();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(946433145u, ULSCat.msoulscat_SPS_BusinessData, ex, "An error occurred while deleting file \"{0}\".", fileUrl);
		}
	}

	private static string GetAttribute(SPFeature feature, XmlNode node, string attributeName, bool expected)
	{
		XmlAttribute xmlAttribute = node.Attributes[attributeName];
		string text = null;
		if (xmlAttribute == null || string.IsNullOrEmpty(text = xmlAttribute.Value))
		{
			text = null;
			if (expected)
			{
				ULS.SendTraceTag(946433146u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "ModuleDeleteOnDeactivateFeatureReceiver could not find the \"{0}\" attribute in the XML definition of the module. The SPFeature is {1}.", new object[2] { attributeName, feature.DefinitionId }));
			}
		}
		return text;
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		SPFeature feature = properties.Feature;
		object parent = feature.Parent;
		SPSite site = (SPSite)((parent is SPSite) ? parent : null);
		if (string.Equals(upgradeActionName, "SetGroupNames", StringComparison.Ordinal))
		{
			UpgradeWebPartGalleryGroups(site, parameters["FileNames"], parameters["GroupNames"], parameters["Titles"], parameters["Descriptions"]);
		}
		if (string.Equals(upgradeActionName, "RemoveBIWebparts", StringComparison.Ordinal))
		{
			RemoveWebPartsFromWebPartGallery(site, parameters["WebPartNames"]);
		}
		if (string.Equals(upgradeActionName, "DeactivateSelf", StringComparison.Ordinal))
		{
			DeactivateSelf(properties, site);
		}
		if (string.Equals(upgradeActionName, "DeleteFiles", StringComparison.Ordinal))
		{
			DeleteFiles(site, parameters["FileNames"]);
		}
	}

	private static void RemoveWebPartsFromWebPartGallery(SPSite site, string webPartNamesParameter)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		string[] array = ParseParameterIntoArray(webPartNamesParameter);
		if (array == null)
		{
			ULS.SendTraceTag(1393806u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "webPartNamesParameter is null");
			throw new ArgumentException("webPartNamesParameter is null");
		}
		SPList val = null;
		try
		{
			SPWeb rootWeb = site.RootWeb;
			val = rootWeb.GetCatalog((SPListTemplateType)113);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1393807u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "No Web Part Gallery found for site {0}. {1}", new object[2] { site.ServerRelativeUrl, ex.Message }));
		}
		if (val == null)
		{
			return;
		}
		List<Guid> list = new List<Guid>();
		foreach (SPListItem item2 in (SPBaseCollection)val.Items)
		{
			SPListItem item = item2;
			Predicate<string> match = (string p) => p.Equals(item.Name, StringComparison.OrdinalIgnoreCase);
			if (Array.Exists(array, match))
			{
				list.Add(item.UniqueId);
			}
		}
		foreach (Guid item3 in list)
		{
			try
			{
				((SPItem)val.Items[item3]).Delete();
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1393808u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An error occured deleting the webpart {0} in site {1}. {2}", new object[3]
				{
					item3.ToString(),
					site.ServerRelativeUrl,
					ex2.ToString()
				}));
			}
		}
	}

	private static void UpgradeWebPartGalleryGroups(SPSite site, string fileNamesParameter, string groupNamesParameter, string titlesParameter, string descriptionsParameter)
	{
		string[] array = ParseParameterIntoArray(fileNamesParameter);
		string[] array2 = ParseParameterIntoArray(groupNamesParameter);
		string[] array3 = ParseParameterIntoArray(titlesParameter);
		string[] array4 = ParseParameterIntoArray(descriptionsParameter);
		if (array == null)
		{
			ULS.SendTraceTag(1731342392u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "fileNamesParameter is null");
			throw new ArgumentException("fileNamesParameter is null");
		}
		if (array3 == null)
		{
			ULS.SendTraceTag(1731342393u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "titlesParameter is null");
			throw new ArgumentException("titlesParameter is null");
		}
		if (array4 == null)
		{
			ULS.SendTraceTag(1731342433u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "descriptionsParameter is null");
			throw new ArgumentException("descriptionsParameter is null");
		}
		if (array2 == null)
		{
			ULS.SendTraceTag(1731342434u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "groupNamesParameter is null");
			throw new ArgumentException("groupNamesParameter is null");
		}
		if (array.Length != array2.Length || array.Length != array3.Length || array.Length != array4.Length)
		{
			ULS.SendTraceTag(1731342435u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "all the parameters should have same number of items");
			throw new ArgumentException("all the parameters should have same number of items");
		}
		uint num = 0u;
		SPList val = null;
		SPFolder val2 = null;
		checked
		{
			try
			{
				SPWeb rootWeb = site.RootWeb;
				num = (uint)rootWeb.UICulture.LCID;
				val = rootWeb.GetCatalog((SPListTemplateType)113);
				val2 = val.RootFolder;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1731342436u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "No Web Part Gallery found for site {0}. {1}", new object[2] { site.ServerRelativeUrl, ex.Message }));
			}
			if (val2 == null)
			{
				return;
			}
			string value = null;
			string text = null;
			string text2 = null;
			string text3 = null;
			for (int i = 0; i < array.Length; i++)
			{
				string text4 = array[i];
				if (string.IsNullOrEmpty(text4))
				{
					continue;
				}
				SPFile val3 = null;
				if (string.CompareOrdinal(text, array2[i]) != 0)
				{
					text = array2[i];
					value = SPUtility.GetLocalizedString(text, (string)null, num);
				}
				text2 = SPUtility.GetLocalizedString(array3[i], (string)null, num);
				text3 = SPUtility.GetLocalizedString(array4[i], (string)null, num);
				try
				{
					val3 = val2.Files[text4];
				}
				catch (ArgumentException)
				{
				}
				catch (FileNotFoundException)
				{
				}
				if (val3 != null)
				{
					val3.Properties["Group"] = value;
					val3.Properties["Title"] = text2;
					val3.Properties["Description"] = text3;
					try
					{
						val3.Update();
					}
					catch (Exception ex4)
					{
						ULS.SendTraceTag(1731342437u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "An error occured updating properties for file {0} in site {1}. {2}", new object[3]
						{
							text4,
							site.ServerRelativeUrl,
							ex4.ToString()
						}));
					}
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
			for (int i = 0; i < array.Length; i = checked(i + 1))
			{
				array[i] = array[i].Trim();
			}
		}
		return array;
	}

	private void DeactivateSelf(SPFeatureReceiverProperties properties, SPSite site)
	{
		try
		{
			SPFeature feature = properties.Feature;
			Guid definitionId = feature.DefinitionId;
			Log.InfoTag(2467846u, "Deactivating feature {0} on site {1}", new object[2] { definitionId, site.Url });
			site.Features.Remove(definitionId, true);
			Log.InfoTag(2467847u, "Deactivated feature {0} on site {1}", new object[2] { definitionId, site.Url });
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendExceptionTag(894336u, ULSCat.msoulscat_SPS_BusinessData, ex);
		}
		catch (InvalidOperationException ex2)
		{
			ULS.SendExceptionTag(894337u, ULSCat.msoulscat_SPS_BusinessData, ex2);
		}
	}

	private void DeleteFiles(SPSite site, string filePathsParameter)
	{
		Log.InfoTag(2467848u, "Entering DeleteFiles with parameter {0} for site {1}", new object[2] { filePathsParameter, site.Url });
		string[] array = ParseParameterIntoArray(filePathsParameter);
		SPWeb rootWeb = site.RootWeb;
		string[] array2 = array;
		foreach (string text in array2)
		{
			Log.InfoTag(2467849u, "Deleting file {0} from web {1}", new object[2] { text, rootWeb.Url });
			DeleteFile(rootWeb, SPUtility.ConcatUrls(rootWeb.Url, text));
		}
		Log.InfoTag(2467850u, "Exiting DeleteFiles for site {0}", new object[1] { site.Url });
	}
}
