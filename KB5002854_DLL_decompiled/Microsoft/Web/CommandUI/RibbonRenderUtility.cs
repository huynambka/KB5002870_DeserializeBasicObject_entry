using System.Xml;

namespace Microsoft.Web.CommandUI;

internal class RibbonRenderUtility
{
	public enum GalleryElementDimensions
	{
		Size16by16 = 1,
		Size32by32,
		Size48by48,
		Size64by48,
		Size72by96,
		Size96by72,
		Size96by96,
		Size128by128,
		Size190by30,
		Size190by40,
		Size190by50,
		Size190by60,
		SizeCustom
	}

	public enum ImgContainerSize
	{
		None,
		Size5by3,
		Size13by13,
		Size16by16,
		Size32by32,
		Size48by48,
		Size64by48,
		Size72by96,
		Size96by72,
		Size96by96,
		Size56by24,
		Size2by16
	}

	public static string[] ImageSizeToClass = new string[12]
	{
		"", "ms-cui-img-5by3", "ms-cui-img-13by13", "ms-cui-img-16by16", "ms-cui-img-32by32", "ms-cui-img-48by48", "ms-cui-img-64by48", "ms-cui-img-72by96", "ms-cui-img-96by72", "ms-cui-img-96by96",
		"ms-cui-img-56by24", "ms-cui-img-2by16"
	};

	public static string GetAttribute(DataNode xmlNode, string strAttr)
	{
		if (xmlNode == null || string.IsNullOrEmpty(strAttr))
		{
			return string.Empty;
		}
		XmlNode xmlNode2 = xmlNode.Attributes[strAttr];
		if (xmlNode2 != null)
		{
			return xmlNode2.Value;
		}
		return string.Empty;
	}
}
