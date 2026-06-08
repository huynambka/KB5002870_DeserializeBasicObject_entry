using System.Collections;

namespace Microsoft.SharePoint.SoapServer;

public class TemplateCollection : ArrayList
{
	public new TemplateInfo this[int i] => (TemplateInfo)((ArrayList)this)[i];
}
