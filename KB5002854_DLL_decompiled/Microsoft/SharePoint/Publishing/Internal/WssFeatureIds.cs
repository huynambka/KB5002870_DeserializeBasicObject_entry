using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Internal;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WssFeatureIds
{
	public static readonly Guid PremiumSite = new Guid("8581A8A7-CF16-4770-AC54-260265DDB0B2");

	public static readonly Guid GlobalFields = new Guid("CA7BD552-10B1-4563-85B9-5ED1D39C962A");

	public static readonly Guid GlobalContentTypes = new Guid("695B6570-A48B-4A8E-8EA5-26EA7FC1D162");

	public static readonly Guid GlobalMobilityRedirect = new Guid("F41CC668-37E5-4743-B4A8-74D1DB3FD8A4");

	public static readonly Guid TeamCollaboration = new Guid("00BFEA71-4EA5-48D4-A4AD-7EA5C011ABE5");

	public static readonly Guid AnnouncementsList = new Guid("00BFEA71-D1CE-42de-9C63-A44004CE0104");

	public static readonly Guid BasicWebParts = new Guid("00BFEA71-1C5E-4A24-B310-BA51C3EB7A57");

	public static readonly Guid Blog = new Guid("FAF00902-6BAB-4583-BD02-84DB191801D8");

	public static readonly Guid ContactsList = new Guid("00BFEA71-7E6D-4186-9BA8-C047AC750105");

	public static readonly Guid CustomList = new Guid("00BFEA71-DE22-43B2-A848-C05709900100");

	public static readonly Guid DataConnectionLibrary = new Guid("00BFEA71-DBD7-4F72-B8CB-DA7AC0440130");

	public static readonly Guid DataSourceLibrary = new Guid("00BFEA71-F381-423D-B9D1-DA7A54C50110");

	public static readonly Guid DefaultSPGroupsSiteMaster = new Guid("D5A4ED08-27B9-4142-9804-45DEC6FDA126");

	public static readonly Guid DefaultSPGroupsAsync = new Guid("E233EB34-E720-4FF9-9F53-A5AABC706D12");

	public static readonly Guid DiscussionsList = new Guid("00BFEA71-6A49-43FA-B535-D15C05500108");

	public static readonly Guid DocumentLibrary = new Guid("00BFEA71-E717-4E80-AA17-D0C71B360101");

	public static readonly Guid EventsList = new Guid("00BFEA71-EC85-4903-972D-EBE475780106");

	public static readonly Guid GanttTasksList = new Guid("00BFEA71-513D-4CA0-96C2-6A47775C0119");

	public static readonly Guid GridList = new Guid("00BFEA71-3A1D-41D3-A0EE-651D11570120");

	public static readonly Guid IssuesList = new Guid("00BFEA71-5932-4F9C-AD71-1557E5751100");

	public static readonly Guid LinksList = new Guid("00BFEA71-2062-426C-90BF-714C59600103");

	public static readonly Guid NoCodeWorkflowLibrary = new Guid("00BFEA71-F600-43F6-A895-40C0DE7B0117");

	public static readonly Guid PictureLibrary = new Guid("00BFEA71-52D4-45B3-B544-B1C71B620109");

	public static readonly Guid SimpleSolution = new Guid("D250636F-0A26-4019-8425-A5232D592C01");

	public static readonly Guid SurveysList = new Guid("00BFEA71-EB8A-40B1-80C7-506BE7590102");

	public static readonly Guid TasksList = new Guid("00BFEA71-A83E-497E-9BA0-7A5C597D0107");

	public static readonly Guid WorkflowHistoryList = new Guid("00BFEA71-4EA5-48D4-A4AD-305CF7030140");

	public static readonly Guid WebPageLibrary = new Guid("00BFEA71-C796-4402-9F2F-0EB9A6E71B18");

	public static readonly Guid XmlFormLibrary = new Guid("00BFEA71-1E1D-4562-B56A-F05371BB0115");

	public static readonly Guid MBrowserRedirect = new Guid("D95C97F3-E528-4DA2-AE9F-32B3535FBB59");

	private WssFeatureIds()
	{
	}
}
