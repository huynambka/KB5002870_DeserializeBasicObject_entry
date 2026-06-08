using System;
using System.ComponentModel;
using System.Data.SqlTypes;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.AnalysisServices;
using Microsoft.Office.Project.PI.CBSCommon;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.CBSLayer;

[QueueMsgProcessor(QueueConstants.QueueMsgType.CBSRequest, QueueConstants.QueueID.ProjectQ, true)]
internal class ProcessCBSRequestMessage : ProcessMessageBase
{
	private enum RelativeDateTimeDirectcion : short
	{
		Backward,
		Forward
	}

	private IPlatformContext _context;

	private IProcessMessage _rendezvousProcessor;

	public ProcessCBSRequestMessage(IPlatformContext context)
	{
		_context = context;
		_rendezvousProcessor = new ProcessRendezvousMessage(_context);
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext messageContext)
	{
		if (msg.MessageBody == null)
		{
			messageContext.ReturnValue = QueueProcReturnType.AbortGroup;
			return;
		}
		bool flag = false;
		try
		{
			if (msg.MessageBody is CBSProjRendezvousMessage)
			{
				_rendezvousProcessor.HandleMessage(msg, messageGroup, jobTicket, messageContext);
			}
			else
			{
				_context.Error.SendTraceTag(947091303u, ULSCat.msoulscat_PS_ProjectCubeBuilding, ULSTraceLevel.Medium, "[QUEUE] {0}", messageGroup.MessageType.ToString() + " Rendezvous is ready. Executing.");
				if (!(msg.MessageBody is CBSQueueMessage cbsMsg))
				{
					messageContext.ReturnValue = QueueProcReturnType.AbortGroup;
					return;
				}
				_context.Error.SendEventTag(946430839u, ULSCat.msoulscat_PS_ProjectCubeBuilding, PSUlsEventID.CBSRequestProcessStartInformationEvent);
				ProcessCBSMessage(cbsMsg, messageGroup, jobTicket, messageContext);
				flag = true;
				_context.Error.SendEventTag(946430840u, ULSCat.msoulscat_PS_ProjectCubeBuilding, PSUlsEventID.CBSRequestProcessEndInformationEvent);
			}
		}
		catch (Exception ex)
		{
			flag = false;
			PSErrorID pSErrorID = PSErrorID.CBSGeneralFailure;
			CBSProcessException ex2 = (CBSProcessException)(object)((ex is CBSProcessException) ? ex : null);
			if (ex2 != null)
			{
				pSErrorID = CubeGeneratorErrorCodeToPSErrorID(ex2.ErrorId);
			}
			switch (pSErrorID)
			{
			case PSErrorID.CBSDsoNotInstalled:
				_context.Error.AddGeneralErrorTag(946430841u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "CBS message processor failed", pSErrorID, msg.MessageBody.ToString());
				break;
			default:
				_context.Error.AddGeneralErrorTag(946430842u, ULSCat.msoulscat_PS_ProjectCubeBuilding, "CBS message processor failed", pSErrorID, msg.MessageBody.ToString(), ex.Message);
				break;
			case PSErrorID.GeneralActionCanceledByEventHandler:
				break;
			}
			_context.Error.SendTraceTag(947091304u, ULSCat.msoulscat_PS_ProjectCubeBuilding, ULSTraceLevel.Medium, "[CBS] ULS Event: {0} was associated with exception: {1}", pSErrorID, ex);
		}
		messageContext.ReturnValue = ((flag && messageContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : messageContext.ReturnValue);
	}

	private void LoadServerType()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		Server val = new Server();
		((Component)(object)val).Dispose();
	}

