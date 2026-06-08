using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design;

internal static class AccessPackageBuilder
{
	internal const string AppPackageNamespace = "http://schemas.microsoft.com/sharepoint/2012/app";

	private const int AccessPackagePartsCount = 12;

	private const string AccessAppIconName = "accessapp.png";

	private const string DataTrackingAppIconName = "datatrackingapp.png";

	private const string BlankWspName = "blank.wsp";

	private const string PartConfigurationNamespace = "http://schemas.microsoft.com/sharepoint/2012/app/partconfiguration";

	private const string RelationshipsBaseUri = "http://schemas.microsoft.com/sharepoint/2012/app/relationships/";

	private const string AppManifest_AppIcon_Relationship = "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-icon";

	private const string AppManifest_DacPart_Relationship = "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-dacpac";

	private const string AppManifest_Wsp_Relationship = "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-wsp";

	private const string Package_AppManifest_Relationship = "http://schemas.microsoft.com/sharepoint/2012/app/relationships/package-manifest";

	private const string PackagePart_PartConfig_Relationship = "http://schemas.microsoft.com/sharepoint/2012/app/relationships/partconfiguration";

	private const string DacPac_AppProperties_Relationship = "http://schemas.microsoft.com/sharepoint/2012/app/relationships/appproperties";

	private const string AppManifest_AppIcon_RelationshipId = "manifest-icon";

	private const string AppManifest_DAC_RelationshipId = "manifest-dacpac";

	private const string Package_AppManifest_RelationshipId = "package-manifest";

	private const string AppIconExtension = "text/png";

	private const string AppManifestExtension = "text/xml";

	private const string DacExtenstion = "application/dacpac";

	private const string PartConfigExtension = "text/xml";

	private const string WspExtension = "application/wsp";

	private const string PlainTextExtension = "text/plain";

	private static readonly Uri AccessAppIconUri = PackUriHelper.CreatePartUri(new Uri("accessapp.png", UriKind.Relative));

	private static readonly Uri DataTrackingAppIconUri = PackUriHelper.CreatePartUri(new Uri("datatrackingapp.png", UriKind.Relative));

	private static readonly Uri AppManifestUri = PackUriHelper.CreatePartUri(new Uri("appmanifest.xml", UriKind.Relative));

	private static readonly Uri DacConfigUri = PackUriHelper.CreatePartUri(new Uri("appdb.xml", UriKind.Relative));

	private static readonly Uri DacUri = PackUriHelper.CreatePartUri(new Uri("appdb.dacpac", UriKind.Relative));

	private static readonly Uri WspUri = PackUriHelper.CreatePartUri(new Uri("blank.wsp", UriKind.Relative));

	private static readonly Uri WspConfigUri = PackUriHelper.CreatePartUri(new Uri("blank.xml", UriKind.Relative));

	private static readonly Uri AppIconConfigUri = PackUriHelper.CreatePartUri(new Uri("accessappicon.xml", UriKind.Relative));

	private static readonly Uri AlchemyAppPropertiesUri = PackUriHelper.CreatePartUri(new Uri("alchemyappproperties.txt", UriKind.Relative));

