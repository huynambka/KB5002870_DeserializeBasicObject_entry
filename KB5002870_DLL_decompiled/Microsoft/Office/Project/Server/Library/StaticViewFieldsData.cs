using System;
using System.Data;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.Library;

public static class StaticViewFieldsData
{
	public class StaticViewFieldData : IViewField
	{
		private readonly Guid _uid;

		private readonly string _nameOleDb;

		private readonly string _sqlName;

		private readonly int _nameConvValue;

		private readonly int _textConvType;

		private readonly Guid _wtableUid;

		private readonly int _inProjectView;

		private readonly int _inPortfolioView;

		private readonly int _inWebClientView;

		private readonly int _inResplanView;

		private readonly int _isCustomField;

		private readonly int _isGanttDefault;

		private readonly int _isEntresField;

		private readonly int _group;

		private readonly string _nameToken;

		public Guid Uid => _uid;

		public string NameOleDb => _nameOleDb;

		public string SQLName => _sqlName;

		public int NameConvValue => _nameConvValue;

		public int TextConvType => _textConvType;

		public Guid WtableUid => _wtableUid;

		public int InProjectView => _inProjectView;

		public int InPortfolioView => _inPortfolioView;

		public int InWebClientView => _inWebClientView;

		public int InResPlanView => _inResplanView;

		public int IsCustomField => _isCustomField;

		public int IsGanttDefault => _isGanttDefault;

		public int IsEntresField => _isEntresField;

		public int Group => _group;

		public string NameToken => _nameToken;

		private static void TryAssignValue(DataRow dr, string fieldKey, object toAssign)
		{
			Type dataType = dr.Table.Columns[fieldKey].DataType;
			try
			{
				dr[fieldKey] = Convert.ChangeType(toAssign, dataType);
			}
			catch (InvalidCastException)
			{
			}
		}

		public StaticViewFieldData(Guid uid, string nameOleDb, string nameSql, int nameConvValue, int textConvType, Guid wtableUid, int inProjectView, int inPortfolioView, int inWebclientView, int inResplanView, int isCustomField, int isGanttDefault, int isEntresField, int group)
		{
			_uid = uid;
			_nameOleDb = nameOleDb;
			_sqlName = nameSql;
			_nameConvValue = nameConvValue;
			_textConvType = textConvType;
			_wtableUid = wtableUid;
			_inProjectView = inProjectView;
			_inPortfolioView = inPortfolioView;
			_inWebClientView = inWebclientView;
			_inResplanView = inResplanView;
			_isCustomField = isCustomField;
			_isGanttDefault = isGanttDefault;
			_isEntresField = isEntresField;
			_group = group;
			_nameToken = ConvStringUtility.TryGetViewFieldToken(_uid);
		}

