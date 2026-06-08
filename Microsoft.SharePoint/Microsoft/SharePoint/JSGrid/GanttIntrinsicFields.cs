using System;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C68 RID: 7272
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class GanttIntrinsicFields
	{
		// Token: 0x170057B4 RID: 22452
		// (get) Token: 0x06011FF3 RID: 73715 RVA: 0x006ED82A File Offset: 0x006EBA2A
		// (set) Token: 0x06011FF4 RID: 73716 RVA: 0x006ED832 File Offset: 0x006EBA32
		public string Title { get; set; }

		// Token: 0x170057B5 RID: 22453
		// (get) Token: 0x06011FF5 RID: 73717 RVA: 0x006ED83B File Offset: 0x006EBA3B
		// (set) Token: 0x06011FF6 RID: 73718 RVA: 0x006ED843 File Offset: 0x006EBA43
		public string StartDate { get; set; }

		// Token: 0x170057B6 RID: 22454
		// (get) Token: 0x06011FF7 RID: 73719 RVA: 0x006ED84C File Offset: 0x006EBA4C
		// (set) Token: 0x06011FF8 RID: 73720 RVA: 0x006ED854 File Offset: 0x006EBA54
		public string EndDate { get; set; }

		// Token: 0x170057B7 RID: 22455
		// (get) Token: 0x06011FF9 RID: 73721 RVA: 0x006ED85D File Offset: 0x006EBA5D
		// (set) Token: 0x06011FFA RID: 73722 RVA: 0x006ED865 File Offset: 0x006EBA65
		public string PercentComplete { get; set; }

		// Token: 0x170057B8 RID: 22456
		// (get) Token: 0x06011FFB RID: 73723 RVA: 0x006ED86E File Offset: 0x006EBA6E
		// (set) Token: 0x06011FFC RID: 73724 RVA: 0x006ED876 File Offset: 0x006EBA76
		public string Predecessors { get; set; }

		// Token: 0x06011FFD RID: 73725 RVA: 0x006ED880 File Offset: 0x006EBA80
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
		public static GanttIntrinsicFields GetIntrinsicFieldsFromView(SPView view)
		{
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<ViewData>" + view.ViewData + "</ViewData>"));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			GanttIntrinsicFields ganttIntrinsicFields = new GanttIntrinsicFields();
			while (xmlTextReader.Read())
			{
				if (string.Compare(xmlTextReader.LocalName, "FieldRef", StringComparison.OrdinalIgnoreCase) == 0)
				{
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
			}
			return ganttIntrinsicFields;
		}
	}
}
