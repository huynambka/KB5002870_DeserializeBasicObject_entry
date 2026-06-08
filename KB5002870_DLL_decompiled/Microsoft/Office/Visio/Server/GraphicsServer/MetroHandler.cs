using System;
using System.IO;
using System.IO.Packaging;
using System.ServiceModel;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class MetroHandler
{
	private const string ExtendedPropertiesRelationshipType = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/extended-properties";

	private const string CustomPropertiesRelationshipType = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/custom-properties";

	private const string ImageRelationshipType = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image";

	private const string FontRelationshipType = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/font";

	private const string DocumentAppTarget = "/docProps/app.xml";

	private const int MajorVersion = 14;

	private const int MinorVersion = 0;

	private const int CurrentDocVersion = 14;

	private const int MinimumDocVersion = 14;

	private ulong indexOfProcessingPage;

	public static void Update(Stream stream, PublishedDiagram publishedDiagram)
	{
		ULS.SendTraceTag(1681160826u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "Entering MetroHandler.Update");
		using Package package = Package.Open(stream, FileMode.Open, FileAccess.ReadWrite);
		PackagePart packagePart = null;
		PackagePart packagePart2 = null;
		Uri uri = null;
		foreach (PackageRelationship relationship in package.GetRelationships())
		{
			uri = PackUriHelper.ResolvePartUri(new Uri("/", UriKind.Relative), relationship.TargetUri);
			packagePart = package.GetPart(uri);
			UpdatePart(packagePart, relationship.RelationshipType, publishedDiagram);
			Uri uri2 = null;
			foreach (PackageRelationship relationship2 in packagePart.GetRelationships())
			{
				uri2 = PackUriHelper.ResolvePartUri(packagePart.Uri, relationship2.TargetUri);
				packagePart2 = package.GetPart(uri2);
				UpdatePart(packagePart2, relationship2.RelationshipType, publishedDiagram);
			}
		}
		package.Flush();
	}

	public void ProcessMetroPackage(Stream stream, PublishedDiagram publishedDiagram, bool needXml, HighContrastSettings hcSettings)
	{
		ULS.SendTraceTag(1647601777u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "Entering MetroHandler.ProcessMetroPackage");
		using Package package = Package.Open(stream);
		PackagePart packagePart = null;
		PackagePart packagePart2 = null;
		Uri uri = new Uri("/docProps/app.xml", UriKind.Relative);
		packagePart = package.GetPart(uri);
		ProcessPart(packagePart, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/extended-properties", publishedDiagram, needXml, hcSettings);
		int num = CheckValidVersion(publishedDiagram);
		if (num != 0)
		{
			ULS.SendTraceTag(1681091944u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "The version of the document (Version: {0}) is incompatible with the server (Version: {1}.{2}.{3})", publishedDiagram.VGSApp.DocVersion, 14, 0, 14);
			if (num > 0)
			{
				throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)17));
			}
			throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)21));
		}
		Uri uri2 = null;
		foreach (PackageRelationship relationship in package.GetRelationships())
		{
			uri2 = PackUriHelper.ResolvePartUri(new Uri("/", UriKind.Relative), relationship.TargetUri);
			if (uri2.Equals(uri))
			{
				continue;
			}
			packagePart = package.GetPart(uri2);
			ProcessPart(packagePart, relationship.RelationshipType, publishedDiagram, needXml, hcSettings);
			Uri uri3 = null;
			foreach (PackageRelationship relationship2 in packagePart.GetRelationships())
			{
				uri3 = PackUriHelper.ResolvePartUri(packagePart.Uri, relationship2.TargetUri);
				packagePart2 = package.GetPart(uri3);
				ProcessPart(packagePart2, relationship2.RelationshipType, publishedDiagram, needXml, hcSettings);
			}
		}
		publishedDiagram.DetermineStaticPages();
	}

	internal static void CopyStringToStream(string str, Stream stream)
	{
		if (stream.Length != str.Length)
		{
			stream.SetLength(str.Length);
		}
		stream.Write(Encoding.UTF8.GetBytes(str), 0, str.Length);
	}

	private static string PartNameHelper(PackagePart packagePart)
	{
		char[] anyOf = new char[1] { '/' };
		int num = packagePart.Uri.ToString().LastIndexOfAny(anyOf);
		return packagePart.Uri.ToString().Remove(0, checked(num + 1));
	}

	private static ulong FindIndex(string str)
	{
		int startIndex = str.IndexOfAny(new char[1] { '.' });
		string text = str.Remove(startIndex);
		CharEnumerator enumerator = text.GetEnumerator();
		int num = 0;
		while (enumerator.MoveNext() && (enumerator.Current < '0' || enumerator.Current > '9'))
		{
			num = checked(num + 1);
		}
		string text2 = text.Remove(0, num);
		if (text2.Length == 0)
		{
			return 0uL;
		}
		return ulong.Parse(text2, null);
	}

	private static VGSDataType FindDataType(string str)
	{
		if (str.StartsWith(PublishedDiagram.VGSDataTypeNames[0], StringComparison.Ordinal))
		{
			return VGSDataType.ShapeGraphic;
		}
		if (str.StartsWith(PublishedDiagram.VGSDataTypeNames[1], StringComparison.Ordinal))
		{
			return VGSDataType.ShapeInfo;
		}
		if (str.StartsWith(PublishedDiagram.VGSDataTypeNames[2], StringComparison.Ordinal))
		{
			return VGSDataType.ShapeTextBinding;
		}
		if (str.StartsWith(PublishedDiagram.VGSDataTypeNames[3], StringComparison.Ordinal))
		{
			return VGSDataType.ShapeOutline;
		}
		if (str.StartsWith(PublishedDiagram.VGSDataTypeNames[4], StringComparison.Ordinal))
		{
			return VGSDataType.DataConnection;
		}
		if (str.StartsWith(PublishedDiagram.VGSDataTypeNames[5], StringComparison.Ordinal))
		{
			return VGSDataType.DataBinding;
		}
		if (str.StartsWith(PublishedDiagram.VGSDataTypeNames[7], StringComparison.Ordinal))
		{
			return VGSDataType.DataGraphicDefinition;
		}
		if (str.StartsWith(PublishedDiagram.VGSDataTypeNames[6], StringComparison.Ordinal))
		{
			return VGSDataType.DataGraphic;
		}
		if (str.StartsWith(PublishedDiagram.VGSDataTypeNames[10], StringComparison.Ordinal))
		{
			return VGSDataType.App;
		}
		return VGSDataType.None;
	}

	private static int CheckValidVersion(PublishedDiagram publishedDiagram)
	{
		int result = 0;
		Version version;
		Version version2;
		try
		{
			version = new Version(publishedDiagram.VGSApp.DocVersion);
			version2 = new Version(version.Major, version.Minor);
		}
		catch (Exception)
		{
			return -1;
		}
		Version version3 = new Version(14, 0, 14);
		Version version4 = new Version(14, 0);
		if (version2 != version4)
		{
			result = 1;
		}
		else if (version < version3)
		{
			result = -1;
		}
		return result;
	}

	private static void UpdatePart(PackagePart packagePart, string relationshipType, PublishedDiagram publishedDiagram)
	{
		string partPath = PartNameHelper(packagePart);
		switch (relationshipType)
		{
		case "http://schemas.openxmlformats.org/officeDocument/2006/relationships/custom-properties":
		case "http://schemas.openxmlformats.org/officeDocument/2006/relationships/extended-properties":
			UpdateStream(partPath, packagePart.GetStream(), publishedDiagram);
			break;
		case "http://schemas.openxmlformats.org/officeDocument/2006/relationships/font":
			break;
		default:
			_ = relationshipType == "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image";
			break;
		}
	}

	private static void UpdateStream(string partPath, Stream stream, PublishedDiagram publishedDiagram)
	{
		ulong pageIndex = FindIndex(partPath);
		switch (FindDataType(partPath))
		{
		case VGSDataType.ShapeGraphic:
			CopyStringToStream(publishedDiagram.GetPage(pageIndex).VGSShapeGraphic, stream);
			break;
		case VGSDataType.ShapeInfo:
			CopyStringToStream(publishedDiagram.GetPage(pageIndex).VGSShapeInfo.XmlString, stream);
			break;
		case VGSDataType.ShapeTextBinding:
			CopyStringToStream(publishedDiagram.GetPage(pageIndex).VGSShapeTextBinding.XmlString, stream);
			break;
		case VGSDataType.ShapeOutline:
			CopyStringToStream(publishedDiagram.GetPage(pageIndex).VGSShapeOutline, stream);
			break;
		case VGSDataType.DataConnection:
			CopyStringToStream(publishedDiagram.VGSDataConnection, stream);
			break;
		case VGSDataType.DataBinding:
			CopyStringToStream(publishedDiagram.VGSDataBinding.XmlString, stream);
			break;
		case VGSDataType.DataGraphic:
			CopyStringToStream(publishedDiagram.VGSDataGraphic.XmlString, stream);
			break;
		case VGSDataType.DataGraphicDefinition:
			CopyStringToStream(publishedDiagram.VGSDataGraphicDefinition.XmlString, stream);
			break;
		case VGSDataType.App:
			CopyStringToStream(publishedDiagram.VGSApp.XmlString, stream);
			break;
		case VGSDataType.Image:
		case VGSDataType.Font:
			break;
		}
	}

	private void ProcessPart(PackagePart packagePart, string relationshipType, PublishedDiagram publishedDiagram, bool needXml, HighContrastSettings hcSettings)
	{
		string partPath = PartNameHelper(packagePart);
		switch (relationshipType)
		{
		case "http://schemas.openxmlformats.org/officeDocument/2006/relationships/custom-properties":
		case "http://schemas.openxmlformats.org/officeDocument/2006/relationships/extended-properties":
			ProcessStream(partPath, packagePart.GetStream(), publishedDiagram, needXml, hcSettings);
			break;
		case "http://schemas.openxmlformats.org/officeDocument/2006/relationships/font":
			ProcessNamedResourceStream(VGSDataType.Font, partPath, packagePart.GetStream(), publishedDiagram);
			break;
		case "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image":
			ProcessNamedResourceStream(VGSDataType.Image, partPath, packagePart.GetStream(), publishedDiagram);
			break;
		}
	}

	private void ProcessStream(string partPath, Stream stream, PublishedDiagram publishedDiagram, bool needXml, HighContrastSettings hcSettings)
	{
		ulong pageIndex = FindIndex(partPath);
		switch (FindDataType(partPath))
		{
		case VGSDataType.ShapeGraphic:
		{
			string refData = VGSXmlParser.StreamToString(stream);
			if (hcSettings.IsHighContrast)
			{
				XAMLUpdater.SetContrast(ref refData, hcSettings.BackgroundColor, hcSettings.ForegroundColor);
			}
			SQM.AddToAvgDp(SQMDP.DATAID_VISIOSERVER_XAMLSIZE, checked((uint)refData.Length));
			publishedDiagram.AddElement(VGSDataType.ShapeGraphic, refData, pageIndex);
			indexOfProcessingPage = pageIndex;
			break;
		}
		case VGSDataType.ShapeInfo:
		{
			VGSShapeInfo vGSShapeInfo = new VGSShapeInfo();
			vGSShapeInfo.PopulateData(stream, needXml: true);
			publishedDiagram.AddElement(VGSDataType.ShapeInfo, vGSShapeInfo, pageIndex);
			break;
		}
		case VGSDataType.ShapeTextBinding:
		{
			VGSShapeTextBinding vGSShapeTextBinding = new VGSShapeTextBinding();
			vGSShapeTextBinding.PopulateData(stream, needXml);
			publishedDiagram.AddElement(VGSDataType.ShapeTextBinding, vGSShapeTextBinding, pageIndex);
			break;
		}
		case VGSDataType.ShapeOutline:
		{
			string refData = VGSXmlParser.StreamToString(stream);
			publishedDiagram.AddElement(VGSDataType.ShapeOutline, refData, pageIndex);
			break;
		}
		case VGSDataType.DataConnection:
		{
			string refData = VGSXmlParser.StreamToString(stream);
			publishedDiagram.AddElement(VGSDataType.DataConnection, refData, pageIndex);
			break;
		}
		case VGSDataType.DataBinding:
		{
			VGSDataBinding vGSDataBinding = new VGSDataBinding();
			vGSDataBinding.PopulateData(stream, needXml);
			publishedDiagram.AddElement(VGSDataType.DataBinding, vGSDataBinding, pageIndex);
			break;
		}
		case VGSDataType.DataGraphic:
		{
			VGSDataGraphic vGSDataGraphic = new VGSDataGraphic();
			vGSDataGraphic.PopulateData(stream, needXml);
			publishedDiagram.AddElement(VGSDataType.DataGraphic, vGSDataGraphic, pageIndex);
			break;
		}
		case VGSDataType.DataGraphicDefinition:
		{
			VGSDataGraphicDefinition vGSDataGraphicDefinition = new VGSDataGraphicDefinition();
			vGSDataGraphicDefinition.PopulateData(stream, needXml);
			publishedDiagram.AddElement(VGSDataType.DataGraphicDefinition, vGSDataGraphicDefinition, pageIndex);
			break;
		}
		case VGSDataType.App:
		{
			VGSApp vGSApp = new VGSApp();
			vGSApp.PopulateData(stream, needXml);
			publishedDiagram.AddElement(VGSDataType.App, vGSApp, pageIndex);
			break;
		}
		case VGSDataType.Image:
		case VGSDataType.Font:
			break;
		}
	}

	private void ProcessNamedResourceStream(VGSDataType dataType, string partPath, Stream stream, PublishedDiagram publishedDiagram)
	{
		byte[] array = new byte[stream.Length];
		stream.Read(array, 0, checked((int)stream.Length));
		string fileName = Path.GetFileName(partPath);
		if (dataType == VGSDataType.Image)
		{
			publishedDiagram.AddElement(array, indexOfProcessingPage, fileName);
		}
		else
		{
			publishedDiagram.AddElement(array, fileName);
		}
	}
}
