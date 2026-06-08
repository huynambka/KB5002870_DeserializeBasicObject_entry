using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal abstract class FilterValuesPickerUI<T> : FilterValuesPickerUIBase
{
	private T context;

	private List<FilterValuePair> preSelectedItems;

	protected T Configuration => context;

	public override List<FilterValuePair> PreSelectedItems
	{
		get
		{
			if (preSelectedItems == null)
			{
				preSelectedItems = new List<FilterValuePair>();
			}
			return preSelectedItems;
		}
	}

	public override void DeserializeConfiguration(string configXml)
	{
		if (context == null)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
			StringReader input = new StringReader(configXml);
			XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			context = (T)xmlSerializer.Deserialize(xmlTextReader);
		}
	}
}
