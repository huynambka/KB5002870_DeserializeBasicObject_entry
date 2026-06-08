using System;

namespace Microsoft.Web.Design.Interop;

[Flags]
public enum ControlCategories
{
	None = 0,
	DataSource = 1,
	WebPart = 2,
	ProxyControl = 4,
	GenericProxyControl = 8,
	HierarchicalDataSource = 0x10,
	HtmlControlDesigner = 0x20
}
