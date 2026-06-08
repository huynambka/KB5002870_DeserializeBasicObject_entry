using System;

namespace Microsoft.Office.Project.Server.Library;

public class Notification
{
	public enum ReminderOriginType
	{
		SelfReminder,
		ManagerReminder,
		ManagerDerivedReminder
	}

	public enum RecipientType
	{
		OnlyToManager,
		OnlyToTeamMember,
		ToBoth
	}

	public enum ReminderCategory
	{
		TaskReminder = 1,
		StatusReportReminder,
		TimesheetReminder,
		EngagementReminder
	}

	public enum ReminderFrequencyType
	{
		Day = 1,
		Week,
		Month
	}

	public static readonly Guid NotificationEmailUidTestMode = new Guid("4B7907AC-32EF-4D79-B463-AC210A63927E");

	public static readonly Guid NotificationUidTestMode = new Guid("A649010C-C449-41F6-B145-98A2DBC534BD");

	public static readonly Guid AlertEmailUidAssignmentsChanged = new Guid("01CCF525-2CB1-4181-BC80-535A6DB16C05");

	public static readonly Guid AlertEmailUidStatusReportRequestChanged = new Guid("2A0D9F9D-33A2-4be4-B6C7-39739FA9A7A3");

	public static readonly Guid AlertEmailUidResourceSubmitsStatusReport = new Guid("648B1E8C-3495-45F5-A4A6-4BC53C44E768");

	public static readonly Guid AlertEmailUidResourceSubmitsNewTask = new Guid("CFBF2655-A87F-4A9A-B0AD-4CED869B1FE7");

	public static readonly Guid AlertEmailUidManagerRejectsNewTask = new Guid("9F083003-0F67-4CB0-BA74-516AF36E328C");

	public static readonly Guid AlertEmailUidManagerRejectsNewAssignment = new Guid("8879CF91-4820-4C5D-812C-53A37148D1BF");

	public static readonly Guid AlertEmailUidResourceUpdatesAssignment = new Guid("820CDE05-8535-4B5E-8C2F-6B64B2719934");

	public static readonly Guid AlertEmailUidManagerRejectsUpdateToAssignment = new Guid("15A7A5E6-BC89-416D-9AA6-6C81AA1F6DEA");

	public static readonly Guid AlertEmailUidTaskDelegationRequest = new Guid("56600ECC-7C3D-4039-B1CC-9B4F807DB706");

	public static readonly Guid AlertEmailUidManagerRequestsTaskUpdate = new Guid("84903F8A-9EF8-4523-8B3C-AC6815576521");

	public static readonly Guid AlertEmailUidResourceSubmitsAdminTime = new Guid("FCF1097F-964B-497C-B73A-DF82058E8947");

	public static readonly Guid AlertEmailUidQueueJobFailed = new Guid("9D538582-6257-4FF9-AB36-D4F3853AAEA5");

	public static readonly Guid AlertEmailUidEnterpriseResourceToLocalResource = new Guid("7BCECA7D-3503-429E-89AE-1B7BE57E9CF9");

	public static readonly Guid AlertUidNewTaskAssignment = new Guid("2ED66CE9-3D73-4CB5-AFFB-92F0CE047FED");

	public static readonly Guid AlertUidAssignmentModified = new Guid("78340B18-0483-4CC0-85A7-B090D1E3BD9A");

	public static readonly Guid AlertUidAssignmentDeleted = new Guid("A48DF418-B327-468C-AE99-0826B332F6D9");

	public static readonly Guid AlertUidStatusReportRequestChanged = new Guid("9A532018-7BC5-4d0d-88E9-973A9BA15284");

	public static readonly Guid AlertUidResourceSubmitsStatusReport = new Guid("5D838AEC-1FD9-4757-A72A-A71ACEA8D788");

	public static readonly Guid AlertUidResourceSubmitsNewTask = new Guid("040C4A55-3271-4DBD-9D7C-57224D7ABB94");

	public static readonly Guid AlertUidManagerRejectsNewTask = new Guid("2208EC07-FE0F-4075-A6AC-20C3C7D46DB7");

	public static readonly Guid AlertUidManagerRejectsNewAssignment = new Guid("A599DA3C-F9A9-4968-BEEB-31102F3DF2A8");

	public static readonly Guid AlertUidResourceUpdatesAssignment = new Guid("686F38CC-B93C-4F43-95D7-27125D4619A4");

	public static readonly Guid AlertUidManagerRejectsUpdateToAssignment = new Guid("57691D9A-0703-4D9D-8DAC-AD37685D32EA");

