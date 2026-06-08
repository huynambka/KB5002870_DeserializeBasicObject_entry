using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class RowProcessor : ManifestElementRepresentingSPElementProcessor
{
	private ManifestElementProcessorBase parentListInstanceProcessor;

	private string listItemUrl;

	internal RowProcessor(DesignPackageContext context, XElement element)
		: base(context, element, checkEveryManifestElement: false)
	{
		listItemUrl = CommonUtilities.ConcatUrls(base.Context.CurrentListInstanceUrl, GetListRelativeListItemUrl(element));
		AddUrlBasedDependency(listItemUrl);
		base.ExpectedChildren = new string[1] { "Field" };
		parentListInstanceProcessor = base.Context.CurrentListInstanceProcessor;
	}

	private static string GetListRelativeListItemUrl(XElement element)
	{
		string text = null;
		string text2 = null;
		foreach (XElement item in element.Elements())
		{
			if (DesignPackageUtilities.GetAttributeValue(item, "Name").Equals("FileLeafRef"))
			{
				text = item.Value;
			}
			if (DesignPackageUtilities.GetAttributeValue(item, "Name").Equals("FileDirRef"))
			{
				text2 = item.Value;
			}
			if (text2 != null && text != null)
			{
				break;
			}
		}
		if (text2 != null)
		{
			return CommonUtilities.ConcatUrls(text2, text);
		}
		return text;
	}

	internal override bool ShouldNodeBeExported()
	{
		bool isspElementValid = parentListInstanceProcessor.ShouldNodeBeExported();
		DetermineSPElementValidity(ref isspElementValid);
		return isspElementValid;
	}

	protected override void DetermineSPElementValidity(ref bool isElementValid)
	{
		base.DetermineSPElementValidity(ref isElementValid);
		if (isElementValid && base.Context.Site.IsSmallBusinessWebsite() && DesignPackageUtilities.IsElementPartOfDesignGalleryList(base.Element))
		{
			ULS.SendTraceTag(2152604u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "[Design Package Export] DetermineSPElementValidity for element '{0}'.", base.Element);
			isElementValid = DesignPackageUtilities.ShouldComposedLookItemBeIncludedInPackage(base.Element);
		}
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		return new RowProcessor(context, element);
	}

	protected override void UpdateNodeForExport()
	{
		if (base.Context.Site.IsSmallBusinessWebsite() && DesignPackageUtilities.IsElementPartOfDesignGalleryList(base.Element))
		{
			XElement fieldFromRowElement = DesignPackageUtilities.GetFieldFromRowElement(base.Element, "IncludeInPackage");
			if (fieldFromRowElement != null)
			{
				ULS.SendTraceTag(1713412u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "[Design Package Export] Update node in Design gallery list - Set IncludeInPackage = FALSE for element. '{0}'.", base.Element.Attribute("Title") ?? base.Element.FirstAttribute);
				fieldFromRowElement.Value = "FALSE";
			}
			else
			{
				DesignPackageUtilities.AddFieldToRowElement(base.Element, "IncludeInPackage", "FALSE");
			}
			base.Element.Add(new XElement(DesignPackageUtilities.SharePointXNamespace + "Field", base.Context.PackageInfo.PackageGuid, new XAttribute("Name", "PackageGuid")));
			base.Element.Add(new XElement(DesignPackageUtilities.SharePointXNamespace + "Field", base.Context.PackageInfo.PackageName, new XAttribute("Name", "PackageName")));
			base.Element.Add(new XElement(DesignPackageUtilities.SharePointXNamespace + "Field", DesignPackageUtilities.GetPackageVersionFolderName(base.Context.PackageInfo), new XAttribute("Name", "PackageVersion")));
		}
	}
}