	public static void ValidateAccessPackage(Stream appPackageStream)
	{
		ULS.SendTraceTag(2887822u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessPackageBuilder.ValidateAccessPackage: Validating the Access app package.");
		if (!IsValidAccessAppPackage(appPackageStream))
		{
			ULS.SendTraceTag(2887823u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "AccessPackageBuilder.ValidateAccessPackage: Failed to validate the Access app manifest.");
			throw new AccessException(AccessServerMessageId.TemplateNotCompatible);
		}
	}

	public static bool IsValidAccessAppPackage(Stream appPackageStream)
	{
		try
		{
			using Package package = Package.Open(appPackageStream);
			int optionalPartsCount = 0;
			return IsValidAccessAppIconAndIconConfigParts(package) && IsValidBlankWspAndWspConfigParts(package) && IsValidDacAndDacConfigParts(package, ref optionalPartsCount) && AppManifestManager.IsValidAccessAppManifest(package.GetPart(AppManifestUri).GetStream()) && package.GetParts().Count() == 12 + optionalPartsCount;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2887824u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessPackageBuilder.IsValidAccessAppPackage: Validating the Access app package threw an exception: {{{0}}}.", ex);
			if (ex is ArgumentNullException || ex is ArgumentException || ex is InvalidOperationException || ex is ObjectDisposedException || ex is IOException || ex is FileFormatException)
			{
				return false;
			}
			throw;
		}
	}

	internal static XmlWriterSettings GetXmlWriterSettings()
	{
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Indent = true;
		xmlWriterSettings.IndentChars = "  ";
		xmlWriterSettings.NewLineOnAttributes = true;
		return xmlWriterSettings;
	}

	internal static Guid CreateAlchemyPackage(Template template, string title, string cultureName, string collation, PageTemplateType pageTemplate, Dictionary<string, string> appProperties)
	{
		PackingInfo packingInfo = new PackingInfo(title, includeData: false, "Alchemy");
		packingInfo.PageTemplate = pageTemplate;
		packingInfo.AddProperties(appProperties);
		CreateBlankPackageWithPackingInfo(template, cultureName, collation, packingInfo);
		return packingInfo.ProductID;
	}

	internal static Guid CreateBlankPackage(Template template, string title, string cultureName, string collation, bool isAlchemy, PageTemplateType pageTemplate = PageTemplateType.None)
	{
		PackingInfo packingInfo = new PackingInfo(title, includeData: false, isAlchemy ? "Alchemy" : "Access");
		packingInfo.PageTemplate = pageTemplate;
		CreateBlankPackageWithPackingInfo(template, cultureName, collation, packingInfo);
		return packingInfo.ProductID;
	}

	internal static void CreateBlankPackageWithPackingInfo(Template template, string cultureName, string collation, PackingInfo info)
	{
		ULS.SendTraceTag(2887825u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessPackageBuilder.CreateBlankPackage: Creating a blank Access app package: {0}.", info.ProductID);
		using (Package package = Package.Open(template.Stream, FileMode.Create))
		{
			AddAppManifestPart(package, info.AppTitle, cultureName, info.ProductID, info.AppVersion, info.AppType);
			AddBlankWspAndWspConfigParts(package);
			AddEmptyDacAndDacConfigParts(package, collation, info.DacID, info.Properties);
			AddAccessAppIconAndIconConfigParts(package, info.PageTemplate);
		}
		ValidateAccessPackage(template.Stream);
	}

	internal static void AddDataToDacPart(Template template, DacManager dacManager)
	{
		using Package package = Package.Open(template.Stream, FileMode.Open);
		PackagePart part = package.GetPart(DacUri);
		dacManager.Extract(part.GetStream(FileMode.Create, FileAccess.ReadWrite));
	}

	internal static XElement ExtractAppManifest(Stream appPackageStream)
	{
		ULS.SendTraceTag(2929441u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessPackageBuilder.ExtractAppManifest: Extracting app manifest.");
		using Package package = Package.Open(appPackageStream);
		PackageRelationship packageRelationship = package.GetRelationshipsByType("http://schemas.microsoft.com/sharepoint/2012/app/relationships/package-manifest").First();
		PackagePart part = package.GetPart(packageRelationship.TargetUri);
		using Stream stream = part.GetStream();
		return XElement.Load(stream);
	}

	private static void AddAppManifestPart(Package package, string title, string locale, Guid packageId, string appVersion, string appType)
	{
		PackagePart packagePart = package.CreatePart(AppManifestUri, "text/xml");
		AppManifestManager.WriteSPAppManifest(title, packagePart.GetStream(), packageId, locale, appVersion, appType);
		package.CreateRelationship(packagePart.Uri, TargetMode.Internal, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/package-manifest", "package-manifest");
	}

	private static void AddEmptyDacAndDacConfigParts(Package package, string collation, Guid dacId, Dictionary<string, string> properties)
	{
		PackagePart packagePart = package.CreatePart(DacUri, "application/dacpac");
		PackagePart part = package.GetPart(AppManifestUri);
		part.CreateRelationship(packagePart.Uri, TargetMode.Internal, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-dacpac", "manifest-dacpac");
		PackagePart packagePart2 = package.CreatePart(DacConfigUri, "text/xml");
		WriteDacConfigWithCollation(packagePart2.GetStream(), collation, dacId);
		packagePart.CreateRelationship(packagePart2.Uri, TargetMode.Internal, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/partconfiguration");
		if (properties != null && properties.Count > 0)
		{
			PackagePart packagePart3 = package.CreatePart(AlchemyAppPropertiesUri, "text/plain");
			WriteAppProperties(packagePart3.GetStream(), properties);
			packagePart.CreateRelationship(packagePart3.Uri, TargetMode.Internal, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/appproperties");
		}
	}

	private static bool IsValidDacAndDacConfigParts(Package package, ref int optionalPartsCount)
	{
		PackagePart part = package.GetPart(DacUri);
		PackagePart part2 = package.GetPart(AppManifestUri);
		optionalPartsCount += part.GetRelationshipsByType("http://schemas.microsoft.com/sharepoint/2012/app/relationships/appproperties").Count();
		if (part2.RelationshipExists("manifest-dacpac") && part.GetRelationshipsByType("http://schemas.microsoft.com/sharepoint/2012/app/relationships/partconfiguration").Count() == 1)
		{
			return optionalPartsCount <= 1;
		}
		return false;
	}

	private static void AddBlankWspAndWspConfigParts(Package package)
	{
		using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("blank.wsp");
		PackagePart packagePart = package.CreatePart(WspUri, "application/wsp");
		stream.CopyTo(packagePart.GetStream());
		PackagePart part = package.GetPart(AppManifestUri);
		part.CreateRelationship(packagePart.Uri, TargetMode.Internal, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-wsp");
		PackagePart packagePart2 = package.CreatePart(WspConfigUri, "text/xml");
		WritePartConfig(packagePart2.GetStream());
		packagePart.CreateRelationship(packagePart2.Uri, TargetMode.Internal, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/partconfiguration");
	}

	private static bool IsValidBlankWspAndWspConfigParts(Package package)
	{
		PackagePart part = package.GetPart(WspUri);
		PackagePart part2 = package.GetPart(AppManifestUri);
		using (SHA256CryptoServiceProvider sHA256CryptoServiceProvider = new SHA256CryptoServiceProvider())
		{
			using Stream inputStream = part.GetStream();
			using Stream inputStream2 = Assembly.GetExecutingAssembly().GetManifestResourceStream("blank.wsp");
			if (part2.GetRelationshipsByType("http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-wsp").Count() == 1 && part.GetRelationshipsByType("http://schemas.microsoft.com/sharepoint/2012/app/relationships/partconfiguration").Count() == 1)
			{
				bool flag = sHA256CryptoServiceProvider.ComputeHash(inputStream).SequenceEqual(sHA256CryptoServiceProvider.ComputeHash(inputStream2));
				ULS.SendTraceTag(2887826u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessPackageBuilder.IsValidBlankWspAndWspConfigParts: Validating SHA256 Hash of the app's wsp stream. Result: {0}", flag);
				return flag;
			}
		}
		return false;
	}

	private static Uri GetAppIconUriForTemplate(PageTemplateType pageTemplate)
	{
		if (pageTemplate == PageTemplateType.DataCollection)
		{
			return DataTrackingAppIconUri;
		}
		return AccessAppIconUri;
	}

	private static string GetAppIconNameForTemplate(PageTemplateType pageTemplate)
	{
		if (pageTemplate == PageTemplateType.DataCollection)
		{
			return "datatrackingapp.png";
		}
		return "accessapp.png";
	}

	private static void AddAccessAppIconAndIconConfigParts(Package package, PageTemplateType pageTemplate)
	{
		using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(GetAppIconNameForTemplate(pageTemplate));
		Uri appIconUriForTemplate = GetAppIconUriForTemplate(pageTemplate);
		PackagePart packagePart = package.CreatePart(appIconUriForTemplate, "text/png");
		stream.CopyTo(packagePart.GetStream());
		PackagePart part = package.GetPart(AppManifestUri);
		part.CreateRelationship(packagePart.Uri, TargetMode.Internal, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-icon", "manifest-icon");
		PackagePart packagePart2 = package.CreatePart(AppIconConfigUri, "text/xml");
		WritePartConfig(packagePart2.GetStream());
		packagePart.CreateRelationship(packagePart2.Uri, TargetMode.Internal, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/partconfiguration");
	}

	private static bool IsValidAccessAppIconAndIconConfigParts(Package package)
	{
		Uri[] array = new Uri[2] { AccessAppIconUri, DataTrackingAppIconUri };
		Uri partUri = AccessAppIconUri;
		Uri[] array2 = array;
		foreach (Uri uri in array2)
		{
			if (package.PartExists(uri))
			{
				partUri = uri;
				break;
			}
		}
		PackagePart part = package.GetPart(partUri);
		PackagePart part2 = package.GetPart(AppManifestUri);
		if (part2.RelationshipExists("manifest-icon"))
		{
			return part.GetRelationshipsByType("http://schemas.microsoft.com/sharepoint/2012/app/relationships/partconfiguration").Count() == 1;
		}
		return false;
	}

	private static void WritePartConfig(Stream stream)
	{
		ULS.SendTraceTag(2887827u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "AccessPackageBuilder.WritePartConfig: Writing Access WSP Configuration");
		XNamespace xNamespace = "http://schemas.microsoft.com/sharepoint/2012/app/partconfiguration";
		using XmlWriter xmlWriter = XmlWriter.Create(stream, GetXmlWriterSettings());
		XElement xElement = new XElement(xNamespace + "AppPartConfig", new XElement(xNamespace + "Id", string.Concat("{", Guid.NewGuid(), "}")));
		xElement.WriteTo(xmlWriter);
		xmlWriter.Flush();
	}

	private static void WriteDacConfigWithCollation(Stream stream, string collation, Guid dacId)
	{
		ULS.SendTraceTag(2887828u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "AccessPackageBuilder.WritePartConfigWithCollation: Writing Access WSP Configuration");
		XNamespace xNamespace = "http://schemas.microsoft.com/sharepoint/2012/app/partconfiguration";
		using XmlWriter xmlWriter = XmlWriter.Create(stream, GetXmlWriterSettings());
		XElement xElement = new XElement(xNamespace + "AppPartConfig", new XElement(xNamespace + "Id", string.Concat("{", dacId, "}")), new XElement(xNamespace + "Settings", new XElement(xNamespace + "Setting", new XAttribute("Name", "Collation"), new XAttribute("Value", collation))));
		xElement.WriteTo(xmlWriter);
		xmlWriter.Flush();
	}

	private static void WriteAppProperties(Stream stream, Dictionary<string, string> appProperties)
	{
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(Dictionary<string, string>));
		dataContractJsonSerializer.WriteObject(stream, appProperties);
	}
}
