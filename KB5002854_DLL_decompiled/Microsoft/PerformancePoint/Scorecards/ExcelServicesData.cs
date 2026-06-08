using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class ExcelServicesData
{
	private string sharePointSite = "http://";

	private string documentLibrary = string.Empty;

	private string documentLibraryDisplay = string.Empty;

	private string documentLibraryRootFolder = string.Empty;

	private string folderFileName = string.Empty;

	private string fileName = string.Empty;

	private string itemName = string.Empty;

	private PropertyBag workbookParameters = new PropertyBag();

	private ExcelServicesViewOptions viewOptions;

	private ExcelServicesToolbarType toolbarType;

	private ExcelServicesToolbarOptions toolbarOptions;

	[XmlAttribute]
	public string SharePointSite
	{
		get
		{
			return sharePointSite;
		}
		set
		{
			sharePointSite = value;
		}
	}

	[XmlAttribute]
	public string DocumentLibrary
	{
		get
		{
			return documentLibrary;
		}
		set
		{
			documentLibrary = value;
		}
	}

	[XmlAttribute]
	public string DocumentLibraryRootFolder
	{
		get
		{
			return documentLibraryRootFolder;
		}
		set
		{
			documentLibraryRootFolder = value;
		}
	}

	[XmlAttribute]
	public string DocumentLibraryDisplay
	{
		get
		{
			return documentLibraryDisplay;
		}
		set
		{
			documentLibraryDisplay = value;
		}
	}

	[XmlAttribute]
	public string FolderFileName
	{
		get
		{
			return folderFileName;
		}
		set
		{
			folderFileName = value;
		}
	}

	[XmlAttribute]
	public string FileName
	{
		get
		{
			return fileName;
		}
		set
		{
			fileName = value;
		}
	}

	[XmlAttribute]
	public string ItemName
	{
		get
		{
			return itemName;
		}
		set
		{
			itemName = value;
		}
	}

	[XmlElement]
	public PropertyBag WorkbookParameters
	{
		get
		{
			return workbookParameters;
		}
		set
		{
			workbookParameters = value;
		}
	}

	[XmlAttribute]
	public ExcelServicesViewOptions ViewOptions
	{
		get
		{
			return viewOptions;
		}
		set
		{
			viewOptions = value;
		}
	}

	[XmlAttribute]
	public ExcelServicesToolbarType ToolbarType
	{
		get
		{
			return toolbarType;
		}
		set
		{
			toolbarType = value;
		}
	}

	[XmlAttribute]
	public ExcelServicesToolbarOptions ToolbarOptions
	{
		get
		{
			return toolbarOptions;
		}
		set
		{
			toolbarOptions = value;
		}
	}

	public ExcelServicesData()
	{
		ViewOptions = ExcelServicesViewOptions.AllowInteractivity | ExcelServicesViewOptions.AllowParameterModification | ExcelServicesViewOptions.AllowSorting | ExcelServicesViewOptions.AllowFiltering | ExcelServicesViewOptions.AllowHyperlinks | ExcelServicesViewOptions.AllowPivotSpecificOperations | ExcelServicesViewOptions.AllowPeriodicRefresh | ExcelServicesViewOptions.AllowScratchPadMode;
		ToolbarType = ExcelServicesToolbarType.None;
		ToolbarOptions = ExcelServicesToolbarOptions.AllowInExcelOperations | ExcelServicesToolbarOptions.AllowRecalculation;
	}
}
