namespace Microsoft.SharePoint;

internal static class XmlHelperFlagsExtensions
{
	public static XmlHelperFlags SetFlag(this XmlHelperFlags target, XmlHelperFlags flag, bool set)
	{
		if (!set)
		{
			return target & ~flag;
		}
		return target | flag;
	}
}
