using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class PublishedDiagram
{
	private const string RecordsetPagesXPath = "//Connections/DataRecordsets/DataRecordset/@Pages";

	private static string[] vgsDataTypeNames = new string[12]
	{
		"ShapeGraphic", "ShapeInfo", "ShapeTextBinding", "ShapeOutline", "DataConnection", "DataBinding", "DataGraphic", "DataGraphicDefinition", "Image", "Font",
		"app", "None"
	};

	private string fileUrl;

	private ulong currentPageIndex;

	private Guid fileUniqueID;

	private DateTime timeLastModified;

	private List<VGSPage> vgsPages;

	private string vgsDataConnection;

	private VGSDataBinding vgsDataBinding;

	private VGSDataGraphic vgsDataGraphic;

	private VGSDataGraphicDefinition vgsDataGraphicDefinition;

	private VGSApp vgsApp;

	private List<VGSByteData> resources;

	public static string[] VGSDataTypeNames => vgsDataTypeNames;

	public string FileUrl => fileUrl;

	public List<VGSPage> VGSPages => vgsPages;

	public string VGSDataConnection
	{
		get
		{
			return vgsDataConnection;
		}
		set
		{
			vgsDataConnection = value;
		}
	}

	public VGSDataBinding VGSDataBinding
	{
		get
		{
			return vgsDataBinding;
		}
		set
		{
			vgsDataBinding = value;
		}
	}

	public VGSDataGraphic VGSDataGraphic
	{
		get
		{
			return vgsDataGraphic;
		}
		set
		{
			vgsDataGraphic = value;
		}
	}

	public VGSDataGraphicDefinition VGSDataGraphicDefinition
	{
		get
		{
			return vgsDataGraphicDefinition;
		}
		set
		{
			vgsDataGraphicDefinition = value;
		}
	}

	public VGSApp VGSApp
	{
		get
		{
			return vgsApp;
		}
		set
		{
			vgsApp = value;
		}
	}

	public ulong CurrentPageIndex
	{
		set
		{
			currentPageIndex = value;
		}
	}

	public Guid FileUniqueID
	{
		get
		{
			return fileUniqueID;
		}
		set
		{
			fileUniqueID = value;
		}
	}

	public DateTime TimeLastModified
	{
		get
		{
			return timeLastModified;
		}
		set
		{
			timeLastModified = value;
		}
	}

	public List<VGSByteData> Resources
	{
		get
		{
			return resources;
		}
		set
		{
			resources = value;
		}
	}

	public PublishedDiagram(string fileUrl)
	{
		this.fileUrl = fileUrl;
		vgsPages = new List<VGSPage>();
		resources = new List<VGSByteData>();
	}

	public VGSPage GetPage(ulong pageIndex)
	{
		foreach (VGSPage vgsPage in vgsPages)
		{
			if (vgsPage.PageIndex == pageIndex)
			{
				return vgsPage;
			}
		}
		return null;
	}

	public VGSPage GetPage(string pageName)
	{
		foreach (VGSPage vgsPage in vgsPages)
		{
			if (vgsPage.PageName == pageName)
			{
				return vgsPage;
			}
		}
		return null;
	}

	public VGSPage GetCurrentPage()
	{
		return GetPage(currentPageIndex);
	}

	public void AddElement(VGSDataType dataType, object refData, ulong pageIndex)
	{
		switch (dataType)
		{
		case VGSDataType.ShapeGraphic:
		{
			VGSPage vGSPage = CreateOrGetPage(pageIndex);
			vGSPage.VGSShapeGraphic = refData as string;
			break;
		}
		case VGSDataType.ShapeInfo:
		{
			VGSPage vGSPage = CreateOrGetPage(pageIndex);
			vGSPage.VGSShapeInfo = refData as VGSShapeInfo;
			break;
		}
		case VGSDataType.ShapeTextBinding:
		{
			VGSPage vGSPage = CreateOrGetPage(pageIndex);
			vGSPage.VGSShapeTextBinding = refData as VGSShapeTextBinding;
			break;
		}
		case VGSDataType.ShapeOutline:
		{
			VGSPage vGSPage = CreateOrGetPage(pageIndex);
			vGSPage.VGSShapeOutline = refData as string;
			break;
		}
		case VGSDataType.DataConnection:
			vgsDataConnection = refData as string;
			break;
		case VGSDataType.DataBinding:
			vgsDataBinding = refData as VGSDataBinding;
			break;
		case VGSDataType.DataGraphic:
			vgsDataGraphic = refData as VGSDataGraphic;
			break;
		case VGSDataType.DataGraphicDefinition:
			vgsDataGraphicDefinition = refData as VGSDataGraphicDefinition;
			break;
		case VGSDataType.App:
			vgsApp = refData as VGSApp;
			break;
		case VGSDataType.Image:
		case VGSDataType.Font:
			break;
		}
	}

	public void AddElement(object refData, ulong pageIndex, string name)
	{
		VGSPage vGSPage = CreateOrGetPage(pageIndex);
		VGSByteData vGSByteData = new VGSByteData();
		vGSByteData.Name = name;
		vGSByteData.SetByteData(refData as byte[]);
		vGSPage.Resources.Add(vGSByteData);
	}

	public void AddElement(object refData, string name)
	{
		VGSByteData vGSByteData = new VGSByteData();
		vGSByteData.Name = name;
		vGSByteData.SetByteData(refData as byte[]);
		Resources.Add(vGSByteData);
	}

	public void UpdateFileNames()
	{
		ULS.SendTraceTag(1647601782u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "Entering PublishedDiagram.UpdateFileNames");
		foreach (VGSPage vgsPage in vgsPages)
		{
			try
			{
				vgsPage.PageName = vgsApp.PagesMetaData[vgsPage.PageIndex];
			}
			catch (KeyNotFoundException)
			{
				ULS.SendTraceTag(896493414u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "The page name not found");
				throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)19));
			}
		}
		SQM.AddToAvgDp(SQMDP.DATAID_VISIOSERVER_PAGES, checked((uint)vgsPages.Count));
	}

	public void UpdateData()
	{
		VGSDataBinding vGSDataBinding = new VGSDataBinding();
		vGSDataBinding.XmlString = VGSDataBinding.XmlString;
		vGSDataBinding.PopulateData(VGSDataBinding.XmlString);
		VGSDataBinding = null;
		VGSDataBinding = vGSDataBinding;
		VGSDataGraphic vGSDataGraphic = new VGSDataGraphic();
		vGSDataGraphic.XmlString = VGSDataGraphic.XmlString;
		vGSDataGraphic.PopulateData(VGSDataGraphic.XmlString);
		VGSDataGraphic = null;
		VGSDataGraphic = vGSDataGraphic;
		VGSDataGraphicDefinition vGSDataGraphicDefinition = new VGSDataGraphicDefinition();
		vGSDataGraphicDefinition.XmlString = VGSDataGraphicDefinition.XmlString;
		vGSDataGraphicDefinition.PopulateData(VGSDataGraphicDefinition.XmlString);
		VGSDataGraphicDefinition = null;
		VGSDataGraphicDefinition = vGSDataGraphicDefinition;
		VGSApp vGSApp = new VGSApp();
		vGSApp.XmlString = VGSApp.XmlString;
		vGSApp.PopulateData(VGSApp.XmlString);
		VGSApp = null;
		VGSApp = vGSApp;
		foreach (VGSPage vgsPage in vgsPages)
		{
			VGSShapeInfo vGSShapeInfo = new VGSShapeInfo();
			vGSShapeInfo.XmlString = vgsPage.VGSShapeInfo.XmlString;
			vGSShapeInfo.PopulateData(vgsPage.VGSShapeInfo.XmlString);
			vgsPage.VGSShapeInfo = null;
			vgsPage.VGSShapeInfo = vGSShapeInfo;
			VGSShapeTextBinding vGSShapeTextBinding = new VGSShapeTextBinding();
			vGSShapeTextBinding.XmlString = vgsPage.VGSShapeTextBinding.XmlString;
			vGSShapeTextBinding.PopulateData(vgsPage.VGSShapeTextBinding.XmlString);
			vgsPage.VGSShapeTextBinding = null;
			vgsPage.VGSShapeTextBinding = vGSShapeTextBinding;
		}
	}

	public void DetermineStaticPages()
	{
		if (string.IsNullOrEmpty(vgsDataConnection))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		VwaUtility.SafeLoadXml(vgsDataConnection, xmlDocument);
		XPathNavigator xPathNavigator = xmlDocument.CreateNavigator();
		XPathExpression expr = xPathNavigator.Compile("//Connections/DataRecordsets/DataRecordset/@Pages");
		XPathNodeIterator xPathNodeIterator = xPathNavigator.Select(expr);
		while (xPathNodeIterator.MoveNext())
		{
			string value = xPathNodeIterator.Current.Value;
			if (string.IsNullOrEmpty(value))
			{
				break;
			}
			char[] separator = new char[1] { ',' };
			string[] array = value.Split(separator);
			string[] array2 = array;
			foreach (string s in array2)
			{
				if (int.TryParse(s, out var result) && result <= vgsPages.Count)
				{
					GetPage(checked((ulong)result)).IsStatic = false;
				}
			}
		}
	}

	public bool IsStaticPage(int pageNumber)
	{
		if (pageNumber <= vgsPages.Count)
		{
			return GetPage(checked((ulong)pageNumber)).IsStatic;
		}
		return false;
	}

	private VGSPage CreateOrGetPage(ulong pageIndex)
	{
		foreach (VGSPage vgsPage in vgsPages)
		{
			if (vgsPage.PageIndex == pageIndex)
			{
				return vgsPage;
			}
		}
		VGSPage vGSPage = new VGSPage(this, pageIndex);
		vgsPages.Add(vGSPage);
		return vGSPage;
	}
}
