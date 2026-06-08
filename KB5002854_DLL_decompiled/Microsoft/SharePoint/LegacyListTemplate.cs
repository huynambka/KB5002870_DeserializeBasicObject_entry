namespace Microsoft.SharePoint;

internal class LegacyListTemplate
{
	public static string LookupAssociatedFeatureId(ref SPListTemplateType templateType)
	{
		string result = null;
		switch (templateType)
		{
		case SPListTemplateType.AccessRequest:
			result = "A0F12EE4-9B60-4ba4-81F6-75724F4CA973";
			break;
		case SPListTemplateType.GenericList:
			result = "00BFEA71-DE22-43B2-A848-C05709900100";
			break;
		case SPListTemplateType.DocumentLibrary:
			result = "00BFEA71-E717-4E80-AA17-D0C71B360101";
			break;
		case SPListTemplateType.Survey:
			result = "00BFEA71-EB8A-40B1-80C7-506BE7590102";
			break;
		case SPListTemplateType.Links:
			result = "00BFEA71-2062-426C-90BF-714C59600103";
			break;
		case SPListTemplateType.Announcements:
			result = "00BFEA71-D1CE-42de-9C63-A44004CE0104";
			break;
		case SPListTemplateType.Contacts:
			result = "00BFEA71-7E6D-4186-9BA8-C047AC750105";
			break;
		case SPListTemplateType.Events:
			result = "00BFEA71-EC85-4903-972D-EBE475780106";
			break;
		case SPListTemplateType.Tasks:
			result = "00BFEA71-A83E-497E-9BA0-7A5C597D0107";
			break;
		case SPListTemplateType.DiscussionBoard:
			result = "00BFEA71-6A49-43FA-B535-D15C05500108";
			break;
		case SPListTemplateType.PictureLibrary:
			result = "00BFEA71-52D4-45B3-B544-B1C71B620109";
			break;
		case SPListTemplateType.DataSources:
			result = "00BFEA71-F381-423D-B9D1-DA7A54C50110";
			break;
		case SPListTemplateType.WebTemplateCatalog:
		case SPListTemplateType.WebPartCatalog:
		case SPListTemplateType.ListTemplateCatalog:
		case SPListTemplateType.MasterPageCatalog:
		case SPListTemplateType.SolutionCatalog:
		case SPListTemplateType.ThemeCatalog:
			result = null;
			break;
		case SPListTemplateType.XMLForm:
			result = "00BFEA71-1E1D-4562-B56A-F05371BB0115";
			break;
		case SPListTemplateType.NoCodeWorkflows:
		case SPListTemplateType.NoCodePublic:
			result = "00BFEA71-F600-43F6-A895-40C0DE7B0117";
			break;
		case SPListTemplateType.WorkflowProcess:
			result = "00BFEA71-2D77-4A75-9FCA-76516689E21A";
			break;
		case SPListTemplateType.WebPageLibrary:
			result = "00BFEA71-C796-4402-9F2F-0EB9A6E71B18";
			break;
		case SPListTemplateType.CustomGrid:
			result = "00BFEA71-3A1D-41D3-A0EE-651D11570120";
			break;
		case SPListTemplateType.DataConnectionLibrary:
			result = "00BFEA71-DBD7-4F72-B8CB-DA7AC0440130";
			break;
		case SPListTemplateType.WorkflowHistory:
			result = "00BFEA71-4EA5-48D4-A4AD-305CF7030140";
			break;
		case SPListTemplateType.GanttTasks:
			result = "00BFEA71-513D-4CA0-96C2-6A47775C0119";
			break;
		case SPListTemplateType.IssueTracking:
			result = "00BFEA71-5932-4F9C-AD71-1557E5751100";
			break;
		case SPListTemplateType.TasksWithTimelineAndHierarchy:
			result = "F9CE21F8-F437-4f7e-8BC6-946378C850F0";
			break;
		case SPListTemplateType.SharingLinks:
			result = "D11BC7D4-96C6-40E3-837D-3EB861805BFA";
			break;
		case SPListTemplateType.ItemReferenceCollection:
		case SPListTemplateType.ItemReferenceReference:
		case SPListTemplateType.ItemReferenceReferenceCollection:
			result = "AD21DD2E-23F3-47EA-BECD-713B21BCC8DD";
			break;
		case SPListTemplateType.Meetings:
		case SPListTemplateType.Agenda:
		case SPListTemplateType.MeetingUser:
		case SPListTemplateType.MeetingObjective:
		case SPListTemplateType.TextBox:
		case SPListTemplateType.HomePageLibrary:
			result = null;
			break;
		}
		return result;
	}
}
