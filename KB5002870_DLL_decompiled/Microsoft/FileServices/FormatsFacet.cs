using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "formats", RequiredRight = ResourceRight.None, ServerTypeId = "AC1910A0-7EF7-44D6-8C86-D44669C91C9E", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class FormatsFacet
{
	[ClientCallableProperty(Name = "bin", RequiredRight = ResourceRight.None)]
	public FormatFacet BinaryFormat { get; internal set; }

	[ClientCallableProperty(Name = "jpg", RequiredRight = ResourceRight.None)]
	public FormatFacet JPGFormat { get; internal set; }

	[ClientCallableProperty(Name = "pdf", RequiredRight = ResourceRight.None)]
	public FormatFacet PDFFormat { get; internal set; }

	[ClientCallableProperty(Name = "officeBundleGenerate", RequiredRight = ResourceRight.None)]
	public FormatFacet OfficeBundleGenerate { get; internal set; }

	[ClientCallableProperty(Name = "officeBundleFragment", RequiredRight = ResourceRight.None)]
	public FormatFacet OfficeBundleFragment { get; internal set; }

	internal FormatsFacet()
	{
	}

	internal static FormatsFacet GetFormatsFacet(string pdfConversionUrl, string officeBundleFragment, string officeBundleGenerate, string itemUrlTemplatizedKey)
	{
		if (string.IsNullOrEmpty(pdfConversionUrl) && string.IsNullOrEmpty(officeBundleFragment) && string.IsNullOrEmpty(officeBundleGenerate))
		{
			return null;
		}
		FormatsFacet formatsFacet = new FormatsFacet();
		if (!string.IsNullOrEmpty(pdfConversionUrl))
		{
			formatsFacet.PDFFormat = FormatFacet.GetFormatFacet("application/pdf", SupportedFormatTypes.PDF, itemUrlTemplatizedKey, pdfConversionUrl);
		}
		if (!string.IsNullOrEmpty(officeBundleGenerate))
		{
			formatsFacet.OfficeBundleGenerate = FormatFacet.GetFormatFacet(null, SupportedFormatTypes.OfficeBundleGenerate, itemUrlTemplatizedKey, officeBundleGenerate);
		}
		if (!string.IsNullOrEmpty(officeBundleFragment))
		{
			formatsFacet.OfficeBundleFragment = FormatFacet.GetFormatFacet(null, SupportedFormatTypes.OfficeBundleFragment, itemUrlTemplatizedKey, officeBundleFragment);
		}
		return formatsFacet;
	}
}
