using System.Collections;
using System.Globalization;
using System.Xml;

namespace Microsoft.Web.CommandUI;

internal class RibbonRenderContext : RootRenderContext
{
	public Hashtable AvailableTabIds;

	public Hashtable InitiallyVisibleContextualGroups;

	public Hashtable NormalizedContextualGroups;

	public Hashtable GroupLayouts;

	public bool Minimized;

	public Hashtable Templates;

	public string InitialTabId;

	public DataNode RibbonXmlNode;

	public DataNode QATXmlNode;

	public DataNode JewelXmlNode;

	public XmlNamespaceManager NamespaceManager;

	public Ribbon RibbonControl;

	public CultureInfo Culture;
}