	public static readonly Guid AlertUidEnterpriseResourceToLocalResource = new Guid("B6A04983-28E4-44D3-9C1C-2FCE1A18E187");

	public static readonly Guid AlertUidTaskDelegationRequest = new Guid("F743C259-F22E-4E84-B089-EACA12A1528F");

	public static readonly Guid AlertUidManagerRequestsTaskUpdate = new Guid("B6B1815F-EA9B-4DD3-B72D-DEF36186011F");

	public static readonly Guid AlertUidResourceSubmitsAdminTime = new Guid("78379278-FCE1-40f9-95FF-B85AA3F3AD37");

	public static readonly Guid AlertUidQueueJobFailed = new Guid("F4CFE6F2-E423-415e-8FB4-4568C5F832C1");

	public static readonly Guid SignalReminderUidGenericData = new Guid("E21267BE-86B5-4F94-9F32-1D8ABA508A5E");

	public static readonly Guid ReminderEmailUidTask = new Guid("8F9811E9-D749-4879-9BE4-E7CE5A42C4B5");

	public static readonly Guid ReminderEmailUidStatusReport = new Guid("AB66E16A-BE87-41C4-9811-0E9196437102");

	public static readonly Guid ReminderEmailUidTimesheet = new Guid("8EF254E2-5C56-4100-B03C-80F0B5E30DFB");

	public static readonly Guid ReminderEmailUidEngagementRequest = new Guid("689AE067-4ACA-4F14-9D31-F3095EC96FEC");

	public static readonly Guid ReminderUidBeforeMyTasksStart = new Guid("56E72E2C-22F1-4506-9EB7-09266B366646");

	public static readonly Guid ReminderUidBeforeMyTasksAreDue = new Guid("E94CAF97-D23F-4413-BB17-7CF5C40096A8");

	public static readonly Guid ReminderUidBeforeMyTasksAreDueUntilComplete = new Guid("148A42A9-7618-4305-BF41-A218C9119D48");

	public static readonly Guid ReminderUidMyStartedIncompleteTasks = new Guid("8454D730-FE47-4D85-87FD-3F8F41542BF3");

	public static readonly Guid ReminderUidAfterMyTasksAreOverdue = new Guid("22AE20A1-A07E-4123-97E1-7798C39B7FB6");

	public static readonly Guid ReminderUidAfterMyTasksAreOverdueUntilComplete = new Guid("B8226FD4-DC20-4C07-82D6-87585089709B");

	public static readonly Guid ReminderUidBeforeMyStatusReportsAreDue = new Guid("1BEC2883-C211-457A-BA73-5075296F486F");

	public static readonly Guid ReminderUidAfterMyStatusReportsAreOverdue = new Guid("916EB12F-B9C5-4D91-AACB-FAF31F95F8F5");

	public static readonly Guid ReminderUidAfterMyStatusReportsAreOverdueUntilSubmitted = new Guid("2EEC3726-34DE-4C06-82EB-ED2DB6A2BC31");

	public static readonly Guid ReminderUidUntilMyStatusReportsAreSubmitted = new Guid("9217FA82-9E5A-449C-A09A-85F4E14C45F3");

	public static readonly Guid ReminderUidBeforeTheirTasksAreDue = new Guid("7CE08641-2E4D-4C53-BDC0-699632895CB1");

	public static readonly Guid ReminderUidAfterTheirTasksAreOverdue = new Guid("5E7CADCC-3EA1-46D7-84CA-1CB08E28632A");

	public static readonly Guid ReminderUidAfterTheirTasksStartedButHaveNoWork = new Guid("06691317-93BE-48B3-A971-061ED53C3AD7");

	public static readonly Guid ReminderUidAfterTheirTasksAreOverdueUntilComplete = new Guid("3DF5CA12-882E-4AEF-BF9F-4A2E58D64F35");

	public static readonly Guid ReminderUidBeforeTheirStatusReportsAreDue = new Guid("087FC4B2-93AD-4F30-88CF-7D83B4755B4E");

	public static readonly Guid ReminderUidAfterTheirStatusReportsAreOverdue = new Guid("BB4EDDE0-A868-4753-A0F2-D8DFEF2FFED1");

	public static readonly Guid ReminderUidAfterTheirStatusReportsAreOverdueUntilComplete = new Guid("1C654C08-EA4F-4AA8-8FCD-610F5D51B3F0");

	public static readonly Guid ReminderUidTimesheetNotSubmitted = new Guid("6C8E7995-D75F-46E3-A81C-79C175C7FB27");

	public static readonly Guid ReminderUidResourceEngagementRequest = new Guid("689AE067-4ACA-4F14-9D31-F3095EC96FEB");
}