		public void PopulateViewFieldDataRow(DataRow row, string convString)
		{
			TryAssignValue(row, "WFIELD_UID", _uid);
			TryAssignValue(row, "WTABLE_UID", _wtableUid);
			TryAssignValue(row, "WFIELD_NAME_SQL", _sqlName);
			TryAssignValue(row, "CONV_STRING", convString);
			TryAssignValue(row, "WFIELD_TEXTCONV_TYPE", _textConvType);
			TryAssignValue(row, "WFIELD_IS_CUSTOM_FIELD", _isCustomField);
			TryAssignValue(row, "WFIELD_IN_PROJECT_VIEW", _inProjectView);
			TryAssignValue(row, "WFIELD_IN_PORTFOLIO_VIEW", _inPortfolioView);
			TryAssignValue(row, "WFIELD_IN_WEBCLIENT_VIEW", _inWebClientView);
			TryAssignValue(row, "WFIELD_IN_RESPLAN_VIEW", _inResplanView);
			TryAssignValue(row, "WFIELD_IS_GANTT_DEFAULT", _isGanttDefault);
			TryAssignValue(row, "WFIELD_IS_ENTRES_FIELD", _isEntresField);
			TryAssignValue(row, "WFIELD_GROUP", _group);
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	internal struct FieldUID
	{
		public static readonly Guid AssignmentUniqueID = new Guid("E503C32F-830A-4934-9F06-92343464C87F");

		public static readonly Guid AssignmentUnits = new Guid("33781759-7D17-4C6C-82A7-D5B5CF0E6C57");

		public static readonly Guid AssignmentUpdateNeeded = new Guid("AA526A53-D0E3-4F70-B925-968E65623FEC");

		public static readonly Guid AssignmentVAC = new Guid("CB6EC106-540E-4E9A-83DF-55EB82913758");

		public static readonly Guid AssignmentWork = new Guid("FACA4CF4-8335-4555-98E1-B860601D8A20");

		public static readonly Guid AssignmentWorkContour = new Guid("8572A4FC-5A0F-4677-9CB3-9F7E69CC8DF8");

		public static readonly Guid AssignmentWorkVariance = new Guid("C36FBEFB-7727-4938-8E36-0E56CDAF2DB2");

		public static readonly Guid AssignmentBookingType = new Guid("9F478014-577B-4F24-8897-14510BA806B2");

		public static readonly Guid AssingmentSendUpdateDate = new Guid("6BCF8621-037B-4382-8CC5-AD9E959CE41E");

		public static readonly Guid AssignmentOwnerName = new Guid("6671FD2E-9555-4db7-9118-49A6C63FE05E");

		public static readonly Guid AssignmentStatusManagerName = new Guid("161a9990-19f9-42fd-b7cc-06ba188ae965");

		public static readonly Guid AssignmentPercentComplete = new Guid("C3162764-BEA4-4B38-95EC-32B95F9E3C41");

		public static readonly Guid AssignmentStartDate = new Guid("E7DFA981-BC7F-4794-8916-A44DED42AD5B");

		public static readonly Guid AssignmentTaskName = new Guid("4416BE74-1D09-4D29-A3C6-C3DF35D26FB7");

		public static readonly Guid AssignmentFinish = new Guid("64C7217E-A6D9-4429-B3DE-CA8A66B3216A");

		public static readonly Guid AssignmentResName = new Guid("8FCCC5B8-C14F-4E9E-8569-FB9995E7C072");

		public static readonly Guid AssignmentActStart = new Guid("6D02E635-D40E-4A70-B7D6-368E0C8E1DB5");

		public static readonly Guid AssignmentActFinish = new Guid("883F0CB7-9084-499D-BFC9-0524CDF6B4E4");

		public static readonly Guid AssignmentBaseStart = new Guid("609F2563-D5F8-49CC-BA9B-1AB0B6B8A420");

		public static readonly Guid AssignmentBaseFinish = new Guid("BEC9DFC2-9AFF-480C-827B-E9EAA75508F6");

		public static readonly Guid AssignmentActCost = new Guid("05B54F89-20D9-4A5B-818D-DD39DDC4F5D8");

		public static readonly Guid AssignmentActWork = new Guid("768ECF9D-7C94-4A9F-A114-CE29D613CEF1");

		public static readonly Guid AssignmentCost = new Guid("02F102BF-105A-40F6-B2C1-50C0349F2601");

		public static readonly Guid AssignmentBaseCost = new Guid("8C046732-3330-4119-995A-1CD6F707C77A");

		public static readonly Guid AssignmentRemCost = new Guid("B100670F-D780-4C9E-8073-096A040AE2BD");

		public static readonly Guid AssignmentBaseWork = new Guid("79E5627C-CB71-496C-9260-BBFC8800E522");

		public static readonly Guid AssignmentRemWork = new Guid("46FA5EFB-AC98-4A06-9542-3814A5F3AC01");

		public static readonly Guid AssignmentDelay = new Guid("DA8CFEFA-A25F-4A5E-9477-11E9DB1751ED");

		public static readonly Guid AssignmentACWP = new Guid("88E91437-DDEE-49A8-97DD-F03A54B036BD");

		public static readonly Guid AssignmentBCWS = new Guid("699412EF-3360-4D1D-823C-24B987BA6D01");

		public static readonly Guid AssignmentBCWP = new Guid("CA2B751E-9D20-48D7-9517-B0E322197D9A");

		public static readonly Guid AssignmentBudgetWork = new Guid("69DFF1ED-190B-4165-92F3-832DD4360F72");

		public static readonly Guid AssignmentBudgetCost = new Guid("8A0A8013-D93C-4632-BD32-1D67F3C08CD6");

		public static readonly Guid AssignmentResBookingType = new Guid("50A79920-FB33-4c5d-BBF4-1FBF77291E53");

		public static readonly Guid AssignmentResGenericType = new Guid("14456AEE-6EE8-4b33-B722-621069B3FBD1");

		public static readonly Guid AssignmentResGroup = new Guid("DEDF4352-7918-4c83-9AD3-17DA88D445CF");

		public static readonly Guid AssignmentResMaterialLabel = new Guid("A2DA2812-2E9C-4209-99A0-BAD7A09534C3");

		public static readonly Guid AssignmentResType = new Guid("98EED558-1C27-4a44-A3DD-64C577780D86");

		public static readonly Guid AssignmentProcessStatus = new Guid("659199DD-A452-4095-9173-48332D868B7E");

		public static readonly Guid AssignmentCostVariance = new Guid("d0eb857b-0572-4f10-9ee1-f4ecf719f4fb");

		public static readonly Guid AssignmentCV = new Guid("2948eab3-45ce-4367-bce2-d0f6b85e50b2");

		public static readonly Guid AssignmentFinishVariance = new Guid("47b60efe-85e6-460b-8291-0378c8f8e932");

		public static readonly Guid AssignmentHyperlinkHref = new Guid("38d5cbe6-97b0-4744-9fee-06a64a8aa9ac");

		public static readonly Guid AssignmentOverallocated = new Guid("9feeeb2e-e6be-4b74-a8e2-7283e32c4138");

		public static readonly Guid AssignmentStartVariance = new Guid("cb32d4dd-841a-44fc-a824-1d746fb2076c");

		public static readonly Guid AssignmentSV = new Guid("f76f333a-2457-4c1c-a9e7-d2390dc47014");

		public static readonly Guid AssignmentTaskId = new Guid("2b941172-b9eb-4547-a53b-d7a8786d2f1b");

		public static readonly Guid AssignmentHyperlinkAddress = new Guid("b77c9f0b-8b79-4edf-b002-6203ef90ce7f");

		public static readonly Guid LineStatusManager = new Guid("64e49a33-f45c-4b36-8eac-9647e788c5d7");

		public static readonly Guid AssignmentBaseline1Cost = new Guid("BC996F57-722F-4A3D-A392-1FA1031C2660");

		public static readonly Guid AssignmentBaseline2Cost = new Guid("3E53713B-7A6F-4ED0-8631-937443496C4E");

		public static readonly Guid AssignmentBaseline3Cost = new Guid("EC6D0DA4-C2FE-484D-BF6C-BF88C8275250");

		public static readonly Guid AssignmentBaseline4Cost = new Guid("AEF22B25-72E9-412E-B4DE-640CF50D3070");

		public static readonly Guid AssignmentBaseline5Cost = new Guid("13414C47-4601-444C-95EF-3934384EAB09");

		public static readonly Guid AssignmentBaseline6Cost = new Guid("7A9622E7-1168-449A-AFB4-1E5A2EB42DFC");

		public static readonly Guid AssignmentBaseline7Cost = new Guid("8784C93B-035C-4E89-AF6D-92CD11D144F5");

		public static readonly Guid AssignmentBaseline8Cost = new Guid("3386D775-D426-4482-B10C-09512B11297E");

		public static readonly Guid AssignmentBaseline9Cost = new Guid("6587CDEA-AF54-43B3-A283-82A9FE74024D");

		public static readonly Guid AssignmentBaseline10Cost = new Guid("6D177C64-E1C0-45CE-B63B-F6125D0E1244");

		public static readonly Guid AssignmentBaseline1Work = new Guid("53CCC32C-5C4A-451A-85D9-A70D1B6F390C");

		public static readonly Guid AssignmentBaseline2Work = new Guid("26763893-5B3B-44CF-B766-671DB6E30705");

		public static readonly Guid AssignmentBaseline3Work = new Guid("1F9C7D1B-6435-4E39-B886-24B1338D73F9");

		public static readonly Guid AssignmentBaseline4Work = new Guid("AEE576FD-278E-4F1B-9AC5-8D43BCDB74B6");

		public static readonly Guid AssignmentBaseline5Work = new Guid("E60AA67A-75BC-4C63-AC77-622B763E82C8");

		public static readonly Guid AssignmentBaseline6Work = new Guid("6FCA4B59-9EF2-41FA-AE05-FED109D8A866");

		public static readonly Guid AssignmentBaseline7Work = new Guid("E8B2A856-F179-4CC5-9393-D7348CB23D27");

		public static readonly Guid AssignmentBaseline8Work = new Guid("21256738-C2F9-407C-8D6A-4A5B5DA78811");

		public static readonly Guid AssignmentBaseline9Work = new Guid("76E1A7AC-E4BF-4840-978C-5C77C1B173F9");

		public static readonly Guid AssignmentBaseline10Work = new Guid("B493B1D1-F813-42B3-9AFD-059ECB78014F");

		public static readonly Guid AssignmentBaseline1Start = new Guid("103E88D4-2F06-4A6B-AE11-1162DDB183D0");

		public static readonly Guid AssignmentBaseline2Start = new Guid("A51D608A-20DC-4603-858C-C3739243E8ED");

		public static readonly Guid AssignmentBaseline3Start = new Guid("00925A39-31C3-455F-927A-9D90BE4419C7");

		public static readonly Guid AssignmentBaseline4Start = new Guid("1122E173-E573-4C07-92B7-67526B2EC694");

		public static readonly Guid AssignmentBaseline5Start = new Guid("48ABE1C7-9502-4D8D-A364-FABE9402EFE2");

		public static readonly Guid AssignmentBaseline6Start = new Guid("FE20DD8B-A4C4-429E-BBD7-5B72DC7179CC");

		public static readonly Guid AssignmentBaseline7Start = new Guid("98DFBA16-B97F-4E5C-9485-A76690A9E6AB");

		public static readonly Guid AssignmentBaseline8Start = new Guid("F943C9BE-32F3-4670-A3C8-F68F4E715ACC");

		public static readonly Guid AssignmentBaseline9Start = new Guid("0B3C29D9-4BD2-4FD5-91AC-396AD2A47858");

		public static readonly Guid AssignmentBaseline10Start = new Guid("55300627-7D9F-46DE-A9C9-3DA2E430810F");

		public static readonly Guid AssignmentBaseline1Finish = new Guid("13721085-891F-4DB6-A8C8-D5FF00EAA3F0");

		public static readonly Guid AssignmentBaseline2Finish = new Guid("FCA6C23C-C3DC-4DC6-9E51-9A770FA66500");

		public static readonly Guid AssignmentBaseline3Finish = new Guid("1E7900CC-84B2-4120-A8CE-E8AA3D190DB9");

		public static readonly Guid AssignmentBaseline4Finish = new Guid("492462B8-1975-4515-B1EF-696107F88760");

		public static readonly Guid AssignmentBaseline5Finish = new Guid("B726551B-CE3C-446A-8D59-36F88F36B7D7");

		public static readonly Guid AssignmentBaseline6Finish = new Guid("A4B422EB-92C3-463A-AC16-4ED26217CC9B");

		public static readonly Guid AssignmentBaseline7Finish = new Guid("1CE0194D-31C9-4F4D-97AB-89C8D59896BC");

		public static readonly Guid AssignmentBaseline8Finish = new Guid("FC6B4890-37FD-4593-8DA1-9AB62F31D93C");

		public static readonly Guid AssignmentBaseline9Finish = new Guid("7216DFEF-EFB7-4789-AA6F-4D4E31A15026");

		public static readonly Guid AssignmentBaseline10Finish = new Guid("8CF8AD9E-C03D-4194-879C-EF310523BEEB");

		public static readonly Guid AssignmentActualOvertimeCost = new Guid("4c5a4cf4-afc1-49a9-ac0d-bc8c178ac50b");

		public static readonly Guid AssignmentHyperlink = new Guid("3391dc31-9ffa-4ba0-9d44-916783709350");

		public static readonly Guid AssignmentOvertimeCost = new Guid("169d0edf-fdbb-4cb6-a950-4c6ef217fdc3");

		public static readonly Guid AssignmentRemainingOvertimeCost = new Guid("1b9d9517-28d8-4ad6-8e3a-766ed5164c10");

		public static readonly Guid ProjectTotalDocuments = new Guid("0000862d-e039-45c9-a425-d700703be4fe");

		public static readonly Guid ProjectActiveIssues = new Guid("0000be25-90d6-4099-9c88-7a3e5cc39f5a");

		public static readonly Guid ProjectActiveRisks = new Guid("0000f4e8-7ef8-4310-93c1-78d1db0dcb37");

		public static readonly Guid ProjectMinutesPerDay = new Guid("632D05B6-DAE9-4244-84B5-B4F34162F64A");

		public static readonly Guid ProjectCompany = new Guid("2F270AC5-923F-4A80-B3A0-B227A185D2BE");

		public static readonly Guid ProjectManager = new Guid("D0AF9962-9096-4E65-BD48-D37B7C87E4DF");

		public static readonly Guid ProjectProjectStart = new Guid("7E1EC99F-B0FF-4EED-B32E-B2A91006FCFD");

		public static readonly Guid ProjectProjectFinish = new Guid("90D83649-9775-4926-B2A4-26D2FE0B44C0");

		public static readonly Guid ProjectCreationDate = new Guid("91A25AA0-851B-4D9D-9B6B-AE21D3DC36E2");

		public static readonly Guid ProjectLastUpdate = new Guid("E2C3227F-FA5E-497E-B6D9-13E6A5173D47");

		public static readonly Guid ProjectSubject = new Guid("D87C7EE3-5EA6-4700-8E9D-BD9023CAAC22");

		public static readonly Guid ProjectAuthor = new Guid("044FEB2A-181C-4A30-AE99-9DF65E653D6C");

		public static readonly Guid ProjectKeywords = new Guid("CC34F1BC-2D4E-4528-85CB-CE12F6EF74E6");

		public static readonly Guid ProjectProjectCalendar = new Guid("17DE3C41-AB00-4A0B-AF43-E4D421ACD13E");

		public static readonly Guid ProjectDefaultStartTime = new Guid("5F46ADB9-9AFE-4B5B-AF67-781363F88112");

		public static readonly Guid ProjectMinutesPerWeek = new Guid("55C4009B-A03F-4B19-890E-D0AD2B6D020D");

		public static readonly Guid ProjectDefaultFinishTime = new Guid("7C3469F2-9F04-4CE4-A8A0-77A676FEC50B");

		public static readonly Guid ProjectStatusDate = new Guid("CC163383-56FB-411B-BB39-E0486D17C834");

		public static readonly Guid ProjectCategory = new Guid("53AA65E5-FF59-4FF8-94C9-0B4305C23B20");

		public static readonly Guid ProjectCurrentDate = new Guid("D2145BAB-F300-4AB8-8C2E-1BD0A0C021F5");

		public static readonly Guid ProjectRevision = new Guid("607A6B7A-469C-47B3-9F5E-FFCCACAEE988");

		public static readonly Guid ProjectResourceCount = new Guid("05248230-68C2-4C81-8D7D-0EDC4424157A");

		public static readonly Guid ProjectTaskCount = new Guid("639EC9FF-C514-4E18-BC05-A689CFD4D75F");

		public static readonly Guid ProjectTitle = new Guid("39c5cb67-706f-49bb-bcf0-866eabe2b192");

		public static readonly Guid ProjectName = new Guid("262ceb37-fd88-4cdd-9072-22e68d770b35");

		public static readonly Guid ProjectIdentifier = new Guid("2D2EDD11-A80A-45E1-ACA3-31EA22728EDA");

		public static readonly Guid TaskAssignmentDelay = new Guid("d6a0d0b4-a834-4c2c-83a8-d08fe70ef32c");

		public static readonly Guid TaskDurationText = new Guid("43F76C58-8747-4ae0-9AA9-C7C841498E0B");

		public static readonly Guid TaskFinishText = new Guid("8FB4CD8F-A62E-431e-8589-3B6F8362D95C");

		public static readonly Guid TaskStartText = new Guid("20382D7E-34B5-4184-B8FC-F8246CEE9AE3");

		public static readonly Guid TaskObjects = new Guid("B4D5DC02-F818-4084-BBF0-9E928E1F38F8");

		public static readonly Guid TaskHideBar = new Guid("D6A1461A-6878-423B-945B-E52691EB1FFF");

		public static readonly Guid TaskNegativeSlack = new Guid("29358C48-C3FD-422F-B161-257948034CA3");

		public static readonly Guid TaskCompleteThrough = new Guid("9A7ECC7B-8EC4-467F-87FE-D64E8894EFDB");

		public static readonly Guid TaskIndicators = new Guid("2E4366B4-7FE5-4826-A4E3-A27E38DAE63A");

		public static readonly Guid TaskHyperlinkSubAddress = new Guid("5C88166E-3474-4A19-B471-2CC81E69BF40");

		public static readonly Guid TaskAssignment = new Guid("E6105815-EA78-42A7-B5CD-CC4FC8526204");

		public static readonly Guid TaskWorkContour = new Guid("1531ACBF-A705-4A68-9613-8121EAD9E0B4");

		public static readonly Guid TaskAssignmentUnits = new Guid("29517436-0322-4915-9DA7-03EB8F160695");

		public static readonly Guid TaskCostRateTable = new Guid("8B014BB8-1DC1-46AE-9AC8-82C7E370BCC1");

		public static readonly Guid TaskSummaryProgress = new Guid("2F49C2AB-7965-4C06-81BE-0C68C227E968");

		public static readonly Guid TaskGroupBySummary = new Guid("91D50A1F-1804-427D-ACB6-B63F168ADF79");

		public static readonly Guid TaskResourceType = new Guid("9A6ED7B2-209D-4E59-B908-13B678C8D8D8");

		public static readonly Guid TaskBaselineFixedCost = new Guid("32E0C07D-6530-4CFB-A5BA-C1E0D2BE352A");

		public static readonly Guid TaskBaseline1FixedCost = new Guid("9CB48245-9DA8-4BAD-9F0D-AE6B3A7ED644");

		public static readonly Guid TaskBaseline2FixedCost = new Guid("708412D2-79DE-4661-975A-96C66AC3D403");

		public static readonly Guid TaskBaseline3FixedCost = new Guid("9DF05E03-6476-4C2A-A00C-01062821B9F4");

		public static readonly Guid TaskBaseline4FixedCost = new Guid("06B8EBED-27FF-4855-93C1-DB08E7291F71");

		public static readonly Guid TaskBaseline5FixedCost = new Guid("21DE7AFB-8710-4A92-AE6A-1D8E66844EC5");

		public static readonly Guid TaskCV_ = new Guid("9AC9A110-E66D-4F0E-B369-66635116E247");

		public static readonly Guid TaskSV_ = new Guid("F16170A4-E124-4793-87B4-9F76E11F677D");

		public static readonly Guid TaskStatus = new Guid("1A300FE7-F4AD-41AC-95F1-96FD7B58F73E");

		public static readonly Guid TaskBaseline6FixedCost = new Guid("1E835FDD-160A-4CC1-AC9D-A7954F15E0CC");

		public static readonly Guid TaskBaseline7FixedCost = new Guid("BB899984-5AE9-4A38-A123-5163FC643CF9");

		public static readonly Guid TaskBaseline8FixedCost = new Guid("0376F0EE-8FC2-4B96-AC03-E02E2B2E9B46");

		public static readonly Guid TaskBaseline9FixedCost = new Guid("FD9D2D63-E4F6-40A1-88EE-058935589901");

		public static readonly Guid TaskBaseline10FixedCost = new Guid("42955384-81F3-4C79-98EA-7CE9BBDD8569");

		public static readonly Guid TaskRequest_Demand = new Guid("C46440B8-E5ED-41B3-8D7E-37D80C3B909D");

		public static readonly Guid TaskStatusIndicator = new Guid("BDD4C8DB-8D18-4153-8BDC-BAF43BB45FAB");

		public static readonly Guid TaskBookingType = new Guid("BB8BF908-7EA7-447B-AF15-5173F20AB82E");

		public static readonly Guid TaskActualWorkProtected = new Guid("A04D5071-301C-4E05-B0A8-402BB29FBEE9");

		public static readonly Guid TaskActualOvertimeWorkProtected = new Guid("A1DE445C-D7C2-45EA-AA2A-959B0AB20153");

		public static readonly Guid TaskGUID = new Guid("E929E246-04CF-4D64-BE60-C807347922AD");

		public static readonly Guid TaskTaskCalendarGUID = new Guid("38587202-4484-4E07-B162-579AB946752A");

		public static readonly Guid TaskDeliverableGUID = new Guid("7FF813DB-C04C-4DE9-8DBC-69850BA69B09");

		public static readonly Guid TaskDeliverableType = new Guid("891B5CB2-DEDD-40BC-808B-6F202C8027B9");

		public static readonly Guid TaskPublish = new Guid("9071FF1D-E157-40F3-BD9E-C10A47343FF7");

		public static readonly Guid TaskStatusManager = new Guid("E671638A-8964-45DF-9B98-414857C034EE");

		public static readonly Guid TaskErrorMessage = new Guid("9171495E-B05B-47CC-B60D-F764C1D92D59");

		public static readonly Guid TaskAssignmentOwner = new Guid("EACD6D12-EF5A-4E2A-8EA6-B690F810BFA0");

		public static readonly Guid TaskBaselineFixedCostAccrual = new Guid("40001F59-3A6C-44A3-A83B-B8C61AF28EF9");

		public static readonly Guid TaskBaseline1FixedCostAccrual = new Guid("75CAEC39-83A6-4442-ADF9-41E49323F28B");

		public static readonly Guid TaskBaseline2FixedCostAccrual = new Guid("A24C3531-5846-478F-8B7F-3CCFBA84908A");

		public static readonly Guid TaskBaseline3FixedCostAccrual = new Guid("B32AD856-81D7-48B3-93FE-DC9375510157");

		public static readonly Guid TaskBaseline4FixedCostAccrual = new Guid("07ABC772-A64C-4392-9E5B-3F83D33E6BA4");

		public static readonly Guid TaskBaseline5FixedCostAccrual = new Guid("14D8B127-EA25-44F1-A54A-0A58B29C2791");

		public static readonly Guid TaskBaseline6FixedCostAccrual = new Guid("039C9A0E-8D8A-4792-A976-0A505D745ECB");

		public static readonly Guid TaskBaseline7FixedCostAccrual = new Guid("52E67FD5-8A6F-4A58-8E9A-D55229ADA9B0");

		public static readonly Guid TaskBaseline8FixedCostAccrual = new Guid("74C6F861-3BB3-4861-BCA2-690A1925B169");

		public static readonly Guid TaskBaseline9FixedCostAccrual = new Guid("6F8FD4ED-F43D-412C-81D1-CF0B7DD7D011");

		public static readonly Guid TaskBaseline10FixedCostAccrual = new Guid("80F7B82D-A722-43B6-AFD8-B4EF90F6B2CF");

		public static readonly Guid TaskPlaceholder = new Guid("9525369D-90DC-4E32-A136-C9A31234B938");

		public static readonly Guid TaskWarning = new Guid("B764F7A3-57CC-46B5-8050-41E73801669B");

		public static readonly Guid TaskPercentComplete = new Guid("60B758F8-62E7-42CC-AB66-5ECA80642F35");

		public static readonly Guid TaskPercentWorkComplete = new Guid("7F86124A-15D5-43BF-92D1-A2E145E84F77");

		public static readonly Guid TaskPhysicalPercentComplete = new Guid("3A42F3D9-9DCA-426b-9E6A-1FDF6CD76067");

		public static readonly Guid TaskProjectName = new Guid("8452F6A8-BC6C-4367-8836-A6AE55BBDDA4");

		public static readonly Guid TaskStart = new Guid("3317C796-5FA1-4231-9212-A4C90A2CE05F");

		public static readonly Guid TaskFinish = new Guid("39BBFF4F-B576-4E78-A3F2-A1C03F9C9AC9");

		public static readonly Guid TaskWork = new Guid("10344672-9C8F-4A86-8A14-F6BB130ECD5B");

		public static readonly Guid TaskDuration = new Guid("4D230089-F03D-415D-90C1-DE82CDF3D138");

		public static readonly Guid TaskResourceName = new Guid("759C6AD4-AAA3-4B50-9522-548229854CD8");

		public static readonly Guid TaskActualCost = new Guid("D03DAC97-98DC-44E2-AA4A-0CC60C3EBCE4");

		public static readonly Guid TaskActualDuration = new Guid("395324FB-57F8-4C6C-B039-89AF01EEDA4E");

		public static readonly Guid TaskActualFinish = new Guid("624A33F8-214D-4D74-A629-35405EC04BE5");

		public static readonly Guid TaskActualOvertimeCost = new Guid("BF3C79EC-B083-4A69-8981-B9B9B797F030");

		public static readonly Guid TaskActualOvertimeWork = new Guid("2AB534CB-1779-4CD1-9A93-910EF7641D7C");

		public static readonly Guid TaskActualStart = new Guid("CF63BEFC-D0E7-4E81-BE98-D0AD0FA84B0E");

		public static readonly Guid TaskActualWork = new Guid("1007EE0C-5FC8-4CFF-9FB7-EAD8E5511DC6");

		public static readonly Guid TaskACWP = new Guid("33505920-4536-497A-80EB-93A05D7A3BCC");

		public static readonly Guid TaskBCWP = new Guid("F9CC2486-093C-41CD-BEA6-EEE61CDBA0EF");

		public static readonly Guid TaskBCWS = new Guid("DEA2AC52-E6FF-4BDA-90F8-FC313563AE2D");

		public static readonly Guid TaskBaselineCost = new Guid("38610AAA-7536-481C-AC1A-42CB0697A514");

		public static readonly Guid TaskBaselineDuration = new Guid("74D06D7E-FCFF-4B94-B163-A6C68104E71E");

		public static readonly Guid TaskBaselineFinish = new Guid("89CED775-7580-4807-A193-B339FAE4DA1E");

		public static readonly Guid TaskBaselineStart = new Guid("B8B9E381-5DE7-4DEF-9ADD-21BF909A381D");

		public static readonly Guid TaskBaselineWork = new Guid("EA580F02-9BD0-4BD0-84C1-BE4704C87B73");

		public static readonly Guid TaskBaselineEstimatedDuration = new Guid("5B50FDEE-5CD7-482D-9B56-BEEC3BD3259C");

		public static readonly Guid TaskBaselineEstimatedFinish = new Guid("480F7D85-6ED7-457A-A752-1AFB22143AB2");

		public static readonly Guid TaskBaselineEstimatedStart = new Guid("74838DC3-1CFD-4E37-82F0-86C8FE50B9D4");

		public static readonly Guid TaskBaseline1EstimatedDuration = new Guid("40AD908B-C690-4826-AE68-EF10EFAE1D67");

		public static readonly Guid TaskBaseline1EstimatedFinish = new Guid("65626ED4-13A7-44E6-875C-27D526DC66AB");

		public static readonly Guid TaskBaseline1EstimatedStart = new Guid("B9B33F26-9A00-4821-8035-2C640E63663C");

		public static readonly Guid TaskBaseline2EstimatedDuration = new Guid("9FE24295-8476-4538-A7F1-3EBB3476DFB6");

		public static readonly Guid TaskBaseline2EstimatedFinish = new Guid("2D7021C2-AEB0-4614-9FD6-F998BF538BB6");

		public static readonly Guid TaskBaseline2EstimatedStart = new Guid("864DF14A-EDEF-4F4D-8770-FC4D103A534C");

		public static readonly Guid TaskBaseline3EstimatedDuration = new Guid("D8B30F14-0304-42EE-A276-C5EA4A36FB0E");

		public static readonly Guid TaskBaseline3EstimatedFinish = new Guid("C0D2737E-E8E5-4A71-AA37-3A32FA7E35CF");

		public static readonly Guid TaskBaseline3EstimatedStart = new Guid("7FAC3ED5-F7AF-4AC8-BDF4-342D36BCB741");

		public static readonly Guid TaskBaseline4EstimatedDuration = new Guid("146E7EEF-28A7-4B5A-8A1E-46FA6C4FEB27");

		public static readonly Guid TaskBaseline4EstimatedFinish = new Guid("D6C71F34-06E6-4BBE-8DDA-2DD5C1A2D00C");

		public static readonly Guid TaskBaseline4EstimatedStart = new Guid("8B2E7569-7B4A-41AB-8A8D-9F1E5F791E13");

		public static readonly Guid TaskBaseline5EstimatedDuration = new Guid("98FC1A65-218B-43D5-A351-498E3783F307");

		public static readonly Guid TaskBaseline5EstimatedFinish = new Guid("C3D9706A-8C36-4276-A7BD-6AE27CA4ADEC");

		public static readonly Guid TaskBaseline5EstimatedStart = new Guid("192EA064-0E5E-4161-95A3-8740D4E079B4");

		public static readonly Guid TaskBaseline6EstimatedDuration = new Guid("A99B7E06-BA82-4706-8842-CAA672456412");

		public static readonly Guid TaskBaseline6EstimatedFinish = new Guid("B7F8C1FF-B53D-46FD-B010-FFC714E136CD");

		public static readonly Guid TaskBaseline6EstimatedStart = new Guid("E6AA20B0-DC18-4DBC-B70C-A605917989EA");

		public static readonly Guid TaskBaseline7EstimatedDuration = new Guid("2E85EB51-5086-4BFB-88C4-491A7A1F1E17");

		public static readonly Guid TaskBaseline7EstimatedFinish = new Guid("844CC703-2DB9-412C-B2DD-6306A7DC92E2");

		public static readonly Guid TaskBaseline7EstimatedStart = new Guid("2CEB6F5F-E7BD-4FAB-AC09-A9C65F95608B");

		public static readonly Guid TaskBaseline8EstimatedDuration = new Guid("6BB89577-78E9-4F8F-B86D-CE1DEE44C802");

		public static readonly Guid TaskBaseline8EstimatedFinish = new Guid("28FBA305-F99F-4651-8620-9293C42FA474");

		public static readonly Guid TaskBaseline8EstimatedStart = new Guid("395BBA93-8695-4DF9-B5C9-5350FD40D70D");

		public static readonly Guid TaskBaseline9EstimatedDuration = new Guid("F5D36542-F144-4295-8939-FF58F09FA026");

		public static readonly Guid TaskBaseline9EstimatedFinish = new Guid("F1881F74-4A01-4335-A316-E4767F81F817");

		public static readonly Guid TaskBaseline9EstimatedStart = new Guid("F52C305F-66DC-4761-B0D6-3DD4BBBBE7D9");

		public static readonly Guid TaskBaseline10EstimatedDuration = new Guid("BE12F7AC-5684-4897-BD68-40F7B5B2C501");

		public static readonly Guid TaskBaseline10EstimatedFinish = new Guid("CCD61A14-D723-4EEA-8EBE-166BA91CA0D3");

		public static readonly Guid TaskBaseline10EstimatedStart = new Guid("62A80DCF-71E4-4EDD-85C2-020E522DDC23");

		public static readonly Guid TaskConstraintDate = new Guid("DBC45045-1971-440D-A182-56399A953108");

		public static readonly Guid TaskConstraintType = new Guid("1327CB12-F721-4435-9098-BA0CB1EB0CF4");

		public static readonly Guid TaskCost = new Guid("3732199B-9172-43A5-91B8-EAFFF9E28F88");

		public static readonly Guid TaskCostVariance = new Guid("F6C77784-B05F-4028-9BB4-9768C11316C3");

		public static readonly Guid TaskCreated = new Guid("FDB7A6B0-F33D-4F99-9549-728FEEE4EF8D");

		public static readonly Guid TaskCritical = new Guid("18A1F415-572C-40D3-BFE5-D76C33699267");

		public static readonly Guid TaskCV = new Guid("F62B4FF9-3787-49C9-9547-3DF36F9596ED");

		public static readonly Guid TaskDeadline = new Guid("A52A35B3-0E65-44D9-AAA1-F16E92A54718");

		public static readonly Guid TaskDurationVariance = new Guid("2499812A-3A73-4FB3-BF01-97C93291716B");

		public static readonly Guid TaskEarlyFinish = new Guid("04FC7B5C-22EC-43F0-9CFE-3325EC760761");

		public static readonly Guid TaskEarlyStart = new Guid("F0978726-1539-4B00-9987-0649A09489DF");

		public static readonly Guid TaskEstimated = new Guid("1D0F9B1C-1B80-4B5E-9EA0-599DBEC566BF");

		public static readonly Guid TaskFinishVariance = new Guid("1FD02453-EA29-419D-BED7-E2AA92508394");

		public static readonly Guid TaskFixedCost = new Guid("1ACEA310-82B9-4870-895E-12EC5F7495E9");

		public static readonly Guid TaskFixedCostAccrual = new Guid("58D9D575-3AB6-4231-B7C8-E3643EF6DB50");

		public static readonly Guid TaskFreeSlack = new Guid("69508F27-495F-43D8-A848-4B3EA6073822");

		public static readonly Guid TaskID = new Guid("BA823A66-2A25-4255-8081-62D831F49ABF");

		public static readonly Guid TaskLateFinish = new Guid("01908AA6-7E63-47A6-995E-80A4B28251F2");

		public static readonly Guid TaskLateStart = new Guid("C9516AE9-010B-4EAC-B302-FE0CA5EB9FBC");

		public static readonly Guid TaskLevelingDelay = new Guid("D5C8AC25-A82D-4090-8643-4C141FF79AF8");

		public static readonly Guid TaskLinkedFields = new Guid("53A5D5A5-ABFD-4565-BB73-E80279428065");

		public static readonly Guid TaskMarked = new Guid("E587456A-A905-47BC-BC4A-5B675F58CF30");

		public static readonly Guid TaskMilestone = new Guid("A359BA77-2214-4B58-8F02-967121ECB9F1");

		public static readonly Guid TaskMode = new Guid("B3F0418B-DD60-4bd2-B14B-3595B8F3EF9C");

		public static readonly Guid TaskName = new Guid("E24F29B2-34A8-455D-9F27-CE7E1F3F929B");

		public static readonly Guid TaskOutlineNumber = new Guid("87D56619-FB35-40E5-9168-4D558E6079B6");

		public static readonly Guid TaskOverallocated = new Guid("A60AD791-A712-4E5E-B7B2-C95C56794562");

		public static readonly Guid TaskOvertimeCost = new Guid("3C02607B-E0C9-43BD-BDC9-CCD90666C5DB");

		public static readonly Guid TaskOvertimeWork = new Guid("94D6EFDC-124E-4EA4-B6F0-BFB53D7D06EC");

		public static readonly Guid TaskPreleveledFinish = new Guid("CB3321E0-72FF-4EF7-992E-039345C47013");

		public static readonly Guid TaskPreleveledStart = new Guid("E3F368FC-4074-4B2F-9151-BE0CE6D5B01A");

		public static readonly Guid TaskPriority = new Guid("ECBC8A08-0165-4528-9DB0-11CD061CAC76");

		public static readonly Guid TaskRecurring = new Guid("DEA931F2-BB1C-4BFF-8C9B-6AAAB68C1F4A");

		public static readonly Guid TaskRegularWork = new Guid("49E0ABC9-15AB-4D5E-9061-8D2912ECCE32");

		public static readonly Guid TaskRemainingWork = new Guid("AA1C92B5-F740-4EBE-8184-BC83C25D8F74");

		public static readonly Guid TaskRemainingOvertimeCost = new Guid("C2A68630-DAAB-487C-BB54-A3F4DC655EC2");

		public static readonly Guid TaskRemainingOvertimeWork = new Guid("D1CDD536-827A-4128-B807-4BABC1EAE276");

		public static readonly Guid TaskResume = new Guid("629EC662-71AD-4D99-AEFF-2000B8EF6F9D");

		public static readonly Guid TaskRollup = new Guid("A35E5E0A-3AAF-4CCA-BF42-5B337A5E19D7");

		public static readonly Guid TaskScheduleStart = new Guid("DB0DD42E-C79A-495C-8A63-42366CC01433");

		public static readonly Guid TaskScheduleFinish = new Guid("DF60EB43-AF5C-444F-B68E-FD00DBC42FFB");

		public static readonly Guid TaskScheduleDuration = new Guid("C4B85031-C560-4204-92CC-C45FA56A1579");

		public static readonly Guid TaskStartVariance = new Guid("475FF8E0-90B4-4B0F-85E3-40AAE0A9058D");

		public static readonly Guid TaskStop = new Guid("143896C1-1B10-46A4-B43D-BD463AF39924");

		public static readonly Guid TaskSubprojectReadOnly = new Guid("F035FA92-861B-4AD0-ADDC-C030BCD62D9E");

		public static readonly Guid TaskSV = new Guid("2B23CF4A-98A0-46E5-9628-A81446722C4E");

		public static readonly Guid TaskTotalSlack = new Guid("5CC4D194-D0FC-4CD4-AC39-45EDFD696DDF");

		public static readonly Guid TaskVAC = new Guid("ACBCF600-8CB5-428A-8276-790218F5DF0B");

		public static readonly Guid TaskWBS = new Guid("EE813509-3E63-45D7-A038-79A3FBC69C19");

		public static readonly Guid TaskWorkVariance = new Guid("4DF6FCC6-1669-4BB3-8E43-F4F706EDBA46");

		public static readonly Guid TaskRemainingDuration = new Guid("0BAD0918-40E3-4400-99AD-BBF8ADCCBBCA");

		public static readonly Guid TaskRemainingCost = new Guid("AF3FC898-59AF-489F-829E-9ED1B8F1362C");

		public static readonly Guid TaskResourceNames = new Guid("C6943DC6-26C9-463e-AE97-6CBF34DE9726");

		public static readonly Guid TaskCPI = new Guid("148f45f3-4174-4d85-9af3-7bee1808c2cd");

		public static readonly Guid TaskCVP = new Guid("e1b65e05-1d09-456e-9af6-d3cf72b44f87");

		public static readonly Guid TaskEAC = new Guid("8686a01b-455f-4dd4-9fd9-8986848b8086");

		public static readonly Guid TaskEarnedValueMethod = new Guid("a84f85d9-d071-445c-a0b5-46d2074cf1fe");

		public static readonly Guid TaskPredecessors = new Guid("ee2da190-a892-4680-becc-acbb9481d487");

		public static readonly Guid TaskSPI = new Guid("57E33F44-86B8-4457-B860-1DF9611943A2");

		public static readonly Guid TaskStartSlack = new Guid("12fe6875-eac6-4296-8c8c-6c91cde961fb");

		public static readonly Guid TaskSuccessors = new Guid("8d2b2e53-ac05-4291-b84a-ff97c44d4bea");

		public static readonly Guid TaskSVP = new Guid("ee3ac02a-900f-46c1-b8a7-8077fe6db1f6");

		public static readonly Guid TaskTCPI = new Guid("abf586c0-9796-4eaf-ace9-677f845b789f");

		public static readonly Guid TaskHyperlink = new Guid("0455e7f2-9160-470c-925a-1059abc9d4c6");

		public static readonly Guid TaskHyperlinkAddress = new Guid("573df92a-cc79-485d-81f4-2469f4fb9574");

		public static readonly Guid TPMAccept = new Guid("AD46AA05-B91F-4D29-AC1D-D0F610601412");

		public static readonly Guid TaskFlagStatus = new Guid("3b951e85-9267-4d0a-a4ca-a6c4ee5958e2");

		public static readonly Guid TaskResourceGroup = new Guid("D4D6C095-DE84-436C-934B-A999BAB8B1CF");

		public static readonly Guid TaskResourcePhonetics = new Guid("1D715F05-5538-4BE6-A1D3-38C8AAEBF835");

		public static readonly Guid TaskResponsePending = new Guid("103F6448-BE82-43EF-8DC7-F4E79FF3EB85");

		public static readonly Guid TaskWBSPredecessors = new Guid("539EDE7D-DEFB-4BB3-8702-E69111ACA725");

		public static readonly Guid TaskWBSSuccessors = new Guid("2734e19f-fa7a-4704-8357-1b256b7d6021");

		public static readonly Guid DurationEstimated1 = new Guid("0BCC9EA3-949C-4263-9FD1-FD23EF20E1A5");

		public static readonly Guid DurationEstimated2 = new Guid("A144ED0C-AAD1-4600-AC1A-58D8E62C4300");

		public static readonly Guid DurationEstimated3 = new Guid("5CE20906-B802-4365-984C-6144494BAB1F");

		public static readonly Guid DurationEstimated4 = new Guid("0155ECC5-15EC-495C-8CD5-F3F864A4A39D");

		public static readonly Guid DurationEstimated5 = new Guid("2D985755-7316-4CFB-9384-93BDF9F0E8E4");

		public static readonly Guid DurationEstimated6 = new Guid("6964A2B6-396D-4F26-B165-23B7C8D63E2C");

		public static readonly Guid DurationEstimated7 = new Guid("D4F09C80-92C2-48D9-A1A8-D08C6BCA7E69");

		public static readonly Guid DurationEstimated8 = new Guid("773C7EE0-4527-4AFD-9537-2257F62C0F39");

		public static readonly Guid DurationEstimated9 = new Guid("EF2CB20B-8780-4BA7-BD29-4B4F5A809469");

		public static readonly Guid DurationEstimated10 = new Guid("3B576C41-4DEA-496F-B765-BA3AD43386D2");

		public static readonly Guid TaskCommitmentGuid = new Guid("457f4eb1-ea22-4e25-b9c8-7eb0c2ea1de4");

		public static readonly Guid TaskCommitmentType = new Guid("bb746007-936f-4db6-92a3-5ac8ba9fc285");

		public static readonly Guid TaskContact = new Guid("f993a26e-220a-4c84-b589-af0d2849528f");

		public static readonly Guid TaskUniqueId = new Guid("4ba51040-4aa3-4ac4-9f08-ce8e2e22abcf");

		public static readonly Guid TaskLocked = new Guid("F391F243-CE67-430A-888E-218C76562EFE");

		public static readonly Guid TaskBudgetWork = new Guid("F0726F87-F7CA-4d04-87A3-37BD73CCA23B");

		public static readonly Guid TaskBudgetCost = new Guid("8A48E082-D0E2-42dd-AC3E-36DDA5C28123");

		public static readonly Guid TaskIsActive = new Guid("3884bf85-09b5-4f6d-a5a2-466deea6cae8");

		public static readonly Guid WorkflowName = new Guid("0000bfd3-64ea-43cc-aa00-e1289615a7a1");

		public static readonly Guid WorkflowStageName = new Guid("0000574E-CE35-4550-A53E-AE3BE7EB626C");

		public static readonly Guid WorkflowPhaseName = new Guid("0000DD7F-E625-427f-BA00-8BA66A1F9DEF");

		public static readonly Guid WorkflowState = new Guid("000041C4-7CAF-4c4a-9971-1539B725ED28");

		public static readonly Guid OptimizerDecision = new Guid("0000B1DA-CA7F-493a-8AF1-DDE46F44A27D");

		public static readonly Guid OptimizerDecisionDate = new Guid("00009240-26FC-45b0-949C-7335393009C2");

		public static readonly Guid PlannerDecision = new Guid("00005870-501A-46b7-839B-71EA3C07ECDC");

		public static readonly Guid PlannerDecisionDate = new Guid("00007AEC-D5D0-4c56-9FE7-83B0B5F5D4E7");

		public static readonly Guid NewPlannedStartDate = new Guid("0000DDE7-0F34-424f-B894-3280950DC834");

		public static readonly Guid NewPlannedEndDate = new Guid("00004870-AFA2-4dac-AE85-E8F26D4B2DAD");

		public static readonly Guid WorkflowStateName = new Guid("B7AF60FB-592A-4656-A324-4BEB4330F2A2");

		public static readonly Guid OptimizerDecisionName = new Guid("820CFD83-1B1E-42F8-AE7A-52C2DF6A350F");

		public static readonly Guid PlannerDecisionName = new Guid("7452115A-1CC8-480F-9A08-D3EC6F2F3623");

		public static readonly Guid WorkflowOwner = new Guid("84AF8596-2D1D-4D83-A52C-8A502F536159");

		public static readonly Guid WorkflowInstanceUid = new Guid("EE9DB9AF-49E7-4B39-9E97-D1EC0671A181");

		public static readonly Guid WorkflowCreatedDate = new Guid("EC787219-AD07-4767-BCD0-E9612F782D65");

		public static readonly Guid WorkflowError = new Guid("93469325-1351-4482-9D23-DC4AE7872E9A");

		public static readonly Guid WorkflowErrorResponseCode = new Guid("FF18AB44-9F28-4C15-A620-0A3DC1B5414D");

		public static readonly Guid WorkflowSubmittedDate = new Guid("512DCAC6-6448-4748-AE32-15D97A491E77");

		public static readonly Guid ResourceAccrueAt = new Guid("EB414DF3-7B8A-4F69-8972-EC2D0314C251");

		public static readonly Guid ResourceAvailableFrom = new Guid("39947ACE-F91E-47B6-98DE-8B0C0700A132");

		public static readonly Guid ResourceAvailableTo = new Guid("54DF41B4-951A-49A0-9148-2B4404FC3290");

		public static readonly Guid Resource = new Guid("3B102D26-E0CE-44de-A25D-D5DF55C10472");

		public static readonly Guid ResourceCanLevel = new Guid("7ABC0B8F-5864-4AF3-9B23-C23844C67668");

		public static readonly Guid ResourceCostPerUse = new Guid("4D491DA2-3AFE-48E3-A4EE-F4DDE6146836");

		public static readonly Guid ResourceEmailAddress = new Guid("34E7E374-3141-41D3-9FBD-DE5F9C379BA0");

		public static readonly Guid ResourceType = new Guid("6F0BBE1D-5BA6-491D-B616-C3EB6A03686C");

		public static readonly Guid ResourceUniqueID = new Guid("97690613-9F65-4B05-B45D-EFEB7F066FCA");

		public static readonly Guid ResourceActive = new Guid("ABD2892F-0E2C-4EF7-84A0-8FAC31CC7CA7");

		public static readonly Guid ResourceActualCost = new Guid("853FE071-5B6F-4219-A4C3-7E30A52C63DF");

		public static readonly Guid ResourceActualOvertimeCost = new Guid("21361A5C-F6DA-4A3C-9D2B-6BEDF96ADA80");

		public static readonly Guid ResourceActualOvertimeWork = new Guid("7AEEDF3F-18B2-4D84-B292-89F03860A880");

		public static readonly Guid ResourceActualWork = new Guid("22039662-FCC8-4852-91E4-60A069CCD47B");

		public static readonly Guid ResourceACWP = new Guid("9E3C3045-8429-4728-80E5-CEA2731B7859");

		public static readonly Guid ResourceBaselineCost = new Guid("DC95D962-0E09-4812-B778-52AC802F395D");

		public static readonly Guid ResourceBaselineWork = new Guid("8D76A84C-62E2-43B6-A962-0DE46780BA72");

		public static readonly Guid ResourceBCWP = new Guid("8BE5E822-EA99-4889-85CC-DE3D4649DBBE");

		public static readonly Guid ResourceBCWS = new Guid("B40E799C-06D8-452E-846D-85FC83047872");

		public static readonly Guid ResourceBookingType = new Guid("009D72C4-DFF8-47C1-B433-F0027EE57D84");

		public static readonly Guid ResourceCheckedOut = new Guid("ACF3C6FD-22B2-478C-8EA1-C3DC4C4E77D1");

		public static readonly Guid ResourceModifiedDate = new Guid("3958AB7E-917D-409F-8899-C3D16CF6F612");

		public static readonly Guid ResourceCode = new Guid("1E169A05-FBA4-4FE7-8037-A307773A75D2");

		public static readonly Guid ResourceConfirmed = new Guid("78C53F64-84D5-4CDB-AEA2-6B45E88D4778");

		public static readonly Guid ResourceCost = new Guid("B13EE8F7-337C-427C-BBFD-D546047CBD89");

		public static readonly Guid ResourceCostCenter = new Guid("D231A087-10A2-42c3-AB91-5B0BB4CE30FD");

		public static readonly Guid ResourceCostVariance = new Guid("E1917683-A0DF-4BDD-8F64-1052717554A9");

		public static readonly Guid ResourceCV = new Guid("FA2279A2-5417-48AB-8C39-1E493F0255A8");

		public static readonly Guid ResourceDefaultAssignmentOwner = new Guid("0000c49d-af17-4ff0-8433-c59108937e55");

		public static readonly Guid ResourceEarlistAvailable = new Guid("00005520-b0fe-48b3-bd3b-6b5022c827d8");

		public static readonly Guid ResourceFinish = new Guid("BC33D435-AD0E-44F6-AC95-7F9D38A6540D");

		public static readonly Guid ResourceGeneric = new Guid("93AF0A75-FAF6-4602-A4D9-59C9EB57CFC7");

		public static readonly Guid ResourceGroup = new Guid("D2DF555F-75C9-446B-8410-41AEA1587384");

		public static readonly Guid ResourceHyperlink = new Guid("4CBBB3E3-CA5E-4E78-BDBD-FCBE18DA6F17");

		public static readonly Guid ResourceHyperlinkAddress = new Guid("EB3BA98D-811C-424C-B11A-BC9C1F8CD01E");

		public static readonly Guid ResourceHyperlinkHref = new Guid("901D7DB4-0C2A-46C7-A464-05841BA19DA1");

		public static readonly Guid ResourceInitials = new Guid("7F16C39C-7DE2-4259-95B5-4503B9E5F4DC");

		public static readonly Guid ResourceIsTeam = new Guid("3903DA3A-C760-46a3-9923-298F4EF6DD0D");

		public static readonly Guid ResourceLatestAvailable = new Guid("0000430c-198a-4210-a5cd-9c846a1e248a");

		public static readonly Guid ResourceLinkedFields = new Guid("5375B7DC-FEA3-4A21-9CC0-B9360EA615EA");

		public static readonly Guid ResourceMaterialLabel = new Guid("9003C706-D7B8-4C75-AF9E-68214653F926");

		public static readonly Guid ResourceMaxUnits = new Guid("E58A6F3C-DDBC-4829-9CA4-FB0E41947CAA");

		public static readonly Guid ResourceName = new Guid("71540659-3299-4CDB-8A78-F6507550E4AD");

		public static readonly Guid ResourceNTAccount = new Guid("9667E1B1-BFF7-4407-914B-8409861E61FA");

		public static readonly Guid ResourceObjects = new Guid("CFF02AB7-85CE-4617-B9A6-ADF0EBA58C06");

		public static readonly Guid ResourceOverallocated = new Guid("7B2F5D34-B360-4A13-8AD4-AA9DC5D319D0");

		public static readonly Guid ResourceOvertimeCost = new Guid("C2BB8EA2-007F-47E5-BD3C-0ED2447A719F");

		public static readonly Guid ResourceOvertimeRate = new Guid("87B3C83F-82A8-4A96-ABD6-26A361FDA7FE");

		public static readonly Guid ResourceOvertimeWork = new Guid("2F66230C-4E78-4C0F-96B5-41F0410E419F");

		public static readonly Guid ResourcePeak = new Guid("710092D9-BBEC-42E3-9FBE-D93A3BE1ED20");

		public static readonly Guid ResourcePercentWorkComplete = new Guid("46C53CF0-E8D6-4AA4-9D30-9630C51215B4");

		public static readonly Guid ResourcePhonetics = new Guid("A5EF0409-FE45-48D1-A9A3-7B4AB391A2B1");

		public static readonly Guid ResourceRemCost = new Guid("908F0BEB-A291-4B06-A0D9-9B0B069ACA46");

		public static readonly Guid ResourceRemWork = new Guid("D9F2C854-36F4-41B5-BE40-7CAAD5D8DD65");

		public static readonly Guid ResourceStandardRate = new Guid("13440DAB-332E-4EB3-8DA6-280607A55310");

		public static readonly Guid ResourceStart = new Guid("C196F58B-EA0E-4D98-87BE-1C40E4E284D9");

		public static readonly Guid ResourceTimesheetManager = new Guid("00005041-d210-4a69-97ad-d1be2c3f9e13");

		public static readonly Guid ResourceWork = new Guid("823F7416-55A2-4B21-A26A-659161BA7FE5");

		public static readonly Guid ResourceBudget = new Guid("0458F9F9-8685-4484-B016-700381A36DE4");

		public static readonly Guid ResourceBudgetWork = new Guid("974876B8-2320-4bde-B00E-B05B24960E68");

		public static readonly Guid ResourceBudgetCost = new Guid("9DC2491C-4137-43a4-B995-35479197E55B");

		public static readonly Guid ResourceIndicators = new Guid("8D9DB092-62C4-4662-ADEA-6728C060D35D");

		public static readonly Guid ResourceHyperlinkSubAddress = new Guid("06E13CAC-957A-4377-ACA8-A4085228CA27");

		public static readonly Guid ResourceAssignment = new Guid("45B94AC3-823F-4D2F-A1CE-7A391C54C38E");

		public static readonly Guid ResourceTaskSummaryName = new Guid("39928EC9-3047-432B-A2E4-94540A6255C9");

		public static readonly Guid ResourceWorkContour = new Guid("5026B08E-1D9D-4A92-AB7B-5E4A2432512A");

		public static readonly Guid ResourceAssignmentDelay = new Guid("45ADCE5E-6CCA-496D-AEA9-5F30344E6AC4");

		public static readonly Guid ResourceAssignmentUnits = new Guid("68A23EDD-385C-4522-BFD5-250151560099");

		public static readonly Guid ResourceBaselineStart = new Guid("3CE43124-3C10-4496-B9DB-E7BF7F27C7B9");

		public static readonly Guid ResourceBaselineFinish = new Guid("18D14DE6-6EEB-4D4C-9927-27914EF76361");

		public static readonly Guid ResourceLevelingDelay = new Guid("317BBD49-2162-4E64-BBE7-489391F814F0");

		public static readonly Guid ResourceUpdateNeeded = new Guid("CB17F2DB-0363-4DC3-B58F-CB9AB80BA8B8");

		public static readonly Guid ResourceCostRateTable = new Guid("4F39E9A0-73AC-4236-9249-1558A3E9FAA4");

		public static readonly Guid ResourceActualStart = new Guid("026E4FA9-E9EA-4057-87CD-CAF800AD6465");

		public static readonly Guid ResourceActualFinish = new Guid("5FA90EDA-C0F6-411F-B69D-2E5544E38D2D");

		public static readonly Guid ResourceWorkgroup = new Guid("58812CCF-2E16-4143-86EB-6E930E8FAD7D");

		public static readonly Guid ResourceGroupBySummary = new Guid("3BBF76A7-2F6D-47B9-A3EF-D2A39C629BE3");

		public static readonly Guid ResourceWBS = new Guid("FEFF035D-3634-4FA8-B493-49992613EEE0");

		public static readonly Guid ResourceBaseline1Start = new Guid("C2B352F0-AF00-4809-8C8F-F99DD6E3A5E3");

		public static readonly Guid ResourceBaseline1Finish = new Guid("53DF1DE2-1E35-4EA9-8BE6-A31779577CE6");

		public static readonly Guid ResourceBaseline2Start = new Guid("4F0D924C-4180-42F3-B82C-4E98664F1D0E");

		public static readonly Guid ResourceBaseline2Finish = new Guid("CD66F9FD-B1FA-4212-9EAB-ECF52422C5D0");

		public static readonly Guid ResourceBaseline3Start = new Guid("F5D8559A-8644-4E0C-AC7C-F56D03C6DF10");

		public static readonly Guid ResourceBaseline3Finish = new Guid("A332FDC0-F4AD-47E9-95AB-0AC2C1E9A940");

		public static readonly Guid ResourceBaseline4Start = new Guid("0B474322-EA4C-4DCF-B359-965D2914CE80");

		public static readonly Guid ResourceBaseline4Finish = new Guid("530A13A7-B623-4321-A1D8-6B71B1CA0EBF");

		public static readonly Guid ResourceBaseline5Start = new Guid("36B48E91-A03F-49A0-A1CA-65121CA9D5DB");

		public static readonly Guid ResourceBaseline5Finish = new Guid("A2DDB095-8FD7-438F-B948-065F1B8AE4C0");

		public static readonly Guid ResourceBaseline6Start = new Guid("5DA2ED00-A36C-43CD-92FB-1B9CEA9FE888");

		public static readonly Guid ResourceBaseline6Finish = new Guid("9EC0D1D5-DCEC-4DF6-9D3D-5853F297229D");

		public static readonly Guid ResourceBaseline7Start = new Guid("B4BAA1EE-B5CD-4587-AA3F-FB7567B802D5");

		public static readonly Guid ResourceBaseline7Finish = new Guid("9EF3FA1A-C52F-4EFC-9420-6979ED05C898");

		public static readonly Guid ResourceBaseline8Start = new Guid("B3D17240-61FF-4FEC-9514-D07D315D25F8");

		public static readonly Guid ResourceBaseline8Finish = new Guid("3EDC377E-3912-4C31-AF81-C7658E94DCDA");

		public static readonly Guid ResourceBaseline9Start = new Guid("1DE0B048-FA4A-4B00-861F-ECFDAB9F5F0F");

		public static readonly Guid ResourceBaseline9Finish = new Guid("640A1C86-EEB2-420E-8518-87161DA96F77");

		public static readonly Guid ResourceBaseline10Start = new Guid("FC0A33BA-9B9F-4AAF-B92B-28A70338C120");

		public static readonly Guid ResourceBaseline10Finish = new Guid("4033C61C-64D1-48F3-B6C7-48EFAB509768");

		public static readonly Guid ResourceTaskOutlineNumber = new Guid("A19A5DB8-2794-46CC-B32E-E8942E8B6719");

		public static readonly Guid ResourceEnterpriseBaseCalendar = new Guid("321982A6-73E6-4EDD-91B4-EFBAF0D62EB6");

		public static readonly Guid ResourceRequest_Demand = new Guid("EDDCCCD7-7107-402C-AFB1-22A1B6281504");

		public static readonly Guid ResourceEnterprise = new Guid("0D0B7578-F1AB-402A-A37B-BA7EB117F28F");

		public static readonly Guid ResourceEnterpriseTeamMember = new Guid("A0EB793F-DEFC-499E-A1E2-0AFCE57E7C5A");

		public static readonly Guid ResourceInactive = new Guid("2463ED95-FC8E-470F-9F6C-4F0F84B2FAB5");

		public static readonly Guid ResourceCreated = new Guid("301B9EBD-907F-44E0-B86C-4E0E8AA3E460");

		public static readonly Guid ResourceGUID = new Guid("0D9EB0EF-F99A-4F74-8D2E-F4DA62FC83A8");

		public static readonly Guid ResourceCalendarGUID = new Guid("587C427A-5371-434C-A10C-F9F88241918C");

		public static readonly Guid ResourceSummary = new Guid("A4650AE2-1684-4E29-BD93-79B50CF2D6D5");

		public static readonly Guid ResourceErrorMessage = new Guid("194BF603-B959-4D28-8FA5-9D4371A9CD3D");

		public static readonly Guid ResourceImport = new Guid("BDE8D251-1E67-469F-BD44-54E0C4D5EDB8");

		public static readonly Guid ResourceAssignmentOwner = new Guid("C1F35A05-5805-4D4C-8B4F-00F5B0221D07");

		public static readonly Guid ResourceId = new Guid("ee9f0704-e547-4ad3-a717-db4538f9693b");

		public static readonly Guid ResourceSV = new Guid("a8cf337c-9858-43ed-b1b0-9e92fa421fc9");

		public static readonly Guid ResourceVAC = new Guid("8acdffef-58dd-4f86-a5b4-b2692c5e5bff");

		public static readonly Guid ResourceWorkVariance = new Guid("ea280c0e-bbdc-4b16-b224-ceb041554a31");

		public static readonly Guid ResourceRequiresEngagements = new Guid("0C9C97E2-5A24-4BF4-AE69-CED1B60F7A4D");

		public static readonly Guid EngagementSubmitterResName = new Guid("7A5C0DE5-64E6-4946-A9A0-6013270FA70E");

		public static readonly Guid EngagementName = new Guid("E2F71DA2-803B-48A1-B85f-73D10D34EAEF");

		public static readonly Guid EngagementProjectName = new Guid("9811DC38-289E-4A43-8410-93A5F34F6E71");

		public static readonly Guid EngagementReviewerResName = new Guid("87762373-6405-48DF-851D-70B6B5E5E55C");

		public static readonly Guid EngagementResName = new Guid("B0DA0651-AEC2-4C34-A83F-A9159B1847CC");

		public static readonly Guid EngagementState = new Guid("D27839C6-1387-42E1-8F91-1A90B85BA1F9");

		public static readonly Guid EngagementProposedStartDate = new Guid("2D1CA8A8-1647-499C-818B-5242A72BF763");

		public static readonly Guid EngagementProposedFinishDate = new Guid("D74CF1BA-BD6D-4820-9D99-73EC6F050CA0");

		public static readonly Guid EngagementProposedWork = new Guid("A42D1363-D962-4E4C-873F-B4F92798666E");

		public static readonly Guid EngagementProposedMaxUnit = new Guid("94DBF221-4542-4849-AF2D-2932AEC55FF5");

		public static readonly Guid EngagementLastModified = new Guid("F09A9FDA-A529-4D94-95B7-E0B1B5BD2BEC");

		public static readonly Guid EngagementCreatedDate = new Guid("83FAB946-E91E-4578-9B2D-38B78992DB1C");

		public static readonly Guid EngagementSubmittedDate = new Guid("0E1BD184-668E-49E2-9AD5-B9348A9E7E0F");

		public static readonly Guid EngagementReviewedDate = new Guid("257DFAD1-B630-4C6F-95AA-C2BA53DCB3EE");

		public static readonly Guid EngagementCommittedStartDate = new Guid("7DE3A17E-B226-4140-B500-0B971800DC9B");

		public static readonly Guid EngagementCommittedFinishDate = new Guid("F5D36FEB-DDEA-4734-A322-3BCE653DA86E");

		public static readonly Guid EngagementCommittedWork = new Guid("F15399C5-50E9-40E3-8332-9BFCCBBEB891");

		public static readonly Guid EngagementCommittedMaxUnit = new Guid("0C753A03-F401-4590-B38B-BFF91E116DF1");

		public static readonly Guid Author = new Guid("7f75e6cb-5942-4dfa-b255-2dac319d0b74");

		public static readonly Guid Company = new Guid("1844f282-eedb-4e80-8f99-72631a463ccd");

		public static readonly Guid Category = new Guid("04de85f1-6cc3-43c4-a83e-6e1e0120df97");

		public static readonly Guid Keywords = new Guid("5117e936-e976-4d94-82ad-564de6bdf94a");

		public static readonly Guid Manager = new Guid("3782da59-46e2-4590-aa79-fda9c75d28eb");

		public static readonly Guid Revision = new Guid("a2099ccf-bfd3-40f9-9de7-a593fe0cec83");

		public static readonly Guid Subject = new Guid("5171f1eb-6f4c-42bf-9b24-2a67535b454b");

		public static readonly Guid TimeViewProjectNameUID = new Guid("b2304472-2b30-42e8-a81f-aefbc61eff50");

		public static readonly Guid ExchangeSyncSyncTasks = new Guid("203B01CB-B0C9-47e2-9F18-9FDE9A04C0A2");

		public static readonly Guid ExchangeSyncSyncCalOOF = new Guid("B6E2E0A6-A444-4D16-AC1F-54CD9743ABA3");
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	internal struct CustomFieldUID
	{
		public static readonly Guid TaskText1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400033");

		public static readonly Guid TaskStart1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400034");

		public static readonly Guid TaskFinish1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400035");

		public static readonly Guid TaskText2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400036");

		public static readonly Guid TaskStart2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400037");

		public static readonly Guid TaskFinish2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400038");

		public static readonly Guid TaskText3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400039");

		public static readonly Guid TaskStart3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40003a");

		public static readonly Guid TaskFinish3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40003b");

		public static readonly Guid TaskText4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40003c");

		public static readonly Guid TaskStart4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40003d");

		public static readonly Guid TaskFinish4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40003e");

		public static readonly Guid TaskText5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40003f");

		public static readonly Guid TaskStart5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400040");

		public static readonly Guid TaskFinish5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400041");

		public static readonly Guid TaskText6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400042");

		public static readonly Guid TaskText7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400043");

		public static readonly Guid TaskText8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400044");

		public static readonly Guid TaskText9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400045");

		public static readonly Guid TaskText10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400046");

		public static readonly Guid TaskFlag1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400048");

		public static readonly Guid TaskFlag2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400049");

		public static readonly Guid TaskFlag3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40004a");

		public static readonly Guid TaskFlag4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40004b");

		public static readonly Guid TaskFlag5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40004c");

		public static readonly Guid TaskFlag6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40004d");

		public static readonly Guid TaskFlag7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40004e");

		public static readonly Guid TaskFlag8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40004f");

		public static readonly Guid TaskFlag9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400050");

		public static readonly Guid TaskFlag10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400051");

		public static readonly Guid TaskNumber1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400057");

		public static readonly Guid TaskNumber2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400058");

		public static readonly Guid TaskNumber3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400059");

		public static readonly Guid TaskNumber4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40005a");

		public static readonly Guid TaskNumber5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40005b");

		public static readonly Guid TaskDuration1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400067");

		public static readonly Guid TaskDuration2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400068");

		public static readonly Guid TaskDuration3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400069");

		public static readonly Guid TaskCost1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40006a");

		public static readonly Guid TaskCost2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40006b");

		public static readonly Guid TaskCost3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40006c");

		public static readonly Guid TaskCost4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400102");

		public static readonly Guid TaskCost5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400103");

		public static readonly Guid TaskCost6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400104");

		public static readonly Guid TaskCost7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400105");

		public static readonly Guid TaskCost8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400106");

		public static readonly Guid TaskCost9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400107");

		public static readonly Guid TaskCost10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400108");

		public static readonly Guid TaskDate1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400109");

		public static readonly Guid TaskDate2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40010a");

		public static readonly Guid TaskDate3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40010b");

		public static readonly Guid TaskDate4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40010c");

		public static readonly Guid TaskDate5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40010d");

		public static readonly Guid TaskDate6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40010e");

		public static readonly Guid TaskDate7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40010f");

		public static readonly Guid TaskDate8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400110");

		public static readonly Guid TaskDate9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400111");

		public static readonly Guid TaskDate10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400112");

		public static readonly Guid TaskDuration4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400113");

		public static readonly Guid TaskDuration5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400114");

		public static readonly Guid TaskDuration6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400115");

		public static readonly Guid TaskDuration7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400116");

		public static readonly Guid TaskDuration8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400117");

		public static readonly Guid TaskDuration9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400118");

		public static readonly Guid TaskDuration10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400119");

		public static readonly Guid TaskStart6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40011a");

		public static readonly Guid TaskFinish6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40011b");

		public static readonly Guid TaskStart7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40011c");

		public static readonly Guid TaskFinish7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40011d");

		public static readonly Guid TaskStart8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40011e");

		public static readonly Guid TaskFinish8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40011f");

		public static readonly Guid TaskStart9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400120");

		public static readonly Guid TaskFinish9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400121");

		public static readonly Guid TaskStart10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400122");

		public static readonly Guid TaskFinish10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400123");

		public static readonly Guid TaskFlag11 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400124");

		public static readonly Guid TaskFlag12 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400125");

		public static readonly Guid TaskFlag13 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400126");

		public static readonly Guid TaskFlag14 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400127");

		public static readonly Guid TaskFlag15 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400128");

		public static readonly Guid TaskFlag16 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400129");

		public static readonly Guid TaskFlag17 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40012a");

		public static readonly Guid TaskFlag18 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40012b");

		public static readonly Guid TaskFlag19 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40012c");

		public static readonly Guid TaskFlag20 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40012d");

		public static readonly Guid TaskNumber6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40012e");

		public static readonly Guid TaskNumber7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40012f");

		public static readonly Guid TaskNumber8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400130");

		public static readonly Guid TaskNumber9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400131");

		public static readonly Guid TaskNumber10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400132");

		public static readonly Guid TaskNumber11 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400133");

		public static readonly Guid TaskNumber12 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400134");

		public static readonly Guid TaskNumber13 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400135");

		public static readonly Guid TaskNumber14 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400136");

		public static readonly Guid TaskNumber15 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400137");

		public static readonly Guid TaskNumber16 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400138");

		public static readonly Guid TaskNumber17 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400139");

		public static readonly Guid TaskNumber18 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40013a");

		public static readonly Guid TaskNumber19 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40013b");

		public static readonly Guid TaskNumber20 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40013c");

		public static readonly Guid TaskText11 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40013d");

		public static readonly Guid TaskText12 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40013e");

		public static readonly Guid TaskText13 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40013f");

		public static readonly Guid TaskText14 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400140");

		public static readonly Guid TaskText15 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400141");

		public static readonly Guid TaskText16 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400142");

		public static readonly Guid TaskText17 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400143");

		public static readonly Guid TaskText18 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400144");

		public static readonly Guid TaskText19 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400145");

		public static readonly Guid TaskText20 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400146");

		public static readonly Guid TaskText21 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400147");

		public static readonly Guid TaskText22 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400148");

		public static readonly Guid TaskText23 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400149");

		public static readonly Guid TaskText24 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40014a");

		public static readonly Guid TaskText25 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40014b");

		public static readonly Guid TaskText26 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40014c");

		public static readonly Guid TaskText27 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40014d");

		public static readonly Guid TaskText28 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40014e");

		public static readonly Guid TaskText29 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b40014f");

		public static readonly Guid TaskText30 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b400150");

		public static readonly Guid TaskOutlineCode1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001a0");

		public static readonly Guid TaskOutlineCode2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001a2");

		public static readonly Guid TaskOutlineCode3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001a4");

		public static readonly Guid TaskOutlineCode4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001a6");

		public static readonly Guid TaskOutlineCode5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001a8");

		public static readonly Guid TaskOutlineCode6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001aa");

		public static readonly Guid TaskOutlineCode7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001ac");

		public static readonly Guid TaskOutlineCode8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001ae");

		public static readonly Guid TaskOutlineCode9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001b0");

		public static readonly Guid TaskOutlineCode10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001b2");

		public static readonly Guid ResourceText1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400008");

		public static readonly Guid ResourceText2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400009");

		public static readonly Guid ResourceText3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40001e");

		public static readonly Guid ResourceText4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40001f");

		public static readonly Guid ResourceText5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400020");

		public static readonly Guid ResourceText6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400061");

		public static readonly Guid ResourceText7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400062");

		public static readonly Guid ResourceText8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400063");

		public static readonly Guid ResourceText9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400064");

		public static readonly Guid ResourceText10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400065");

		public static readonly Guid ResourceStart1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400066");

		public static readonly Guid ResourceStart2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400067");

		public static readonly Guid ResourceStart3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400068");

		public static readonly Guid ResourceStart4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400069");

		public static readonly Guid ResourceStart5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40006a");

		public static readonly Guid ResourceFinish1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40006b");

		public static readonly Guid ResourceFinish2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40006c");

		public static readonly Guid ResourceFinish3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40006d");

		public static readonly Guid ResourceFinish4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40006e");

		public static readonly Guid ResourceFinish5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40006f");

		public static readonly Guid ResourceNumber1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400070");

		public static readonly Guid ResourceNumber2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400071");

		public static readonly Guid ResourceNumber3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400072");

		public static readonly Guid ResourceNumber4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400073");

		public static readonly Guid ResourceNumber5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400074");

		public static readonly Guid ResourceDuration1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400075");

		public static readonly Guid ResourceDuration2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400076");

		public static readonly Guid ResourceDuration3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400077");

		public static readonly Guid ResourceCost1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40007b");

		public static readonly Guid ResourceCost2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40007c");

		public static readonly Guid ResourceCost3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40007d");

		public static readonly Guid ResourceFlag10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40007e");

		public static readonly Guid ResourceFlag1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40007f");

		public static readonly Guid ResourceFlag2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400080");

		public static readonly Guid ResourceFlag3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400081");

		public static readonly Guid ResourceFlag4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400082");

		public static readonly Guid ResourceFlag5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400083");

		public static readonly Guid ResourceFlag6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400084");

		public static readonly Guid ResourceFlag7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400085");

		public static readonly Guid ResourceFlag8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400086");

		public static readonly Guid ResourceFlag9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400087");

		public static readonly Guid ResourceCost4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000a6");

		public static readonly Guid ResourceCost5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000a7");

		public static readonly Guid ResourceCost6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000a8");

		public static readonly Guid ResourceCost7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000a9");

		public static readonly Guid ResourceCost8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000aa");

		public static readonly Guid ResourceCost9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ab");

		public static readonly Guid ResourceCost10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ac");

		public static readonly Guid ResourceDate1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ad");

		public static readonly Guid ResourceDate2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ae");

		public static readonly Guid ResourceDate3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000af");

		public static readonly Guid ResourceDate4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b0");

		public static readonly Guid ResourceDate5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b1");

		public static readonly Guid ResourceDate6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b2");

		public static readonly Guid ResourceDate7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b3");

		public static readonly Guid ResourceDate8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b4");

		public static readonly Guid ResourceDate9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b5");

		public static readonly Guid ResourceDate10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b6");

		public static readonly Guid ResourceDuration4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b7");

		public static readonly Guid ResourceDuration5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b8");

		public static readonly Guid ResourceDuration6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b9");

		public static readonly Guid ResourceDuration7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ba");

		public static readonly Guid ResourceDuration8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000bb");

		public static readonly Guid ResourceDuration9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000bc");

		public static readonly Guid ResourceDuration10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000bd");

		public static readonly Guid ResourceFinish6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000be");

		public static readonly Guid ResourceFinish7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000bf");

		public static readonly Guid ResourceFinish8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c0");

		public static readonly Guid ResourceFinish9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c1");

		public static readonly Guid ResourceFinish10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c2");

		public static readonly Guid ResourceFlag11 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c3");

		public static readonly Guid ResourceFlag12 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c4");

		public static readonly Guid ResourceFlag13 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c5");

		public static readonly Guid ResourceFlag14 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c6");

		public static readonly Guid ResourceFlag15 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c7");

		public static readonly Guid ResourceFlag16 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c8");

		public static readonly Guid ResourceFlag17 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c9");

		public static readonly Guid ResourceFlag18 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ca");

		public static readonly Guid ResourceFlag19 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000cb");

		public static readonly Guid ResourceFlag20 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000cc");

		public static readonly Guid ResourceNumber6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000cd");

		public static readonly Guid ResourceNumber7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ce");

		public static readonly Guid ResourceNumber8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000cf");

		public static readonly Guid ResourceNumber9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d0");

		public static readonly Guid ResourceNumber10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d1");

		public static readonly Guid ResourceNumber11 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d2");

		public static readonly Guid ResourceNumber12 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d3");

		public static readonly Guid ResourceNumber13 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d4");

		public static readonly Guid ResourceNumber14 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d5");

		public static readonly Guid ResourceNumber15 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d6");

		public static readonly Guid ResourceNumber16 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d7");

		public static readonly Guid ResourceNumber17 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d8");

		public static readonly Guid ResourceNumber18 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d9");

		public static readonly Guid ResourceNumber19 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000da");

		public static readonly Guid ResourceNumber20 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000db");

		public static readonly Guid ResourceStart6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000dc");

		public static readonly Guid ResourceStart7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000dd");

		public static readonly Guid ResourceStart8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000de");

		public static readonly Guid ResourceStart9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000df");

		public static readonly Guid ResourceStart10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e0");

		public static readonly Guid ResourceText11 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e1");

		public static readonly Guid ResourceText12 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e2");

		public static readonly Guid ResourceText13 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e3");

		public static readonly Guid ResourceText14 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e4");

		public static readonly Guid ResourceText15 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e5");

		public static readonly Guid ResourceText16 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e6");

		public static readonly Guid ResourceText17 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e7");

		public static readonly Guid ResourceText18 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e8");

		public static readonly Guid ResourceText19 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e9");

		public static readonly Guid ResourceText20 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ea");

		public static readonly Guid ResourceText21 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000eb");

		public static readonly Guid ResourceText22 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ec");

		public static readonly Guid ResourceText23 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ed");

		public static readonly Guid ResourceText24 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ee");

		public static readonly Guid ResourceText25 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ef");

		public static readonly Guid ResourceText26 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000f0");

		public static readonly Guid ResourceText27 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000f1");

		public static readonly Guid ResourceText28 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000f2");

		public static readonly Guid ResourceText29 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000f3");

		public static readonly Guid ResourceText30 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000f4");

		public static readonly Guid ResourceOutlineCode1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400116");

		public static readonly Guid ResourceOutlineCode2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400118");

		public static readonly Guid ResourceOutlineCode3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40011a");

		public static readonly Guid ResourceOutlineCode4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40011c");

		public static readonly Guid ResourceOutlineCode5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40011e");

		public static readonly Guid ResourceOutlineCode6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400120");

		public static readonly Guid ResourceOutlineCode7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400122");

		public static readonly Guid ResourceOutlineCode8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400124");

		public static readonly Guid ResourceOutlineCode9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400126");

		public static readonly Guid ResourceOutlineCode10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400128");

		public static readonly Guid AssignmentText1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400058");

		public static readonly Guid AssignmentText2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400059");

		public static readonly Guid AssignmentText3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40005a");

		public static readonly Guid AssignmentText4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40005b");

		public static readonly Guid AssignmentText5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40005c");

		public static readonly Guid AssignmentText6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40005d");

		public static readonly Guid AssignmentText7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40005e");

		public static readonly Guid AssignmentText8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40005f");

		public static readonly Guid AssignmentText9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400060");

		public static readonly Guid AssignmentText10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400061");

		public static readonly Guid AssignmentStart1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400062");

		public static readonly Guid AssignmentStart2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400063");

		public static readonly Guid AssignmentStart3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400064");

		public static readonly Guid AssignmentStart4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400065");

		public static readonly Guid AssignmentStart5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400066");

		public static readonly Guid AssignmentFinish1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400067");

		public static readonly Guid AssignmentFinish2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400068");

		public static readonly Guid AssignmentFinish3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400069");

		public static readonly Guid AssignmentFinish4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40006a");

		public static readonly Guid AssignmentFinish5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40006b");

		public static readonly Guid AssignmentNumber1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40006c");

		public static readonly Guid AssignmentNumber2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40006d");

		public static readonly Guid AssignmentNumber3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40006e");

		public static readonly Guid AssignmentNumber4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40006f");

		public static readonly Guid AssignmentNumber5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400070");

		public static readonly Guid AssignmentDuration1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400071");

		public static readonly Guid AssignmentDuration2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400072");

		public static readonly Guid AssignmentDuration3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400073");

		public static readonly Guid AssignmentCost1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400077");

		public static readonly Guid AssignmentCost2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400078");

		public static readonly Guid AssignmentCost3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400079");

		public static readonly Guid AssignmentFlag10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40007a");

		public static readonly Guid AssignmentFlag1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40007b");

		public static readonly Guid AssignmentFlag2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40007c");

		public static readonly Guid AssignmentFlag3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40007d");

		public static readonly Guid AssignmentFlag4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40007e");

		public static readonly Guid AssignmentFlag5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40007f");

		public static readonly Guid AssignmentFlag6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400080");

		public static readonly Guid AssignmentFlag7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400081");

		public static readonly Guid AssignmentFlag8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400082");

		public static readonly Guid AssignmentFlag9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400083");

		public static readonly Guid AssignmentCost4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40009f");

		public static readonly Guid AssignmentCost5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a0");

		public static readonly Guid AssignmentCost6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a1");

		public static readonly Guid AssignmentCost7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a2");

		public static readonly Guid AssignmentCost8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a3");

		public static readonly Guid AssignmentCost9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a4");

		public static readonly Guid AssignmentCost10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a5");

		public static readonly Guid AssignmentDate1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a6");

		public static readonly Guid AssignmentDate2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a7");

		public static readonly Guid AssignmentDate3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a8");

		public static readonly Guid AssignmentDate4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a9");

		public static readonly Guid AssignmentDate5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000aa");

		public static readonly Guid AssignmentDate6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ab");

		public static readonly Guid AssignmentDate7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ac");

		public static readonly Guid AssignmentDate8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ad");

		public static readonly Guid AssignmentDate9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ae");

		public static readonly Guid AssignmentDate10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000af");

		public static readonly Guid AssignmentDuration4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b0");

		public static readonly Guid AssignmentDuration5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b1");

		public static readonly Guid AssignmentDuration6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b2");

		public static readonly Guid AssignmentDuration7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b3");

		public static readonly Guid AssignmentDuration8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b4");

		public static readonly Guid AssignmentDuration9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b5");

		public static readonly Guid AssignmentDuration10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b6");

		public static readonly Guid AssignmentFinish6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b7");

		public static readonly Guid AssignmentFinish7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b8");

		public static readonly Guid AssignmentFinish8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b9");

		public static readonly Guid AssignmentFinish9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ba");

		public static readonly Guid AssignmentFinish10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000bb");

		public static readonly Guid AssignmentFlag11 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000bc");

		public static readonly Guid AssignmentFlag12 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000bd");

		public static readonly Guid AssignmentFlag13 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000be");

		public static readonly Guid AssignmentFlag14 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000bf");

		public static readonly Guid AssignmentFlag15 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c0");

		public static readonly Guid AssignmentFlag16 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c1");

		public static readonly Guid AssignmentFlag17 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c2");

		public static readonly Guid AssignmentFlag18 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c3");

		public static readonly Guid AssignmentFlag19 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c4");

		public static readonly Guid AssignmentFlag20 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c5");

		public static readonly Guid AssignmentNumber6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c6");

		public static readonly Guid AssignmentNumber7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c7");

		public static readonly Guid AssignmentNumber8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c8");

		public static readonly Guid AssignmentNumber9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c9");

		public static readonly Guid AssignmentNumber10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ca");

		public static readonly Guid AssignmentNumber11 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000cb");

		public static readonly Guid AssignmentNumber12 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000cc");

		public static readonly Guid AssignmentNumber13 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000cd");

		public static readonly Guid AssignmentNumber14 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ce");

		public static readonly Guid AssignmentNumber15 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000cf");

		public static readonly Guid AssignmentNumber16 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d0");

		public static readonly Guid AssignmentNumber17 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d1");

		public static readonly Guid AssignmentNumber18 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d2");

		public static readonly Guid AssignmentNumber19 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d3");

		public static readonly Guid AssignmentNumber20 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d4");

		public static readonly Guid AssignmentStart6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d5");

		public static readonly Guid AssignmentStart7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d6");

		public static readonly Guid AssignmentStart8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d7");

		public static readonly Guid AssignmentStart9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d8");

		public static readonly Guid AssignmentStart10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d9");

		public static readonly Guid AssignmentText11 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000da");

		public static readonly Guid AssignmentText12 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000db");

		public static readonly Guid AssignmentText13 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000dc");

		public static readonly Guid AssignmentText14 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000dd");

		public static readonly Guid AssignmentText15 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000de");

		public static readonly Guid AssignmentText16 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000df");

		public static readonly Guid AssignmentText17 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e0");

		public static readonly Guid AssignmentText18 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e1");

		public static readonly Guid AssignmentText19 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e2");

		public static readonly Guid AssignmentText20 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e3");

		public static readonly Guid AssignmentText21 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e4");

		public static readonly Guid AssignmentText22 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e5");

		public static readonly Guid AssignmentText23 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e6");

		public static readonly Guid AssignmentText24 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e7");

		public static readonly Guid AssignmentText25 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e8");

		public static readonly Guid AssignmentText26 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e9");

		public static readonly Guid AssignmentText27 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ea");

		public static readonly Guid AssignmentText28 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000eb");

		public static readonly Guid AssignmentText29 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ec");

		public static readonly Guid AssignmentText30 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ed");

		public static readonly Guid TaskAssignmentDate1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404000");

		public static readonly Guid TaskAssignmentDate2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404001");

		public static readonly Guid TaskAssignmentDate3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404002");

		public static readonly Guid TaskAssignmentDate4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404003");

		public static readonly Guid TaskAssignmentDate5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404004");

		public static readonly Guid TaskAssignmentDate6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404005");

		public static readonly Guid TaskAssignmentDate7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404006");

		public static readonly Guid TaskAssignmentDate8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404007");

		public static readonly Guid TaskAssignmentDate9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404008");

		public static readonly Guid TaskAssignmentDate10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404009");

		public static readonly Guid TaskAssignmentFlag1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40400a");

		public static readonly Guid TaskAssignmentFlag2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40400b");

		public static readonly Guid TaskAssignmentFlag3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40400c");

		public static readonly Guid TaskAssignmentFlag4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40400d");

		public static readonly Guid TaskAssignmentFlag5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40400e");

		public static readonly Guid TaskAssignmentFlag6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40400f");

		public static readonly Guid TaskAssignmentFlag7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404010");

		public static readonly Guid TaskAssignmentFlag8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404011");

		public static readonly Guid TaskAssignmentFlag9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404012");

		public static readonly Guid TaskAssignmentFlag10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404013");

		public static readonly Guid TaskAssignmentFlag11 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404014");

		public static readonly Guid TaskAssignmentFlag12 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404015");

		public static readonly Guid TaskAssignmentFlag13 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404016");

		public static readonly Guid TaskAssignmentFlag14 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404017");

		public static readonly Guid TaskAssignmentFlag15 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404018");

		public static readonly Guid TaskAssignmentFlag16 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404019");

		public static readonly Guid TaskAssignmentFlag17 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40401a");

		public static readonly Guid TaskAssignmentFlag18 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40401b");

		public static readonly Guid TaskAssignmentFlag19 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40401c");

		public static readonly Guid TaskAssignmentFlag20 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40401d");

		public static readonly Guid TaskAssignmentCost1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40401e");

		public static readonly Guid TaskAssignmentCost2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40401f");

		public static readonly Guid TaskAssignmentCost3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404020");

		public static readonly Guid TaskAssignmentCost4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404021");

		public static readonly Guid TaskAssignmentCost5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404022");

		public static readonly Guid TaskAssignmentCost6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404023");

		public static readonly Guid TaskAssignmentCost7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404024");

		public static readonly Guid TaskAssignmentCost8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404025");

		public static readonly Guid TaskAssignmentCost9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404026");

		public static readonly Guid TaskAssignmentCost10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404027");

		public static readonly Guid TaskAssignmentDuration1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404028");

		public static readonly Guid TaskAssignmentDuration2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404029");

		public static readonly Guid TaskAssignmentDuration3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40402a");

		public static readonly Guid TaskAssignmentDuration4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40402b");

		public static readonly Guid TaskAssignmentDuration5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40402c");

		public static readonly Guid TaskAssignmentDuration6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40402d");

		public static readonly Guid TaskAssignmentDuration7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40402e");

		public static readonly Guid TaskAssignmentDuration8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40402f");

		public static readonly Guid TaskAssignmentDuration9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404030");

		public static readonly Guid TaskAssignmentDuration10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404031");

		public static readonly Guid TaskAssignmentFinish1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404032");

		public static readonly Guid TaskAssignmentFinish2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404033");

		public static readonly Guid TaskAssignmentFinish3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404034");

		public static readonly Guid TaskAssignmentFinish4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404035");

		public static readonly Guid TaskAssignmentFinish5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404036");

		public static readonly Guid TaskAssignmentFinish6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404037");

		public static readonly Guid TaskAssignmentFinish7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404038");

		public static readonly Guid TaskAssignmentFinish8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404039");

		public static readonly Guid TaskAssignmentFinish9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40403a");

		public static readonly Guid TaskAssignmentFinish10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40403b");

		public static readonly Guid TaskAssignmentNumber1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40403c");

		public static readonly Guid TaskAssignmentNumber2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40403d");

		public static readonly Guid TaskAssignmentNumber3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40403e");

		public static readonly Guid TaskAssignmentNumber4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40403f");

		public static readonly Guid TaskAssignmentNumber5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404040");

		public static readonly Guid TaskAssignmentNumber6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404041");

		public static readonly Guid TaskAssignmentNumber7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404042");

		public static readonly Guid TaskAssignmentNumber8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404043");

		public static readonly Guid TaskAssignmentNumber9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404044");

		public static readonly Guid TaskAssignmentNumber10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404045");

		public static readonly Guid TaskAssignmentNumber11 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404046");

		public static readonly Guid TaskAssignmentNumber12 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404047");

		public static readonly Guid TaskAssignmentNumber13 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404048");

		public static readonly Guid TaskAssignmentNumber14 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404049");

		public static readonly Guid TaskAssignmentNumber15 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40404a");

		public static readonly Guid TaskAssignmentNumber16 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40404b");

		public static readonly Guid TaskAssignmentNumber17 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40404c");

		public static readonly Guid TaskAssignmentNumber18 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40404d");

		public static readonly Guid TaskAssignmentNumber19 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40404e");

		public static readonly Guid TaskAssignmentNumber20 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40404f");

		public static readonly Guid TaskAssignmentOutlineCode1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404050");

		public static readonly Guid TaskAssignmentOutlineCode2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404051");

		public static readonly Guid TaskAssignmentOutlineCode3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404052");

		public static readonly Guid TaskAssignmentOutlineCode4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404053");

		public static readonly Guid TaskAssignmentOutlineCode5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404054");

		public static readonly Guid TaskAssignmentOutlineCode6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404055");

		public static readonly Guid TaskAssignmentOutlineCode7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404056");

		public static readonly Guid TaskAssignmentOutlineCode8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404057");

		public static readonly Guid TaskAssignmentOutlineCode9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404058");

		public static readonly Guid TaskAssignmentOutlineCode10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404059");

		public static readonly Guid TaskAssignmentStart1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40405a");

		public static readonly Guid TaskAssignmentStart2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40405b");

		public static readonly Guid TaskAssignmentStart3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40405c");

		public static readonly Guid TaskAssignmentStart4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40405d");

		public static readonly Guid TaskAssignmentStart5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40405e");

		public static readonly Guid TaskAssignmentStart6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40405f");

		public static readonly Guid TaskAssignmentStart7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404060");

		public static readonly Guid TaskAssignmentStart8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404061");

		public static readonly Guid TaskAssignmentStart9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404062");

		public static readonly Guid TaskAssignmentStart10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404063");

		public static readonly Guid TaskAssignmentText1 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404064");

		public static readonly Guid TaskAssignmentText2 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404065");

		public static readonly Guid TaskAssignmentText3 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404066");

		public static readonly Guid TaskAssignmentText4 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404067");

		public static readonly Guid TaskAssignmentText5 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404068");

		public static readonly Guid TaskAssignmentText6 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404069");

		public static readonly Guid TaskAssignmentText7 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40406a");

		public static readonly Guid TaskAssignmentText8 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40406b");

		public static readonly Guid TaskAssignmentText9 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40406c");

		public static readonly Guid TaskAssignmentText10 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40406d");

		public static readonly Guid TaskAssignmentText11 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40406e");

		public static readonly Guid TaskAssignmentText12 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40406f");

		public static readonly Guid TaskAssignmentText13 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404070");

		public static readonly Guid TaskAssignmentText14 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404071");

		public static readonly Guid TaskAssignmentText15 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404072");

		public static readonly Guid TaskAssignmentText16 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404073");

		public static readonly Guid TaskAssignmentText17 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404074");

		public static readonly Guid TaskAssignmentText18 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404075");

		public static readonly Guid TaskAssignmentText19 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404076");

		public static readonly Guid TaskAssignmentText20 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404077");

		public static readonly Guid TaskAssignmentText21 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404078");

		public static readonly Guid TaskAssignmentText22 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404079");

		public static readonly Guid TaskAssignmentText23 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40407a");

		public static readonly Guid TaskAssignmentText24 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40407b");

		public static readonly Guid TaskAssignmentText25 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40407c");

		public static readonly Guid TaskAssignmentText26 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40407d");

		public static readonly Guid TaskAssignmentText27 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40407e");

		public static readonly Guid TaskAssignmentText28 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40407f");

		public static readonly Guid TaskAssignmentText29 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404080");

		public static readonly Guid TaskAssignmentText30 = new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404081");
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	internal struct ViewTableUID
	{
		public static readonly Guid Task = new Guid("EBAD93E7-2149-410D-9A39-A8680738329D");

		public static readonly Guid Assn = new Guid("BED1FDB9-6D08-4197-8BC2-9B6D6AA1D1CA");

		public static readonly Guid Res = new Guid("C8C72436-F730-4443-B82B-52341ABFF84C");

		public static readonly Guid Proj = new Guid("CECFE271-6660-4ABE-97ED-208D3C71FC18");

		public static readonly Guid Engagement = new Guid("1CE7000B-9642-46BD-8941-42B8D7462592");
	}

	public static readonly StaticViewFieldData[] FieldsArray = new StaticViewFieldData[1783]
	{
		new StaticViewFieldData(new Guid("31F7871D-10E5-4A51-A13B-E4320B518306"), "TAssnStatus", "TAssnStatus", 21285, 47, ViewTableUID.Assn, 0, 0, 0, 0, -1, 0, 0, 0),
		new StaticViewFieldData(new Guid("AD46AA05-B91F-4D29-AC1D-D0F610601412"), "TPMAccept", "TPMAccept", 21287, 48, Guid.Empty, 0, 0, 0, 0, -1, 0, 0, 0),
		new StaticViewFieldData(new Guid("B079C67E-1FEC-495C-A988-7746B446B572"), "TaskConfirmed", "ASSN_IS_CONFIRMED", 21069, 17, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("EE2DA190-A892-4680-BECC-ACBB9481D487"), "TaskPredecessors", "Predecessors", 21192, 21, ViewTableUID.Task, 1, 0, 1, 0, -1, 0, 0, 0),
		new StaticViewFieldData(new Guid("3C977002-C678-485A-B41A-3610A4297E99"), "TaskResourceNames", "", 21203, 21, ViewTableUID.Task, 1, 0, 0, 0, -1, 0, 0, 0),
		new StaticViewFieldData(new Guid("12FE6875-EAC6-4296-8C8C-6C91CDE961FB"), "TaskStartSlack", "TASK_START_SLACK", 21206, 6, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("8D2B2E53-AC05-4291-B84A-FF97C44D4BEA"), "TaskSuccessors", "Successorids", 21220, 21, ViewTableUID.Task, 1, 0, 1, 0, -1, 0, 0, 0),
		new StaticViewFieldData(new Guid("9D0B7D19-715D-42A0-AA6A-5CCCE0239606"), "TaskTeamStatusPending", "ASSN_TEAM_STATUS_PENDING", 21222, 17, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("EF92386A-0ADD-4A12-9BE8-3B6BE1371811"), "TaskUpdateNeeded", "ASSN_UPDATE_NEEDED", 21254, 17, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("56EC0F25-31F9-4DA2-AB99-E89A8472E03A"), "TaskUniqueIDPredecessors", "LINK_PRED_UID", 21041, 21, ViewTableUID.Task, 0, 0, 0, 0, -1, 0, 0, 0),
		new StaticViewFieldData(new Guid("8C7ED915-9918-4679-A13D-37699046BB69"), "TaskUniqueIDSuccessors", "LINK_SUCC_UID", 21042, 21, ViewTableUID.Task, 0, 0, 0, 0, -1, 0, 0, 0),
		new StaticViewFieldData(new Guid("539EDE7D-DEFB-4BB3-8702-E69111ACA725"), "TaskWBSPredecessors", "", 21043, 21, ViewTableUID.Task, 1, 0, 0, 0, -1, 0, 0, 0),
		new StaticViewFieldData(new Guid("2734E19F-FA7A-4704-8357-1B256B7D6021"), "TaskWBSSuccessors", "", 21044, 21, ViewTableUID.Task, 1, 0, 0, 0, -1, 0, 0, 0),
		new StaticViewFieldData(new Guid("5043ACB0-55C6-482A-A873-CB44F0231A44"), "TaskDurationElapsed", "TASK_DURATION_IS_ELAPSED", 25063, 17, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("C6943DC6-26C9-463e-AE97-6CBF34DE9726"), "", "RES_NAMES", 21203, 21, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("A2099CCF-BFD3-40F9-9DE7-A593FE0CEC83"), "ProjectRevision", "PROP_REVISION", 20005, 21, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("F552478E-D806-4682-B836-31D78012BE8A"), "TManagerName", "TManagerName", 24186, 21, ViewTableUID.Task, 0, 0, 0, 0, -1, 0, 0, 0),
		new StaticViewFieldData(new Guid("2F4FE727-F20B-4352-9D47-9EB05FDD4755"), "", "TLeadName", 24188, 21, ViewTableUID.Task, 0, 0, 0, 0, -1, 0, 0, 0),
		new StaticViewFieldData(new Guid("D4D6C095-DE84-436C-934B-A999BAB8B1CF"), "TaskResourceGroup", "", 21029, 21, ViewTableUID.Task, 1, 0, 0, 0, -1, 0, 0, 0),
		new StaticViewFieldData(new Guid("1D715F05-5538-4BE6-A1D3-38C8AAEBF835"), "TaskResourcePhonetics", "", 21032, 21, ViewTableUID.Task, 1, 0, 0, 0, -1, 0, 0, 0),
		new StaticViewFieldData(new Guid("103F6448-BE82-43EF-8DC7-F4E79FF3EB85"), "TaskResponsePending", "", 21033, 17, ViewTableUID.Task, 1, 0, 0, 0, -1, 0, 0, 0),
		new StaticViewFieldData(new Guid("E8F1F636-1C2A-475C-8902-F76CC95785B8"), "TaskSubprojectFile", "", 21035, 21, ViewTableUID.Task, 0, 0, 0, 0, -1, 0, 0, 0),
		new StaticViewFieldData(new Guid("76B42BE5-D17A-43FC-8EDF-C54D6B928173"), "TaskCalendar", "TASK_CAL_NAME", 21039, 21, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("DCFE06EC-48EE-4FEA-8732-FCB2ED674EC6"), "AssignmentPeakUnits", "", 21260, 12, ViewTableUID.Assn, 0, 0, 0, 0, -1, 0, 0, 0),
		new StaticViewFieldData(new Guid("EB098CB2-B495-4C5A-A63B-5A7EB99BE9FB"), "AssignmentTaskSummaryName", "TASK_SUMMARY_NAME", 21264, 21, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("53BC80DB-1E7A-4AEB-9919-B606D5F07585"), "AssignmentTeamStatusPending", "ASSN_TEAM_STATUS_PENDING_SAVED", 21222, 17, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("582EAF09-5EDB-45B1-BAFF-CE155A50AE66"), "ResourceNotes", "RES_NOTES", 21023, 21, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceConfirmed, "ResourceConfirmed", "ASSN_IS_CONFIRMED", 21069, 17, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("C1327822-DBC0-49A2-81C9-63D7CF2742D2"), "ResourceTeamStatusPending", "ASSN_TEAM_STATUS_PENDING", 21222, 17, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("1C879313-2488-4913-92E1-E11D002186FC"), "ResourceUpdateNeeded", "ASSN_UPDATE_NEEDED", 21254, 17, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("8198F1C4-AB86-4294-ACBD-EED01412C800"), "ResourceResponsePending", "ASSN_RESPONSE_PENDING", 21033, 17, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("81F1C724-7835-4EBD-ACE3-7A35464D98D2"), "ResourceEnterpriseUniqueID", "", 26222, 15, ViewTableUID.Res, 0, 0, 0, 0, -1, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentUniqueID, "AssignmentUniqueID", "ASSN_UID", 21047, 24, ViewTableUID.Assn, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("00BDC0C0-FE7F-469E-82E7-802CD8637A69"), "Project", "PROJ_NAME", 21051, 21, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentOwnerName, "AssignmentOwnerName", "ASSN_OWNER_NAME", 26240, 21, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentStatusManagerName, "AssignmentStatusManagerName", "ASSN_STATUS_MANAGER_NAME", 26471, 21, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentUnits, "AssignmentUnits", "ASSN_UNITS", 21265, 12, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentUpdateNeeded, "AssignmentUpdateNeeded", "ASSN_UPDATE_NEEDED", 21254, 17, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentWork, "AssignmentWork", "ASSN_WORK", 21045, 8, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentWorkContour, "AssignmentWorkContour", "ASSN_WORK_CONTOUR", 21266, 14, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssingmentSendUpdateDate, "", "WASSN_SEND_UPDATE_DATE", 21284, 4, ViewTableUID.Assn, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentBookingType, "AssignmentBookingType", "ASSN_BOOKING_TYPE", 21286, 54, ViewTableUID.Assn, 0, 0, 1, 1, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentActCost, "AssignmentActualCost", "ASSN_ACT_COST", 21054, 9, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 1),
		new StaticViewFieldData(FieldUID.AssignmentActFinish, "AssignmentActualFinish", "ASSN_ACT_FINISH", 21056, 27, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("4C5A4CF4-AFC1-49A9-AC0D-BC8C178AC50B"), "AssignmentActualOvertimeCost", "ASSN_ACT_OVT_COST", 21057, 9, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 1),
		new StaticViewFieldData(new Guid("307642D9-B065-42DF-A618-203C05FA351E"), "AssignmentActualOvertimeWork", "ASSN_ACT_OVT_WORK", 21058, 8, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentActStart, "AssignmentActualStart", "ASSN_ACT_START", 21059, 4, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentActWork, "AssignmentActualWork", "ASSN_ACT_WORK", 21060, 8, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentACWP, "AssignmentACWP", "ASSN_ACWP", 21061, 9, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 3),
		new StaticViewFieldData(FieldUID.AssignmentBCWP, "AssignmentBCWP", "ASSN_BCWP", 21067, 9, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 3),
		new StaticViewFieldData(FieldUID.AssignmentBCWS, "AssignmentBCWS", "ASSN_BCWS", 21068, 9, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 3),
		new StaticViewFieldData(FieldUID.AssignmentCost, "AssignmentCost", "ASSN_COST", 21073, 9, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 1),
		new StaticViewFieldData(new Guid("D0EB857B-0572-4F10-9EE1-F4ECF719F4FB"), "AssignmentCostVariance", "ASSN_COST_VAR", 21074, 9, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("2948EAB3-45CE-4367-BCE2-D0F6B85E50B2"), "AssignmentCV", "ASSN_CV", 21087, 9, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("F2C83380-2FE5-4A7B-9FE2-A07BF1B66EA6"), "CostRateTableNumeric", "ASSN_COST_RATE_TABLE", 21258, 15, ViewTableUID.Assn, 0, 0, 0, 0, 0, 0, 0, 1),
		new StaticViewFieldData(new Guid("93290A52-7FD9-4469-A6C6-A4BEE6395609"), "CostRateTable", "ASSN_COST_RATE_TABLE", 21258, 61, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 1),
		new StaticViewFieldData(FieldUID.AssignmentDelay, "AssignmentDelay", "ASSN_DELAY", 21259, 6, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentFinish, "AssignmentFinish", "ASSN_FINISH_DATE", 21015, 27, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("47B60EFE-85E6-460B-8291-0378C8F8E932"), "AssignmentFinishVariance", "ASSN_FINISH_VAR", 21114, 6, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("3391DC31-9FFA-4BA0-9D44-916783709350"), "AssignmentHyperlink", "ASSN_HYPERLINK_FRIENDLY_NAME", 21148, 30, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("B77C9F0B-8B79-4EDF-B002-6203EF90CE7F"), "AssignmentHyperlinkAddress", "ASSN_HYPERLINK_ADDRESS", 21149, 32, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("38D5CBE6-97B0-4744-9FEE-06A64A8AA9AC"), "AssignmentHyperlinkHref", "AssignmentHyperlinkHref", 21150, 33, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("C53D555C-3FB0-46AE-B090-790E26358B8B"), "AssignmentLevelingDelay", "ASSN_LEVELING_DELAY", 21153, 6, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("ABE5DC62-E670-4475-B05B-7BDAF40E9CDA"), "AssignmentLinkedFields", "ASSN_HAS_LINKED_FIELDS", 21154, 17, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("78CA6F53-A841-4C72-9151-4EF06AE1D0EF"), "AssignmentNotes", "ASSN_NOTES", 21023, 21, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("9FEEEB2E-E6BE-4B74-A8E2-7283E32C4138"), "AssignmentOverallocated", "ASSN_IS_OVERALLOCATED", 21189, 17, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("169D0EDF-FDBB-4CB6-A950-4C6EF217FDC3"), "AssignmentOvertimeCost", "ASSN_OVT_COST", 21190, 9, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 1),
		new StaticViewFieldData(new Guid("07668BD5-1B57-4841-9EDF-0CBBD473086A"), "AssignmentOvertimeWork", "ASSN_OVT_WORK", 21191, 8, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("B2B15065-2415-43FD-9F83-AC7E52C2DCB2"), "AssignmentRegularWork", "ASSN_REG_WORK", 21197, 8, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentRemCost, "AssignmentRemainingCost", "ASSN_REM_COST", 21198, 9, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 1),
		new StaticViewFieldData(new Guid("1B9D9517-28D8-4AD6-8E3A-766ED5164C10"), "AssignmentRemainingOvertimeCost", "ASSN_REM_OVT_COST", 21200, 9, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 1),
		new StaticViewFieldData(new Guid("993B8DEC-0550-41D7-8A82-9B41C3730449"), "AssignmentRemainingOvertimeWork", "ASSN_REM_OVT_WORK", 21201, 8, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentRemWork, "AssignmentRemainingWork", "ASSN_REM_WORK", 21028, 8, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("F39791B4-88A3-453F-BC2D-EA7736543CB0"), "AssignmentResourceID", "RES_UID", 21261, 24, ViewTableUID.Assn, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentResName, "AssignmentResourceName", "RES_NAME", 21050, 21, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("05D24440-1598-41BB-8099-3F3A75A3CA45"), "AssignmentResponsePending", "ASSN_RESPONSE_PENDING", 21033, 17, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentStartDate, "AssignmentStart", "ASSN_START_DATE", 21034, 4, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("CB32D4DD-841A-44FC-A824-1D746FB2076C"), "AssignmentStartVariance", "ASSN_START_VAR", 21207, 6, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("F76F333A-2457-4C1C-A9E7-D2390DC47014"), "AssignmentSV", "ASSN_SV", 21221, 9, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("2B941172-B9EB-4547-A53B-D7A8786D2F1B"), "AssignmentTaskID", "TASK_ID", 21263, 24, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentVAC, "AssignmentVAC", "ASSN_VAC", 21255, 9, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 3),
		new StaticViewFieldData(FieldUID.AssignmentWorkVariance, "AssignmentWorkVariance", "ASSN_WORK_VAR", 21257, 8, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentTaskName, "AssignmentTaskName", "TASK_NAME", 21022, 21, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentBudgetWork, "AssignmentBudgetWork", "ASSN_BUDGET_WORK", 23291, 8, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentBudgetCost, "AssignmentBudgetCost", "ASSN_BUDGET_COST", 23290, 9, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 1),
		new StaticViewFieldData(FieldUID.AssignmentResBookingType, "AssignmentResBookingType", "RES_BOOKING_TYPE", 21286, 54, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentResGenericType, "AssignmentResGenericType", "ResourceIsGeneric", 26111, 17, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentResGroup, "AssignmentResGroup", "RES_GROUP", 21275, 21, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentResMaterialLabel, "AssignmentResMaterialLabel", "RES_MATERIAL_LABEL", 21277, 21, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentResType, "AssignmentResType", "RES_TYPE", 21262, 43, ViewTableUID.Assn, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("99C6B815-5BE4-4c62-9388-6DF6FA6CAC34"), "AssignmentResTypeName", "RES_TYPE", 21262, 43, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentProcessStatus, "AssignmentProcessStatus", "AssignmentProcessStatus", 26320, 21, ViewTableUID.Assn, 0, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceEmailAddress, "ResourceEmailAddress", "WRES_EMAIL", 21274, 21, ViewTableUID.Res, 1, 0, 0, 1, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourceFinish, "ResourceFinish", "RES_ASSN_FINISH", 21015, 4, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceType, "ResourceType", "CORE_RES_TYPE", 21040, 63, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourceUniqueID, "ResourceUniqueID", "RES_UID", 21047, 21, ViewTableUID.Res, 0, 0, 0, 1, 0, 0, 1, 0),
		new StaticViewFieldData(new Guid("F1317C4D-F1DE-422d-BD41-3443FC701329"), "ResourceWPUniqueID", "RES_WINPROJ_UNIQUE_ID", 21047, 24, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("1C6F2835-17C5-4E5A-8726-7A41DF1CAE61"), "Project", "PROJ_NAME", 21051, 21, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceActualCost, "ResourceActualCost", "RES_ACT_COST", 21054, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 1),
		new StaticViewFieldData(FieldUID.ResourceActualOvertimeCost, "ResourceActualOvertimeCost", "RES_ACT_OVT_COST", 21057, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 1),
		new StaticViewFieldData(FieldUID.ResourceActualOvertimeWork, "ResourceActualOvertimeWork", "RES_ACT_OVT_WORK", 21058, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceActualWork, "ResourceActualWork", "RES_ACT_WORK", 21060, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceACWP, "ResourceACWP", "RES_ACWP", 21061, 9, ViewTableUID.Res, 1, 0, 1, 0, 0, 0, 0, 3),
		new StaticViewFieldData(FieldUID.ResourceBCWP, "ResourceBCWP", "RES_BCWP", 21067, 9, ViewTableUID.Res, 1, 0, 1, 0, 0, 0, 0, 3),
		new StaticViewFieldData(FieldUID.ResourceBCWS, "ResourceBCWS", "RES_BCWS", 21068, 9, ViewTableUID.Res, 1, 0, 1, 0, 0, 0, 0, 3),
		new StaticViewFieldData(FieldUID.ResourceCost, "ResourceCost", "RES_COST", 21073, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 1),
		new StaticViewFieldData(FieldUID.ResourceCostVariance, "ResourceCostVariance", "RES_COST_VAR", 21074, 9, ViewTableUID.Res, 1, 0, 1, 0, 0, 0, 0, 3),
		new StaticViewFieldData(FieldUID.ResourceCV, "ResourceCV", "RES_CV", 21087, 9, ViewTableUID.Res, 1, 0, 1, 0, 0, 0, 0, 3),
		new StaticViewFieldData(FieldUID.ResourceLinkedFields, "ResourceLinkedFields", "RES_HAS_LINKED_FIELDS", 21154, 17, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceObjects, "ResourceObjects", "RES_NUM_OBJECTS", 21177, 17, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceOverallocated, "ResourceOverallocated", "RES_IS_OVERALLOCATED", 21189, 17, ViewTableUID.Res, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceOvertimeCost, "ResourceOvertimeCost", "RES_OVT_COST", 21190, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 1),
		new StaticViewFieldData(FieldUID.ResourceOvertimeWork, "ResourceOvertimeWork", "RES_OVT_WORK", 21191, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourcePercentWorkComplete, "ResourcePercentWorkComplete", "RES_PCT_WORK_COMPLETE", 21002, 5, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourcePeak, "ResourcePeakUnits", "RES_PEAK", 21260, 12, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("83A64FA4-AE71-430E-86A2-1C2FC8492705"), "ResourceRegularWork", "RES_REG_WORK", 21197, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceRemCost, "ResourceRemainingCost", "RES_REM_COST", 21198, 9, ViewTableUID.Res, 1, 0, 1, 0, 0, 0, 0, 1),
		new StaticViewFieldData(new Guid("57103FFE-F1C2-49B1-82E7-E3244C8D6F12"), "ResourceRemainingOvertimeCost", "RES_REM_OVT_COST", 21200, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 1),
		new StaticViewFieldData(new Guid("05C6A2AE-E4AD-4852-A2E7-72979A642978"), "ResourceRemainingOvertimeWork", "RES_REM_OVT_WORK", 21201, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceRemWork, "ResourceRemainingWork", "RES_REM_WORK", 21028, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceCheckedOut, "RES_CHECKEDOUT", "RES_CHECKEDOUT", 26223, 17, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourceModifiedDate, "MOD_DATE", "MOD_DATE", 26225, 66, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourceActive, "WRES_IS_ENABLED", "RES_IS_ACTIVE", 26227, 17, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 1, 0),
		new StaticViewFieldData(new Guid("A8CF337C-9858-43ED-B1B0-9E92FA421FC9"), "ResourceSV", "RES_SV", 21221, 9, ViewTableUID.Res, 1, 0, 1, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("8ACDFFEF-58DD-4F86-A5B4-B2692C5E5BFF"), "ResourceVAC", "RES_VAC", 21255, 9, ViewTableUID.Res, 1, 0, 1, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("EA280C0E-BBDC-4B16-B224-CEB041554A31"), "ResourceWorkVariance", "RES_WORK_VAR", 21257, 8, ViewTableUID.Res, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceAccrueAt, "ResourceAccrueAt", "RES_ACCRUE_AT", 21267, 13, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 1, 1),
		new StaticViewFieldData(FieldUID.ResourceCanLevel, "ResourceCanLevel", "RES_CAN_LEVEL", 21271, 17, ViewTableUID.Res, 1, 0, 0, 1, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourceCode, "ResourceCode", "RES_CODE", 21272, 21, ViewTableUID.Res, 1, 0, 0, 1, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourceCostCenter, "ResourceCostCenter", "RES_COST_CENTER", 21292, 21, ViewTableUID.Res, 1, 0, 0, 1, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourceBookingType, "ResourceBookingType", "RES_BOOKING_TYPE", 26238, 54, ViewTableUID.Res, 1, 0, 1, 0, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourceGeneric, "ResourceEnterpriseGeneric", "ResourceIsGeneric", 26111, 17, ViewTableUID.Res, 1, 0, 0, 1, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourceGroup, "ResourceGroup", "RES_GROUP", 21275, 21, ViewTableUID.Res, 1, 0, 0, 1, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourceHyperlink, "ResourceHyperlink", "RES_HYPERLINK_FRIENDLY_NAME", 21148, 30, ViewTableUID.Res, 1, 0, 1, 1, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourceHyperlinkAddress, "ResourceHyperlinkAddress", "RES_HYPERLINK_ADDRESS", 21149, 32, ViewTableUID.Res, 1, 0, 1, 1, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourceHyperlinkHref, "ResourceHyperlinkHref", "RES_HYPERLINK_HREF", 21150, 33, ViewTableUID.Res, 1, 0, 0, 1, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourceInitials, "ResourceInitials", "RES_INITIALS", 21276, 21, ViewTableUID.Res, 1, 0, 0, 1, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourceMaterialLabel, "ResourceMaterialLabel", "RES_MATERIAL_LABEL", 21277, 21, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourceName, "ResourceName", "RES_NAME", 21050, 21, ViewTableUID.Res, 1, 0, 0, 1, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourceNTAccount, "ResourceNTAccount", "WRES_ACCOUNT", 21279, 21, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourcePhonetics, "ResourcePhonetics", "RES_PHONETICS", 21281, 21, ViewTableUID.Res, 1, 0, 0, 1, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourceStart, "ResourceStart", "RES_ASSN_START", 21034, 4, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceWork, "ResourceWork", "RES_WORK", 21045, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("EE9F0704-E547-4AD3-A717-DB4538F9693B"), "ResourceID", "RES_ID", 21046, 24, ViewTableUID.Res, 0, 0, 1, 1, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourceIsTeam, "ResourceIsTeam", "RES_IS_TEAM", 21294, 17, ViewTableUID.Res, 0, 0, 0, 1, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourceMaxUnits, "ResourceMaxUnits", "RES_MAX_UNITS", 21278, 12, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourceCostPerUse, "ResourceCostPerUse", "RES_COST_PER_USE", 21273, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 1, 1),
		new StaticViewFieldData(FieldUID.ResourceStandardRate, "ResourceStandardRate", "RES_STD_RATE", 21282, 11, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 1, 1),
		new StaticViewFieldData(FieldUID.ResourceOvertimeRate, "ResourceOvertimeRate", "RES_OVT_RATE", 21280, 11, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 1, 1),
		new StaticViewFieldData(FieldUID.ResourceEarlistAvailable, "ResourceEarliestAvailable", "RES_HIRE_DATE", 21295, 4, ViewTableUID.Res, 1, 0, 0, 1, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourceLatestAvailable, "ResourceLatestAvailable", "RES_TERMINATION_DATE", 21296, 4, ViewTableUID.Res, 1, 0, 0, 1, 0, 0, 1, 0),
		new StaticViewFieldData(new Guid("E32CAF7A-71EE-4e9b-A961-393A244DD4DE"), "ResourceAvailableTo", "RES_AVAIL_TO", 22042, 4, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("F4DF579E-AB35-4f14-949F-B21CBCBEFEF4"), "ResourceAvailableFrom", "RES_AVAIL_FROM", 22041, 4, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceDefaultAssignmentOwner, "ResourceDefaultAssignmentOwner", "RES_DEF_ASSN_OWNER_NAME", 21297, 21, ViewTableUID.Res, 1, 0, 1, 1, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourceTimesheetManager, "ResourceTimesheetManager", "RES_TIMESHEET_MGR_NAME", 21298, 21, ViewTableUID.Res, 1, 0, 0, 1, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourceBudget, "ResourceBudget", "ResourceIsBudget", 21293, 17, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourceBudgetWork, "ResourceBudgetWork", "RES_BUDGET_WORK", 23291, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceBudgetCost, "ResourceBudgetCost", "RES_BUDGET_COST", 23290, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 1),
		new StaticViewFieldData(new Guid("D66DECC9-D830-4C59-AC15-C9F8C5588D9C"), "ResourceBaseCalendar", "BASE_CAL_NAME", 21270, 21, ViewTableUID.Res, 1, 0, 0, 1, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ExchangeSyncSyncTasks, "ResourceSyncTasks", "RES_EXCHANGE_SYNC", 26470, 16, ViewTableUID.Res, 1, 0, 0, 1, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ExchangeSyncSyncCalOOF, "ResourceCalendarOOFSync", "RES_CAL_OOF_EXCHANGE_SYNC", 26477, 16, ViewTableUID.Res, 1, 0, 0, 1, 0, 0, 1, 0),
		new StaticViewFieldData(FieldUID.ResourceRequiresEngagements, "ResourceRequiresEngagements", "RES_REQUIRES_ENGAGEMENTS", 26478, 16, ViewTableUID.Res, 0, 0, 0, 1, 0, 0, 1, 0),
		new StaticViewFieldData(new Guid("7F75E6CB-5942-4DFA-B255-2DAC319D0B74"), "ProjectAuthor", "PROJ_PROP_AUTHOR", 20000, 21, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("1844F282-EEDB-4E80-8F99-72631A463CCD"), "ProjectCategory", "PROJ_PROP_CATEGORY", 20001, 21, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("04DE85F1-6CC3-43C4-A83E-6E1E0120DF97"), "ProjectCompany", "PROJ_PROP_COMPANY", 20002, 21, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("5117E936-E976-4D94-82AD-564DE6BDF94A"), "ProjectKeywords", "PROJ_PROP_KEYWORDS", 20003, 21, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("3782DA59-46E2-4590-AA79-FDA9C75D28EB"), "ProjectManager", "PROJ_PROP_MANAGER", 20004, 21, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("5171F1EB-6F4C-42BF-9B24-2A67535B454B"), "ProjectSubject", "PROJ_PROP_SUBJECT", 20006, 21, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("D208755A-FA29-46EE-A6AB-990FB59D6DBE"), "", "PROJ_CHECKEDOUT", 24001, 17, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("F8FF56AF-C14E-4E68-9C2A-9A044C3D5A17"), "", "PROJ_CHECKOUTBY", 24189, 21, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("A8B0DBE7-832B-4AAD-804F-05E9E0228278"), "", "PROJ_LAST_SAVED", 24003, 66, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskResourceName, "", "RES_NAME", 24184, 21, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("F3974B58-A4A9-402B-B2BC-638344C3D4B7"), "", "PROJ_TYPE", 24185, 47, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("EF396DF9-D26A-4786-8B0D-1BD6E1AE54FA"), "", "PROJ_TYPE_NAME", 24185, 21, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("99995479-CA5D-456F-A0D6-F13668B62DC9"), "", "WPROJ_LAST_PUB", 24187, 66, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ProjectTotalDocuments, "", "PROJ_TOTAL_DOC_COUNT", 24190, 15, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ProjectActiveIssues, "", "PROJ_ACTIVE_ISSUE_COUNT", 24191, 15, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ProjectActiveRisks, "", "PROJ_ACTIVE_RISK_COUNT", 24192, 15, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("0CBC1BD2-A4F6-4777-84A8-66F20CD4AF19"), "ProjectUniqueID", "PROJ_UID", 25000, 21, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(ViewFieldUid.ResourcePlanExists, "ProjectResPlanExists", "RES_PLAN_EXISTS", 25251, 17, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.WorkflowName, "WorkflowName", "ENTERPRISE_PROJECT_TYPE_NAME", 25252, 21, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.WorkflowStageName, "WorkflowStageName", "STAGE_NAME", 25253, 21, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.WorkflowPhaseName, "WorkflowPhaseName", "PHASE_NAME", 25254, 21, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.OptimizerDecisionDate, "OptimizerDecisionDate", "OPTIMIZER_DECISION_DATE", 25258, 4, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.PlannerDecisionDate, "PlannerDecisionDate", "PLANNER_DECISION_DATE", 25260, 4, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.NewPlannedStartDate, "NewPlannedStartDate", "PLANNER_START_DATE", 25261, 4, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.NewPlannedEndDate, "NewPlannedEndDate", "PLANNER_END_DATE", 25262, 4, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.WorkflowStateName, "WorkflowStateName", "STAGE_STATUS", 25256, 59, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.OptimizerDecisionName, "OptimizerDecisionName", "OPTIMIZER_DECISION", 25257, 60, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.PlannerDecisionName, "PlannerDecisionName", "PLANNER_DECISION", 25259, 60, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.WorkflowOwner, "WorkflowOwner", "WORKFLOW_OWNER", 25266, 21, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.WorkflowInstanceUid, "WorkflowInstanceUid", "WORKFLOW_INSTANCE_UID", 25267, 21, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.WorkflowCreatedDate, "WorkflowCreatedDate", "WORKFLOW_CREATED_DATE", 25268, 4, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.WorkflowError, "WorkflowError", "WORKFLOW_ERROR", 25269, 21, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.WorkflowErrorResponseCode, "WorkflowErrorResponseCode", "WORKFLOW_ERROR_RESPONSE_CODE", 25270, 15, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.WorkflowSubmittedDate, "WorkflowSubmittedDate", "SUBMITTED_DATE", 25271, 4, ViewTableUID.Task, 0, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskDurationText, "TaskDurTxt", "TASK_DUR_TXT", 26473, 21, ViewTableUID.Task, 0, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskFinishText, "TaskFinishTxt", "TASK_FINISH_TXT", 26474, 21, ViewTableUID.Task, 0, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskStartText, "TaskStartTxt", "TASK_START_TXT", 26475, 21, ViewTableUID.Task, 0, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskMode, "", "TASK_IS_MANUAL", 26461, 58, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskPercentWorkComplete, "TaskPercentWorkComplete", "TASK_PCT_WORK_COMP", 21002, 5, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("84F61CC8-19C2-4103-9C05-3D1B8EF599C8"), "TaskEffortDriven", "TASK_IS_EFFORT_DRIVEN", 21013, 17, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("04C9F178-D0FE-4C09-BC37-D530D479D9A7"), "TaskExternalTask", "TASK_IS_EXTERNAL", 21014, 17, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskFinish, "TaskFinish", "TASK_FINISH_DATE", 21015, 27, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("185D1F16-10AB-4FE0-A178-983F03F3BCDF"), "TaskFinishSlack", "TASK_FINISH_SLACK", 21016, 6, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("BBD0D36A-70DF-4677-BD4E-76649411AFE4"), "TaskIgnoreResourceCalendar", "TASK_IGNORES_RES_CAL", 21019, 17, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("F6AF1D83-5C57-486C-A04E-23700033E99D"), "TaskLevelAssignments", "TASK_LEVELING_ADJUSTS_ASSN", 21020, 17, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("3261B388-D411-4EC0-8DA1-600815A76B6E"), "TaskLevelingCanSplit", "TASK_LEVELING_CAN_SPLIT", 21021, 17, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskName, "TaskName", "TASK_NAME", 21022, 21, ViewTableUID.Task, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("30070F3A-63E8-4F42-B5B7-BA8BEE8C2AF9"), "TaskNotes", "TASK_NOTES", 21023, 21, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("34F8EA5E-292F-440D-9D12-604EED56D73B"), "TaskOutlineLevel", "TASK_OUTLINE_LEVEL", 21024, 24, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskRemainingWork, "TaskRemainingWork", "TASK_REM_WORK", 21028, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskStart, "TaskStart", "TASK_START_DATE", 21034, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("5BF61826-3FFD-421D-BD54-015D269C21CD"), "TaskSummary", "TASK_IS_SUMMARY", 21038, 17, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("06C2E94E-638D-4409-9BA8-1F268B0FCCDC"), "TaskType", "TASK_TYPE", 21040, 29, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskWork, "TaskWork", "TASK_WORK", 21045, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskID, "TaskID", "TASK_ID", 21046, 24, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("4BA51040-4AA3-4AC4-9F08-CE8E2E22ABCF"), "TaskUniqueID", "TASK_WINPROJ_UNIQUE_ID", 21047, 24, ViewTableUID.Task, 0, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskProjectName, "", "PROJ_NAME", 21048, 21, ViewTableUID.Task, 0, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("428A8AE0-E3BD-4197-A66C-0FA746B8E55A"), "", "WASSN_COMMENTS", 21049, 21, ViewTableUID.Task, 0, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("191AA4B6-4AEC-463E-86E9-09C8B14A6055"), "TaskResourceName", "RES_NAME", 21050, 21, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("9DF41F77-7CD2-4CEA-B863-6017E61F79CC"), "Project", "PROJ_NAME", 21051, 21, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("D6A0D0B4-A834-4C2C-83A8-D08FE70EF32C"), "TaskAssignmentDelay", "AssignmentDelay", 21052, 6, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskPercentComplete, "TaskPercentComplete", "TASK_PCT_COMP", 21053, 5, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskActualCost, "TaskActualCost", "TASK_ACT_COST", 21054, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 1),
		new StaticViewFieldData(FieldUID.TaskActualDuration, "TaskActualDuration", "TASK_ACT_DUR", 21055, 6, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskActualFinish, "TaskActualFinish", "TASK_ACT_FINISH", 21056, 27, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskActualOvertimeCost, "TaskActualOvertimeCost", "TASK_ACT_OVT_COST", 21057, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 1),
		new StaticViewFieldData(FieldUID.TaskActualOvertimeWork, "TaskActualOvertimeWork", "TASK_ACT_OVT_WORK", 21058, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskActualStart, "TaskActualStart", "TASK_ACT_START", 21059, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskActualWork, "TaskActualWork", "TASK_ACT_WORK", 21060, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskACWP, "TaskACWP", "TASK_ACWP", 21061, 9, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 3),
		new StaticViewFieldData(FieldUID.TaskBCWP, "TaskBCWP", "TASK_BCWP", 21067, 9, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 3),
		new StaticViewFieldData(FieldUID.TaskBCWS, "TaskBCWS", "TASK_BCWS", 21068, 9, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 3),
		new StaticViewFieldData(FieldUID.TaskConstraintDate, "TaskConstraintDate", "TASK_CONSTRAINT_DATE", 21070, 4, ViewTableUID.Task, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskConstraintType, "TaskConstraintType", "TASK_CONSTRAINT_TYPE", 21071, 3, ViewTableUID.Task, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("F993A26E-220A-4C84-B589-AF0D2849528F"), "TaskContact", "TASK_CONTACT", 21072, 21, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskCost, "TaskCost", "TASK_COST", 21073, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 1),
		new StaticViewFieldData(FieldUID.TaskCostVariance, "TaskCostVariance", "TASK_COST_VAR", 21074, 9, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 3),
		new StaticViewFieldData(FieldUID.TaskCreated, "TaskCreated", "CREATED_DATE", 21085, 66, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskCritical, "TaskCritical", "TASK_IS_CRITICAL", 21086, 17, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskCV, "TaskCV", "TASK_CV", 21087, 9, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 3),
		new StaticViewFieldData(FieldUID.TaskDeadline, "TaskDeadline", "TASK_DEADLINE", 21098, 4, ViewTableUID.Task, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskDuration, "TaskDuration", "TASK_DUR", 21099, 6, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskDurationVariance, "TaskDurationVariance", "TASK_DUR_VAR", 21100, 6, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskEarlyFinish, "TaskEarlyFinish", "TASK_EARLY_FINISH", 21111, 27, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskEarlyStart, "TaskEarlyStart", "TASK_EARLY_START", 21112, 4, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskEstimated, "TaskEstimated", "TASK_DUR_IS_EST", 21113, 17, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskFinishVariance, "TaskFinishVariance", "TASK_FINISH_VAR", 21114, 6, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskFixedCost, "TaskFixedCost", "TASK_FIXED_COST", 21125, 9, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 1),
		new StaticViewFieldData(FieldUID.TaskFixedCostAccrual, "TaskFixedCostAccrual", "TASK_FIXED_COST_ACCRUAL", 21126, 13, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 1),
		new StaticViewFieldData(FieldUID.TaskFreeSlack, "TaskFreeSlack", "TASK_FREE_SLACK", 21147, 6, ViewTableUID.Task, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("0455E7F2-9160-470C-925A-1059ABC9D4C6"), "TaskHyperlink", "TASK_HYPERLINK_FRIENDLY_NAME", 21148, 30, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("573DF92A-CC79-485D-81F4-2469F4FB9574"), "TaskHyperlinkAddress", "TASK_HYPERLINK_ADDRESS", 21149, 32, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("F68E79FB-C128-4EAC-80D0-75F769240362"), "TaskHyperlinkHref", "TASK_HYPERLINK_HREF", 21150, 33, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskLateFinish, "TaskLateFinish", "TASK_LATE_FINISH", 21151, 27, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskLateStart, "TaskLateStart", "TASK_LATE_START", 21152, 57, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskLevelingDelay, "TaskLevelingDelay", "TASK_LEVELING_DELAY", 21153, 6, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskLinkedFields, "TaskLinkedFields", "TASK_HAS_LINKED_FIELDS", 21154, 17, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskMarked, "TaskMarked", "TASK_IS_MARKED", 21155, 17, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskMilestone, "TaskMilestone", "TASK_IS_MILESTONE", 21156, 17, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskOutlineNumber, "TaskOutlineNumber", "TASK_OUTLINE_NUM", 21188, 21, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskOverallocated, "TaskOverallocated", "TASK_IS_OVERALLOCATED", 21189, 17, ViewTableUID.Task, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskOvertimeCost, "TaskOvertimeCost", "TASK_OVT_COST", 21190, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 1),
		new StaticViewFieldData(FieldUID.TaskOvertimeWork, "TaskOvertimeWork", "TASK_OVT_WORK", 21191, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskPreleveledFinish, "TaskPreleveledFinish", "TASK_PRELEVELED_FINISH", 21193, 27, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskPreleveledStart, "TaskPreleveledStart", "TASK_PRELEVELED_START", 21194, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskPriority, "TaskPriority", "TASK_PRIORITY", 21195, 24, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskRecurring, "TaskRecurring", "TASK_IS_RECURRING", 21196, 17, ViewTableUID.Task, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskRegularWork, "TaskRegularWork", "TASK_REG_WORK", 21197, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskRemainingCost, "TaskRemainingCost", "TASK_REM_COST", 21198, 9, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 1),
		new StaticViewFieldData(FieldUID.TaskRemainingDuration, "TaskRemainingDuration", "TASK_REM_DUR", 21199, 6, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskRemainingOvertimeCost, "TaskRemainingOvertimeCost", "TASK_REM_OVT_COST", 21200, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 1),
		new StaticViewFieldData(FieldUID.TaskRemainingOvertimeWork, "TaskRemainingOvertimeWork", "TASK_REM_OVT_WORK", 21201, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskResume, "TaskResume", "TASK_RESUME_DATE", 21204, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskRollup, "TaskRollup", "TASK_IS_ROLLED_UP", 21205, 17, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskStartVariance, "TaskStartVariance", "TASK_START_VAR", 21207, 6, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskStop, "TaskStop", "TASK_STOP_DATE", 21218, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskSubprojectReadOnly, "TaskSubprojectReadOnly", "TASK_IS_READONLY_SUBPROJ", 21219, 17, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskSV, "TaskSV", "TASK_SV", 21221, 9, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 3),
		new StaticViewFieldData(FieldUID.TaskTotalSlack, "TaskTotalSlack", "TASK_TOTAL_SLACK", 21253, 6, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskVAC, "TaskVAC", "TASK_VAC", 21255, 9, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 3),
		new StaticViewFieldData(FieldUID.TaskWBS, "TaskWBS", "TASK_WBS", 21256, 21, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskWorkVariance, "TaskWorkVariance", "TASK_WORK_VAR", 21257, 8, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.AssignmentPercentComplete, "AssignmentPercentWorkComplete", "ASSN_PCT_WORK_COMPLETE", 21002, 5, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskPhysicalPercentComplete, "TaskPhysicalPercentComplete", "TASK_PHY_PCT_COMP", 21291, 5, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("A84F85D9-D071-445c-A0B5-46D2074CF1FE"), "TaskEarnedValueMethod", "TASK_EVMETHOD", 21290, 53, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("148F45F3-4174-4D85-9AF3-7BEE1808C2CD"), "TaskCPI", "TASK_CPI", 25061, 18, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 1),
		new StaticViewFieldData(new Guid("E1B65E05-1D09-456E-9AF6-D3CF72B44F87"), "TaskCVP", "TaskCVP", 25062, 5, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 1),
		new StaticViewFieldData(new Guid("8686A01B-455F-4DD4-9FD9-8986848B8086"), "TaskEAC", "TASK_EAC", 25244, 9, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("57E33F44-86B8-4457-B860-1DF9611943A2"), "TaskSPI", "TASK_SPI", 25245, 18, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 1),
		new StaticViewFieldData(new Guid("EE3AC02A-900F-46C1-B8A7-8077FE6DB1F6"), "TaskSVP", "TaskSVP", 25246, 5, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 1),
		new StaticViewFieldData(new Guid("ABF586C0-9796-4EAF-ACE9-677F845B789F"), "TaskTCPI", "TASK_TCPI", 25247, 18, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 1),
		new StaticViewFieldData(FieldUID.TaskBudgetWork, "TaskBudgetWork", "TASK_BUDGET_WORK", 23291, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 1),
		new StaticViewFieldData(FieldUID.TaskBudgetCost, "TaskBudgetCost", "TASK_BUDGET_COST", 23290, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 1),
		new StaticViewFieldData(FieldUID.TaskIsActive, "TaskIsActive", "TASK_IS_ACTIVE", 24193, 17, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ProjectMinutesPerDay, "MinutesPerDay", "PROJ_OPT_MINUTES_PER_DAY", 26467, 15, ViewTableUID.Proj, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ProjectName, "Project", "PROJ_NAME", 21051, 21, ViewTableUID.Proj, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("77D718B8-A1F4-485B-8DEC-1DA2B01C99DE"), "ProjectTitle", "PROJ_PROP_TITLE", 20007, 21, ViewTableUID.Proj, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ProjectCompany, "Company", "PROJ_PROP_COMPANY", 20002, 21, ViewTableUID.Proj, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ProjectManager, "Manager", "PROJ_PROP_MANAGER", 20004, 21, ViewTableUID.Proj, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ProjectProjectStart, "ProjectStart", "PROJ_INFO_START_DATE", 24205, 4, ViewTableUID.Proj, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ProjectProjectFinish, "ProjectFinish", "PROJ_INFO_FINISH_DATE", 24206, 27, ViewTableUID.Proj, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ProjectCreationDate, "CreationDate", "PROJ_CREATION_DATE", 24207, 4, ViewTableUID.Proj, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ProjectIdentifier, "", "PROJ_IDENTIFIER", 27000, 21, ViewTableUID.Proj, 0, 1, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ProjectLastUpdate, "LastUpdate", "PROJ_LAST_SAVED", 24208, 4, ViewTableUID.Proj, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ProjectSubject, "Subject", "PROJ_PROP_SUBJECT", 20006, 21, ViewTableUID.Proj, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ProjectAuthor, "Author", "PROJ_PROP_AUTHOR", 20000, 21, ViewTableUID.Proj, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ProjectKeywords, "Keywords", "PROJ_PROP_KEYWORDS", 20003, 21, ViewTableUID.Proj, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ProjectProjectCalendar, "ProjectCalendar", "PROJ_INFO_CAL_NAME", 24209, 21, ViewTableUID.Proj, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ProjectDefaultStartTime, "DefaultStartTime", "PROJ_OPT_DEF_START_TIME", 24210, 23, ViewTableUID.Proj, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ProjectMinutesPerWeek, "MinutesPerWeek", "PROJ_OPT_MINUTES_PER_WEEK", 24211, 15, ViewTableUID.Proj, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ProjectDefaultFinishTime, "DefaultFinishTime", "PROJ_OPT_DEF_FINISH_TIME", 24212, 23, ViewTableUID.Proj, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ProjectStatusDate, "StatusDate", "PROJ_INFO_STATUS_DATE", 24213, 4, ViewTableUID.Proj, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ProjectCategory, "Category", "PROJ_PROP_CATEGORY", 20001, 21, ViewTableUID.Proj, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ProjectCurrentDate, "CurrentDate", "PROJ_INFO_CURRENT_DATE", 24214, 4, ViewTableUID.Proj, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ProjectRevision, "Revision", "Revision", 20005, 15, ViewTableUID.Proj, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ProjectResourceCount, "ResourceCount", "NumberOfResources", 24215, 15, ViewTableUID.Proj, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ProjectTaskCount, "TaskCount", "TotalTasks", 24216, 15, ViewTableUID.Proj, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskObjects, "Objects", "TASK_NUM_OBJECTS", 21177, 15, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskHideBar, "HideBar", "TASK_BAR_IS_HIDDEN", 24221, 17, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskNegativeSlack, "NegativeSlack", "NegSlack", 24222, 6, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskCompleteThrough, "CompleteThrough", "PctCompleteDate", 24223, 4, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskIndicators, "Indicators", "IndicatorFlag", 24224, 36, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskHyperlinkSubAddress, "HyperlinkSubAddress", "TASK_HYPERLINK_SUB_ADDRESS", 24225, 31, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskAssignment, "Assignment", "IsAssign", 24226, 17, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskWorkContour, "WorkContour", "WorkContour", 21266, 14, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskAssignmentUnits, "", "AssignmentUnits", 24227, 9, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskCostRateTable, "CostRateTable", "AssignmentCostRateTable", 21258, 21, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskSummaryProgress, "SummaryProgress", "TASK_SUMMARY_PROGRESS_DATE", 24228, 0, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskGroupBySummary, "GroupBySummary", "GroupBySummary", 24229, 17, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskResourceType, "ResourceType", "ResourceType", 21262, 43, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskBaselineFixedCost, "BaselineFixedCost", "TB_BASE_FIXED_COST", 24230, 9, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskBaseline1FixedCost, "Baseline1FixedCost", "Reserved_Baseline1FixedCost", 24231, 9, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskBaseline2FixedCost, "Baseline2FixedCost", "Reserved_Baseline2FixedCost", 24232, 9, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskBaseline3FixedCost, "Baseline3FixedCost", "Reserved_Baseline3FixedCost", 24233, 9, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskBaseline4FixedCost, "Baseline4FixedCost", "Reserved_Baseline4FixedCost", 24234, 9, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskBaseline5FixedCost, "Baseline5FixedCost", "Reserved_Baseline5FixedCost", 24235, 9, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskCV_, "CV%", "TASK_CVP", 24236, 5, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskSV_, "SV%", "TASK_SVP", 24237, 5, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskStatus, "Status", "Status", 21285, 51, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskBaseline6FixedCost, "Baseline6FixedCost", "Reserved_Baseline6FixedCost", 24238, 9, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskBaseline7FixedCost, "Baseline7FixedCost", "Reserved_Baseline7FixedCost", 24239, 9, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskBaseline8FixedCost, "Baseline8FixedCost", "Reserved_Baseline8FixedCost", 24240, 9, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskBaseline9FixedCost, "Baseline9FixedCost", "Reserved_Baseline9FixedCost", 24241, 9, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskBaseline10FixedCost, "Baseline10FixedCost", "Reserved_Baseline10FixedCost", 24242, 9, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskRequest_Demand, "Request/Demand", "TASK_DEMAND_REQ", 24244, 0, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskStatusIndicator, "StatusIndicator", "StatusIndicator", 24245, 36, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskBookingType, "BookingType", "BookingType", 21286, 54, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskActualWorkProtected, "ActualWorkProtected", "TASK_ACT_WORK_PROT", 21288, 9, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskActualOvertimeWorkProtected, "ActualOvertimeWorkProtected", "TASK_ACT_OVT_WORK_PROT", 21289, 9, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskGUID, "GUID", "TASK_UID", 24246, 42, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskTaskCalendarGUID, "TaskCalendarGUID", "TASK_CAL_UID", 24247, 42, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskDeliverableGUID, "DeliverableGUID", "TASK_COMMITMENT_GUID", 24248, 42, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskLocked, "", "TASK_LOCKDOWN_BY_MANAGER", 26480, 17, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskDeliverableType, "DeliverableType", "TASK_COMMITMENT_TYPE", 24249, 15, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskPublish, "Publish", "IsPublished", 24250, 17, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskStatusManager, "StatusManager", "TASK_STATUS_MANAGER_NAME", 26468, 21, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskErrorMessage, "ErrorMessage", "ErrorMessage", 24251, 21, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskAssignmentOwner, "AssignmentOwner", "TASK_ASSN_OWNER_NAME", 26240, 21, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskBaselineFixedCostAccrual, "BaselineFixedCostAccrual", "TB_BASE_FIXED_COST_ACCRUAL", 24252, 13, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskBaseline1FixedCostAccrual, "Baseline1FixedCostAccrual", "Baseline1FixedCostAccrual", 24253, 13, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskBaseline2FixedCostAccrual, "Baseline2FixedCostAccrual", "Baseline2FixedCostAccrual", 24254, 13, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskBaseline3FixedCostAccrual, "Baseline3FixedCostAccrual", "Baseline3FixedCostAccrual", 24255, 13, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskBaseline4FixedCostAccrual, "Baseline4FixedCostAccrual", "Baseline4FixedCostAccrual", 24256, 13, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskBaseline5FixedCostAccrual, "Baseline5FixedCostAccrual", "Baseline5FixedCostAccrual", 24257, 13, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskBaseline6FixedCostAccrual, "Baseline6FixedCostAccrual", "Baseline6FixedCostAccrual", 24258, 13, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskBaseline7FixedCostAccrual, "Baseline7FixedCostAccrual", "Baseline7FixedCostAccrual", 24259, 13, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskBaseline8FixedCostAccrual, "Baseline8FixedCostAccrual", "Baseline8FixedCostAccrual", 24260, 13, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskBaseline9FixedCostAccrual, "Baseline9FixedCostAccrual", "Baseline9FixedCostAccrual", 24261, 13, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskBaseline10FixedCostAccrual, "Baseline10FixedCostAccrual", "Baseline10FixedCostAccrual", 24262, 13, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskPlaceholder, "Placeholder", "IsPlaceholder", 24264, 17, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskWarning, "Warning", "Warning", 24265, 17, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceAvailableFrom, "AvailableFrom", "RES_AVAIL_FROM", 21268, 4, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceAvailableTo, "AvailableTo", "RES_AVAIL_TO", 21269, 27, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceIndicators, "Indicators", "IndicatorFlag", 24267, 36, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceHyperlinkSubAddress, "HyperlinkSubAddress", "RES_HYPERLINK_SUB_ADDRESS", 24268, 31, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceAssignment, "Assignment", "IsAssign", 24269, 17, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceTaskSummaryName, "TaskSummaryName", "AssnContext", 21264, 21, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceWorkContour, "WorkContour", "WorkContour", 21266, 14, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceAssignmentDelay, "", "AssignmentDelay", 21052, 6, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceAssignmentUnits, "", "AssignmentUnits", 24270, 9, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceBaselineStart, "BaselineStart", "BaselineStart", 21065, 4, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceBaselineFinish, "BaselineFinish", "BaselineFinish", 21064, 27, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceLevelingDelay, "LevelingDelay", "AssignmentLevelingDelay", 21153, 6, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceCostRateTable, "CostRateTable", "AssignmentRateTable", 21258, 21, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceActualStart, "ActualStart", "AssignmentActualStart", 21059, 4, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceActualFinish, "ActualFinish", "AssignmentActualFinish", 21056, 27, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceWorkgroup, "Workgroup", "RES_WORKGROUP_MESSAGING", 21283, 0, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceGroupBySummary, "GroupBySummary", "GroupbySummary", 24271, 17, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceWBS, "WBS", "AssnWBS", 21256, 21, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceBaseline1Start, "Baseline1Start", "Baseline1Start", 25041, 4, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceBaseline1Finish, "Baseline1Finish", "Baseline1Finish", 26011, 27, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceBaseline2Start, "Baseline2Start", "Baseline2Start", 25042, 4, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceBaseline2Finish, "Baseline2Finish", "Baseline2Finish", 26012, 27, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceBaseline3Start, "Baseline3Start", "Baseline3Start", 25043, 4, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceBaseline3Finish, "Baseline3Finish", "Baseline3Finish", 26013, 27, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceBaseline4Start, "Baseline4Start", "Baseline4Start", 25044, 4, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceBaseline4Finish, "Baseline4Finish", "Baseline4Finish", 26014, 27, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceBaseline5Start, "Baseline5Start", "Baseline5Start", 25045, 4, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceBaseline5Finish, "Baseline5Finish", "Baseline5Finish", 26015, 27, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceBaseline6Start, "Baseline6Start", "Baseline6Start", 25046, 4, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceBaseline6Finish, "Baseline6Finish", "Baseline6Finish", 26016, 27, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceBaseline7Start, "Baseline7Start", "Baseline7Start", 25047, 4, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceBaseline7Finish, "Baseline7Finish", "Baseline7Finish", 26017, 27, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceBaseline8Start, "Baseline8Start", "Baseline8Start", 25048, 4, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceBaseline8Finish, "Baseline8Finish", "Baseline8Finish", 26018, 27, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceBaseline9Start, "Baseline9Start", "Baseline9Start", 25049, 4, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceBaseline9Finish, "Baseline9Finish", "Baseline9Finish", 26019, 27, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceBaseline10Start, "Baseline10Start", "Baseline10Start", 25050, 4, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceBaseline10Finish, "Baseline10Finish", "Baseline10Finish", 22040, 27, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceTaskOutlineNumber, "TaskOutlineNumber", "TaskOutlineNumber", 24272, 21, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceEnterpriseBaseCalendar, "EnterpriseBaseCalendar", "HasEntBaseCalendar", 24273, 17, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceRequest_Demand, "Request/Demand", "DemandedRequested", 24274, 0, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceEnterprise, "Enterprise", "RES_IS_ENTERPRISE_RESOURCE", 24275, 17, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceEnterpriseTeamMember, "EnterpriseTeamMember", "EnterpriseIsTeamMember", 24276, 17, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceInactive, "Inactive", "RES_INACTIVATED", 24277, 17, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceCreated, "Created", "RES_CREATION_DATE", 21085, 4, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceGUID, "GUID", "RES_UID", 24278, 42, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceCalendarGUID, "CalendarGUID", "RES_CAL_UID", 24279, 42, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceSummary, "Summary", "SummaryResourceAssn", 21038, 21, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceErrorMessage, "ErrorMessage", "ErrorMessage", 24280, 21, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceImport, "Import", "ImportResource", 24281, 17, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.ResourceAssignmentOwner, "AssignmentOwner", "RES_ASSN_OWNER_NAME", 26240, 21, ViewTableUID.Res, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("49AA3242-7E09-4dd7-87ED-9D7967B4F797"), "TaskComStart", "TASK_COMMITMENT_START", 25249, 4, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("70541B58-8864-4e9a-981F-E582DE691ADD"), "TaskComFinish", "TASK_COMMITMENT_FINISH", 25250, 4, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("bb746007-936f-4db6-92a3-5ac8ba9fc285"), "TaskComType", "TASK_COMMITMENT_TYPE", 25263, 20, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("4f65f8f7-f58d-4270-805d-ff76d339693a"), "TaskComName", "TASK_COMMITMENT_NAME", 25264, 42, ViewTableUID.Task, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("457f4eb1-ea22-4e25-b9c8-7eb0c2ea1de4"), "TaskComGUID", "TASK_COMMITMENT_GUID", 25265, 42, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("9EFED604-139F-4282-9FD6-2EA99F2454AD"), "TaskResourceInitials", "RES_INITIALS", 21202, 21, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("BBBC1863-6AC3-461F-9C2B-48EB9626D09E"), "AssignmentConfirmed", "ASSN_IS_CONFIRMED", 21069, 17, ViewTableUID.Assn, 1, 0, 1, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskScheduleStart, "ScheduleStart", "TASK_SCHED_START", 21299, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskScheduleFinish, "ScheduleFinish", "TASK_SCHED_FINISH", 21300, 27, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskScheduleDuration, "ScheduleDuration", "TASK_SCHED_DUR", 21301, 6, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText1, "TaskText1", "", 21223, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskStart1, "TaskStart1", "", 21208, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFinish1, "TaskFinish1", "", 21115, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText2, "TaskText2", "", 21234, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskStart2, "TaskStart2", "", 21210, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFinish2, "TaskFinish2", "", 21117, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText3, "TaskText3", "", 21245, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskStart3, "TaskStart3", "", 21211, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFinish3, "TaskFinish3", "", 21118, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText4, "TaskText4", "", 21247, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskStart4, "TaskStart4", "", 21212, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFinish4, "TaskFinish4", "", 21119, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText5, "TaskText5", "", 21248, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskStart5, "TaskStart5", "", 21213, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFinish5, "TaskFinish5", "", 21120, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText6, "TaskText6", "", 21249, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText7, "TaskText7", "", 21250, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText8, "TaskText8", "", 21251, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText9, "TaskText9", "", 21252, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText10, "TaskText10", "", 21224, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFlag1, "TaskFlag1", "", 21127, 17, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFlag2, "TaskFlag2", "", 21138, 17, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFlag3, "TaskFlag3", "", 21140, 17, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFlag4, "TaskFlag4", "", 21141, 17, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFlag5, "TaskFlag5", "", 21142, 17, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFlag6, "TaskFlag6", "", 21143, 17, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFlag7, "TaskFlag7", "", 21144, 17, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFlag8, "TaskFlag8", "", 21145, 17, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFlag9, "TaskFlag9", "", 21146, 17, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFlag10, "TaskFlag10", "", 21128, 17, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskNumber1, "TaskNumber1", "", 21157, 15, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskNumber2, "TaskNumber2", "", 21168, 15, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskNumber3, "TaskNumber3", "", 21170, 15, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskNumber4, "TaskNumber4", "", 21171, 15, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskNumber5, "TaskNumber5", "", 21172, 15, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskDuration1, "TaskDuration1", "", 21101, 6, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskDuration2, "TaskDuration2", "", 21103, 6, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskDuration3, "TaskDuration3", "", 21104, 6, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskCost1, "TaskCost1", "", 21075, 9, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskCost2, "TaskCost2", "", 21077, 9, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskCost3, "TaskCost3", "", 21078, 9, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskCost4, "TaskCost4", "", 21079, 9, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskCost5, "TaskCost5", "", 21080, 9, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskCost6, "TaskCost6", "", 21081, 9, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskCost7, "TaskCost7", "", 21082, 9, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskCost8, "TaskCost8", "", 21083, 9, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskCost9, "TaskCost9", "", 21084, 9, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskCost10, "TaskCost10", "", 21076, 9, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskDate1, "TaskDate1", "", 21088, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskDate2, "TaskDate2", "", 21090, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskDate3, "TaskDate3", "", 21091, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskDate4, "TaskDate4", "", 21092, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskDate5, "TaskDate5", "", 21093, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskDate6, "TaskDate6", "", 21094, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskDate7, "TaskDate7", "", 21095, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskDate8, "TaskDate8", "", 21096, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskDate9, "TaskDate9", "", 21097, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskDate10, "TaskDate10", "", 21089, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskDuration4, "TaskDuration4", "", 21105, 6, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskDuration5, "TaskDuration5", "", 21106, 6, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskDuration6, "TaskDuration6", "", 21107, 6, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskDuration7, "TaskDuration7", "", 21108, 6, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskDuration8, "TaskDuration8", "", 21109, 6, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskDuration9, "TaskDuration9", "", 21110, 6, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskDuration10, "TaskDuration10", "", 21102, 6, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskStart6, "TaskStart6", "", 21214, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFinish6, "TaskFinish6", "", 21121, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskStart7, "TaskStart7", "", 21215, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFinish7, "TaskFinish7", "", 21122, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskStart8, "TaskStart8", "", 21216, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFinish8, "TaskFinish8", "", 21123, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskStart9, "TaskStart9", "", 21217, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFinish9, "TaskFinish9", "", 21124, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskStart10, "TaskStart10", "", 21209, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFinish10, "TaskFinish10", "", 21116, 4, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFlag11, "TaskFlag11", "", 21129, 17, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFlag12, "TaskFlag12", "", 21130, 17, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFlag13, "TaskFlag13", "", 21131, 17, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFlag14, "TaskFlag14", "", 21132, 17, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFlag15, "TaskFlag15", "", 21133, 17, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFlag16, "TaskFlag16", "", 21134, 17, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFlag17, "TaskFlag17", "", 21135, 17, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFlag18, "TaskFlag18", "", 21136, 17, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFlag19, "TaskFlag19", "", 21137, 17, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskFlag20, "TaskFlag20", "", 21139, 17, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskNumber6, "TaskNumber6", "", 21173, 15, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskNumber7, "TaskNumber7", "", 21174, 15, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskNumber8, "TaskNumber8", "", 21175, 15, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskNumber9, "TaskNumber9", "", 21176, 15, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskNumber10, "TaskNumber10", "", 21158, 15, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskNumber11, "TaskNumber11", "", 21159, 15, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskNumber12, "TaskNumber12", "", 21160, 15, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskNumber13, "TaskNumber13", "", 21161, 15, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskNumber14, "TaskNumber14", "", 21162, 15, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskNumber15, "TaskNumber15", "", 21163, 15, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskNumber16, "TaskNumber16", "", 21164, 15, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskNumber17, "TaskNumber17", "", 21165, 15, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskNumber18, "TaskNumber18", "", 21166, 15, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskNumber19, "TaskNumber19", "", 21167, 15, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskNumber20, "TaskNumber20", "", 21169, 15, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText11, "TaskText11", "", 21225, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText12, "TaskText12", "", 21226, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText13, "TaskText13", "", 21227, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText14, "TaskText14", "", 21228, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText15, "TaskText15", "", 21229, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText16, "TaskText16", "", 21230, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText17, "TaskText17", "", 21231, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText18, "TaskText18", "", 21232, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText19, "TaskText19", "", 21233, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText20, "TaskText20", "", 21235, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText21, "TaskText21", "", 21236, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText22, "TaskText22", "", 21237, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText23, "TaskText23", "", 21238, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText24, "TaskText24", "", 21239, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText25, "TaskText25", "", 21240, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText26, "TaskText26", "", 21241, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText27, "TaskText27", "", 21242, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText28, "TaskText28", "", 21243, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText29, "TaskText29", "", 21244, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskText30, "TaskText30", "", 21246, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskOutlineCode1, "TaskOutlineCode1", "", 21178, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskOutlineCode2, "TaskOutlineCode2", "", 21180, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskOutlineCode3, "TaskOutlineCode3", "", 21181, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskOutlineCode4, "TaskOutlineCode4", "", 21182, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskOutlineCode5, "TaskOutlineCode5", "", 21183, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskOutlineCode6, "TaskOutlineCode6", "", 21184, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskOutlineCode7, "TaskOutlineCode7", "", 21185, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskOutlineCode8, "TaskOutlineCode8", "", 21186, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskOutlineCode9, "TaskOutlineCode9", "", 21187, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskOutlineCode10, "TaskOutlineCode10", "", 21179, 21, ViewTableUID.Task, 1, 1, 1, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText1, "ResourceText1", "", 21223, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText2, "ResourceText2", "", 21234, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText3, "ResourceText3", "", 21245, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText4, "ResourceText4", "", 21247, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText5, "ResourceText5", "", 21248, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText6, "ResourceText6", "", 21249, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText7, "ResourceText7", "", 21250, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText8, "ResourceText8", "", 21251, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText9, "ResourceText9", "", 21252, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText10, "ResourceText10", "", 21224, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceStart1, "ResourceStart1", "", 21208, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceStart2, "ResourceStart2", "", 21210, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceStart3, "ResourceStart3", "", 21211, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceStart4, "ResourceStart4", "", 21212, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceStart5, "ResourceStart5", "", 21213, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFinish1, "ResourceFinish1", "", 21115, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFinish2, "ResourceFinish2", "", 21117, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFinish3, "ResourceFinish3", "", 21118, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFinish4, "ResourceFinish4", "", 21119, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFinish5, "ResourceFinish5", "", 21120, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceNumber1, "ResourceNumber1", "", 21157, 15, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceNumber2, "ResourceNumber2", "", 21168, 15, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceNumber3, "ResourceNumber3", "", 21170, 15, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceNumber4, "ResourceNumber4", "", 21171, 15, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceNumber5, "ResourceNumber5", "", 21172, 15, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceDuration1, "ResourceDuration1", "", 21101, 6, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceDuration2, "ResourceDuration2", "", 21103, 6, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceDuration3, "ResourceDuration3", "", 21104, 6, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceCost1, "ResourceCost1", "", 21075, 9, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceCost2, "ResourceCost2", "", 21077, 9, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceCost3, "ResourceCost3", "", 21078, 9, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFlag10, "ResourceFlag10", "", 21128, 17, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFlag1, "ResourceFlag1", "", 21127, 17, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFlag2, "ResourceFlag2", "", 21138, 17, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFlag3, "ResourceFlag3", "", 21140, 17, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFlag4, "ResourceFlag4", "", 21141, 17, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFlag5, "ResourceFlag5", "", 21142, 17, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFlag6, "ResourceFlag6", "", 21143, 17, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFlag7, "ResourceFlag7", "", 21144, 17, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFlag8, "ResourceFlag8", "", 21145, 17, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFlag9, "ResourceFlag9", "", 21146, 17, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceCost4, "ResourceCost4", "", 21079, 9, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceCost5, "ResourceCost5", "", 21080, 9, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceCost6, "ResourceCost6", "", 21081, 9, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceCost7, "ResourceCost7", "", 21082, 9, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceCost8, "ResourceCost8", "", 21083, 9, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceCost9, "ResourceCost9", "", 21084, 9, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceCost10, "ResourceCost10", "", 21076, 9, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceDate1, "ResourceDate1", "", 21088, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceDate2, "ResourceDate2", "", 21090, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceDate3, "ResourceDate3", "", 21091, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceDate4, "ResourceDate4", "", 21092, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceDate5, "ResourceDate5", "", 21093, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceDate6, "ResourceDate6", "", 21094, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceDate7, "ResourceDate7", "", 21095, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceDate8, "ResourceDate8", "", 21096, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceDate9, "ResourceDate9", "", 21097, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceDate10, "ResourceDate10", "", 21089, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceDuration4, "ResourceDuration4", "", 21105, 6, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceDuration5, "ResourceDuration5", "", 21106, 6, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceDuration6, "ResourceDuration6", "", 21107, 6, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceDuration7, "ResourceDuration7", "", 21108, 6, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceDuration8, "ResourceDuration8", "", 21109, 6, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceDuration9, "ResourceDuration9", "", 21110, 6, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceDuration10, "ResourceDuration10", "", 21102, 6, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFinish6, "ResourceFinish6", "", 21121, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFinish7, "ResourceFinish7", "", 21122, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFinish8, "ResourceFinish8", "", 21123, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFinish9, "ResourceFinish9", "", 21124, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFinish10, "ResourceFinish10", "", 21116, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFlag11, "ResourceFlag11", "", 21129, 17, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFlag12, "ResourceFlag12", "", 21130, 17, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFlag13, "ResourceFlag13", "", 21131, 17, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFlag14, "ResourceFlag14", "", 21132, 17, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFlag15, "ResourceFlag15", "", 21133, 17, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFlag16, "ResourceFlag16", "", 21134, 17, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFlag17, "ResourceFlag17", "", 21135, 17, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFlag18, "ResourceFlag18", "", 21136, 17, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFlag19, "ResourceFlag19", "", 21137, 17, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceFlag20, "ResourceFlag20", "", 21139, 17, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceNumber6, "ResourceNumber6", "", 21173, 15, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceNumber7, "ResourceNumber7", "", 21174, 15, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceNumber8, "ResourceNumber8", "", 21175, 15, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceNumber9, "ResourceNumber9", "", 21176, 15, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceNumber10, "ResourceNumber10", "", 21158, 15, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceNumber11, "ResourceNumber11", "", 21159, 15, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceNumber12, "ResourceNumber12", "", 21160, 15, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceNumber13, "ResourceNumber13", "", 21161, 15, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceNumber14, "ResourceNumber14", "", 21162, 15, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceNumber15, "ResourceNumber15", "", 21163, 15, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceNumber16, "ResourceNumber16", "", 21164, 15, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceNumber17, "ResourceNumber17", "", 21165, 15, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceNumber18, "ResourceNumber18", "", 21166, 15, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceNumber19, "ResourceNumber19", "", 21167, 15, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceNumber20, "ResourceNumber20", "", 21169, 15, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceStart6, "ResourceStart6", "", 21214, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceStart7, "ResourceStart7", "", 21215, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceStart8, "ResourceStart8", "", 21216, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceStart9, "ResourceStart9", "", 21217, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceStart10, "ResourceStart10", "", 21209, 4, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText11, "ResourceText11", "", 21225, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText12, "ResourceText12", "", 21226, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText13, "ResourceText13", "", 21227, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText14, "ResourceText14", "", 21228, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText15, "ResourceText15", "", 21229, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText16, "ResourceText16", "", 21230, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText17, "ResourceText17", "", 21231, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText18, "ResourceText18", "", 21232, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText19, "ResourceText19", "", 21233, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText20, "ResourceText20", "", 21235, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText21, "ResourceText21", "", 21236, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText22, "ResourceText22", "", 21237, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText23, "ResourceText23", "", 21238, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText24, "ResourceText24", "", 21239, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText25, "ResourceText25", "", 21240, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText26, "ResourceText26", "", 21241, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText27, "ResourceText27", "", 21242, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText28, "ResourceText28", "", 21243, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText29, "ResourceText29", "", 21244, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceText30, "ResourceText30", "", 21246, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceOutlineCode1, "ResourceOutlineCode1", "", 21178, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceOutlineCode2, "ResourceOutlineCode2", "", 21180, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceOutlineCode3, "ResourceOutlineCode3", "", 21181, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceOutlineCode4, "ResourceOutlineCode4", "", 21182, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceOutlineCode5, "ResourceOutlineCode5", "", 21183, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceOutlineCode6, "ResourceOutlineCode6", "", 21184, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceOutlineCode7, "ResourceOutlineCode7", "", 21185, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceOutlineCode8, "ResourceOutlineCode8", "", 21186, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceOutlineCode9, "ResourceOutlineCode9", "", 21187, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.ResourceOutlineCode10, "ResourceOutlineCode10", "", 21179, 21, ViewTableUID.Res, 1, 0, 0, 0, 2, 0, 1, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText1, "AssignmentText1", "", 21223, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText2, "AssignmentText2", "", 21234, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText3, "AssignmentText3", "", 21245, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText4, "AssignmentText4", "", 21247, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText5, "AssignmentText5", "", 21248, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText6, "AssignmentText6", "", 21249, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText7, "AssignmentText7", "", 21250, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText8, "AssignmentText8", "", 21251, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText9, "AssignmentText9", "", 21252, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText10, "AssignmentText10", "", 21224, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentStart1, "AssignmentStart1", "", 21208, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentStart2, "AssignmentStart2", "", 21210, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentStart3, "AssignmentStart3", "", 21211, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentStart4, "AssignmentStart4", "", 21212, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentStart5, "AssignmentStart5", "", 21213, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFinish1, "AssignmentFinish1", "", 21115, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFinish2, "AssignmentFinish2", "", 21117, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFinish3, "AssignmentFinish3", "", 21118, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFinish4, "AssignmentFinish4", "", 21119, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFinish5, "AssignmentFinish5", "", 21120, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentNumber1, "AssignmentNumber1", "", 21157, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentNumber2, "AssignmentNumber2", "", 21168, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentNumber3, "AssignmentNumber3", "", 21170, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentNumber4, "AssignmentNumber4", "", 21171, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentNumber5, "AssignmentNumber5", "", 21172, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentDuration1, "AssignmentDuration1", "", 21101, 6, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentDuration2, "AssignmentDuration2", "", 21103, 6, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentDuration3, "AssignmentDuration3", "", 21104, 6, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentCost1, "AssignmentCost1", "", 21075, 9, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentCost2, "AssignmentCost2", "", 21077, 9, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentCost3, "AssignmentCost3", "", 21078, 9, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFlag10, "AssignmentFlag10", "", 21128, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFlag1, "AssignmentFlag1", "", 21127, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFlag2, "AssignmentFlag2", "", 21138, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFlag3, "AssignmentFlag3", "", 21140, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFlag4, "AssignmentFlag4", "", 21141, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFlag5, "AssignmentFlag5", "", 21142, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFlag6, "AssignmentFlag6", "", 21143, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFlag7, "AssignmentFlag7", "", 21144, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFlag8, "AssignmentFlag8", "", 21145, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFlag9, "AssignmentFlag9", "", 21146, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentCost4, "AssignmentCost4", "", 21079, 9, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentCost5, "AssignmentCost5", "", 21080, 9, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentCost6, "AssignmentCost6", "", 21081, 9, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentCost7, "AssignmentCost7", "", 21082, 9, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentCost8, "AssignmentCost8", "", 21083, 9, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentCost9, "AssignmentCost9", "", 21084, 9, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentCost10, "AssignmentCost10", "", 21076, 9, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentDate1, "AssignmentDate1", "", 21088, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentDate2, "AssignmentDate2", "", 21090, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentDate3, "AssignmentDate3", "", 21091, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentDate4, "AssignmentDate4", "", 21092, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentDate5, "AssignmentDate5", "", 21093, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentDate6, "AssignmentDate6", "", 21094, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentDate7, "AssignmentDate7", "", 21095, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentDate8, "AssignmentDate8", "", 21096, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentDate9, "AssignmentDate9", "", 21097, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentDate10, "AssignmentDate10", "", 21089, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentDuration4, "AssignmentDuration4", "", 21105, 6, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentDuration5, "AssignmentDuration5", "", 21106, 6, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentDuration6, "AssignmentDuration6", "", 21107, 6, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentDuration7, "AssignmentDuration7", "", 21108, 6, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentDuration8, "AssignmentDuration8", "", 21109, 6, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentDuration9, "AssignmentDuration9", "", 21110, 6, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentDuration10, "AssignmentDuration10", "", 21102, 6, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFinish6, "AssignmentFinish6", "", 21121, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFinish7, "AssignmentFinish7", "", 21122, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFinish8, "AssignmentFinish8", "", 21123, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFinish9, "AssignmentFinish9", "", 21124, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFinish10, "AssignmentFinish10", "", 21116, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFlag11, "AssignmentFlag11", "", 21129, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFlag12, "AssignmentFlag12", "", 21130, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFlag13, "AssignmentFlag13", "", 21131, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFlag14, "AssignmentFlag14", "", 21132, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFlag15, "AssignmentFlag15", "", 21133, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFlag16, "AssignmentFlag16", "", 21134, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFlag17, "AssignmentFlag17", "", 21135, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFlag18, "AssignmentFlag18", "", 21136, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFlag19, "AssignmentFlag19", "", 21137, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentFlag20, "AssignmentFlag20", "", 21139, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentNumber6, "AssignmentNumber6", "", 21173, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentNumber7, "AssignmentNumber7", "", 21174, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentNumber8, "AssignmentNumber8", "", 21175, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentNumber9, "AssignmentNumber9", "", 21176, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentNumber10, "AssignmentNumber10", "", 21158, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentNumber11, "AssignmentNumber11", "", 21159, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentNumber12, "AssignmentNumber12", "", 21160, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentNumber13, "AssignmentNumber13", "", 21161, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentNumber14, "AssignmentNumber14", "", 21162, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentNumber15, "AssignmentNumber15", "", 21163, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentNumber16, "AssignmentNumber16", "", 21164, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentNumber17, "AssignmentNumber17", "", 21165, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentNumber18, "AssignmentNumber18", "", 21166, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentNumber19, "AssignmentNumber19", "", 21167, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentNumber20, "AssignmentNumber20", "", 21169, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentStart6, "AssignmentStart6", "", 21214, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentStart7, "AssignmentStart7", "", 21215, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentStart8, "AssignmentStart8", "", 21216, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentStart9, "AssignmentStart9", "", 21217, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentStart10, "AssignmentStart10", "", 21209, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText11, "AssignmentText11", "", 21225, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText12, "AssignmentText12", "", 21226, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText13, "AssignmentText13", "", 21227, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText14, "AssignmentText14", "", 21228, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText15, "AssignmentText15", "", 21229, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText16, "AssignmentText16", "", 21230, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText17, "AssignmentText17", "", 21231, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText18, "AssignmentText18", "", 21232, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText19, "AssignmentText19", "", 21233, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText20, "AssignmentText20", "", 21235, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText21, "AssignmentText21", "", 21236, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText22, "AssignmentText22", "", 21237, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText23, "AssignmentText23", "", 21238, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText24, "AssignmentText24", "", 21239, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText25, "AssignmentText25", "", 21240, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText26, "AssignmentText26", "", 21241, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText27, "AssignmentText27", "", 21242, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText28, "AssignmentText28", "", 21243, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText29, "AssignmentText29", "", 21244, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.AssignmentText30, "AssignmentText30", "", 21246, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentCost1, "TaskAssignmentCost1", "", 26241, 9, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentCost2, "TaskAssignmentCost2", "", 26243, 9, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentCost3, "TaskAssignmentCost3", "", 26244, 9, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentCost4, "TaskAssignmentCost4", "", 26245, 9, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentCost5, "TaskAssignmentCost5", "", 26246, 9, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentCost6, "TaskAssignmentCost6", "", 26247, 9, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentCost7, "TaskAssignmentCost7", "", 26248, 9, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentCost8, "TaskAssignmentCost8", "", 26249, 9, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentCost9, "TaskAssignmentCost9", "", 26250, 9, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentCost10, "TaskAssignmentCost10", "", 26242, 9, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentDate1, "TaskAssignmentDate1", "", 26251, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentDate2, "TaskAssignmentDate2", "", 26253, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentDate3, "TaskAssignmentDate3", "", 26254, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentDate4, "TaskAssignmentDate4", "", 26255, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentDate5, "TaskAssignmentDate5", "", 26256, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentDate6, "TaskAssignmentDate6", "", 26257, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentDate7, "TaskAssignmentDate7", "", 26258, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentDate8, "TaskAssignmentDate8", "", 26259, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentDate9, "TaskAssignmentDate9", "", 26260, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentDate10, "TaskAssignmentDate10", "", 26252, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentDuration1, "TaskAssignmentDuration1", "", 26261, 6, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentDuration2, "TaskAssignmentDuration2", "", 26263, 6, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentDuration3, "TaskAssignmentDuration3", "", 26264, 6, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentDuration4, "TaskAssignmentDuration4", "", 26265, 6, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentDuration5, "TaskAssignmentDuration5", "", 26266, 6, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentDuration6, "TaskAssignmentDuration6", "", 26267, 6, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentDuration7, "TaskAssignmentDuration7", "", 26268, 6, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentDuration8, "TaskAssignmentDuration8", "", 26269, 6, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentDuration9, "TaskAssignmentDuration9", "", 26270, 6, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentDuration10, "TaskAssignmentDuration10", "", 26262, 6, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFinish1, "TaskAssignmentFinish1", "", 26271, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFinish2, "TaskAssignmentFinish2", "", 26273, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFinish3, "TaskAssignmentFinish3", "", 26274, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFinish4, "TaskAssignmentFinish4", "", 26275, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFinish5, "TaskAssignmentFinish5", "", 26276, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFinish6, "TaskAssignmentFinish6", "", 26277, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFinish7, "TaskAssignmentFinish7", "", 26278, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFinish8, "TaskAssignmentFinish8", "", 26279, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFinish9, "TaskAssignmentFinish9", "", 26280, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFinish10, "TaskAssignmentFinish10", "", 26272, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFlag1, "TaskAssignmentFlag1", "", 26281, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFlag2, "TaskAssignmentFlag2", "", 26282, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFlag3, "TaskAssignmentFlag3", "", 26283, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFlag4, "TaskAssignmentFlag4", "", 26284, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFlag5, "TaskAssignmentFlag5", "", 26285, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFlag6, "TaskAssignmentFlag6", "", 26286, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFlag7, "TaskAssignmentFlag7", "", 26287, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFlag8, "TaskAssignmentFlag8", "", 26288, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFlag9, "TaskAssignmentFlag9", "", 26289, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFlag10, "TaskAssignmentFlag10", "", 26290, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFlag11, "TaskAssignmentFlag11", "", 26291, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFlag12, "TaskAssignmentFlag12", "", 26292, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFlag13, "TaskAssignmentFlag13", "", 26293, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFlag14, "TaskAssignmentFlag14", "", 26294, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFlag15, "TaskAssignmentFlag15", "", 26295, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFlag16, "TaskAssignmentFlag16", "", 26296, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFlag17, "TaskAssignmentFlag17", "", 26297, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFlag18, "TaskAssignmentFlag18", "", 26298, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFlag19, "TaskAssignmentFlag19", "", 26299, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentFlag20, "TaskAssignmentFlag20", "", 26400, 17, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentNumber1, "TaskAssignmentNumber1", "", 26401, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentNumber2, "TaskAssignmentNumber2", "", 26402, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentNumber3, "TaskAssignmentNumber3", "", 26403, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentNumber4, "TaskAssignmentNumber4", "", 26404, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentNumber5, "TaskAssignmentNumber5", "", 26405, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentNumber6, "TaskAssignmentNumber6", "", 26406, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentNumber7, "TaskAssignmentNumber7", "", 26407, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentNumber8, "TaskAssignmentNumber8", "", 26408, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentNumber9, "TaskAssignmentNumber9", "", 26409, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentNumber10, "TaskAssignmentNumber10", "", 26410, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentNumber11, "TaskAssignmentNumber11", "", 26411, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentNumber12, "TaskAssignmentNumber12", "", 26412, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentNumber13, "TaskAssignmentNumber13", "", 26413, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentNumber14, "TaskAssignmentNumber14", "", 26414, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentNumber15, "TaskAssignmentNumber15", "", 26415, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentNumber16, "TaskAssignmentNumber16", "", 26416, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentNumber17, "TaskAssignmentNumber17", "", 26417, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentNumber18, "TaskAssignmentNumber18", "", 26418, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentNumber19, "TaskAssignmentNumber19", "", 26419, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentNumber20, "TaskAssignmentNumber20", "", 26420, 15, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentStart1, "TaskAssignmentStart1", "", 26421, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentStart2, "TaskAssignmentStart2", "", 26422, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentStart3, "TaskAssignmentStart3", "", 26423, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentStart4, "TaskAssignmentStart4", "", 26424, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentStart5, "TaskAssignmentStart5", "", 26425, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentStart6, "TaskAssignmentStart6", "", 26426, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentStart7, "TaskAssignmentStart7", "", 26427, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentStart8, "TaskAssignmentStart8", "", 26428, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentStart9, "TaskAssignmentStart9", "", 26429, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentStart10, "TaskAssignmentStart10", "", 26430, 4, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText1, "TaskAssignmentText1", "", 26431, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText2, "TaskAssignmentText2", "", 26432, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText3, "TaskAssignmentText3", "", 26433, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText4, "TaskAssignmentText4", "", 26434, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText5, "TaskAssignmentText5", "", 26435, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText6, "TaskAssignmentText6", "", 26436, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText7, "TaskAssignmentText7", "", 26437, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText8, "TaskAssignmentText8", "", 26438, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText9, "TaskAssignmentText9", "", 26439, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText10, "TaskAssignmentText10", "", 26440, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText11, "TaskAssignmentText11", "", 26441, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText12, "TaskAssignmentText12", "", 26442, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText13, "TaskAssignmentText13", "", 26443, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText14, "TaskAssignmentText14", "", 26444, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText15, "TaskAssignmentText15", "", 26445, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText16, "TaskAssignmentText16", "", 26446, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText17, "TaskAssignmentText17", "", 26447, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText18, "TaskAssignmentText18", "", 26448, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText19, "TaskAssignmentText19", "", 26449, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText20, "TaskAssignmentText20", "", 26450, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText21, "TaskAssignmentText21", "", 26451, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText22, "TaskAssignmentText22", "", 26452, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText23, "TaskAssignmentText23", "", 26453, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText24, "TaskAssignmentText24", "", 26454, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText25, "TaskAssignmentText25", "", 26455, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText26, "TaskAssignmentText26", "", 26456, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText27, "TaskAssignmentText27", "", 26457, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText28, "TaskAssignmentText28", "", 26458, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText29, "TaskAssignmentText29", "", 26459, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentText30, "TaskAssignmentText30", "", 26460, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentOutlineCode1, "TaskAssignmentOutlineCode1", "", 21178, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentOutlineCode2, "TaskAssignmentOutlineCode2", "", 21180, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentOutlineCode3, "TaskAssignmentOutlineCode3", "", 21181, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentOutlineCode4, "TaskAssignmentOutlineCode4", "", 21182, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentOutlineCode5, "TaskAssignmentOutlineCode5", "", 21183, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentOutlineCode6, "TaskAssignmentOutlineCode6", "", 21184, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentOutlineCode7, "TaskAssignmentOutlineCode7", "", 21185, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentOutlineCode8, "TaskAssignmentOutlineCode8", "", 21186, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentOutlineCode9, "TaskAssignmentOutlineCode9", "", 21187, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(CustomFieldUID.TaskAssignmentOutlineCode10, "TaskAssignmentOutlineCode10", "", 21179, 21, ViewTableUID.Assn, 1, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(FieldUID.TaskBaselineCost, "TaskBaselineCost", "TB_BASE_COST_0", 21062, 9, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("de2b6479-77a1-43ad-b9dc-b0961226cfc0"), "TaskBaseline1Cost", "TB_BASE_COST_1", 25001, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("767e073b-6e89-45a3-9431-9890d6d0ea18"), "TaskBaseline2Cost", "TB_BASE_COST_2", 25002, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("531bd105-1dab-4604-9e61-2b7d25aa22ce"), "TaskBaseline3Cost", "TB_BASE_COST_3", 25003, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("17207fe6-d21f-45ab-a891-6ffe649f08a1"), "TaskBaseline4Cost", "TB_BASE_COST_4", 25004, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("7937b272-2f9c-439c-a96e-f47041d72c88"), "TaskBaseline5Cost", "TB_BASE_COST_5", 25005, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("e233a891-e583-4f5b-86fc-a1cc5487fa7f"), "TaskBaseline6Cost", "TB_BASE_COST_6", 25006, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("8bad1231-6260-4308-8680-cbbfe1c6283e"), "TaskBaseline7Cost", "TB_BASE_COST_7", 25007, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("91c9c819-a70b-42a1-8d57-5253bff967bb"), "TaskBaseline8Cost", "TB_BASE_COST_8", 25008, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("39ac5139-23dc-411d-85dd-cf0cf39a824c"), "TaskBaseline9Cost", "TB_BASE_COST_9", 25009, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("7454c651-11ca-4aed-b442-ddadf125e4c5"), "TaskBaseline10Cost", "TB_BASE_COST_10", 25010, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("153C0904-2DE9-4e27-8D5B-91A30201C3F5"), "TaskBudgetBaselineWork", "TB_BASE_BUDGET_WORK_0", 21363, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("90778761-3708-4b10-BEDF-56483BE69866"), "TaskBudgetBaseline1Work", "TB_BASE_BUDGET_WORK_1", 25311, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("49DC16CF-8B08-4f8a-AFE7-C999C5846FA2"), "TaskBudgetBaseline2Work", "TB_BASE_BUDGET_WORK_2", 25312, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("8F6927C7-8338-40e3-87C7-3C093339B1BD"), "TaskBudgetBaseline3Work", "TB_BASE_BUDGET_WORK_3", 25313, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("FD39B0B4-D8FE-40a3-82B2-F03B5F920CEC"), "TaskBudgetBaseline4Work", "TB_BASE_BUDGET_WORK_4", 25314, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("C8CCF46D-164A-4dcc-8F89-8B4938DF7FB8"), "TaskBudgetBaseline5Work", "TB_BASE_BUDGET_WORK_5", 25315, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("0589AE1F-A5EC-4e6b-91CB-0603DCFC892A"), "TaskBudgetBaseline6Work", "TB_BASE_BUDGET_WORK_6", 25316, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("70EFD7DC-B8BF-44c2-8229-CDFA986C2772"), "TaskBudgetBaseline7Work", "TB_BASE_BUDGET_WORK_7", 25317, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("47426D13-AC12-4193-BA6A-8E205BD4F241"), "TaskBudgetBaseline8Work", "TB_BASE_BUDGET_WORK_8", 25318, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("9254BA71-D6AD-4696-843B-641F82A55B36"), "TaskBudgetBaseline9Work", "TB_BASE_BUDGET_WORK_9", 25319, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("47DAB6F2-5883-4a95-B2A8-71EF19A488EB"), "TaskBudgetBaseline10Work", "TB_BASE_BUDGET_WORK_10", 25320, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("3DF3C6FB-F2BB-4b7c-B691-AF8FB1D71CF3"), "TaskBudgetBaselineCost", "TB_BASE_BUDGET_COST_0", 21362, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("177C6064-D127-4eb9-BD3B-7CE9729A106E"), "TaskBudgetBaseline1Cost", "TB_BASE_BUDGET_COST_1", 25301, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("B8D46988-C068-40a2-8CEC-3093AC0D573E"), "TaskBudgetBaseline2Cost", "TB_BASE_BUDGET_COST_2", 25302, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("7648D261-D001-435c-8580-B7A623264BD2"), "TaskBudgetBaseline3Cost", "TB_BASE_BUDGET_COST_3", 25303, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("613742C5-CCAD-4fc5-8314-E8AFAC4FE4C2"), "TaskBudgetBaseline4Cost", "TB_BASE_BUDGET_COST_4", 25304, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("B11E51FA-7DE1-40ed-A076-72C99F9D9E52"), "TaskBudgetBaseline5Cost", "TB_BASE_BUDGET_COST_5", 25305, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("48BB2F2A-0D94-4a9c-B76C-38EC92242D28"), "TaskBudgetBaseline6Cost", "TB_BASE_BUDGET_COST_6", 25306, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("2EAC7E5D-D815-4870-8713-A70CBF1645DE"), "TaskBudgetBaseline7Cost", "TB_BASE_BUDGET_COST_7", 25307, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("98AB8277-1354-4923-94B3-7D35F58A4C15"), "TaskBudgetBaseline8Cost", "TB_BASE_BUDGET_COST_8", 25308, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("14AA0B8B-E771-46b0-AEF2-148718F2F9F9"), "TaskBudgetBaseline9Cost", "TB_BASE_BUDGET_COST_9", 25309, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("7111DDC6-5381-4988-BBCE-370C35EB57DD"), "TaskBudgetBaseline10Cost", "TB_BASE_BUDGET_COST_10", 25310, 9, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(FieldUID.TaskBaselineDuration, "TaskBaselineDuration", "TB_BASE_DUR_0", 21063, 6, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("4375fa85-3e1b-435e-90ad-c5e1765c23bf"), "TaskBaseline1Duration", "TB_BASE_DUR_1", 25011, 6, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("5227381c-2c63-433e-a159-e8a597914a70"), "TaskBaseline2Duration", "TB_BASE_DUR_2", 25012, 6, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("c9822afa-3849-45df-ba4b-239a5a4603ef"), "TaskBaseline3Duration", "TB_BASE_DUR_3", 25013, 6, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("37e57b85-fccf-427e-95d0-0e357b4da2f5"), "TaskBaseline4Duration", "TB_BASE_DUR_4", 25014, 6, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("0b02c853-770b-4773-9375-2b17bcb846e5"), "TaskBaseline5Duration", "TB_BASE_DUR_5", 25015, 6, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("fe9ad6eb-d74f-48a8-9d8b-9f5ad595b72d"), "TaskBaseline6Duration", "TB_BASE_DUR_6", 25016, 6, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("61b93939-2699-4c7a-a9ee-480d24856cb3"), "TaskBaseline7Duration", "TB_BASE_DUR_7", 25017, 6, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("2baf182b-1c89-43de-9cf7-5d2cc153f6d3"), "TaskBaseline8Duration", "TB_BASE_DUR_8", 25018, 6, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("057849d4-0ec0-4f55-9283-dacfc2cdd0b0"), "TaskBaseline9Duration", "TB_BASE_DUR_9", 25019, 6, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("105b4362-906b-47d5-8ac2-40290e1ff92a"), "TaskBaseline10Duration", "TB_BASE_DUR_10", 25020, 6, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaselineEstimatedDuration, "TaskBaselineEstimatedDuration", "TB_BASE_EST_DUR_0", 25351, 6, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline1EstimatedDuration, "TaskBaseline1EstimatedDuration", "TB_BASE_EST_DUR_1", 25321, 6, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline2EstimatedDuration, "TaskBaseline2EstimatedDuration", "TB_BASE_EST_DUR_2", 25322, 6, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline3EstimatedDuration, "TaskBaseline3EstimatedDuration", "TB_BASE_EST_DUR_3", 25323, 6, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline4EstimatedDuration, "TaskBaseline4EstimatedDuration", "TB_BASE_EST_DUR_4", 25324, 6, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline5EstimatedDuration, "TaskBaseline5EstimatedDuration", "TB_BASE_EST_DUR_5", 25325, 6, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline6EstimatedDuration, "TaskBaseline6EstimatedDuration", "TB_BASE_EST_DUR_6", 25326, 6, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline7EstimatedDuration, "TaskBaseline7EstimatedDuration", "TB_BASE_EST_DUR_7", 25327, 6, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline8EstimatedDuration, "TaskBaseline8EstimatedDuration", "TB_BASE_EST_DUR_8", 25328, 6, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline9EstimatedDuration, "TaskBaseline9EstimatedDuration", "TB_BASE_EST_DUR_9", 25329, 6, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline10EstimatedDuration, "TaskBaseline10EstimatedDuration", "TB_BASE_EST_DUR_10", 25330, 6, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("FABDBBF0-22BB-47E4-9E5A-6095879920C8"), "TaskBaselineDurationEstimated", "TB_BASE_DUR_IS_ESTIMATE_0", 25248, 17, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("22bc04c5-fcab-46a6-a899-14cbd36978c8"), "TaskBaseline1DurationEstimated", "TB_BASE_DUR_IS_ESTIMATE_1", 25021, 17, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("101f62d2-04dd-4a02-ade1-88d5db99a73c"), "TaskBaseline2DurationEstimated", "TB_BASE_DUR_IS_ESTIMATE_2", 25022, 17, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("81d3c6be-0a35-4a03-af77-b39f426e1522"), "TaskBaseline3DurationEstimated", "TB_BASE_DUR_IS_ESTIMATE_3", 25023, 17, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("fc001118-48ed-43f0-b7d0-a48369a4b278"), "TaskBaseline4DurationEstimated", "TB_BASE_DUR_IS_ESTIMATE_4", 25024, 17, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("e6a6fcde-ff8d-4bac-9690-89ec70e06d21"), "TaskBaseline5DurationEstimated", "TB_BASE_DUR_IS_ESTIMATE_5", 25025, 17, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("34383e57-aa0e-480c-8db2-aeba14156d2a"), "TaskBaseline6DurationEstimated", "TB_BASE_DUR_IS_ESTIMATE_6", 25026, 17, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("68c6ca65-57cb-4ff2-95d0-07b54047cf30"), "TaskBaseline7DurationEstimated", "TB_BASE_DUR_IS_ESTIMATE_7", 25027, 17, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("02c3f098-d138-440e-88bb-2ad3ffa2f5c3"), "TaskBaseline8DurationEstimated", "TB_BASE_DUR_IS_ESTIMATE_8", 25028, 17, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("869391ec-1d5a-4b50-8cbc-8078db374bc2"), "TaskBaseline9DurationEstimated", "TB_BASE_DUR_IS_ESTIMATE_9", 25029, 17, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("71b9f1c4-5a4f-473b-b96d-5cd2d260ab19"), "TaskBaseline10DurationEstimated", "TB_BASE_DUR_IS_ESTIMATE_10", 25030, 17, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaselineFinish, "TaskBaselineFinish", "TB_BASE_FINISH_0", 21064, 4, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("4162d287-3b2c-49fd-a63e-692172b790f0"), "TaskBaseline1Finish", "TB_BASE_FINISH_1", 25031, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("a8601e59-89b8-4279-8dd5-fe98d1606a1e"), "TaskBaseline2Finish", "TB_BASE_FINISH_2", 25032, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("d73daa4b-6ad7-41c0-94c1-9faf349da809"), "TaskBaseline3Finish", "TB_BASE_FINISH_3", 25033, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("e2013802-efec-4459-b516-7f1328cc511e"), "TaskBaseline4Finish", "TB_BASE_FINISH_4", 25034, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("f3fbfb01-70d4-46bc-835a-c60146377b24"), "TaskBaseline5Finish", "TB_BASE_FINISH_5", 25035, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("fce06a50-2f98-4d00-a6b3-79c4b98157f5"), "TaskBaseline6Finish", "TB_BASE_FINISH_6", 25036, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("9805f8d6-1ace-49ad-8760-5a6555fe7916"), "TaskBaseline7Finish", "TB_BASE_FINISH_7", 25037, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("5714c64e-65db-4b10-b1bd-833c8482c038"), "TaskBaseline8Finish", "TB_BASE_FINISH_8", 25038, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("85237523-1719-4245-9671-91edd89ee07d"), "TaskBaseline9Finish", "TB_BASE_FINISH_9", 25039, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("d466db42-c6a5-4c1c-b2f1-c4f594e9f246"), "TaskBaseline10Finish", "TB_BASE_FINISH_10", 25040, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaselineStart, "TaskBaselineStart", "TB_BASE_START_0", 21065, 4, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("c8424756-0f3e-4143-a6b2-af4abc084af5"), "TaskBaseline1Start", "TB_BASE_START_1", 25041, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("e3c4e56f-2d87-4cb5-a2b1-0092c036cdc9"), "TaskBaseline2Start", "TB_BASE_START_2", 25042, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("808c67bd-183b-458b-861b-76326b4bac4e"), "TaskBaseline3Start", "TB_BASE_START_3", 25043, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("134b737e-77d5-4978-a307-0216fdee15b5"), "TaskBaseline4Start", "TB_BASE_START_4", 25044, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("72d5639a-c754-4568-85d4-94a7475059d6"), "TaskBaseline5Start", "TB_BASE_START_5", 25045, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("6dd6b030-76d8-4596-b392-c32b9a375cb8"), "TaskBaseline6Start", "TB_BASE_START_6", 25046, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("6e352fad-d35d-4e0d-92ac-a8ed121bc790"), "TaskBaseline7Start", "TB_BASE_START_7", 25047, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("a18e87c7-bc69-4491-83fc-1847546c1b55"), "TaskBaseline8Start", "TB_BASE_START_8", 25048, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("1286d8bf-5e5b-4e5a-9e25-8583401ceeb4"), "TaskBaseline9Start", "TB_BASE_START_9", 25049, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("e3628018-8a0f-4060-8316-e6bdee32172f"), "TaskBaseline10Start", "TB_BASE_START_10", 25050, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaselineEstimatedFinish, "TaskBaselineEstimatedFinish", "TB_BASE_EST_FINISH_0", 25352, 4, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline1EstimatedFinish, "TaskBaseline1EstimatedFinish", "TB_BASE_EST_FINISH_1", 25331, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline2EstimatedFinish, "TaskBaseline2EstimatedFinish", "TB_BASE_EST_FINISH_2", 25332, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline3EstimatedFinish, "TaskBaseline3EstimatedFinish", "TB_BASE_EST_FINISH_3", 25333, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline4EstimatedFinish, "TaskBaseline4EstimatedFinish", "TB_BASE_EST_FINISH_4", 25334, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline5EstimatedFinish, "TaskBaseline5EstimatedFinish", "TB_BASE_EST_FINISH_5", 25335, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline6EstimatedFinish, "TaskBaseline6EstimatedFinish", "TB_BASE_EST_FINISH_6", 25336, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline7EstimatedFinish, "TaskBaseline7EstimatedFinish", "TB_BASE_EST_FINISH_7", 25337, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline8EstimatedFinish, "TaskBaseline8EstimatedFinish", "TB_BASE_EST_FINISH_8", 25338, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline9EstimatedFinish, "TaskBaseline9EstimatedFinish", "TB_BASE_EST_FINISH_9", 25339, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline10EstimatedFinish, "TaskBaseline10EstimatedFinish", "TB_BASE_EST_FINISH_10", 25340, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaselineEstimatedStart, "TaskBaselineEstimatedStart", "TB_BASE_EST_START_0", 25353, 4, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline1EstimatedStart, "TaskBaseline1EstimatedStart", "TB_BASE_EST_START_1", 25341, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline2EstimatedStart, "TaskBaseline2EstimatedStart", "TB_BASE_EST_START_2", 25342, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline3EstimatedStart, "TaskBaseline3EstimatedStart", "TB_BASE_EST_START_3", 25343, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline4EstimatedStart, "TaskBaseline4EstimatedStart", "TB_BASE_EST_START_4", 25344, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline5EstimatedStart, "TaskBaseline5EstimatedStart", "TB_BASE_EST_START_5", 25345, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline6EstimatedStart, "TaskBaseline6EstimatedStart", "TB_BASE_EST_START_6", 25346, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline7EstimatedStart, "TaskBaseline7EstimatedStart", "TB_BASE_EST_START_7", 25347, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline8EstimatedStart, "TaskBaseline8EstimatedStart", "TB_BASE_EST_START_8", 25348, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline9EstimatedStart, "TaskBaseline9EstimatedStart", "TB_BASE_EST_START_9", 25349, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaseline10EstimatedStart, "TaskBaseline10EstimatedStart", "TB_BASE_EST_START_10", 25350, 4, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("655F655A-6582-4b9a-8FB9-4FCC7C678631"), "TaskBaselineCommitmentFinish", "TB_BASE_COMMITMENT_FINISH_0", 23000, 4, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("1E0E6597-CA5D-4530-AEBD-16AFFF372D82"), "TaskBaseline1CommitmentFinish", "TB_BASE_COMMITMENT_FINISH_1", 26310, 4, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("365BA1A9-B49A-4abd-8968-39F77023C722"), "TaskBaseline2CommitmentFinish", "TB_BASE_COMMITMENT_FINISH_2", 26311, 4, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("DC57C0C0-395D-483a-B4C1-1A1EDC7A755D"), "TaskBaseline3CommitmentFinish", "TB_BASE_COMMITMENT_FINISH_3", 26312, 4, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("1F66B165-335E-4535-86EC-48D693458DC9"), "TaskBaseline4CommitmentFinish", "TB_BASE_COMMITMENT_FINISH_4", 26313, 4, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("4AD7C6DA-EDD6-4f25-BF0A-64917D45C58F"), "TaskBaseline5CommitmentFinish", "TB_BASE_COMMITMENT_FINISH_5", 26314, 4, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("6A0F108F-76FD-43a1-B7AA-68D95B34B369"), "TaskBaseline6CommitmentFinish", "TB_BASE_COMMITMENT_FINISH_6", 26315, 4, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("D35AA71A-4D27-4e57-A18A-A236406F64AE"), "TaskBaseline7CommitmentFinish", "TB_BASE_COMMITMENT_FINISH_7", 26316, 4, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("C26BD5A6-2813-40da-BA3F-E36F03A7CFFC"), "TaskBaseline8CommitmentFinish", "TB_BASE_COMMITMENT_FINISH_8", 26317, 4, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("C0653F0D-114D-4c72-AA43-D5F04B1BBD1E"), "TaskBaseline9CommitmentFinish", "TB_BASE_COMMITMENT_FINISH_9", 26318, 4, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("2AD6BEE6-AF04-44c4-9732-CF32D71DAEE0"), "TaskBaseline10CommitmentFinish", "TB_BASE_COMMITMENT_FINISH_10", 26319, 4, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("C9EA7B68-5C57-440d-8695-F6AC13E1D736"), "TaskBaselineCommitmentStart", "TB_BASE_COMMITMENT_START_0", 23001, 4, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("06F36123-22DE-4286-94DD-EEB6513D8C07"), "TaskBaseline1CommitmentStart", "TB_BASE_COMMITMENT_START_1", 26300, 4, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("2B2E3B34-4193-4a1e-B675-9D89BCBDD208"), "TaskBaseline2CommitmentStart", "TB_BASE_COMMITMENT_START_2", 26301, 4, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("2EEB55EF-4AEB-4bf9-A532-E7E5CC0E2AA5"), "TaskBaseline3CommitmentStart", "TB_BASE_COMMITMENT_START_3", 26302, 4, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("A2E83579-E344-4297-81D1-17142DC0CC14"), "TaskBaseline4CommitmentStart", "TB_BASE_COMMITMENT_START_4", 26303, 4, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("819C7694-8E10-4d14-9E4A-4943B779A783"), "TaskBaseline5CommitmentStart", "TB_BASE_COMMITMENT_START_5", 26304, 4, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("3B1EABCA-6B10-4d96-BBC3-9EA12100B9D6"), "TaskBaseline6CommitmentStart", "TB_BASE_COMMITMENT_START_6", 26305, 4, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("37205B93-ECDD-4621-A6DA-348F47830F6C"), "TaskBaseline7CommitmentStart", "TB_BASE_COMMITMENT_START_7", 26306, 4, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("7AFD6CDE-0455-4877-890B-7CF91355EA0C"), "TaskBaseline8CommitmentStart", "TB_BASE_COMMITMENT_START_8", 26307, 4, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("02F46DF5-020C-4fb2-8B8B-28C5ED1C10D0"), "TaskBaseline9CommitmentStart", "TB_BASE_COMMITMENT_START_9", 26308, 4, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("A292A726-061E-459d-978E-FD9AAADFC967"), "TaskBaseline10CommitmentStart", "TB_BASE_COMMITMENT_START_10", 26309, 4, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.TaskBaselineWork, "TaskBaselineWork", "TB_BASE_WORK_0", 21066, 8, ViewTableUID.Task, 1, 1, 1, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("7152813d-6bbf-45d9-a254-aec18dd51699"), "TaskBaseline1Work", "TB_BASE_WORK_1", 25051, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("78cdeec8-8e3d-483d-99ac-96d3b61e4bb5"), "TaskBaseline2Work", "TB_BASE_WORK_2", 25052, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("6bc2fbb6-5af8-45c6-8962-9b881bfa76c4"), "TaskBaseline3Work", "TB_BASE_WORK_3", 25053, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("4d56f9e2-fbfc-4f8b-a252-01979fcf3989"), "TaskBaseline4Work", "TB_BASE_WORK_4", 25054, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("5a181ac9-f480-4342-9abf-9e459a01bb26"), "TaskBaseline5Work", "TB_BASE_WORK_5", 25055, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("ede7c06e-f5bc-4a90-acee-923bc2c851ad"), "TaskBaseline6Work", "TB_BASE_WORK_6", 25056, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("19d3ea54-f7fb-4991-ab34-59e4d0e334e6"), "TaskBaseline7Work", "TB_BASE_WORK_7", 25057, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("7b89a8b0-5f17-4635-a40c-67108744a607"), "TaskBaseline8Work", "TB_BASE_WORK_8", 25058, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("567c668d-d638-49c0-b977-8c61144bad72"), "TaskBaseline9Work", "TB_BASE_WORK_9", 25059, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("b606cf7b-93ce-454b-8bab-cd0b0c2d4f01"), "TaskBaseline10Work", "TB_BASE_WORK_10", 25060, 8, ViewTableUID.Task, 1, 1, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("D8FEEC81-E0FC-4285-BD6D-E7E483AA472B"), "AssignmentBudgetBaselineWork", "AB_BASE_BUDGET_WORK_0", 21363, 8, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("A65C9F87-6FDC-4c9b-A0ED-D5DC7378E0B1"), "AssignmentBudgetBaseline1Work", "AB_BASE_BUDGET_WORK_1", 25311, 8, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("6FA75F32-A8BB-4ef5-8109-46008F466360"), "AssignmentBudgetBaseline2Work", "AB_BASE_BUDGET_WORK_2", 25312, 8, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("85B8503C-36DB-4cce-85F9-4A3E721B8899"), "AssignmentBudgetBaseline3Work", "AB_BASE_BUDGET_WORK_3", 25313, 8, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("9B1C0F1A-A9FD-4dbb-A920-E5F704CEDF6C"), "AssignmentBudgetBaseline4Work", "AB_BASE_BUDGET_WORK_4", 25314, 8, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("BDED1D31-37A6-438c-B194-6262EA51D00A"), "AssignmentBudgetBaseline5Work", "AB_BASE_BUDGET_WORK_5", 25315, 8, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("12D99AF6-A9B3-41c9-891D-B11C3C55F992"), "AssignmentBudgetBaseline6Work", "AB_BASE_BUDGET_WORK_6", 25316, 8, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("54B663EB-21E9-4e24-A254-088DCB79B6A8"), "AssignmentBudgetBaseline7Work", "AB_BASE_BUDGET_WORK_7", 25317, 8, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("CE4A8BEC-52E9-41ab-BFB0-ED2552E1E0F2"), "AssignmentBudgetBaseline8Work", "AB_BASE_BUDGET_WORK_8", 25318, 8, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("6289E119-D96A-47f3-9837-D29C2DF149F8"), "AssignmentBudgetBaseline9Work", "AB_BASE_BUDGET_WORK_9", 25319, 8, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("71BE7943-B99D-4eef-9FA1-EDE6DD59B04A"), "AssignmentBudgetBaseline10Work", "AB_BASE_BUDGET_WORK_10", 25320, 8, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("468FA259-899F-4254-A0A8-3CACA106A7D6"), "AssignmentBudgetBaselineCost", "AB_BASE_BUDGET_COST_0", 21362, 9, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("8869392A-FD71-435b-A540-428E7C8C9120"), "AssignmentBudgetBaseline1Cost", "AB_BASE_BUDGET_COST_1", 25301, 9, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("005B37C3-FE3F-49f2-96C3-167C94AF3A4E"), "AssignmentBudgetBaseline2Cost", "AB_BASE_BUDGET_COST_2", 25302, 9, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("CE589284-F6A5-4c2e-B35F-61E712E9A7FC"), "AssignmentBudgetBaseline3Cost", "AB_BASE_BUDGET_COST_3", 25303, 9, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("4C33E4DF-E91D-4001-8122-5390C783F013"), "AssignmentBudgetBaseline4Cost", "AB_BASE_BUDGET_COST_4", 25304, 9, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("FF37BFC9-AD49-4818-83D1-38308B0732C4"), "AssignmentBudgetBaseline5Cost", "AB_BASE_BUDGET_COST_5", 25305, 9, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("AADA355A-CB15-4805-A78E-730217C01FD4"), "AssignmentBudgetBaseline6Cost", "AB_BASE_BUDGET_COST_6", 25306, 9, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("E1ACFBFC-FA7B-427f-8DFD-DF4E80140C76"), "AssignmentBudgetBaseline7Cost", "AB_BASE_BUDGET_COST_7", 25307, 9, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("65AE626E-E757-4acf-8A7D-9817BE60D1C7"), "AssignmentBudgetBaseline8Cost", "AB_BASE_BUDGET_COST_8", 25308, 9, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("3AE56415-C20E-42cd-836A-0DD6AEE0B48D"), "AssignmentBudgetBaseline9Cost", "AB_BASE_BUDGET_COST_9", 25309, 9, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("CB08A50E-57FA-44b4-999C-325795974A21"), "AssignmentBudgetBaseline10Cost", "AB_BASE_BUDGET_COST_10", 25310, 9, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(FieldUID.AssignmentBaseFinish, "AssignmentBaselineFinish", "AB_BASE_FINISH_0", 21064, 4, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("13721085-891f-4db6-a8c8-d5ff00eaa3f0"), "AssignmentBaseline1Finish", "AB_BASE_FINISH_1", 22031, 4, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("fca6c23c-c3dc-4dc6-9e51-9a770fa66500"), "AssignmentBaseline2Finish", "AB_BASE_FINISH_2", 22032, 4, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("1e7900cc-84b2-4120-a8ce-e8aa3d190db9"), "AssignmentBaseline3Finish", "AB_BASE_FINISH_3", 22033, 4, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("492462b8-1975-4515-b1ef-696107f88760"), "AssignmentBaseline4Finish", "AB_BASE_FINISH_4", 22034, 4, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("b726551b-ce3c-446a-8d59-36f88f36b7d7"), "AssignmentBaseline5Finish", "AB_BASE_FINISH_5", 22035, 4, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("a4b422eb-92c3-463a-ac16-4ed26217cc9b"), "AssignmentBaseline6Finish", "AB_BASE_FINISH_6", 22036, 4, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("1ce0194d-31c9-4f4d-97ab-89c8d59896bc"), "AssignmentBaseline7Finish", "AB_BASE_FINISH_7", 22037, 4, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("fc6b4890-37fd-4593-8da1-9ab62f31d93c"), "AssignmentBaseline8Finish", "AB_BASE_FINISH_8", 22038, 4, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("7216dfef-efb7-4789-aa6f-4d4e31a15026"), "AssignmentBaseline9Finish", "AB_BASE_FINISH_9", 22039, 4, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("8cf8ad9e-c03d-4194-879c-ef310523beeb"), "AssignmentBaseline10Finish", "AB_BASE_FINISH_10", 22040, 4, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.AssignmentBaseWork, "AssignmentBaselineWork", "AB_BASE_WORK_0", 21066, 8, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("53ccc32c-5c4a-451a-85d9-a70d1b6f390c"), "AssignmentBaseline1Work", "AB_BASE_WORK_1", 22001, 8, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("26763893-5b3b-44cf-b766-671db6e30705"), "AssignmentBaseline2Work", "AB_BASE_WORK_2", 22002, 8, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("1f9c7d1b-6435-4e39-b886-24b1338d73f9"), "AssignmentBaseline3Work", "AB_BASE_WORK_3", 22003, 8, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("aee576fd-278e-4f1b-9ac5-8d43bcdb74b6"), "AssignmentBaseline4Work", "AB_BASE_WORK_4", 22004, 8, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("e60aa67a-75bc-4c63-ac77-622b763e82c8"), "AssignmentBaseline5Work", "AB_BASE_WORK_5", 22005, 8, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("6fca4b59-9ef2-41fa-ae05-fed109d8a866"), "AssignmentBaseline6Work", "AB_BASE_WORK_6", 22006, 8, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("e8b2a856-f179-4cc5-9393-d7348cb23d27"), "AssignmentBaseline7Work", "AB_BASE_WORK_7", 22007, 8, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("21256738-c2f9-407c-8d6a-4a5b5da78811"), "AssignmentBaseline8Work", "AB_BASE_WORK_8", 22008, 8, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("76e1a7ac-e4bf-4840-978c-5c77c1b173f9"), "AssignmentBaseline9Work", "AB_BASE_WORK_9", 22009, 8, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("b493b1d1-f813-42b3-9afd-059ecb78014f"), "AssignmentBaseline10Work", "AB_BASE_WORK_10", 22010, 8, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.AssignmentBaseCost, "AssignmentBaselineCost", "AB_BASE_COST_0", 21062, 9, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("bc996f57-722f-4a3d-a392-1fa1031c2660"), "AssignmentBaseline1Cost", "AB_BASE_COST_1", 22011, 9, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("3e53713b-7a6f-4ed0-8631-937443496c4e"), "AssignmentBaseline2Cost", "AB_BASE_COST_2", 22012, 9, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("ec6d0da4-c2fe-484d-bf6c-bf88c8275250"), "AssignmentBaseline3Cost", "AB_BASE_COST_3", 22013, 9, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("aef22b25-72e9-412e-b4de-640cf50d3070"), "AssignmentBaseline4Cost", "AB_BASE_COST_4", 22014, 9, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("13414c47-4601-444c-95ef-3934384eab09"), "AssignmentBaseline5Cost", "AB_BASE_COST_5", 22015, 9, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("7a9622e7-1168-449a-afb4-1e5a2eb42dfc"), "AssignmentBaseline6Cost", "AB_BASE_COST_6", 22016, 9, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("8784c93b-035c-4e89-af6d-92cd11d144f5"), "AssignmentBaseline7Cost", "AB_BASE_COST_7", 22017, 9, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("3386d775-d426-4482-b10c-09512b11297e"), "AssignmentBaseline8Cost", "AB_BASE_COST_8", 22018, 9, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("6587cdea-af54-43b3-a283-82a9fe74024d"), "AssignmentBaseline9Cost", "AB_BASE_COST_9", 22019, 9, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("6d177c64-e1c0-45ce-b63b-f6125d0e1244"), "AssignmentBaseline10Cost", "AB_BASE_COST_10", 22020, 9, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(FieldUID.AssignmentBaseStart, "AssignmentBaselineStart", "AB_BASE_START_0", 21065, 4, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("103e88d4-2f06-4a6b-ae11-1162ddb183d0"), "AssignmentBaseline1Start", "AB_BASE_START_1", 22021, 4, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("a51d608a-20dc-4603-858c-c3739243e8ed"), "AssignmentBaseline2Start", "AB_BASE_START_2", 22022, 4, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("00925a39-31c3-455f-927a-9d90be4419c7"), "AssignmentBaseline3Start", "AB_BASE_START_3", 22023, 4, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("1122e173-e573-4c07-92b7-67526b2ec694"), "AssignmentBaseline4Start", "AB_BASE_START_4", 22024, 4, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("48abe1c7-9502-4d8d-a364-fabe9402efe2"), "AssignmentBaseline5Start", "AB_BASE_START_5", 22025, 4, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("fe20dd8b-a4c4-429e-bbd7-5b72dc7179cc"), "AssignmentBaseline6Start", "AB_BASE_START_6", 22026, 4, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("98dfba16-b97f-4e5c-9485-a76690a9e6ab"), "AssignmentBaseline7Start", "AB_BASE_START_7", 22027, 4, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("f943c9be-32f3-4670-a3c8-f68f4e715acc"), "AssignmentBaseline8Start", "AB_BASE_START_8", 22028, 4, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("0b3c29d9-4bd2-4fd5-91ac-396ad2a47858"), "AssignmentBaseline9Start", "AB_BASE_START_9", 22029, 4, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("55300627-7d9f-46de-a9c9-3da2e430810f"), "AssignmentBaseline10Start", "AB_BASE_START_10", 22030, 4, ViewTableUID.Assn, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(FieldUID.ResourceBaselineCost, "ResourceBaselineCost", "RB_BASE_COST_0", 21062, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("7aa74c40-c8c3-4037-974b-276712b34292"), "ResourceBaseline1Cost", "RB_BASE_COST_1", 26001, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("10b92c1d-a60e-4a0e-b14c-79b1b4be04c8"), "ResourceBaseline2Cost", "RB_BASE_COST_2", 26002, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("d7d93c1f-ccc2-4382-b9b4-ffedde1aad2d"), "ResourceBaseline3Cost", "RB_BASE_COST_3", 26003, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("fa12324b-91dd-4b75-981b-31ac36229dbb"), "ResourceBaseline4Cost", "RB_BASE_COST_4", 26004, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("7246dcbb-3c7e-44ff-a162-eacdcaea3da1"), "ResourceBaseline5Cost", "RB_BASE_COST_5", 26005, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("d9b6c845-897f-46ed-a47e-e5c611d73e54"), "ResourceBaseline6Cost", "RB_BASE_COST_6", 26006, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("929c27ac-beea-49c8-a4e0-52d008f24b3c"), "ResourceBaseline7Cost", "RB_BASE_COST_7", 26007, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("f2b0d067-5800-480e-8652-1a0cf6a4d0a9"), "ResourceBaseline8Cost", "RB_BASE_COST_8", 26008, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("fdbfe591-29cb-4f37-b78f-1187a70fc174"), "ResourceBaseline9Cost", "RB_BASE_COST_9", 26009, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("f8bbdf96-d96e-442f-be3e-8e034c968048"), "ResourceBaseline10Cost", "RB_BASE_COST_10", 26010, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(FieldUID.ResourceBaselineWork, "ResourceBaselineWork", "RB_BASE_WORK_0", 21066, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("2bddd74b-f89e-4111-bdc2-e80d99c6e9c1"), "ResourceBaseline1Work", "RB_BASE_WORK_1", 26031, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("e2f905cb-b972-4e81-b76b-6ecf12488586"), "ResourceBaseline2Work", "RB_BASE_WORK_2", 26032, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("4b7e15b4-3099-4ace-b368-321ee296a2a4"), "ResourceBaseline3Work", "RB_BASE_WORK_3", 26033, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("c0039a16-6b9c-43c1-86f7-261194a11be9"), "ResourceBaseline4Work", "RB_BASE_WORK_4", 26034, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("1fd41ce9-14da-4ac8-852b-c5ae6b9e3b06"), "ResourceBaseline5Work", "RB_BASE_WORK_5", 26035, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("15335b38-3e8d-416d-98b6-d61ed64fd9f7"), "ResourceBaseline6Work", "RB_BASE_WORK_6", 26036, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("0e3e22f1-687e-4955-bdfc-6611632eafc9"), "ResourceBaseline7Work", "RB_BASE_WORK_7", 26037, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("9e85db65-78ae-4804-9e8b-6eb9e1463977"), "ResourceBaseline8Work", "RB_BASE_WORK_8", 26038, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("da91ecf9-7580-4e4d-8e66-2e23f280043d"), "ResourceBaseline9Work", "RB_BASE_WORK_9", 26039, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("6a7b4158-2037-406f-8e26-88406133906b"), "ResourceBaseline10Work", "RB_BASE_WORK_10", 26040, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("1D38CF5F-5B7A-40d7-A41D-BDB6FA45DB17"), "ResourceBudgetBaselineWork", "RB_BASE_BUDGET_WORK_0", 21363, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("E4004E50-0CE7-4387-906B-761F90995466"), "ResourceBudgetBaseline1Work", "RB_BASE_BUDGET_WORK_1", 25311, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("5EFB6E77-EB8E-4c7e-86BE-989BA48FDEF2"), "ResourceBudgetBaseline2Work", "RB_BASE_BUDGET_WORK_2", 25312, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("673E4DAA-D7A1-4577-8DCB-2846E26F9555"), "ResourceBudgetBaseline3Work", "RB_BASE_BUDGET_WORK_3", 25313, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("F68DF9C0-5774-4922-B8B5-F654A8DE2203"), "ResourceBudgetBaseline4Work", "RB_BASE_BUDGET_WORK_4", 25314, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("E0D45BF6-3734-4c62-8D1E-829F1ED8C5B0"), "ResourceBudgetBaseline5Work", "RB_BASE_BUDGET_WORK_5", 25315, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("7DCBBA96-F328-4ff7-AE67-4EC211C4D22E"), "ResourceBudgetBaseline6Work", "RB_BASE_BUDGET_WORK_6", 25316, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("79FA0C25-5C4E-4646-A2A3-B23C172E2663"), "ResourceBudgetBaseline7Work", "RB_BASE_BUDGET_WORK_7", 25317, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("FD56F574-F21B-4998-9739-56E5410370FC"), "ResourceBudgetBaseline8Work", "RB_BASE_BUDGET_WORK_8", 25318, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("FB8C0E67-7F78-48f9-9651-82D7FA65B889"), "ResourceBudgetBaseline9Work", "RB_BASE_BUDGET_WORK_9", 25319, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("2E8B6AB1-ACE8-46c9-8859-8AB9D533613D"), "ResourceBudgetBaseline10Work", "RB_BASE_BUDGET_WORK_10", 25320, 8, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 2),
		new StaticViewFieldData(new Guid("3001C182-1DBC-4aa4-B684-C095FDB6BF8C"), "ResourceBudgetBaselineCost", "RB_BASE_BUDGET_COST_0", 21362, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("16FE8AF0-5AC1-467a-9758-42DC78F2EA71"), "ResourceBudgetBaseline1Cost", "RB_BASE_BUDGET_COST_1", 25301, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("D6831A1A-0D05-4960-8F13-B985ECB6A133"), "ResourceBudgetBaseline2Cost", "RB_BASE_BUDGET_COST_2", 25302, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("F3D15598-D023-485b-85F6-12F1A9CD1423"), "ResourceBudgetBaseline3Cost", "RB_BASE_BUDGET_COST_3", 25303, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("EB109BD7-7AA9-49c3-BE4D-7629052AE710"), "ResourceBudgetBaseline4Cost", "RB_BASE_BUDGET_COST_4", 25304, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("48A61E10-2078-44f8-98B1-849554CB73B5"), "ResourceBudgetBaseline5Cost", "RB_BASE_BUDGET_COST_5", 25305, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("96D9A2ED-537B-495e-8323-A1B6AD7711D2"), "ResourceBudgetBaseline6Cost", "RB_BASE_BUDGET_COST_6", 25306, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("89794C5D-2EAA-4577-AE98-38CB6A0BD006"), "ResourceBudgetBaseline7Cost", "RB_BASE_BUDGET_COST_7", 25307, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("D8A5C6E9-E9D3-4b73-8060-0EECC98F37BF"), "ResourceBudgetBaseline8Cost", "RB_BASE_BUDGET_COST_8", 25308, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("84969C8A-4C36-45d1-BE23-8B10204E9484"), "ResourceBudgetBaseline9Cost", "RB_BASE_BUDGET_COST_9", 25309, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("C631E13E-4C9B-488e-88B4-DF651F61F2A1"), "ResourceBudgetBaseline10Cost", "RB_BASE_BUDGET_COST_10", 25310, 9, ViewTableUID.Res, 1, 0, 0, 0, 0, 0, 0, 3),
		new StaticViewFieldData(new Guid("0bcc9ea3-949c-4263-9fd1-fd23ef20e1a5"), "TaskDuration1Estimated", "", 21003, 17, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("3b576c41-4dea-496f-b765-ba3ad43386d2"), "TaskDuration10Estimated", "", 21004, 17, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("a144ed0c-aad1-4600-ac1a-58d8e62c4300"), "TaskDuration2Estimated", "", 21005, 17, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("5ce20906-b802-4365-984c-6144494bab1f"), "TaskDuration3Estimated", "", 21006, 17, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("0155ecc5-15ec-495c-8cd5-f3f864a4a39d"), "TaskDuration4Estimated", "", 21007, 17, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("2d985755-7316-4cfb-9384-93bdf9f0e8e4"), "TaskDuration5Estimated", "", 21008, 17, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("6964a2b6-396d-4f26-b165-23b7c8d63e2c"), "TaskDuration6Estimated", "", 21009, 17, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("d4f09c80-92c2-48d9-a1a8-d08c6bca7e69"), "TaskDuration7Estimated", "", 21010, 17, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("773c7ee0-4527-4afd-9537-2257f62c0f39"), "TaskDuration8Estimated", "", 21011, 17, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("ef2cb20b-8780-4ba7-bd29-4b4f5a809469"), "TaskDuration9Estimated", "", 21012, 17, ViewTableUID.Task, 1, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("b2304472-2b30-42e8-a81f-aefbc61eff50"), "TS_LINE_CACHED_PROJ_NAME", "TS_LINE_CACHED_PROJ_NAME", 26462, 21, Guid.Empty, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("4167d08f-10d2-473d-8020-c6fd3b3a1afd"), "TS_LINE_CACHED_ASSIGN_NAME", "TS_LINE_CACHED_ASSIGN_NAME", 26463, 21, Guid.Empty, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("fdb8cc9e-0538-4e01-bc29-b0efa5fb1e68"), "TS_LINE_COMMENT", "TS_LINE_COMMENT", 26464, 21, Guid.Empty, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("ef784920-0db6-4b29-bc3e-e3e016bf8af1"), "TS_LINE_CLASS_NAME", "TS_LINE_CLASS_NAME", 26465, 21, Guid.Empty, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("ac81a504-913a-4730-b02d-40529400d81a"), "TS_LINE_STATUS", "TS_LINE_STATUS", 26466, 47, Guid.Empty, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("64e49a33-f45c-4b36-8eac-9647e788c5d7"), "TS_LINE_STATUSMANAGER", "TS_LINE_STATUSMANAGER", 26468, 21, Guid.Empty, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("cccc4b76-30ac-40c5-bc98-ba73d3f06b19"), "TS_LINE_TASK_HIERARCHY", "TS_LINE_TASK_HIERARCHY", 26472, 21, Guid.Empty, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("0000C8D7-9B8D-491B-9F80-3662546E59F9"), "TASK_HIERARCHY", "TASK_HIERARCHY", 26472, 21, Guid.Empty, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(new Guid("32d03b8d-839a-4d05-86d7-b7bbe8afe74a"), "EnterpriseCost1", "EnterpriseCost1", 25064, 9, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("a3387364-8319-4d7a-8bff-e8acd3b988d0"), "EnterpriseCost2", "EnterpriseCost2", 25065, 9, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("df59a991-4302-492c-bdce-5b41023a4967"), "EnterpriseCost3", "EnterpriseCost3", 25066, 9, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("c1621ef7-d9c6-4f28-9216-9ac0b1bc35f4"), "EnterpriseCost4", "EnterpriseCost4", 25067, 9, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("ef4093ca-6c32-4a29-b1e4-c5056f85785d"), "EnterpriseCost5", "EnterpriseCost5", 25068, 9, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("10b51f37-a127-43bf-8c94-256e7b3096ce"), "EnterpriseCost6", "EnterpriseCost6", 25069, 9, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("a7d25518-bf10-462b-adee-6aa9ea5c2c04"), "EnterpriseCost7", "EnterpriseCost7", 25070, 9, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("60c2c9c4-4f81-464b-b73c-69531e24dcc4"), "EnterpriseCost8", "EnterpriseCost8", 25071, 9, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("af269e70-2b65-43bc-a1d5-946b461c290a"), "EnterpriseCost9", "EnterpriseCost9", 25072, 9, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("a05831ba-94a5-4439-9dfe-0005dbd5aa49"), "EnterpriseCost10", "EnterpriseCost10", 25073, 9, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("c9d6ed19-6442-45e3-84a6-155cb41d3ee8"), "EnterpriseDate1", "EnterpriseDate1", 25074, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("2540bcb2-ccb7-4224-8ce4-e00fd22436d1"), "EnterpriseDate2", "EnterpriseDate2", 25075, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("a46363a6-ee12-4af3-9636-03081b29c2b0"), "EnterpriseDate3", "EnterpriseDate3", 25076, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("30e24e30-18cd-45ac-9bc9-187b222f4e83"), "EnterpriseDate4", "EnterpriseDate4", 25077, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("ce052246-0ad9-441f-a5d7-d2d14569ce35"), "EnterpriseDate5", "EnterpriseDate5", 25078, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d25b27ef-8cb8-4218-9237-a150cffdb563"), "EnterpriseDate6", "EnterpriseDate6", 25079, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("4eb4af7d-3884-4430-bfb7-782b1e4e6727"), "EnterpriseDate7", "EnterpriseDate7", 25080, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("5d56fb48-86ff-4509-8926-f530ef315755"), "EnterpriseDate8", "EnterpriseDate8", 25081, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("6350dc3f-a952-494d-8f12-96a4d45b7e4e"), "EnterpriseDate9", "EnterpriseDate9", 25082, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("8097dd8b-bb24-4543-8071-c4ca03f4f065"), "EnterpriseDate10", "EnterpriseDate10", 25083, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("e14996e1-0f4d-4862-b913-e187f77386c6"), "EnterpriseDate11", "EnterpriseDate11", 25084, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("8af7339b-9c0c-4258-9e79-d6ed24e8d479"), "EnterpriseDate12", "EnterpriseDate12", 25085, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("25052eb3-6e01-4274-9a1a-9d26145640eb"), "EnterpriseDate13", "EnterpriseDate13", 25086, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("8c3eae43-fae4-4e82-b8f4-22f26a82729b"), "EnterpriseDate14", "EnterpriseDate14", 25087, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("552d8ff9-eb4a-41d0-8e91-ee1cfa15b29d"), "EnterpriseDate15", "EnterpriseDate15", 25088, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("7ae8897d-0d51-40a5-add0-805d75e82cb3"), "EnterpriseDate16", "EnterpriseDate16", 25089, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("a2788ccb-d3da-4a86-abc7-a5478083b2eb"), "EnterpriseDate17", "EnterpriseDate17", 25090, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("68359c41-7516-44db-8a7c-1a4e240c466f"), "EnterpriseDate18", "EnterpriseDate18", 25091, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("5f4f5c92-fd5a-42f2-abf8-6f3c111efc5c"), "EnterpriseDate19", "EnterpriseDate19", 25092, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("269d1cdd-f6f1-413b-859a-b81efe1a3bab"), "EnterpriseDate20", "EnterpriseDate20", 25093, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("c192c92a-4cab-427d-9787-91642f3d20f0"), "EnterpriseDate21", "EnterpriseDate21", 25094, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("a553cbfa-60e4-40ce-aef5-a3ed65f45d02"), "EnterpriseDate22", "EnterpriseDate22", 25095, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("04c44bb6-4296-4a37-acea-23691f74eb2c"), "EnterpriseDate23", "EnterpriseDate23", 25096, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("e1686371-68d6-45d3-a60e-a746ea82e363"), "EnterpriseDate24", "EnterpriseDate24", 25097, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("998e1194-f5e8-4329-b7ca-e438ae21038f"), "EnterpriseDate25", "EnterpriseDate25", 25098, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f203418c-fa60-4f9c-b866-9dec14eb8b01"), "EnterpriseDate26", "EnterpriseDate26", 25099, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("82b08cf2-89cb-4f51-b454-8b6700799c06"), "EnterpriseDate27", "EnterpriseDate27", 25100, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("7e4ec893-a6c0-4e19-a5d3-ce6ad2b39b7c"), "EnterpriseDate28", "EnterpriseDate28", 25101, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("1a810fb8-f509-42ba-8393-454d6b9cccf0"), "EnterpriseDate29", "EnterpriseDate29", 25102, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("ad0efdc1-90e0-41c6-a6ae-d0087e7cbc6f"), "EnterpriseDate30", "EnterpriseDate30", 25103, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d994869b-db34-4f83-8113-3258f4a698a7"), "EnterpriseDuration1", "EnterpriseDuration1", 25104, 6, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("c90c78df-2df9-4f2b-99fc-5deabd74efff"), "EnterpriseDuration2", "EnterpriseDuration2", 25105, 6, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("99ce55aa-5e77-4333-bd09-f87bcd310add"), "EnterpriseDuration3", "EnterpriseDuration3", 25106, 6, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("70cbb335-1e7e-4ead-a797-8560e26a4919"), "EnterpriseDuration4", "EnterpriseDuration4", 25107, 6, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d84e07c7-c5b0-458d-8664-a2b93f23f381"), "EnterpriseDuration5", "EnterpriseDuration5", 25108, 6, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("82f7379b-0021-4874-af14-05c85a026b54"), "EnterpriseDuration6", "EnterpriseDuration6", 25109, 6, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("779f3c27-d91d-4658-93e8-7e2edc5459fd"), "EnterpriseDuration7", "EnterpriseDuration7", 25110, 6, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("08648900-2292-457c-9f2a-376d837fa857"), "EnterpriseDuration8", "EnterpriseDuration8", 25111, 6, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("e4e51f3f-232c-4e3a-8d8f-3d2c1abd74b8"), "EnterpriseDuration9", "EnterpriseDuration9", 25112, 6, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("ce2d2bfd-526c-4628-8f50-a05564529c15"), "EnterpriseDuration10", "EnterpriseDuration10", 25113, 6, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("985e42cd-0b85-4c7c-8e24-8b51a2b30c2d"), "EnterpriseFlag1", "EnterpriseFlag1", 25114, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("ea7ea1e8-da55-473c-ac4e-12b2b5e93cab"), "EnterpriseFlag2", "EnterpriseFlag2", 25115, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("5639084d-27f9-4365-846c-14822924a5d0"), "EnterpriseFlag3", "EnterpriseFlag3", 25116, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("fea48022-6b89-4ff0-b8c0-db212929dd1b"), "EnterpriseFlag4", "EnterpriseFlag4", 25117, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("c439d0c0-7fb3-4ec5-9322-394e112b85be"), "EnterpriseFlag5", "EnterpriseFlag5", 25118, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("954660a6-7a8b-4cc3-a3fc-1b0fe6deaad3"), "EnterpriseFlag6", "EnterpriseFlag6", 25119, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("4105ba6a-922c-41ab-9f38-1093e98b693c"), "EnterpriseFlag7", "EnterpriseFlag7", 25120, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("4c73c1f7-700b-41cd-8867-4b83fb2de085"), "EnterpriseFlag8", "EnterpriseFlag8", 25121, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("7560d1f9-8e18-4e8a-bea8-f78acfeee04e"), "EnterpriseFlag9", "EnterpriseFlag9", 25122, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("491919d7-ad7e-453f-8318-4760e51ea729"), "EnterpriseFlag10", "EnterpriseFlag10", 25123, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("2ef35c95-33d6-4f53-94d4-f0b644ce7663"), "EnterpriseFlag11", "EnterpriseFlag11", 25124, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("9a977ce7-03d2-4006-859f-0e8a92378640"), "EnterpriseFlag12", "EnterpriseFlag12", 25125, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("b5423dbf-b1ca-43bc-be7f-f790c26dfc94"), "EnterpriseFlag13", "EnterpriseFlag13", 25126, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("8b9bf1cb-34cc-470d-818a-057f84fc4c73"), "EnterpriseFlag14", "EnterpriseFlag14", 25127, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d38d1b7e-4670-4b62-81c6-f2f439ee6a6a"), "EnterpriseFlag15", "EnterpriseFlag15", 25128, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("45332f99-cc4e-4c9c-8331-de237e8fdb89"), "EnterpriseFlag16", "EnterpriseFlag16", 25129, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("b90004de-189d-4a6f-8ba4-6ef0d853d28d"), "EnterpriseFlag17", "EnterpriseFlag17", 25130, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("e5006d2a-21a2-4be9-8f56-d6f86c81bf47"), "EnterpriseFlag18", "EnterpriseFlag18", 25131, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("7dcc32ed-c157-405b-8232-3f42f08c3437"), "EnterpriseFlag19", "EnterpriseFlag19", 25132, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("3998892c-7d01-486d-83fe-468636219d78"), "EnterpriseFlag20", "EnterpriseFlag20", 25133, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("12b16dc8-f281-4aaf-ae0e-2c883aba427a"), "EnterpriseNumber1", "EnterpriseNumber1", 25134, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("a3c42dd9-82df-4ec8-8571-4b741130746c"), "EnterpriseNumber2", "EnterpriseNumber2", 25135, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("1ce97a34-d8b2-47c0-8a7c-ec630155ebd7"), "EnterpriseNumber3", "EnterpriseNumber3", 25136, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("caae5f6e-f273-4b95-bca3-630a424148ec"), "EnterpriseNumber4", "EnterpriseNumber4", 25137, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("0af11d36-b071-4a32-b4fd-4ea15ecbb77b"), "EnterpriseNumber5", "EnterpriseNumber5", 25138, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("0b908d00-b2b5-4341-95cc-ea368aebbcf0"), "EnterpriseNumber6", "EnterpriseNumber6", 25139, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("31054495-bee3-4f7e-ac4c-189baf2f918f"), "EnterpriseNumber7", "EnterpriseNumber7", 25140, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("681400df-a46d-4a23-928b-00dc4a5b47c9"), "EnterpriseNumber8", "EnterpriseNumber8", 25141, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("7b258b74-0a20-4882-aaa1-cbdf4d76747c"), "EnterpriseNumber9", "EnterpriseNumber9", 25142, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("ef7e0066-d0ee-42f3-9838-02acd788e21c"), "EnterpriseNumber10", "EnterpriseNumber10", 25143, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("34d36cdb-76db-4771-9464-02baaa719c76"), "EnterpriseNumber11", "EnterpriseNumber11", 25144, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("c2f8696b-9bd7-498c-bfc5-3d6a1cf7afe9"), "EnterpriseNumber12", "EnterpriseNumber12", 25145, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("8e5e5124-3443-41d5-be80-ca2cdb7e9ffd"), "EnterpriseNumber13", "EnterpriseNumber13", 25146, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("9b9f602b-a0a4-40fc-8472-5f872b6803cb"), "EnterpriseNumber14", "EnterpriseNumber14", 25147, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("42f4f6c2-ed69-48d7-a968-75328770a2fa"), "EnterpriseNumber15", "EnterpriseNumber15", 25148, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("046408c9-d6d0-4ea2-aa50-ba0848a450e5"), "EnterpriseNumber16", "EnterpriseNumber16", 25149, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("09dfdd42-5912-4b77-b602-963615c6f8cb"), "EnterpriseNumber17", "EnterpriseNumber17", 25150, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("5907e99b-6121-414d-adca-54e904ec7a02"), "EnterpriseNumber18", "EnterpriseNumber18", 25151, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("46e36153-bb11-48ef-ac13-04596ee91a4d"), "EnterpriseNumber19", "EnterpriseNumber19", 25152, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("524a80bf-42f1-4128-bd31-983cfa50893c"), "EnterpriseNumber20", "EnterpriseNumber20", 25153, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("fbe46bcf-cd9c-4b36-b492-efeb6f19ae26"), "EnterpriseNumber21", "EnterpriseNumber21", 25154, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("9ab1defa-8e8f-4561-b443-65a22f02197f"), "EnterpriseNumber22", "EnterpriseNumber22", 25155, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("cae967c1-2a2e-48e0-9a8a-d23162951f01"), "EnterpriseNumber23", "EnterpriseNumber23", 25156, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("996cd5c3-fabf-41a7-abae-84cc99aef02f"), "EnterpriseNumber24", "EnterpriseNumber24", 25157, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("113e2545-1b0b-43f8-9fb0-741975509d1d"), "EnterpriseNumber25", "EnterpriseNumber25", 25158, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("ec84cb3c-4d0e-4dc4-92e4-09c2b7dbac45"), "EnterpriseNumber26", "EnterpriseNumber26", 25159, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("5c221828-f5cf-4b46-bfab-de0e14241a2a"), "EnterpriseNumber27", "EnterpriseNumber27", 25160, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("3128a17a-fccc-46bd-9af7-aab0ca74fcf7"), "EnterpriseNumber28", "EnterpriseNumber28", 25161, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("52f41e8b-cdbf-44c7-bc97-80e3d2e3fc55"), "EnterpriseNumber29", "EnterpriseNumber29", 25162, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("37cf0ed6-2e94-4c6a-b6cd-e670435dc04d"), "EnterpriseNumber30", "EnterpriseNumber30", 25163, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("25f4e391-650b-41cf-ab2e-1eb675640b49"), "EnterpriseNumber31", "EnterpriseNumber31", 25164, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("fee7aba8-f494-4586-8bc5-a342955e9be1"), "EnterpriseNumber32", "EnterpriseNumber32", 25165, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("7283ead2-0baf-4ccd-b0c7-522a6b5546ae"), "EnterpriseNumber33", "EnterpriseNumber33", 25166, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d616abec-7a6f-48f4-be28-dd7e98c8559f"), "EnterpriseNumber34", "EnterpriseNumber34", 25167, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("03e2ab98-8f04-4d22-b126-27a5875ec666"), "EnterpriseNumber35", "EnterpriseNumber35", 25168, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("9132360a-97a5-4275-bcc3-6a00087806b3"), "EnterpriseNumber36", "EnterpriseNumber36", 25169, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f2b6164c-7efc-487e-98c1-f1041e8ae019"), "EnterpriseNumber37", "EnterpriseNumber37", 25170, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("83969341-7462-4fe7-80fb-923b3cf9b616"), "EnterpriseNumber38", "EnterpriseNumber38", 25171, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("fa1b8861-f3b8-4c09-9727-2778ad091f79"), "EnterpriseNumber39", "EnterpriseNumber39", 25172, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d803dd10-c417-4362-bd94-ff9bdd786a87"), "EnterpriseNumber40", "EnterpriseNumber40", 25173, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("bef07c5b-b1bf-48a1-94f1-9dea7f7638f2"), "EnterpriseOutlineCode1", "EnterpriseOutlineCode1", 25174, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("0ba86d82-10a5-4e7b-b8f9-62ab5c84a1a9"), "EnterpriseOutlineCode2", "EnterpriseOutlineCode2", 25175, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("a417ae6b-af35-4235-abdd-48262fd700e8"), "EnterpriseOutlineCode3", "EnterpriseOutlineCode3", 25176, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("4b436a67-54e6-4954-af88-2da998ef9ea2"), "EnterpriseOutlineCode4", "EnterpriseOutlineCode4", 25177, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("5d6b95c4-6a5a-4b54-a23d-dc151db4d402"), "EnterpriseOutlineCode5", "EnterpriseOutlineCode5", 25178, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("55bc03bc-a686-44ee-ae95-845ecf99cfb7"), "EnterpriseOutlineCode6", "EnterpriseOutlineCode6", 25179, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("1f62c426-4fde-4103-a339-011c59db2700"), "EnterpriseOutlineCode7", "EnterpriseOutlineCode7", 25180, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f7eb667f-77f3-4f6d-b72d-f5ef842f04fc"), "EnterpriseOutlineCode8", "EnterpriseOutlineCode8", 25181, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("4a3f4353-1714-4e76-9d72-0cc32cc1b5c5"), "EnterpriseOutlineCode9", "EnterpriseOutlineCode9", 25182, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("b13b312c-daa6-438e-87a4-92f2b0819159"), "EnterpriseOutlineCode10", "EnterpriseOutlineCode10", 25183, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f232754c-916f-4e10-86ab-4a8de8afbc2e"), "EnterpriseOutlineCode11", "EnterpriseOutlineCode11", 25184, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("77d1d586-ac3c-4a03-b098-77be36149599"), "EnterpriseOutlineCode12", "EnterpriseOutlineCode12", 25185, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("534408c3-41ec-4f75-9ad4-aa117f424d11"), "EnterpriseOutlineCode13", "EnterpriseOutlineCode13", 25186, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("1f456e72-0b53-45c5-adf5-f1d59ec15e4b"), "EnterpriseOutlineCode14", "EnterpriseOutlineCode14", 25187, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("4b19efe5-a6ef-4a13-aae1-f9129377aa75"), "EnterpriseOutlineCode15", "EnterpriseOutlineCode15", 25188, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("c3163b3b-ed15-4d23-b969-7dc0944e30c9"), "EnterpriseOutlineCode16", "EnterpriseOutlineCode16", 25189, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("786688e6-a516-47bb-b518-0ac46e174a8c"), "EnterpriseOutlineCode17", "EnterpriseOutlineCode17", 25190, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("8ca0356d-4540-40ea-b4d6-88951b3bf75e"), "EnterpriseOutlineCode18", "EnterpriseOutlineCode18", 25191, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f7996873-4caa-44a7-a1ac-d8f360a08341"), "EnterpriseOutlineCode19", "EnterpriseOutlineCode19", 25192, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("5070f3e2-590a-43d9-a38f-3f113c6ab9e2"), "EnterpriseOutlineCode20", "EnterpriseOutlineCode20", 25193, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("3126b540-926b-438d-a047-3d2ca3d3da41"), "EnterpriseOutlineCode21", "EnterpriseOutlineCode21", 25194, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("0ce57527-81bf-4221-9662-cea11b46ef2f"), "EnterpriseOutlineCode22", "EnterpriseOutlineCode22", 25195, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("4816d308-606f-4445-b19f-5965826e80c0"), "EnterpriseOutlineCode23", "EnterpriseOutlineCode23", 25196, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("4257b946-7260-43b5-9fea-32b67c346b2e"), "EnterpriseOutlineCode24", "EnterpriseOutlineCode24", 25197, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("7599dcc8-f6ea-4063-952b-27c780492668"), "EnterpriseOutlineCode25", "EnterpriseOutlineCode25", 25198, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("91e4e302-5f0e-46d6-8530-c5925aa92bba"), "EnterpriseOutlineCode26", "EnterpriseOutlineCode26", 25199, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("b0de404b-659f-43d9-b3a8-8b6aa88192ae"), "EnterpriseOutlineCode27", "EnterpriseOutlineCode27", 25200, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("51acdb43-dece-4f5e-ae1a-dc4955560fb8"), "EnterpriseOutlineCode28", "EnterpriseOutlineCode28", 25201, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("b1e21254-e61a-445d-b179-3579c96d80f8"), "EnterpriseOutlineCode29", "EnterpriseOutlineCode29", 25202, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d346ac1f-e206-4ffa-bbbd-19c79787656e"), "EnterpriseOutlineCode30", "EnterpriseOutlineCode30", 25203, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("9b89ed8e-c96c-435b-b397-ce952a0c408d"), "EnterpriseText1", "EnterpriseText1", 25204, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("e3c588fd-da85-429b-8f30-1d406dd86d8e"), "EnterpriseText2", "EnterpriseText2", 25205, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("dd5b1f57-e23b-4016-8975-d56927767667"), "EnterpriseText3", "EnterpriseText3", 25206, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("0684b514-2d3f-422f-8874-a12db7b0e58f"), "EnterpriseText4", "EnterpriseText4", 25207, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("e32211bb-f452-4781-8f7b-d722a6b7afcb"), "EnterpriseText5", "EnterpriseText5", 25208, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("b9f4cd12-9eda-47eb-acfe-c063152c206b"), "EnterpriseText6", "EnterpriseText6", 25209, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("3d63e293-0142-4adc-9f0d-5415a7e07057"), "EnterpriseText7", "EnterpriseText7", 25210, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("8ec1a015-0b66-4691-b367-9df6bd6669ac"), "EnterpriseText8", "EnterpriseText8", 25211, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("e80ad58b-dfa0-4b26-b82a-a305a755873f"), "EnterpriseText9", "EnterpriseText9", 25212, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f6adf310-e0fc-49d1-a29e-0766a07044aa"), "EnterpriseText10", "EnterpriseText10", 25213, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f51f64a8-d804-4c6c-adee-59ed9b5f341c"), "EnterpriseText11", "EnterpriseText11", 25214, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("7a21e828-6323-4558-a305-c7e649d5a8df"), "EnterpriseText12", "EnterpriseText12", 25215, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("78fb73eb-0aab-4f7e-bf24-0040adf4e441"), "EnterpriseText13", "EnterpriseText13", 25216, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("acfc054f-aa89-4430-9da0-1ce1faa2700f"), "EnterpriseText14", "EnterpriseText14", 25217, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f394974a-89b9-4249-8560-9340c8f6a377"), "EnterpriseText15", "EnterpriseText15", 25218, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("58eba2b2-e01c-468a-8563-4f3a16533e2a"), "EnterpriseText16", "EnterpriseText16", 25219, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("a236d671-88f8-4472-8500-4cda18352e02"), "EnterpriseText17", "EnterpriseText17", 25220, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("0b55f556-4a67-4be1-8cd3-10898eb2a90b"), "EnterpriseText18", "EnterpriseText18", 25221, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("4dc95cf5-2b87-4a86-afa4-59b15b1e21cd"), "EnterpriseText19", "EnterpriseText19", 25222, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("ea6d5701-cffc-4eb8-bd6d-a8b27bf1ca38"), "EnterpriseText20", "EnterpriseText20", 25223, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("0768b94f-615d-40d9-a218-9d0fdbe364f2"), "EnterpriseText21", "EnterpriseText21", 25224, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("526aee68-14fd-4d55-86a9-0d6d0a4ca331"), "EnterpriseText22", "EnterpriseText22", 25225, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("8bfee2e5-242c-4885-a049-7b11ac3848f7"), "EnterpriseText23", "EnterpriseText23", 25226, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("01446156-fc1f-491e-9b9d-ec446ea0d19f"), "EnterpriseText24", "EnterpriseText24", 25227, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("99e5384c-fca6-48ea-a627-0996b96b49d8"), "EnterpriseText25", "EnterpriseText25", 25228, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("8be015eb-0803-4153-8fcb-8c98f4c01d67"), "EnterpriseText26", "EnterpriseText26", 25229, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("01180fa0-0b79-4ecb-bc22-7ad830b07db6"), "EnterpriseText27", "EnterpriseText27", 25230, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("e92e332f-3db2-4d3b-bfac-46b8ea7ddce8"), "EnterpriseText28", "EnterpriseText28", 25231, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d0ab4619-fc42-4b75-a296-d3ca1683714e"), "EnterpriseText29", "EnterpriseText29", 25232, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("987f9415-cdd3-429a-8885-cc6b028cb675"), "EnterpriseText30", "EnterpriseText30", 25233, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("1e542a07-e54d-4d43-a7c8-d777b6ee0e2e"), "EnterpriseText31", "EnterpriseText31", 25234, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("de79c5f6-ce19-4249-8c71-b7e21d9766a9"), "EnterpriseText32", "EnterpriseText32", 25235, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("5459d220-6ee4-4618-bec6-61474019dc24"), "EnterpriseText33", "EnterpriseText33", 25236, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("9ecaacc8-0235-4281-88ab-a225fd2f6d4d"), "EnterpriseText34", "EnterpriseText34", 25237, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("16cbb360-ba4d-4706-a587-03e070f7d834"), "EnterpriseText35", "EnterpriseText35", 25238, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("ed8501eb-6bef-4384-83a8-588be62178ad"), "EnterpriseText36", "EnterpriseText36", 25239, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("0850c2f2-46ad-45a1-8c92-52abb1e24896"), "EnterpriseText37", "EnterpriseText37", 25240, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("720e1b24-81aa-4f28-9614-7ba6a9122b22"), "EnterpriseText38", "EnterpriseText38", 25241, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("a8082166-3dc4-4ddb-9bf0-e2ba147eee1d"), "EnterpriseText39", "EnterpriseText39", 25242, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("81bd8691-31cc-4142-827e-88ee1f8cc7e3"), "EnterpriseText40", "EnterpriseText40", 25243, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("5fc3b7a1-fe52-416b-8442-e06ab881e66d"), "EnterpriseCost1", "EnterpriseCost1", 26041, 9, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("451bd74e-ed12-4b35-ae28-a7b8a7ce9460"), "EnterpriseCost2", "EnterpriseCost2", 26042, 9, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("04090c1c-6998-40d1-9621-5421f784c869"), "EnterpriseCost3", "EnterpriseCost3", 26043, 9, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("1e9a220c-b320-40f3-ac1a-2e723502c9a5"), "EnterpriseCost4", "EnterpriseCost4", 26044, 9, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d51a5696-bac7-4604-aaa8-5578a31685d7"), "EnterpriseCost5", "EnterpriseCost5", 26045, 9, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("b2695092-4818-4f60-81f2-59bd5f37ab80"), "EnterpriseCost6", "EnterpriseCost6", 26046, 9, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("082407dc-4ec8-440f-af9b-d177dfd8fe22"), "EnterpriseCost7", "EnterpriseCost7", 26047, 9, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("4599beb7-4ab7-4554-8f2e-c8b7fb8cff0b"), "EnterpriseCost8", "EnterpriseCost8", 26048, 9, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("53c9f494-12cb-4513-bb77-d4948a0d6604"), "EnterpriseCost9", "EnterpriseCost9", 26049, 9, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f8e5b16a-1967-4839-a72e-e0bcba895ba6"), "EnterpriseCost10", "EnterpriseCost10", 26050, 9, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("2c18c3cc-ec4a-4f82-990e-925558f9e5be"), "EnterpriseDate1", "EnterpriseDate1", 26051, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("30717780-db5b-49fa-9cea-0f925d6a7fb1"), "EnterpriseDate2", "EnterpriseDate2", 26052, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("1995dd61-b662-4745-b018-f608b27e55e8"), "EnterpriseDate3", "EnterpriseDate3", 26053, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("7e05c536-85a9-42c8-bb03-bbca98ea2b2d"), "EnterpriseDate4", "EnterpriseDate4", 26054, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("806799d6-89b4-4196-a7c0-9b272e97d64e"), "EnterpriseDate5", "EnterpriseDate5", 26055, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("70cb6cd1-dcad-4522-a727-097fe13a8d2e"), "EnterpriseDate6", "EnterpriseDate6", 26056, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("bd67c7fe-41db-4f76-aac4-82ebff7e6042"), "EnterpriseDate7", "EnterpriseDate7", 26057, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("e7665ea2-553d-4464-b363-b60ff392951e"), "EnterpriseDate8", "EnterpriseDate8", 26058, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f58b3102-d5a4-4399-b86a-5ab03843149c"), "EnterpriseDate9", "EnterpriseDate9", 26059, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("fb5d240c-1a95-4bb8-8943-e096fbfb92e6"), "EnterpriseDate10", "EnterpriseDate10", 26060, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("8b1c542a-ae66-4519-99fa-0473b71d2641"), "EnterpriseDate11", "EnterpriseDate11", 26061, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("40da2fe0-6895-4d95-aa60-54aae34689aa"), "EnterpriseDate12", "EnterpriseDate12", 26062, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("eb0767da-f977-4f93-bf6b-7984f2300eb0"), "EnterpriseDate13", "EnterpriseDate13", 26063, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("7838c64e-2930-436e-9190-e2dc6bdafa8d"), "EnterpriseDate14", "EnterpriseDate14", 26064, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("5ac63dc1-e803-4226-8e41-7e021762b8c5"), "EnterpriseDate15", "EnterpriseDate15", 26065, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f3b8a9b9-170d-4e99-9d39-3683147a3967"), "EnterpriseDate16", "EnterpriseDate16", 26066, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("92fe7889-4440-4a90-a8bd-bc0a036db0b0"), "EnterpriseDate17", "EnterpriseDate17", 26067, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("6bb1eace-10df-49c5-8195-87da9e9787f5"), "EnterpriseDate18", "EnterpriseDate18", 26068, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("2ad03923-18b6-43c6-bb23-eaf5e02f47f5"), "EnterpriseDate19", "EnterpriseDate19", 26069, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("4cd46509-0b77-45c7-8a3d-e30603de1aaa"), "EnterpriseDate20", "EnterpriseDate20", 26070, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("27328bae-d3e5-4324-9e65-65cca64b7d6f"), "EnterpriseDate21", "EnterpriseDate21", 26071, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("fd264d45-ec88-48aa-9f8b-1f02fc870459"), "EnterpriseDate22", "EnterpriseDate22", 26072, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f427bc2f-e879-402f-974e-ea0078e88baf"), "EnterpriseDate23", "EnterpriseDate23", 26073, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("dc8c73bf-a6bf-47f6-b6fe-7e2f30cc0a70"), "EnterpriseDate24", "EnterpriseDate24", 26074, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("fd6a99b5-346e-4802-8d13-aea3d2cedb26"), "EnterpriseDate25", "EnterpriseDate25", 26075, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("47f5e9b3-2a77-4fce-b68e-0786eb872bb2"), "EnterpriseDate26", "EnterpriseDate26", 26076, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("46bdedcd-b8b8-41bc-8a06-347198132559"), "EnterpriseDate27", "EnterpriseDate27", 26077, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("00169361-72b3-470a-ab27-945c5ce39261"), "EnterpriseDate28", "EnterpriseDate28", 26078, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("0147e328-4a6e-4de3-8659-b49b2e0d5390"), "EnterpriseDate29", "EnterpriseDate29", 26079, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("3a4b1c09-2eff-4dcb-92b8-858afb8a2bd4"), "EnterpriseDate30", "EnterpriseDate30", 26080, 4, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("8225b1dc-b666-465a-81ca-e7aa4ddaba8f"), "EnterpriseDuration1", "EnterpriseDuration1", 26081, 6, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("e410b13c-eb10-4aeb-a2ea-03822da20d79"), "EnterpriseDuration2", "EnterpriseDuration2", 26082, 6, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("44aa0c34-434a-4f0b-ac8c-bb79cefa012b"), "EnterpriseDuration3", "EnterpriseDuration3", 26083, 6, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("358d21ff-3f42-48b4-836c-60a3a9b8d7a1"), "EnterpriseDuration4", "EnterpriseDuration4", 26084, 6, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("67bc975c-43bc-4494-895a-7c01d0383bf8"), "EnterpriseDuration5", "EnterpriseDuration5", 26085, 6, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("67b9f118-0448-4aac-9500-35237e38d1ca"), "EnterpriseDuration6", "EnterpriseDuration6", 26086, 6, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("5843bd67-00cc-4e3f-9848-17c2370f778b"), "EnterpriseDuration7", "EnterpriseDuration7", 26087, 6, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("ed70efe6-5db7-4d5e-bee1-2d3a1affc203"), "EnterpriseDuration8", "EnterpriseDuration8", 26088, 6, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("e85ebd63-7e76-4689-a44b-b9e07a4c5cba"), "EnterpriseDuration9", "EnterpriseDuration9", 26089, 6, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f921c541-428f-454a-afca-66f003e4f9f0"), "EnterpriseDuration10", "EnterpriseDuration10", 26090, 6, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("a31688ba-d423-4ed1-b4bb-d63ffaac8538"), "EnterpriseFlag1", "EnterpriseFlag1", 26091, 17, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("b366e449-e9d0-4c8b-bdf6-fca75869ee3d"), "EnterpriseFlag2", "EnterpriseFlag2", 26092, 17, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("3f600125-ce0f-404f-89a1-26f464987172"), "EnterpriseFlag3", "EnterpriseFlag3", 26093, 17, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("907d752b-6d62-4b02-99c1-18cb3f6b8412"), "EnterpriseFlag4", "EnterpriseFlag4", 26094, 17, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("70dd3469-b63b-43d5-a61b-cf8e9e9a65d3"), "EnterpriseFlag5", "EnterpriseFlag5", 26095, 17, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("32e4cf12-d9ce-4ae2-ab33-f1ca8778aa28"), "EnterpriseFlag6", "EnterpriseFlag6", 26096, 17, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("09033591-9e33-476f-926c-8d76dd3ca115"), "EnterpriseFlag7", "EnterpriseFlag7", 26097, 17, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("41ffa026-891e-470f-9c8e-b317097c4225"), "EnterpriseFlag8", "EnterpriseFlag8", 26098, 17, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("a10efd08-a153-4164-83cc-471901353e57"), "EnterpriseFlag9", "EnterpriseFlag9", 26099, 17, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("e4b055d9-8d0b-4bd5-8082-555da6eb3045"), "EnterpriseFlag10", "EnterpriseFlag10", 26100, 17, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("5c9942a4-2133-4fb6-8706-d5448a00a3c4"), "EnterpriseFlag11", "EnterpriseFlag11", 26101, 17, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("57c348ab-4d11-4f18-84be-3e2cf97586b8"), "EnterpriseFlag12", "EnterpriseFlag12", 26102, 17, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("03dba6ca-59e8-4002-bdf1-c1a80de0a039"), "EnterpriseFlag13", "EnterpriseFlag13", 26103, 17, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("63081d8b-7cc4-4283-8bbd-cb0e566bb114"), "EnterpriseFlag14", "EnterpriseFlag14", 26104, 17, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f2a4b765-5b0d-4ddf-b70e-c3bde5d0b72a"), "EnterpriseFlag15", "EnterpriseFlag15", 26105, 17, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f5da711d-95dd-40b2-982f-4a0c2fece5a2"), "EnterpriseFlag16", "EnterpriseFlag16", 26106, 17, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("1b83091c-a898-4337-b758-ecce28738fc1"), "EnterpriseFlag17", "EnterpriseFlag17", 26107, 17, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("373690b1-dd77-4dde-b8e7-eb4322630e96"), "EnterpriseFlag18", "EnterpriseFlag18", 26108, 17, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("468ae84a-3505-4ba4-b169-f902c0908fd9"), "EnterpriseFlag19", "EnterpriseFlag19", 26109, 17, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("7a375547-3cfe-46dc-a41e-0115cbcc26e6"), "EnterpriseFlag20", "EnterpriseFlag20", 26110, 17, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("1f366a00-bc7d-450e-940c-5b25929c7b4f"), "EnterpriseNumber1", "EnterpriseNumber1", 26112, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("bb006cc7-3856-47aa-8a6d-f42d0a73551f"), "EnterpriseNumber2", "EnterpriseNumber2", 26113, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("3d325eeb-033b-4c7d-a1de-b3b4e0128d47"), "EnterpriseNumber3", "EnterpriseNumber3", 26114, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("83f23269-7f95-4d84-a963-6a62b310c630"), "EnterpriseNumber4", "EnterpriseNumber4", 26115, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("c3b5cb31-ec85-4891-a56c-335eb878d1e2"), "EnterpriseNumber5", "EnterpriseNumber5", 26116, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("2cd1b83a-ca12-47a9-89a0-a2cc775fb548"), "EnterpriseNumber6", "EnterpriseNumber6", 26117, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("6e14d1a0-34c8-41f9-834d-fe81f14eddd2"), "EnterpriseNumber7", "EnterpriseNumber7", 26118, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("7412da07-a726-413b-aaa9-03e0eece702a"), "EnterpriseNumber8", "EnterpriseNumber8", 26119, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("dcf72791-03a8-44a1-84c0-290d939c3d04"), "EnterpriseNumber9", "EnterpriseNumber9", 26120, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("eed814ac-fcdc-4ad6-b364-7056ab81f501"), "EnterpriseNumber10", "EnterpriseNumber10", 26121, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("66b52311-8d32-4fdf-b152-5abc6b776ec3"), "EnterpriseNumber11", "EnterpriseNumber11", 26122, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("29c77d34-2c69-4aa7-bc2d-b631ea9627ea"), "EnterpriseNumber12", "EnterpriseNumber12", 26123, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("b4847ec0-17b6-44d8-bffb-51603783e165"), "EnterpriseNumber13", "EnterpriseNumber13", 26124, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("02c4a821-68fa-4db3-a35b-d2314f245b76"), "EnterpriseNumber14", "EnterpriseNumber14", 26125, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("74a7ba2b-aa14-4f7d-b1ec-4b971a8ab57d"), "EnterpriseNumber15", "EnterpriseNumber15", 26126, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("44d5388e-e160-4d2e-887f-2cef26c81f77"), "EnterpriseNumber16", "EnterpriseNumber16", 26127, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("6a060c10-e4f6-4b00-b365-311183b00ec4"), "EnterpriseNumber17", "EnterpriseNumber17", 26128, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("6d8f6abc-e9fc-4a7e-a14b-4ff969f25fd5"), "EnterpriseNumber18", "EnterpriseNumber18", 26129, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("27480e3c-3750-4cdb-bf7f-18e1c2e207f1"), "EnterpriseNumber19", "EnterpriseNumber19", 26130, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("db35e047-8417-41a3-9e5a-15266a79065c"), "EnterpriseNumber20", "EnterpriseNumber20", 26131, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("5b0497d3-62cf-4ac5-aef7-c643d5d0eeb7"), "EnterpriseNumber21", "EnterpriseNumber21", 26132, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("688a5b5f-7e9f-4f57-96e8-7499d93cf156"), "EnterpriseNumber22", "EnterpriseNumber22", 26133, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("0686a613-e4fe-4cf2-acad-d29b97750080"), "EnterpriseNumber23", "EnterpriseNumber23", 26134, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d0cff54d-4fe2-4cc1-8af2-9e7471a8aeba"), "EnterpriseNumber24", "EnterpriseNumber24", 26135, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("ead11812-7d29-43c2-9e9a-2303b46d477d"), "EnterpriseNumber25", "EnterpriseNumber25", 26136, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("84ebd635-1d83-4d40-89ca-cfcad082ff23"), "EnterpriseNumber26", "EnterpriseNumber26", 26137, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("c953e7be-9cc6-4ace-9357-878190310c9e"), "EnterpriseNumber27", "EnterpriseNumber27", 26138, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("93d5ef5e-ffd7-42f7-a7dc-f82d07b07392"), "EnterpriseNumber28", "EnterpriseNumber28", 26139, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("7b73fc23-f2e6-4207-8dfb-2bb931dd2465"), "EnterpriseNumber29", "EnterpriseNumber29", 26140, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("cd0a65e5-fe45-4165-853b-f137c41eee43"), "EnterpriseNumber30", "EnterpriseNumber30", 26141, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("67479c84-526d-4c56-874d-eb780cce1ff5"), "EnterpriseNumber31", "EnterpriseNumber31", 26142, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("91fda9a6-0f06-4d62-8801-7d588fc3aa09"), "EnterpriseNumber32", "EnterpriseNumber32", 26143, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("1ed278e4-4cee-4f4a-a972-ee1526d52cbb"), "EnterpriseNumber33", "EnterpriseNumber33", 26144, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("81d5be22-8fe8-4ba6-8375-187f9204185e"), "EnterpriseNumber34", "EnterpriseNumber34", 26145, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("c813f9f6-664d-4dd8-b38a-6d5ba2bf6698"), "EnterpriseNumber35", "EnterpriseNumber35", 26146, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d1cb2521-fc47-4780-8087-8c7f95f4c937"), "EnterpriseNumber36", "EnterpriseNumber36", 26147, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("1daee6be-a61d-4152-aa89-712d687295f1"), "EnterpriseNumber37", "EnterpriseNumber37", 26148, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d012907b-66c1-4274-9b2c-aee7e46b853a"), "EnterpriseNumber38", "EnterpriseNumber38", 26149, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d7ad3449-e19a-467e-b4ef-fbb6f0c776d5"), "EnterpriseNumber39", "EnterpriseNumber39", 26150, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("4e0559d5-5445-4cdc-8c4d-574fe1e000e9"), "EnterpriseNumber40", "EnterpriseNumber40", 26151, 15, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("c54386ac-9511-48d2-8ccc-773232b0e2e9"), "EnterpriseOutlineCode1", "EnterpriseOutlineCode1", 26152, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("90abe50d-92d5-422c-a256-4c85d985b757"), "EnterpriseOutlineCode2", "EnterpriseOutlineCode2", 26153, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("e3c89581-78bf-48bf-b776-6cc83d85544b"), "EnterpriseOutlineCode3", "EnterpriseOutlineCode3", 26154, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("8c05272c-0b2b-438a-8aeb-3ea8952d56d9"), "EnterpriseOutlineCode4", "EnterpriseOutlineCode4", 26155, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("6da0bce4-b7ca-4927-aef3-1f658a58a425"), "EnterpriseOutlineCode5", "EnterpriseOutlineCode5", 26156, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("523a5edb-6581-42ad-a82c-3c50c715b598"), "EnterpriseOutlineCode6", "EnterpriseOutlineCode6", 26157, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("98c8ca0d-7a54-4be7-a4d2-873f9f8e0e2d"), "EnterpriseOutlineCode7", "EnterpriseOutlineCode7", 26158, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("ba0326eb-5ae9-47d4-b0bc-961fd03ecee2"), "EnterpriseOutlineCode8", "EnterpriseOutlineCode8", 26159, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("2b595a6a-b001-4a2b-ba4a-07558d4b4b9e"), "EnterpriseOutlineCode9", "EnterpriseOutlineCode9", 26160, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("78424f86-9020-430a-b464-09c233631aa0"), "EnterpriseOutlineCode10", "EnterpriseOutlineCode10", 26161, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("9332348c-1009-44ea-80bd-c9fe954e542f"), "EnterpriseOutlineCode11", "EnterpriseOutlineCode11", 26162, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("cc95a207-f958-4b94-80eb-bf08d72af98f"), "EnterpriseOutlineCode12", "EnterpriseOutlineCode12", 26163, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("517173f1-b5d1-4070-a55d-6fdff1e03fdd"), "EnterpriseOutlineCode13", "EnterpriseOutlineCode13", 26164, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("216b094e-7281-4c9d-9543-c3edfa5a87bb"), "EnterpriseOutlineCode14", "EnterpriseOutlineCode14", 26165, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("fe1fa1a5-e5de-43d8-929b-ae01d3b3b64d"), "EnterpriseOutlineCode15", "EnterpriseOutlineCode15", 26166, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("14758c2e-e91b-4b88-895e-f86e30bb9560"), "EnterpriseOutlineCode16", "EnterpriseOutlineCode16", 26167, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("b729fbca-cd6f-42a8-862b-00d2a4e5f358"), "EnterpriseOutlineCode17", "EnterpriseOutlineCode17", 26168, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("b7506a5a-569f-4121-8d5e-270af01bd672"), "EnterpriseOutlineCode18", "EnterpriseOutlineCode18", 26169, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("b1fbe4d5-32da-4fd5-b72b-b451af2576e9"), "EnterpriseOutlineCode19", "EnterpriseOutlineCode19", 26170, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("3795ca80-b556-4bb0-99a6-f1f2506144b6"), "EnterpriseOutlineCode20", "EnterpriseOutlineCode20", 26171, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("7eed0033-7a0a-41c4-b2df-fac17a9d4fbe"), "EnterpriseOutlineCode21", "EnterpriseOutlineCode21", 26172, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f9d0186a-2ee0-471a-80e7-d8411f2f574f"), "EnterpriseOutlineCode22", "EnterpriseOutlineCode22", 26173, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("af0ac2c5-7a86-421d-bd24-b7b6f3fb0a20"), "EnterpriseOutlineCode23", "EnterpriseOutlineCode23", 26174, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("c4ca855d-4004-4b5a-9c6b-d1640294e032"), "EnterpriseOutlineCode24", "EnterpriseOutlineCode24", 26175, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("0a30daae-a5a5-487b-b42f-15fff657bc91"), "EnterpriseOutlineCode25", "EnterpriseOutlineCode25", 26176, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("e92634d2-e697-4f3a-8119-9ddf1f8e3bcc"), "EnterpriseOutlineCode26", "EnterpriseOutlineCode26", 26177, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d4c24824-bf62-4e80-afe1-10393905963b"), "EnterpriseOutlineCode27", "EnterpriseOutlineCode27", 26178, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("37b0e56f-0962-455d-84c7-3dd167943fea"), "EnterpriseOutlineCode28", "EnterpriseOutlineCode28", 26179, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("6159aa4d-9774-4aa2-b6bc-7172043df431"), "EnterpriseOutlineCode29", "EnterpriseOutlineCode29", 26180, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("acdfd9ac-8c31-4f58-81a2-5e2ff676b846"), "EnterpriseOutlineCode30", "EnterpriseOutlineCode30", 26181, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("8eed0c82-ff59-40c1-b88a-a418ad1579f7"), "EnterpriseText1", "EnterpriseText1", 26182, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("483de0f1-c0bf-4095-ad30-370e13ab63a2"), "EnterpriseText2", "EnterpriseText2", 26183, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("490de7e2-d09d-41d0-956e-da92c776ceb9"), "EnterpriseText3", "EnterpriseText3", 26184, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("88ca74ab-bba8-4f96-83b6-c8732c1ecc80"), "EnterpriseText4", "EnterpriseText4", 26185, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("09012a52-dcca-4749-be61-5b4957f06f8f"), "EnterpriseText5", "EnterpriseText5", 26186, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("70340af6-7b42-4276-99fd-782698e09fa0"), "EnterpriseText6", "EnterpriseText6", 26187, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("4fc32a8e-e212-42b5-8e7f-a76abe312324"), "EnterpriseText7", "EnterpriseText7", 26188, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d5d3f8eb-5a03-435a-86b9-ce957adf0deb"), "EnterpriseText8", "EnterpriseText8", 26189, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("7e72a111-cbb8-4baa-b761-ce8d635e5a92"), "EnterpriseText9", "EnterpriseText9", 26190, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("0d71e39d-d373-4765-b042-35f1d398db06"), "EnterpriseText10", "EnterpriseText10", 26191, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("9c710790-7594-4211-b545-a8e35838a468"), "EnterpriseText11", "EnterpriseText11", 26192, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("9059adb3-b824-405d-b18f-dd3400f518a1"), "EnterpriseText12", "EnterpriseText12", 26193, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("edc239db-7155-4f52-a390-bf7270cf5757"), "EnterpriseText13", "EnterpriseText13", 26194, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f16b30e2-13cf-40c3-a987-60c6927d78c0"), "EnterpriseText14", "EnterpriseText14", 26195, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("b0c5a135-7575-4180-9d2a-af32fe25062c"), "EnterpriseText15", "EnterpriseText15", 26196, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("5cf3ac6c-ce72-4b48-bd09-afe4916888e7"), "EnterpriseText16", "EnterpriseText16", 26197, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("58a02cae-f357-4639-bb2b-24dbb06cffb0"), "EnterpriseText17", "EnterpriseText17", 26198, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("3b04f9cf-14f2-4ef3-8a28-16cbcdfb7833"), "EnterpriseText18", "EnterpriseText18", 26199, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("38639b21-cf0b-4e96-aea8-fbbbace47643"), "EnterpriseText19", "EnterpriseText19", 26200, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("b10c4dcc-70f0-4656-92df-db7f39999c3b"), "EnterpriseText20", "EnterpriseText20", 26201, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("8e3fd1d1-74f8-4b1d-a96f-44668d853b6b"), "EnterpriseText21", "EnterpriseText21", 26202, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("8dae271a-9aa6-4ff0-9adf-bb318917e6b6"), "EnterpriseText22", "EnterpriseText22", 26203, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("baede340-69f3-442d-8691-aa00ceeb33bb"), "EnterpriseText23", "EnterpriseText23", 26204, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("7a5ad534-c2d3-40a3-8cff-e0c9160e4cd2"), "EnterpriseText24", "EnterpriseText24", 26205, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("8b1ec50a-d10c-4ab0-bd75-094aff1dfe21"), "EnterpriseText25", "EnterpriseText25", 26206, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("59abdf09-dd80-4457-bb97-da3f2c922d73"), "EnterpriseText26", "EnterpriseText26", 26207, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("46b3c20f-e60b-435a-afbe-f2bba230e4c9"), "EnterpriseText27", "EnterpriseText27", 26208, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("fff12376-59c9-4891-8da9-c2bab9e36e99"), "EnterpriseText28", "EnterpriseText28", 26209, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("dfc0f27f-dc1c-4388-a53f-9bf2acebdfc8"), "EnterpriseText29", "EnterpriseText29", 26210, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("0c61836a-c7f6-472b-adbe-329ba91eb779"), "EnterpriseText30", "EnterpriseText30", 26211, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("b52a822d-e916-4776-b568-4d91249024c7"), "EnterpriseText31", "EnterpriseText31", 26212, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("585a5f29-49f6-4db2-9f89-48075f5e6bdb"), "EnterpriseText32", "EnterpriseText32", 26213, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f5bf6a83-4c3a-4111-984f-5617ebef2618"), "EnterpriseText33", "EnterpriseText33", 26214, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("30555a7d-54af-476e-b0bc-241db1089b2c"), "EnterpriseText34", "EnterpriseText34", 26215, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("3fe42e8b-1a1c-4b54-bfda-5ea355eeac54"), "EnterpriseText35", "EnterpriseText35", 26216, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("93ca0c46-6c09-4c31-b7e4-5746ac0e99d0"), "EnterpriseText36", "EnterpriseText36", 26217, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("caf09d76-b039-4c6c-94ce-356a9570b916"), "EnterpriseText37", "EnterpriseText37", 26218, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("20f4a488-3fe5-4e98-b567-414c433880dd"), "EnterpriseText38", "EnterpriseText38", 26219, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("49656ab6-f8b3-4822-b3f1-287f16876704"), "EnterpriseText39", "EnterpriseText39", 26220, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("7b7e9380-5949-42dd-b601-f03fc437d6f2"), "EnterpriseText40", "EnterpriseText40", 26221, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("1dc7455a-9f0f-470d-b6f5-3642ecf8767b"), "EnterpriseMultiValue20", "EnterpriseMultiValue20", 26228, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("b24e002e-c5cd-437b-8d15-ba67081d69f5"), "EnterpriseMultiValue21", "EnterpriseMultiValue21", 26229, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("29752d32-fa70-4b59-b9cc-4af3cf347b61"), "EnterpriseMultiValue22", "EnterpriseMultiValue22", 26230, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("ba63bd87-1996-4537-a329-c2b1f9881e6d"), "EnterpriseMultiValue23", "EnterpriseMultiValue23", 26231, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("0e42ab6d-76be-4289-bfe6-87f5f7b48c36"), "EnterpriseMultiValue24", "EnterpriseMultiValue24", 26232, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("95970259-fa2c-4233-ab3a-f73c883f88ba"), "EnterpriseMultiValue25", "EnterpriseMultiValue25", 26233, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("47db7eff-0aec-485c-957f-d03e666ff199"), "EnterpriseMultiValue26", "EnterpriseMultiValue26", 26234, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("bfeab930-f291-4f79-ba61-74f492a80bb9"), "EnterpriseMultiValue27", "EnterpriseMultiValue27", 26235, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f82a071e-f13e-496a-b16d-5aeb460d7546"), "EnterpriseMultiValue28", "EnterpriseMultiValue28", 26236, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("a3834768-1f29-4659-8fae-0b2951e76e98"), "EnterpriseMultiValue29", "EnterpriseMultiValue29", 26237, 21, ViewTableUID.Res, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("cc746095-8add-4e3e-97df-e7c796d2c679"), "ProjectCost1", "ProjectCost1", 24004, 9, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("fd09f714-9684-4681-98af-d7e8fea9a839"), "ProjectCost2", "ProjectCost2", 24005, 9, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("4a72e2d6-0d98-4fe1-88cd-1387ba213008"), "ProjectCost3", "ProjectCost3", 24006, 9, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("a22fb036-8790-496d-b40f-20f2c86d48a0"), "ProjectCost4", "ProjectCost4", 24007, 9, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("26662c4f-699b-472b-817f-780e5e1a2c0f"), "ProjectCost5", "ProjectCost5", 24008, 9, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("fb6eb76d-b09e-4e68-b1ab-86bb50142721"), "ProjectCost6", "ProjectCost6", 24009, 9, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("c20fa837-e8a8-43ca-81d6-9ab18a4ced68"), "ProjectCost7", "ProjectCost7", 24010, 9, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("706a8aa2-e914-49ac-bc78-aaf4cc8d5370"), "ProjectCost8", "ProjectCost8", 24011, 9, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f7c2c23b-92e6-4259-b434-d269a53b87be"), "ProjectCost9", "ProjectCost9", 24012, 9, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("ab15ddbe-3d97-42f8-9b95-bf80a9e63863"), "ProjectCost10", "ProjectCost10", 24013, 9, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("3b46feca-f060-42ff-bd12-55f5e2fd1377"), "ProjectDate1", "ProjectDate1", 24014, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("87cfabaf-ad51-49dd-8796-7a01a69b0e5a"), "ProjectDate2", "ProjectDate2", 24015, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("229d4c6a-0faa-4656-b517-6dc4955b1e1f"), "ProjectDate3", "ProjectDate3", 24016, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("dc4985cf-db6a-4b70-b4e1-5c0a6dbd5a6b"), "ProjectDate4", "ProjectDate4", 24017, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("9e42b73d-ea44-4bf0-8994-fe3b35a96ef8"), "ProjectDate5", "ProjectDate5", 24018, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("31d3c103-2d78-4a89-ace2-53171f93ed83"), "ProjectDate6", "ProjectDate6", 24019, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("fc9787e0-c825-4c83-b690-3ae4b3af7b21"), "ProjectDate7", "ProjectDate7", 24020, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("0535c66c-8b27-4124-ada9-6a0015fdf43f"), "ProjectDate8", "ProjectDate8", 24021, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("e9b2e12b-d80c-42c3-83e2-93f12890137f"), "ProjectDate9", "ProjectDate9", 24022, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("8d89b455-3b65-4360-aeae-0015b91f959b"), "ProjectDate10", "ProjectDate10", 24023, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("04d12ff8-b477-40f7-b981-f0096d95ba46"), "ProjectDate11", "ProjectDate11", 24024, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("fcced4db-160e-472e-ba11-4bea901e3559"), "ProjectDate12", "ProjectDate12", 24025, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("b6f0a104-19c0-4b09-913a-8960b465ac36"), "ProjectDate13", "ProjectDate13", 24026, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("67dd0fd5-559c-4577-bf25-bc897a824b69"), "ProjectDate14", "ProjectDate14", 24027, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("58b1de1f-240c-4056-aa18-ed3295c6bc49"), "ProjectDate15", "ProjectDate15", 24028, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("03f7b666-8a9f-48b4-a8a5-57d8ad06b086"), "ProjectDate16", "ProjectDate16", 24029, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("07819fda-610f-4f89-ba37-6fdd644f17e1"), "ProjectDate17", "ProjectDate17", 24030, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("30f2f55a-7922-445f-becd-62e3e05f3934"), "ProjectDate18", "ProjectDate18", 24031, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("19582857-f2a1-4443-91f4-ed0217c7900a"), "ProjectDate19", "ProjectDate19", 24032, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("cdca6c99-e9c2-4294-bf26-868cbb52ab8a"), "ProjectDate20", "ProjectDate20", 24033, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("6b9c52e6-07a8-4994-ad6a-cb882337f99f"), "ProjectDate21", "ProjectDate21", 24034, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f9c2e531-dc22-424a-b878-ef58ab0237d3"), "ProjectDate22", "ProjectDate22", 24035, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("c1817d8a-0504-44fa-bbfe-b196b2b1bcc7"), "ProjectDate23", "ProjectDate23", 24036, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("0bac453c-5b1b-4174-8ac4-f81a0363f1bd"), "ProjectDate24", "ProjectDate24", 24037, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("942cd3a2-2ba5-4c9a-ab4c-a5a13d587acf"), "ProjectDate25", "ProjectDate25", 24038, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("552d504c-7e36-4643-879d-93c28c98292d"), "ProjectDate26", "ProjectDate26", 24039, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("404a157a-62ac-43aa-977b-bd49a54da576"), "ProjectDate27", "ProjectDate27", 24040, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("9037f064-7fc9-47e0-b642-968a86feb0c1"), "ProjectDate28", "ProjectDate28", 24041, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("a0153ef3-a503-42ce-85d6-032b9eb1f021"), "ProjectDate29", "ProjectDate29", 24042, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("7fb638cb-40af-4ff8-a448-ba5654c77de7"), "ProjectDate30", "ProjectDate30", 24043, 4, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("5e7b2706-ed01-4c93-a657-3bc43ba84f3f"), "ProjectDur1", "ProjectDur1", 24044, 6, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d9c6113e-4f1a-4114-8154-25b1056ac10a"), "ProjectDur2", "ProjectDur2", 24045, 6, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("e37f3a1f-b559-44c0-8e6c-a366fa9ae6a7"), "ProjectDur3", "ProjectDur3", 24046, 6, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("7e4a6802-535c-4ae6-b5d8-f85c89ea6188"), "ProjectDur4", "ProjectDur4", 24047, 6, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("63ec4b4a-34e8-482c-879a-10cf3f11063b"), "ProjectDur5", "ProjectDur5", 24048, 6, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("4eae4ce7-3d56-4650-b90c-e826273b352a"), "ProjectDur6", "ProjectDur6", 24049, 6, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("116308e6-12b2-4e6f-8118-4f295befe966"), "ProjectDur7", "ProjectDur7", 24050, 6, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("e69ea1d9-7355-47aa-8012-2d224309e771"), "ProjectDur8", "ProjectDur8", 24051, 6, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("ad3287ff-6109-49f1-9303-fb5651b1d9fd"), "ProjectDur9", "ProjectDur9", 24052, 6, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("1038c313-93ba-4aa4-b23e-18a72a949e74"), "ProjectDur10", "ProjectDur10", 24053, 6, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("098e4b11-dae4-49a8-87cf-32c0c3c8cbd8"), "ProjectOutlineCode1", "ProjectOutlineCode1", 24054, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("55229ea4-e937-4fa3-9747-0b308b015677"), "ProjectOutlineCode2", "ProjectOutlineCode2", 24055, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("44d0b88c-55c9-4bb9-b9a0-262c3d461b7e"), "ProjectOutlineCode3", "ProjectOutlineCode3", 24056, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("ea21a01d-e315-45a0-b15a-81a66f9bebd5"), "ProjectOutlineCode4", "ProjectOutlineCode4", 24057, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d5683030-3d34-48d9-91e0-c433316ae988"), "ProjectOutlineCode5", "ProjectOutlineCode5", 24058, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("ae7f733b-f96e-4bda-bcac-913140034459"), "ProjectOutlineCode6", "ProjectOutlineCode6", 24059, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("07f420c7-be95-4fbc-9c28-b59ed1fae15a"), "ProjectOutlineCode7", "ProjectOutlineCode7", 24060, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("aa088e53-6bd0-40f5-a891-3a3459710b3d"), "ProjectOutlineCode8", "ProjectOutlineCode8", 24061, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d7cfa0d1-9e99-49f8-97f8-ee9b79fd9655"), "ProjectOutlineCode9", "ProjectOutlineCode9", 24062, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("2ce7656b-8119-46bd-9bfc-19f4b14343f1"), "ProjectOutlineCode10", "ProjectOutlineCode10", 24063, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f145a665-0388-491b-a18e-d29980702fbd"), "ProjectOutlineCode11", "ProjectOutlineCode11", 24064, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("1c407f43-c73f-458b-8a69-b45d2015ab13"), "ProjectOutlineCode12", "ProjectOutlineCode12", 24065, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("fd2ff9c5-f79d-4618-93f5-b5b7bbe45dfa"), "ProjectOutlineCode13", "ProjectOutlineCode13", 24066, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("08afe77e-ae59-43e6-895e-5dda74e410f0"), "ProjectOutlineCode14", "ProjectOutlineCode14", 24067, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d5e1a730-bea1-4f00-8ea7-061b99c08886"), "ProjectOutlineCode15", "ProjectOutlineCode15", 24068, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("c6266647-bc92-406e-bd40-8c8dfcdce7bc"), "ProjectOutlineCode16", "ProjectOutlineCode16", 24069, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("da34a8ba-09c3-4b0e-8de0-1d57aae76bb2"), "ProjectOutlineCode17", "ProjectOutlineCode17", 24070, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("8a59a9dc-d05b-48e8-bea7-c305e87ad13d"), "ProjectOutlineCode18", "ProjectOutlineCode18", 24071, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("6f16e7ef-c384-4e4c-86a2-303ed42ff95d"), "ProjectOutlineCode19", "ProjectOutlineCode19", 24072, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("5b175374-4153-4e80-aa5e-494f6b1da228"), "ProjectOutlineCode20", "ProjectOutlineCode20", 24073, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("94a9ccaf-312a-41aa-89ed-5161aac4ed71"), "ProjectOutlineCode21", "ProjectOutlineCode21", 24074, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("8e572caa-a518-45bf-b3e0-430001a5e9af"), "ProjectOutlineCode22", "ProjectOutlineCode22", 24075, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("7f9a8b5d-8da6-423b-9762-3502cf9ebbc8"), "ProjectOutlineCode23", "ProjectOutlineCode23", 24076, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("3ee3232e-b846-478e-8ad7-52522e0320c4"), "ProjectOutlineCode24", "ProjectOutlineCode24", 24077, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("a48af908-997e-4748-8543-601ebb75115d"), "ProjectOutlineCode25", "ProjectOutlineCode25", 24078, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("4c898574-2990-4572-8d4b-74fa0da7953d"), "ProjectOutlineCode26", "ProjectOutlineCode26", 24079, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("6e68423b-4c16-4c8f-b0e9-add7268ce022"), "ProjectOutlineCode27", "ProjectOutlineCode27", 24080, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("75aad26e-960f-4b47-9f98-d57fdc11158f"), "ProjectOutlineCode28", "ProjectOutlineCode28", 24081, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("3ac3cac1-6c1a-478d-a16c-e5a10ba090b1"), "ProjectOutlineCode29", "ProjectOutlineCode29", 24082, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("2f782e12-3b2f-4515-a8d5-5da17709f9d1"), "ProjectOutlineCode30", "ProjectOutlineCode30", 24083, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("00b641ca-784d-4de2-97ab-6030d8bb5afd"), "ProjectFlag1", "ProjectFlag1", 24084, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("9f338469-3ef5-4fff-877a-49cb9763f7c2"), "ProjectFlag2", "ProjectFlag2", 24085, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("5c24d0ca-a612-4c61-89c2-6a53c6ca348b"), "ProjectFlag3", "ProjectFlag3", 24086, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("1420ed88-654d-49ab-8200-d3318e28d942"), "ProjectFlag4", "ProjectFlag4", 24087, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("34d2dd7c-c349-4d6b-8305-e2b02c3f2327"), "ProjectFlag5", "ProjectFlag5", 24088, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("e5323ad5-3112-4477-8cbf-674e7d0670a8"), "ProjectFlag6", "ProjectFlag6", 24089, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("eb7f0835-500f-46e4-a909-805400c471ed"), "ProjectFlag7", "ProjectFlag7", 24090, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("bfe6f54f-5df5-4ecf-84d8-72215ac8ee87"), "ProjectFlag8", "ProjectFlag8", 24091, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("fde353c4-49bc-4203-8900-5bd1bed5700f"), "ProjectFlag9", "ProjectFlag9", 24092, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("332e0ef6-dcb8-4472-b99d-5c88a01ac8c8"), "ProjectFlag10", "ProjectFlag10", 24093, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("a5fb8801-782a-46ba-a66f-db1045379b28"), "ProjectFlag11", "ProjectFlag11", 24094, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d9ecaf55-1ea7-49aa-8f24-809cb7a7bae3"), "ProjectFlag12", "ProjectFlag12", 24095, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("9820c60b-714d-4605-9d31-d1664014dfe4"), "ProjectFlag13", "ProjectFlag13", 24096, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("0e0371d9-4fe2-46d7-a961-6ba6f7aa1526"), "ProjectFlag14", "ProjectFlag14", 24097, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("19ab0683-3783-4927-bfd1-1185bcd32903"), "ProjectFlag15", "ProjectFlag15", 24098, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("9e5feca5-c54d-400b-aec1-0c36dbce8fd4"), "ProjectFlag16", "ProjectFlag16", 24099, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("a5f08bb2-4db9-415d-9996-9c13ab23fbeb"), "ProjectFlag17", "ProjectFlag17", 24100, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("de6b0665-eb32-452b-b087-471fec481d35"), "ProjectFlag18", "ProjectFlag18", 24101, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("eafb7534-4ae5-4544-9856-00f1ebefab9c"), "ProjectFlag19", "ProjectFlag19", 24102, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("2f8656fa-791e-4499-92df-d198fa2729a0"), "ProjectFlag20", "ProjectFlag20", 24103, 17, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("eaf5c30e-660c-4b2d-8539-e4e4abf95d08"), "ProjectNumber1", "ProjectNumber1", 24104, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d8059d71-401a-421d-a2d2-b66f5a6bd6d6"), "ProjectNumber2", "ProjectNumber2", 24105, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("5aa15c0c-907c-48ea-a5bf-1096f1fc7d14"), "ProjectNumber3", "ProjectNumber3", 24106, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("6207b3cf-4b89-4be5-88e1-a287e494001b"), "ProjectNumber4", "ProjectNumber4", 24107, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("bcca67eb-83a0-4603-8d9f-fb22a03b14cc"), "ProjectNumber5", "ProjectNumber5", 24108, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d1b88dda-e454-4f97-99a7-cc5e37af3d6c"), "ProjectNumber6", "ProjectNumber6", 24109, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("8608ec1a-bb0a-4bee-bb17-031c95175b63"), "ProjectNumber7", "ProjectNumber7", 24110, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("979d8dc5-7b39-4866-8ae3-e585579b7aef"), "ProjectNumber8", "ProjectNumber8", 24111, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("9ae8e625-b930-4450-add2-5d6e06285335"), "ProjectNumber9", "ProjectNumber9", 24112, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("83a57c0b-8ac9-4e17-b02f-0ec8f77c9b39"), "ProjectNumber10", "ProjectNumber10", 24113, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("282af4df-ae2b-43cf-9805-5441e507a9e9"), "ProjectNumber11", "ProjectNumber11", 24114, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("ff4d6c6d-394d-4814-aa98-088cac8890fb"), "ProjectNumber12", "ProjectNumber12", 24115, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("820a2585-f1b3-4fbf-966f-f8151d22bf17"), "ProjectNumber13", "ProjectNumber13", 24116, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("b892b19a-15de-417b-b90e-5d33151acf3b"), "ProjectNumber14", "ProjectNumber14", 24117, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("e783c7cb-240d-4dd1-aea0-c5f651405c2a"), "ProjectNumber15", "ProjectNumber15", 24118, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f45b0d13-a2f4-4cde-b2bd-2558b5403733"), "ProjectNumber16", "ProjectNumber16", 24119, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("23c9d074-db45-4fc4-ae20-23dcfecb25bd"), "ProjectNumber17", "ProjectNumber17", 24120, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("912ebe5e-85a4-4ceb-98ea-15699ae0d35b"), "ProjectNumber18", "ProjectNumber18", 24121, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("8c9c36c2-4493-4a33-b40b-85b5a9732697"), "ProjectNumber19", "ProjectNumber19", 24122, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("5e616648-6d5e-4d55-9062-50cb3a53441e"), "ProjectNumber20", "ProjectNumber20", 24123, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("dc4d309a-5526-4b50-a775-98d331495b5b"), "ProjectNumber21", "ProjectNumber21", 24124, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("3a0d6d45-8488-47dc-820e-f99a97be7dbf"), "ProjectNumber22", "ProjectNumber22", 24125, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("82908ade-2db8-453a-99de-7aa4571bd979"), "ProjectNumber23", "ProjectNumber23", 24126, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("b0fdf134-db5f-4683-887b-fb93da15c34b"), "ProjectNumber24", "ProjectNumber24", 24127, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("87e62e47-b7b9-4e3d-a2a5-65b90dcba228"), "ProjectNumber25", "ProjectNumber25", 24128, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("04efca40-9b26-4bd5-a707-1ca2f63265a7"), "ProjectNumber26", "ProjectNumber26", 24129, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("ae62d627-6a92-4f76-9a9f-1c7fbf734c93"), "ProjectNumber27", "ProjectNumber27", 24130, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f707563b-cde6-4b92-9526-5445b3cb5f67"), "ProjectNumber28", "ProjectNumber28", 24131, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("532a5ddb-1b73-4bf9-825b-f170b71c3d07"), "ProjectNumber29", "ProjectNumber29", 24132, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("906eeec2-22ce-4e9d-a0bf-4b88f63dcc6b"), "ProjectNumber30", "ProjectNumber30", 24133, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("e8ccc5a1-9e69-4bf5-93fe-1fd29c3418c9"), "ProjectNumber31", "ProjectNumber31", 24134, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("9601fc7a-bf64-4a9f-84eb-247d7e46db3b"), "ProjectNumber32", "ProjectNumber32", 24135, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("daf3abc4-0ed6-4517-95f6-b0db79ccd8e2"), "ProjectNumber33", "ProjectNumber33", 24136, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("5654fb14-7502-4eaa-9b1b-85bd2948a302"), "ProjectNumber34", "ProjectNumber34", 24137, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("103a6c77-8d15-4f8b-a546-c6115143777a"), "ProjectNumber35", "ProjectNumber35", 24138, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("375cf84b-a011-484d-86b9-8a6e1568b8d3"), "ProjectNumber36", "ProjectNumber36", 24139, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("e493cb4a-1817-44dc-a813-254c73e83a3e"), "ProjectNumber37", "ProjectNumber37", 24140, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("663c2c1e-376d-47be-9f40-238151dd4592"), "ProjectNumber38", "ProjectNumber38", 24141, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("3ea479f2-f61c-4ff1-a1bc-a65df139e2fa"), "ProjectNumber39", "ProjectNumber39", 24142, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("97d372e2-39b8-4e5c-88e5-85e2b6827d67"), "ProjectNumber40", "ProjectNumber40", 24143, 15, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("78c2e468-b731-4100-89c7-aea793de6ae4"), "ProjectText1", "ProjectText1", 24144, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("851b3d3d-f6e1-416c-85d2-49f85b724417"), "ProjectText2", "ProjectText2", 24145, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("806e216f-8930-4601-8f55-3fde7334decd"), "ProjectText3", "ProjectText3", 24146, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("b680c531-fbd8-4fe1-9f43-04c96a8b4bfd"), "ProjectText4", "ProjectText4", 24147, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("1b91a7d9-c868-4f81-bf2e-0f9039335053"), "ProjectText5", "ProjectText5", 24148, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("46744541-0990-48a9-a074-dd8a7f872374"), "ProjectText6", "ProjectText6", 24149, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("576c1bb5-905f-4a31-82c8-e574d0d0dcc8"), "ProjectText7", "ProjectText7", 24150, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("bc668570-12d2-45b1-9511-f957e49e8c8d"), "ProjectText8", "ProjectText8", 24151, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("74dc6183-7a91-474a-946a-de85ec7d097f"), "ProjectText9", "ProjectText9", 24152, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("19ca7bb5-caab-4c40-86ca-f17911118f10"), "ProjectText10", "ProjectText10", 24153, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("9cbe2470-01b5-45d5-a36d-273acef1d997"), "ProjectText11", "ProjectText11", 24154, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("cbb5a325-c54c-4e04-85d0-d336a5d9eb1a"), "ProjectText12", "ProjectText12", 24155, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("dfca04db-5289-4afc-aa87-decc24670cfd"), "ProjectText13", "ProjectText13", 24156, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d92de22a-daf3-4a95-b8f2-7ccfe49c67fa"), "ProjectText14", "ProjectText14", 24157, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("b949e2ea-740d-4957-9d93-d085de9885e2"), "ProjectText15", "ProjectText15", 24158, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("536b2e29-1d13-4e62-ade5-7f88478e9aec"), "ProjectText16", "ProjectText16", 24159, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("4d130c0e-8bfb-47e4-817e-43cccb91532a"), "ProjectText17", "ProjectText17", 24160, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("54417760-330a-4e02-b33f-1c9b3e4ee490"), "ProjectText18", "ProjectText18", 24161, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("dadf4796-2cd5-41a2-a92a-2898b27c9620"), "ProjectText19", "ProjectText19", 24162, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("066f95cb-302f-4d7b-8b95-2f5065e5069b"), "ProjectText20", "ProjectText20", 24163, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("b0969c6e-1d81-465d-be65-bca9f5911b42"), "ProjectText21", "ProjectText21", 24164, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("270189be-b1dd-4a3b-a52e-41c3fc1ce7b4"), "ProjectText22", "ProjectText22", 24165, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("38aacad1-d3df-4ca9-b083-362d751243de"), "ProjectText23", "ProjectText23", 24166, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d641ca43-73bc-453c-b530-b277371bc840"), "ProjectText24", "ProjectText24", 24167, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("ab3fa2be-22d7-44ac-9fd3-9249f73622f8"), "ProjectText25", "ProjectText25", 24168, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("36bce38f-c38b-40bc-8e5c-852646f96eb8"), "ProjectText26", "ProjectText26", 24169, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("a3a70308-d6b2-4c1c-9f16-16f4477d8736"), "ProjectText27", "ProjectText27", 24170, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("129699b4-4b56-4017-8f73-3054c90ca884"), "ProjectText28", "ProjectText28", 24171, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("093cceaf-a20d-42c3-a48f-34debc03e2ec"), "ProjectText29", "ProjectText29", 24172, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("0bf99b4a-0bde-4ff0-9023-0197b1e54251"), "ProjectText30", "ProjectText30", 24173, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d6845448-b1b8-4a90-89e3-5728eab807a7"), "ProjectText31", "ProjectText31", 24174, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("8fda8578-c536-4a1c-ae5b-64352cc12d98"), "ProjectText32", "ProjectText32", 24175, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("d323d44e-a393-4ba4-8526-0d57d1d761b9"), "ProjectText33", "ProjectText33", 24176, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("93a109bc-bd4e-4eee-aa80-c3a5db4715e6"), "ProjectText34", "ProjectText34", 24177, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("7491aac7-11cd-4f1b-833e-75f7292ceef1"), "ProjectText35", "ProjectText35", 24178, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f9ee5bb1-6ea8-4eff-afec-d4b2c868f255"), "ProjectText36", "ProjectText36", 24179, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("bc14cdde-e7b5-4045-85a3-272ab08dc755"), "ProjectText37", "ProjectText37", 24180, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("0ab6925d-fe4d-4d65-9d61-c5147e053d00"), "ProjectText38", "ProjectText38", 24181, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("f1506c95-ae44-40b8-8e58-7ebdaec49717"), "ProjectText39", "ProjectText39", 24182, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(new Guid("414d05c5-4c4b-4e65-9672-c39a5a60640a"), "ProjectText40", "ProjectText40", 24183, 21, ViewTableUID.Task, 0, 0, 0, 0, 2, 0, 0, 0),
		new StaticViewFieldData(FieldUID.EngagementSubmitterResName, "EngagementSubmitterResName", "SUBMITTER_RES_NAME", 26479, 21, ViewTableUID.Engagement, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.EngagementName, "EngagementName", "EGMT_NAME", 26486, 21, ViewTableUID.Engagement, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.EngagementProjectName, "EngagementProjectName", "PROJ_NAME", 21051, 21, ViewTableUID.Engagement, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.EngagementReviewerResName, "EngagementReviewerResName", "REVIEWER_RES_NAME", 26482, 21, ViewTableUID.Engagement, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.EngagementResName, "EngagementResName", "RES_NAME", 21050, 21, ViewTableUID.Engagement, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.EngagementState, "EngagementState", "STATUS", 26481, 64, ViewTableUID.Engagement, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.EngagementLastModified, "EngagementLastModified", "LAST_MODIFIED_BY_RES_NAME", 26483, 21, ViewTableUID.Engagement, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.EngagementCreatedDate, "EngagementCreatedDate", "CREATED_DATE", 21085, 4, ViewTableUID.Engagement, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.EngagementSubmittedDate, "EngagementSubmittedDate", "SUBMITTED_DATE", 26484, 4, ViewTableUID.Engagement, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.EngagementReviewedDate, "EngagementReviewedDate", "REVIEWED_DATE", 26485, 4, ViewTableUID.Engagement, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.EngagementProposedStartDate, "EngagementProposedStartDate", "PROPOSED_START_DATE", 21034, 4, ViewTableUID.Engagement, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.EngagementProposedFinishDate, "EngagementProposedFinishDate", "PROPOSED_FINISH_DATE", 21015, 27, ViewTableUID.Engagement, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.EngagementProposedWork, "EngagementProposedWork", "PROPOSED_WORK", 21045, 8, ViewTableUID.Engagement, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.EngagementProposedMaxUnit, "EngagementProposedMaxUnit", "PROPOSED_MAX_UNITS", 21265, 12, ViewTableUID.Engagement, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.EngagementCommittedStartDate, "EngagementCommittedStartDate", "COMMITTED_START_DATE", 21034, 4, ViewTableUID.Engagement, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.EngagementCommittedFinishDate, "EngagementCommittedFinishDate", "COMMITTED_FINISH_DATE", 21015, 27, ViewTableUID.Engagement, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.EngagementCommittedWork, "EngagementCommittedWork", "COMMITTED_WORK", 21045, 8, ViewTableUID.Engagement, 0, 0, 0, 0, 0, 0, 0, 0),
		new StaticViewFieldData(FieldUID.EngagementCommittedMaxUnit, "EngagementCommittedMaxUnit", "COMMITTED_MAX_UNITS", 21265, 12, ViewTableUID.Engagement, 0, 0, 0, 0, 0, 0, 0, 0)
	};
}
