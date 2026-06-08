using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.Access.Server.MossHost;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Access.Server;

[CLSCompliant(false)]
public class LoggingTableEventReceiver : SPItemEventReceiver
{
	private const int FractionToRemove = 5;

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemAdded(SPItemEventProperties properties)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected O, but got Unknown
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		((SPItemEventReceiver)this).ItemAdded(properties);
		int applicationLogSizeMax = ServerSettings.GetApplication(properties.Web.Site).ApplicationLogSizeMax;
		SPList list = properties.List;
		using (new AutoThreadCulture(properties.Web))
		{
			if (list.ItemCount < applicationLogSizeMax)
			{
				return;
			}
			int num = applicationLogSizeMax / 5;
			if (num <= 0)
			{
				return;
			}
			ULS.SendTraceTag(1668970292u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "LoggingTableEventReceiver.ItemAdded: Trimming started. Current list size = {0}, items to remove = {1}", list.ItemCount, num);
			SPQuery val = new SPQuery();
			val.Query = "<Query><OrderBy><FieldRef Name=\"ID\"/></OrderBy></Query>";
			val.ViewFields = "<FieldRef Name=\"ID\"/>";
			val.ItemIdQuery = true;
			val.RowLimit = Math.Min((uint)num, properties.Web.Site.WebApplication.MaxItemsPerThrottledOperation);
			SPListItemCollection items = list.GetItems(val);
			int capacity = 70 + 143 * num;
			StringBuilder stringBuilder = new StringBuilder(capacity);
			stringBuilder.Append("<?xml version=\"1.0\" encoding=\"UTF-8\"?><Batch OnError=\"return\">");
			string format = string.Format(CultureInfo.InvariantCulture, "<Method><SetList>{0}</SetList><SetVar Name=\"ID\">{{0}}</SetVar><SetVar Name=\"Cmd\">Delete</SetVar></Method>", new object[1] { list.ID });
			foreach (SPListItem item in (SPBaseCollection)items)
			{
				SPListItem val2 = item;
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, format, new object[1] { ((SPItem)val2).ID }));
			}
			stringBuilder.Append("</Batch>");
			string markup = properties.Web.ProcessBatchData(stringBuilder.ToString());
			string text = string.Empty;
			using (XmlReader xmlReader = XmlUtilities.CreateXmlReader(markup, null, validate: false))
			{
				while (xmlReader.Read())
				{
					if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name.Equals("Result") && !string.Equals(xmlReader.GetAttribute("Code"), "0", StringComparison.Ordinal))
					{
						xmlReader.Read();
						text = xmlReader.ReadString();
						break;
					}
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(1668970293u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "LoggingTableEventReceiver.ItemAdded: {0} items are successfully deleted. Original list size = {1}", ((SPBaseCollection)items).Count, list.ItemCount);
			}
			else
			{
				ULS.SendTraceTag(1668970294u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "LoggingTableEventReceiver.ItemAdded: Trimming aborted. Error : '{0}' Original list size = {1}", text, list.ItemCount);
			}
		}
	}
}
