using System;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class GanttIntrinsicFields
{
	public string Title { get; set; }

	public string StartDate { get; set; }

	public string EndDate { get; set; }

	public string PercentComplete { get; set; }

	public string Predecessors { get; set; }

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static GanttIntrinsicFields GetIntrinsicFieldsFromView(SPView view)
	{
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<ViewData>" + view.ViewData + "</ViewData>"));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		GanttIntrinsicFields ganttIntrinsicFields = new GanttIntrinsicFields();
		while (xmlTextReader.Read())
		{
			if (string.Compare(xmlTextReader.LocalName, "FieldRef", StringComparison.OrdinalIgnoreCase) != 0)
			{
				continue;
			}
			string attribute = xmlTextReader.GetAttribute("Type");
			if (!string.IsNullOrEmpty(attribute))
			{
				if (string.Compare(attribute, "GanttTitle", StringComparison.OrdinalIgnoreCase) == 0)
				{
					ganttIntrinsicFields.Title = xmlTextReader.GetAttribute("Name");
				}
				if (string.Compare(attribute, "GanttStartDate", StringComparison.OrdinalIgnoreCase) == 0)
				{
					ganttIntrinsicFields.StartDate = xmlTextReader.GetAttribute("Name");
				}
				if (string.Compare(attribute, "GanttEndDate", StringComparison.OrdinalIgnoreCase) == 0)
				{
					ganttIntrinsicFields.EndDate = xmlTextReader.GetAttribute("Name");
				}
				if (string.Compare(attribute, "GanttPercentComplete", StringComparison.OrdinalIgnoreCase) == 0)
				{
					ganttIntrinsicFields.PercentComplete = xmlTextReader.GetAttribute("Name");
				}
				if (string.Compare(attribute, "GanttPredecessors", StringComparison.OrdinalIgnoreCase) == 0)
				{
					ganttIntrinsicFields.Predecessors = xmlTextReader.GetAttribute("Name");
				}
			}
		}
		return ganttIntrinsicFields;
	}
}
