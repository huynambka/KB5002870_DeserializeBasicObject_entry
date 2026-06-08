using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020014DD RID: 5341
	internal class LegacyListTemplate
	{
		// Token: 0x0600D817 RID: 55319 RVA: 0x00552084 File Offset: 0x00550284
		public static string LookupAssociatedFeatureId(ref SPListTemplateType templateType)
		{
			string text = null;
			SPListTemplateType splistTemplateType = templateType;
			if (splistTemplateType <= SPListTemplateType.MeetingUser)
			{
				if (splistTemplateType <= SPListTemplateType.GanttTasks)
				{
					if (splistTemplateType == SPListTemplateType.InvalidType)
					{
						return text;
					}
					switch (splistTemplateType)
					{
					case SPListTemplateType.GenericList:
						return "00BFEA71-DE22-43B2-A848-C05709900100";
					case SPListTemplateType.DocumentLibrary:
						return "00BFEA71-E717-4E80-AA17-D0C71B360101";
					case SPListTemplateType.Survey:
						return "00BFEA71-EB8A-40B1-80C7-506BE7590102";
					case SPListTemplateType.Links:
						return "00BFEA71-2062-426C-90BF-714C59600103";
					case SPListTemplateType.Announcements:
						return "00BFEA71-D1CE-42de-9C63-A44004CE0104";
					case SPListTemplateType.Contacts:
						return "00BFEA71-7E6D-4186-9BA8-C047AC750105";
					case SPListTemplateType.Events:
						return "00BFEA71-EC85-4903-972D-EBE475780106";
					case SPListTemplateType.Tasks:
						return "00BFEA71-A83E-497E-9BA0-7A5C597D0107";
					case SPListTemplateType.DiscussionBoard:
						return "00BFEA71-6A49-43FA-B535-D15C05500108";
					case SPListTemplateType.PictureLibrary:
						return "00BFEA71-52D4-45B3-B544-B1C71B620109";
					case SPListTemplateType.DataSources:
						return "00BFEA71-F381-423D-B9D1-DA7A54C50110";
					case SPListTemplateType.WebTemplateCatalog:
					case SPListTemplateType.WebPartCatalog:
					case SPListTemplateType.ListTemplateCatalog:
					case SPListTemplateType.MasterPageCatalog:
					case SPListTemplateType.SolutionCatalog:
					case SPListTemplateType.ThemeCatalog:
						return null;
					case SPListTemplateType.UserInformation:
					case SPListTemplateType.DesignCatalog:
					case SPListTemplateType.AppDataCatalog:
					case SPListTemplateType.AppFilesCatalog:
					case (SPListTemplateType)127:
					case (SPListTemplateType)128:
					case (SPListTemplateType)129:
					case (SPListTemplateType)131:
					case (SPListTemplateType)132:
					case (SPListTemplateType)133:
					case (SPListTemplateType)134:
					case (SPListTemplateType)135:
					case (SPListTemplateType)136:
					case (SPListTemplateType)137:
					case (SPListTemplateType)138:
					case (SPListTemplateType)139:
					case (SPListTemplateType)141:
					case (SPListTemplateType)142:
					case (SPListTemplateType)143:
					case (SPListTemplateType)144:
					case (SPListTemplateType)145:
					case (SPListTemplateType)146:
					case (SPListTemplateType)147:
					case (SPListTemplateType)148:
					case (SPListTemplateType)149:
						return text;
					case SPListTemplateType.XMLForm:
						return "00BFEA71-1E1D-4562-B56A-F05371BB0115";
					case SPListTemplateType.NoCodeWorkflows:
					case SPListTemplateType.NoCodePublic:
						return "00BFEA71-F600-43F6-A895-40C0DE7B0117";
					case SPListTemplateType.WorkflowProcess:
						return "00BFEA71-2D77-4A75-9FCA-76516689E21A";
					case SPListTemplateType.WebPageLibrary:
						return "00BFEA71-C796-4402-9F2F-0EB9A6E71B18";
					case SPListTemplateType.CustomGrid:
						return "00BFEA71-3A1D-41D3-A0EE-651D11570120";
					case SPListTemplateType.DataConnectionLibrary:
						return "00BFEA71-DBD7-4F72-B8CB-DA7AC0440130";
					case SPListTemplateType.WorkflowHistory:
						return "00BFEA71-4EA5-48D4-A4AD-305CF7030140";
					case SPListTemplateType.GanttTasks:
						return "00BFEA71-513D-4CA0-96C2-6A47775C0119";
					default:
						return text;
					}
				}
				else
				{
					if (splistTemplateType == SPListTemplateType.AccessRequest)
					{
						return "A0F12EE4-9B60-4ba4-81F6-75724F4CA973";
					}
					if (splistTemplateType == SPListTemplateType.TasksWithTimelineAndHierarchy)
					{
						return "F9CE21F8-F437-4f7e-8BC6-946378C850F0";
					}
					switch (splistTemplateType)
					{
					case SPListTemplateType.Meetings:
					case SPListTemplateType.Agenda:
					case SPListTemplateType.MeetingUser:
						break;
					default:
						return text;
					}
				}
			}
			else if (splistTemplateType <= SPListTemplateType.HomePageLibrary)
			{
				if (splistTemplateType != SPListTemplateType.MeetingObjective)
				{
					switch (splistTemplateType)
					{
					case SPListTemplateType.TextBox:
					case SPListTemplateType.HomePageLibrary:
						break;
					case SPListTemplateType.ThingsToBring:
						return text;
					default:
						return text;
					}
				}
			}
			else
			{
				if (splistTemplateType == SPListTemplateType.IssueTracking)
				{
					return "00BFEA71-5932-4F9C-AD71-1557E5751100";
				}
				if (splistTemplateType == SPListTemplateType.SharingLinks)
				{
					return "D11BC7D4-96C6-40E3-837D-3EB861805BFA";
				}
				switch (splistTemplateType)
				{
				case SPListTemplateType.ItemReferenceCollection:
				case SPListTemplateType.ItemReferenceReference:
				case SPListTemplateType.ItemReferenceReferenceCollection:
					return "AD21DD2E-23F3-47EA-BECD-713B21BCC8DD";
				default:
					return text;
				}
			}
			text = null;
			return text;
		}
	}
}
