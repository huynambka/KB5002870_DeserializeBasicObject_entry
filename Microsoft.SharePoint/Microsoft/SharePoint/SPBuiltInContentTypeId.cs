using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020001B0 RID: 432
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPBuiltInContentTypeId
	{
		// Token: 0x060017AF RID: 6063 RVA: 0x0019D305 File Offset: 0x0019B505
		private SPBuiltInContentTypeId()
		{
		}

		// Token: 0x060017B0 RID: 6064 RVA: 0x0019D310 File Offset: 0x0019B510
		public static bool Contains(SPContentTypeId contentTypeId)
		{
			if (SPBuiltInContentTypeId.s_dict == null)
			{
				SPBuiltInContentTypeId.s_dict = new Dictionary<SPContentTypeId, bool>(54);
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.Whereabouts] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.UDCDocument] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.Item] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.Issue] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.WikiDocument] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.GbwCirculationCTName] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.HealthRuleDefinition] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.Announcement] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.SummaryTask] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.DublinCoreName] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.XSLStyle] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.ResourceGroup] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.AdminTask] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.Schedule] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.Discussion] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.ScheduleAndResourceReservation] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.DocumentWorkflowItem] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.MasterPagePreview] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.Document] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.BlogComment] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.Resource] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.HealthReport] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.DomainGroup] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.XMLDocument] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.Event] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.DocumentSet] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.WorkflowHistory] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.GbwOfficialNoticeCTName] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.ODCDocument] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.Message] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.ResourceReservation] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.WhatsNew] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.DisplayTemplateJS] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.Person] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.IMEDictionaryItem] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.MasterPage] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.CallTracking] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.SharePointGroup] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.Folder] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.Timecard] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.BlogPost] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.System] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.Picture] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.RootOfList] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.WebPartPage] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.Link] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.Task] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.UntypedDocument] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.Holiday] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.Contact] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.FarEastContact] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.BasicPage] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.WorkflowTask] = true;
				SPBuiltInContentTypeId.s_dict[SPBuiltInContentTypeId.LinkToDocument] = true;
			}
			bool flag = false;
			SPBuiltInContentTypeId.s_dict.TryGetValue(contentTypeId, out flag);
			return flag;
		}

		// Token: 0x04001003 RID: 4099
		public static readonly SPContentTypeId System = new SPContentTypeId("0x");

		// Token: 0x04001004 RID: 4100
		public static readonly SPContentTypeId Item = new SPContentTypeId("0x01");

		// Token: 0x04001005 RID: 4101
		public static readonly SPContentTypeId Document = new SPContentTypeId("0x0101");

		// Token: 0x04001006 RID: 4102
		public static readonly SPContentTypeId XMLDocument = new SPContentTypeId("0x010101");

		// Token: 0x04001007 RID: 4103
		public static readonly SPContentTypeId ODCDocument = new SPContentTypeId("0x010100629D00608F814dd6AC8A86903AEE72AA");

		// Token: 0x04001008 RID: 4104
		public static readonly SPContentTypeId UDCDocument = new SPContentTypeId("0x010100B4CBD48E029A4ad8B62CB0E41868F2B0");

		// Token: 0x04001009 RID: 4105
		public static readonly SPContentTypeId Picture = new SPContentTypeId("0x010102");

		// Token: 0x0400100A RID: 4106
		public static readonly SPContentTypeId UntypedDocument = new SPContentTypeId("0x010104");

		// Token: 0x0400100B RID: 4107
		public static readonly SPContentTypeId MasterPage = new SPContentTypeId("0x010105");

		// Token: 0x0400100C RID: 4108
		public static readonly SPContentTypeId WikiDocument = new SPContentTypeId("0x010108");

		// Token: 0x0400100D RID: 4109
		public static readonly SPContentTypeId DocumentWorkflowItem = new SPContentTypeId("0x010107");

		// Token: 0x0400100E RID: 4110
		public static readonly SPContentTypeId Event = new SPContentTypeId("0x0102");

		// Token: 0x0400100F RID: 4111
		public static readonly SPContentTypeId Issue = new SPContentTypeId("0x0103");

		// Token: 0x04001010 RID: 4112
		public static readonly SPContentTypeId Announcement = new SPContentTypeId("0x0104");

		// Token: 0x04001011 RID: 4113
		public static readonly SPContentTypeId Link = new SPContentTypeId("0x0105");

		// Token: 0x04001012 RID: 4114
		public static readonly SPContentTypeId Contact = new SPContentTypeId("0x0106");

		// Token: 0x04001013 RID: 4115
		public static readonly SPContentTypeId Message = new SPContentTypeId("0x0107");

		// Token: 0x04001014 RID: 4116
		public static readonly SPContentTypeId Discussion = new SPContentTypeId("0x012002");

		// Token: 0x04001015 RID: 4117
		public static readonly SPContentTypeId Task = new SPContentTypeId("0x0108");

		// Token: 0x04001016 RID: 4118
		public static readonly SPContentTypeId WorkflowTask = new SPContentTypeId("0x010801");

		// Token: 0x04001017 RID: 4119
		public static readonly SPContentTypeId AdminTask = new SPContentTypeId("0x010802");

		// Token: 0x04001018 RID: 4120
		public static readonly SPContentTypeId WorkflowHistory = new SPContentTypeId("0x0109");

		// Token: 0x04001019 RID: 4121
		public static readonly SPContentTypeId BlogPost = new SPContentTypeId("0x0110");

		// Token: 0x0400101A RID: 4122
		public static readonly SPContentTypeId BlogComment = new SPContentTypeId("0x0111");

		// Token: 0x0400101B RID: 4123
		public static readonly SPContentTypeId Folder = new SPContentTypeId("0x0120");

		// Token: 0x0400101C RID: 4124
		public static readonly SPContentTypeId RootOfList = new SPContentTypeId("0x012001");

		// Token: 0x0400101D RID: 4125
		public static readonly SPContentTypeId Person = new SPContentTypeId("0x010A");

		// Token: 0x0400101E RID: 4126
		public static readonly SPContentTypeId SharePointGroup = new SPContentTypeId("0x010B");

		// Token: 0x0400101F RID: 4127
		public static readonly SPContentTypeId DomainGroup = new SPContentTypeId("0x010C");

		// Token: 0x04001020 RID: 4128
		public static readonly SPContentTypeId BasicPage = new SPContentTypeId("0x010109");

		// Token: 0x04001021 RID: 4129
		public static readonly SPContentTypeId WebPartPage = new SPContentTypeId("0x01010901");

		// Token: 0x04001022 RID: 4130
		public static readonly SPContentTypeId LinkToDocument = new SPContentTypeId("0x01010A");

		// Token: 0x04001023 RID: 4131
		public static readonly SPContentTypeId FarEastContact = new SPContentTypeId("0x0116");

		// Token: 0x04001024 RID: 4132
		public static readonly SPContentTypeId DublinCoreName = new SPContentTypeId("0x01010B");

		// Token: 0x04001025 RID: 4133
		public static readonly SPContentTypeId HealthRuleDefinition = new SPContentTypeId("0x01003A8AA7A4F53046158C5ABD98036A01D5");

		// Token: 0x04001026 RID: 4134
		public static readonly SPContentTypeId HealthReport = new SPContentTypeId("0x0100F95DB3A97E8046b58C6A54FB31F2BD46");

		// Token: 0x04001027 RID: 4135
		public static readonly SPContentTypeId SummaryTask = new SPContentTypeId("0x012004");

		// Token: 0x04001028 RID: 4136
		public static readonly SPContentTypeId DocumentSet = new SPContentTypeId("0x0120d5");

		// Token: 0x04001029 RID: 4137
		public static readonly SPContentTypeId Schedule = new SPContentTypeId("0x0102007dbdc1392eaf4ebbbf99e41d8922b264");

		// Token: 0x0400102A RID: 4138
		public static readonly SPContentTypeId ResourceReservation = new SPContentTypeId("0x0102004f51efdea49c49668ef9c6744c8cf87d");

		// Token: 0x0400102B RID: 4139
		public static readonly SPContentTypeId ScheduleAndResourceReservation = new SPContentTypeId("0x01020072bb2a38f0db49c3a96cf4fa85529956");

		// Token: 0x0400102C RID: 4140
		public static readonly SPContentTypeId GbwCirculationCTName = new SPContentTypeId("0x01000f389e14c9ce4ce486270b9d4713a5d6");

		// Token: 0x0400102D RID: 4141
		public static readonly SPContentTypeId GbwOfficialNoticeCTName = new SPContentTypeId("0x01007ce30dd1206047728bafd1c39a850120");

		// Token: 0x0400102E RID: 4142
		public static readonly SPContentTypeId CallTracking = new SPContentTypeId("0x0100807fbac5eb8a4653b8d24775195b5463");

		// Token: 0x0400102F RID: 4143
		public static readonly SPContentTypeId Resource = new SPContentTypeId("0x01004c9f4486fbf54864a7b0a33d02ad19b1");

		// Token: 0x04001030 RID: 4144
		public static readonly SPContentTypeId ResourceGroup = new SPContentTypeId("0x0100ca13f2f8d61541b180952dfb25e3e8e4");

		// Token: 0x04001031 RID: 4145
		public static readonly SPContentTypeId Holiday = new SPContentTypeId("0x01009be2ab5291bf4c1a986910bd278e4f18");

		// Token: 0x04001032 RID: 4146
		public static readonly SPContentTypeId Timecard = new SPContentTypeId("0x0100c30dda8edb2e434ea22d793d9ee42058");

		// Token: 0x04001033 RID: 4147
		public static readonly SPContentTypeId WhatsNew = new SPContentTypeId("0x0100a2ca87ff01b442ad93f37cd7dd0943eb");

		// Token: 0x04001034 RID: 4148
		public static readonly SPContentTypeId Whereabouts = new SPContentTypeId("0x0100fbeee6f0c500489b99cda6bb16c398f7");

		// Token: 0x04001035 RID: 4149
		public static readonly SPContentTypeId IMEDictionaryItem = new SPContentTypeId("0x010018f21907ed4e401cb4f14422abc65304");

		// Token: 0x04001036 RID: 4150
		public static readonly SPContentTypeId XSLStyle = new SPContentTypeId("0x010100734778F2B7DF462491FC91844AE431CF");

		// Token: 0x04001037 RID: 4151
		public static readonly SPContentTypeId MasterPagePreview = new SPContentTypeId("0x010106");

		// Token: 0x04001038 RID: 4152
		public static readonly SPContentTypeId DisplayTemplateJS = new SPContentTypeId("0x0101002039C03B61C64EC4A04F5361F3851068");

		// Token: 0x04001039 RID: 4153
		private static Dictionary<SPContentTypeId, bool> s_dict = null;
	}
}