	private void ProcessCBSMessage(CBSQueueMessage cbsMsg, Group messageGroup, JobTicket jobTicket, MessageContext messageContext)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Expected O, but got Unknown
		messageContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		CubeAdmin cubeAdmin = new CubeAdmin(_context);
		int[] installedLanguages = LanguageUtility.GetInstalledLanguages(_context);
		CBSResource val = new CBSResource(_context.DefaultLCID, installedLanguages);
		try
		{
			_context.Error.SendTraceTag(947091305u, ULSCat.msoulscat_PS_ProjectCubeBuilding, ULSTraceLevel.Medium, "[CBS] Start CBS run");
			try
			{
				LoadServerType();
			}
			catch (TypeLoadException ex)
			{
				throw new CBSProcessException(CubeStatus.CbsProcessErrorId.AmoNotInstalled, val.GetFormattedString("Init_MissingDAMOOnPSIServer", new object[2] { cbsMsg.ASServerName, ex.Message }));
			}
			catch (FileNotFoundException ex2)
			{
				throw new CBSProcessException(CubeStatus.CbsProcessErrorId.AmoNotInstalled, val.GetFormattedString("Init_MissingDAMOOnPSIServer", new object[2] { cbsMsg.ASServerName, ex2.Message }));
			}
			catch (FileLoadException ex3)
			{
				throw new CBSProcessException(CubeStatus.CbsProcessErrorId.AmoNotInstalled, val.GetFormattedString("Init_MissingDAMOOnPSIServer", new object[2] { cbsMsg.ASServerName, ex3.Message }));
			}
			RefreshOlapView(val, cbsMsg.olapDatabaseUID);
			cubeAdmin.MarkStatusStageEnd(cbsMsg.olapDatabaseUID, CubeStatus.BuildStage.Init, PlatformContextUtility.GetCurrentDateTime(_context));
			cubeAdmin.DeletePriorRunStatusNoResult(cbsMsg.olapDatabaseUID);
			string text = CallPreEvent(cbsMsg, cubeAdmin, val, messageContext);
			if (text == null)
			{
				CubeGenerationSettings cubeGenerationSettings = GetCubeGenerationSettings(cbsMsg, cubeAdmin);
				OlapDatabaseDescription olapDatabaseDescription = DetermineOlapDatabaseStructure(cbsMsg, cubeAdmin, val, messageContext);
				GenerateOlapDatabase(cubeGenerationSettings, olapDatabaseDescription, cbsMsg, cubeAdmin, val, messageContext);
				CallPostCubeBuildEvent(cbsMsg, cubeAdmin, val);
				ProcessOlapDatabase(cubeGenerationSettings, cbsMsg, cubeAdmin, val, messageContext);
				CallPostProcessEvent(cbsMsg, cubeAdmin, val);
				cubeAdmin.SaveCbsStatusMessageLocalized(cbsMsg.olapDatabaseUID, CubeStatus.MessageStatus.Succeed, CubeStatus.BuildStage.Done, CubeStatus.MessageLevel.Summary, "Done_Success");
				cubeAdmin.MarkStatusStageEnd(cbsMsg.olapDatabaseUID, CubeStatus.BuildStage.Done, PlatformContextUtility.GetCurrentDateTime(_context));
				try
				{
					CultureInfo[] cultures = installedLanguages.Select((int lcid) => CultureInfo.GetCultureInfo(lcid)).ToArray();
					bool pwaBIDocLibFeatureActivated = false;
					SPSite val2 = new SPSite(_context.Site.ID, _context.Site.Zone, SPUserToken.SystemAccount);
					try
					{
						SPSiteUtility.DoActionForPwaWeb(val2, delegate(SPWeb web)
						{
							if (web.Features[ReportingConstants.PWABIDocLibsFeatureId] != null)
							{
								pwaBIDocLibFeatureActivated = true;
								CubeReportsUploader cubeReportsUploader = new CubeReportsUploader(_context, cbsMsg.olapDatabaseUID, web);
								_context.Error.SendTraceTag(5624017u, ULSCat.msoulscat_PS_ProjectCubeBuilding, ULSTraceLevel.Medium, "PWABIDocLibsFeature activated. Reports will be uploaded to the new Document Libraries for Site {0}", _context.Site.ID);
								cubeReportsUploader.UploadContent();
							}
						});
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
					if (!pwaBIDocLibFeatureActivated)
					{
						using (ProjectServerReportCenter projectServerReportCenter = new ProjectServerReportCenter(_context))
						{
							projectServerReportCenter.OpenReportCenter();
							projectServerReportCenter.DeployAllContentForOlapDatabase(cbsMsg.olapDatabaseUID, cultures);
							return;
						}
					}
					return;
				}
				catch (Exception ex4)
				{
					_context.Error.SendTraceTag(2003657331u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "[EUR] Failed to deploy the Report Center excel content for Olap database. Project server Olap database UID {0}. Error: {1}", cbsMsg.olapDatabaseUID, ex4);
					return;
				}
			}
			string formattedString = val.GetFormattedString("CBS_CanceledByPreEvent", new object[1] { text });
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.CBSCanceledByPreEvent, formattedString);
		}
		catch (Exception ex5)
		{
			messageContext.ReturnValue = QueueProcReturnType.AbortGroup;
			try
			{
				cubeAdmin.SaveCbsStatusMessageLocalized(cbsMsg.olapDatabaseUID, CubeStatus.MessageStatus.Fail, CubeStatus.BuildStage.Done, CubeStatus.MessageLevel.Summary, "CBS_CubeGenerateFail", ex5.Message);
				cubeAdmin.MarkStatusStageEnd(cbsMsg.olapDatabaseUID, CubeStatus.BuildStage.Done, PlatformContextUtility.GetCurrentDateTime(_context));
			}
			catch (Exception)
			{
			}
			throw;
		}
	}

	private void RefreshOlapView(CBSResource cbsResource, Guid olapDatabaseUid)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			_context.Dal.Reporting.ReportingMetadata.GenerateDynamicOlapLookupTableViews(olapDatabaseUid);
			_context.Dal.Reporting.ReportingMetadata.CreateTimeByDayDynamicOlapView(olapDatabaseUid);
			_context.Dal.Reporting.ReportingMetadata.CreateEpmFlagLookupTableDynamicOlapView(olapDatabaseUid);
			_context.Dal.Reporting.ReportingMetadata.CreateDynamicEpmOlapViews(olapDatabaseUid);
			_context.Dal.Reporting.ReportingMetadata.RefreshOlapViews(olapDatabaseUid);
		}
		catch (Exception ex)
		{
			string text = "";
			text = cbsResource.GetFormattedString("CBS_ErrorGeneratingOlapViews", new object[0]);
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.MetadataProcessingFailure, text, ex);
		}
	}

	private OlapDatabaseDescription DetermineOlapDatabaseStructure(CBSQueueMessage cbsMsg, CubeAdmin cubeAdmin, CBSResource cbsResource, MessageContext messageContext)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected O, but got Unknown
		cubeAdmin.SaveCbsStatusMessageLocalized(cbsMsg.olapDatabaseUID, CubeStatus.MessageStatus.Succeed, CubeStatus.BuildStage.StructDetermine, CubeStatus.MessageLevel.Summary, "StructDetermine_SummarySuccess");
		ICBSStagingDBProvider reportingMetadata = (ICBSStagingDBProvider)(object)_context.Dal.Reporting.ReportingMetadata;
		OlapDatabaseDescription val = new OlapDatabaseDescription(_context.Site.ID, cbsMsg.olapDatabaseUID, cbsResource);
		try
		{
			val.BuildDatabaseDescription(reportingMetadata);
		}
		catch (Exception ex)
		{
			try
			{
				_context.Error.SendTraceTag(947091307u, ULSCat.msoulscat_PS_ProjectCubeBuilding, ULSTraceLevel.Medium, "[CBS] Error while generating the cube metadata information. {0}", ex);
				cubeAdmin.SaveCbsStatusMessageLocalized(cbsMsg.olapDatabaseUID, CubeStatus.MessageStatus.Fail, CubeStatus.BuildStage.StructDetermine, CubeStatus.MessageLevel.SubLevel, "CBS_ErrorGeneratingOlapMetadata", ex.Message);
				cubeAdmin.MarkStatusStageEnd(cbsMsg.olapDatabaseUID, CubeStatus.BuildStage.StructDetermine, PlatformContextUtility.GetCurrentDateTime(_context));
			}
			catch (Exception)
			{
			}
			CBSProcessException ex3 = (CBSProcessException)(object)((ex is CBSProcessException) ? ex : null);
			if (ex3 != null)
			{
				throw;
			}
			string text = "";
			try
			{
				text = cbsResource.GetFormattedString("CBS_ErrorGeneratingOlapMetadata", new object[1] { ex.Message });
			}
			catch (Exception)
			{
			}
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.MetadataProcessingFailure, text, ex);
		}
		try
		{
			CubeSettingsDataSet cubeSettingsDataSet = cubeAdmin.ReadCalculatedMemberDefinitions2(cbsMsg.olapDatabaseUID);
			for (int i = 0; i < cubeSettingsDataSet.CalculatedMembers.Rows.Count; i++)
			{
				CubeSettingsDataSet.CalculatedMembersRow calculatedMembersRow = cubeSettingsDataSet.CalculatedMembers[i];
				CalculatedMemberDescription val2 = new CalculatedMemberDescription(cbsResource, calculatedMembersRow.CubeID, calculatedMembersRow.MemberName, calculatedMembersRow.MemberDefinition, CalculatedMemberDescription.IntrinsicCalculatedCommandDescription);
				val.AddUserDefinedCalculatedMembers(val2);
			}
		}
		catch (Exception ex5)
		{
			try
			{
				_context.Error.SendTraceTag(947091308u, ULSCat.msoulscat_PS_ProjectCubeBuilding, ULSTraceLevel.Medium, "[CBS] Error while preparing the data about user defined calculated members. {0}", ex5);
				cubeAdmin.SaveCbsStatusMessageLocalized(cbsMsg.olapDatabaseUID, CubeStatus.MessageStatus.Fail, CubeStatus.BuildStage.StructDetermine, CubeStatus.MessageLevel.SubLevel, "CBS_ErrorPreparingCustomCalculatedMemberData", ex5.Message);
				cubeAdmin.MarkStatusStageEnd(cbsMsg.olapDatabaseUID, CubeStatus.BuildStage.StructDetermine, PlatformContextUtility.GetCurrentDateTime(_context));
			}
			catch (Exception)
			{
			}
			CBSProcessException ex7 = (CBSProcessException)(object)((ex5 is CBSProcessException) ? ex5 : null);
			if (ex7 != null)
			{
				throw;
			}
			string text2 = "";
			try
			{
				text2 = cbsResource.GetFormattedString("CBS_ErrorPreparingCustomCalculatedMemberData", new object[1] { ex5.Message });
			}
			catch (Exception)
			{
			}
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.MetadataProcessingFailure, text2, ex5);
		}
		cubeAdmin.MarkStatusStageEnd(cbsMsg.olapDatabaseUID, CubeStatus.BuildStage.StructDetermine, PlatformContextUtility.GetCurrentDateTime(_context));
		return val;
	}

	private void GenerateOlapDatabase(CubeGenerationSettings cubeGenerationSettings, OlapDatabaseDescription olapDatabaseDescription, CBSQueueMessage cbsMsg, CubeAdmin cubeAdmin, CBSResource cbsResource, MessageContext messageContext)
	{
		cubeAdmin.SaveCbsStatusMessageLocalized(cbsMsg.olapDatabaseUID, CubeStatus.MessageStatus.Succeed, CubeStatus.BuildStage.BuildOlapCube, CubeStatus.MessageLevel.Summary, "BuildCube_Summary");
		try
		{
			Guid olapDatabaseUID = cbsMsg.olapDatabaseUID;
			BuildOlapCubes(CubeStatus.BuildStage.BuildOlapCube, cubeAdmin, cbsResource, cubeGenerationSettings, olapDatabaseDescription, olapDatabaseUID);
			cubeAdmin.MarkStatusStageEnd(cbsMsg.olapDatabaseUID, CubeStatus.BuildStage.BuildOlapCube, PlatformContextUtility.GetCurrentDateTime(_context));
		}
		catch (Exception ex)
		{
			try
			{
				_context.Error.SendTraceTag(947091309u, ULSCat.msoulscat_PS_ProjectCubeBuilding, ULSTraceLevel.Medium, "[CBS] Error while generating the OLAP cube. Error: {0}", ex);
				cubeAdmin.MarkStatusStageEnd(cbsMsg.olapDatabaseUID, CubeStatus.BuildStage.BuildOlapCube, PlatformContextUtility.GetCurrentDateTime(_context));
			}
			catch (Exception)
			{
			}
			throw;
		}
	}

	private void ProcessOlapDatabase(CubeGenerationSettings cubeGenerationSettings, CBSQueueMessage cbsMsg, CubeAdmin cubeAdmin, CBSResource cbsResource, MessageContext messageContext)
	{
		cubeAdmin.SaveCbsStatusMessageLocalized(cbsMsg.olapDatabaseUID, CubeStatus.MessageStatus.Succeed, CubeStatus.BuildStage.ProcessOlapCube, CubeStatus.MessageLevel.Summary, "ProcessCube_Summary");
		try
		{
			Guid olapDatabaseUID = cbsMsg.olapDatabaseUID;
			BuildOlapCubes(CubeStatus.BuildStage.ProcessOlapCube, cubeAdmin, cbsResource, cubeGenerationSettings, null, olapDatabaseUID);
			cubeAdmin.MarkStatusStageEnd(cbsMsg.olapDatabaseUID, CubeStatus.BuildStage.ProcessOlapCube, PlatformContextUtility.GetCurrentDateTime(_context));
		}
		catch (Exception ex)
		{
			try
			{
				_context.Error.SendTraceTag(947350324u, ULSCat.msoulscat_PS_ProjectCubeBuilding, ULSTraceLevel.Medium, "[CBS] Error while generating the OLAP cube. Error: {0}", ex);
				cubeAdmin.MarkStatusStageEnd(cbsMsg.olapDatabaseUID, CubeStatus.BuildStage.ProcessOlapCube, PlatformContextUtility.GetCurrentDateTime(_context));
			}
			catch (Exception)
			{
			}
			throw;
		}
	}

	private CubeGenerationSettings GetCubeGenerationSettings(CBSQueueMessage cbsMsg, CubeAdmin cubeAdmin)
	{
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Expected O, but got Unknown
		ReportingMetadataDal reportingMetadata = _context.Dal.Reporting.ReportingMetadata;
		reportingMetadata.GetDateTimeRange(out var dtStartRange, out var dtEndRange);
		GetDateRange(cbsMsg.iRangeChoice, cbsMsg.iPastNum, cbsMsg.iPastUnit, cbsMsg.iNextNum, cbsMsg.iNextUnit, cbsMsg.dtFromDate, cbsMsg.dtToDate, out var dtStartDateRange, out var dtEndDateRange);
		bool flag = false;
		bool flag2 = IsDateInRange(dtStartDateRange, dtStartRange, dtEndRange);
		bool flag3 = IsDateInRange(dtEndDateRange, dtStartRange, dtEndRange);
		if (cbsMsg.iRangeChoice != 0 && (flag2 || flag3))
		{
			flag = true;
			if (!flag2 || !flag3)
			{
				if (flag2)
				{
					cubeAdmin?.SaveCbsStatusMessageLocalized(cbsMsg.olapDatabaseUID, CubeStatus.MessageStatus.Warning, CubeStatus.BuildStage.Init, CubeStatus.MessageLevel.SubLevel, "BUILDCUBE_DATERANGEREMAP", dtStartDateRange, dtEndDateRange, dtStartRange, dtEndRange);
					dtEndDateRange = dtEndRange;
				}
				else
				{
					cubeAdmin?.SaveCbsStatusMessageLocalized(cbsMsg.olapDatabaseUID, CubeStatus.MessageStatus.Warning, CubeStatus.BuildStage.Init, CubeStatus.MessageLevel.SubLevel, "BUILDCUBE_DATERANGEREMAP", dtStartDateRange, dtEndDateRange, dtStartRange, dtEndRange);
					dtStartDateRange = dtStartRange;
				}
			}
		}
		DAL.GetSqlNames(_context, DataStoreEnum.ReportingStore, out var strSqlServerInstanceName, out var strSqlServerName, out var strDatabaseName);
		string text = strSqlServerName;
		if (strSqlServerInstanceName != null)
		{
			strSqlServerInstanceName = strSqlServerInstanceName.Trim();
			if (strSqlServerInstanceName != "")
			{
				text = text + "\\" + strSqlServerInstanceName;
			}
		}
		string text2 = "Provider=SQLNCLI11;Data Source=" + text + ";Initial Catalog=" + strDatabaseName + ";Integrated Security=SSPI;Persist Security Info=False";
		return new CubeGenerationSettings(cbsMsg.ASServerName, cbsMsg.ASDBName, cbsMsg.ASDatabaseDescription, text2, dtStartDateRange, dtEndDateRange, flag);
	}

	private bool IsDateInRange(DateTime dtQuery, DateTime dtBeginRange, DateTime dtEndRange)
	{
		if (dtQuery >= dtBeginRange && dtQuery <= dtEndRange)
		{
			return true;
		}
		return false;
	}

	private void GetRelativeDateTime(RelativeDateTimeDirectcion direction, DateTime dtNow, int iNum, int iUnit, out DateTime dtDateRange)
	{
		dtDateRange = dtNow;
		int num = 1;
		if (direction == RelativeDateTimeDirectcion.Backward)
		{
			num = -1;
		}
		try
		{
			switch (iUnit)
			{
			case 0:
				dtDateRange = dtNow.AddDays(num * iNum);
				break;
			case 1:
				dtDateRange = dtNow.AddDays(num * iNum * 7);
				break;
			case 2:
				dtDateRange = dtNow.AddMonths(num * iNum);
				break;
			}
		}
		catch (ArgumentOutOfRangeException)
		{
			dtDateRange = (DateTime)((num == -1) ? SqlDateTime.MinValue : SqlDateTime.MaxValue);
		}
	}

	private void GetDateRange(int iRangeChoice, int iPastNum, int iPastUnit, int iNextNum, int iNextUnit, DateTime dtFromDate, DateTime dtToDate, out DateTime dtStartDateRange, out DateTime dtEndDateRange)
	{
		dtStartDateRange = DateTime.MinValue;
		dtEndDateRange = DateTime.MaxValue;
		switch (iRangeChoice)
		{
		case 1:
		{
			DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
			GetRelativeDateTime(RelativeDateTimeDirectcion.Backward, currentDateTime, iPastNum, iPastUnit, out dtStartDateRange);
			GetRelativeDateTime(RelativeDateTimeDirectcion.Forward, currentDateTime, iNextNum, iNextUnit, out dtEndDateRange);
			break;
		}
		case 2:
			dtStartDateRange = dtFromDate;
			dtEndDateRange = dtToDate;
			break;
		case 0:
			break;
		}
	}

	private void BuildOlapCubes(CubeStatus.BuildStage buildStage, CubeAdmin cubeAdmin, CBSResource cbsResource, CubeGenerationSettings cubeGenerationSettings, OlapDatabaseDescription olapDatabaseDescription, Guid requestUid)
	{
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			cubeAdmin.SaveCbsStatusMessageLocalized(requestUid, CubeStatus.MessageStatus.Information, buildStage, CubeStatus.MessageLevel.ProcessSubLevelHidden, "CBS_EnterProjectServerBuildOlapCubes");
			switch (buildStage)
			{
			case CubeStatus.BuildStage.BuildOlapCube:
			{
				OlapDatabaseBuilder olapDatabaseBuilder2 = new OlapDatabaseBuilder(_context, buildStage, cubeAdmin, requestUid, cbsResource, cubeGenerationSettings, olapDatabaseDescription);
				olapDatabaseBuilder2.GenerateOlapDatabase();
				break;
			}
			case CubeStatus.BuildStage.ProcessOlapCube:
			{
				OlapDatabaseBuilder olapDatabaseBuilder = new OlapDatabaseBuilder(_context, buildStage, cubeAdmin, requestUid, cbsResource, cubeGenerationSettings, null);
				olapDatabaseBuilder.ProcessOlapDatabase();
				break;
			}
			default:
				_context.Error.SendTraceTag(1836674660u, ULSCat.msoulscat_PS_ProjectCubeBuilding, ULSTraceLevel.Medium, "BuildOlapCubes failed due to incorrect BuildCube value");
				break;
			}
			cubeAdmin.SaveCbsStatusMessageLocalized(requestUid, CubeStatus.MessageStatus.Information, buildStage, CubeStatus.MessageLevel.ProcessSubLevelHidden, "CBS_ExitProjectServerBuildOlapCubes");
		}
		catch (Exception ex)
		{
			string message = ex.Message;
			_context.Error.SendTraceTag(1836674661u, ULSCat.msoulscat_PS_ProjectCubeBuilding, ULSTraceLevel.Medium, "Error generating Project Server cubes. Error: '" + message + "'");
			try
			{
				if (cbsResource != null)
				{
					cubeAdmin.SaveCbsStatusMessageLocalized(requestUid, CubeStatus.MessageStatus.Information, buildStage, CubeStatus.MessageLevel.ProcessSubLevelHidden, "CBS_ProjectServerBuildOlapCubesFailed", ex.Message);
					cubeAdmin.SaveCbsStatusMessage(requestUid, CubeStatus.MessageStatus.Fail, buildStage, CubeStatus.MessageLevel.ProcessSubLevelHidden, string.Format(CultureInfo.InvariantCulture, "ProjectServer BuildOlapCubes failed with exception: {0} ", new object[1] { ex.ToString() }));
				}
			}
			catch (Exception)
			{
			}
			CBSProcessException ex3 = (CBSProcessException)(object)((ex is CBSProcessException) ? ex : null);
			if (ex3 != null)
			{
				throw new CBSProcessException(ex3.ErrorId, message);
			}
			throw new CBSProcessException(CubeStatus.CbsProcessErrorId.GeneralFailure, message);
		}
	}

	private PSErrorID CubeGeneratorErrorCodeToPSErrorID(CubeStatus.CbsProcessErrorId cbsProcessErrorId)
	{
		return cbsProcessErrorId switch
		{
			CubeStatus.CbsProcessErrorId.GeneralFailure => PSErrorID.CBSGeneralFailure, 
			CubeStatus.CbsProcessErrorId.AmoNotInstalled => PSErrorID.CBSDsoNotInstalled, 
			CubeStatus.CbsProcessErrorId.ASConnectionFailure => PSErrorID.CBSASConnectionFailure, 
			CubeStatus.CbsProcessErrorId.OlapProcessingFailure => PSErrorID.CBSOlapProcessingFailure, 
			CubeStatus.CbsProcessErrorId.MetadataProcessingFailure => PSErrorID.CBSMetadataProcessingFailure, 
			CubeStatus.CbsProcessErrorId.ASServerLockTimeOut => PSErrorID.CBSASServerLockTimeOut, 
			CubeStatus.CbsProcessErrorId.OlapDatabaseSetupFailure => PSErrorID.CBSOlapDatabaseSetupFailure, 
			CubeStatus.CbsProcessErrorId.ASEntityLimitation => PSErrorID.CBSASEntityLimitation, 
			CubeStatus.CbsProcessErrorId.CBSCanceledByPreEvent => PSErrorID.GeneralActionCanceledByEventHandler, 
			CubeStatus.CbsProcessErrorId.AttemptToOverwrite => PSErrorID.CBSAttemptToOverwrite, 
			_ => PSErrorID.CBSGeneralFailure, 
		};
	}

	private string CallPreEvent(CBSQueueMessage cbsMsg, CubeAdmin cubeAdmin, CBSResource cbsResource, MessageContext messageContext)
	{
		ServerEventManager.GetServerEventManager(_context);
		cubeAdmin.SaveCbsStatusMessageLocalized(cbsMsg.olapDatabaseUID, CubeStatus.MessageStatus.Succeed, CubeStatus.BuildStage.PreBuildEvent, CubeStatus.MessageLevel.Summary, "BeforePartner_SummarySuccess");
		CubeAdminPreCubeBuildEventArgs e = new CubeAdminPreCubeBuildEventArgs(cbsMsg.ASServerName, cbsMsg.ASDBName, PSUtility.NewSequentialUid());
		e = ServerEventManager.GetServerEventManager(_context).CubeAdmin.FireCubeBuilding(_context, e);
		cubeAdmin.MarkStatusStageEnd(cbsMsg.olapDatabaseUID, CubeStatus.BuildStage.PreBuildEvent, PlatformContextUtility.GetCurrentDateTime(_context));
		if (e != null && e.Cancel)
		{
			messageContext.ReturnValue = QueueProcReturnType.CancelGroup;
			messageContext.AdminAction = QueueConstants.AdminAction.CanceledByEventHandler;
			string text = e.CancelReason;
			if (text == null)
			{
				text = "";
			}
			cubeAdmin.SaveCbsStatusMessageLocalized(cbsMsg.olapDatabaseUID, CubeStatus.MessageStatus.Succeed, CubeStatus.BuildStage.PreBuildEvent, CubeStatus.MessageLevel.Summary, "CBS_CanceledByPreEvent", text);
			return text;
		}
		if (_context.Error.HasErrors)
		{
			cubeAdmin.SaveCbsStatusMessageLocalized(cbsMsg.olapDatabaseUID, CubeStatus.MessageStatus.Fail, CubeStatus.BuildStage.PreBuildEvent, CubeStatus.MessageLevel.SubLevel, "BeforePartner_ExtensionFail");
		}
		return null;
	}

	private void CallPostCubeBuildEvent(CBSQueueMessage cbsMsg, CubeAdmin cubeAdmin, CBSResource cbsResource)
	{
		cubeAdmin.SaveCbsStatusMessageLocalized(cbsMsg.olapDatabaseUID, CubeStatus.MessageStatus.Succeed, CubeStatus.BuildStage.PostBuildEvent, CubeStatus.MessageLevel.Summary, "AfterPartner_SummarySuccess");
		CubeAdminPostCubeBuildEventArgs e = new CubeAdminPostCubeBuildEventArgs(cbsMsg.ASServerName, cbsMsg.ASDBName, PSUtility.NewSequentialUid());
		ServerEventManager.GetServerEventManager(_context).CubeAdmin.FireCubeBuilt(_context, e);
		cubeAdmin.MarkStatusStageEnd(cbsMsg.olapDatabaseUID, CubeStatus.BuildStage.PostBuildEvent, PlatformContextUtility.GetCurrentDateTime(_context));
		if (_context.Error.HasErrors)
		{
			cubeAdmin.SaveCbsStatusMessageLocalized(cbsMsg.olapDatabaseUID, CubeStatus.MessageStatus.Fail, CubeStatus.BuildStage.PostBuildEvent, CubeStatus.MessageLevel.SubLevel, "AfterPartner_ExtensionFail");
			cubeAdmin.MarkStatusStageEnd(cbsMsg.olapDatabaseUID, CubeStatus.BuildStage.PostBuildEvent, PlatformContextUtility.GetCurrentDateTime(_context));
		}
	}

	private void CallPostProcessEvent(CBSQueueMessage cbsMsg, CubeAdmin cubeAdmin, CBSResource cbsResource)
	{
		cubeAdmin.SaveCbsStatusMessageLocalized(cbsMsg.olapDatabaseUID, CubeStatus.MessageStatus.Succeed, CubeStatus.BuildStage.PostProcessEvent, CubeStatus.MessageLevel.Summary, "PostProcess_SummarySuccess");
		CubeAdminPostCubeProcessEventArgs e = new CubeAdminPostCubeProcessEventArgs(cbsMsg.ASServerName, cbsMsg.ASDBName, PSUtility.NewSequentialUid());
		ServerEventManager.GetServerEventManager(_context).CubeAdmin.FireCubeProcessed(_context, e);
		cubeAdmin.MarkStatusStageEnd(cbsMsg.olapDatabaseUID, CubeStatus.BuildStage.PostProcessEvent, PlatformContextUtility.GetCurrentDateTime(_context));
		if (_context.Error.HasErrors)
		{
			cubeAdmin.SaveCbsStatusMessageLocalized(cbsMsg.olapDatabaseUID, CubeStatus.MessageStatus.Fail, CubeStatus.BuildStage.PostProcessEvent, CubeStatus.MessageLevel.SubLevel, "PostProcess_ExtensionFail");
			cubeAdmin.MarkStatusStageEnd(cbsMsg.olapDatabaseUID, CubeStatus.BuildStage.PostProcessEvent, PlatformContextUtility.GetCurrentDateTime(_context));
		}
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext messageContext)
	{
		if (messageGroup.DuplicatesExist)
		{
			messageContext.ReturnValue = QueueProcReturnType.SkipGroup;
		}
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext messageContext, bool complete)
	{
	}
}
