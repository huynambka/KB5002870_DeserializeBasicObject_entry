using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020001AF RID: 431
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPBuiltInFieldId
	{
		// Token: 0x060017AC RID: 6060 RVA: 0x00199ABD File Offset: 0x00197CBD
		private SPBuiltInFieldId()
		{
		}

		// Token: 0x060017AD RID: 6061 RVA: 0x00199AC8 File Offset: 0x00197CC8
		public static bool Contains(Guid fid)
		{
			if (SPBuiltInFieldId.s_dict == null)
			{
				SPBuiltInFieldId.s_dict = new Dictionary<Guid, bool>(462);
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.DisplayTemplateJSTargetContentType] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._DCDateModified] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Editor] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Profession] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.DiscussionLastUpdated] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HealthRuleScope] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.CallTime] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ImageHeight] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.EndDate] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Modified_x0020_By] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ol_EventAddress] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Last_x0020_Modified] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.PercentComplete] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.RelevantMessages] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.IMEComment2] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.MiddleName] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.BannerUrl] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HealthRuleService] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._EditMenuTableEnd] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.OffsiteParticipant] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._EditMenuTableStart] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Location] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HolidayDate] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Comments] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.UserName] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.OtherAddressCity] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.LinkIssueIDNoMenu] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Created_x0020_Date] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Gender] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.WorkflowDisplayName] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.SpouseName] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Service] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Date] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._Relation] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HTML_x0020_File_x0020_Type] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Resolved] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.User] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.RelatedItems] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._Publisher] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.URL] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Detail] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.RecurrenceID] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ParentItemEditor] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.DLC_Duration] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HomeAddressStateOrProvince] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.RelatedLinks] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.V4HolidayDate] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.CheckoutUser] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.FirstName] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.From] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.DiscussionTitle] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.FullBody] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.WikiField] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HealthReportServers] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.VirusStatus] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.FirstNamePhonetic] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.End] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.EncodedAbsThumbnailUrl] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.CustomerID] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Description] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.EmailSubject] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.IMEDisplay] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ThreadTopic] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.List] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HealthRuleSchedule] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Oof] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Until] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.SendEmailNotification] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._HasCopyDestinations] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._CommentFlags] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ParentFolderId] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.AppEditor] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.NoCodeVisibility] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.EmailCalendarUid] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Body] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.WebPage] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._CheckinComment] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ThumbnailOnForm] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.SMTotalFileCount] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Email2] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HomeAddressCity] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ComputerNetworkName] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.File_x0020_Type] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.AdminTaskDescription] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.RelatedIssues] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._ModerationStatus] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.DisplayTemplateJSTargetScope] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ParentItemID] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.WorkflowItemId] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.GbwCategory] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.CorrectBodyToShow] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.IsNonWorkingDay] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Whereabout] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._ComplianceFlags] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Checkmark] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Role] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.MobilePhone] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Break] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.IMEComment3] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.RadioNumber] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.SipAddress] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.BaseName] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.GoFromHome] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HealthRuleReportLink] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ReferredBy] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.GoingHome] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.WorkState] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ImageWidth] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ShortestThreadIndexId] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HealthRuleVersion] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.DefaultCssFile] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.UserField4] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ThreadIndex] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.WorkflowOutcome] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.AssignedTo] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.SelectedFlag] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.SMTotalSize] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Occurred] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Keywords] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.SelectTitle] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HomeAddressStreet] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ID] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.V4CallTo] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._Comments] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Data] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._Version] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.LastReplyBy] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ConnectionType] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.CallBack] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.BaseAssociationGuid] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.MyEditor] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.V4SendTo] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HasCustomEmailBody] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.WorkflowName] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ShowRepairView] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Indentation] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.AlternateThumbnailUrl] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.EmailBody] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.fAllDayEvent] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.PendingModTime] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._Coverage] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.BillingInformation] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Combine] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.URLwMenu] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.FullName] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ExtendedProperties] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ContactInfo] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.OtherAddressPostalCode] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.LinkFilename] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HomeAddressCountry] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.WorkflowVersion] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.TaskType] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._CopySource] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Modified] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.EmailReferences] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Department] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HolidayWork] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Edit] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HealthRuleCheckEnabled] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Priority] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.RulesUrl] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._Author] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.DisplayTemplateJSConfigurationUrl] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.LinkDiscussionTitleNoMenu] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Home2Number] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.GovernmentIDNumber] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Confirmations] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.WorkflowTemplate] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.XSLStyleIconUrl] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.PublishedDate] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.AppAuthor] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.OtherFaxNumber] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.IsAnswered] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.PrincipalCount] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ParentLeafName] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.DisplayTemplateJSTargetControlType] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.XSLStyleBaseView] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._Format] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.NameOrTitle] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.LeaveEarly] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.WorkflowInstance] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._SharedFileIndex] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.EncodedAbsWebImgUrl] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Participants] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HolidayNightWork] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.RepairDocument] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HealthReportExplanation] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.PersonViewMinimal] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ContentType] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._RightsManagement] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.LinkDiscussionTitle2] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Purpose] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._LastPrinted] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.PersonalWebsite] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Out] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ConfirmedTo] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Group] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.TaskDueDate] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ShowCombineView] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.LinkTitleNoMenu] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.FileDirRef] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.DayOfWeek] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.DisplayTemplateJSTargetListTemplate] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Name] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ActualWork] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.FileLeafRef] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.DueDate] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.TemplateUrl] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Author] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.CallbackNumber] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Hobbies] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ShortComment] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.MessageId] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._EditMenuTableStart2] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ComplianceAssetId] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._UIVersionString] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.WorkflowInstanceID] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HealthReportCategory] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.XMLTZone] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.EmailCalendarSequence] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Confidential] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._ShortcutUniqueId] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.OtherMail] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.WorkflowLink] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ResolvedDate] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.WorkZip] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.EmailTo] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Suffix] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.LastNamePhonetic] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.PreviouslyAssignedTo] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Category] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.V3Comments] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Mileage] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Deleted] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.SortBehavior] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ShortestThreadIndexIdLookup] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.TrimmedBody] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.CellPhone] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._ShortcutWebId] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.WorkspaceLink] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ol_Department] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.In] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.EmailFrom] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Office] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Facilities] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.DiscussionTitleLookup] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.FTPSite] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.WorkCity] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.DisplayTemplateJSTemplateHidden] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.XomlUrl] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ContentTypeId] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.UniqueId] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.StatusBar] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.URLNoMenu] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._Photo] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._ShortcutUrl] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.EncodedAbsUrl] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HealthReportSeverityIcon] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Overbook] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.TaskCompanies] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.NoCrawl] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.XSLStyleCategory] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.TimeZone] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.AttendeeStatus] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ISDNNumber] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.RecurrenceData] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.EMail] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._IsCurrentVersion] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.File_x0020_Size] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.WorkCountry] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.NightWork] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.AssociatedListId] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Created_x0020_By] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._IsRecord] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.owshiddenversion] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.MUILanguages] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.AdminTaskOrder] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.DisplayTemplateJSIconUrl] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.WorkFax] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Expires] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ScheduledWork] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.OrganizationalIDNumber] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.OtherAddressCountry] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.UserField3] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.OtherAddressStateOrProvince] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ChildrensNames] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._ComplianceTagUserId] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.OtherAddressStreet] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ScopeId] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.IconOverlay] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.LinkTitle] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Title] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Threading] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._DCDateCreated] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.JobTitle] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.TaskStatus] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Outcome] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.AssistantsName] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.MessageBody] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Initials] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.RestrictContentTypeId] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.IsSiteAdmin] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HomePhone] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.PermMask] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.AdminTaskAction] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.BodyAndMore] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._Level] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ResolvedBy] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.IsQuestion] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._ComplianceTagWrittenTime] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.EmailHeaders] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.UIVersion] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.CompanyNumber] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.WorkflowAssociation] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._Contributor] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.CompanyPhonetic] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.DecisionStatus] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Item] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ServerUrl] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.AssistantNumber] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._UIVersion] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.EventCanceled] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.UID] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ReplyNoGif] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Start] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.EmailSender] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Event] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ParticipantsPicker] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.IndentLevel] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._CommentCount] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Workspace] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._LikeCount] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.EmailCc] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ToggleQuotedText] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.LinkDiscussionTitle] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.FileRef] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.CarNumber] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.UserField2] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.IssueStatus] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.IMEComment1] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Subject] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Email3] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ContentLanguages] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Anniversary] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Order] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._Category] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.LimitedBody] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ManagersName] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._Status] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.MasterSeriesItemID] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.WorkflowListId] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Picture] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.FormURN] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.TTYTDDNumber] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.OtherNumber] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Attachments] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.AllowEditing] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.BodyWasExpanded] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.PostCategory] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._ResourceType] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Duration] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Overtime] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.StartDate] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.GbwLocation] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.xd_Signature] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.MobileContent] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Preview] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HealthRuleType] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ListType] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.IMEPos] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Predecessors] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.PreviewOnForm] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.TagEventDate] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.DocIcon] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ParentVersionString] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HomeAddressPostalCode] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._ThemePreviewJson] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.PersonImage] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.UserField1] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Company] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.LinkFilenameNoMenu] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._Identifier] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.wic_System_Copyright] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.GUID] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ProgId] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Comment] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ParentID] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Language] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Geolocation] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ThumbnailExists] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.OffsiteParticipantReason] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.IsFeatured] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.WorkAddress] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._ModerationComments] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.EventType] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Created] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.FolderChildCount] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.xd_ProgID] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.InstanceID] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.WhatsNew] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.FreeBusy] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Birthday] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HealthRuleAutoRepairEnabled] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._ShortcutSiteId] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.fRecurrence] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.XSLStyleWPType] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Vacation] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.FSObjType] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ShortestThreadIndex] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._Revision] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.TelexNumber] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.DisplayTemplateJSTemplateType] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.RequiredField] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.IMAddress] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.IsActive] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.TotalWork] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.FileType] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._ComplianceTag] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Nickname] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.PrimaryNumber] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ImageCreateDate] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ThreadingControls] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.NumberOfVacation] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.SystemTask] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.IsRootPost] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Late] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.PagerNumber] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.UserInfoHidden] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Business2Number] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._EndDate] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.FormData] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Notes] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._SourceUrl] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.FileSizeDisplay] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.WorkPhone] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.TaskGroup] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HealthReportRemedy] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.EmailCalendarDateStamp] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.MoreLink] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId._Source] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.MetaInfo] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.DateCompleted] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.SMTotalFileStreamSize] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Completed] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ItemChildCount] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.SelectFilename] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.SurveyTitle] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.DLC_Description] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.QuotedTextWasExpanded] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.SMLastModifiedDate] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HomeFaxNumber] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Categories] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HealthReportSeverity] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.ImageSize] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.BestAnswerId] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.HealthReportServices] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Thumbnail] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.Content] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.PreviewExists] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.LessLink] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.XSLStyleRequiredFields] = true;
				SPBuiltInFieldId.s_dict[SPBuiltInFieldId.IMEUrl] = true;
			}
			bool flag = false;
			SPBuiltInFieldId.s_dict.TryGetValue(fid, out flag);
			return flag;
		}

		// Token: 0x04000E34 RID: 3636
		public static readonly Guid ContentTypeId = new Guid("{03e45e84-1992-4d42-9116-26f756012634}");

		// Token: 0x04000E35 RID: 3637
		public static readonly Guid ContentType = new Guid("{c042a256-787d-4a6f-8a8a-cf6ab767f12d}");

		// Token: 0x04000E36 RID: 3638
		public static readonly Guid ID = new Guid("{1d22ea11-1e32-424e-89ab-9fedbadb6ce1}");

		// Token: 0x04000E37 RID: 3639
		public static readonly Guid Modified = new Guid("{28cf69c5-fa48-462a-b5cd-27b6f9d2bd5f}");

		// Token: 0x04000E38 RID: 3640
		public static readonly Guid Created = new Guid("{8c06beca-0777-48f7-91c7-6da68bc07b69}");

		// Token: 0x04000E39 RID: 3641
		public static readonly Guid Author = new Guid("{1df5e554-ec7e-46a6-901d-d85a3881cb18}");

		// Token: 0x04000E3A RID: 3642
		public static readonly Guid Editor = new Guid("{d31655d1-1d5b-4511-95a1-7a09e9b75bf2}");

		// Token: 0x04000E3B RID: 3643
		public static readonly Guid owshiddenversion = new Guid("{d4e44a66-ee3a-4d02-88c9-4ec5ff3f4cd5}");

		// Token: 0x04000E3C RID: 3644
		public static readonly Guid Subject = new Guid("{76a81629-44d4-4ce1-8d4d-6d7ebcd885fc}");

		// Token: 0x04000E3D RID: 3645
		public static readonly Guid _Author = new Guid("{246d0907-637c-46b7-9aa0-0bb914daa832}");

		// Token: 0x04000E3E RID: 3646
		public static readonly Guid _Category = new Guid("{0fc9cace-c5c2-465d-ae88-b67f2964ca93}");

		// Token: 0x04000E3F RID: 3647
		public static readonly Guid _Status = new Guid("{1dab9b48-2d1a-47b3-878c-8e84f0d211ba}");

		// Token: 0x04000E40 RID: 3648
		public static readonly Guid FileRef = new Guid("{94f89715-e097-4e8b-ba79-ea02aa8b7adb}");

		// Token: 0x04000E41 RID: 3649
		public static readonly Guid FileDirRef = new Guid("{56605df6-8fa1-47e4-a04c-5b384d59609f}");

		// Token: 0x04000E42 RID: 3650
		public static readonly Guid Last_x0020_Modified = new Guid("{173f76c8-aebd-446a-9bc9-769a2bd2c18f}");

		// Token: 0x04000E43 RID: 3651
		public static readonly Guid Created_x0020_Date = new Guid("{998b5cff-4a35-47a7-92f3-3914aa6aa4a2}");

		// Token: 0x04000E44 RID: 3652
		public static readonly Guid File_x0020_Size = new Guid("{8fca95c0-9b7d-456f-8dae-b41ee2728b85}");

		// Token: 0x04000E45 RID: 3653
		public static readonly Guid FSObjType = new Guid("{30bb605f-5bae-48fe-b4e3-1f81d9772af9}");

		// Token: 0x04000E46 RID: 3654
		public static readonly Guid PermMask = new Guid("{ba3c27ee-4791-4867-8821-ff99000bac98}");

		// Token: 0x04000E47 RID: 3655
		public static readonly Guid CheckoutUser = new Guid("{3881510a-4e4a-4ee8-b102-8ee8e2d0dd4b}");

		// Token: 0x04000E48 RID: 3656
		public static readonly Guid VirusStatus = new Guid("{4a389cb9-54dd-4287-a71a-90ff362028bc}");

		// Token: 0x04000E49 RID: 3657
		public static readonly Guid InstanceID = new Guid("{50a54da4-1528-4e67-954a-e2d24f1e9efb}");

		// Token: 0x04000E4A RID: 3658
		public static readonly Guid _CheckinComment = new Guid("{58014f77-5463-437b-ab67-eec79532da67}");

		// Token: 0x04000E4B RID: 3659
		public static readonly Guid MetaInfo = new Guid("{687c7f94-686a-42d3-9b67-2782eac4b4f8}");

		// Token: 0x04000E4C RID: 3660
		public static readonly Guid _Level = new Guid("{43bdd51b-3c5b-4e78-90a8-fb2087f71e70}");

		// Token: 0x04000E4D RID: 3661
		public static readonly Guid _IsCurrentVersion = new Guid("{c101c3e7-122d-4d4d-bc34-58e94a38c816}");

		// Token: 0x04000E4E RID: 3662
		public static readonly Guid _HasCopyDestinations = new Guid("{26d0756c-986a-48a7-af35-bf18ab85ff4a}");

		// Token: 0x04000E4F RID: 3663
		public static readonly Guid _CopySource = new Guid("{6b4e226d-3d88-4a36-808d-a129bf52bccf}");

		// Token: 0x04000E50 RID: 3664
		public static readonly Guid _ModerationStatus = new Guid("{fdc3b2ed-5bf2-4835-a4bc-b885f3396a61}");

		// Token: 0x04000E51 RID: 3665
		public static readonly Guid _ModerationComments = new Guid("{34ad21eb-75bd-4544-8c73-0e08330291fe}");

		// Token: 0x04000E52 RID: 3666
		public static readonly Guid Title = new Guid("{fa564e0f-0c70-4ab9-b863-0177e6ddd247}");

		// Token: 0x04000E53 RID: 3667
		public static readonly Guid WorkflowVersion = new Guid("{f1e020bc-ba26-443f-bf2f-b68715017bbc}");

		// Token: 0x04000E54 RID: 3668
		public static readonly Guid Attachments = new Guid("{67df98f4-9dec-48ff-a553-29bece9c5bf4}");

		// Token: 0x04000E55 RID: 3669
		public static readonly Guid Edit = new Guid("{503f1caa-358e-4918-9094-4a2cdc4bc034}");

		// Token: 0x04000E56 RID: 3670
		public static readonly Guid LinkTitleNoMenu = new Guid("{bc91a437-52e7-49e1-8c4e-4698904b2b6d}");

		// Token: 0x04000E57 RID: 3671
		public static readonly Guid LinkTitle = new Guid("{82642ec8-ef9b-478f-acf9-31f7d45fbc31}");

		// Token: 0x04000E58 RID: 3672
		public static readonly Guid SelectTitle = new Guid("{b1f7969b-ea65-42e1-8b54-b588292635f2}");

		// Token: 0x04000E59 RID: 3673
		public static readonly Guid Order = new Guid("{ca4addac-796f-4b23-b093-d2a3f65c0774}");

		// Token: 0x04000E5A RID: 3674
		public static readonly Guid GUID = new Guid("{ae069f25-3ac2-4256-b9c3-15dbc15da0e0}");

		// Token: 0x04000E5B RID: 3675
		public static readonly Guid WorkflowInstanceID = new Guid("{de8beacf-5505-47cd-80a6-aa44e7ffe2f4}");

		// Token: 0x04000E5C RID: 3676
		public static readonly Guid UniqueId = new Guid("{4b7403de-8d94-43e8-9f0f-137a3e298126}");

		// Token: 0x04000E5D RID: 3677
		public static readonly Guid ProgId = new Guid("{c5c4b81c-f1d9-4b43-a6a2-090df32ebb68}");

		// Token: 0x04000E5E RID: 3678
		public static readonly Guid FileLeafRef = new Guid("{8553196d-ec8d-4564-9861-3dbe931050c8}");

		// Token: 0x04000E5F RID: 3679
		public static readonly Guid ScopeId = new Guid("{dddd2420-b270-4735-93b5-92b713d0944d}");

		// Token: 0x04000E60 RID: 3680
		public static readonly Guid EmailSender = new Guid("{4ce600fb-a927-4911-bfc1-11076b76b522}");

		// Token: 0x04000E61 RID: 3681
		public static readonly Guid EmailTo = new Guid("{caa2cb1e-a124-4068-9496-14feef1a901f}");

		// Token: 0x04000E62 RID: 3682
		public static readonly Guid EmailCc = new Guid("{a6af6df4-feb5-4dbf-bef6-d81230d4a071}");

		// Token: 0x04000E63 RID: 3683
		public static readonly Guid EmailFrom = new Guid("{e7cb6f60-f676-4b1d-89a3-975b6bc78cad}");

		// Token: 0x04000E64 RID: 3684
		public static readonly Guid EmailSubject = new Guid("{072e9bb6-a643-44ce-b6fb-8b574a792556}");

		// Token: 0x04000E65 RID: 3685
		public static readonly Guid EmailCalendarUid = new Guid("{f4e00567-8a9d-451b-82d4-a4447f9bd9a5}");

		// Token: 0x04000E66 RID: 3686
		public static readonly Guid EmailCalendarSequence = new Guid("{7a0cb12b-c70c-4f99-99f1-a232783a87d7}");

		// Token: 0x04000E67 RID: 3687
		public static readonly Guid EmailCalendarDateStamp = new Guid("{32f182ba-284e-4a87-93c3-936a6585af39}");

		// Token: 0x04000E68 RID: 3688
		public static readonly Guid _UIVersion = new Guid("{7841bf41-43d0-4434-9f50-a673baef7631}");

		// Token: 0x04000E69 RID: 3689
		public static readonly Guid _UIVersionString = new Guid("{dce8262a-3ae9-45aa-aab4-83bd75fb738a}");

		// Token: 0x04000E6A RID: 3690
		public static readonly Guid Modified_x0020_By = new Guid("{822c78e3-1ea9-4943-b449-57863ad33ca9}");

		// Token: 0x04000E6B RID: 3691
		public static readonly Guid Created_x0020_By = new Guid("{4dd7e525-8d6b-4cb4-9d3e-44ee25f973eb}");

		// Token: 0x04000E6C RID: 3692
		public static readonly Guid File_x0020_Type = new Guid("{39360f11-34cf-4356-9945-25c44e68dade}");

		// Token: 0x04000E6D RID: 3693
		public static readonly Guid HTML_x0020_File_x0020_Type = new Guid("{0c5e0085-eb30-494b-9cdd-ece1d3c649a2}");

		// Token: 0x04000E6E RID: 3694
		public static readonly Guid _SourceUrl = new Guid("{c63a459d-54ba-4ab7-933a-dcf1c6fadec2}");

		// Token: 0x04000E6F RID: 3695
		public static readonly Guid _SharedFileIndex = new Guid("{034998e9-bf1c-4288-bbbd-00eacfc64410}");

		// Token: 0x04000E70 RID: 3696
		public static readonly Guid LinkFilenameNoMenu = new Guid("{9d30f126-ba48-446b-b8f9-83745f322ebe}");

		// Token: 0x04000E71 RID: 3697
		public static readonly Guid _EditMenuTableStart = new Guid("{3c6303be-e21f-4366-80d7-d6d0a3b22c7a}");

		// Token: 0x04000E72 RID: 3698
		public static readonly Guid _EditMenuTableEnd = new Guid("{2ea78cef-1bf9-4019-960a-02c41636cb47}");

		// Token: 0x04000E73 RID: 3699
		public static readonly Guid LinkFilename = new Guid("{5cc6dc79-3710-4374-b433-61cb4a686c12}");

		// Token: 0x04000E74 RID: 3700
		public static readonly Guid SelectFilename = new Guid("{5f47e085-2150-41dc-b661-442f3027f552}");

		// Token: 0x04000E75 RID: 3701
		public static readonly Guid DocIcon = new Guid("{081c6e4c-5c14-4f20-b23e-1a71ceb6a67c}");

		// Token: 0x04000E76 RID: 3702
		public static readonly Guid ServerUrl = new Guid("{105f76ce-724a-4bba-aece-f81f2fce58f5}");

		// Token: 0x04000E77 RID: 3703
		public static readonly Guid EncodedAbsUrl = new Guid("{7177cfc7-f399-4d4d-905d-37dd51bc90bf}");

		// Token: 0x04000E78 RID: 3704
		public static readonly Guid BaseName = new Guid("{7615464b-559e-4302-b8e2-8f440b913101}");

		// Token: 0x04000E79 RID: 3705
		public static readonly Guid FileSizeDisplay = new Guid("{78a07ba4-bda8-4357-9e0f-580d64487583}");

		// Token: 0x04000E7A RID: 3706
		public static readonly Guid Body = new Guid("{7662cd2c-f069-4dba-9e35-082cf976e170}");

		// Token: 0x04000E7B RID: 3707
		public static readonly Guid Expires = new Guid("{6a09e75b-8d17-4698-94a8-371eda1af1ac}");

		// Token: 0x04000E7C RID: 3708
		public static readonly Guid URL = new Guid("{c29e077d-f466-4d8e-8bbe-72b66c5f205c}");

		// Token: 0x04000E7D RID: 3709
		public static readonly Guid _Comments = new Guid("{52578fc3-1f01-4f4d-b016-94ccbcf428cf}");

		// Token: 0x04000E7E RID: 3710
		public static readonly Guid _EndDate = new Guid("{8a121252-85a9-443d-8217-a1b57020fadf}");

		// Token: 0x04000E7F RID: 3711
		public static readonly Guid EndDate = new Guid("{2684f9f2-54be-429f-ba06-76754fc056bf}");

		// Token: 0x04000E80 RID: 3712
		public static readonly Guid URLwMenu = new Guid("{2a9ab6d3-268a-4c1c-9897-e5f018f87e64}");

		// Token: 0x04000E81 RID: 3713
		public static readonly Guid URLNoMenu = new Guid("{aeaf07ee-d2fb-448b-a7a3-cf7e062d6c2a}");

		// Token: 0x04000E82 RID: 3714
		public static readonly Guid LastNamePhonetic = new Guid("{fdc8216d-dabf-441d-8ac0-f6c626fbdc24}");

		// Token: 0x04000E83 RID: 3715
		public static readonly Guid FirstName = new Guid("{4a722dd4-d406-4356-93f9-2550b8f50dd0}");

		// Token: 0x04000E84 RID: 3716
		public static readonly Guid FirstNamePhonetic = new Guid("{ea8f7ca9-2a0e-4a89-b8bf-c51a6af62c73}");

		// Token: 0x04000E85 RID: 3717
		public static readonly Guid FullName = new Guid("{475c2610-c157-4b91-9e2d-6855031b3538}");

		// Token: 0x04000E86 RID: 3718
		public static readonly Guid CompanyPhonetic = new Guid("{034aae88-6e9a-4e41-bc8a-09b6c15fcdf4}");

		// Token: 0x04000E87 RID: 3719
		public static readonly Guid Company = new Guid("{038d1503-4629-40f6-adaf-b47d1ab2d4fe}");

		// Token: 0x04000E88 RID: 3720
		public static readonly Guid JobTitle = new Guid("{c4e0f350-52cc-4ede-904c-dd71a3d11f7d}");

		// Token: 0x04000E89 RID: 3721
		public static readonly Guid WorkPhone = new Guid("{fd630629-c165-4513-b43c-fdb16b86a14d}");

		// Token: 0x04000E8A RID: 3722
		public static readonly Guid HomePhone = new Guid("{2ab923eb-9880-4b47-9965-ebf93ae15487}");

		// Token: 0x04000E8B RID: 3723
		public static readonly Guid CellPhone = new Guid("{2a464df1-44c1-4851-949d-fcd270f0ccf2}");

		// Token: 0x04000E8C RID: 3724
		public static readonly Guid WorkFax = new Guid("{9d1cacc8-f452-4bc1-a751-050595ad96e1}");

		// Token: 0x04000E8D RID: 3725
		public static readonly Guid WorkAddress = new Guid("{fc2e188e-ba91-48c9-9dd3-16431afddd50}");

		// Token: 0x04000E8E RID: 3726
		public static readonly Guid _Photo = new Guid("{1020c8a0-837a-4f1b-baa1-e35aff6da169}");

		// Token: 0x04000E8F RID: 3727
		public static readonly Guid WorkCity = new Guid("{6ca7bd7f-b490-402e-af1b-2813cf087b1e}");

		// Token: 0x04000E90 RID: 3728
		public static readonly Guid WorkState = new Guid("{ceac61d3-dda9-468b-b276-f4a6bb93f14f}");

		// Token: 0x04000E91 RID: 3729
		public static readonly Guid WorkZip = new Guid("{9a631556-3dac-49db-8d2f-fb033b0fdc24}");

		// Token: 0x04000E92 RID: 3730
		public static readonly Guid WorkCountry = new Guid("{3f3a5c85-9d5a-4663-b925-8b68a678ea3a}");

		// Token: 0x04000E93 RID: 3731
		public static readonly Guid WebPage = new Guid("{a71affd2-dcc7-4529-81bc-2fe593154a5f}");

		// Token: 0x04000E94 RID: 3732
		public static readonly Guid Priority = new Guid("{a8eb573e-9e11-481a-a8c9-1104a54b2fbd}");

		// Token: 0x04000E95 RID: 3733
		public static readonly Guid TaskStatus = new Guid("{c15b34c3-ce7d-490a-b133-3f4de8801b76}");

		// Token: 0x04000E96 RID: 3734
		public static readonly Guid PercentComplete = new Guid("{d2311440-1ed6-46ea-b46d-daa643dc3886}");

		// Token: 0x04000E97 RID: 3735
		public static readonly Guid AssignedTo = new Guid("{53101f38-dd2e-458c-b245-0c236cc13d1a}");

		// Token: 0x04000E98 RID: 3736
		public static readonly Guid TaskGroup = new Guid("{50d8f08c-8e99-4948-97bf-2be41fa34a0d}");

		// Token: 0x04000E99 RID: 3737
		public static readonly Guid StartDate = new Guid("{64cd368d-2f95-4bfc-a1f9-8d4324ecb007}");

		// Token: 0x04000E9A RID: 3738
		public static readonly Guid TaskDueDate = new Guid("{cd21b4c2-6841-4f9e-a23a-738a65f99889}");

		// Token: 0x04000E9B RID: 3739
		public static readonly Guid WorkflowLink = new Guid("{58ddda52-c2a3-4650-9178-3bbc1f6e36da}");

		// Token: 0x04000E9C RID: 3740
		public static readonly Guid OffsiteParticipant = new Guid("{16b6952f-3ce6-45e0-8f4e-42dac6e12441}");

		// Token: 0x04000E9D RID: 3741
		public static readonly Guid OffsiteParticipantReason = new Guid("{4a799ba5-f449-4796-b43e-aa5186c3c414}");

		// Token: 0x04000E9E RID: 3742
		public static readonly Guid WorkflowOutcome = new Guid("{18e1c6fa-ae37-4102-890a-cfb0974ef494}");

		// Token: 0x04000E9F RID: 3743
		public static readonly Guid WorkflowName = new Guid("{e506d6ca-c2da-4164-b858-306f1c41c9ec}");

		// Token: 0x04000EA0 RID: 3744
		public static readonly Guid TaskType = new Guid("{8d96aa48-9dff-46cf-8538-84c747ffa877}");

		// Token: 0x04000EA1 RID: 3745
		public static readonly Guid FormURN = new Guid("{17ca3a22-fdfe-46eb-99b5-9646baed3f16}");

		// Token: 0x04000EA2 RID: 3746
		public static readonly Guid FormData = new Guid("{78eae64a-f5f2-49af-b416-3247b76f46a1}");

		// Token: 0x04000EA3 RID: 3747
		public static readonly Guid EmailBody = new Guid("{8cbb9252-1035-4156-9c35-f54e9056c65a}");

		// Token: 0x04000EA4 RID: 3748
		public static readonly Guid HasCustomEmailBody = new Guid("{47f68c3b-8930-406f-bde2-4a8c669ee87c}");

		// Token: 0x04000EA5 RID: 3749
		public static readonly Guid SendEmailNotification = new Guid("{cb2413f2-7de9-4afc-8587-1ca3f563f624}");

		// Token: 0x04000EA6 RID: 3750
		public static readonly Guid PendingModTime = new Guid("{4d2444c2-0e97-476c-a2a3-e9e4a9c73009}");

		// Token: 0x04000EA7 RID: 3751
		public static readonly Guid Completed = new Guid("{35363960-d998-4aad-b7e8-058dfe2c669e}");

		// Token: 0x04000EA8 RID: 3752
		public static readonly Guid WorkflowListId = new Guid("{1bfee788-69b7-4765-b109-d4d9c31d1ac1}");

		// Token: 0x04000EA9 RID: 3753
		public static readonly Guid WorkflowItemId = new Guid("{8e234c69-02b0-42d9-8046-d5f49bf0174f}");

		// Token: 0x04000EAA RID: 3754
		public static readonly Guid ExtendedProperties = new Guid("{1c5518e2-1e99-49fe-bfc6-1a8de3ba16e2}");

		// Token: 0x04000EAB RID: 3755
		public static readonly Guid AdminTaskAction = new Guid("{7b016ee5-70aa-4abb-8aa3-01795b4efe6f}");

		// Token: 0x04000EAC RID: 3756
		public static readonly Guid AdminTaskDescription = new Guid("{93490584-b6a8-4996-aa00-ead5f59aae0d}");

		// Token: 0x04000EAD RID: 3757
		public static readonly Guid AdminTaskOrder = new Guid("{cf935cc2-a00c-4ad3-bca1-0865ab15afc1}");

		// Token: 0x04000EAE RID: 3758
		public static readonly Guid Service = new Guid("{48b4a73e-8853-44ac-83a8-3a4bd59ce9ec}");

		// Token: 0x04000EAF RID: 3759
		public static readonly Guid SystemTask = new Guid("{af0a3d4b-3ceb-449e-9bf4-51103f2032e3}");

		// Token: 0x04000EB0 RID: 3760
		public static readonly Guid Location = new Guid("{288f5f32-8462-4175-8f09-dd7ba29359a9}");

		// Token: 0x04000EB1 RID: 3761
		public static readonly Guid fRecurrence = new Guid("{f2e63656-135e-4f1c-8fc2-ccbe74071901}");

		// Token: 0x04000EB2 RID: 3762
		public static readonly Guid WorkspaceLink = new Guid("{08fc65f9-48eb-4e99-bd61-5946c439e691}");

		// Token: 0x04000EB3 RID: 3763
		public static readonly Guid EventType = new Guid("{5d1d4e76-091a-4e03-ae83-6a59847731c0}");

		// Token: 0x04000EB4 RID: 3764
		public static readonly Guid UID = new Guid("{63055d04-01b5-48f3-9e1e-e564e7c6b23b}");

		// Token: 0x04000EB5 RID: 3765
		public static readonly Guid RecurrenceID = new Guid("{dfcc8fff-7c4c-45d6-94ed-14ce0719efef}");

		// Token: 0x04000EB6 RID: 3766
		public static readonly Guid EventCanceled = new Guid("{b8bbe503-bb22-4237-8d9e-0587756a2176}");

		// Token: 0x04000EB7 RID: 3767
		public static readonly Guid Duration = new Guid("{4d54445d-1c84-4a6d-b8db-a51ded4e1acc}");

		// Token: 0x04000EB8 RID: 3768
		public static readonly Guid RecurrenceData = new Guid("{d12572d0-0a1e-4438-89b5-4d0430be7603}");

		// Token: 0x04000EB9 RID: 3769
		public static readonly Guid TimeZone = new Guid("{6cc1c612-748a-48d8-88f2-944f477f301b}");

		// Token: 0x04000EBA RID: 3770
		public static readonly Guid XMLTZone = new Guid("{c4b72ed6-45aa-4422-bff1-2b6750d30819}");

		// Token: 0x04000EBB RID: 3771
		public static readonly Guid MasterSeriesItemID = new Guid("{9b2bed84-7769-40e3-9b1d-7954a4053834}");

		// Token: 0x04000EBC RID: 3772
		public static readonly Guid Workspace = new Guid("{881eac4a-55a5-48b6-a28e-8329d7486120}");

		// Token: 0x04000EBD RID: 3773
		public static readonly Guid BannerUrl = new Guid("{ea588e51-855c-4533-9f5a-f21d7e19564e}");

		// Token: 0x04000EBE RID: 3774
		public static readonly Guid Geolocation = new Guid("{ea7208d9-8d79-4553-9572-6e83377f523a}");

		// Token: 0x04000EBF RID: 3775
		public static readonly Guid IssueStatus = new Guid("{3f277a5c-c7ae-4bbe-9d44-0456fb548f94}");

		// Token: 0x04000EC0 RID: 3776
		public static readonly Guid Comment = new Guid("{6df9bd52-550e-4a30-bc31-a4366832a87f}");

		// Token: 0x04000EC1 RID: 3777
		public static readonly Guid Comments = new Guid("{9da97a8a-1da5-4a77-98d3-4bc10456e700}");

		// Token: 0x04000EC2 RID: 3778
		public static readonly Guid Category = new Guid("{6df9bd52-550e-4a30-bc31-a4366832a87d}");

		// Token: 0x04000EC3 RID: 3779
		public static readonly Guid RelatedIssues = new Guid("{875fab27-6e95-463b-a4a6-82544f1027fb}");

		// Token: 0x04000EC4 RID: 3780
		public static readonly Guid LinkIssueIDNoMenu = new Guid("{03f89857-27c9-4b58-aaab-620647deda9b}");

		// Token: 0x04000EC5 RID: 3781
		public static readonly Guid V3Comments = new Guid("{6df9bd52-550e-4a30-bc31-a4366832a87e}");

		// Token: 0x04000EC6 RID: 3782
		public static readonly Guid Name = new Guid("{bfc6f32c-668c-43c4-a903-847cca2f9b3c}");

		// Token: 0x04000EC7 RID: 3783
		public static readonly Guid EMail = new Guid("{fce16b4c-fe53-4793-aaab-b4892e736d15}");

		// Token: 0x04000EC8 RID: 3784
		public static readonly Guid Notes = new Guid("{e241f186-9b94-415c-9f66-255ce7f86235}");

		// Token: 0x04000EC9 RID: 3785
		public static readonly Guid IsSiteAdmin = new Guid("{9ba260b2-85a1-4a32-ad7a-63eaceffe6b4}");

		// Token: 0x04000ECA RID: 3786
		public static readonly Guid Deleted = new Guid("{4ed6dfdf-86a8-4894-bd1b-4fa28042be53}");

		// Token: 0x04000ECB RID: 3787
		public static readonly Guid Picture = new Guid("{d9339777-b964-489a-bf09-2ac3c3fe5f0d}");

		// Token: 0x04000ECC RID: 3788
		public static readonly Guid Department = new Guid("{05fdf852-4b64-4096-9b2b-d2a62a86bc59}");

		// Token: 0x04000ECD RID: 3789
		public static readonly Guid SipAddress = new Guid("{829c275d-8744-4d9b-a42f-53f53eb60559}");

		// Token: 0x04000ECE RID: 3790
		public static readonly Guid OtherMail = new Guid("{9dc5bba2-9c3e-4f46-a845-e25330b5eaf6}");

		// Token: 0x04000ECF RID: 3791
		public static readonly Guid IsActive = new Guid("{af5036db-36f4-46c8-bde7-a677bd0ef280}");

		// Token: 0x04000ED0 RID: 3792
		public static readonly Guid TrimmedBody = new Guid("{6d0f8993-5050-41f3-be6c-18902d282357}");

		// Token: 0x04000ED1 RID: 3793
		public static readonly Guid DiscussionLastUpdated = new Guid("{59956c56-30dd-4cb1-bf12-ef693b42679c}");

		// Token: 0x04000ED2 RID: 3794
		public static readonly Guid MessageId = new Guid("{2ef29342-2f5f-4052-90d3-8192e0705e51}");

		// Token: 0x04000ED3 RID: 3795
		public static readonly Guid ThreadTopic = new Guid("{769b99d9-d361-4948-b687-f01332391629}");

		// Token: 0x04000ED4 RID: 3796
		public static readonly Guid ThreadIndex = new Guid("{cef73bf1-edf6-4dd9-9098-a07d83984700}");

		// Token: 0x04000ED5 RID: 3797
		public static readonly Guid EmailReferences = new Guid("{124527a9-fc10-48ff-8d44-960a7db405f8}");

		// Token: 0x04000ED6 RID: 3798
		public static readonly Guid RelevantMessages = new Guid("{9161f6cb-a8e6-47b8-9d24-89415de691f7}");

		// Token: 0x04000ED7 RID: 3799
		public static readonly Guid ParentFolderId = new Guid("{a9ec25bf-5a22-4658-bd19-484e52efbe1a}");

		// Token: 0x04000ED8 RID: 3800
		public static readonly Guid ShortestThreadIndex = new Guid("{4753e73b-5b5d-4bbc-8e09-c9683b0d40a7}");

		// Token: 0x04000ED9 RID: 3801
		public static readonly Guid ShortestThreadIndexId = new Guid("{2bec4782-695f-406d-9e50-f1d39a2b8eb6}");

		// Token: 0x04000EDA RID: 3802
		public static readonly Guid ShortestThreadIndexIdLookup = new Guid("{8ffccefe-998b-4896-a6df-32d566f69141}");

		// Token: 0x04000EDB RID: 3803
		public static readonly Guid DiscussionTitleLookup = new Guid("{f0218b98-d0d6-4fc1-b15b-aabeb89f32a9}");

		// Token: 0x04000EDC RID: 3804
		public static readonly Guid DiscussionTitle = new Guid("{c5abfdc7-3435-4183-9207-3d1146895cf8}");

		// Token: 0x04000EDD RID: 3805
		public static readonly Guid ParentItemEditor = new Guid("{ff90fecb-7f46-44f5-9698-db44a81b2a8b}");

		// Token: 0x04000EDE RID: 3806
		public static readonly Guid ParentItemID = new Guid("{7d014138-1886-41f0-834f-ba9f4e72f33b}");

		// Token: 0x04000EDF RID: 3807
		public static readonly Guid LastReplyBy = new Guid("{7f15088c-1448-41c7-a125-18a3a90ce543}");

		// Token: 0x04000EE0 RID: 3808
		public static readonly Guid IsQuestion = new Guid("{7aead996-f9f9-4682-9e0e-f5634ab352c8}");

		// Token: 0x04000EE1 RID: 3809
		public static readonly Guid BestAnswerId = new Guid("{a8b93fba-7396-443d-9884-ee332caa4560}");

		// Token: 0x04000EE2 RID: 3810
		public static readonly Guid IsAnswered = new Guid("{32b1ca82-a25b-48d1-b78d-3a956ba07c41}");

		// Token: 0x04000EE3 RID: 3811
		public static readonly Guid LinkDiscussionTitleNoMenu = new Guid("{3ac9353f-613f-42bd-98e1-530e9fd1cbf6}");

		// Token: 0x04000EE4 RID: 3812
		public static readonly Guid LinkDiscussionTitle = new Guid("{46045bc4-283a-4826-b3dd-7a78d790b266}");

		// Token: 0x04000EE5 RID: 3813
		public static readonly Guid LinkDiscussionTitle2 = new Guid("{b4e31c47-f962-4f9f-9132-eb555a1a026c}");

		// Token: 0x04000EE6 RID: 3814
		public static readonly Guid ReplyNoGif = new Guid("{87cda0e2-fc57-4eec-a696-b0de2f61f361}");

		// Token: 0x04000EE7 RID: 3815
		public static readonly Guid ThreadingControls = new Guid("{c55a4674-640b-4bae-8738-ce0439e6f6d4}");

		// Token: 0x04000EE8 RID: 3816
		public static readonly Guid IndentLevel = new Guid("{68227570-72dd-4816-b6b6-4b81ff99a393}");

		// Token: 0x04000EE9 RID: 3817
		public static readonly Guid Indentation = new Guid("{26c4f53e-733a-4202-814b-377492b6c841}");

		// Token: 0x04000EEA RID: 3818
		public static readonly Guid StatusBar = new Guid("{f90bce56-87dc-4d73-bfcb-03fcaf670500}");

		// Token: 0x04000EEB RID: 3819
		public static readonly Guid BodyAndMore = new Guid("{c7e9537e-bde4-4923-a100-adbd9e0a0a0d}");

		// Token: 0x04000EEC RID: 3820
		public static readonly Guid MessageBody = new Guid("{fbba993f-afee-4e00-b9be-36bc660dcdd1}");

		// Token: 0x04000EED RID: 3821
		public static readonly Guid BodyWasExpanded = new Guid("{af82aa75-3039-4573-84a8-73ffdfd22733}");

		// Token: 0x04000EEE RID: 3822
		public static readonly Guid QuotedTextWasExpanded = new Guid("{e393d344-2e8c-425b-a8c3-89ac3144c9a2}");

		// Token: 0x04000EEF RID: 3823
		public static readonly Guid CorrectBodyToShow = new Guid("{b0204f69-2253-43d2-99ad-c0df00031b66}");

		// Token: 0x04000EF0 RID: 3824
		public static readonly Guid FullBody = new Guid("{9c4be348-663a-4172-a38a-9714b2634c17}");

		// Token: 0x04000EF1 RID: 3825
		public static readonly Guid LimitedBody = new Guid("{61b97279-cbc0-4aa9-a362-f1ff249c1706}");

		// Token: 0x04000EF2 RID: 3826
		public static readonly Guid MoreLink = new Guid("{fb6c2494-1b14-49b0-a7ca-0506d6e85a62}");

		// Token: 0x04000EF3 RID: 3827
		public static readonly Guid LessLink = new Guid("{076193bd-865b-4de7-9633-1f12069a6fff}");

		// Token: 0x04000EF4 RID: 3828
		public static readonly Guid ToggleQuotedText = new Guid("{e451420d-4e62-43e3-af83-010d36e353a2}");

		// Token: 0x04000EF5 RID: 3829
		public static readonly Guid Threading = new Guid("{58ca6516-51cd-41fb-a908-dd2a4aeea8bc}");

		// Token: 0x04000EF6 RID: 3830
		public static readonly Guid PersonImage = new Guid("{adfe65ee-74bb-4771-bec5-d691d9a6a14e}");

		// Token: 0x04000EF7 RID: 3831
		public static readonly Guid PersonViewMinimal = new Guid("{b4ab471e-0262-462a-8b3f-c1dfc9e2d5fd}");

		// Token: 0x04000EF8 RID: 3832
		public static readonly Guid IsRootPost = new Guid("{bd2216c1-a2f3-48c0-b21c-dc297d0cc658}");

		// Token: 0x04000EF9 RID: 3833
		public static readonly Guid Combine = new Guid("{e52012a0-51eb-4c0c-8dfb-9b8a0ebedcb6}");

		// Token: 0x04000EFA RID: 3834
		public static readonly Guid RepairDocument = new Guid("{5d36727b-bcb2-47d2-a231-1f0bc63b7439}");

		// Token: 0x04000EFB RID: 3835
		public static readonly Guid ShowRepairView = new Guid("{11851948-b05e-41be-9d9f-bc3bf55d1de3}");

		// Token: 0x04000EFC RID: 3836
		public static readonly Guid ShowCombineView = new Guid("{086f2b30-460c-4251-b75a-da88a5b205c1}");

		// Token: 0x04000EFD RID: 3837
		public static readonly Guid TemplateUrl = new Guid("{4b1bf6c6-4f39-45ac-acd5-16fe7a214e5e}");

		// Token: 0x04000EFE RID: 3838
		public static readonly Guid xd_ProgID = new Guid("{cd1ecb9f-dd4e-4f29-ab9e-e9ff40048d64}");

		// Token: 0x04000EFF RID: 3839
		public static readonly Guid xd_Signature = new Guid("{fbf29b2d-cae5-49aa-8e0a-29955b540122}");

		// Token: 0x04000F00 RID: 3840
		public static readonly Guid WorkflowInstance = new Guid("{de21c770-a12b-4f88-af4b-aeebd897c8c2}");

		// Token: 0x04000F01 RID: 3841
		public static readonly Guid WorkflowAssociation = new Guid("{8d426880-8d96-459b-ae48-e8b3836d8b9d}");

		// Token: 0x04000F02 RID: 3842
		public static readonly Guid WorkflowTemplate = new Guid("{bfb1589e-2016-4b98-ae62-e91979c3224f}");

		// Token: 0x04000F03 RID: 3843
		public static readonly Guid List = new Guid("{f44e428b-61c8-4100-a911-a3a635f43bb5}");

		// Token: 0x04000F04 RID: 3844
		public static readonly Guid Item = new Guid("{92b8e9d0-a11b-418f-bf1c-c44aaa73075d}");

		// Token: 0x04000F05 RID: 3845
		public static readonly Guid User = new Guid("{5928ff1f-daa1-406c-b4a9-190485a448cb}");

		// Token: 0x04000F06 RID: 3846
		public static readonly Guid Occurred = new Guid("{5602dc33-a60a-4dec-bd23-d18dfcef861d}");

		// Token: 0x04000F07 RID: 3847
		public static readonly Guid Event = new Guid("{20a1a5b1-fddf-4420-ac68-9701490e09af}");

		// Token: 0x04000F08 RID: 3848
		public static readonly Guid Group = new Guid("{c86a2f7f-7680-4a0b-8907-39c4f4855a35}");

		// Token: 0x04000F09 RID: 3849
		public static readonly Guid Outcome = new Guid("{dcde7b1f-918b-4ed5-819f-9798f8abac37}");

		// Token: 0x04000F0A RID: 3850
		public static readonly Guid DLC_Duration = new Guid("{80289bac-fd36-4848-b67a-bc8b5b621ec2}");

		// Token: 0x04000F0B RID: 3851
		public static readonly Guid DLC_Description = new Guid("{2fd53156-ff9d-4cc3-b0ac-fe8a7bc82283}");

		// Token: 0x04000F0C RID: 3852
		public static readonly Guid Data = new Guid("{38269294-165e-448a-a6b9-f0e09688f3f9}");

		// Token: 0x04000F0D RID: 3853
		public static readonly Guid Purpose = new Guid("{8ee23f39-e2d1-4b46-8945-42386b24829d}");

		// Token: 0x04000F0E RID: 3854
		public static readonly Guid ConnectionType = new Guid("{939dfb93-3107-44c6-a98f-dd88dca3f8cf}");

		// Token: 0x04000F0F RID: 3855
		public static readonly Guid FileType = new Guid("{c53a03f3-f930-4ef2-b166-e0f2210c13c0}");

		// Token: 0x04000F10 RID: 3856
		public static readonly Guid ImageSize = new Guid("{922551b8-c7e0-46a6-b7e3-3cf02917f68a}");

		// Token: 0x04000F11 RID: 3857
		public static readonly Guid ImageWidth = new Guid("{7e68a0f9-af76-404c-9613-6f82bc6dc28c}");

		// Token: 0x04000F12 RID: 3858
		public static readonly Guid ImageHeight = new Guid("{1944c034-d61b-42af-aa84-647f2e74ca70}");

		// Token: 0x04000F13 RID: 3859
		public static readonly Guid ImageCreateDate = new Guid("{a5d2f824-bc53-422e-87fd-765939d863a5}");

		// Token: 0x04000F14 RID: 3860
		public static readonly Guid EncodedAbsThumbnailUrl = new Guid("{b9e6f3ae-5632-4b13-b636-9d1a2bd67120}");

		// Token: 0x04000F15 RID: 3861
		public static readonly Guid EncodedAbsWebImgUrl = new Guid("{a1ca0063-779f-49f9-999c-a4a2e3645b07}");

		// Token: 0x04000F16 RID: 3862
		public static readonly Guid SelectedFlag = new Guid("{7ebf72ca-a307-4c18-9e5b-9d89e1dae74f}");

		// Token: 0x04000F17 RID: 3863
		public static readonly Guid NameOrTitle = new Guid("{76d1cc87-56de-432c-8a2a-16e5ba5331b3}");

		// Token: 0x04000F18 RID: 3864
		public static readonly Guid RequiredField = new Guid("{de1baa4b-2117-473b-aa0c-4d824034142d}");

		// Token: 0x04000F19 RID: 3865
		public static readonly Guid Keywords = new Guid("{b66e9b50-a28e-469b-b1a0-af0e45486874}");

		// Token: 0x04000F1A RID: 3866
		public static readonly Guid Thumbnail = new Guid("{ac7bb138-02dc-40eb-b07a-84c15575b6e9}");

		// Token: 0x04000F1B RID: 3867
		public static readonly Guid Preview = new Guid("{bd716b26-546d-43f2-b229-62699581fa9f}");

		// Token: 0x04000F1C RID: 3868
		public static readonly Guid DecisionStatus = new Guid("{ac3a1092-34ad-42b2-8d47-a79d01d9f516}");

		// Token: 0x04000F1D RID: 3869
		public static readonly Guid AttendeeStatus = new Guid("{3329f39d-70ed-4858-b8c8-c5237634bf08}");

		// Token: 0x04000F1E RID: 3870
		public static readonly Guid fAllDayEvent = new Guid("{7d95d1f4-f5fd-4a70-90cd-b35abc9b5bc8}");

		// Token: 0x04000F1F RID: 3871
		public static readonly Guid Language = new Guid("{d81529e8-384c-4ca6-9c43-c86a256e6a44}");

		// Token: 0x04000F20 RID: 3872
		public static readonly Guid SurveyTitle = new Guid("{e6f528fb-2e22-483d-9c80-f2536acdc6de}");

		// Token: 0x04000F21 RID: 3873
		public static readonly Guid WikiField = new Guid("{c33527b4-d920-4587-b791-45024d00068a}");

		// Token: 0x04000F22 RID: 3874
		public static readonly Guid PublishedDate = new Guid("{b1b53d80-23d6-e31b-b235-3a286b9f10ea}");

		// Token: 0x04000F23 RID: 3875
		public static readonly Guid PostCategory = new Guid("{38bea83b-350a-1a6e-f34a-93a6af31338b}");

		// Token: 0x04000F24 RID: 3876
		public static readonly Guid BaseAssociationGuid = new Guid("{e9359d15-261b-48f6-a302-01419a68d4de}");

		// Token: 0x04000F25 RID: 3877
		public static readonly Guid XomlUrl = new Guid("{566da236-762b-4a76-ad1f-b08b3c703fce}");

		// Token: 0x04000F26 RID: 3878
		public static readonly Guid RulesUrl = new Guid("{ad97fbac-70af-4860-a078-5ee704946f93}");

		// Token: 0x04000F27 RID: 3879
		public static readonly Guid Categories = new Guid("{9ebcd900-9d05-46c8-8f4d-e46e87328844}");

		// Token: 0x04000F28 RID: 3880
		public static readonly Guid ol_EventAddress = new Guid("{493896da-0a4f-46ec-a68e-9cfd1a5fc19b}");

		// Token: 0x04000F29 RID: 3881
		public static readonly Guid DateCompleted = new Guid("{24bfa3c2-e6a0-4651-80e9-3db44bf52147}");

		// Token: 0x04000F2A RID: 3882
		public static readonly Guid TotalWork = new Guid("{f3c4a259-19a2-44b8-ab3d-e9145d07d538}");

		// Token: 0x04000F2B RID: 3883
		public static readonly Guid ActualWork = new Guid("{b0b3407e-1c33-40ed-a37c-2430b7a5d081}");

		// Token: 0x04000F2C RID: 3884
		public static readonly Guid TaskCompanies = new Guid("{3914f98e-6d99-4218-9ba3-af7370b9e7bc}");

		// Token: 0x04000F2D RID: 3885
		public static readonly Guid Mileage = new Guid("{3126c2f1-063e-4892-828f-0696ec6e105f}");

		// Token: 0x04000F2E RID: 3886
		public static readonly Guid BillingInformation = new Guid("{4f03f66b-fb1e-4ed2-ab8e-f6ed3fe14844}");

		// Token: 0x04000F2F RID: 3887
		public static readonly Guid Role = new Guid("{eeaeaaf1-4110-465b-905e-df1073a7e0e6}");

		// Token: 0x04000F30 RID: 3888
		public static readonly Guid MiddleName = new Guid("{418c8d29-6f2e-44c3-8955-2cd7ec3e2151}");

		// Token: 0x04000F31 RID: 3889
		public static readonly Guid Suffix = new Guid("{d886eba3-d018-4103-a322-d5780127ef8a}");

		// Token: 0x04000F32 RID: 3890
		public static readonly Guid AssistantNumber = new Guid("{f55de332-074e-4e71-a71a-b90abfad51ae}");

		// Token: 0x04000F33 RID: 3891
		public static readonly Guid Business2Number = new Guid("{6547d03a-76d3-4d74-9d34-f51b837c0879}");

		// Token: 0x04000F34 RID: 3892
		public static readonly Guid CallbackNumber = new Guid("{344e9657-b17f-4344-a834-ff7c056bcc5e}");

		// Token: 0x04000F35 RID: 3893
		public static readonly Guid CarNumber = new Guid("{92a011a9-fd1b-42e0-b6fa-afcfee1928fa}");

		// Token: 0x04000F36 RID: 3894
		public static readonly Guid CompanyNumber = new Guid("{27cb1283-bda2-4ae8-bcff-71725b674dbb}");

		// Token: 0x04000F37 RID: 3895
		public static readonly Guid Home2Number = new Guid("{8c5a385d-2fff-42da-a4c5-f6a904f2e491}");

		// Token: 0x04000F38 RID: 3896
		public static readonly Guid HomeFaxNumber = new Guid("{c189a857-e6b0-488f-83a0-f4ee0a3ad01e}");

		// Token: 0x04000F39 RID: 3897
		public static readonly Guid ISDNNumber = new Guid("{a579062a-6c1d-4ad3-9d5e-035f9f2c1882}");

		// Token: 0x04000F3A RID: 3898
		public static readonly Guid OtherNumber = new Guid("{96e02495-f428-48bc-9f13-06d98ba58c34}");

		// Token: 0x04000F3B RID: 3899
		public static readonly Guid OtherFaxNumber = new Guid("{aad15eb6-d7fd-47b8-abd4-adc0fe33a6ba}");

		// Token: 0x04000F3C RID: 3900
		public static readonly Guid PagerNumber = new Guid("{f79bf074-daf7-4c06-a314-15b287fdf4c9}");

		// Token: 0x04000F3D RID: 3901
		public static readonly Guid PrimaryNumber = new Guid("{d69bcc0e-57c3-4f3b-bbc5-b090edf21f0f}");

		// Token: 0x04000F3E RID: 3902
		public static readonly Guid RadioNumber = new Guid("{d1aede4f-1352-48d9-81e2-b10097c359c1}");

		// Token: 0x04000F3F RID: 3903
		public static readonly Guid TelexNumber = new Guid("{e7be7f3c-c436-481d-8865-669e5146f53c}");

		// Token: 0x04000F40 RID: 3904
		public static readonly Guid TTYTDDNumber = new Guid("{f54697f1-0357-4c5a-a711-0cb654bc73e4}");

		// Token: 0x04000F41 RID: 3905
		public static readonly Guid IMAddress = new Guid("{4cbd96f7-09c6-4b5e-ad42-1cbe123de63a}");

		// Token: 0x04000F42 RID: 3906
		public static readonly Guid HomeAddressStreet = new Guid("{8c66e340-0985-4d68-af03-3050ece4862b}");

		// Token: 0x04000F43 RID: 3907
		public static readonly Guid HomeAddressCity = new Guid("{5aeabc56-57c6-4861-bc12-bd72c30fc6bd}");

		// Token: 0x04000F44 RID: 3908
		public static readonly Guid HomeAddressStateOrProvince = new Guid("{f5b36006-69b0-418c-bd4a-f25ca7e096bb}");

		// Token: 0x04000F45 RID: 3909
		public static readonly Guid HomeAddressPostalCode = new Guid("{c0e4b4c6-6245-4846-8561-b8c6c01fefc1}");

		// Token: 0x04000F46 RID: 3910
		public static readonly Guid HomeAddressCountry = new Guid("{897ecfd7-4293-4782-b463-bd68440a5fed}");

		// Token: 0x04000F47 RID: 3911
		public static readonly Guid OtherAddressStreet = new Guid("{dff5dfc2-e2b7-4a19-bde7-76dabc90a3d2}");

		// Token: 0x04000F48 RID: 3912
		public static readonly Guid OtherAddressCity = new Guid("{90fa9a8e-aac0-4828-9cb4-78f98416affa}");

		// Token: 0x04000F49 RID: 3913
		public static readonly Guid OtherAddressStateOrProvince = new Guid("{f45883bc-8733-4b77-ab5d-43613986aa12}");

		// Token: 0x04000F4A RID: 3914
		public static readonly Guid OtherAddressPostalCode = new Guid("{0557c3f8-60c4-4dfb-b5ba-bf3c4e4386b1}");

		// Token: 0x04000F4B RID: 3915
		public static readonly Guid OtherAddressCountry = new Guid("{3c0e9e00-8fcc-479f-9d8d-3447cda34c5b}");

		// Token: 0x04000F4C RID: 3916
		public static readonly Guid Email2 = new Guid("{e232d6c8-9f49-4be2-bb28-b90570bcf167}");

		// Token: 0x04000F4D RID: 3917
		public static readonly Guid Email3 = new Guid("{8bd27dbd-29a0-4ccd-bcb4-03fe70c538b1}");

		// Token: 0x04000F4E RID: 3918
		public static readonly Guid ol_Department = new Guid("{c814b2cf-84c6-4f56-b4a4-c766938a97c5}");

		// Token: 0x04000F4F RID: 3919
		public static readonly Guid Office = new Guid("{26169ab2-4bd2-4870-b077-10f49c8a5822}");

		// Token: 0x04000F50 RID: 3920
		public static readonly Guid Profession = new Guid("{f0753a13-44b1-4269-82af-5c34c57b0c67}");

		// Token: 0x04000F51 RID: 3921
		public static readonly Guid ManagersName = new Guid("{ba934502-d68d-4960-a54b-51e15fef5fd3}");

		// Token: 0x04000F52 RID: 3922
		public static readonly Guid AssistantsName = new Guid("{2aea194d-e399-4f05-95af-94f87b1f2687}");

		// Token: 0x04000F53 RID: 3923
		public static readonly Guid Nickname = new Guid("{6b0a2cd7-a7f9-41ca-b932-f3bebb603793}");

		// Token: 0x04000F54 RID: 3924
		public static readonly Guid SpouseName = new Guid("{f590b1de-8e28-4c17-91bc-bf4096024b7e}");

		// Token: 0x04000F55 RID: 3925
		public static readonly Guid Birthday = new Guid("{c4c7d925-bc1b-4f37-826d-ac49b4fb1bc1}");

		// Token: 0x04000F56 RID: 3926
		public static readonly Guid Anniversary = new Guid("{9d76802c-13c4-484a-9872-d7f9641c4672}");

		// Token: 0x04000F57 RID: 3927
		public static readonly Guid Gender = new Guid("{23550288-91b5-4e7f-81f9-1a92661c4838}");

		// Token: 0x04000F58 RID: 3928
		public static readonly Guid Initials = new Guid("{7a282f86-69d9-40ff-ae1c-c746cf21256b}");

		// Token: 0x04000F59 RID: 3929
		public static readonly Guid Hobbies = new Guid("{203fa378-6eb8-4ed9-a4f9-221a4c1fbf46}");

		// Token: 0x04000F5A RID: 3930
		public static readonly Guid ChildrensNames = new Guid("{6440b402-8ec5-4d7a-83f4-afccb556b5cc}");

		// Token: 0x04000F5B RID: 3931
		public static readonly Guid UserField1 = new Guid("{566656f5-17b3-4291-98a5-5074aadf77b3}");

		// Token: 0x04000F5C RID: 3932
		public static readonly Guid UserField2 = new Guid("{182d1b9e-1718-4e11-b279-38f7ed0a20d6}");

		// Token: 0x04000F5D RID: 3933
		public static readonly Guid UserField3 = new Guid("{a03eb53e-f123-4af9-9355-f92bd75c00b3}");

		// Token: 0x04000F5E RID: 3934
		public static readonly Guid UserField4 = new Guid("{adefa4ca-14c3-4694-b531-f51b706efe9d}");

		// Token: 0x04000F5F RID: 3935
		public static readonly Guid GovernmentIDNumber = new Guid("{da31d3c9-f9da-4c35-88d4-60aafa4c3f19}");

		// Token: 0x04000F60 RID: 3936
		public static readonly Guid ComputerNetworkName = new Guid("{86a78395-c8ad-429e-abff-be09417b523e}");

		// Token: 0x04000F61 RID: 3937
		public static readonly Guid ReferredBy = new Guid("{9b4cc5a9-1119-43e4-b2a8-412c4031f92b}");

		// Token: 0x04000F62 RID: 3938
		public static readonly Guid OrganizationalIDNumber = new Guid("{0850ae15-19dd-431f-9c2f-3aff3ae292ce}");

		// Token: 0x04000F63 RID: 3939
		public static readonly Guid CustomerID = new Guid("{81368791-7cbc-4230-981a-a7669ade9801}");

		// Token: 0x04000F64 RID: 3940
		public static readonly Guid PersonalWebsite = new Guid("{5aa071d9-3254-40fb-82df-5cedeff0c41e}");

		// Token: 0x04000F65 RID: 3941
		public static readonly Guid FTPSite = new Guid("{d733736e-4204-4812-9565-191567b27e33}");

		// Token: 0x04000F66 RID: 3942
		public static readonly Guid ParentVersionString = new Guid("{bc1a8efb-0f4c-49f8-a38f-7fe22af3d3e0}");

		// Token: 0x04000F67 RID: 3943
		public static readonly Guid ParentLeafName = new Guid("{774eab3a-855f-4a34-99da-69dc21043bec}");

		// Token: 0x04000F68 RID: 3944
		public static readonly Guid _DCDateCreated = new Guid("{9f8b4ee0-84b7-42c6-a094-5cbde2115eb9}");

		// Token: 0x04000F69 RID: 3945
		public static readonly Guid _Identifier = new Guid("{3c76805f-ad45-483a-9c85-7ac24506ce1a}");

		// Token: 0x04000F6A RID: 3946
		public static readonly Guid _Version = new Guid("{78be84b9-d70c-447b-8275-8dcd768b6f92}");

		// Token: 0x04000F6B RID: 3947
		public static readonly Guid _Revision = new Guid("{16b4ab96-0ce5-4c82-a836-f3117e8996ff}");

		// Token: 0x04000F6C RID: 3948
		public static readonly Guid _DCDateModified = new Guid("{810dbd02-bbf5-4c67-b1ce-5ad7c5a512b2}");

		// Token: 0x04000F6D RID: 3949
		public static readonly Guid _LastPrinted = new Guid("{b835f7c6-88a0-45d5-80c9-7ab4b2888b2b}");

		// Token: 0x04000F6E RID: 3950
		public static readonly Guid _Contributor = new Guid("{370b7779-0344-4b9f-8f2d-dc1c62eae801}");

		// Token: 0x04000F6F RID: 3951
		public static readonly Guid _Coverage = new Guid("{3b1d59c0-26b1-4de6-abbd-3edb4e2c6eca}");

		// Token: 0x04000F70 RID: 3952
		public static readonly Guid _Format = new Guid("{36111fdd-2c65-41ac-b7ef-48b9b8da4526}");

		// Token: 0x04000F71 RID: 3953
		public static readonly Guid _Publisher = new Guid("{2eedd0ae-4281-4b77-99be-68f8b3ad8a7a}");

		// Token: 0x04000F72 RID: 3954
		public static readonly Guid _Relation = new Guid("{5e75c854-6e9d-405d-b6c1-f8725bae5822}");

		// Token: 0x04000F73 RID: 3955
		public static readonly Guid _RightsManagement = new Guid("{ada3f0cb-6f95-4588-bb08-d97cc0623522}");

		// Token: 0x04000F74 RID: 3956
		public static readonly Guid _Source = new Guid("{b0a3c1db-faf1-48f0-9be1-47d2fc8cb5d6}");

		// Token: 0x04000F75 RID: 3957
		public static readonly Guid _ResourceType = new Guid("{edecec70-f6e2-4c3c-a4c7-f61a515dfaa9}");

		// Token: 0x04000F76 RID: 3958
		public static readonly Guid _EditMenuTableStart2 = new Guid("{1344423c-c7f9-4134-88e4-ad842e2d723c}");

		// Token: 0x04000F77 RID: 3959
		public static readonly Guid MyEditor = new Guid("{078b9dba-eb8c-4ec5-bfdd-8d220a3fcc5d}");

		// Token: 0x04000F78 RID: 3960
		public static readonly Guid ThumbnailExists = new Guid("{1f43cd21-53c5-44c5-8675-b8bb86083244}");

		// Token: 0x04000F79 RID: 3961
		public static readonly Guid AlternateThumbnailUrl = new Guid("{f39d44af-d3f3-4ae6-b43f-ac7330b5e9bd}");

		// Token: 0x04000F7A RID: 3962
		public static readonly Guid PreviewExists = new Guid("{3ca8efcd-96e8-414f-ba90-4c8c4a8bfef8}");

		// Token: 0x04000F7B RID: 3963
		public static readonly Guid IconOverlay = new Guid("{b77cdbcf-5dce-4937-85a7-9fc202705c91}");

		// Token: 0x04000F7C RID: 3964
		public static readonly Guid UIVersion = new Guid("{8e334549-c2bd-4110-9f61-672971be6504}");

		// Token: 0x04000F7D RID: 3965
		public static readonly Guid SortBehavior = new Guid("{423874f8-c300-4bfb-b7a1-42e2159e3b19}");

		// Token: 0x04000F7E RID: 3966
		public static readonly Guid FolderChildCount = new Guid("{960ff01f-2b6d-4f1b-9c3f-e19ad8927341}");

		// Token: 0x04000F7F RID: 3967
		public static readonly Guid ItemChildCount = new Guid("{b824e17e-a1b3-426e-aecf-f0184d900485}");

		// Token: 0x04000F80 RID: 3968
		public static readonly Guid EmailHeaders = new Guid("{e6985df4-cf66-4313-bcda-d89744d3b02f}");

		// Token: 0x04000F81 RID: 3969
		public static readonly Guid Predecessors = new Guid("{c3a92d97-2b77-4a25-9698-3ab54874bc6f}");

		// Token: 0x04000F82 RID: 3970
		public static readonly Guid MobilePhone = new Guid("{bf03d3ca-aa6e-4845-809a-b4378b37ce08}");

		// Token: 0x04000F83 RID: 3971
		public static readonly Guid wic_System_Copyright = new Guid("{f08ab41d-9a03-49ae-9413-6cd284a15625}");

		// Token: 0x04000F84 RID: 3972
		public static readonly Guid PreviewOnForm = new Guid("{8c0d0aac-9b76-4951-927a-2490abe13c0b}");

		// Token: 0x04000F85 RID: 3973
		public static readonly Guid ThumbnailOnForm = new Guid("{9941082a-4160-46a1-a5b2-03394bfdf7ee}");

		// Token: 0x04000F86 RID: 3974
		public static readonly Guid NoCodeVisibility = new Guid("{a05a8639-088a-4aea-b8a9-afc888971c81}");

		// Token: 0x04000F87 RID: 3975
		public static readonly Guid AssociatedListId = new Guid("{b75067a2-e23b-499f-aa07-4ceb6c79e0b3}");

		// Token: 0x04000F88 RID: 3976
		public static readonly Guid RestrictContentTypeId = new Guid("{8b02a33c-accd-4b73-bcae-6932c7aab812}");

		// Token: 0x04000F89 RID: 3977
		public static readonly Guid WorkflowDisplayName = new Guid("{5263cd09-a770-4549-b012-d9f3df3d8df6}");

		// Token: 0x04000F8A RID: 3978
		public static readonly Guid ParticipantsPicker = new Guid("{8137f7ad-9170-4c1d-a17b-4ca7f557bc88}");

		// Token: 0x04000F8B RID: 3979
		public static readonly Guid Participants = new Guid("{453c2d71-c41e-46bc-97c1-a5a9535053a3}");

		// Token: 0x04000F8C RID: 3980
		public static readonly Guid Facilities = new Guid("{a4e7b3e1-1b0a-4ffa-8426-c94d4cb8cc57}");

		// Token: 0x04000F8D RID: 3981
		public static readonly Guid FreeBusy = new Guid("{393003f9-6ccb-4ea9-9623-704aa4748dec}");

		// Token: 0x04000F8E RID: 3982
		public static readonly Guid Overbook = new Guid("{d8cd5bcf-3768-4d6c-a8aa-fefa3c793d8d}");

		// Token: 0x04000F8F RID: 3983
		public static readonly Guid GbwLocation = new Guid("{afaa4198-9797-4e45-9825-8f7e7b0f5dd5}");

		// Token: 0x04000F90 RID: 3984
		public static readonly Guid GbwCategory = new Guid("{7fc04acf-6b4f-418c-8dc5-ecfb0085bb51}");

		// Token: 0x04000F91 RID: 3985
		public static readonly Guid WhatsNew = new Guid("{cf68a174-123b-413e-9ec1-b43e3a3175d7}");

		// Token: 0x04000F92 RID: 3986
		public static readonly Guid DueDate = new Guid("{c1e86ea6-7603-493c-ab5d-db4bbfe8f96a}");

		// Token: 0x04000F93 RID: 3987
		public static readonly Guid Confidential = new Guid("{9b0e6471-c5c5-42ef-9ade-63170bf28819}");

		// Token: 0x04000F94 RID: 3988
		public static readonly Guid AllowEditing = new Guid("{7266b59c-030b-4ca3-bc09-bb8e76ad969b}");

		// Token: 0x04000F95 RID: 3989
		public static readonly Guid V4SendTo = new Guid("{e0f298a5-7e3e-4895-9ff8-90d88ec4526d}");

		// Token: 0x04000F96 RID: 3990
		public static readonly Guid Confirmations = new Guid("{ef7465d3-5d54-487b-b081-ade80acae88e}");

		// Token: 0x04000F97 RID: 3991
		public static readonly Guid V4CallTo = new Guid("{7111aa1b-e7ae-4b69-acaf-db669b76e03a}");

		// Token: 0x04000F98 RID: 3992
		public static readonly Guid ConfirmedTo = new Guid("{1b89212c-1c67-487a-8c14-4d30bf4ef223}");

		// Token: 0x04000F99 RID: 3993
		public static readonly Guid CallBack = new Guid("{274b7e21-284a-4c49-bec6-f1f2cb6fc344}");

		// Token: 0x04000F9A RID: 3994
		public static readonly Guid Detail = new Guid("{6529a881-d745-4117-a552-3dcc7110e9b8}");

		// Token: 0x04000F9B RID: 3995
		public static readonly Guid CallTime = new Guid("{63fc6806-db53-4d0d-b18b-eaf90e96ddf5}");

		// Token: 0x04000F9C RID: 3996
		public static readonly Guid Resolved = new Guid("{a6fd2bb9-c701-4168-99cc-242e42f7671a}");

		// Token: 0x04000F9D RID: 3997
		public static readonly Guid ResolvedBy = new Guid("{b4fa187b-eb65-478e-8bc6-93b0da320f03}");

		// Token: 0x04000F9E RID: 3998
		public static readonly Guid ResolvedDate = new Guid("{c4995c71-4c5c-4e9f-afc1-a9033f2bfde5}");

		// Token: 0x04000F9F RID: 3999
		public static readonly Guid Description = new Guid("{3f155110-a6a2-4d70-926c-94648101f0e8}");

		// Token: 0x04000FA0 RID: 4000
		public static readonly Guid HolidayDate = new Guid("{335e22c3-b8a4-4234-9790-7a03eeb7b0d4}");

		// Token: 0x04000FA1 RID: 4001
		public static readonly Guid V4HolidayDate = new Guid("{492b1ac0-c594-4013-a2b6-ea70f5a8a506}");

		// Token: 0x04000FA2 RID: 4002
		public static readonly Guid IsNonWorkingDay = new Guid("{baf7091c-01fb-4831-a975-08254f87f234}");

		// Token: 0x04000FA3 RID: 4003
		public static readonly Guid UserName = new Guid("{211a8cfc-93b7-4173-9254-0bfe2d1643da}");

		// Token: 0x04000FA4 RID: 4004
		public static readonly Guid Date = new Guid("{2139e5cc-6c75-4a65-b84c-00fe93027db3}");

		// Token: 0x04000FA5 RID: 4005
		public static readonly Guid DayOfWeek = new Guid("{61fc45dd-b33d-4679-8646-be9e6584fadd}");

		// Token: 0x04000FA6 RID: 4006
		public static readonly Guid Start = new Guid("{05e6336c-d22e-478e-9414-366762883b3f}");

		// Token: 0x04000FA7 RID: 4007
		public static readonly Guid End = new Guid("{04b29608-b1e8-4ff9-90d5-5328096dd5ac}");

		// Token: 0x04000FA8 RID: 4008
		public static readonly Guid In = new Guid("{ee394fd4-4c11-4d8e-baff-83270c1921aa}");

		// Token: 0x04000FA9 RID: 4009
		public static readonly Guid Out = new Guid("{fde05b9b-52bf-43dc-9b96-bb35fa7aa05d}");

		// Token: 0x04000FAA RID: 4010
		public static readonly Guid Break = new Guid("{9b12fb06-254e-43b3-bfc8-8eea422ebc9f}");

		// Token: 0x04000FAB RID: 4011
		public static readonly Guid ScheduledWork = new Guid("{3bdf7bd3-f229-419e-8e12-3dfecb49ed38}");

		// Token: 0x04000FAC RID: 4012
		public static readonly Guid Overtime = new Guid("{35d79e8b-3701-4659-9c27-c070ed3c2bfa}");

		// Token: 0x04000FAD RID: 4013
		public static readonly Guid NightWork = new Guid("{aaa68c08-6276-4337-9bce-b9cd852c7328}");

		// Token: 0x04000FAE RID: 4014
		public static readonly Guid HolidayWork = new Guid("{b5a7350f-2716-46ca-9c42-66bb39d042ec}");

		// Token: 0x04000FAF RID: 4015
		public static readonly Guid HolidayNightWork = new Guid("{dc9100ec-251d-4e81-a6cb-d967a065ba24}");

		// Token: 0x04000FB0 RID: 4016
		public static readonly Guid Late = new Guid("{df7f27a4-d87b-4a97-947b-13d1d4f7e6de}");

		// Token: 0x04000FB1 RID: 4017
		public static readonly Guid LeaveEarly = new Guid("{a2a86efe-c28e-4dde-ab56-0afa31664bbc}");

		// Token: 0x04000FB2 RID: 4018
		public static readonly Guid Oof = new Guid("{63c1c608-df6f-4cfa-bcab-fdbf9c223e31}");

		// Token: 0x04000FB3 RID: 4019
		public static readonly Guid Vacation = new Guid("{dfd58778-bf8e-4769-8265-09ac03159eed}");

		// Token: 0x04000FB4 RID: 4020
		public static readonly Guid NumberOfVacation = new Guid("{44e16d52-da1b-4e72-8bdb-89a3b77ec8b0}");

		// Token: 0x04000FB5 RID: 4021
		public static readonly Guid ShortComment = new Guid("{691b9a4b-512e-4341-b3f1-68914130d5b2}");

		// Token: 0x04000FB6 RID: 4022
		public static readonly Guid ListType = new Guid("{81dde544-1e25-4765-b5fd-ba613198d850}");

		// Token: 0x04000FB7 RID: 4023
		public static readonly Guid Content = new Guid("{7650d41a-fa26-4c72-a641-af4e93dc7053}");

		// Token: 0x04000FB8 RID: 4024
		public static readonly Guid MobileContent = new Guid("{53a2a512-d395-4852-8714-d4c27e7585f3}");

		// Token: 0x04000FB9 RID: 4025
		public static readonly Guid Whereabout = new Guid("{e2a07293-596a-4c59-9089-5c4f9339077f}");

		// Token: 0x04000FBA RID: 4026
		public static readonly Guid From = new Guid("{4cd541b9-c8ee-468f-bee6-33f3b9baa722}");

		// Token: 0x04000FBB RID: 4027
		public static readonly Guid GoFromHome = new Guid("{6570d35e-7f0a-4123-93c9-f53ffa5810d3}");

		// Token: 0x04000FBC RID: 4028
		public static readonly Guid Until = new Guid("{fe3344ab-b468-471f-8fa5-9b506c7d1557}");

		// Token: 0x04000FBD RID: 4029
		public static readonly Guid GoingHome = new Guid("{2ead592e-f05c-41a2-9817-e06dac25bc19}");

		// Token: 0x04000FBE RID: 4030
		public static readonly Guid ContactInfo = new Guid("{e1a85174-b8d0-4962-9ce6-758f8b612725}");

		// Token: 0x04000FBF RID: 4031
		public static readonly Guid IMEDisplay = new Guid("{90244050-709c-4837-9316-93863fbd3da6}");

		// Token: 0x04000FC0 RID: 4032
		public static readonly Guid IMEComment1 = new Guid("{d2433b20-3f02-4432-817d-369f104a2dcd}");

		// Token: 0x04000FC1 RID: 4033
		public static readonly Guid IMEComment2 = new Guid("{e2c93917-cf32-4b29-be5c-d71f1bac7714}");

		// Token: 0x04000FC2 RID: 4034
		public static readonly Guid IMEComment3 = new Guid("{7c52f61a-e1e0-4341-9e2f-9b36cddfdd7c}");

		// Token: 0x04000FC3 RID: 4035
		public static readonly Guid IMEUrl = new Guid("{84b0fe85-6b16-40c3-8507-e56c5bbc482e}");

		// Token: 0x04000FC4 RID: 4036
		public static readonly Guid IMEPos = new Guid("{f3cdbcfd-f456-45f4-9000-b6f34bb95d84}");

		// Token: 0x04000FC5 RID: 4037
		public static readonly Guid HealthRuleService = new Guid("{2d6e61d0-be31-460c-ab8b-77d8b369f517}");

		// Token: 0x04000FC6 RID: 4038
		public static readonly Guid HealthRuleType = new Guid("{7dd0a092-8704-4ed2-8253-ac309150ac59}");

		// Token: 0x04000FC7 RID: 4039
		public static readonly Guid HealthRuleScope = new Guid("{e59f08c9-fa34-4f94-a00a-f6458b1d3c56}");

		// Token: 0x04000FC8 RID: 4040
		public static readonly Guid HealthRuleSchedule = new Guid("{26761ba3-729d-4bfc-9658-77b55e01f8d5}");

		// Token: 0x04000FC9 RID: 4041
		public static readonly Guid HealthReportServers = new Guid("{84a318aa-9035-4529-98b9-e08bb20a5da0}");

		// Token: 0x04000FCA RID: 4042
		public static readonly Guid HealthReportServices = new Guid("{e2b0b450-6795-4b86-86b7-3c21ab1797fb}");

		// Token: 0x04000FCB RID: 4043
		public static readonly Guid HealthReportCategory = new Guid("{a63505f2-f42c-4d94-b03b-78ba2c73d40e}");

		// Token: 0x04000FCC RID: 4044
		public static readonly Guid HealthReportExplanation = new Guid("{b4c8faec-5d60-49ee-a5fb-6165f5c3e6a9}");

		// Token: 0x04000FCD RID: 4045
		public static readonly Guid HealthReportRemedy = new Guid("{8aa22caa-8000-44c9-b343-a7705bbed863}");

		// Token: 0x04000FCE RID: 4046
		public static readonly Guid HealthRuleReportLink = new Guid("{cf4ff575-f1f5-4c5b-b595-54bbcccd0c62}");

		// Token: 0x04000FCF RID: 4047
		public static readonly Guid HealthReportSeverityIcon = new Guid("{89efcbd9-9796-41f0-b569-65325f1882dc}");

		// Token: 0x04000FD0 RID: 4048
		public static readonly Guid HealthReportSeverity = new Guid("{505423c5-f085-48b9-9432-12073d643ba5}");

		// Token: 0x04000FD1 RID: 4049
		public static readonly Guid HealthRuleAutoRepairEnabled = new Guid("{1e41a55e-ef71-4740-b65a-d11e24c1d00d}");

		// Token: 0x04000FD2 RID: 4050
		public static readonly Guid HealthRuleCheckEnabled = new Guid("{7b2b1712-a73d-4ad7-a9d0-662f0291713d}");

		// Token: 0x04000FD3 RID: 4051
		public static readonly Guid HealthRuleVersion = new Guid("{6b6b1455-09ee-43b7-beea-4dc97456de2f}");

		// Token: 0x04000FD4 RID: 4052
		public static readonly Guid XSLStyleCategory = new Guid("{dfffbbfb-0cc3-4ce7-8cb3-a2958fb726a1}");

		// Token: 0x04000FD5 RID: 4053
		public static readonly Guid XSLStyleWPType = new Guid("{4499086f-9ac1-41df-86c3-d8c1f8fc769a}");

		// Token: 0x04000FD6 RID: 4054
		public static readonly Guid XSLStyleIconUrl = new Guid("{3dfb3e11-9ccd-4404-b44a-a71f6399ea56}");

		// Token: 0x04000FD7 RID: 4055
		public static readonly Guid XSLStyleBaseView = new Guid("{4630e6ac-e543-4667-935a-2cc665e9b755}");

		// Token: 0x04000FD8 RID: 4056
		public static readonly Guid XSLStyleRequiredFields = new Guid("{acb9088a-a171-4b99-aa7a-10388586bc74}");

		// Token: 0x04000FD9 RID: 4057
		public static readonly Guid ParentID = new Guid("{fd447db5-3908-4b47-8f8c-a5895ed0aa6a}");

		// Token: 0x04000FDA RID: 4058
		public static readonly Guid AppAuthor = new Guid("{6bfaba20-36bf-44b5-a1b2-eb6346d49716}");

		// Token: 0x04000FDB RID: 4059
		public static readonly Guid AppEditor = new Guid("{e08400f3-c779-4ed2-a18c-ab7f34caa318}");

		// Token: 0x04000FDC RID: 4060
		public static readonly Guid NoCrawl = new Guid("{b0e12a3b-cf63-47d1-8418-4ef850d87a3c}");

		// Token: 0x04000FDD RID: 4061
		public static readonly Guid SMTotalSize = new Guid("{4df6bfaf-f887-424e-8ea3-fd050113e7a9}");

		// Token: 0x04000FDE RID: 4062
		public static readonly Guid SMLastModifiedDate = new Guid("{d340fca5-f503-4baa-bae9-90f1447ebff6}");

		// Token: 0x04000FDF RID: 4063
		public static readonly Guid SMTotalFileStreamSize = new Guid("{1faa4902-9115-44b9-bba7-791441ca1d6f}");

		// Token: 0x04000FE0 RID: 4064
		public static readonly Guid SMTotalFileCount = new Guid("{a261b12a-8ca2-47fa-a117-05861d637c7e}");

		// Token: 0x04000FE1 RID: 4065
		public static readonly Guid PrincipalCount = new Guid("{dcc67ebd-247f-4bee-8626-85ff6f69fbb6}");

		// Token: 0x04000FE2 RID: 4066
		public static readonly Guid Checkmark = new Guid("{ebf1c037-47eb-4355-998d-47ce9f2cc047}");

		// Token: 0x04000FE3 RID: 4067
		public static readonly Guid RelatedLinks = new Guid("{1ad7c220-c893-4c15-b95c-b69b992bdee2}");

		// Token: 0x04000FE4 RID: 4068
		public static readonly Guid MUILanguages = new Guid("{fb005daa-caf9-4ecd-84d5-6bdd2eb3dce7}");

		// Token: 0x04000FE5 RID: 4069
		public static readonly Guid ContentLanguages = new Guid("{58073ebd-b204-4899-bc77-54402c61e9e9}");

		// Token: 0x04000FE6 RID: 4070
		public static readonly Guid UserInfoHidden = new Guid("{e8a80787-5f99-459a-af8d-b830157ed45f}");

		// Token: 0x04000FE7 RID: 4071
		public static readonly Guid IsFeatured = new Guid("{5a034ff8-d7a4-4d69-ab26-5f5a043b572d}");

		// Token: 0x04000FE8 RID: 4072
		public static readonly Guid DisplayTemplateJSTemplateHidden = new Guid("{3d0684f7-ca97-413d-9d03-d00f480059ae}");

		// Token: 0x04000FE9 RID: 4073
		public static readonly Guid DisplayTemplateJSTargetControlType = new Guid("{0e49b273-3102-4b7d-b609-2e05dd1a17d9}");

		// Token: 0x04000FEA RID: 4074
		public static readonly Guid DisplayTemplateJSIconUrl = new Guid("{57468ccb-0c02-422c-ba0a-61a44ba41784}");

		// Token: 0x04000FEB RID: 4075
		public static readonly Guid DisplayTemplateJSTemplateType = new Guid("{d63173ac-b914-4f90-9cf8-4ff4352e41a3}");

		// Token: 0x04000FEC RID: 4076
		public static readonly Guid DisplayTemplateJSTargetScope = new Guid("{df8bd7e5-b3db-4a94-afb4-7296397d829d}");

		// Token: 0x04000FED RID: 4077
		public static readonly Guid DisplayTemplateJSTargetListTemplate = new Guid("{9f927425-78e9-49c3-b03b-65e1211394e1}");

		// Token: 0x04000FEE RID: 4078
		public static readonly Guid DisplayTemplateJSTargetContentType = new Guid("{ed095cf7-534e-460b-965f-f14269e70f5a}");

		// Token: 0x04000FEF RID: 4079
		public static readonly Guid DisplayTemplateJSConfigurationUrl = new Guid("{0f2f686a-3921-432e-85fd-9c535bf671b2}");

		// Token: 0x04000FF0 RID: 4080
		public static readonly Guid DefaultCssFile = new Guid("{cc10b158-50b4-4f02-8f3a-b9b6c3102628}");

		// Token: 0x04000FF1 RID: 4081
		public static readonly Guid RelatedItems = new Guid("{d2a04afc-9a05-48c8-a7fa-fa98f9496141}");

		// Token: 0x04000FF2 RID: 4082
		public static readonly Guid PreviouslyAssignedTo = new Guid("{1982e408-0f94-4149-8349-16f301d89134}");

		// Token: 0x04000FF3 RID: 4083
		public static readonly Guid _ShortcutUrl = new Guid("{47b1b86f-9f8a-4dbe-a75e-ca5d9b0f566c}");

		// Token: 0x04000FF4 RID: 4084
		public static readonly Guid _ShortcutSiteId = new Guid("{2662ad77-2410-4938-b01c-e5e43321bad4}");

		// Token: 0x04000FF5 RID: 4085
		public static readonly Guid _ShortcutWebId = new Guid("{e2a3861f-c216-47d7-820f-7cb638862ab2}");

		// Token: 0x04000FF6 RID: 4086
		public static readonly Guid _ShortcutUniqueId = new Guid("{e8fea999-553d-4f45-be52-d941627e9fe5}");

		// Token: 0x04000FF7 RID: 4087
		public static readonly Guid _ComplianceFlags = new Guid("{ccc1037f-f65e-434a-868e-8c98af31fe29}");

		// Token: 0x04000FF8 RID: 4088
		public static readonly Guid TagEventDate = new Guid("{f4ebd738-21db-4797-9229-2e817dd2367d}");

		// Token: 0x04000FF9 RID: 4089
		public static readonly Guid ComplianceAssetId = new Guid("{3a6b296c-3f50-445c-a13f-9c679ea9dda3}");

		// Token: 0x04000FFA RID: 4090
		public static readonly Guid _ComplianceTag = new Guid("{d4b6480a-4bed-4094-9a52-30181ea38f1d}");

		// Token: 0x04000FFB RID: 4091
		public static readonly Guid _ComplianceTagWrittenTime = new Guid("{92be610e-ddbb-49f4-b3b1-5c2bc768df8f}");

		// Token: 0x04000FFC RID: 4092
		public static readonly Guid _ComplianceTagUserId = new Guid("{418d7676-2d6f-42cf-a16a-e43d2971252a}");

		// Token: 0x04000FFD RID: 4093
		public static readonly Guid _IsRecord = new Guid("{8382d247-72a9-44b1-9794-7b177edc89f3}");

		// Token: 0x04000FFE RID: 4094
		public static readonly Guid _ThemePreviewJson = new Guid("{4e148f74-0c77-4d35-b8f9-f1067081fb37}");

		// Token: 0x04000FFF RID: 4095
		public static readonly Guid _CommentFlags = new Guid("{c274cbfd-084a-4017-925f-cce50c9e3eec}");

		// Token: 0x04001000 RID: 4096
		public static readonly Guid _CommentCount = new Guid("{d307dff3-340f-44a2-9f4b-fbfe1ba07459}");

		// Token: 0x04001001 RID: 4097
		public static readonly Guid _LikeCount = new Guid("{db8d9d6d-dc9a-4fbd-85f3-4a753bfdc58c}");

		// Token: 0x04001002 RID: 4098
		private static Dictionary<Guid, bool> s_dict = null;
	}
}
