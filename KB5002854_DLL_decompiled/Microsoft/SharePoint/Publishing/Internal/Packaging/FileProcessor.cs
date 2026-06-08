using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Mobile;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class FileProcessor : ManifestElementRepresentingSPElementProcessor
{
	private ManifestElementProcessorBase parentModuleProcessor;

	private string fileUrl;

	private bool isMobileMappingsFile;

	private string filePath;

	internal FileProcessor(DesignPackageContext context, XElement element)
		: base(context, element, checkEveryManifestElement: false)
	{
		string attributeValue = DesignPackageUtilities.GetAttributeValue(base.Element, "Url");
		fileUrl = CommonUtilities.ConcatUrls(base.Context.CurrentModuleUrl, attributeValue);
		filePath = CommonUtilities.ConcatFileSystemPaths(base.Context.CurrentModulePath, DesignPackageUtilities.GetAttributeValue(base.Element, "Path", "Url"));
		AddUrlBasedDependency(fileUrl);
		AddFileSystemPathBasedDependency(filePath);
		parentModuleProcessor = base.Context.CurrentModuleProcessor;
		if (parentModuleProcessor is ModuleProcessor parent)
		{
			GhostedFileState ghostedState = GetGhostedState(context.Site, parent);
			base.Context.GhostedFileStates.Add(CommonUtilities.ConcatUrls(context.Site.ServerRelativeUrl, fileUrl).ToUpperInvariant(), ghostedState);
		}
		isMobileMappingsFile = attributeValue.Equals("__DeviceChannelMappings.aspx", StringComparison.OrdinalIgnoreCase);
	}

	private GhostedFileState GetGhostedState(SPSite site, ModuleProcessor parent)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (parent.IsGhostedModule)
		{
			return GhostedFileState.GhostedFile;
		}
		try
		{
			SPFile val = CommonUtilities.TryGetFileFromUrl(CommonUtilities.ConcatUrls(site.ServerRelativeUrl, fileUrl), site.RootWeb);
			if (val != null && val.Exists)
			{
				return ((val.CustomizedPageStatus & 2) != 0) ? GhostedFileState.GhostedFile : GhostedFileState.UnghostedFile;
			}
		}
		catch (Exception ex)
		{
			if (CommonUtilities.IsFatalException(ex))
			{
				throw;
			}
			ULS.SendTraceTag(2392483u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "[Design Package Export] Cannot fetch ghosted state for file: '{0}'", fileUrl);
		}
		return GhostedFileState.FileDoesNotExist;
	}

	internal override bool ShouldNodeBeExported()
	{
		bool flag = parentModuleProcessor.ShouldNodeBeExported();
		if (flag && base.Context.Site.IsSmallBusinessWebsite() && isMobileMappingsFile)
		{
			flag = false;
		}
		return flag;
	}

	protected override bool HasAnyValidRequiredChildren()
	{
		return true;
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		return new FileProcessor(context, element);
	}

	protected override void UpdateNodeForExport()
	{
		XAttribute xAttribute = base.Element.Attribute("ReplaceContent");
		if (xAttribute != null)
		{
			xAttribute.Value = "true";
		}
		else
		{
			xAttribute = new XAttribute("ReplaceContent", "true");
			base.Element.Add(xAttribute);
		}
		if (isMobileMappingsFile)
		{
			UpdateMobileMappingsFile();
		}
	}

	private void UpdateMobileMappingsFile()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		string text = DesignPackageUtilities.ReadAllTextFromFile(filePath, Microsoft.SharePoint.Publishing.Mobile.Utilities.Encoding);
		if (text != null)
		{
			Match match = Microsoft.SharePoint.Publishing.Mobile.Utilities.MappingsExtractorRegex.Match(text);
			if (match.Success)
			{
				XElement mappingsXml;
				try
				{
					mappingsXml = XElement.Parse(match.Groups[0].Value);
				}
				catch (XmlException ex)
				{
					ULS.SendExceptionTag(1861382u, ULSCat.msoulscat_CMS_Publishing, ex);
					string formattedString = Resources.GetFormattedString("ErrorMobileMappingsFileBroken", fileUrl);
					throw new SPException(formattedString, (Exception)ex);
				}
				UpdateMobileMappings(mappingsXml);
				string fileContent = Microsoft.SharePoint.Publishing.Mobile.Utilities.GenerateFileContent(mappingsXml, "~CustomMasterUrlForMapping");
				DesignPackageUtilities.WriteAllTextToFile(filePath, fileContent, Microsoft.SharePoint.Publishing.Mobile.Utilities.Encoding);
			}
			else
			{
				ULS.SendTraceTag(1861383u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "We can't process the following file for design package export: '{0}'. To reset the device channel mappings file, go to Master Page settings from Site Settings, and then click OK.", fileUrl);
			}
		}
		else
		{
			ULS.SendTraceTag(1861384u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Mappings file content could not be retrieved. Cannot process the file for design package export: '{0}'", fileUrl);
		}
	}

	private void UpdateMobileMappings(XElement mappingsXml)
	{
		List<XElement> list = new List<XElement>();
		XElement xElement = mappingsXml.Element("defaultChannelMapping");
		XAttribute attribute;
		if (xElement != null)
		{
			foreach (XElement item in xElement.Elements())
			{
				if (!DesignPackageUtilities.HasLocalName(item, "themedCssFolderUrl"))
				{
					GhostedFileState hrefGhostedFileState = GetHrefGhostedFileState(item, out attribute);
					if (hrefGhostedFileState != GhostedFileState.UnghostedFile)
					{
						list.Add(item);
					}
				}
			}
		}
		foreach (XElement item2 in mappingsXml.Descendants("masterUrl"))
		{
			GhostedFileState hrefGhostedFileState2 = GetHrefGhostedFileState(item2, out attribute);
			if (hrefGhostedFileState2 != GhostedFileState.UnghostedFile)
			{
				XElement xElement2 = item2.Ancestors("mapping").FirstOrDefault();
				if (xElement2 != null)
				{
					list.Add(xElement2);
				}
			}
		}
		foreach (XElement item3 in list)
		{
			item3.Remove();
		}
	}

	private GhostedFileState GetHrefGhostedFileState(XElement element, out XAttribute attribute)
	{
		attribute = null;
		if (element != null)
		{
			attribute = DesignPackageUtilities.GetAttribute(element, "href");
		}
		if (attribute == null)
		{
			return GhostedFileState.FileDoesNotExist;
		}
		return DesignPackageUtilities.GetGhostedFileState(base.Context, CommonUtilities.GetSiteRelativeUrlByTrimmingSiteToken(attribute.Value));
	}
}
