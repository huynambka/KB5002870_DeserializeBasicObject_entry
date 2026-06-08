using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class VGSPage
{
	private ulong pageIndex;

	private string pageName;

	private string vgsShapeGraphic;

	private VGSShapeInfo vgsShapeInfo;

	private VGSShapeTextBinding vgsShapeTextBinding;

	private string vgsShapeOutline;

	private List<VGSByteData> resources;

	private int width;

	private int height;

	private bool isStatic;

	private Dictionary<string, TextTransformInfo> txtTransformCache = new Dictionary<string, TextTransformInfo>();

	private Dictionary<string, string> resourceRemapping = new Dictionary<string, string>();

	private PublishedDiagram publishedDiagram;

	public PublishedDiagram PublishedDiagram => publishedDiagram;

	public ulong PageIndex => pageIndex;

	public string PageName
	{
		get
		{
			return pageName;
		}
		set
		{
			pageName = value;
		}
	}

	public string VGSShapeGraphic
	{
		get
		{
			return vgsShapeGraphic;
		}
		set
		{
			vgsShapeGraphic = value;
		}
	}

	public VGSShapeInfo VGSShapeInfo
	{
		get
		{
			return vgsShapeInfo;
		}
		set
		{
			vgsShapeInfo = value;
		}
	}

	public VGSShapeTextBinding VGSShapeTextBinding
	{
		get
		{
			return vgsShapeTextBinding;
		}
		set
		{
			vgsShapeTextBinding = value;
		}
	}

	public string VGSShapeOutline
	{
		get
		{
			return vgsShapeOutline;
		}
		set
		{
			vgsShapeOutline = value;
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

	public int Width
	{
		get
		{
			return width;
		}
		set
		{
			width = value;
		}
	}

	public int Height
	{
		get
		{
			return height;
		}
		set
		{
			height = value;
		}
	}

	public bool IsStatic
	{
		get
		{
			return isStatic;
		}
		set
		{
			isStatic = value;
		}
	}

	public Dictionary<string, TextTransformInfo> TxtTransformCache => txtTransformCache;

	public Dictionary<string, string> ResourceRemapping => resourceRemapping;

	public VGSPage(PublishedDiagram publishedDiagramIn, ulong index)
	{
		pageIndex = index;
		pageName = string.Empty;
		resources = new List<VGSByteData>();
		isStatic = true;
		publishedDiagram = publishedDiagramIn;
	}
}
