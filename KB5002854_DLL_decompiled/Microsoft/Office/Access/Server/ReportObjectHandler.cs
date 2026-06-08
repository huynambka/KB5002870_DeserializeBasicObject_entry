using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.Access.Server.Query;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server;

internal class ReportObjectHandler : SystemTableHandler
{
	public ReportObjectHandler(SPWeb web, CompilerManager manager)
		: base(web, manager)
	{
	}

	public override UniqueList<Dependency> GetSupportingObjects(MSysAsoItem item)
	{
		UniqueList<Dependency> uniqueList = new UniqueList<Dependency>();
		XmlReader reader = Rdl.CreateRdlReader(item.ServerObject, validate: true);
		XPathDocument xPathDocument = new XPathDocument(reader);
		XPathNavigator xPathNavigator = xPathDocument.CreateNavigator();
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xPathNavigator.NameTable);
		xmlNamespaceManager.AddNamespace("r", "http://schemas.microsoft.com/office/accessservices/2009/11/reports");
		foreach (XPathNavigator item2 in xPathNavigator.Select("/r:Report/r:DataSets/r:DataSet/r:Query/r:CommandText", xmlNamespaceManager))
		{
			string value = item2.Value;
			if (QueryUtilities.ValidObjectName(value))
			{
				Dependency dependency = new Dependency(value, AccessServerObjectType.Query);
				if (!uniqueList.Contains(dependency))
				{
					uniqueList.Add(dependency);
				}
				continue;
			}
			using StringReader input = new StringReader(value);
			using XmlReader xmlReader = XmlReader.Create(input);
			foreach (Dependency item3 in QueryManager.GenerateQueryAxlDependencies(xmlReader))
			{
				if (!uniqueList.Contains(item3))
				{
					uniqueList.Add(item3);
				}
			}
		}
		foreach (XPathNavigator item4 in xPathNavigator.Select(".//r:ReportItems/r:Image[r:Source='External']/r:Value", xmlNamespaceManager))
		{
			string value2 = item4.Value;
			if (!value2.StartsWith("=", StringComparison.Ordinal) && !value2.StartsWith("/", StringComparison.Ordinal))
			{
				Dependency dependency2 = new Dependency(value2, AccessServerObjectType.Image);
				if (!uniqueList.Contains(dependency2))
				{
					uniqueList.Add(dependency2);
				}
			}
		}
		return uniqueList;
	}

	public override void ItemAdding(MSysAsoItem item)
	{
	}

	public override void ItemUpdating(MSysAsoItem oldItem, MSysAsoItem newItem)
	{
	}

	public override void ItemDeleting(MSysAsoItem item)
	{
		string name = item.Name;
		DeleteFile(GetFolder(), name + ".aspx");
		DeleteFile(GetDocumentLibraryFolder(), name + ".rdl");
		DeleteSystemQueries(name, AccessServerObjectType.Report);
	}

	public override void CompileItem(MSysAsoItem item)
	{
		string reportName = item.Name;
		if (reportName != null)
		{
			try
			{
				string rdlString = item.ServerObject;
				if (!string.IsNullOrEmpty(rdlString))
				{
					IEnumerable<RdlToAspxWriter.SystemQuery> generatedQueries = null;
					SPFolder folder = GetFolder();
					SPFolder documentLibraryFolder = GetDocumentLibraryFolder();
					string text = reportName + ".rdl";
					string rdlRelativePath = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { documentLibraryFolder.ServerRelativeUrl, text });
					FileWriter pageWriter = delegate(TextWriter textWriter)
					{
						RdlToAspxWriter.WriteAspx(textWriter, rdlString, reportName, rdlRelativePath);
					};
					SystemTableHandler.SaveFile(folder, reportName + ".aspx", SystemTableHandler.WritePageToUTF8(pageWriter, 1700));
					FileWriter pageWriter2 = delegate(TextWriter textWriter)
					{
						RdlToAspxWriter.WriteRdl(textWriter, base.Web, reportName, rdlString, out generatedQueries);
					};
					SystemTableHandler.SaveFile(documentLibraryFolder, reportName + ".rdl", SystemTableHandler.WritePageToUTF8(pageWriter2, rdlString.Length + 400));
					{
						foreach (RdlToAspxWriter.SystemQuery item2 in generatedQueries)
						{
							DeleteQueryObject(item2.QueryName);
							AddQueryObject(item2.QueryName, item2.SystemAxl);
						}
						return;
					}
				}
				return;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1701276723u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Verbose, "ReportObjectHandler.CompileItem: Report '{0}' failed to compile. We need to create an error page. {1}", reportName, ex);
				SPFolder folder2 = GetFolder();
				UTF8Encoding uTF8Encoding = new UTF8Encoding();
				string compilationFailureHtml = FormPageWriter.GetCompilationFailureHtml(base.Web.Language, StringManager.StringId.ReportCompilationFailure);
				SystemTableHandler.SaveFile(folder2, reportName + ".aspx", uTF8Encoding.GetBytes(compilationFailureHtml));
				if (ex.InnerException != null && ex.InnerException is AccessServerMessageIdException)
				{
					throw ex.InnerException;
				}
				throw;
			}
		}
		ULS.SendTraceTag(1701276724u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Unexpected, "ReportObjectHandler.CompileItem - a null report name was provided.");
	}

	internal static byte[] GenerateRsds(SPWeb web)
	{
		FileWriter pageWriter = delegate(TextWriter textWriter)
		{
			RdlToAspxWriter.WriteRsds(textWriter, web);
		};
		return SystemTableHandler.WritePageToUTF8(pageWriter, 350);
	}

	internal static void WriteStaticReportImages(SPFolder imageFolder)
	{
		string[] array = new string[3] { "chkCleared.png", "chkDisabled.png", "chkSelected.png" };
		string[] array2 = array;
		foreach (string imageFileName in array2)
		{
			WriteStaticReportImage(imageFolder, imageFileName);
		}
	}

	protected override SPFolder GetFolder()
	{
		return base.GetFolder().SubFolders["Reports"];
	}

	private static void WriteStaticReportImage(SPFolder imageFolder, string imageFileName)
	{
		using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(imageFileName);
		if (stream.Length > int.MaxValue)
		{
			ULS.ShipAssertTag(1701276726u, ULSCat.msoulscat_ACCSRV14_Publish, false, "Bad resource format!");
			throw new Exception("Bad resource format.");
		}
		int num = (int)stream.Length;
		byte[] array = new byte[num];
		stream.Read(array, 0, num);
		imageFolder.Files.Add(imageFileName, array);
	}

	private SPFolder GetDocumentLibraryFolder()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		SPDocumentLibrary val = null;
		try
		{
			val = (SPDocumentLibrary)base.Web.Lists["Report Definitions"];
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1701276729u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "Report definition document library does not exist.");
			throw;
		}
		return ((SPList)val).RootFolder;
	}
}
