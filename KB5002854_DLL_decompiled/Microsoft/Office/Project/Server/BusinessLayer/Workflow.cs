using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading;
using System.Web;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.Office.Server.Infrastructure;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;
using Microsoft.SharePoint.WorkflowServices;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class Workflow : BusinessObject
{
	private class PDPInfo : IComparable<PDPInfo>
	{
		public string Name { get; set; }

		public Guid Uid { get; set; }

		public int ID { get; set; }

		public int PageType { get; set; }

		public int CompareTo(PDPInfo PDP)
		{
			return Uid.CompareTo(PDP.Uid);
		}
	}

	internal sealed class ServiceScope : IDisposable
	{
		private Workflow _workflowBO;

		private SPWeb _web;

		private ICredentials _credentials;

		private ServiceScope _outerScope;

		internal ServiceScope(Workflow workflowBO, byte[] oauthToken)
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Expected O, but got Unknown
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Expected O, but got Unknown
			if (workflowBO == null)
			{
				throw new ArgumentNullException("workflowBO");
			}
			_web = workflowBO.ServiceWeb;
			_credentials = workflowBO.ServiceCredentials;
			IPlatformContext context = workflowBO._context;
			if (_web == null && context.PWAWebId != default(Guid))
			{
				_web = context.Site.OpenWeb(context.PWAWebId);
			}
			if (_web != null)
			{
				if (oauthToken != null)
				{
					try
					{
						SPServiceContext context2 = SPServiceContext.GetContext(context.Site);
						SPServiceContextScope val = new SPServiceContextScope(context2);
						try
						{
							SPIdentityContextSerializer val2 = new SPIdentityContextSerializer((IIdentityClaimsResolver)(object)new UserProfileIdentityClaimsResolver());
							SPIdentityContext identityContext = val2.GetIdentityContext(oauthToken);
							_credentials = (ICredentials)SPOAuth2BearerCredentials.Create(identityContext);
						}
						finally
						{
							((IDisposable)val)?.Dispose();
						}
					}
					catch (Exception ex)
					{
						context.Error.SendTraceTag(2229908u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Failed to rehydrate a non-interactive OAuth token: {0}", ex);
					}
				}
			}
			else
			{
				context.Error.SendTraceTag(2451678u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "PWA site not found, workflow is not supported");
			}
			_outerScope = workflowBO.CurrentServiceScope;
			workflowBO.CurrentServiceScope = this;
			workflowBO.ServiceCredentials = _credentials;
			workflowBO.ServiceWeb = _web;
			_workflowBO = workflowBO;
		}

		public void Dispose()
		{
			if (_workflowBO == null)
			{
				return;
			}
			if (_workflowBO.CurrentServiceScope == this)
			{
				_workflowBO.ResetWorkflowServicesProviders();
				_workflowBO.CurrentServiceScope = _outerScope;
				if (_outerScope == null)
				{
					_workflowBO.ServiceCredentials = null;
					_workflowBO.ServiceWeb = null;
					PSUtility.SafeDispose<SPWeb>(ref _web);
				}
				else
				{
					_workflowBO.ServiceCredentials = _outerScope._credentials;
					_workflowBO.ServiceWeb = _outerScope._web;
				}
			}
			else
			{
				_workflowBO._context.Error.AddGeneralErrorTag(1716288u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow.ServicesScope", PSErrorID.WorkflowMTWConfigurationError, "Dispose called in the wrong order");
			}
			_workflowBO = null;
		}
	}

	private enum EngineVersion
	{
		Legacy,
		MTW
	}

	private class EptListQueryInfo : TableQueryInfo
	{
		private class EptColumnData
		{
			public string Name { get; private set; }

			public ConversionType ConversionType { get; private set; }

			public string Caption { get; private set; }

			public int Width { get; private set; }

			public Type Type { get; private set; }

			public EptColumnData(string name, Type type, ConversionType conversionType, string caption, int width)
			{
				Name = name;
				ConversionType = conversionType;
				Caption = caption;
				Width = width;
				Type = type;
			}
		}

		private List<EptColumnData> myEptColumnDataList;

		private Workflow myWorkflowBusinessObject;

		private string myQueryInfoName = "EptList";

		private Dictionary<string, ConversionType> myEptListConversionTypes;

		private FieldOrderCollection myDefaultSort;

		private List<FieldDataElement> myFields;

		private List<GridColumn> myGridColumns;

		private Dictionary<ImportantColumn, string> myImportantColumnNames;

		private Dictionary<Guid, string> myPdpTitles;

		public override string Name => myQueryInfoName;

		public override bool HierarchyEnabled => false;

		public override bool GanttEnabled => false;

		public override bool LinksEnabled => false;

		protected override IEnumerable<string> TableNames => new string[1] { "MainTable" };

		public override FieldOrderCollection DefaultSort => myDefaultSort;

		public override string CustomFieldTableName => string.Empty;

		public override IEnumerable<FieldDataElement> Fields => myFields;

		public ICollection<GridColumn> GridColumns => myGridColumns;

		public override IDictionary<ImportantColumn, string> ImportantColumnNames => myImportantColumnNames;

		private void PopulateEptColumnDataList()
		{
			myEptColumnDataList = new List<EptColumnData>();
			myEptColumnDataList.Add(new EptColumnData("UID", typeof(Guid), ConversionType.Guid, string.Empty, 75));
			myEptColumnDataList.Add(new EptColumnData("NAME", typeof(string), ConversionType.String, PSResourceManager.PSI.GetString("ADMIN_ENTERPRISE_PROJECT_TYPES_GRID_NAME_COLUMN_TITLE"), 150));
			myEptColumnDataList.Add(new EptColumnData("WORKFLOW_ASSOCIATION", typeof(string), ConversionType.String, PSResourceManager.PSI.GetString("ADMIN_ENTERPRISE_PROJECT_TYPES_GRID_WORKFLOW_ASSOCIATION_COLUMN_TITLE"), 200));
			myEptColumnDataList.Add(new EptColumnData("MANAGED", typeof(string), ConversionType.String, PSResourceManager.PSI.GetString("ADMIN_ENTERPRISE_PROJECT_TYPES_GRID_MANAGED_PROJECT_COLUMN_TITLE"), 200));
			myEptColumnDataList.Add(new EptColumnData("CREATE_PDP", typeof(string), ConversionType.String, PSResourceManager.PSI.GetString("ADMIN_ENTERPRISE_PROJECT_TYPES_GRID_CREATE_PDP_COLUMN_TITLE"), 150));
			myEptColumnDataList.Add(new EptColumnData("DEPARTMENTS", typeof(string), ConversionType.String, PSResourceManager.PSI.GetString("ADMIN_ENTERPRISE_PROJECT_TYPES_GRID_DEPARTMENTS_COLUMN_TITLE"), 200));
			myEptColumnDataList.Add(new EptColumnData("ORDER", typeof(int), ConversionType.Number, PSResourceManager.PSI.GetString("ADMIN_ENTERPRISE_PROJECT_TYPES_GRID_ORDER_COLUMN_TITLE"), 75));
			myEptColumnDataList.Add(new EptColumnData("DEFAULT", typeof(string), ConversionType.String, PSResourceManager.PSI.GetString("ADMIN_ENTERPRISE_PROJECT_TYPES_GRID_DEFAULT_COLUMN_TITLE"), 75));
		}

		public EptListQueryInfo(IPlatformContext platformContext, Workflow workflowBusinessObject)
			: base(platformContext, DataStoreEnum.PublishedStore)
		{
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Expected O, but got Unknown
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Expected O, but got Unknown
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Expected O, but got Unknown
			myWorkflowBusinessObject = workflowBusinessObject;
			myFields = new List<FieldDataElement>();
			myGridColumns = new List<GridColumn>();
			PopulateEptColumnDataList();
			myEptListConversionTypes = new Dictionary<string, ConversionType>();
			foreach (EptColumnData myEptColumnData in myEptColumnDataList)
			{
				myFields.Add(new FieldDataElement(myQueryInfoName, myEptColumnData.Name, sendLocalized: true, myEptColumnData.ConversionType));
				if (myEptColumnData.Name != "UID")
				{
					List<GridColumn> list = myGridColumns;
					GridColumn val = new GridColumn();
					val.FieldKey = myEptColumnData.Name;
					((BaseGridColumn)val).Name = myEptColumnData.Caption;
					((BaseGridColumn)val).Width = myEptColumnData.Width;
					list.Add(val);
				}
				myEptListConversionTypes.Add(myEptColumnData.Name, myEptColumnData.ConversionType);
			}
			myImportantColumnNames = new Dictionary<ImportantColumn, string>();
			myImportantColumnNames.Add(ImportantColumn.Key, "UID");
			myDefaultSort = new FieldOrderCollection((IEnumerable<string>)new string[2] { "ORDER", "NAME" });
			List<PDPInfo> pdpInfoList = null;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				myWorkflowBusinessObject.LookupUniqueIdsForAllPdps(out pdpInfoList);
			});
			myPdpTitles = new Dictionary<Guid, string>();
			if (pdpInfoList == null)
			{
				return;
			}
			foreach (PDPInfo item in pdpInfoList)
			{
				myPdpTitles.Add(item.Uid, item.Name);
			}
		}

		public override ConversionType GetConversionType(string fieldName)
		{
			return myEptListConversionTypes[fieldName];
		}

		public override TextConverter GetTextConvForRecord(DataRow row)
		{
			return new TextConverter(base.Context);
		}

		public override DataSet Query()
		{
			WorkflowDataSet workflowDataSet = myWorkflowBusinessObject.ReadEnterpriseProjectTypeList();
			DataSet dataSet = new DataSet();
			DataTable dataTable = new DataTable();
			dataTable.TableName = "EptList";
			dataTable.Locale = CultureInfo.InvariantCulture;
			foreach (EptColumnData myEptColumnData in myEptColumnDataList)
			{
				dataTable.Columns.Add(new DataColumn(myEptColumnData.Name, myEptColumnData.Type));
			}
			LookupTable lookupTable = new LookupTable(base.Context);
			LookupTableDataSet lookupTableDataSet = lookupTable.ReadLookupTablesByUids(new Guid[1] { LookupTables.DEPARTMENTS_LT_UID }, autoCheckOut: false, base.Context.LanguageCulture.LCID);
			DataView defaultView = workflowDataSet.EnterpriseProjectTypeDepartments.DefaultView;
			defaultView.Sort = "ENTERPRISE_PROJECT_TYPE_UID";
			Project project = new Project(base.Context);
			char c = project.ReadServerListSeparator();
			string separator = c + " ";
			DataView defaultView2 = workflowDataSet.EnterpriseProjectType.DefaultView;
			defaultView2.Sort = "ENTERPRISE_PROJECT_TYPE_ORDER";
			for (int i = 0; i < defaultView2.Count; i++)
			{
				WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow = defaultView2[i].Row as WorkflowDataSet.EnterpriseProjectTypeRow;
				string text = PSResourceManager.PSI.GetString("ADMIN_ENTERPRISE_PROJECT_TYPES_GRID_WORKFLOW_ASSOCIATION_NO_WORKFLOW_COLUMN_VALUE");
				if (!enterpriseProjectTypeRow.IsWORKFLOW_ASSOCIATION_UIDNull())
				{
					text = enterpriseProjectTypeRow.WORKFLOW_ASSOCIATION_NAME;
				}
				string text2 = string.Empty;
				foreach (WorkflowDataSet.EnterpriseProjectTypePDPsRow enterpriseProjectTypePDP in workflowDataSet.EnterpriseProjectTypePDPs)
				{
					if (enterpriseProjectTypePDP.ENTERPRISE_PROJECT_TYPE_UID == enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_UID && enterpriseProjectTypePDP.IS_CREATE_PDP)
					{
						if (myPdpTitles.ContainsKey(enterpriseProjectTypePDP.PDP_UID))
						{
							text2 = myPdpTitles[enterpriseProjectTypePDP.PDP_UID];
						}
						break;
					}
				}
				if (string.IsNullOrEmpty(text2))
				{
					myWorkflowBusinessObject._context.Error.SendTraceTag(1701342777u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Monitorable, "Missing Create PDP for Enterprise Project Type {0}", enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_UID.ToString(string.Empty, CultureInfo.InvariantCulture));
				}
				string text3 = (enterpriseProjectTypeRow.IS_DEFAULT_PROJECT_TYPE ? PSResourceManager.PSI.GetString("ADMIN_ENTERPRISE_PROJECT_TYPES_GRID_DEFAULT_YES_COLUMN_VALUE") : PSResourceManager.PSI.GetString("ADMIN_ENTERPRISE_PROJECT_TYPES_GRID_DEFAULT_NO_COLUMN_VALUE"));
				string text4 = (enterpriseProjectTypeRow.IS_MANAGED_PROJECT ? PSResourceManager.PSI.GetString("ADMIN_ENTERPRISE_PROJECT_TYPES_GRID_DEFAULT_NO_COLUMN_VALUE") : PSResourceManager.PSI.GetString("ADMIN_ENTERPRISE_PROJECT_TYPES_GRID_DEFAULT_YES_COLUMN_VALUE"));
				string text5 = string.Empty;
				DataRowView[] array = defaultView.FindRows(enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_UID);
				if (array.Length > 0)
				{
					List<string> list = new List<string>(array.Length);
					DataRowView[] array2 = array;
					foreach (DataRowView dataRowView in array2)
					{
						if (dataRowView.Row is WorkflowDataSet.EnterpriseProjectTypeDepartmentsRow enterpriseProjectTypeDepartmentsRow)
						{
							LookupTableDataSet.LookupTableTreesRow lookupTableTreesRow = lookupTableDataSet.LookupTableTrees.FindByLT_STRUCT_UID(enterpriseProjectTypeDepartmentsRow.DEPARTMENT_UID);
							if (lookupTableTreesRow != null)
							{
								list.Add(lookupTableTreesRow.LT_VALUE_FULL);
							}
						}
					}
					text5 = string.Join(separator, list.ToArray());
				}
				dataTable.Rows.Add(enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_UID, enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_NAME, text, text4, text2, text5, i + 1, text3);
			}
			dataSet.Tables.Add(dataTable);
			return dataSet;
		}
	}

	private class GroupOrder : IComparable<GroupOrder>
	{
		private int order;

		private Guid uid;

		public int Order
		{
			get
			{
				return order;
			}
			set
			{
				order = value;
			}
		}

		public Guid Uid => uid;

		public GroupOrder(int ord, Guid g)
		{
			order = ord;
			uid = g;
		}

		public int CompareTo(GroupOrder go)
		{
			return order - go.Order;
		}

		public static void BreakupTheList(List<GroupOrder> GroupOrderList)
		{
			for (int i = 1; i < GroupOrderList.Count; i++)
			{
				if (GroupOrderList[i].Order == GroupOrderList[i - 1].Order)
				{
					int num = i;
					int num2 = GroupOrderList[num].Order;
					do
					{
						GroupOrderList[num].Order++;
					}
					while (num != GroupOrderList.Count - 1 && num2 == GroupOrderList[++num].Order);
				}
			}
		}
	}

	private const string PROJECTWORKFLOW_CONTEXTPROPERTY_NAMESPACE = "Microsoft.ProjectServer.ActivationProperties.";

	private const string PROJECTWORKFLOW_CONTEXTPROPERTY_PROJECTID = "Microsoft.ProjectServer.ActivationProperties.ProjectId";

	private const string PROJECTWORKFLOW_CONTEXTPROPERTY_CURRENT_STAGEID = "Microsoft.ProjectServer.ActivationProperties.CurrentStageId";

	private const string PROJECTWORKFLOW_CONTEXTPROPERTY_REQUESTED_STAGEID = "Microsoft.ProjectServer.ActivationProperties.RequestedStageId";

	internal const string EnterProjectStageTag = "EnterProjectStage";

	internal const string FlowStepTag = "FlowStep";

	internal const string FlowStepNextTag = "FlowStep.Next";

	internal const string FlowDecisionTag = "FlowDecision";

	internal const string FlowDecisionTrueTag = "FlowDecision.True";

	internal const string FlowDecisionFalseTag = "FlowDecision.False";

	internal const string StageIdAttrTag = "StageId";

	internal const string LiteralTag = "Literal";

	internal const string NameTag = "Name";

	internal const string ReferenceTag = "Reference";

	private const string PDPEditDescription = "PWA PDP Edit";

	public static readonly Guid _projectworkflow_EventSourceId = new Guid("5122D555-E672-4E5D-A7C4-8084E694A257");

	private WorkflowServicesManager _spwfsvcManager;

	private Lazy<WorkflowMessagingService> _spwfsvcMessagingProvider;

	private Lazy<WorkflowSubscriptionService> _spwfsvcSubscriptionProvider;

	private Lazy<WorkflowInstanceService> _spwfsvcInstanceProvider;

	private Lazy<WorkflowDeploymentService> _spwfsvcDeploymentProvider;

	private bool _bIsWorkflowServicesMTWConfigChecked;

	private Security _securityWorkerObject;

	private IDictionary<Type, ConversionType> _convTypeMapChangeSkipWorkflow;

	private readonly Guid WorkflowRetryKillSwitch = new Guid("70a49eb6-c329-43a2-9c6e-d5b49d295e47");

	private readonly string WorkflowRetryKillSwitchDate = "5/10/2017";

	private readonly string WorkflowRetryKillSwitchDescription = "Retry posting to Azure Workflow service";

	private int tryStartInterval = 40;

	private int tryCountCreateWorkflow = 8;

	private int tryIntervalPowerBase = 5;

	private int tryIntervalCap = 120000;

	internal SPWeb ServiceWeb { get; set; }

	internal ICredentials ServiceCredentials { get; set; }

	internal ServiceScope CurrentServiceScope { get; set; }

	internal bool EnableCSOMWorkflowImprovements
	{
		get
		{
			if (ShouldUseAdditionalWorkflowFields(_context))
			{
				return !KillSwitch.CSOMWorkflowImprovementsKillSwitch_IsActivated;
			}
			return false;
		}
	}

	public static int WorkflowEngineVersionMTW => 1;

	private IDictionary<Type, ConversionType> ConvTypeMapChangeSkipWorkflow
	{
		get
		{
			if (_convTypeMapChangeSkipWorkflow == null)
			{
				_convTypeMapChangeSkipWorkflow = new Dictionary<Type, ConversionType>();
				_convTypeMapChangeSkipWorkflow[typeof(string)] = ConversionType.String;
				_convTypeMapChangeSkipWorkflow[typeof(Guid)] = ConversionType.String;
			}
			return _convTypeMapChangeSkipWorkflow;
		}
	}

	internal static byte[] SaveServiceCredentials()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		try
		{
			SPIdentityContextSerializer val = new SPIdentityContextSerializer((IIdentityClaimsResolver)(object)new UserProfileIdentityClaimsResolver());
			return val.GetBytes(SPIdentityContext.Current);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1716289u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Failed to get a non-interactive OAuth token: {0}", ex);
		}
		return null;
	}

	public static bool ShouldUseAdditionalWorkflowFields(IPlatformContext context)
	{
		if (AddAdditionalWorkflowFieldsDatabaseUpgrade.IsInstalled(context.Dal))
		{
			return !KillSwitch.AdditionalWorkflowFieldsKillSwitch_IsActivated;
		}
		return false;
	}

	private Lazy<TResult> GetWorkflowServiceProvider<TResult>(Func<WorkflowServicesManager, TResult> factory) where TResult : class
	{
		return new Lazy<TResult>(delegate
		{
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			if (!_bIsWorkflowServicesMTWConfigChecked)
			{
				throw new InvalidOperationException("The workflow service providers have been reset.");
			}
			if (CurrentServiceScope == null)
			{
				throw new InvalidOperationException("You must wrap calls to MTW services in a Workflow.ServicesScope to manage the SPWeb lifetime.");
			}
			TResult val = null;
			if (_spwfsvcManager != null && _spwfsvcManager.IsConnected)
			{
				try
				{
					val = factory(_spwfsvcManager);
					if (val == null)
					{
						string text = $"{typeof(TResult).Name} is null";
						_context.Error.AddGeneralErrorTag(2475013u, ULSCat.msoulscat_PS_PWAWorkflow, "EnsureWorkflowServicesProviders", PSErrorID.WorkflowMTWConfigurationError, text);
						throw new NotConnectedException(text);
					}
				}
				catch (Exception exception)
				{
					_context.Error.SendExceptionTag(2446224u, ULSCat.msoulscat_PS_PWAWorkflow, exception);
				}
			}
			else
			{
				_context.Error.SendTraceTag(1075226u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "EnsureWorkflowServicesProviders: WorkflowServicesManager is not configured.");
			}
			return val;
		});
	}

	internal void EnsureWorkflowServicesProviders()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		if (_bIsWorkflowServicesMTWConfigChecked)
		{
			return;
		}
		if (CurrentServiceScope == null)
		{
			throw new InvalidOperationException("You must wrap calls to MTW services in a Workflow.ServicesScope to manage the SPWeb lifetime.");
		}
		if (ServiceWeb != null)
		{
			try
			{
				_context.Error.SendTraceTag(1716290u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "EnsureWorkflowServicesProviders: ServiceCredentials {0} null", (ServiceCredentials == null) ? "=" : "!=");
				_spwfsvcManager = new WorkflowServicesManager(ServiceWeb, ServiceCredentials);
			}
			catch (Exception ex)
			{
				_context.Error.SendTraceTag(2446219u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Exception thrown while creating the WorkflowServicesManager: {0}", ex);
			}
		}
		_spwfsvcMessagingProvider = GetWorkflowServiceProvider((WorkflowServicesManager manager) => manager.GetWorkflowMessagingService());
		_spwfsvcSubscriptionProvider = GetWorkflowServiceProvider((WorkflowServicesManager manager) => manager.GetWorkflowSubscriptionService());
		_spwfsvcInstanceProvider = GetWorkflowServiceProvider((WorkflowServicesManager manager) => manager.GetWorkflowInstanceService());
		_spwfsvcDeploymentProvider = GetWorkflowServiceProvider((WorkflowServicesManager manager) => manager.GetWorkflowDeploymentService());
		_bIsWorkflowServicesMTWConfigChecked = true;
	}

	internal void ResetWorkflowServicesProviders()
	{
		_bIsWorkflowServicesMTWConfigChecked = false;
		_spwfsvcManager = null;
		_spwfsvcMessagingProvider = null;
		_spwfsvcSubscriptionProvider = null;
		_spwfsvcInstanceProvider = null;
		_spwfsvcDeploymentProvider = null;
	}

	public bool TryGetWorkflowServicesMessagingProvider(out WorkflowMessagingService spwfMessagingProvider)
	{
		EnsureWorkflowServicesProviders();
		spwfMessagingProvider = _spwfsvcMessagingProvider.Value;
		return spwfMessagingProvider != null;
	}

	public bool TryGetWorkflowServicesSubscriptionProvider(out WorkflowSubscriptionService spwfSubscriptionProvider)
	{
		EnsureWorkflowServicesProviders();
		spwfSubscriptionProvider = _spwfsvcSubscriptionProvider.Value;
		return spwfSubscriptionProvider != null;
	}

	public bool TryGetWorkflowServicesInstanceProvider(out WorkflowInstanceService spwfInstanceProvider)
	{
		EnsureWorkflowServicesProviders();
		spwfInstanceProvider = _spwfsvcInstanceProvider.Value;
		return spwfInstanceProvider != null;
	}

	public bool TryGetWorkflowServicesDeploymentProvider(out WorkflowDeploymentService spwfDeploymentProvider)
	{
		EnsureWorkflowServicesProviders();
		spwfDeploymentProvider = _spwfsvcDeploymentProvider.Value;
		return spwfDeploymentProvider != null;
	}

	public static string GetProjectWorkflowEventSource(Guid webid, Guid projectid)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
		{
			webid.ToString("D", CultureInfo.InvariantCulture).ToUpper(),
			projectid.ToString("D", CultureInfo.InvariantCulture).ToUpper()
		});
	}

	public WorkflowInstance GetWorkflow4Instance(Guid instanceUid, out WorkflowInstanceService spwfInstanceProvider)
	{
		if (TryGetWorkflowServicesInstanceProvider(out spwfInstanceProvider))
		{
			return spwfInstanceProvider.GetInstance(instanceUid);
		}
		return null;
	}

	public WorkflowInstance GetWorkflow4InstanceWithErrorInfo(Guid instanceUid, out WorkflowInstanceService spwfInstanceProvider)
	{
		if (TryGetWorkflowServicesInstanceProvider(out spwfInstanceProvider))
		{
			return spwfInstanceProvider.GetInstanceWithErrorInfo(instanceUid);
		}
		return null;
	}

	public bool IsWorkflow4Instance(Guid instanceUid)
	{
		WorkflowDataSet workflowDataSet = _context.Dal.Operational.Workflow.ReadWorkflowInstance(instanceUid);
		if (workflowDataSet.WorkflowInstance.Count != 1)
		{
			_context.Error.SendTraceTag(1865801u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Found {0} WorkflowInstance rows when we expected exactly 1: instanceUid = {1}", workflowDataSet.WorkflowInstance.Count, instanceUid);
			return false;
		}
		return IsWorkflow4Instance(workflowDataSet.WorkflowInstance[0]);
	}

	public static bool IsWorkflow4Instance(WorkflowDataSet.WorkflowInstanceRow row)
	{
		if (!row.IsWORKFLOW_INSTANCE_UIDNull())
		{
			return row.GetValue<int>("WORKFLOW_ENGINE_VERSION") == 1;
		}
		return false;
	}

	public Workflow(IPlatformContext context)
		: base(context)
	{
	}

	public Security GetSecurityWorkerObject()
	{
		if (_securityWorkerObject == null)
		{
			_securityWorkerObject = new Security(_context);
		}
		return _securityWorkerObject;
	}

	public WorkflowDataSet ReadWorkflowPhaseList()
	{
		_context.Error.SendTraceTag(1768322923u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering ReadWorkflowPhaseList");
		WorkflowDataSet workflowDataSet = new WorkflowDataSet();
		workflowDataSet = _context.Dal.Operational.Workflow.ReadWorkflowPhases();
		_context.Error.SendTraceTag(1768322924u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving ReadWorkflowPhaseList");
		return workflowDataSet;
	}

	public WorkflowDataSet ReadWorkflowPhase(Guid workflowPhaseUid)
	{
		_context.Error.SendTraceTag(1768322925u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering ReadWorkflowPhase");
		WorkflowDataSet workflowDataSet = new WorkflowDataSet();
		workflowDataSet = _context.Dal.Operational.Workflow.ReadWorkflowPhase(workflowPhaseUid);
		_context.Error.SendTraceTag(1768322926u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving ReadWorkflowPhase");
		return workflowDataSet;
	}

	public void CreateWorkflowPhase(WorkflowDataSet workflowDS)
	{
		_context.Error.SendTraceTag(1768322927u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering CreateWorkflowPhase");
		if (!ValidateWorkflowPhaseDataSet(workflowDS, bForAdd: true))
		{
			return;
		}
		WorkflowDal workflow = _context.Dal.Operational.Workflow;
		try
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)252, (ProjectEntity)30);
			workflow.UpdateWorkflowPhasesViaADONET(workflowDS);
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(1768322928u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.WorkflowPhasesCannotCreatePhase);
		}
		finally
		{
			_context.Error.SendTraceTag(1768322929u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving CreateWorkflowPhase");
		}
	}

	public WorkflowDataSet UpdateWorkflowPhase(WorkflowDataSet workflowDS)
	{
		_context.Error.SendTraceTag(1768322930u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering UpdateWorkflowPhase");
		if (!ValidateWorkflowPhaseDataSet(workflowDS, bForAdd: false))
		{
			return workflowDS;
		}
		if (workflowDS.WorkflowPhase.Count == 0)
		{
			return workflowDS;
		}
		WorkflowDal workflow = _context.Dal.Operational.Workflow;
		try
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)252, (ProjectEntity)30);
			workflow.UpdateWorkflowPhasesViaADONET(workflowDS);
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(1768322931u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.WorkflowPhasesCannotUpdatePhase, null);
		}
		workflowDS.AcceptChanges();
		_context.Error.SendTraceTag(1768322932u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving UpdateWorkflowPhase");
		return workflowDS;
	}

	public void DeleteWorkflowPhases(Guid[] workflowPhaseUids)
	{
		_context.Error.SendTraceTag(1768322933u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering DeleteWorkflowPhase");
		if (!ValidateWorkflowPhasesForDelete(workflowPhaseUids))
		{
			return;
		}
		try
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)252, (ProjectEntity)30);
			_context.Dal.Operational.Workflow.DeleteWorkflowPhases(PSDBUtility.GuidArrayToCommaDelimitedString(workflowPhaseUids));
		}
		catch (SqlException)
		{
			_context.Error.AddGeneralErrorTag(1768322934u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.WorkflowPhasesCannotDeletePhase, null);
		}
		finally
		{
			_context.Error.SendTraceTag(1768322935u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving DeleteWorkflowPhase");
		}
	}

	private bool ValidateWorkflowPhaseDataSet(WorkflowDataSet workflowDS, bool bForAdd)
	{
		if (workflowDS == null)
		{
			_context.Error.SendTraceTag(1594778u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "WorkflowDataSet was null.");
			return false;
		}
		if (!(workflowDS.WorkflowPhase.GetChanges() is WorkflowDataSet.WorkflowPhaseDataTable { Count: not 0 } workflowPhaseDataTable))
		{
			_context.Error.SendTraceTag(1594779u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "WorkflowDataSet did not have any changes in the WorkflowPhase table.");
			return false;
		}
		try
		{
			workflowDS.EnforceConstraints = true;
		}
		catch (ConstraintException)
		{
			_context.Error.AddGeneralErrorTag(859387254u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowDataSet", PSErrorID.GeneralDatasetConstraints);
			return false;
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (WorkflowDataSet.WorkflowPhaseRow item in workflowDS.WorkflowPhase)
		{
			string text = item.PHASE_NAME.Trim();
			if (hashSet.Contains(text, StringComparer.Create(_context.LocaleCulture, ignoreCase: false)))
			{
				_context.Error.AddRowErrorTag(1701656182u, ULSCat.msoulscat_PS_PWAWorkflow, item, "PHASE_NAME", PSErrorID.GeneralDuplicatedNames);
			}
			else
			{
				hashSet.Add(text);
			}
		}
		WorkflowDataSet workflowDataSet = ReadWorkflowPhaseList();
		foreach (WorkflowDataSet.WorkflowPhaseRow item2 in workflowPhaseDataTable)
		{
			bool flag = false;
			if (item2.RowState switch
			{
				DataRowState.Modified => bForAdd, 
				DataRowState.Added => !bForAdd, 
				_ => true, 
			})
			{
				_context.Error.AddGeneralErrorTag(859387255u, ULSCat.msoulscat_PS_PWAWorkflow, string.Format(CultureInfo.InvariantCulture, "WorkflowPhases: PHASE_UID = {0}, RowState = {1}", new object[2] { item2.PHASE_UID, item2.RowState }), bForAdd ? PSErrorID.GeneralOnlyInsertsAllowed : PSErrorID.GeneralOnlyUpdatesAllowed);
				continue;
			}
			if (bForAdd != (workflowDataSet.WorkflowPhase.FindByPHASE_UID(item2.PHASE_UID) == null))
			{
				_context.Error.AddRowErrorTag(859387493u, ULSCat.msoulscat_PS_PWAWorkflow, item2, "PHASE_UID", PSErrorID.WorkflowInvalidWorkflowPhaseUid);
				continue;
			}
			if (!_context.Dal.Operational.Workflow.CheckDuplicatePhaseName(item2.PHASE_UID, item2.PHASE_NAME))
			{
				_context.Error.AddRowErrorTag(1768322936u, ULSCat.msoulscat_PS_PWAWorkflow, item2, "PHASE_NAME", PSErrorID.GeneralDuplicatedNames);
			}
			if (item2.PHASE_NAME.Trim().Length == 0)
			{
				_context.Error.AddRowErrorTag(859387495u, ULSCat.msoulscat_PS_PWAWorkflow, item2, "PHASE_NAME", PSErrorID.GeneralNameCannotBeBlank);
			}
			if (item2.PHASE_NAME.Length > 255)
			{
				_context.Error.AddRowErrorTag(859387496u, ULSCat.msoulscat_PS_PWAWorkflow, item2, "PHASE_NAME", PSErrorID.GeneralNameTooLong);
			}
			if (!item2.IsPHASE_DESCRIPTIONNull() && item2.PHASE_DESCRIPTION.Length > 1000)
			{
				_context.Error.AddRowErrorTag(859387498u, ULSCat.msoulscat_PS_PWAWorkflow, item2, "PHASE_DESCRIPTION", PSErrorID.GeneralDescTooLong);
			}
		}
		return !_context.Error.HasErrors;
	}

	private bool ValidateWorkflowPhasesForDelete(Guid[] phaseUids)
	{
		using (WorkflowDataSet workflowDataSet = ReadWorkflowPhaseList())
		{
			if (workflowDataSet == null || workflowDataSet.WorkflowPhase == null || workflowDataSet.WorkflowPhase.Count == 0)
			{
				_context.Error.AddGeneralErrorTag(859387499u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowPhase", PSErrorID.GeneralItemDoesNotExist);
				return false;
			}
			foreach (Guid guid in phaseUids)
			{
				if (workflowDataSet.WorkflowPhase.FindByPHASE_UID(guid) == null)
				{
					_context.Error.AddGeneralErrorTag(859387500u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.GeneralItemDoesNotExist);
				}
				else if (!_context.Dal.Operational.Workflow.CheckPhaseHasStages(guid))
				{
					WorkflowDataSet workflowDataSet2 = _context.Dal.Operational.Workflow.ReadWorkflowPhase(guid);
					if (workflowDataSet2.WorkflowPhase.Count > 0)
					{
						_context.Error.AddRowErrorTag(859387501u, ULSCat.msoulscat_PS_PWAWorkflow, workflowDataSet2.WorkflowPhase[0], PSErrorID.WorkflowPhaseHasStages, workflowDataSet2.WorkflowPhase[0].PHASE_NAME);
					}
					else
					{
						_context.Error.AddGeneralErrorTag(859387502u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.WorkflowPhasesCannotDeletePhase);
					}
				}
			}
		}
		return !_context.Error.HasErrors;
	}

	public WorkflowDataSet ReadWorkflowStageList()
	{
		_context.Error.SendTraceTag(1768322937u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering ReadWorkflowStageList");
		WorkflowDataSet workflowDataSet = new WorkflowDataSet();
		workflowDataSet = _context.Dal.Operational.Workflow.ReadWorkflowStages();
		_context.Error.SendTraceTag(1768322938u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving ReadWorkflowStageList");
		return workflowDataSet;
	}

	public WorkflowDataSet ReadWorkflowStage(Guid workflowStageUid)
	{
		_context.Error.SendTraceTag(1768323169u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering ReadWorkflowStage");
		WorkflowDataSet workflowDataSet = new WorkflowDataSet();
		try
		{
			return _context.Dal.Operational.Workflow.ReadWorkflowStage(workflowStageUid);
		}
		finally
		{
			_context.Error.SendTraceTag(1768323170u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving ReadWorkflowStage");
		}
	}

	public void CreateWorkflowStage(WorkflowDataSet workflowDS)
	{
		_context.Error.SendTraceTag(1768323171u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering CreateWorkflowStage");
		if (ValidateWorkflowStageDataSet(workflowDS, bForAdd: true))
		{
			WorkflowDal workflow = _context.Dal.Operational.Workflow;
			try
			{
				AuditLogger.LogAudit(_context, (SharePointAuditOperation)252, (ProjectEntity)31);
				workflow.UpdateWorkflowStagesViaADONET(workflowDS);
			}
			catch (Exception)
			{
				_context.Error.AddGeneralErrorTag(1768323172u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.WorkflowStagesCannotCreateStage);
			}
			_context.Error.SendTraceTag(1768323173u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving CreateWorkflowStage");
		}
	}

	public WorkflowDataSet UpdateWorkflowStage(WorkflowDataSet workflowDS)
	{
		_context.Error.SendTraceTag(1768323174u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering UpdateWorkflowStage");
		if (!ValidateWorkflowStageDataSet(workflowDS, bForAdd: false))
		{
			return workflowDS;
		}
		if (workflowDS.WorkflowStage.Count == 0)
		{
			return workflowDS;
		}
		WorkflowDal workflow = _context.Dal.Operational.Workflow;
		try
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)252, (ProjectEntity)31);
			workflow.UpdateWorkflowStagesViaADONET(workflowDS);
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(1768323175u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.WorkflowStagesCannotUpdateStage, null);
		}
		workflowDS.AcceptChanges();
		_context.Error.SendTraceTag(1768323176u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving UpdateWorkflowStage");
		return workflowDS;
	}

	public void DeleteWorkflowStages(Guid[] workflowStageUids)
	{
		_context.Error.SendTraceTag(1768323177u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering DeleteWorkflowStage");
		if (ValidateWorkflowStagesForDelete(workflowStageUids))
		{
			try
			{
				AuditLogger.LogAudit(_context, (SharePointAuditOperation)252, (ProjectEntity)31);
				_context.Dal.BeginTransaction();
				string stagesList = PSDBUtility.GuidArrayToCommaDelimitedString(workflowStageUids);
				_context.Dal.Operational.Workflow.DeleteWorkflowStages(stagesList);
				_context.Dal.CommitTransaction();
			}
			catch (SqlException)
			{
				_context.Dal.RollbackTransaction();
				_context.Error.AddGeneralErrorTag(1768323178u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.WorkflowStagesCannotDeleteStage, null);
			}
			_context.Error.SendTraceTag(1768323179u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving DeleteWorkflowStage");
		}
	}

	private bool ValidateWorkflowStageDataSet(WorkflowDataSet workflowDS, bool bForAdd)
	{
		if (workflowDS == null)
		{
			return false;
		}
		if (workflowDS.WorkflowStage.Count == 0)
		{
			return false;
		}
		try
		{
			workflowDS.EnforceConstraints = true;
		}
		catch (ConstraintException)
		{
			_context.Error.AddGeneralErrorTag(859387506u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowDataSet", PSErrorID.GeneralDatasetConstraints);
			return false;
		}
		ValidateWorkflowStageDataSetPhases(workflowDS);
		ValidateWorkflowStageDataSetPDPs(workflowDS);
		ValidateWorkflowStageDataSetControlledCustomFields(workflowDS);
		using (WorkflowDataSet workflowDataSet = ReadWorkflowStageList())
		{
			foreach (WorkflowDataSet.WorkflowStageRow item in workflowDS.WorkflowStage)
			{
				if (item.RowState != DataRowState.Unchanged)
				{
					if (item.RowState == DataRowState.Deleted)
					{
						_context.Error.AddGeneralErrorTag(859387507u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowStages", PSErrorID.GeneralOnlyUpdatesAllowed, null);
					}
					else if (bForAdd && item.RowState == DataRowState.Modified)
					{
						_context.Error.AddGeneralErrorTag(859387508u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowStages", PSErrorID.GeneralOnlyInsertsAllowed, null);
					}
					else if (!bForAdd && workflowDataSet.WorkflowStage.FindBySTAGE_UID(item.STAGE_UID) == null)
					{
						_context.Error.AddRowErrorTag(859387509u, ULSCat.msoulscat_PS_PWAWorkflow, item, "STAGE_UID", PSErrorID.WorkflowInvalidWorkflowStageUid);
					}
					else if (!_context.Dal.Operational.Workflow.CheckDuplicateStageName(item.STAGE_UID, item.STAGE_NAME))
					{
						_context.Error.AddRowErrorTag(1768323180u, ULSCat.msoulscat_PS_PWAWorkflow, item, "STAGE_NAME", PSErrorID.GeneralDuplicatedNames);
					}
				}
			}
		}
		return !_context.Error.HasErrors;
	}

	private bool ValidateWorkflowStagesForDelete(Guid[] stageUids)
	{
		using (WorkflowDataSet workflowDataSet = ReadWorkflowStageList())
		{
			if (workflowDataSet == null || workflowDataSet.WorkflowStage == null || workflowDataSet.WorkflowStage.Count == 0)
			{
				_context.Error.AddGeneralErrorTag(859387510u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowStage", PSErrorID.GeneralItemDoesNotExist);
				return false;
			}
			foreach (Guid guid in stageUids)
			{
				if (workflowDataSet.WorkflowStage.FindBySTAGE_UID(guid) == null)
				{
					_context.Error.AddGeneralErrorTag(859387511u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.GeneralItemDoesNotExist);
				}
				else if (!_context.Dal.Operational.Workflow.CheckProjectsInStage(guid))
				{
					WorkflowDataSet workflowDataSet2 = _context.Dal.Operational.Workflow.ReadWorkflowStage(guid);
					if (workflowDataSet2.WorkflowStage.Count > 0)
					{
						_context.Error.AddRowErrorTag(2020304245u, ULSCat.msoulscat_PS_PWAWorkflow, workflowDataSet2.WorkflowStage[0], PSErrorID.WorkflowStagesProjectsInStage, workflowDataSet2.WorkflowStage[0].STAGE_NAME);
					}
					else
					{
						_context.Error.AddGeneralErrorTag(2020304246u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.WorkflowStagesCannotDeleteStage, null);
					}
				}
			}
		}
		return !_context.Error.HasErrors;
	}

	private bool ValidateWorkflowStagesForUpdateStatus(WorkflowDataSet workflowDS)
	{
		WorkflowDataSet workflowDataSet = new WorkflowDataSet();
		workflowDataSet = _context.Dal.Operational.Workflow.ReadWorkflowStages();
		foreach (WorkflowDataSet.WorkflowStatusRow item in workflowDS.WorkflowStatus)
		{
			if (workflowDataSet.WorkflowStage.FindBySTAGE_UID(item.STAGE_UID) == null)
			{
				_context.Error.AddRowErrorTag(845901928u, ULSCat.msoulscat_PS_PWAWorkflow, item, PSErrorID.GeneralItemDoesNotExist, null);
			}
		}
		List<Guid> list = (from row in workflowDS.WorkflowStatus.OfType<WorkflowDataSet.WorkflowStatusRow>()
			where Microsoft.Office.Project.Server.Library.Workflow.IsInStage((Microsoft.Office.Project.Server.Library.Workflow.StageStatus)row.STAGE_STATUS)
			select row.STAGE_UID).ToList();
		if (list.Count > 1)
		{
			_context.Error.AddGeneralErrorTag(1714763621u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowStatus", PSErrorID.WorkflowMultipleStagesInProgress);
		}
		return !_context.Error.HasErrors;
	}

	private bool LookupUniqueIdsForAllPdps(out List<PDPInfo> PDPGuids)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		PDPGuids = new List<PDPInfo>();
		SPSite val = new SPSite(_context.Site.ID, _context.UrlZone);
		try
		{
			SPList pDPListObject = PDPUtility.GetPDPListObject(val);
			if (pDPListObject == null)
			{
				_context.Error.AddGeneralErrorTag(859387512u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.WorkflowCannotAccessPDPLibrary, null);
				_context.Error.SendTraceTag(859387513u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Monitorable, "Cannot access Project Detail Pages Library");
				return false;
			}
			foreach (SPListItem item in (SPBaseCollection)pDPListObject.Items)
			{
				SPListItem val2 = item;
				PDPGuids.Add(new PDPInfo
				{
					Uid = val2.UniqueId,
					ID = ((SPItem)val2).ID,
					Name = PDPSharePointItem.GetDisplayName(val2),
					PageType = PDPUtility.GetPDPPageType(val2)
				});
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		PDPGuids.Sort();
		return true;
	}

	private void ValidateWorkflowStageDataSetPDPs(WorkflowDataSet workflowDS)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		List<PDPInfo> PDPGuids = new List<PDPInfo>();
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			LookupUniqueIdsForAllPdps(out PDPGuids);
		});
		foreach (WorkflowDataSet.WorkflowStageRow stageRow in workflowDS.WorkflowStage)
		{
			IEnumerable<WorkflowDataSet.WorkflowStagePDPsRow> source = workflowDS.WorkflowStagePDPs.OfType<WorkflowDataSet.WorkflowStagePDPsRow>();
			Func<WorkflowDataSet.WorkflowStagePDPsRow, bool> predicate = (WorkflowDataSet.WorkflowStagePDPsRow pdprow) => pdprow.RowState != DataRowState.Deleted && pdprow.RowState != DataRowState.Detached && pdprow.STAGE_UID == stageRow.STAGE_UID;
			if (source.Where(predicate).Count() == 0)
			{
				_context.Error.AddRowErrorTag(963868263u, ULSCat.msoulscat_PS_PWAWorkflow, stageRow, "STAGE_UID", PSErrorID.WorkflowStageAtLeastOnePDPIsRequired);
			}
		}
		foreach (WorkflowDataSet.WorkflowStageRow item in workflowDS.WorkflowStage)
		{
			if (IsStatusPdpNull(item))
			{
				_context.Error.AddRowErrorTag(1634285433u, ULSCat.msoulscat_PS_PWAWorkflow, item, "STATUS_PDP_UID", PSErrorID.WorkflowStatusPDPMustBeSupplied);
				continue;
			}
			int num = PDPGuids.BinarySearch(new PDPInfo
			{
				Uid = item.STATUS_PDP_UID
			});
			if (num < 0)
			{
				_context.Error.AddRowErrorTag(963868264u, ULSCat.msoulscat_PS_PWAWorkflow, item, "STATUS_PDP_UID", PSErrorID.WorkflowInvalidPDPUid);
			}
			else if (PDPGuids[num].PageType != 3)
			{
				_context.Error.AddRowErrorTag(963868265u, ULSCat.msoulscat_PS_PWAWorkflow, item, "STATUS_PDP_UID", PSErrorID.WorkflowInvalidWorkflowStatusPDPUid);
			}
		}
		foreach (WorkflowDataSet.WorkflowStagePDPsRow workflowStagePDP in workflowDS.WorkflowStagePDPs)
		{
			if (workflowStagePDP.RowState != DataRowState.Deleted)
			{
				int num2 = PDPGuids.BinarySearch(new PDPInfo
				{
					Uid = workflowStagePDP.PDP_UID
				});
				if (num2 < 0)
				{
					_context.Error.AddRowErrorTag(859387514u, ULSCat.msoulscat_PS_PWAWorkflow, workflowStagePDP, "PDP_UID", PSErrorID.WorkflowInvalidPDPUid);
					continue;
				}
				if (PDPGuids[num2].PageType == 3)
				{
					_context.Error.AddRowErrorTag(963868266u, ULSCat.msoulscat_PS_PWAWorkflow, workflowStagePDP, "PDP_UID", PSErrorID.WorkflowWorkflowStatusPDPNotAllowed);
					continue;
				}
				workflowStagePDP.PDP_ID = PDPGuids[num2].ID;
				workflowStagePDP.PDP_NAME = PDPGuids[num2].Name;
			}
		}
	}

	private static bool IsStatusPdpNull(WorkflowDataSet.WorkflowStageRow stageRow)
	{
		return DBNull.Value == stageRow["STATUS_PDP_UID"];
	}

	private void ValidateWorkflowStageDataSetControlledCustomFields(WorkflowDataSet workflowDS)
	{
		CustomFields customFields = new CustomFields(_context);
		CustomFieldDataSet customFieldDataSet = customFields.ReadCustomFieldsByEntity2(new Guid(EntityCollection.Entities.ProjectEntity.UniqueId));
		foreach (WorkflowDataSet.WorkflowStageCustomFieldsRow workflowStageCustomField in workflowDS.WorkflowStageCustomFields)
		{
			if (workflowStageCustomField.RowState != DataRowState.Unchanged && workflowStageCustomField.RowState != DataRowState.Deleted)
			{
				CustomFieldDataSet.CustomFieldsRow customFieldsRow = customFieldDataSet.CustomFields.FindByMD_PROP_UID(workflowStageCustomField.MD_PROP_UID);
				if (customFieldsRow == null)
				{
					_context.Error.AddRowErrorTag(859387745u, ULSCat.msoulscat_PS_PWAWorkflow, workflowStageCustomField, "MD_PROP_UID", PSErrorID.WorkflowInvalidCustomFieldUid);
				}
				else if (customFieldsRow.IsMD_PROP_IS_WORKFLOW_CONTROLLEDNull() || !customFieldsRow.MD_PROP_IS_WORKFLOW_CONTROLLED)
				{
					_context.Error.AddRowErrorTag(859387746u, ULSCat.msoulscat_PS_PWAWorkflow, workflowStageCustomField, "MD_PROP_UID", PSErrorID.WorkflowCustomFieldNotWorkflowControlled);
				}
				else if (workflowStageCustomField.REQUIRED && customFieldsRow.MD_PROP_TYPE_ENUM == 17)
				{
					_context.Error.AddRowErrorTag(930112056u, ULSCat.msoulscat_PS_PWAWorkflow, workflowStageCustomField, "MD_PROP_UID", PSErrorID.WorkflowFlagCustomFieldsCannotBeRequired);
				}
				else if (workflowStageCustomField.READ_ONLY && workflowStageCustomField.REQUIRED)
				{
					_context.Error.AddRowErrorTag(859387747u, ULSCat.msoulscat_PS_PWAWorkflow, workflowStageCustomField, "MD_PROP_UID", PSErrorID.WorkflowCustomFieldCannotBeRequiredAndReadOnly);
				}
			}
		}
	}

	private void ValidateWorkflowStageDataSetPhases(WorkflowDataSet workflowDS)
	{
		foreach (WorkflowDataSet.WorkflowPhaseRow item in workflowDS.WorkflowPhase)
		{
			if (item.RowState != DataRowState.Unchanged)
			{
				_context.Error.AddRowErrorTag(859387748u, ULSCat.msoulscat_PS_PWAWorkflow, item, "PHASE_UID", PSErrorID.WorkflowInsertWorkflowPhaseNotAllowed);
			}
		}
		bool anyduplicates = false;
		(from row in workflowDS.WorkflowStage.OfType<WorkflowDataSet.WorkflowStageRow>()
			group row by row.PHASE_UID).Apply(delegate(IGrouping<Guid, WorkflowDataSet.WorkflowStageRow> grp)
		{
			anyduplicates = !anyduplicates && grp.Count() != grp.Select((WorkflowDataSet.WorkflowStageRow row) => row.STAGE_NAME).ToSet(StringComparer.Create(_context.LocaleCulture, ignoreCase: true)).Count;
		});
		if (anyduplicates)
		{
			_context.Error.AddGeneralErrorTag(1701656183u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.GeneralDuplicatedNames);
		}
		WorkflowDataSet workflowDataSet = ReadWorkflowPhaseList();
		foreach (WorkflowDataSet.WorkflowStageRow item2 in workflowDS.WorkflowStage)
		{
			if (workflowDataSet.WorkflowPhase.FindByPHASE_UID(item2.PHASE_UID) == null)
			{
				_context.Error.AddRowErrorTag(859387749u, ULSCat.msoulscat_PS_PWAWorkflow, item2, "PHASE_UID", PSErrorID.WorkflowInvalidWorkflowPhaseUid);
			}
		}
	}

	internal static bool IsProjectTypeValid(int projectType)
	{
		if (projectType == 0 || projectType == 5 || projectType == 6 || projectType == 4)
		{
			return true;
		}
		return false;
	}

	private static void UpdateAllowUnsafeUpdates(SPSite site, SPWeb pwaWeb, bool set)
	{
		site.AllowUnsafeUpdates = set;
		if (pwaWeb != null)
		{
			pwaWeb.AllowUnsafeUpdates = set;
			pwaWeb.Update();
		}
	}

	public void RunProjectWorkflow(Guid projectUid)
	{
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Expected O, but got Unknown
		CodeToRunElevated val = null;
		_context.Error.SendTraceTag(1953132900u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering RunProjectWorkflow");
		WorkflowDataSet workflowInstanceForProject = _context.Dal.Operational.Workflow.GetWorkflowInstanceForProject(projectUid);
		if (workflowInstanceForProject.WorkflowInstance.Rows.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(1953132901u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.GeneralItemDoesNotExist);
		}
		else if (workflowInstanceForProject.WorkflowInstance[0].IsWORKFLOW_INSTANCE_UIDNull())
		{
			_context.Error.SendTraceTag(880294247u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Project {0} does not have a workflow", projectUid);
		}
		else
		{
			if (!CheckProjectPermissions(projectUid, new Guid[1] { PSSecurityCategoryPermission.OpenProject }))
			{
				return;
			}
			int projectType = _context.Dal.Working.Project.GetProjectType(projectUid);
			if (!IsProjectTypeValid(projectType))
			{
				_context.Error.AddGeneralErrorTag(2003989861u, ULSCat.msoulscat_PS_PWAWorkflow, "RunProjectWorkflow", PSErrorID.WorkflowOnlyProjectsHaveWorkflow);
				return;
			}
			ProjectDataSet projectDataSet = _context.Dal.Working.Project.ReadProject(projectUid, 1);
			ProjectDataSet.ProjectRow projectRow = projectDataSet.Project.FindByPROJ_UID(projectUid);
			if (projectRow == null)
			{
				_context.Error.AddGeneralErrorTag(897084004u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.GeneralItemDoesNotExist);
				return;
			}
			WorkflowDataSet workflowDataSet = _context.Dal.Operational.Workflow.ReadWorkflowStatus(projectUid, readPhasesAndStages: true);
			if (workflowDataSet.WorkflowStage.Count == 0)
			{
				_context.Error.SendTraceTag(897084005u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Stage {0} for project {1} not found", projectRow.STAGE_UID, projectUid);
			}
			else
			{
				foreach (WorkflowDataSet.WorkflowStatusRow item in workflowDataSet.WorkflowStatus)
				{
					if (Microsoft.Office.Project.Server.Library.Workflow.IsInStageWaiting((Microsoft.Office.Project.Server.Library.Workflow.StageStatus)item.STAGE_STATUS))
					{
						if (workflowDataSet.WorkflowStage.FindBySTAGE_UID(item.STAGE_UID).CHECKIN_REQUIRED && !projectRow.IsPROJ_CHECKOUTBYNull())
						{
							_context.Error.AddGeneralErrorTag(897084006u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.WorkflowCheckinRequiredAndProjectNotCheckedin);
							return;
						}
						break;
					}
				}
			}
			if (!CheckRequiredness(projectUid, workflowDataSet))
			{
				_context.Error.AddGeneralErrorTag(909469029u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.WorkflowWaitingForRequiredData);
				return;
			}
			Guid workflowInstanceUid = workflowInstanceForProject.WorkflowInstance[0].WORKFLOW_INSTANCE_UID;
			Guid eNTERPRISE_PROJECT_TYPE_UID = workflowInstanceForProject.WorkflowInstance[0].ENTERPRISE_PROJECT_TYPE_UID;
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
			if (serverEventManager == null)
			{
				ULS.SendTraceTag(897082232u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "ServerEventManager not found");
			}
			else
			{
				WorkflowRunningEventArgs e = new WorkflowRunningEventArgs(projectUid, eNTERPRISE_PROJECT_TYPE_UID, workflowInstanceUid);
				e = serverEventManager.Workflow.FireRunning(_context, e);
				if ((e != null && e.Cancel) || _context.Error.HasErrors)
				{
					ULS.SendTraceTag(897082233u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "RunProjectWorkflow is cancelled for projectUid: {0}, WorkflowInstanceUid: {1}", projectUid, workflowInstanceUid);
					return;
				}
			}
			WorkflowDataSet.WorkflowStatusRow workflowStatusRow2 = workflowDataSet.WorkflowStatus.OfType<WorkflowDataSet.WorkflowStatusRow>().FirstOrDefault((WorkflowDataSet.WorkflowStatusRow row) => Microsoft.Office.Project.Server.Library.Workflow.IsInStage((Microsoft.Office.Project.Server.Library.Workflow.StageStatus)row.STAGE_STATUS));
			if (workflowStatusRow2 != null)
			{
				workflowStatusRow2.SUBMITTED_DATE = DateTime.UtcNow;
				UpdateWorkflowStatusData(workflowDataSet);
			}
			bool workflowFailed = false;
			using (new ServiceScope(this, null))
			{
				if (IsWorkflow4Instance(workflowInstanceUid))
				{
					if (!TryGetWorkflowServicesInstanceProvider(out var spwfInstanceProvider) || spwfInstanceProvider.GetInstance(workflowInstanceUid) == null || !TryGetWorkflowServicesMessagingProvider(out var spwfMessagingProvider))
					{
						workflowFailed = true;
					}
					else
					{
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						spwfMessagingProvider.PublishEvent(projectUid, "OnProjectSubmit", (IDictionary<string, object>)dictionary);
					}
				}
				else
				{
					HttpContext current = HttpContext.Current;
					try
					{
						HttpContext.Current = null;
						if (val == null)
						{
							val = (CodeToRunElevated)delegate
							{
								//IL_0020: Unknown result type (might be due to invalid IL or missing references)
								//IL_0025: Unknown result type (might be due to invalid IL or missing references)
								//IL_002b: Expected O, but got Unknown
								//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
								//IL_00a6: Expected O, but got Unknown
								//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
								//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
								//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
								//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
								SPSite val2 = new SPSite(_context.Site.ID, _context.UrlZone);
								try
								{
									SPWeb val3 = val2.OpenWeb(_context.PWAWebId);
									try
									{
										if (val3 != null)
										{
											if (!Admin.IsContentDBReadOnly(val2))
											{
												bool flag = false;
												try
												{
													if (!val3.AllowUnsafeUpdates)
													{
														UpdateAllowUnsafeUpdates(val2, val3, set: true);
														flag = true;
													}
													SPWorkflow val4 = new SPWorkflow(val3, workflowInstanceUid);
													SPWorkflowState val5 = (SPWorkflowState)136;
													if ((val4.InternalState & val5) != 0)
													{
														workflowFailed = true;
														CancelSPWorkflowNoThrow(val4);
													}
													else if (CanRaiseLegacyEvent(workflowInstanceUid, "OnProjectSubmit", workflowInstanceUid))
													{
														SPWorkflowExternalDataExchangeService.RaiseEvent(val3, ((SPMember)val3.CurrentUser).ID, workflowInstanceUid, typeof(IPSWorkflowServiceEvents), "OnProjectSubmit", (object[])null, (SPWorkflowRunOptions)3);
													}
													return;
												}
												finally
												{
													if (flag)
													{
														UpdateAllowUnsafeUpdates(val2, val3, set: false);
													}
												}
											}
											_context.Error.AddGeneralErrorTag(1647655029u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.GeneralWSSContentDBNotWritable);
										}
										else
										{
											_context.Error.SendTraceTag(1589529u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "RunProjectWorkflow could not open PWA web to raise OnProjectSubmit event.");
										}
									}
									finally
									{
										((IDisposable)val3)?.Dispose();
									}
								}
								finally
								{
									((IDisposable)val2)?.Dispose();
								}
							};
						}
						SPSecurity.RunWithElevatedPrivileges(val);
					}
					finally
					{
						HttpContext.Current = current;
					}
				}
			}
			if (workflowFailed)
			{
				ULS.SendTraceTag(942761078u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "RunProjectWorkflow was called for a non-existent or terminated workflow. projectUid: {0}, WorkflowInstanceUid: {1}", projectUid, workflowInstanceUid);
				workflowStatusRow2.STAGE_STATUS = 5;
				workflowStatusRow2.STAGE_INFO = PSResourceManager.PSI.GetString("WORKFLOW_SHARED_STAGE_STATUS_COMPLETED_WITH_ERRORS_MESSAGE");
				workflowStatusRow2.STAGE_COMPLETION_DATE = DateTime.UtcNow;
				if (ShouldUseAdditionalWorkflowFields(_context))
				{
					WorkflowDataSet.WorkflowInstanceRow workflowInstanceRow = workflowInstanceForProject.WorkflowInstance[0];
					workflowInstanceRow.WORKFLOW_ERROR = SafeHtmlWrapper.MakeSafe(string.Format(PSResourceManager.PSI.GetString("WORKFLOW_INSTANCE_NOT_FOUND"), workflowInstanceRow.WORKFLOW_INSTANCE_UID));
					workflowInstanceRow.WORKFLOW_ERROR_RESPONSE_CODE = 500;
					_context.Dal.Operational.Workflow.UpdateWorkflowInstanceViaADONET(workflowDataSet);
				}
				UpdateWorkflowStatusData(workflowDataSet);
			}
			_context.Error.SendTraceTag(1953132902u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving RunProjectWorkflow");
		}
	}

	private bool CheckRequiredness(Guid projectUid, WorkflowDataSet dsWorkflowStatus)
	{
		Project project = new Project(_context);
		DataSet dataSet = project.ValidateRequiredProjectSummaryData(projectUid, 255);
		bool flag = dataSet.Tables["CustomFields"] != null && dataSet.Tables["CustomFields"].Rows.Count > 0;
		bool flag2 = dataSet.Tables["Drivers"] != null && dataSet.Tables["Drivers"].Rows.Count > 0;
		foreach (WorkflowDataSet.WorkflowStatusRow item in dsWorkflowStatus.WorkflowStatus)
		{
			if (Microsoft.Office.Project.Server.Library.Workflow.IsInStage((Microsoft.Office.Project.Server.Library.Workflow.StageStatus)item.STAGE_STATUS))
			{
				if (flag2 && flag)
				{
					item.STAGE_INFO = PSResourceManager.PSI.GetString("WORKFLOW_STATUS_WAITING_CUSTOM_FIELDS_AND_DRIVERS");
					_context.Dal.Operational.Workflow.UpdateWorkflowStatusViaADONET(dsWorkflowStatus);
					return false;
				}
				if (flag2)
				{
					item.STAGE_INFO = PSResourceManager.PSI.GetString("WORKFLOW_STATUS_WAITING_CUSTOM_FIELDS_STRATEGIC_IMPACT");
					_context.Dal.Operational.Workflow.UpdateWorkflowStatusViaADONET(dsWorkflowStatus);
					return false;
				}
				if (flag)
				{
					item.STAGE_INFO = PSResourceManager.PSI.GetString("WORKFLOW_STATUS_WAITING_CUSTOM_FIELDS");
					_context.Dal.Operational.Workflow.UpdateWorkflowStatusViaADONET(dsWorkflowStatus);
					return false;
				}
			}
		}
		return true;
	}

	public WorkflowDataSet ReadWorkflows()
	{
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected O, but got Unknown
		_context.Error.SendTraceTag(1953132903u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering ReadWorkflows");
		WorkflowDataSet ds = new WorkflowDataSet();
		using (new ServiceScope(this, null))
		{
			if (TryGetWorkflowServicesSubscriptionProvider(out var spwfSubscriptionProvider))
			{
				WorkflowSubscriptionCollection val;
				try
				{
					val = spwfSubscriptionProvider.EnumerateSubscriptionsByEventSource(_projectworkflow_EventSourceId);
				}
				catch (Exception ex)
				{
					_context.Error.SendTraceTag(1075228u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Enum WorkflowSubscriptions exeption: {0}", ex);
					throw;
				}
				foreach (WorkflowSubscription item in (Collection<WorkflowSubscription>)(object)val)
				{
					WorkflowDataSet.WorkflowAssociationRow workflowAssociationRow = ds.WorkflowAssociation.NewWorkflowAssociationRow();
					workflowAssociationRow.WORKFLOW_ASSOCIATION_UID = item.Id;
					workflowAssociationRow.WORKFLOW_ASSOCIATION_NAME = item.Name;
					workflowAssociationRow.WORKFLOW_ASSOCIATION_DESCRIPTION = string.Empty;
					ds.WorkflowAssociation.AddWorkflowAssociationRow(workflowAssociationRow);
				}
			}
		}
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected O, but got Unknown
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Expected O, but got Unknown
			SPSite val2 = new SPSite(_context.Site.ID, _context.UrlZone);
			try
			{
				SPWeb val3 = val2.OpenWeb(_context.PWAWebId);
				try
				{
					if (val3 != null)
					{
						foreach (SPWorkflowAssociation item2 in (SPBaseCollection)val3.WorkflowAssociations)
						{
							SPWorkflowAssociation val4 = item2;
							if (val4.Enabled)
							{
								WorkflowDataSet.WorkflowAssociationRow workflowAssociationRow2 = ds.WorkflowAssociation.NewWorkflowAssociationRow();
								workflowAssociationRow2.WORKFLOW_ASSOCIATION_UID = val4.Id;
								workflowAssociationRow2.WORKFLOW_ASSOCIATION_NAME = val4.Name;
								workflowAssociationRow2.WORKFLOW_ASSOCIATION_DESCRIPTION = val4.Description;
								ds.WorkflowAssociation.AddWorkflowAssociationRow(workflowAssociationRow2);
							}
						}
						return;
					}
					_context.Error.SendTraceTag(1589530u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "ReadWorkflows could not open PWA web.");
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		});
		ds.AcceptChanges();
		_context.Error.SendTraceTag(1953132904u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving ReadWorkflows");
		return ds;
	}

	internal WorkflowDataSet ReadWorkflowInstancesWithFilter(string filterXml)
	{
		if (!EnableCSOMWorkflowImprovements)
		{
			throw new NotSupportedException("Workflow filterdal not supported.");
		}
		Security sec = new Security(_context);
		HashSet<Guid> allowedProjectUids = Project.ReadProjectCategoryPermissions.SelectMany((Guid perm) => sec.GetAllProjectsResCanAccess(perm, null)).ToSet();
		return ReadWorkflowInstancesWithFilterDal(allowedProjectUids, filterXml);
	}

	private WorkflowDataSet ReadWorkflowInstancesWithFilterDal(ISet<Guid> allowedProjectUids, string filterXml)
	{
		Filter filter = new Filter();
		try
		{
			if (string.IsNullOrWhiteSpace(filterXml))
			{
				filter = FilterTemplateForWorkflowInstances.CreateFilter(null, null);
			}
			else
			{
				filter.ReadXml(XmlReader.Create(new StringReader(filterXml)));
			}
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(25236236u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex.Message, PSErrorID.WorkflowFilterInvalid);
			return null;
		}
		_context.Error.SendTraceTag(25236237u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Start FilterDal.FillDataSet for WorkflowInstances");
		WorkflowDataSet workflowDataSet = new WorkflowDataSet();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add(workflowDataSet.WorkflowStatus.TableName, FilterDal.WorkflowInstancesQuery.Name);
		dictionary.Add(workflowDataSet.WorkflowInstance.TableName, "MSP_WORKFLOW_INSTANCES");
		Dictionary<string, string> tableNamesMap = dictionary;
		FilterDal.SqlObjectReference instance = FilterDal.SqlObjectReference.GetInstance(DataStoreEnum.PublishedStore, workflowDataSet.WorkflowStatus.TableName, _context.Dal);
		FilterDal.SqlObjectReference instance2 = FilterDal.SqlObjectReference.GetInstance(DataStoreEnum.PublishedStore, workflowDataSet.WorkflowInstance.TableName, _context.Dal);
		FilterDal.JoinClause joinClause = new FilterDal.JoinClause(FilterDal.JoinType.Inner, instance2, instance, new string[1] { "PROJ_UID" }, isRequired: true);
		using FilterDal.QueryState queryState = new FilterDal.QueryState(DataStoreEnum.PublishedStore, workflowDataSet, filter, null, tableNamesMap, new FilterDal.JoinClause[1] { joinClause }, _context.EncodedClaims, _context.ResId, _context.Dal);
		string projectUidsParameterName = queryState.CreateUniqueGuidArrayParameter(allowedProjectUids, DataStoreEnum.TypeStore.GetSchemaName(_context.Dal));
		queryState.Factory.AddQueryTemplate(FilterDal.WorkflowInstancesQuery.CreateInstance(DataStoreEnum.PublishedStore, _context.Dal, projectUidsParameterName));
		FilterDal filterDal = new FilterDal(_context.Dal, DataStoreEnum.PublishedStore);
		filterDal.FillDataSet(queryState);
		return workflowDataSet;
	}

	internal WorkflowDataSet ReadWorkflowInstancesForProjects(Guid[] projectUids)
	{
		if (!EnableCSOMWorkflowImprovements)
		{
			throw new NotSupportedException("Workflow filterdal not supported.");
		}
		if (projectUids == null || projectUids.Length == 0)
		{
			return new WorkflowDataSet();
		}
		IDictionary<Guid, PermissionBitmask> projectPermissions = _context.Security.GetProjectPermissions(projectUids.ToSet());
		HashSet<Guid> projUids = (from r in projectPermissions.AsEnumerable()
			where Project.ReadProjectCategoryPermissions.Any((Guid g) => r.Value[g])
			select r.Key).ToSet();
		return _context.Dal.Operational.Workflow.ReadWorkflowInstancesForProjects(projUids);
	}

	public ResourceDataSet ReadWorkflowProxyUser()
	{
		_context.Error.SendTraceTag(880240228u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering GetWorkflowProxyUser");
		ResourceDataSet result = _context.Dal.Operational.Workflow.ReadWorkflowProxyUser();
		_context.Error.SendTraceTag(880240242u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving GetWorkflowProxyUser");
		return result;
	}

	public void UpdateWorkflowProxyUser(Guid resUid)
	{
		_context.Error.SendTraceTag(880240244u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering SetWorkflowProxyUser");
		ResourceDataSet resourceDataSet = _context.Dal.Resource.ReadResourcesWithoutFac(resUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		if (resourceDataSet == null || resourceDataSet.Resources.Rows.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(880240245u, ULSCat.msoulscat_PS_PWAWorkflow, "SetWorkflowProxyUser", PSErrorID.ProjectResourceNotFound);
			return;
		}
		ResourceDataSet.ResourcesRow resourcesRow = (ResourceDataSet.ResourcesRow)resourceDataSet.Resources.Rows[0];
		new Admin(_context).SetWorkflowProxyAccount(resourcesRow.WRES_ACCOUNT, resourcesRow.RES_UID, resourcesRow.RES_IS_WINDOWS_USER, _context.UserName);
		_context.Error.SendTraceTag(880240246u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving SetWorkflowProxyUser");
	}

	public DataSet ReadDependenciesOnPDP(Guid pdpId)
	{
		_context.Error.SendTraceTag(963080043u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering ReadDependenciesOnPDP");
		DataSet result = _context.Dal.Operational.Workflow.WorkflowDependencyOnPDP(pdpId);
		_context.Error.SendTraceTag(963080044u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving ReadDependenciesOnPDP");
		return result;
	}

	public void CleanUpDeletedPDPUsage(Guid pdpUid)
	{
		_context.Error.SendTraceTag(859387750u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering CleanUpDeletedPDPUsage");
		_context.Dal.Operational.Workflow.CleanUpDeletedPDPUsage(pdpUid);
		_context.Error.SendTraceTag(859387751u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving CleanUpDeletedPDPUsage");
	}

	public WorkflowDataSet ReadWorkflowStatus(Guid projUid, bool readAllStagesAndPhases)
	{
		_context.Error.SendTraceTag(1953132905u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering ReadWorkflowStatus");
		int projectType = _context.Dal.Working.Project.GetProjectType(projUid);
		if (!IsProjectTypeValid(projectType))
		{
			_context.Error.AddGeneralErrorTag(2003989862u, ULSCat.msoulscat_PS_PWAWorkflow, "ReadWorkflowStatus", PSErrorID.WorkflowOnlyProjectsHaveWorkflow);
			return null;
		}
		if (!CheckProjectPermissions(projUid, new Guid[1] { PSSecurityCategoryPermission.OpenProject }))
		{
			return null;
		}
		WorkflowDataSet workflowDataSet = new WorkflowDataSet();
		workflowDataSet = _context.Dal.Operational.Workflow.ReadWorkflowStatus(projUid, readAllStagesAndPhases);
		StripOutUnsafeContentOnRead(workflowDataSet);
		_context.Error.SendTraceTag(1953132906u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving ReadWorkflowStatus");
		return workflowDataSet;
	}

	private bool CheckProjectPermissions(Guid projUid, Guid[] permissionUids)
	{
		bool flag = true;
		for (int i = 0; i < permissionUids.Length; i++)
		{
			bool flag2 = GetSecurityWorkerObject().CheckUserProjectPermission(projUid, permissionUids[i]);
			if (!flag2)
			{
				_context.Error.AddGeneralErrorTag(880358457u, ULSCat.msoulscat_PS_PWAWorkflow, "Project", PSErrorID.GeneralCategoryPermissionDenied);
				flag = flag && flag2;
			}
		}
		return flag;
	}

	public void SetWorkflowStageStatusInformation(Guid projUid, Guid workflowStageUid, string statusInformation, int stageStatusValue, bool append)
	{
		_context.Error.SendTraceTag(880358497u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Entering SetWorkflowStageStatusInformation. ProjectId:{0}, WorkflowStageId:{1}, stageStatusValue:{2}, append:{3}", projUid, workflowStageUid, stageStatusValue, append);
		if (stageStatusValue != -1 && stageStatusValue != 1 && stageStatusValue != 2 && stageStatusValue != 3)
		{
			_context.Error.AddGeneralErrorTag(964125042u, ULSCat.msoulscat_PS_PWAWorkflow, "SetWorkflowStageStatusInformation", PSErrorID.WorkflowInvalidStageStatusValue);
			return;
		}
		int projectType = _context.Dal.Working.Project.GetProjectType(projUid);
		if (!IsProjectTypeValid(projectType))
		{
			_context.Error.AddGeneralErrorTag(880358502u, ULSCat.msoulscat_PS_PWAWorkflow, "SetWorkflowStageStatusInformation", PSErrorID.WorkflowOnlyProjectsHaveWorkflow);
		}
		else
		{
			if (!CheckProjectPermissions(projUid, new Guid[2]
			{
				PSSecurityCategoryPermission.OpenProject,
				PSSecurityCategoryPermission.SaveProject
			}))
			{
				return;
			}
			if (workflowStageUid != Guid.Empty)
			{
				WorkflowDataSet workflowDataSet = ReadWorkflowStageList();
				WorkflowDataSet.WorkflowStageRow workflowStageRow = workflowDataSet.WorkflowStage.FindBySTAGE_UID(workflowStageUid);
				if (workflowStageRow == null)
				{
					_context.Error.AddGeneralErrorTag(880358503u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowStage", PSErrorID.GeneralItemDoesNotExist);
					return;
				}
			}
			WorkflowDataSet workflowDataSet2 = _context.Dal.Operational.Workflow.ReadWorkflowStatus(projUid, readPhasesAndStages: false);
			if (workflowDataSet2.WorkflowStatus.Count == 0)
			{
				_context.Error.AddGeneralErrorTag(880358511u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowStatus", PSErrorID.WorkflowNoWorkflowForProject);
				return;
			}
			List<Guid> list = (from row in workflowDataSet2.WorkflowStatus.OfType<WorkflowDataSet.WorkflowStatusRow>()
				where Microsoft.Office.Project.Server.Library.Workflow.IsInStage((Microsoft.Office.Project.Server.Library.Workflow.StageStatus)row.STAGE_STATUS)
				select row.STAGE_UID).ToList();
			if (list.Count > 1)
			{
				_context.Error.AddGeneralErrorTag(1714763622u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowStatus", PSErrorID.WorkflowMultipleStagesInProgress);
				return;
			}
			if (list.Count == 0)
			{
				_context.Error.AddGeneralErrorTag(8458564u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowStatus", PSErrorID.WorkflowNoStageInProgress);
				return;
			}
			if (workflowStageUid == Guid.Empty)
			{
				workflowStageUid = list[0];
			}
			Guid wORKFLOW_INSTANCE_UID = workflowDataSet2.WorkflowStatus[0].WORKFLOW_INSTANCE_UID;
			WorkflowDataSet.WorkflowStatusRow workflowStatusRow = workflowDataSet2.WorkflowStatus.FindByWORKFLOW_INSTANCE_UIDPROJ_UIDSTAGE_UID(wORKFLOW_INSTANCE_UID, projUid, workflowStageUid);
			if (workflowStatusRow == null)
			{
				_context.Error.AddGeneralErrorTag(880358512u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowStatus", PSErrorID.WorkflowInvalidStageForProject);
				return;
			}
			if (!(list[0] != workflowStageUid) || stageStatusValue == -1)
			{
				if (statusInformation == null)
				{
					if (!append)
					{
						workflowStatusRow.SetSTAGE_INFONull();
					}
				}
				else if (workflowStatusRow.IsSTAGE_INFONull())
				{
					workflowStatusRow.STAGE_INFO = statusInformation;
				}
				else if (append)
				{
					workflowStatusRow.STAGE_INFO += statusInformation;
				}
				else
				{
					workflowStatusRow.STAGE_INFO = statusInformation;
				}
				if (stageStatusValue != -1)
				{
					workflowStatusRow.STAGE_STATUS = stageStatusValue;
				}
				(from WSR in workflowDataSet2.WorkflowStatus.OfType<WorkflowDataSet.WorkflowStatusRow>()
					where WSR.RowState == DataRowState.Added || WSR.RowState == DataRowState.Modified
					select WSR).Apply(delegate(WorkflowDataSet.WorkflowStatusRow WSR)
				{
					WSR.WORKFLOW_MOD_DATE = DateTime.UtcNow;
				});
				try
				{
					_context.Dal.Operational.Workflow.UpdateWorkflowStatusViaADONET(workflowDataSet2);
					_context.Error.SendTraceTag(880358513u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Successfully updated status information message. WorkflowInstanceUid  = {0}, ProjectUid = {1}, StageUid = {2}, StatusInfo = {3}", wORKFLOW_INSTANCE_UID, projUid, workflowStageUid, string.IsNullOrEmpty(statusInformation) ? string.Empty : statusInformation);
					return;
				}
				catch (Exception)
				{
					_context.Error.AddGeneralErrorTag(880358514u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowStatus", PSErrorID.WorkflowStatusCannotUpdateStatus);
					return;
				}
				finally
				{
					_context.Error.SendTraceTag(880358515u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving SetWorkflowStageStatusInformation");
				}
			}
			_context.Error.AddGeneralErrorTag(1714763623u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowStatus", PSErrorID.WorkflowInvalidCurrentStage);
		}
	}

	public void UpdateWorkflowStatus(WorkflowDataSet dsWorkflow)
	{
		_context.Error.SendTraceTag(1953132907u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering UpdateWorkflowStatus");
		if (!ValidateWorkflowStagesForUpdateStatus(dsWorkflow))
		{
			return;
		}
		Guid prevStageUid;
		Guid currentStageUid;
		int workflowCompletionStatus;
		bool workflowCompleted;
		bool flag = HasStageChanged(dsWorkflow, out prevStageUid, out currentStageUid, out workflowCompletionStatus, out workflowCompleted);
		(from WSR in dsWorkflow.WorkflowStatus.OfType<WorkflowDataSet.WorkflowStatusRow>()
			where WSR.RowState == DataRowState.Added || WSR.RowState == DataRowState.Modified
			select WSR).Apply(delegate(WorkflowDataSet.WorkflowStatusRow WSR)
		{
			WSR.WORKFLOW_MOD_DATE = DateTime.UtcNow;
		});
		if (!KillSwitch.CompletedWorkflowErrorKillSwitch_IsActivated && flag && workflowCompleted && workflowCompletionStatus == 6)
		{
			WorkflowDataSet.WorkflowInstanceRow workflowInstanceRow = dsWorkflow.WorkflowInstance[0];
			workflowInstanceRow.SetWORKFLOW_ERRORNull();
			workflowInstanceRow.WORKFLOW_ERROR_RESPONSE_CODE = 200;
			_context.Dal.Operational.Workflow.UpdateWorkflowInstanceViaADONET(dsWorkflow);
			ULS.SendTraceTag(38137986u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[UpdateWorkflowStatus] Clearing out error message and error response code for successfully completed Workflow with WorkflowInstanceUid: {0}", workflowInstanceRow.WORKFLOW_INSTANCE_UID);
		}
		UpdateWorkflowStatusData(dsWorkflow);
		if (flag)
		{
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
			if (serverEventManager == null)
			{
				ULS.SendTraceTag(1652044851u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "ServerEventManager not found");
			}
			else if (workflowCompleted)
			{
				serverEventManager.Workflow.FireCompleted(_context, new CompletedPostEventArgs
				{
					ProjectUid = dsWorkflow.WorkflowStatus[0].PROJ_UID,
					WorkflowInstanceUid = dsWorkflow.WorkflowStatus[0].WORKFLOW_INSTANCE_UID,
					LastStageUid = prevStageUid,
					WorkflowCompletionStatus = workflowCompletionStatus
				});
			}
			else
			{
				serverEventManager.Workflow.FireStageEntered(_context, new StageEnteredPostEventArgs
				{
					ProjectUid = dsWorkflow.WorkflowStatus[0].PROJ_UID,
					WorkflowInstanceUid = dsWorkflow.WorkflowStatus[0].WORKFLOW_INSTANCE_UID,
					PreviousStageUid = prevStageUid,
					CurrentStageUid = currentStageUid
				});
			}
		}
		_context.Error.SendTraceTag(1953132909u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving UpdateWorkflowStatus");
	}

	internal bool HasStageChanged(WorkflowDataSet dsWorkflow, out Guid prevStageUid, out Guid currentStageUid, out int workflowCompletionStatus, out bool workflowCompleted)
	{
		prevStageUid = (currentStageUid = Guid.Empty);
		workflowCompletionStatus = 0;
		workflowCompleted = false;
		foreach (WorkflowDataSet.WorkflowStatusRow item in dsWorkflow.WorkflowStatus)
		{
			if (item.RowState == DataRowState.Modified && item["STAGE_STATUS", DataRowVersion.Original] != item["STAGE_STATUS", DataRowVersion.Current])
			{
				if (item.STAGE_STATUS == 5 || item.STAGE_STATUS == 6)
				{
					prevStageUid = item.STAGE_UID;
					workflowCompletionStatus = item.STAGE_STATUS;
					workflowCompleted = true;
					return true;
				}
				if (item.STAGE_STATUS == 4)
				{
					prevStageUid = item.STAGE_UID;
				}
				else if (item.STAGE_STATUS == 1 && (int)item["STAGE_STATUS", DataRowVersion.Original] == 0)
				{
					currentStageUid = item.STAGE_UID;
				}
			}
		}
		if (prevStageUid != Guid.Empty || currentStageUid != Guid.Empty)
		{
			return true;
		}
		return false;
	}

	private void UpdateWorkflowStatusData(WorkflowDataSet dsWorkflow)
	{
		try
		{
			if (dsWorkflow.WorkflowInstance.Count > 0)
			{
				WorkflowDataSet workflowInstanceForProject = _context.Dal.Operational.Workflow.GetWorkflowInstanceForProject(dsWorkflow.WorkflowInstance[0].PROJ_UID);
				if (workflowInstanceForProject.WorkflowInstance.Count == 0)
				{
					_context.Dal.Operational.Workflow.UpdateWorkflowInstanceViaADONET(dsWorkflow);
				}
			}
			StripOutUnsafeContentOnWrite(dsWorkflow);
			_context.Dal.Operational.Workflow.UpdateWorkflowStatusViaADONET(dsWorkflow);
		}
		catch (SqlException)
		{
			_context.Error.AddGeneralErrorTag(1953132908u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.WorkflowStatusCannotUpdateStatus);
		}
	}

	private static void StripOutUnsafeContentOnWrite(WorkflowDataSet dsWorkflow)
	{
		foreach (WorkflowDataSet.WorkflowStatusRow item in dsWorkflow.WorkflowStatus)
		{
			if (item.RowState != DataRowState.Unchanged && item.RowState != DataRowState.Deleted && item.RowState != DataRowState.Detached && !item.IsSTAGE_INFONull() && !string.IsNullOrEmpty(item.STAGE_INFO))
			{
				if (item.RowState == DataRowState.Added)
				{
					item.STAGE_INFO = SafeHtmlWrapper.MakeSafe(item.STAGE_INFO);
				}
				else if (item["STAGE_INFO", DataRowVersion.Original] != item["STAGE_INFO", DataRowVersion.Current])
				{
					item.STAGE_INFO = SafeHtmlWrapper.MakeSafe(item.STAGE_INFO);
				}
			}
		}
	}

	private static void StripOutUnsafeContentOnRead(WorkflowDataSet dsWorkflow)
	{
		(from row in dsWorkflow.WorkflowStatus.OfType<WorkflowDataSet.WorkflowStatusRow>()
			where !row.IsSTAGE_INFONull() && !string.IsNullOrEmpty(row.STAGE_INFO)
			select row).Apply(delegate(WorkflowDataSet.WorkflowStatusRow row)
		{
			row.STAGE_INFO = SafeHtmlWrapper.MakeSafe(row.STAGE_INFO);
		});
		dsWorkflow.WorkflowStatus.AcceptChanges();
	}

	internal bool IsProjectCustomFieldValueUpdateAllowed(Guid proj_uid, Guid md_prop_uid)
	{
		Microsoft.Office.Project.Server.Library.Workflow.CustomFieldBehavior customFieldBehavior = (Microsoft.Office.Project.Server.Library.Workflow.CustomFieldBehavior)_context.Dal.Operational.Workflow.CheckCustomFieldForProject(proj_uid, md_prop_uid);
		return customFieldBehavior != Microsoft.Office.Project.Server.Library.Workflow.CustomFieldBehavior.ReadOnly;
	}

	internal void CleanupCustomFieldStages(Guid[] md_prop_array_uids)
	{
		try
		{
			_context.Dal.Operational.Workflow.CleanupCustomFieldStages(PSDBUtility.GuidArrayToCommaDelimitedString(md_prop_array_uids));
		}
		catch (SqlException)
		{
		}
	}

	public PDPItem[] ReadPDPsForProject(Guid projUID)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ReadPDPsForProject", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			PDPDataProvider pDPDataProvider = new PDPDataProvider(_context, projUID);
			Guid currentWorkflowStatusPdp = pDPDataProvider.CurrentWorkflowStatusPdp;
			ProjectRoutingDataSet projectRoutingDS = pDPDataProvider.ProjectRoutingDS;
			DrilldownRouting drilldownRouting = new DrilldownRouting(_context);
			return ReadPDPsForProjectInternal(currentWorkflowStatusPdp, projectRoutingDS, drilldownRouting.GetPDPUrlsAndDisplayNames(projectRoutingDS));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal PDPItem[] ReadPDPsForProjectInternal(Guid currentWorkflowStatusPdp, ProjectRoutingDataSet projectRoutingDS, WorkflowDalBase.PdpInfoUdtRecord[] pdpRecords)
	{
		Dictionary<Guid, WorkflowDalBase.PdpInfoUdtRecord> pdpUrlsAndNames = pdpRecords.ToDictionary((WorkflowDalBase.PdpInfoUdtRecord item) => item.PdpUid, (WorkflowDalBase.PdpInfoUdtRecord item) => item);
		List<PDPItem> list = new List<PDPItem>();
		bool flag = false;
		foreach (ProjectRoutingDataSet.ProjPDPInfoRow item in projectRoutingDS.ProjPDPInfo)
		{
			flag = flag || item.IsCurrentStatusPdp;
			list.Add(new PDPItem(item.PdpUid, GetPpdUrl(item.PdpUid, pdpUrlsAndNames), GetPpdDisplayName(item.PdpUid, pdpUrlsAndNames), list.Count, item.IsCurrentStatusPdp));
		}
		if (!flag && currentWorkflowStatusPdp != Guid.Empty)
		{
			list.Add(new PDPItem(currentWorkflowStatusPdp, GetPpdUrl(currentWorkflowStatusPdp, pdpUrlsAndNames), GetPpdDisplayName(currentWorkflowStatusPdp, pdpUrlsAndNames), list.Count, isWorkflowStatusPdp: true));
		}
		return list.ToArray();
	}

	private string GetPpdUrl(Guid pdpUid, Dictionary<Guid, WorkflowDalBase.PdpInfoUdtRecord> pdpUrlsAndNames)
	{
		if (!pdpUrlsAndNames.TryGetValue(pdpUid, out var value))
		{
			_context.Error.SendTraceTag(6890129u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Expected to find a valid PDP url for pdp {0}", pdpUid);
		}
		return value.PdpUrl;
	}

	private string GetPpdDisplayName(Guid pdpUid, Dictionary<Guid, WorkflowDalBase.PdpInfoUdtRecord> pdpUrlsAndNames)
	{
		if (!pdpUrlsAndNames.TryGetValue(pdpUid, out var value))
		{
			_context.Error.SendTraceTag(6890130u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Expected to find a valid PDP name for pdp {0}", pdpUid);
		}
		return value.PdpDisplayName;
	}

	public void RegisterForEvent(Guid instanceUid, string eventName, Guid correlationId, Guid subscriptionUid)
	{
		_context.Error.SendTraceTag(880240499u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering RegisterForEvent");
		_context.Dal.Operational.Workflow.AddEvent(instanceUid, eventName, correlationId, subscriptionUid);
		_context.Error.SendTraceTag(880243057u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving RegisterForEvent");
	}

	public void UnregisterForEvent(Guid subscriptionUid)
	{
		_context.Error.SendTraceTag(880243058u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering UnregisterForEvent");
		_context.Dal.Operational.Workflow.DeleteEvent(subscriptionUid);
		_context.Error.SendTraceTag(880243059u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving UnregisterForEvent");
	}

	public int GetEventSubscriptionCount(Guid instanceUid, string eventName, Guid correlationId)
	{
		_context.Error.SendTraceTag(880243060u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering GetEventSubscriptionCount");
		int eventSubscriptionCount = _context.Dal.Operational.Workflow.GetEventSubscriptionCount(instanceUid, eventName, correlationId);
		_context.Error.SendTraceTag(1667314544u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving GetEventSubscriptionCount");
		return eventSubscriptionCount;
	}

	internal QueueProcReturnType StartWorkflow(Guid projectGuid, Guid enterpriseProjectTypeUid, bool isNewProject, Guid previousEntepriseProjectTypeUid, bool skipStage, Guid stageToSkipTo, byte[] oauthToken = null)
	{
		if (!SetEnterpriseProjectType(enterpriseProjectTypeUid, projectGuid, out var workflowInstanceDS))
		{
			return QueueProcReturnType.AbortGroup;
		}
		WorkflowDataSet.WorkflowInstanceRow workflowInstanceRow = workflowInstanceDS.WorkflowInstance[0];
		if (!workflowInstanceRow.IsWORKFLOW_INSTANCE_UIDNull())
		{
			_context.Error.AddGeneralErrorTag(23390111u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.WorkflowCannotStartWorkflow);
			_context.Error.SendTraceTag(23390112u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Monitorable, "Project already has a workflow, cannot start another one. ProjectUid = {0}, WorkflowIstanceUid = {1}", projectGuid, workflowInstanceRow.WORKFLOW_INSTANCE_UID);
			return QueueProcReturnType.AbortGroup;
		}
		WorkflowDataSet workflowDataSet = ReadEnterpriseProjectType(workflowInstanceRow.ENTERPRISE_PROJECT_TYPE_UID);
		WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow = workflowDataSet.EnterpriseProjectType[0];
		if (enterpriseProjectTypeRow.IsWORKFLOW_ASSOCIATION_UIDNull())
		{
			if (!isNewProject)
			{
				ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
				if (serverEventManager == null)
				{
					ULS.SendTraceTag(23390113u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "ServerEventManager not found");
				}
				serverEventManager.Workflow.FireProjectTypeChanged(_context, new ProjectTypeChangedPostEventArgs
				{
					ProjectUid = projectGuid,
					CurrentWorkflowInstanceUid = Guid.Empty,
					CurrentEnterpriseProjectTypeUid = enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_UID,
					PreviousEnterpriseProjectTypeUid = previousEntepriseProjectTypeUid
				});
			}
			return QueueProcReturnType.Success;
		}
		ServiceScope serviceScope = null;
		if (oauthToken != null)
		{
			serviceScope = new ServiceScope(this, oauthToken);
		}
		try
		{
			if (!StartWorkflowInstance(projectGuid, enterpriseProjectTypeRow, workflowInstanceDS, skipStage, stageToSkipTo))
			{
				return QueueProcReturnType.AbortGroup;
			}
			ServerEventManager serverEventManager2 = ServerEventManager.GetServerEventManager(_context);
			if (serverEventManager2 == null)
			{
				ULS.SendTraceTag(23390114u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "ServerEventManager not found");
			}
			else
			{
				if (!isNewProject)
				{
					serverEventManager2.Workflow.FireProjectTypeChanged(_context, new ProjectTypeChangedPostEventArgs
					{
						ProjectUid = projectGuid,
						CurrentWorkflowInstanceUid = workflowInstanceRow.WORKFLOW_INSTANCE_UID,
						CurrentEnterpriseProjectTypeUid = enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_UID,
						PreviousEnterpriseProjectTypeUid = previousEntepriseProjectTypeUid
					});
					RdsProjectEptSync rdsProjectEptSync = new RdsProjectEptSync(_context, projectGuid);
					rdsProjectEptSync.Sync();
				}
				serverEventManager2.Workflow.FireStarted(_context, new StartedPostEventArgs
				{
					ProjectUid = projectGuid,
					EnterpriseProjectTypeUid = enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_UID,
					WorkflowInstanceUid = workflowInstanceRow.WORKFLOW_INSTANCE_UID
				});
			}
			return QueueProcReturnType.Success;
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(23390115u, ULSCat.msoulscat_PS_PWAWorkflow, string.Format(CultureInfo.InvariantCulture, "Exception Starting Workflow: {0}. Trace: {1}", new object[2] { ex.Message, ex.StackTrace }), PSErrorID.WorkflowExceptionStartingWorkflow);
			return QueueProcReturnType.AbortGroup;
		}
		finally
		{
			serviceScope?.Dispose();
		}
	}

	private bool SetEnterpriseProjectType(Guid enterpriseProjectTypeUid, Guid projectGuid, out WorkflowDataSet workflowInstanceDS)
	{
		workflowInstanceDS = null;
		WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow = null;
		if (enterpriseProjectTypeUid == Guid.Empty)
		{
			WorkflowDataSet workflowDataSet = ReadEnterpriseProjectTypeList();
			foreach (WorkflowDataSet.EnterpriseProjectTypeRow item in workflowDataSet.EnterpriseProjectType)
			{
				if (item.IS_DEFAULT_PROJECT_TYPE)
				{
					enterpriseProjectTypeRow = item;
					break;
				}
			}
		}
		else
		{
			WorkflowDataSet workflowDataSet = ReadEnterpriseProjectType(enterpriseProjectTypeUid);
			if (workflowDataSet.EnterpriseProjectType.Count > 0)
			{
				enterpriseProjectTypeRow = workflowDataSet.EnterpriseProjectType[0];
			}
		}
		if (enterpriseProjectTypeRow == null)
		{
			if (enterpriseProjectTypeUid == Guid.Empty)
			{
				_context.Error.AddGeneralErrorTag(23390144u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.EnterpriseProjectNoDefaultEnterpriseProjectTypeDefined);
				_context.Error.SendTraceTag(23390145u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Monitorable, "There is no default enterprise project type");
			}
			else
			{
				_context.Error.AddGeneralErrorTag(23390146u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.EnterpriseProjectTypeInvalidEnterpriseProjectTypeUid);
				_context.Error.SendTraceTag(23390147u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Monitorable, "Invalid enterprise project type uid when trying to start workflow project. ProjectUid = {0}, EnterpriseProjectTypeUid = {1}", projectGuid, enterpriseProjectTypeUid);
			}
			_context.Error.SendTraceTag(23390148u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Enterprise Project Type not supplied and no default found to link with project. ProjectUid = {0}, EnterpriseProjectTypeUid = {1}", projectGuid, enterpriseProjectTypeUid);
			return false;
		}
		workflowInstanceDS = _context.Dal.Operational.Workflow.GetWorkflowInstanceForProject(projectGuid);
		if (workflowInstanceDS.WorkflowInstance != null && workflowInstanceDS.WorkflowInstance.Count == 0)
		{
			workflowInstanceDS = new WorkflowDataSet();
			WorkflowDataSet.WorkflowInstanceRow workflowInstanceRow = workflowInstanceDS.WorkflowInstance.NewWorkflowInstanceRow();
			workflowInstanceRow.PROJ_UID = projectGuid;
			workflowInstanceRow.ENTERPRISE_PROJECT_TYPE_UID = enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_UID;
			workflowInstanceRow.ENTERPRISE_PROJECT_TYPE_NAME = enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_NAME;
			workflowInstanceDS.WorkflowInstance.AddWorkflowInstanceRow(workflowInstanceRow);
			_context.Dal.Operational.Workflow.UpdateWorkflowInstanceViaADONET(workflowInstanceDS);
			_context.Error.SendTraceTag(23390149u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "There is no workflow associated with this enterprise project type. ProjectUid = {0}, EnterpriseProjectTypeUid = {1}", projectGuid, enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_UID);
		}
		return true;
	}

	private bool StartWorkflowInstance(Guid projectGuid, WorkflowDataSet.EnterpriseProjectTypeRow projectTypeRow, WorkflowDataSet instanceDataSet, bool skipStage, Guid stageToSkipTo)
	{
		if (Admin.IsContentDBReadOnly(_context.Site))
		{
			_context.Error.AddGeneralErrorTag(23390150u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.GeneralWSSContentDBNotWritable);
			return false;
		}
		using (new ServiceScope(this, null))
		{
			if (StartWorkflowV4(projectGuid, projectTypeRow, instanceDataSet, skipStage, stageToSkipTo))
			{
				return true;
			}
			return StartWorkflowV3(projectGuid, projectTypeRow, instanceDataSet, skipStage, stageToSkipTo);
		}
	}

	private bool StartWorkflowV3(Guid projectGuid, WorkflowDataSet.EnterpriseProjectTypeRow projectTypeRow, WorkflowDataSet instanceDataSet, bool skipStage, Guid stageToSkipTo)
	{
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected O, but got Unknown
		WorkflowDataSet.WorkflowInstanceRow instanceRow = instanceDataSet.WorkflowInstance[0];
		Guid workflowAssociationUid = projectTypeRow.WORKFLOW_ASSOCIATION_UID;
		Guid eptUid = projectTypeRow.ENTERPRISE_PROJECT_TYPE_UID;
		string eptName = projectTypeRow.ENTERPRISE_PROJECT_TYPE_NAME;
		ReadOnlyServerSettings serverSettings = ServerSettings.GetReadOnlySettings(_context);
		if (serverSettings.IsNull("WADMIN_WORKFLOW_PROXY_UID") || serverSettings.IsNull("WADMIN_WORKFLOW_PROXY_ACCT") || serverSettings.IsNull("WADMIN_WORKFLOW_PROXY_WINDOWS"))
		{
			_context.Error.AddGeneralErrorTag(23390151u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.WorkflowWorkflowProxyAccountNotFound);
			_context.Error.SendTraceTag(23390152u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Monitorable, "Workflow Proxy Account is not defined. ProjectGuid = {0}", projectGuid);
			return false;
		}
		bool delegateSucceded = true;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected O, but got Unknown
			SPSite val = new SPSite(_context.Site.ID, _context.UrlZone);
			try
			{
				SPWeb val2 = val.OpenWeb(_context.PWAWebId);
				try
				{
					if (val2 != null)
					{
						bool flag = false;
						try
						{
							if (!val2.AllowUnsafeUpdates)
							{
								UpdateAllowUnsafeUpdates(val, val2, set: true);
								flag = true;
							}
							SPWorkflowAssociation val3 = null;
							val3 = val2.WorkflowAssociations[workflowAssociationUid];
							if (val3 != null)
							{
								ProjectWorkflowContext projectWorkflowContext = new ProjectWorkflowContext(projectGuid, serverSettings.GetValue<Guid>("WADMIN_WORKFLOW_PROXY_UID"), serverSettings.GetValue<string>("WADMIN_WORKFLOW_PROXY_ACCT"), serverSettings.GetValue<bool>("WADMIN_WORKFLOW_PROXY_WINDOWS"), new CultureInfo((int)val2.Language).Name, val2.Locale.Name, skipStage, stageToSkipTo, projectTypeRow.ENTERPRISE_PROJECT_TYPE_UID, projectTypeRow.ENTERPRISE_PROJECT_TYPE_NAME);
								_context.Error.SendTraceTag(23390153u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Starting a new workflow instance. ProjectUid: {0}, WorkflowAssociationUid: {1}, EntepriseProjectTypeUid: {2}, EnterpriseProjectTypeName: {3} ", projectGuid, workflowAssociationUid, eptUid, PIIUtility.FormatForPIIScrub(eptName));
								CleanUpWorkflowInstanceData(projectGuid);
								SPWorkflow val4 = val.WorkflowManager.StartWorkflow((object)projectWorkflowContext, val3, projectWorkflowContext.SerializeToXml(), (SPWorkflowRunOptions)3);
								_context.Error.SendTraceTag(23390154u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Successfully started a new workflow instance. ProjectUid: {0}, WorkflowInstanceUid: {1}, WorkflowAssociationUid: {2}, EntepriseProjectTypeUid: {3}, EnterpriseProjectTypeName: {4} ", projectGuid, val4.InstanceId, workflowAssociationUid, eptUid, PIIUtility.FormatForPIIScrub(eptName));
								instanceRow.WORKFLOW_INSTANCE_UID = val4.InstanceId;
							}
							else
							{
								_context.Error.AddGeneralErrorTag(23390155u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.WorkflowNoWorkflowsDefined, _context.Site.Url);
								_context.Error.SendTraceTag(23390156u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Monitorable, "Workflow Association {0} is no longer associated to site {1}", workflowAssociationUid, _context.Site.Url);
								delegateSucceded = false;
							}
							return;
						}
						finally
						{
							if (flag)
							{
								UpdateAllowUnsafeUpdates(val, val2, set: false);
							}
						}
					}
					_context.Error.SendTraceTag(23390157u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "StartWorkflow could not open PWA web to StartWorkflow for Project {0}.", projectGuid);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return delegateSucceded;
	}

	private bool StartWorkflowV4(Guid projectGuid, WorkflowDataSet.EnterpriseProjectTypeRow projectTypeRow, WorkflowDataSet instanceDataSet, bool skipStage, Guid stageToSkipTo)
	{
		WorkflowSubscription val = null;
		if (TryGetWorkflowServicesSubscriptionProvider(out var spwfSubscriptionProvider))
		{
			val = spwfSubscriptionProvider.GetSubscription(projectTypeRow.WORKFLOW_ASSOCIATION_UID);
		}
		if (val == null)
		{
			return false;
		}
		WorkflowDataSet.WorkflowInstanceRow workflowInstanceRow = instanceDataSet.WorkflowInstance[0];
		Guid wORKFLOW_ASSOCIATION_UID = projectTypeRow.WORKFLOW_ASSOCIATION_UID;
		Guid eNTERPRISE_PROJECT_TYPE_UID = projectTypeRow.ENTERPRISE_PROJECT_TYPE_UID;
		string eNTERPRISE_PROJECT_TYPE_NAME = projectTypeRow.ENTERPRISE_PROJECT_TYPE_NAME;
		_context.Error.SendTraceTag(23390158u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Starting a new workflow instance. ProjectUid: {0}, WorkflowDefinitionSubscriptionUid: {1}, EntepriseProjectTypeUid: {2}, EnterpriseProjectTypeName: {3} ", projectGuid, wORKFLOW_ASSOCIATION_UID, eNTERPRISE_PROJECT_TYPE_UID, PIIUtility.FormatForPIIScrub(eNTERPRISE_PROJECT_TYPE_NAME));
		workflowInstanceRow.WORKFLOW_ENGINE_VERSION = 1;
		workflowInstanceRow.AcceptChanges();
		workflowInstanceRow.SetAdded();
		CleanUpWorkflowInstanceData(projectGuid);
		if (TryGetWorkflowServicesDeploymentProvider(out var spwfDeploymentProvider))
		{
			FillWorkflowStatusTableFromXaml(spwfDeploymentProvider.GetDefinition(val.DefinitionId).Xaml, ref instanceDataSet, projectGuid);
			_context.Dal.Operational.Workflow.UpdateWorkflowStatusViaADONET(instanceDataSet);
			instanceDataSet.WorkflowStatus.AcceptChanges();
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("Microsoft.ProjectServer.ActivationProperties.ProjectId", projectGuid.ToString("D", CultureInfo.InvariantCulture));
		dictionary.Add("Microsoft.ProjectServer.ActivationProperties.CurrentStageId", string.Empty);
		dictionary.Add("Microsoft.ProjectServer.ActivationProperties.RequestedStageId", skipStage ? stageToSkipTo.ToString("D", CultureInfo.InvariantCulture) : string.Empty);
		if (TryGetWorkflowServicesInstanceProvider(out var spwfInstanceProvider))
		{
			Guid guid = CreateWorkflowWithRetry(spwfInstanceProvider, val, dictionary);
			_context.Error.SendTraceTag(1075230u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Successfully started a new workflow instance. ProjectUid: {0}, WorkflowInstanceUid: {1}, WorkflowDefinitionSubscriptionUid: {2}, EntepriseProjectTypeUid: {3}, EnterpriseProjectTypeName: {4} ", projectGuid, guid, wORKFLOW_ASSOCIATION_UID, eNTERPRISE_PROJECT_TYPE_UID, PIIUtility.FormatForPIIScrub(eNTERPRISE_PROJECT_TYPE_NAME));
			_context.Dal.Operational.Workflow.UpdateWorkflowStatusWithInstance(projectGuid, guid);
			workflowInstanceRow.WORKFLOW_INSTANCE_UID = guid;
			if (ShouldUseAdditionalWorkflowFields(_context))
			{
				WorkflowInstance instance = spwfInstanceProvider.GetInstance(guid);
				workflowInstanceRow.WORKFLOW_CREATED_DATE = instance.InstanceCreated;
				workflowInstanceRow.WORKFLOW_OWNER = _context.ResId;
				workflowInstanceRow.WORKFLOW_ERROR_RESPONSE_CODE = 202;
			}
			UpdateWorkflowStatus(instanceDataSet);
			return true;
		}
		if (EnableCSOMWorkflowImprovements)
		{
			return false;
		}
		return true;
	}

	private static string GetNextStepName(XElement collection)
	{
		if (collection != null)
		{
			XElement xElement = collection.Elements().WhereLocalName("FlowStep").FirstOrDefault();
			if (xElement != null)
			{
				return (string)xElement.Attributes().WhereLocalName("Name").FirstOrDefault();
			}
			XElement xElement2 = collection.Elements().WhereLocalName("Reference").FirstOrDefault();
			if (xElement2 != null)
			{
				return (string)xElement2;
			}
		}
		return null;
	}

	private void FillWorkflowStatusTableFromXaml(string xaml, ref WorkflowDataSet ds, Guid projUid)
	{
		XDocument xDocument = XDocument.Parse(xaml);
		var list = xDocument.Root.Descendants().WhereLocalName("FlowStep").Select(delegate(XElement e)
		{
			XElement xElement = e.Descendants().WhereLocalName("EnterProjectStage").FirstOrDefault();
			Guid stageId = Guid.Empty;
			if (xElement != null)
			{
				XAttribute xAttribute = xElement.Attributes().WhereLocalName("StageId").FirstOrDefault();
				stageId = ((xAttribute != null) ? ((Guid)xAttribute) : ((Guid)xElement.Descendants().WhereLocalName("EnterProjectStage.StageId").Descendants()
					.WhereLocalName("Literal")
					.First()));
			}
			return new
			{
				Step = e,
				StepName = (string)e.Attributes().WhereLocalName("Name").FirstOrDefault(),
				Stage = xElement,
				StageId = stageId
			};
		})
			.Distinct(s => s.StageId)
			.ToList();
		if (!list.Any())
		{
			string text = $"The xaml specified for project {projUid} doesn't contain any flow steps: {PIIUtility.FormatForPIIScrub(xaml)}";
			_context.Error.SendTraceTag(1865802u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, text);
			throw new ArgumentException(text, "xaml");
		}
		_context.Error.SendTraceTag(1865803u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Found {0} {1} elements", list.Count, "FlowStep");
		var dictionary = list.ToDictionary(s => s.StageId);
		if (dictionary.ContainsKey(Guid.Empty))
		{
			string text2 = $"The flow step {PIIUtility.FormatForPIIScrub(dictionary[Guid.Empty].StepName)} specified for project {projUid} doesn't contain any project stages: {PIIUtility.FormatForPIIScrub(xaml)}";
			_context.Error.SendTraceTag(1865804u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, text2);
			throw new ArgumentException(text2, "xaml");
		}
		var stepDictionary = list.Where(s => s.StepName != null).ToDictionary(s => s.StepName);
		var dictionary2 = list.ToDictionary(s => s.StageId, s =>
		{
			Guid[] array = new Guid[2]
			{
				Microsoft.Office.Project.Server.Library.Workflow.EndOfWorkflowStageUid,
				Microsoft.Office.Project.Server.Library.Workflow.EndOfWorkflowStageUid
			};
			XElement xElement = s.Step.Elements().WhereLocalName("FlowStep.Next").FirstOrDefault();
			if (xElement != null)
			{
				XElement xElement2 = xElement.Elements().WhereLocalName("FlowDecision").FirstOrDefault();
				if (xElement2 == null)
				{
					string nextStepName = GetNextStepName(xElement);
					if (nextStepName != null && stepDictionary.ContainsKey(nextStepName))
					{
						ref Guid reference = ref array[0];
						reference = stepDictionary[nextStepName].StageId;
					}
					ref Guid reference2 = ref array[1];
					reference2 = Guid.Empty;
				}
				else
				{
					string nextStepName2 = GetNextStepName(xElement2.Elements().WhereLocalName("FlowDecision.True").FirstOrDefault());
					if (nextStepName2 != null && stepDictionary.ContainsKey(nextStepName2))
					{
						ref Guid reference3 = ref array[0];
						reference3 = stepDictionary[nextStepName2].StageId;
					}
					string nextStepName3 = GetNextStepName(xElement2.Elements().WhereLocalName("FlowDecision.False").FirstOrDefault());
					if (nextStepName3 != null && stepDictionary.ContainsKey(nextStepName3))
					{
						ref Guid reference4 = ref array[1];
						reference4 = stepDictionary[nextStepName3].StageId;
					}
				}
			}
			return new
			{
				NextStage1 = array[0],
				NextStage2 = array[1]
			};
		});
		foreach (var item in list)
		{
			WorkflowDataSet.WorkflowStatusRow workflowStatusRow = ds.WorkflowStatus.NewWorkflowStatusRow();
			workflowStatusRow.WORKFLOW_INSTANCE_UID = Guid.Empty;
			workflowStatusRow.PROJ_UID = projUid;
			workflowStatusRow.STAGE_UID = item.StageId;
			if (ds.WorkflowStatus.Count == 0)
			{
				workflowStatusRow.STAGE_STATUS = 3;
				workflowStatusRow.STAGE_INFO = PSResourceManager.PSI.GetString("WORKFLOW_STATUS_WORKFLOW_INSTANCE_STARTING");
			}
			else
			{
				workflowStatusRow.STAGE_STATUS = 0;
			}
			workflowStatusRow.STAGE_ORDER = ds.WorkflowStatus.Count;
			workflowStatusRow.NEXT_STAGE1 = dictionary2[item.StageId].NextStage1;
			workflowStatusRow.NEXT_STAGE2 = dictionary2[item.StageId].NextStage2;
			ds.WorkflowStatus.AddWorkflowStatusRow(workflowStatusRow);
			_context.Error.SendTraceTag(1865805u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Added WorkflowStatusRow: PROJ_UID = {0}, STAGE_UID = {1}, NEXT_STAGE1 = {2}, NEXT_STAGE2 = {3}", workflowStatusRow.PROJ_UID, workflowStatusRow.STAGE_UID, workflowStatusRow.NEXT_STAGE1, workflowStatusRow.NEXT_STAGE2);
		}
		_context.Error.SendTraceTag(1865806u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Added {0} WorkflowStatusRow entries for {1} {2} elements", ds.WorkflowStatus.Rows.Count, list.Count, list.First().Step.Name.LocalName);
	}

	public bool CanRaiseEvent(Guid projUid, string eventName, Guid correlationId, out bool isWorkflow4, out Guid instanceUid)
	{
		isWorkflow4 = false;
		instanceUid = Guid.Empty;
		WorkflowDataSet workflowInstanceForProject = _context.Dal.Operational.Workflow.GetWorkflowInstanceForProject(projUid);
		if (workflowInstanceForProject.WorkflowInstance.Rows.Count == 0 || workflowInstanceForProject.WorkflowInstance[0].IsWORKFLOW_INSTANCE_UIDNull())
		{
			return false;
		}
		instanceUid = workflowInstanceForProject.WorkflowInstance[0].WORKFLOW_INSTANCE_UID;
		isWorkflow4 = IsWorkflow4Instance(workflowInstanceForProject.WorkflowInstance[0]);
		if (!isWorkflow4)
		{
			return CanRaiseLegacyEvent(instanceUid, eventName, correlationId);
		}
		return true;
	}

	private bool CanRaiseLegacyEvent(Guid instanceUid, string eventName, Guid correlationId)
	{
		return _context.Dal.Operational.Workflow.GetEventSubscriptionCount(instanceUid, eventName, correlationId) > 0;
	}

	public WorkflowDataSet ReadEnterpriseProjectTypeList()
	{
		_context.Error.SendTraceTag(880305762u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering ReadEnterpriseProjectTypeList");
		WorkflowDataSet workflowDataSet = new WorkflowDataSet();
		try
		{
			workflowDataSet = _context.Dal.Operational.Workflow.ReadWorkflowEnterpriseProjectTypes(PsSharePointUtils.GetWssLayoutsFolder(_context.Site));
			OverrideWssServerUrl(workflowDataSet);
			return workflowDataSet;
		}
		finally
		{
			_context.Error.SendTraceTag(880306038u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving ReadEnterpriseProjectTypeList");
		}
	}

	private void OverrideWssServerUrl(WorkflowDataSet workflowDataset)
	{
		if (workflowDataset == null || workflowDataset.EnterpriseProjectType.Rows.Count == 0)
		{
			return;
		}
		SharePointWrapper sharePointWrapper = new SharePointWrapper(_context);
		Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
		foreach (WorkflowDataSet.EnterpriseProjectTypeRow item in workflowDataset.EnterpriseProjectType)
		{
			if (!item.IsWSTS_SERVER_UIDNull())
			{
				Guid wSTS_SERVER_UID = item.WSTS_SERVER_UID;
				if (!dictionary.TryGetValue(wSTS_SERVER_UID, out var value))
				{
					value = sharePointWrapper.GetWssServerRootUrlFromWssServerUid(item.WSTS_SERVER_UID);
					dictionary.Add(wSTS_SERVER_UID, value);
				}
				item.WSS_SERVER_URL = SPUtility.ConcatUrls(value, item.IsWSS_SERVER_URLNull() ? string.Empty : item.WSS_SERVER_URL);
			}
		}
		workflowDataset.EnterpriseProjectType.AcceptChanges();
	}

	public WorkflowDataSet ReadEPTsByProjectUidList(Guid[] projectUids)
	{
		if (_context.Security.AccessCheckGlobalAnyOf(new Guid[2]
		{
			PSSecurityGlobalPermission.ManageWorkflow,
			PSSecurityGlobalPermission.ChangeWorkflow
		}))
		{
			_context.Error.SendTraceTag(16853013u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Medium, "ReadEPTsByProjectUidList: High-privileged user");
			return ReadEnterpriseProjectTypeList();
		}
		_context.Error.SendTraceTag(16853014u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Medium, "ReadEPTsByProjectUidList: Low-privileged user");
		HashSet<Guid> securityTrimmedProjectUIDs = GetSecurityWorkerObject().GetSecurityTrimmedProjectUIDs(projectUids, PSSecurityCategoryPermission.OpenProject);
		WorkflowDataSet workflowDataSet = _context.Dal.Operational.Workflow.ReadWorkflowEnterpriseProjectTypesByProjectUIDList(securityTrimmedProjectUIDs, PsSharePointUtils.GetWssLayoutsFolder(_context.Site));
		OverrideWssServerUrl(workflowDataSet);
		return workflowDataSet;
	}

	public WorkflowDataSet ReadWorkflowPhasesByProjectUidList(Guid[] projectUids)
	{
		if (_context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ManageWorkflow))
		{
			_context.Error.SendTraceTag(16853015u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Medium, "ReadWorkflowPhasesByProjectUidList: High-privileged user");
			return ReadWorkflowPhaseList();
		}
		_context.Error.SendTraceTag(16853016u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Medium, "ReadWorkflowPhasesByProjectUidList: Low-privileged user");
		HashSet<Guid> securityTrimmedProjectUIDs = GetSecurityWorkerObject().GetSecurityTrimmedProjectUIDs(projectUids, PSSecurityCategoryPermission.OpenProject);
		return _context.Dal.Operational.Workflow.ReadWorkflowPhasesByProjectUIDList(securityTrimmedProjectUIDs);
	}

	public WorkflowDataSet ReadWorkflowStagesByProjectUidList(Guid[] projectUids)
	{
		if (_context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ManageWorkflow))
		{
			_context.Error.SendTraceTag(16853017u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Medium, "ReadWorkflowStagesByProjectUidList: High-privileged user");
			return ReadWorkflowStageList();
		}
		_context.Error.SendTraceTag(16853018u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Medium, "ReadWorkflowStagesByProjectUidList: Low-privileged user");
		HashSet<Guid> securityTrimmedProjectUIDs = GetSecurityWorkerObject().GetSecurityTrimmedProjectUIDs(projectUids, PSSecurityCategoryPermission.OpenProject);
		return _context.Dal.Operational.Workflow.ReadWorkflowStagesByProjectUIDList(securityTrimmedProjectUIDs);
	}

	public string ReadEptForGridJson(JsGridSerializerArguments gridSerializerArgs, string filter)
	{
		gridSerializerArgs.GroupSchemeUid = Microsoft.Office.Project.Server.Library.Admin.GenericGroupSchemeUid;
		EptListQueryInfo eptListQueryInfo = new EptListQueryInfo(_context, this);
		gridSerializerArgs.PagingInfo = null;
		ProjectGridSerializerPopulator projectGridSerializerPopulator = new ProjectGridSerializerPopulator(eptListQueryInfo, null, gridSerializerArgs);
		projectGridSerializerPopulator.PopulateSerializer();
		GridSerializer serializer = projectGridSerializerPopulator.Serializer;
		serializer.GridColumns = eptListQueryInfo.GridColumns;
		return Serializer.Shared.SerializeToJson((object)serializer);
	}

	public WorkflowDataSet ReadEnterpriseProjectTypeListByDepartment(Guid? departmentUid)
	{
		_context.Error.SendTraceTag(880306226u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering ReadEnterpriseProjectTypeListByDepartment");
		WorkflowDataSet workflowDataSet = new WorkflowDataSet();
		try
		{
			workflowDataSet = _context.Dal.Operational.Workflow.ReadWorkflowEnterpriseProjectTypesByDepartment(departmentUid, PsSharePointUtils.GetWssLayoutsFolder(_context.Site));
			OverrideWssServerUrl(workflowDataSet);
			return workflowDataSet;
		}
		finally
		{
			_context.Error.SendTraceTag(880306228u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving ReadEnterpriseProjectTypeListByDepartment");
		}
	}

	public WorkflowDataSet ReadEnterpriseProjectType(Guid enterpriseProjectTypeUid)
	{
		_context.Error.SendTraceTag(880306229u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering ReadEnterpriseProjectType");
		WorkflowDataSet workflowDataSet = new WorkflowDataSet();
		try
		{
			workflowDataSet = _context.Dal.Operational.Workflow.ReadWorkflowEnterpriseProjectType(enterpriseProjectTypeUid, PsSharePointUtils.GetWssLayoutsFolder(_context.Site));
			OverrideWssServerUrl(workflowDataSet);
			return workflowDataSet;
		}
		finally
		{
			_context.Error.SendTraceTag(880306230u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving ReadEnterpriseProjectType");
		}
	}

	public void CreateEnterpriseProjectType(WorkflowDataSet workflowDS)
	{
		_context.Error.SendTraceTag(880306231u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering CreateEnterpriseProjectType");
		WorkflowDataSet existingDS = _context.Dal.Operational.Workflow.ReadWorkflowEnterpriseProjectTypes(PsSharePointUtils.GetWssLayoutsFolder(_context.Site));
		if (!ValidateWorkflowEnterpriseProjectTypes(workflowDS, existingDS, out var eptsToNotifyRdbAbout, bForAdd: true))
		{
			return;
		}
		try
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)252, (ProjectEntity)5);
			UpdateEnterpriseProjectType(workflowDS, useTransaction: true);
			TriggerEptSyncToReporting(eptsToNotifyRdbAbout);
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(880306232u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.EnterpriseProjectTypeCannotCreateEnterpriseProjectType);
		}
		finally
		{
			_context.Error.SendTraceTag(880306233u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving CreateEnterpriseProjectType");
		}
	}

	public WorkflowDataSet UpdateEnterpriseProjectType(WorkflowDataSet workflowDS)
	{
		_context.Error.SendTraceTag(880306273u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering UpdateEnterpriseProjectType");
		WorkflowDataSet existingDS = _context.Dal.Operational.Workflow.ReadWorkflowEnterpriseProjectTypes(PsSharePointUtils.GetWssLayoutsFolder(_context.Site));
		if (!ValidateWorkflowEnterpriseProjectTypes(workflowDS, existingDS, out var eptsToNotifyRdbAbout, bForAdd: false))
		{
			return workflowDS;
		}
		WorkflowDal workflow = _context.Dal.Operational.Workflow;
		try
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)252, (ProjectEntity)5);
			_context.Dal.BeginTransaction();
			UpdateEnterpriseProjectType(workflowDS, useTransaction: false);
			workflow.UpdateWorkflowInstanceWithEnterpriseProjectTypeName(workflowDS.EnterpriseProjectType[0].ENTERPRISE_PROJECT_TYPE_UID);
			_context.Dal.CommitTransaction();
			workflowDS.AcceptChanges();
			TriggerEptSyncToReporting(eptsToNotifyRdbAbout);
		}
		catch (Exception)
		{
			_context.Dal.RollbackTransaction();
			workflowDS.RejectChanges();
			_context.Error.AddGeneralErrorTag(880306274u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.EnterpriseProjectTypeCannotUpdateEnterpriseProjectType);
		}
		finally
		{
			_context.Error.SendTraceTag(880306275u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving UpdateEnterpriseProjectType");
		}
		return workflowDS;
	}

	internal void UpdateEnterpriseProjectType(WorkflowDataSet workflowDS, bool useTransaction)
	{
		SharePointWrapper spWrapper = new SharePointWrapper(_context);
		foreach (WorkflowDataSet.EnterpriseProjectTypeRow row in workflowDS.EnterpriseProjectType.Rows)
		{
			if (!row.RowState.Equals(DataRowState.Deleted) && !row.RowState.Equals(DataRowState.Unchanged) && !row.IsWSS_SERVER_URLNull())
			{
				string text = row.WSS_SERVER_URL ?? string.Empty;
				if (text.StartsWith("http://", ignoreCase: true, CultureInfo.InvariantCulture) || text.StartsWith("https://", ignoreCase: true, CultureInfo.InvariantCulture))
				{
					row.WSS_SERVER_URL = GetEnterpriseProjectTypeNormaliziedUrl(spWrapper, text);
				}
			}
		}
		_context.Dal.Operational.Workflow.UpdateEnterpriseProjectTypeViaADONET(workflowDS, useTransaction);
	}

	public void DeleteEnterpriseProjectTypes(Guid[] enterpriseProjectType)
	{
		_context.Error.SendTraceTag(880306276u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering DeleteEnterpriseProjectType");
		if (!ValidateEnterpriseProjectTypesForDelete(enterpriseProjectType))
		{
			return;
		}
		try
		{
			WorkflowDataSet workflowDataSet = _context.Dal.Operational.Workflow.ReadWorkflowEnterpriseProjectTypes(PsSharePointUtils.GetWssLayoutsFolder(_context.Site));
			List<Guid> list = new List<Guid>(enterpriseProjectType);
			list.Sort();
			DataView defaultView = workflowDataSet.EnterpriseProjectTypeDepartments.DefaultView;
			defaultView.Sort = "ENTERPRISE_PROJECT_TYPE_UID";
			DataView defaultView2 = workflowDataSet.EnterpriseProjectTypePDPs.DefaultView;
			defaultView2.Sort = "ENTERPRISE_PROJECT_TYPE_UID";
			foreach (WorkflowDataSet.EnterpriseProjectTypeRow item in workflowDataSet.EnterpriseProjectType)
			{
				if (list.BinarySearch(item.ENTERPRISE_PROJECT_TYPE_UID) >= 0)
				{
					DataRowView[] array = defaultView.FindRows(item.ENTERPRISE_PROJECT_TYPE_UID);
					DataRowView[] array2 = array;
					foreach (DataRowView dataRowView in array2)
					{
						dataRowView.Row.Delete();
					}
					array = defaultView2.FindRows(item.ENTERPRISE_PROJECT_TYPE_UID);
					DataRowView[] array3 = array;
					foreach (DataRowView dataRowView2 in array3)
					{
						dataRowView2.Row.Delete();
					}
					item.Delete();
				}
			}
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)252, (ProjectEntity)5);
			UpdateEnterpriseProjectType(workflowDataSet, useTransaction: true);
			Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
			foreach (Guid key in enterpriseProjectType)
			{
				dictionary.Add(key, value: false);
			}
			TriggerEptSyncToReporting(dictionary);
		}
		catch
		{
			_context.Error.AddGeneralErrorTag(880306277u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.EnterpriseProjectTypeCannotDeleteEnterpriseProjectType);
		}
		_context.Error.SendTraceTag(880306278u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving DeleteEnterpriseProjectType");
	}

	private bool ValidateWorkflowEnterpriseProjectTypes(WorkflowDataSet workflowDS, WorkflowDataSet existingDS, out Dictionary<Guid, bool> eptsToNotifyRdbAbout, bool bForAdd)
	{
		eptsToNotifyRdbAbout = null;
		if (workflowDS == null)
		{
			_context.Error.AddGeneralErrorTag(880306279u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowDataSet", PSErrorID.GeneralParameterCannotBeNull);
			return false;
		}
		if (workflowDS.EnterpriseProjectType == null || workflowDS.EnterpriseProjectTypeDepartments == null || workflowDS.EnterpriseProjectTypePDPs == null)
		{
			_context.Error.AddGeneralErrorTag(880306280u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowDataSet", PSErrorID.GeneralDataTableCannotBeNull);
			return false;
		}
		if (workflowDS.EnterpriseProjectType.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(880306281u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowDataSet", PSErrorID.GeneralDataTableCannotBeEmpty);
			return false;
		}
		try
		{
			workflowDS.EnforceConstraints = true;
		}
		catch (ConstraintException)
		{
			_context.Error.AddGeneralErrorTag(880306282u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowDataSet", PSErrorID.GeneralDatasetConstraints);
			return false;
		}
		if (workflowDS.EnterpriseProjectType.Count > 1)
		{
			_context.Error.AddGeneralErrorTag(880306283u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowDataSet", bForAdd ? PSErrorID.EnterpriseProjectTypeCannotCreateMultipleEnterpriseProjectTypes : PSErrorID.EnterpriseProjectTypeCannotUpdateMultipleEnterpriseProjectTypes);
			return false;
		}
		WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow = workflowDS.EnterpriseProjectType[0];
		if (bForAdd)
		{
			if (enterpriseProjectTypeRow.RowState != DataRowState.Added)
			{
				_context.Error.AddGeneralErrorTag(880306284u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowDataSet", PSErrorID.GeneralOnlyInsertsAllowed);
				return false;
			}
			if (existingDS.EnterpriseProjectType.FindByENTERPRISE_PROJECT_TYPE_UID(enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_UID) != null)
			{
				_context.Error.AddGeneralErrorTag(880306530u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowDataSet", PSErrorID.EnterpriseProjectTypeInvalidEnterpriseProjectTypeUid);
				return false;
			}
		}
		if (!bForAdd)
		{
			if (enterpriseProjectTypeRow.RowState != DataRowState.Modified && enterpriseProjectTypeRow.RowState != DataRowState.Unchanged)
			{
				_context.Error.AddGeneralErrorTag(880306531u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowDataSet", PSErrorID.GeneralOnlyUpdatesAllowed);
				return false;
			}
			if (existingDS.EnterpriseProjectType.FindByENTERPRISE_PROJECT_TYPE_UID(enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_UID) == null)
			{
				_context.Error.AddGeneralErrorTag(880306532u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowDataSet", PSErrorID.GeneralItemDoesNotExist);
				return false;
			}
		}
		if (enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_NAME.Trim().Length == 0)
		{
			_context.Error.AddRowErrorTag(880306533u, ULSCat.msoulscat_PS_PWAWorkflow, enterpriseProjectTypeRow, "ENTERPRISE_PROJECT_TYPE_NAME", PSErrorID.GeneralNameCannotBeBlank);
		}
		if (enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_NAME.Length > 255)
		{
			_context.Error.AddRowErrorTag(880306534u, ULSCat.msoulscat_PS_PWAWorkflow, enterpriseProjectTypeRow, "ENTERPRISE_PROJECT_TYPE_NAME", PSErrorID.GeneralNameTooLong);
		}
		if (!enterpriseProjectTypeRow.IsENTERPRISE_PROJECT_TYPE_DESCRIPTIONNull() && enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_DESCRIPTION.Length > 512)
		{
			_context.Error.AddRowErrorTag(880306552u, ULSCat.msoulscat_PS_PWAWorkflow, enterpriseProjectTypeRow, "ENTERPRISE_PROJECT_TYPE_DESCRIPTION", PSErrorID.GeneralDescTooLong);
		}
		if (!_context.Dal.Operational.Workflow.CheckDuplicateEnterpriseProjectTypeName(enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_UID, enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_NAME))
		{
			_context.Error.AddRowErrorTag(880306553u, ULSCat.msoulscat_PS_PWAWorkflow, enterpriseProjectTypeRow, "ENTERPRISE_PROJECT_TYPE_NAME", PSErrorID.GeneralDuplicatedNames);
		}
		Admin admin = new Admin(_context);
		WebAdminDataSet webAdminDataSet;
		try
		{
			webAdminDataSet = admin.ReadServerConfigSettings();
			if (webAdminDataSet.WebAdmin.Count == 0)
			{
				_context.Error.AddGeneralErrorTag(880307317u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.EnterpriseProjectTypeCannotReadWssSettings);
				_context.Error.SendTraceTag(880307558u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Monitorable, "Cannot read WSS settings");
				return false;
			}
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(880307559u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.EnterpriseProjectTypeCannotReadWssSettings);
			_context.Error.SendTraceTag(880307560u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Monitorable, "Cannot read WSS settings");
			return false;
		}
		ValidateEnterpriseProjectTypeProjectId(enterpriseProjectTypeRow);
		ValidateEnterpriseProjectTypeSiteWorkflow(enterpriseProjectTypeRow, bForAdd);
		ValidateEnterpriseProjectTypesPDPs(workflowDS);
		ValidateEnterpriseProjectTypesProjectPlan(enterpriseProjectTypeRow);
		ValidateEnterpriseProjectTypesDepartments(workflowDS, bForAdd);
		int templateLCID = webAdminDataSet.WebAdmin[0].WADMIN_STS_TEMPLATE_LCID;
		if (workflowDS.EnterpriseProjectType.HasColumn("AUTO_CREATE_SUBWEBS"))
		{
			ValidateEnterpriseProjectTypesProjectSiteSettings(enterpriseProjectTypeRow);
			if (!enterpriseProjectTypeRow.IsWSS_DEFAULT_LANGUAGENull())
			{
				templateLCID = enterpriseProjectTypeRow.WSS_DEFAULT_LANGUAGE;
			}
		}
		ValidateEnterpriseProjectTypeWorkspaceTemplate(enterpriseProjectTypeRow, templateLCID);
		if (!enterpriseProjectTypeRow.IsENTERPRISE_PROJECT_TYPE_IMAGE_URLNull())
		{
			ValidateImageUri(enterpriseProjectTypeRow);
		}
		if (!bForAdd)
		{
			WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow2 = existingDS.EnterpriseProjectType.FindByENTERPRISE_PROJECT_TYPE_UID(enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_UID);
			if (enterpriseProjectTypeRow2.IS_DEFAULT_PROJECT_TYPE && !enterpriseProjectTypeRow.IS_DEFAULT_PROJECT_TYPE)
			{
				_context.Error.AddRowErrorTag(880307250u, ULSCat.msoulscat_PS_PWAWorkflow, enterpriseProjectTypeRow, "IS_DEFAULT_PROJECT_TYPE", PSErrorID.EnterpriseProjectTypeCannotChangeDefault);
			}
		}
		if (!_context.Error.HasErrors)
		{
			eptsToNotifyRdbAbout = new Dictionary<Guid, bool>();
			foreach (WorkflowDataSet.EnterpriseProjectTypeRow item in workflowDS.EnterpriseProjectType)
			{
				if (item.RowState == DataRowState.Modified || item.RowState == DataRowState.Added)
				{
					eptsToNotifyRdbAbout.Add(item.ENTERPRISE_PROJECT_TYPE_UID, value: true);
				}
				else if (item.RowState == DataRowState.Deleted)
				{
					eptsToNotifyRdbAbout.Add((Guid)item[workflowDS.EnterpriseProjectType.ENTERPRISE_PROJECT_TYPE_UIDColumn, DataRowVersion.Original], value: false);
				}
			}
			FixupTheOrderAndDefault(workflowDS, existingDS, ref eptsToNotifyRdbAbout, bForAdd);
			return true;
		}
		return false;
	}

	private void ValidateImageUri(WorkflowDataSet.EnterpriseProjectTypeRow projectTypeRow)
	{
		switch (PSUtility.ValidateHttpUri(projectTypeRow.ENTERPRISE_PROJECT_TYPE_IMAGE_URL, _context.Site.Url))
		{
		case HttpUriValidationResult.NotHttpBased:
			_context.Error.AddRowErrorTag(880307001u, ULSCat.msoulscat_PS_PWAWorkflow, projectTypeRow, "ENTERPRISE_PROJECT_TYPE_IMAGE_URL", PSErrorID.EnterpriseProjectTypeUriRequiresHttp);
			break;
		default:
			_context.Error.AddRowErrorTag(880307248u, ULSCat.msoulscat_PS_PWAWorkflow, projectTypeRow, "ENTERPRISE_PROJECT_TYPE_IMAGE_URL", PSErrorID.EnterpriseProjectTypeInvalidUri);
			break;
		case HttpUriValidationResult.Valid:
			break;
		}
	}

	private void ValidateEnterpriseProjectTypeProjectId(WorkflowDataSet.EnterpriseProjectTypeRow projectTypeRow)
	{
		if (!projectTypeRow.IsPROJ_IDENTIFIER_PREFIXNull() && projectTypeRow.PROJ_IDENTIFIER_PREFIX.Length > 10)
		{
			_context.Error.AddRowErrorTag(8460419u, ULSCat.msoulscat_PS_PWAWorkflow, projectTypeRow, "PROJ_IDENTIFIER_PREFIX", PSErrorID.EnterpriseProjectTypeInvalidProjIdPrefix);
		}
		if (!projectTypeRow.IsPROJ_IDENTIFIER_POSTFIXNull() && projectTypeRow.PROJ_IDENTIFIER_POSTFIX.Length > 10)
		{
			_context.Error.AddRowErrorTag(8460420u, ULSCat.msoulscat_PS_PWAWorkflow, projectTypeRow, "PROJ_IDENTIFIER_POSTFIX", PSErrorID.EnterpriseProjectTypeInvalidProjIdPostfix);
		}
		if (projectTypeRow.PROJ_IDENTIFIER_SEED < 0 || projectTypeRow.PROJ_IDENTIFIER_SEED > 999999999)
		{
			_context.Error.AddRowErrorTag(8460421u, ULSCat.msoulscat_PS_PWAWorkflow, projectTypeRow, "PROJ_IDENTIFIER_SEED", PSErrorID.EnterpriseProjectTypeInvalidProjIdSeed);
		}
		if (projectTypeRow.PROJ_IDENTIFIER_MINDIGIT < 1 || projectTypeRow.PROJ_IDENTIFIER_MINDIGIT > 9)
		{
			_context.Error.AddRowErrorTag(8460422u, ULSCat.msoulscat_PS_PWAWorkflow, projectTypeRow, "PROJ_IDENTIFIER_MINDIGIT", PSErrorID.EnterpriseProjectTypeInvalidProjIdMindigit);
		}
	}

	private void ValidateEnterpriseProjectTypeSiteWorkflow(WorkflowDataSet.EnterpriseProjectTypeRow projectTypeRow, bool bForAdd)
	{
		if (projectTypeRow.IsWORKFLOW_ASSOCIATION_UIDNull())
		{
			projectTypeRow.SetWORKFLOW_ASSOCIATION_NAMENull();
			return;
		}
		if (projectTypeRow.WORKFLOW_ASSOCIATION_UID.Equals(Guid.Empty))
		{
			projectTypeRow.SetWORKFLOW_ASSOCIATION_UIDNull();
			projectTypeRow.SetWORKFLOW_ASSOCIATION_NAMENull();
			return;
		}
		WorkflowDataSet workflowDataSet = ReadWorkflows();
		foreach (WorkflowDataSet.WorkflowAssociationRow item in workflowDataSet.WorkflowAssociation)
		{
			if (projectTypeRow.WORKFLOW_ASSOCIATION_UID == item.WORKFLOW_ASSOCIATION_UID)
			{
				projectTypeRow.WORKFLOW_ASSOCIATION_NAME = item.WORKFLOW_ASSOCIATION_NAME;
				return;
			}
		}
		_context.Error.AddRowErrorTag(880307251u, ULSCat.msoulscat_PS_PWAWorkflow, projectTypeRow, "WORKFLOW_ASSOCIATION_UID", PSErrorID.EnterpriseProjectTypeInvalidWorkflowAssociationUid);
	}

	private void ValidateEnterpriseProjectTypesPDPs(WorkflowDataSet dsWorkflow)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow = dsWorkflow.EnterpriseProjectType[0];
		List<PDPInfo> PDPList = new List<PDPInfo>();
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			LookupUniqueIdsForAllPdps(out PDPList);
		});
		bool flag = false;
		bool flag2 = !enterpriseProjectTypeRow.IsWORKFLOW_ASSOCIATION_UIDNull();
		bool iS_MANAGED_PROJECT = enterpriseProjectTypeRow.IS_MANAGED_PROJECT;
		bool flag3 = false;
		foreach (WorkflowDataSet.EnterpriseProjectTypePDPsRow enterpriseProjectTypePDP in dsWorkflow.EnterpriseProjectTypePDPs)
		{
			if (enterpriseProjectTypePDP.RowState == DataRowState.Deleted)
			{
				continue;
			}
			int num = PDPList.BinarySearch(new PDPInfo
			{
				Uid = enterpriseProjectTypePDP.PDP_UID
			});
			if (num < 0)
			{
				_context.Error.AddRowErrorTag(880307297u, ULSCat.msoulscat_PS_PWAWorkflow, enterpriseProjectTypePDP, "PDP_UID", PSErrorID.WorkflowInvalidPDPUid);
				continue;
			}
			if (PDPList[num].PageType == 3)
			{
				_context.Error.AddRowErrorTag(963868267u, ULSCat.msoulscat_PS_PWAWorkflow, enterpriseProjectTypePDP, "PDP_UID", PSErrorID.EnterpriseProjectTypeWorkflowStatusPDPNotAllowed);
				continue;
			}
			enterpriseProjectTypePDP.PDP_NAME = PDPList[num].Name;
			enterpriseProjectTypePDP.PDP_ID = PDPList[num].ID;
			if (enterpriseProjectTypePDP.IS_CREATE_PDP)
			{
				if (flag)
				{
					_context.Error.AddRowErrorTag(880307309u, ULSCat.msoulscat_PS_PWAWorkflow, enterpriseProjectTypePDP, "PDP_UID", PSErrorID.EnterpriseProjectTypeOnlyOneCreatePDPAllowed);
				}
				else
				{
					flag = true;
				}
				if (PDPList[num].PageType != 2)
				{
					_context.Error.AddRowErrorTag(895642742u, ULSCat.msoulscat_PS_PWAWorkflow, enterpriseProjectTypePDP, "PDP_UID", PSErrorID.EnterpriseProjectTypeInvalidCreatePDPUid);
				}
			}
			else if (flag2)
			{
				_context.Error.AddRowErrorTag(880307310u, ULSCat.msoulscat_PS_PWAWorkflow, enterpriseProjectTypePDP, "PDP_UID", PSErrorID.EnterpriseProjectTypeHasWorkflowOnlyCreatePDPAllowed);
			}
			else
			{
				flag3 = true;
			}
		}
		if (!flag)
		{
			_context.Error.AddGeneralErrorTag(880307313u, ULSCat.msoulscat_PS_PWAWorkflow, "EnterpriseProjectTypePDPs", PSErrorID.EnterpriseProjectTypeCreatePDPIsRequired);
		}
		if (!flag2 && iS_MANAGED_PROJECT && !flag3)
		{
			_context.Error.AddGeneralErrorTag(942897515u, ULSCat.msoulscat_PS_PWAWorkflow, "EnterpriseProjectTypePDPs", PSErrorID.EnterpriseProjectTypeAtLeastOnePDPIsRequired);
		}
	}

	private void ValidateEnterpriseProjectTypesProjectPlan(WorkflowDataSet.EnterpriseProjectTypeRow projectTypeRow)
	{
		if (projectTypeRow.IsENTERPRISE_PROJECT_PLAN_TEMPLATE_UIDNull())
		{
			return;
		}
		if (projectTypeRow.IS_DEFAULT_PROJECT_TYPE)
		{
			projectTypeRow.SetENTERPRISE_PROJECT_PLAN_TEMPLATE_UIDNull();
			return;
		}
		if (projectTypeRow.ENTERPRISE_PROJECT_PLAN_TEMPLATE_UID.Equals(Guid.Empty))
		{
			projectTypeRow.SetENTERPRISE_PROJECT_PLAN_TEMPLATE_UIDNull();
			return;
		}
		ProjectDal projectDal = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetProjectDal(_context, DataStoreEnum.WorkingStore);
		ProjectDataSet projectDataSet = new ProjectDataSet();
		projectDataSet = ((!UseTaskListSyncFlagForProjectDatabaseUpgrade.IsInstalled(_context.Dal) || KillSwitch.ProjectNeedsTaskSyncKillSwitch_IsActivated) ? projectDal.GetBasicProjectInfo_Obsolete(projectTypeRow.ENTERPRISE_PROJECT_PLAN_TEMPLATE_UID, string.Empty, 1) : projectDal.GetBasicProjectInfo(projectTypeRow.ENTERPRISE_PROJECT_PLAN_TEMPLATE_UID, string.Empty, 1));
		if (projectDataSet.Project.FindByPROJ_UID(projectTypeRow.ENTERPRISE_PROJECT_PLAN_TEMPLATE_UID) == null)
		{
			_context.Error.AddRowErrorTag(880307316u, ULSCat.msoulscat_PS_PWAWorkflow, projectTypeRow, "ENTERPRISE_PROJECT_PLAN_TEMPLATE_UID", PSErrorID.EnterpriseProjectTypeInvalidProjectPlanTemplateUid);
		}
	}

	private void ValidateEnterpriseProjectTypeWorkspaceTemplate(WorkflowDataSet.EnterpriseProjectTypeRow projectTypeRow, int templateLCID)
	{
		Admin admin = new Admin(_context);
		try
		{
			DataSet dataSet = admin.ReadWssInstalledLanguagesAndWebTempalates();
			DataView defaultView = dataSet.Tables["WebTemplates"].DefaultView;
			defaultView.RowFilter = "LanguageId='" + templateLCID + "'";
			foreach (DataRowView item in defaultView)
			{
				if (string.Compare(projectTypeRow.ENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME, System.Convert.ToString(item["TemplateName"]), StringComparison.OrdinalIgnoreCase) == 0)
				{
					return;
				}
			}
		}
		catch (Exception)
		{
			_context.Error.AddGeneralErrorTag(880307561u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.EnterpriseProjectTypeCannotReadWssLanguagesAndTemplates);
			_context.Error.SendTraceTag(880307562u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Monitorable, "Cannot read WSS installed languages and web templates");
			return;
		}
		_context.Error.AddRowErrorTag(880307829u, ULSCat.msoulscat_PS_PWAWorkflow, projectTypeRow, "ENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME", PSErrorID.EnterpriseProjectTypeInvalidWorkspaceTemplateName);
	}

	private void ValidateEnterpriseProjectTypesDepartments(WorkflowDataSet workflowDS, bool bForAdd)
	{
		if (workflowDS.EnterpriseProjectTypeDepartments == null || workflowDS.EnterpriseProjectTypeDepartments.Count == 0)
		{
			return;
		}
		WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow = workflowDS.EnterpriseProjectType[0];
		if (enterpriseProjectTypeRow.IS_DEFAULT_PROJECT_TYPE)
		{
			while (workflowDS.EnterpriseProjectTypeDepartments.DefaultView.Count > 0)
			{
				workflowDS.EnterpriseProjectTypeDepartments.DefaultView[0].Delete();
			}
			return;
		}
		LookupTable lookupTable = new LookupTable(_context);
		LookupTableDataSet lookupTableDataSet = lookupTable.ReadLookupTablesByUids(new Guid[1] { LookupTables.DEPARTMENTS_LT_UID }, autoCheckOut: false, _context.LCID);
		foreach (WorkflowDataSet.EnterpriseProjectTypeDepartmentsRow enterpriseProjectTypeDepartment in workflowDS.EnterpriseProjectTypeDepartments)
		{
			if (enterpriseProjectTypeDepartment.RowState != DataRowState.Deleted)
			{
				if (bForAdd && enterpriseProjectTypeDepartment.RowState != DataRowState.Added)
				{
					_context.Error.AddRowErrorTag(880308022u, ULSCat.msoulscat_PS_PWAWorkflow, enterpriseProjectTypeDepartment, "DEPARTMENT_UID", PSErrorID.GeneralOnlyInsertsAllowed);
				}
				if (lookupTableDataSet.LookupTableTrees.FindByLT_STRUCT_UID(enterpriseProjectTypeDepartment.DEPARTMENT_UID) == null)
				{
					_context.Error.AddRowErrorTag(880308024u, ULSCat.msoulscat_PS_PWAWorkflow, enterpriseProjectTypeDepartment, "DEPARTMENT_UID", PSErrorID.EnterpriseProjectTypeInvalidDepartmentUid);
				}
			}
		}
	}

	private void CopyAdminSettingsIntoEPTInfo(WorkflowDataSet.EnterpriseProjectTypeRow projectTypeRow, WebAdminDataSet.WebAdminRow rowAdmin)
	{
		projectTypeRow.WSTS_SERVER_UID = rowAdmin.WADMIN_CURRENT_STS_SERVER_UID;
		if (!rowAdmin.IsWADMIN_DEFAULT_SITE_COLLECTIONNull())
		{
			projectTypeRow.WSS_SERVER_URL = rowAdmin.WADMIN_DEFAULT_SITE_COLLECTION;
		}
		projectTypeRow.AUTO_CREATE_SUBWEBS = rowAdmin.WADMIN_AUTO_CREATE_SUBWEBS;
		if (!rowAdmin.IsWADMIN_STS_TEMPLATE_LCIDNull())
		{
			projectTypeRow.WSS_DEFAULT_LANGUAGE = rowAdmin.WADMIN_STS_TEMPLATE_LCID;
		}
		if (projectTypeRow.IsIS_MANAGED_PROJECTNull())
		{
			if (!rowAdmin.IsWADMIN_USER_SYNC_SETTINGNull())
			{
				if ((!projectTypeRow.IS_MANAGED_PROJECT && PSPermissionSynchronizer.ComparePSPermissionSyncSettings((Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings)rowAdmin.WADMIN_USER_SYNC_SETTING, Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings.DisableVisbilityProjects)) || (projectTypeRow.IS_MANAGED_PROJECT && PSPermissionSynchronizer.ComparePSPermissionSyncSettings((Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings)rowAdmin.WADMIN_USER_SYNC_SETTING, Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings.DisablePWS)))
				{
					projectTypeRow.SYNC_USERS_TO_PROJECT_SITE = false;
				}
				else
				{
					projectTypeRow.SYNC_USERS_TO_PROJECT_SITE = true;
				}
			}
			else
			{
				projectTypeRow.SYNC_USERS_TO_PROJECT_SITE = false;
			}
			if (projectTypeRow.IS_MANAGED_PROJECT)
			{
				projectTypeRow.SYNC_TASKS_TO_TASKLIST = !rowAdmin.IsWADMIN_SYNC_TASKS_TO_TASKLISTNull() && rowAdmin.WADMIN_SYNC_TASKS_TO_TASKLIST != 0;
			}
			else
			{
				projectTypeRow.SYNC_TASKS_TO_TASKLIST = true;
			}
		}
		else
		{
			projectTypeRow.SYNC_USERS_TO_PROJECT_SITE = false;
			projectTypeRow.SYNC_TASKS_TO_TASKLIST = false;
		}
	}

	private void ValidateEnterpriseProjectTypesProjectSiteSettings(WorkflowDataSet.EnterpriseProjectTypeRow projectTypeRow)
	{
		if (!projectTypeRow.IsAUTO_CREATE_SUBWEBSNull() && !Enum.IsDefined(typeof(EnterpriseProjectTypeSiteCreationOptions), projectTypeRow.AUTO_CREATE_SUBWEBS))
		{
			_context.Error.AddRowErrorTag(22378631u, ULSCat.msoulscat_PS_PWAWorkflow, projectTypeRow, PSErrorID.GeneralInvalidColumnValue, "AUTO_CREATE_SUBWEBS");
			return;
		}
		string text = string.Empty;
		SharePointWrapper sharePointWrapper = new SharePointWrapper(_context);
		if (!projectTypeRow.IsWSS_SERVER_URLNull() && ValidateLocationUrl(projectTypeRow))
		{
			text = projectTypeRow.WSS_SERVER_URL;
			projectTypeRow.WSS_SERVER_URL = GetEnterpriseProjectTypeNormaliziedUrl(sharePointWrapper, text);
		}
		if (_context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint && !projectTypeRow.IsSYNC_USERS_TO_PROJECT_SITENull() && projectTypeRow.SYNC_USERS_TO_PROJECT_SITE)
		{
			_context.Error.AddRowErrorTag(22378632u, ULSCat.msoulscat_PS_PWAWorkflow, projectTypeRow, PSErrorID.GeneralInvalidColumnValue, "SYNC_USERS_TO_PROJECT_SITE");
		}
		else if (string.IsNullOrEmpty(text))
		{
			projectTypeRow.SetWSS_DEFAULT_LANGUAGENull();
		}
		else if (projectTypeRow.IsWSS_DEFAULT_LANGUAGENull() || !sharePointWrapper.EnsureWebTemplateLCID(text, projectTypeRow.WSS_DEFAULT_LANGUAGE))
		{
			projectTypeRow.WSS_DEFAULT_LANGUAGE = sharePointWrapper.GetFirstAvailableLCIDForWeb(text);
		}
	}

	private string GetEnterpriseProjectTypeNormaliziedUrl(SharePointWrapper spWrapper, string WSSServerUrlFieldValue)
	{
		if (Uri.TryCreate(WSSServerUrlFieldValue, UriKind.RelativeOrAbsolute, out var _))
		{
			string wssServerRootUrlFromUriObject = spWrapper.GetWssServerRootUrlFromUriObject(new Uri(WSSServerUrlFieldValue));
			if (WSSServerUrlFieldValue.Length <= wssServerRootUrlFromUriObject.Length + 1)
			{
				return string.Empty;
			}
			return WSSServerUrlFieldValue.Substring(wssServerRootUrlFromUriObject.Length + 1);
		}
		return WSSServerUrlFieldValue;
	}

	private bool ValidateLocationUrl(WorkflowDataSet.EnterpriseProjectTypeRow projectTypeRow)
	{
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected O, but got Unknown
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected O, but got Unknown
		object obj = ((projectTypeRow.RowState == DataRowState.Added) ? null : projectTypeRow["WSS_SERVER_URL", DataRowVersion.Original]);
		string wSS_SERVER_URL = projectTypeRow.WSS_SERVER_URL;
		if (obj != null && obj != DBNull.Value && wSS_SERVER_URL.Equals((string)obj, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (PSUtility.ValidateHttpUri(wSS_SERVER_URL, string.Empty) != HttpUriValidationResult.Valid)
		{
			_context.Error.AddRowErrorTag(22378633u, ULSCat.msoulscat_PS_PWAWorkflow, projectTypeRow, PSErrorID.EnterpriseProjectTypeProjectSiteLocationInvalidURL);
			return false;
		}
		SharePointWrapper sharePointWrapper = new SharePointWrapper(_context);
		Guid siteCollectionGuidFromUrl = sharePointWrapper.GetSiteCollectionGuidFromUrl(wSS_SERVER_URL);
		if (siteCollectionGuidFromUrl == Guid.Empty)
		{
			_context.Error.AddRowErrorTag(22378634u, ULSCat.msoulscat_PS_PWAWorkflow, projectTypeRow, PSErrorID.EnterpriseProjectTypeProjectSiteLocationInvalidURL);
			return false;
		}
		projectTypeRow.WSTS_SERVER_UID = siteCollectionGuidFromUrl;
		if (siteCollectionGuidFromUrl != _context.Site.ID)
		{
			if (_context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint)
			{
				_context.Error.AddGeneralErrorTag(22378635u, ULSCat.msoulscat_PS_PWAWorkflow, "The specified workspace url is not in the site collection associated with this instance of project server.  This is required by the current permission mode.", PSErrorID.WSSWorkspaceUrlIsNotUnderPrimaryCollection, wSS_SERVER_URL);
				return false;
			}
			SPSite val = new SPSite(wSS_SERVER_URL);
			try
			{
				bool flag = false;
				try
				{
					SuppressAccessDeniedRedirectInScope val2 = new SuppressAccessDeniedRedirectInScope();
					try
					{
						flag = val.UserIsSiteAdminInSystem;
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				catch (UnauthorizedAccessException)
				{
					_context.Error.AddRowErrorTag(22378636u, ULSCat.msoulscat_PS_PWAWorkflow, projectTypeRow, PSErrorID.EnterpriseProjectTypeProjectSiteLocationInvalidURL);
					return false;
				}
				if (!flag)
				{
					_context.Error.AddRowErrorTag(22378637u, ULSCat.msoulscat_PS_PWAWorkflow, projectTypeRow, PSErrorID.EnterpriseProjectTypeProjectSiteLocationInvalidURL);
					return false;
				}
				if (!(((SPPersistedObject)val.WebApplication).Id == ((SPPersistedObject)_context.Site.WebApplication).Id))
				{
					_context.Error.AddRowErrorTag(22896981u, ULSCat.msoulscat_PS_PWAWorkflow, projectTypeRow, PSErrorID.EnterpriseProjectTypeProjectSiteLocationInvalidURL);
					return false;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return true;
	}

	private static void FixupTheOrderAndDefault(WorkflowDataSet dsNew, WorkflowDataSet dsExisting, ref Dictionary<Guid, bool> eptsToNotifyRdbAbout, bool bForAdd)
	{
		Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>(dsExisting.EnterpriseProjectType.Count);
		List<GroupOrder> list = new List<GroupOrder>(dsExisting.EnterpriseProjectType.Count);
		foreach (WorkflowDataSet.EnterpriseProjectTypeRow item in dsExisting.EnterpriseProjectType)
		{
			list.Add(new GroupOrder(item.ENTERPRISE_PROJECT_TYPE_ORDER, item.ENTERPRISE_PROJECT_TYPE_UID));
		}
		WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow2 = dsNew.EnterpriseProjectType[0];
		int eNTERPRISE_PROJECT_TYPE_ORDER = enterpriseProjectTypeRow2.ENTERPRISE_PROJECT_TYPE_ORDER;
		list.Sort();
		GroupOrder.BreakupTheList(list);
		int num = list.BinarySearch(new GroupOrder(eNTERPRISE_PROJECT_TYPE_ORDER, PSUtility.NewSequentialUid()));
		bool flag = false;
		Guid guid = Guid.Empty;
		if (num >= 0)
		{
			guid = list[num].Uid;
			flag = true;
		}
		object obj = DBNull.Value;
		if (enterpriseProjectTypeRow2.RowState == DataRowState.Modified)
		{
			obj = enterpriseProjectTypeRow2[dsNew.EnterpriseProjectType.ENTERPRISE_PROJECT_TYPE_ORDERColumn, DataRowVersion.Original];
		}
		bool flag2 = true;
		if (!(obj is DBNull))
		{
			int num2 = System.Convert.ToInt32(obj, CultureInfo.InvariantCulture);
			flag2 = num2 != enterpriseProjectTypeRow2.ENTERPRISE_PROJECT_TYPE_ORDER;
		}
		if (guid != enterpriseProjectTypeRow2.ENTERPRISE_PROJECT_TYPE_UID || flag2)
		{
			if (bForAdd)
			{
				if (flag)
				{
					list.Insert(num, new GroupOrder(eNTERPRISE_PROJECT_TYPE_ORDER, enterpriseProjectTypeRow2.ENTERPRISE_PROJECT_TYPE_UID));
					if (list[num + 1].Order == eNTERPRISE_PROJECT_TYPE_ORDER)
					{
						list[num + 1].Order++;
					}
				}
				else
				{
					list.Add(new GroupOrder(eNTERPRISE_PROJECT_TYPE_ORDER, enterpriseProjectTypeRow2.ENTERPRISE_PROJECT_TYPE_UID));
				}
				GroupOrder.BreakupTheList(list);
			}
			else
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (!(list[i].Uid == enterpriseProjectTypeRow2.ENTERPRISE_PROJECT_TYPE_UID))
					{
						continue;
					}
					if (num > 0)
					{
						if (num < i)
						{
							list.Insert(num, new GroupOrder(eNTERPRISE_PROJECT_TYPE_ORDER, enterpriseProjectTypeRow2.ENTERPRISE_PROJECT_TYPE_UID));
							list.RemoveAt(i + 1);
						}
						else
						{
							list.Insert(num, new GroupOrder(eNTERPRISE_PROJECT_TYPE_ORDER, enterpriseProjectTypeRow2.ENTERPRISE_PROJECT_TYPE_UID));
							list.RemoveAt(i);
						}
						if (num < list.Count - 1 && list[num + 1].Order == eNTERPRISE_PROJECT_TYPE_ORDER && num != i - 1)
						{
							list[num + 1].Order++;
						}
					}
					else
					{
						list[i].Order = eNTERPRISE_PROJECT_TYPE_ORDER;
						list.Sort();
					}
					break;
				}
				GroupOrder.BreakupTheList(list);
			}
		}
		foreach (GroupOrder item2 in list)
		{
			dictionary.Add(item2.Uid, item2.Order);
		}
		foreach (WorkflowDataSet.EnterpriseProjectTypeRow item3 in dsExisting.EnterpriseProjectType)
		{
			if (item3.ENTERPRISE_PROJECT_TYPE_UID != enterpriseProjectTypeRow2.ENTERPRISE_PROJECT_TYPE_UID)
			{
				dsNew.EnterpriseProjectType.ImportRow(item3);
			}
		}
		foreach (WorkflowDataSet.EnterpriseProjectTypeRow item4 in dsNew.EnterpriseProjectType)
		{
			if (dictionary.TryGetValue(item4.ENTERPRISE_PROJECT_TYPE_UID, out var value) && item4.ENTERPRISE_PROJECT_TYPE_ORDER != value)
			{
				item4.ENTERPRISE_PROJECT_TYPE_ORDER = value;
			}
			if (enterpriseProjectTypeRow2.IS_DEFAULT_PROJECT_TYPE && item4.IS_DEFAULT_PROJECT_TYPE && enterpriseProjectTypeRow2.ENTERPRISE_PROJECT_TYPE_UID != item4.ENTERPRISE_PROJECT_TYPE_UID)
			{
				if (!eptsToNotifyRdbAbout.ContainsKey(item4.ENTERPRISE_PROJECT_TYPE_UID))
				{
					eptsToNotifyRdbAbout.Add(item4.ENTERPRISE_PROJECT_TYPE_UID, value: true);
				}
				item4.IS_DEFAULT_PROJECT_TYPE = false;
			}
		}
	}

	private bool ValidateEnterpriseProjectTypesForDelete(Guid[] enterpriseProjectTypes)
	{
		WorkflowDataSet workflowDataSet = ReadEnterpriseProjectTypeList();
		foreach (Guid guid in enterpriseProjectTypes)
		{
			WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow = workflowDataSet.EnterpriseProjectType.FindByENTERPRISE_PROJECT_TYPE_UID(guid);
			if (enterpriseProjectTypeRow == null)
			{
				_context.Error.AddGeneralErrorTag(880308074u, ULSCat.msoulscat_PS_PWAWorkflow, "EnterpriseProjectType", PSErrorID.GeneralItemDoesNotExist);
				continue;
			}
			if (enterpriseProjectTypeRow.IS_DEFAULT_PROJECT_TYPE)
			{
				_context.Error.AddRowErrorTag(880308075u, ULSCat.msoulscat_PS_PWAWorkflow, enterpriseProjectTypeRow, PSErrorID.EnterpriseProjectTypeCannotDeleteDefault, enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_NAME);
			}
			if (!_context.Dal.Operational.Workflow.CheckEnterpriseProjectTypeHasProjects(guid))
			{
				_context.Error.AddRowErrorTag(880308792u, ULSCat.msoulscat_PS_PWAWorkflow, enterpriseProjectTypeRow, PSErrorID.EnterpriseProjectTypeHasProjectsCannotDelete, enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_NAME);
			}
		}
		return !_context.Error.HasErrors;
	}

	public void QueueUpdateProjectWorkflows(WorkflowDataSet dsWorkflow)
	{
		_context.Error.SendTraceTag(930772330u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering QueueChangeWorkflow");
		HashSet<Guid> hashSet = new HashSet<Guid>();
		if (!ValidateUpdateProjectWorkflow(dsWorkflow, hashSet) || dsWorkflow.UpdateProjectWorkflows.Count == 0)
		{
			return;
		}
		byte[] oauthToken = SaveServiceCredentials();
		foreach (WorkflowDataSet.UpdateProjectWorkflowsRow updateProjectWorkflow in dsWorkflow.UpdateProjectWorkflows)
		{
			if (!hashSet.Contains(updateProjectWorkflow.PROJ_UID))
			{
				QueueSystem queueSystem = new QueueSystem(_context);
				try
				{
					Sender queueSender = queueSystem.GetQueueSender();
					queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.WorkflowChangeWorkflow, QueueConstants.QueueMsgPriority.StandardPriority, updateProjectWorkflow.PROJ_UID, updateProjectWorkflow.JOB_UID);
					queueSender.Send(new WorkflowChangeWorkflowMessage(updateProjectWorkflow.PROJ_UID, oauthToken, updateProjectWorkflow.ENTERPRISE_PROJECT_TYPE_UID, updateProjectWorkflow.SKIP_TO_CURRENT_STAGE, updateProjectWorkflow.GetValue<Guid?>("STAGE_UID")));
					queueSender.EndMessageGroup();
				}
				catch (Exception ex)
				{
					_context.Error.SendTraceTag(930772331u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Enqueue of Change Workflow failed for project: {0}", updateProjectWorkflow.PROJ_UID);
					_context.Error.SendTraceTag(930772332u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "{0}", ex);
				}
			}
		}
		_context.Error.SendTraceTag(930772333u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving QueueChangeWorkflow");
	}

	private bool ValidateUpdateProjectWorkflow(WorkflowDataSet dsWorkflow, HashSet<Guid> BadProjectList)
	{
		if (dsWorkflow == null)
		{
			_context.Error.AddGeneralErrorTag(930772334u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowDataSet", PSErrorID.GeneralParameterCannotBeNull);
			return false;
		}
		if (dsWorkflow.UpdateProjectWorkflows == null)
		{
			_context.Error.AddGeneralErrorTag(930772335u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowDataSet", PSErrorID.GeneralDataTableCannotBeNull);
			return false;
		}
		try
		{
			dsWorkflow.EnforceConstraints = true;
		}
		catch (ConstraintException)
		{
			_context.Error.AddGeneralErrorTag(930772336u, ULSCat.msoulscat_PS_PWAWorkflow, "WorkflowDataSet", PSErrorID.GeneralDatasetConstraints);
			return false;
		}
		if (!GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageWorkflow))
		{
			if (!GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ChangeWorkflow))
			{
				_context.Error.AddGeneralErrorTag(930772337u, ULSCat.msoulscat_PS_PWAWorkflow, "Project", PSErrorID.GeneralSecurityAccessDenied);
				return false;
			}
			foreach (WorkflowDataSet.UpdateProjectWorkflowsRow updateProjectWorkflow in dsWorkflow.UpdateProjectWorkflows)
			{
				if (!CheckProjectPermissions(updateProjectWorkflow.PROJ_UID, new Guid[2]
				{
					PSSecurityCategoryPermission.OpenProject,
					PSSecurityCategoryPermission.SaveProject
				}))
				{
					BadProjectList.Add(updateProjectWorkflow.PROJ_UID);
					_context.Error.AddRowErrorTag(930772338u, ULSCat.msoulscat_PS_PWAWorkflow, updateProjectWorkflow, PSErrorID.GeneralSecurityAccessDenied);
				}
			}
		}
		return true;
	}

	internal QueueProcReturnType ChangeWorkflow(Guid projectUid, Guid enterpriseProjectTypeUid, bool skipToCurrentStage, Guid? stageGuid)
	{
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Expected O, but got Unknown
		//IL_0636: Unknown result type (might be due to invalid IL or missing references)
		//IL_063d: Expected O, but got Unknown
		int projectType = _context.Dal.Working.Project.GetProjectType(projectUid);
		if (!IsProjectTypeValid(projectType))
		{
			_context.Error.AddGeneralErrorTag(930772339u, ULSCat.msoulscat_PS_PWAWorkflow, "ChangeWorkflow", PSErrorID.WorkflowOnlyProjectsHaveWorkflow);
			return QueueProcReturnType.AbortGroup;
		}
		Project project = new Project(_context);
		ProjectDataSet projectDataSet = project.ReadProjectEntities(projectUid, 1, DataStoreEnum.WorkingStore);
		if (!projectDataSet.Project[0].IsPROJ_CHECKOUTBYNull())
		{
			Guid pROJ_CHECKOUTBY = projectDataSet.Project[0].PROJ_CHECKOUTBY;
			if (pROJ_CHECKOUTBY != _context.ResId)
			{
				_context.Error.AddGeneralErrorTag(930772340u, ULSCat.msoulscat_PS_PWAWorkflow, "ChangeWorkflow", PSErrorID.CICOCheckedOutToOtherUser);
				return QueueProcReturnType.Retry;
			}
		}
		WorkflowDataSet workflowDataSet = _context.Dal.Operational.Workflow.ReadWorkflowEnterpriseProjectTypes(PsSharePointUtils.GetWssLayoutsFolder(_context.Site));
		WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow = workflowDataSet.EnterpriseProjectType.FindByENTERPRISE_PROJECT_TYPE_UID(enterpriseProjectTypeUid);
		if (enterpriseProjectTypeRow == null)
		{
			_context.Error.AddGeneralErrorTag(930772341u, ULSCat.msoulscat_PS_PWAWorkflow, "EnterpriseProjectType", PSErrorID.EnterpriseProjectTypeInvalidEnterpriseProjectTypeUid);
			return QueueProcReturnType.AbortGroup;
		}
		if (!skipToCurrentStage && stageGuid.HasValue && stageGuid.Value != Guid.Empty && !_context.Dal.Operational.Workflow.CheckStageExists(stageGuid.Value))
		{
			_context.Error.AddGeneralErrorTag(930772342u, ULSCat.msoulscat_PS_PWAWorkflow, "EnterpriseProjectType", PSErrorID.WorkflowInvalidWorkflowStageUid);
			return QueueProcReturnType.AbortGroup;
		}
		Guid empty = Guid.Empty;
		empty = ((!skipToCurrentStage) ? stageGuid.Value : CurrentWorkflowStage.GetInstance(_context.Dal.Operational.Workflow, projectUid).StageUid);
		bool invalidWorkflow = false;
		bool flag = false;
		using (new ServiceScope(this, null))
		{
			CodeToRunElevated val = null;
			if (!enterpriseProjectTypeRow.IsWORKFLOW_ASSOCIATION_UIDNull())
			{
				CodeToRunElevated val2 = null;
				Guid newWorkflowAssocUid = enterpriseProjectTypeRow.WORKFLOW_ASSOCIATION_UID;
				if (Admin.IsContentDBReadOnly(_context.Site))
				{
					flag = true;
				}
				else
				{
					WorkflowSubscription val3 = null;
					if (TryGetWorkflowServicesSubscriptionProvider(out var spwfSubscriptionProvider))
					{
						val3 = spwfSubscriptionProvider.GetSubscription(newWorkflowAssocUid);
					}
					if (val3 == null)
					{
						if (val2 == null)
						{
							val2 = (CodeToRunElevated)delegate
							{
								//IL_002a: Unknown result type (might be due to invalid IL or missing references)
								//IL_002f: Unknown result type (might be due to invalid IL or missing references)
								//IL_0035: Expected O, but got Unknown
								SPSite val4 = new SPSite(_context.Site.ID, _context.UrlZone);
								try
								{
									SPWeb val5 = val4.OpenWeb(_context.PWAWebId);
									try
									{
										if (val5 != null)
										{
											SPWorkflowAssociation val6 = null;
											val6 = val5.WorkflowAssociations[newWorkflowAssocUid];
											if (val6 == null)
											{
												invalidWorkflow = true;
											}
											else if (!val6.Enabled)
											{
												invalidWorkflow = true;
											}
										}
										else
										{
											_context.Error.SendTraceTag(1589532u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "ChangeWorkflow could not open PWA web to validate workflow associated with EPT {0}.", enterpriseProjectTypeUid);
										}
									}
									finally
									{
										((IDisposable)val5)?.Dispose();
									}
								}
								finally
								{
									((IDisposable)val4)?.Dispose();
								}
							};
						}
						SPSecurity.RunWithElevatedPrivileges(val2);
					}
				}
				if (flag)
				{
					flag = true;
					_context.Error.AddGeneralErrorTag(1652044854u, ULSCat.msoulscat_PS_PWAWorkflow, "QueueChangeWorkflow", PSErrorID.GeneralWSSContentDBNotWritable);
					return QueueProcReturnType.AbortGroup;
				}
				if (invalidWorkflow)
				{
					_context.Error.AddGeneralErrorTag(930772343u, ULSCat.msoulscat_PS_PWAWorkflow, "QueueChangeWorkflow", PSErrorID.EnterpriseProjectTypeInvalidWorkflowAssociationUid);
					return QueueProcReturnType.AbortGroup;
				}
			}
			WorkflowDataSet workflowInstanceForProject = _context.Dal.Operational.Workflow.GetWorkflowInstanceForProject(projectUid);
			Guid workflowInstanceUid = Guid.Empty;
			Guid guid = Guid.Empty;
			if (workflowInstanceForProject.WorkflowInstance.Count > 0)
			{
				guid = workflowInstanceForProject.WorkflowInstance[0].ENTERPRISE_PROJECT_TYPE_UID;
				if (!workflowInstanceForProject.WorkflowInstance[0].IsWORKFLOW_INSTANCE_UIDNull())
				{
					workflowInstanceUid = workflowInstanceForProject.WorkflowInstance[0].WORKFLOW_INSTANCE_UID;
				}
				_context.Error.SendTraceTag(1647603001u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, " Starting to change project Enterprise Project Type. ProjectUid: {0}, Workflow Instance Uid: {1}, Current EnterpriseProjectTypeUid: {2}, Current EnterpriseProjectTypeName: {3} ", projectUid, workflowInstanceUid, workflowInstanceForProject.WorkflowInstance[0].ENTERPRISE_PROJECT_TYPE_UID, PIIUtility.FormatForPIIScrub(workflowInstanceForProject.WorkflowInstance[0].ENTERPRISE_PROJECT_TYPE_NAME));
			}
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
			if (serverEventManager == null)
			{
				ULS.SendTraceTag(1652044855u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "ServerEventManager not found");
			}
			else
			{
				ProjectTypeChangingEventArgs e = new ProjectTypeChangingEventArgs();
				e.ProjectUid = projectUid;
				e.CurrentWorkflowInstanceUid = workflowInstanceUid;
				e.CurrentEnterpriseProjectTypeUid = guid;
				e.NewEnterpriseProjectTypeUid = enterpriseProjectTypeUid;
				ProjectTypeChangingEventArgs e2 = e;
				e2 = serverEventManager.Workflow.FireProjectTypeChanging(_context, e2);
				if ((e2 != null && e2.Cancel) || _context.Error.HasErrors)
				{
					ULS.SendTraceTag(1652044856u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "UpdateProjectWorkflow is cancelled for projectUid: {0}, WorkflowInstanceUid: {1}, EnterpriseProjectTypeUid: {2}", projectUid, workflowInstanceUid, enterpriseProjectTypeUid);
					return QueueProcReturnType.AbortGroup;
				}
			}
			if (workflowInstanceUid != Guid.Empty)
			{
				_context.Error.SendTraceTag(930772344u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Starting to cancel workflow. ProjectUid = {0}, Workflow InstanceUid: {1}", projectUid, workflowInstanceUid);
				if (IsWorkflow4Instance(workflowInstanceUid))
				{
					WorkflowInstanceService spwfInstanceProvider;
					WorkflowInstance workflow4Instance = GetWorkflow4Instance(workflowInstanceUid, out spwfInstanceProvider);
					if (workflow4Instance != null && spwfInstanceProvider != null)
					{
						_context.Error.SendTraceTag(2426564u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Canceling workflow instance using the {0} host. Workflow InstanceUid: {1}", EngineVersion.MTW, workflowInstanceUid);
						spwfInstanceProvider.CancelWorkflow(workflow4Instance);
					}
					else
					{
						_context.Error.SendTraceTag(2426565u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Canceled workflow instance not found using the {0} host, skipping cancelation. Workflow InstanceUid: {1}", EngineVersion.MTW, workflowInstanceUid);
					}
				}
				else
				{
					if (val == null)
					{
						val = (CodeToRunElevated)delegate
						{
							//IL_002a: Unknown result type (might be due to invalid IL or missing references)
							//IL_002f: Unknown result type (might be due to invalid IL or missing references)
							//IL_0035: Expected O, but got Unknown
							//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
							//IL_00c6: Expected O, but got Unknown
							SPSite val4 = new SPSite(_context.Site.ID, _context.UrlZone);
							try
							{
								bool flag2 = false;
								SPWeb val5 = val4.OpenWeb(_context.PWAWebId);
								try
								{
									if (val5 != null)
									{
										try
										{
											if (!val5.AllowUnsafeUpdates)
											{
												UpdateAllowUnsafeUpdates(val4, val5, set: true);
												flag2 = true;
											}
											_context.Error.SendTraceTag(2426566u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Canceling workflow instance using the {0} host. Workflow InstanceUid: {1}", EngineVersion.Legacy, workflowInstanceUid);
											SPWorkflow instance = new SPWorkflow(val5, workflowInstanceUid);
											CancelSPWorkflowNoThrow(instance);
											return;
										}
										finally
										{
											if (flag2)
											{
												UpdateAllowUnsafeUpdates(val4, val5, set: false);
											}
										}
									}
									_context.Error.SendTraceTag(1589533u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "ChangeWorkflow could not open PWA web to cancel workflow instance {0}.", workflowInstanceUid);
								}
								finally
								{
									((IDisposable)val5)?.Dispose();
								}
							}
							finally
							{
								((IDisposable)val4)?.Dispose();
							}
						};
					}
					SPSecurity.RunWithElevatedPrivileges(val);
				}
				_context.Error.SendTraceTag(930772345u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, " End cancel workflow. ProjectUid = {0}, WorkflowInstanceuid: {1} ", projectUid, workflowInstanceUid);
			}
			if (!CleanUpWorkflowInstanceData(projectUid))
			{
				return QueueProcReturnType.Retry;
			}
			_context.Error.SendTraceTag(930772346u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Starting a new workflow instance for projectUid: {0} ", projectUid);
			HttpContext current = HttpContext.Current;
			QueueProcReturnType result;
			try
			{
				HttpContext.Current = null;
				result = StartWorkflow(projectUid, enterpriseProjectTypeUid, isNewProject: false, guid, empty != Guid.Empty, empty);
			}
			finally
			{
				HttpContext.Current = current;
			}
			return result;
		}
	}

	public void UpdateProjectWorkflow(Guid projectUid, Guid enterpriseProjectTypeUid)
	{
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Expected O, but got Unknown
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Expected O, but got Unknown
		CodeToRunElevated val = null;
		_context.Error.SendTraceTag(897082417u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering ChangeWorkflow");
		bool[] array = GetSecurityWorkerObject().CheckUserGlobalPermissions(new Guid[1] { PSSecurityGlobalPermission.ChangeWorkflow });
		if (!array[0])
		{
			_context.Error.AddGeneralErrorTag(1698246771u, ULSCat.msoulscat_PS_PWAWorkflow, "ChangeWorkflow", PSErrorID.GeneralSecurityAccessDenied);
		}
		else
		{
			if (!CheckProjectPermissions(projectUid, new Guid[2]
			{
				PSSecurityCategoryPermission.OpenProject,
				PSSecurityCategoryPermission.SaveProject
			}))
			{
				return;
			}
			int projectType = _context.Dal.Working.Project.GetProjectType(projectUid);
			if (!IsProjectTypeValid(projectType))
			{
				_context.Error.AddGeneralErrorTag(897082418u, ULSCat.msoulscat_PS_PWAWorkflow, "ChangeWorkflow", PSErrorID.WorkflowOnlyProjectsHaveWorkflow);
				return;
			}
			Project project = new Project(_context);
			ProjectDataSet projectDataSet = project.ReadProjectEntities(projectUid, 1, DataStoreEnum.WorkingStore);
			Guid guid = Guid.Empty;
			if (!projectDataSet.Project[0].IsPROJ_CHECKOUTBYNull())
			{
				guid = projectDataSet.Project[0].PROJ_CHECKOUTBY;
			}
			if (guid == Guid.Empty)
			{
				_context.Error.AddGeneralErrorTag(897082419u, ULSCat.msoulscat_PS_PWAWorkflow, "ChangeWorkflow", PSErrorID.CICONotCheckedOut);
				return;
			}
			if (guid != _context.ResId)
			{
				_context.Error.AddGeneralErrorTag(897082420u, ULSCat.msoulscat_PS_PWAWorkflow, "ChangeWorkflow", PSErrorID.CICOCheckedOutToOtherUser);
				return;
			}
			WorkflowDataSet workflowDataSet = _context.Dal.Operational.Workflow.ReadWorkflowEnterpriseProjectTypes(PsSharePointUtils.GetWssLayoutsFolder(_context.Site));
			WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow = workflowDataSet.EnterpriseProjectType.FindByENTERPRISE_PROJECT_TYPE_UID(enterpriseProjectTypeUid);
			if (enterpriseProjectTypeRow == null)
			{
				_context.Error.AddGeneralErrorTag(897082421u, ULSCat.msoulscat_PS_PWAWorkflow, "EnterpriseProjectType", PSErrorID.EnterpriseProjectTypeInvalidEnterpriseProjectTypeUid);
				return;
			}
			WorkflowDataSet workflowInstanceForProject = _context.Dal.Operational.Workflow.GetWorkflowInstanceForProject(projectUid);
			Guid workflowInstanceUid = Guid.Empty;
			Guid guid2 = Guid.Empty;
			if (workflowInstanceForProject.WorkflowInstance.Count > 0)
			{
				guid2 = workflowInstanceForProject.WorkflowInstance[0].ENTERPRISE_PROJECT_TYPE_UID;
				if (!workflowInstanceForProject.WorkflowInstance[0].IsWORKFLOW_INSTANCE_UIDNull())
				{
					workflowInstanceUid = workflowInstanceForProject.WorkflowInstance[0].WORKFLOW_INSTANCE_UID;
				}
			}
			using (new ServiceScope(this, null))
			{
				bool invalidWorkflow = false;
				if (!enterpriseProjectTypeRow.IsWORKFLOW_ASSOCIATION_UIDNull())
				{
					CodeToRunElevated val2 = null;
					Guid newWorkflowAssocUid = enterpriseProjectTypeRow.WORKFLOW_ASSOCIATION_UID;
					WorkflowSubscription val3 = null;
					if (TryGetWorkflowServicesSubscriptionProvider(out var spwfSubscriptionProvider))
					{
						val3 = spwfSubscriptionProvider.GetSubscription(newWorkflowAssocUid);
					}
					if (val3 == null)
					{
						if (val2 == null)
						{
							val2 = (CodeToRunElevated)delegate
							{
								//IL_002a: Unknown result type (might be due to invalid IL or missing references)
								//IL_002f: Unknown result type (might be due to invalid IL or missing references)
								//IL_0035: Expected O, but got Unknown
								SPSite val4 = new SPSite(_context.Site.ID, _context.UrlZone);
								try
								{
									if (Admin.IsContentDBReadOnly(val4))
									{
										_context.Error.AddGeneralErrorTag(1652044857u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow", PSErrorID.GeneralWSSContentDBNotWritable);
										return;
									}
									SPWeb val5 = val4.OpenWeb(_context.PWAWebId);
									try
									{
										if (val5 != null)
										{
											SPWorkflowAssociation val6 = null;
											val6 = val5.WorkflowAssociations[newWorkflowAssocUid];
											if (val6 == null || !val6.Enabled)
											{
												invalidWorkflow = true;
											}
										}
										else
										{
											_context.Error.SendTraceTag(1589534u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "UpdateProjectWorkflow could not open PWA web to validate workflow association {0}.", newWorkflowAssocUid);
										}
									}
									finally
									{
										((IDisposable)val5)?.Dispose();
									}
								}
								finally
								{
									((IDisposable)val4)?.Dispose();
								}
							};
						}
						SPSecurity.RunWithElevatedPrivileges(val2);
					}
					if (invalidWorkflow)
					{
						_context.Error.AddGeneralErrorTag(897082422u, ULSCat.msoulscat_PS_PWAWorkflow, "ChangeWorkflow", PSErrorID.EnterpriseProjectTypeInvalidWorkflowAssociationUid);
						_context.Error.SendTraceTag(897082423u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, " Cannot change workflow because the enterprise project type has an invalid workflow association. ProjectUid = {0}, Enterprise Project Type Uid: {1} ", projectUid, enterpriseProjectTypeUid);
						return;
					}
				}
				ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
				if (serverEventManager == null)
				{
					ULS.SendTraceTag(1652044897u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "ServerEventManager not found");
				}
				else
				{
					ProjectTypeChangingEventArgs e = new ProjectTypeChangingEventArgs();
					e.ProjectUid = projectUid;
					e.CurrentWorkflowInstanceUid = workflowInstanceUid;
					e.CurrentEnterpriseProjectTypeUid = guid2;
					e.NewEnterpriseProjectTypeUid = enterpriseProjectTypeUid;
					ProjectTypeChangingEventArgs e2 = e;
					e2 = serverEventManager.Workflow.FireProjectTypeChanging(_context, e2);
					if ((e2 != null && e2.Cancel) || _context.Error.HasErrors)
					{
						ULS.SendTraceTag(1652044898u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "UpdateProjectWorkflow is cancelled for projectUid: {0}, WorkflowInstanceUid: {1}, EnterpriseProjectTypeUid: {2}", projectUid, workflowInstanceUid, enterpriseProjectTypeUid);
						return;
					}
				}
				if (workflowInstanceUid != Guid.Empty)
				{
					_context.Error.SendTraceTag(897082424u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, " Starting to cancel workflow. ProjectUid = {0}, Workflow InstanceUid: {1} ", projectUid, workflowInstanceUid);
					WorkflowInstanceService spwfInstanceProvider;
					WorkflowInstance workflow4Instance = GetWorkflow4Instance(workflowInstanceUid, out spwfInstanceProvider);
					if (spwfInstanceProvider != null && workflow4Instance != null)
					{
						spwfInstanceProvider.CancelWorkflow(workflow4Instance);
					}
					else
					{
						if (val == null)
						{
							val = (CodeToRunElevated)delegate
							{
								//IL_0020: Unknown result type (might be due to invalid IL or missing references)
								//IL_0025: Unknown result type (might be due to invalid IL or missing references)
								//IL_002b: Expected O, but got Unknown
								//IL_006c: Unknown result type (might be due to invalid IL or missing references)
								//IL_0073: Expected O, but got Unknown
								SPSite val4 = new SPSite(_context.Site.ID, _context.UrlZone);
								try
								{
									HttpContext current2 = HttpContext.Current;
									bool flag = false;
									SPWeb val5 = val4.OpenWeb(_context.PWAWebId);
									try
									{
										if (val5 != null)
										{
											try
											{
												if (!val5.AllowUnsafeUpdates)
												{
													UpdateAllowUnsafeUpdates(val4, val5, set: true);
													flag = true;
												}
												HttpContext.Current = null;
												SPWorkflow instance = new SPWorkflow(val5, workflowInstanceUid);
												CancelSPWorkflowNoThrow(instance);
												return;
											}
											finally
											{
												HttpContext.Current = current2;
												if (flag)
												{
													UpdateAllowUnsafeUpdates(val4, val5, set: false);
												}
											}
										}
										_context.Error.SendTraceTag(1589535u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "UpdateProjectWorkflow could not open PWA web to cancel workflow instance {0}.", workflowInstanceUid);
									}
									finally
									{
										((IDisposable)val5)?.Dispose();
									}
								}
								finally
								{
									((IDisposable)val4)?.Dispose();
								}
							};
						}
						SPSecurity.RunWithElevatedPrivileges(val);
					}
					_context.Error.SendTraceTag(897082465u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, " End cancel workflow. ProjectUid = {0}, WorkflowInstanceuid: {1} ", projectUid, workflowInstanceUid);
				}
				if (!CleanUpWorkflowInstanceData(projectUid))
				{
					return;
				}
				_context.Error.SendTraceTag(897082466u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Starting a new workflow instance for projectUid: {0} ", projectUid);
				HttpContext current = HttpContext.Current;
				try
				{
					HttpContext.Current = null;
					StartWorkflow(projectUid, enterpriseProjectTypeUid, isNewProject: false, guid2, skipStage: false, Guid.Empty);
				}
				finally
				{
					HttpContext.Current = current;
				}
			}
			_context.Error.SendTraceTag(897082471u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving ChangeWorkflow");
		}
	}

	public Guid RestartWorkflow(Guid projectUid)
	{
		return RestartWorkflowInternal(projectUid, null);
	}

	public Guid RestartWorkflowSkipToStage(Guid projectUid, Guid skipToStage)
	{
		return RestartWorkflowInternal(projectUid, skipToStage);
	}

	private bool UserCanRestartWorkflowForProject(Guid projectUid)
	{
		if (!_context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ManageWorkflow))
		{
			_context.Error.AddGeneralErrorTag(25236238u, ULSCat.msoulscat_PS_PWAWorkflow, "RestartWorkflow", PSErrorID.GeneralSecurityAccessDenied);
			return false;
		}
		if (!CheckProjectPermissions(projectUid, new Guid[2]
		{
			PSSecurityCategoryPermission.OpenProject,
			PSSecurityCategoryPermission.SaveProject
		}))
		{
			return false;
		}
		return true;
	}

	private Guid RestartWorkflowInternal(Guid projectUid, Guid? skipToStage)
	{
		if (!UserCanRestartWorkflowForProject(projectUid))
		{
			return Guid.Empty;
		}
		Project project = new Project(_context);
		ProjectDataSet projectDataSet = project.ReadProjectEntities(projectUid, 1, DataStoreEnum.WorkingStore);
		if (!projectDataSet.Project[0].IsPROJ_CHECKOUTBYNull())
		{
			Guid pROJ_CHECKOUTBY = projectDataSet.Project[0].PROJ_CHECKOUTBY;
			if (pROJ_CHECKOUTBY != _context.ResId)
			{
				_context.Error.AddGeneralErrorTag(25236239u, ULSCat.msoulscat_PS_PWAWorkflow, "RestartWorkflow", PSErrorID.CICOCheckedOutToOtherUser);
				return Guid.Empty;
			}
		}
		if (projectDataSet.Project[0].IsENTERPRISE_PROJECT_TYPE_UIDNull())
		{
			_context.Error.AddGeneralErrorTag(25236240u, ULSCat.msoulscat_PS_PWAWorkflow, "No EnterpriseProjectType type on project {0}", PSErrorID.EnterpriseProjectTypeInvalidEnterpriseProjectTypeUid, projectDataSet.Project[0].PROJ_UID);
			return Guid.Empty;
		}
		WorkflowDataSet workflowDataSet = _context.Dal.Operational.Workflow.ReadWorkflowEnterpriseProjectTypes(PsSharePointUtils.GetWssLayoutsFolder(_context.Site));
		WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow = workflowDataSet.EnterpriseProjectType.FindByENTERPRISE_PROJECT_TYPE_UID(projectDataSet.Project[0].ENTERPRISE_PROJECT_TYPE_UID);
		bool flag = false;
		using (new ServiceScope(this, null))
		{
			if (enterpriseProjectTypeRow == null)
			{
				_context.Error.AddGeneralErrorTag(25236241u, ULSCat.msoulscat_PS_PWAWorkflow, "EnterpriseProjectType not found {0}", PSErrorID.EnterpriseProjectTypeInvalidEnterpriseProjectTypeUid, projectDataSet.Project[0].ENTERPRISE_PROJECT_TYPE_UID);
				return Guid.Empty;
			}
			if (!enterpriseProjectTypeRow.IsWORKFLOW_ASSOCIATION_UIDNull())
			{
				if (!IsValidWorkflow(enterpriseProjectTypeRow.WORKFLOW_ASSOCIATION_UID))
				{
					_context.Error.AddGeneralErrorTag(25236242u, ULSCat.msoulscat_PS_PWAWorkflow, "RestartWorkflow: workflow association {0} for enterprise project type {1} is not a valid workflow.", PSErrorID.EnterpriseProjectTypeInvalidWorkflowAssociationUid, enterpriseProjectTypeRow.WORKFLOW_ASSOCIATION_UID, enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_UID);
					return Guid.Empty;
				}
				flag = true;
			}
			else
			{
				_context.Error.SendTraceTag(25236243u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "RestartWorkflow: Project {0} is associated with enterprise project type {1}, which has no workflow association.", projectUid, enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_UID);
			}
			if (flag && skipToStage.HasValue && skipToStage.Value != Guid.Empty && !_context.Dal.Operational.Workflow.CheckStageExists(skipToStage.Value))
			{
				_context.Error.AddGeneralErrorTag(25236244u, ULSCat.msoulscat_PS_PWAWorkflow, "EnterpriseProjectType", PSErrorID.WorkflowInvalidWorkflowStageUid);
				return Guid.Empty;
			}
			if (Admin.IsContentDBReadOnly(_context.Site))
			{
				_context.Error.AddGeneralErrorTag(25236245u, ULSCat.msoulscat_PS_PWAWorkflow, "RestartWorkflow", PSErrorID.GeneralWSSContentDBNotWritable);
				return Guid.Empty;
			}
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)220, (ProjectEntity)13);
			WorkflowDataSet workflowInstanceForProject = _context.Dal.Operational.Workflow.GetWorkflowInstanceForProject(projectUid);
			WorkflowDataSet.WorkflowInstanceRow workflowInstanceRow = workflowInstanceForProject.WorkflowInstance.FindByPROJ_UID(projectUid);
			if (workflowInstanceRow != null && !workflowInstanceRow.IsWORKFLOW_INSTANCE_UIDNull())
			{
				CancelWorkflow(workflowInstanceRow);
			}
			if (workflowInstanceRow != null && !flag && !CleanUpWorkflowInstanceData(projectUid))
			{
				_context.Error.AddGeneralErrorTag(25236246u, ULSCat.msoulscat_PS_PWAWorkflow, "RestartWorkflow", PSErrorID.WorkflowCannotCleanUpWorkflow);
				return Guid.Empty;
			}
			if (flag)
			{
				WorkflowDataSet workflowDataSet2 = CreateWorkflowInstanceRow(projectUid, enterpriseProjectTypeRow);
				if (!StartWorkflowInstance(projectUid, enterpriseProjectTypeRow, workflowDataSet2, skipToStage.HasValue && skipToStage.Value != Guid.Empty, skipToStage ?? Guid.Empty))
				{
					_context.Error.AddGeneralErrorTag(25236247u, ULSCat.msoulscat_PS_PWAWorkflow, "RestartWorkflow", PSErrorID.WorkflowCannotStartWorkflow);
					return Guid.Empty;
				}
				Guid wORKFLOW_INSTANCE_UID = workflowDataSet2.WorkflowInstance[0].WORKFLOW_INSTANCE_UID;
				ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
				if (serverEventManager == null)
				{
					ULS.SendTraceTag(25236248u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "ServerEventManager not found");
				}
				else
				{
					serverEventManager.Workflow.FireStarted(_context, new StartedPostEventArgs
					{
						ProjectUid = projectUid,
						EnterpriseProjectTypeUid = enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_UID,
						WorkflowInstanceUid = wORKFLOW_INSTANCE_UID
					});
				}
				return wORKFLOW_INSTANCE_UID;
			}
			return Guid.Empty;
		}
	}

	private static WorkflowDataSet CreateWorkflowInstanceRow(Guid projectUid, WorkflowDataSet.EnterpriseProjectTypeRow projectTypeRow)
	{
		WorkflowDataSet workflowDataSet = new WorkflowDataSet();
		WorkflowDataSet.WorkflowInstanceRow workflowInstanceRow = workflowDataSet.WorkflowInstance.NewWorkflowInstanceRow();
		workflowInstanceRow.PROJ_UID = projectUid;
		workflowInstanceRow.ENTERPRISE_PROJECT_TYPE_UID = projectTypeRow.ENTERPRISE_PROJECT_TYPE_UID;
		workflowInstanceRow.ENTERPRISE_PROJECT_TYPE_NAME = projectTypeRow.ENTERPRISE_PROJECT_TYPE_NAME;
		workflowDataSet.WorkflowInstance.AddWorkflowInstanceRow(workflowInstanceRow);
		return workflowDataSet;
	}

	private bool IsValidWorkflow(Guid newWorkflowAssocUid)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		CodeToRunElevated val = null;
		bool result = true;
		WorkflowSubscription val2 = null;
		if (TryGetWorkflowServicesSubscriptionProvider(out var spwfSubscriptionProvider))
		{
			val2 = spwfSubscriptionProvider.GetSubscription(newWorkflowAssocUid);
		}
		if (val2 == null)
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0020: Unknown result type (might be due to invalid IL or missing references)
					//IL_0025: Unknown result type (might be due to invalid IL or missing references)
					//IL_002b: Expected O, but got Unknown
					SPSite val3 = new SPSite(_context.Site.ID, _context.UrlZone);
					try
					{
						SPWeb val4 = val3.OpenWeb(_context.PWAWebId);
						try
						{
							if (val4 != null)
							{
								SPWorkflowAssociation val5 = null;
								val5 = val4.WorkflowAssociations[newWorkflowAssocUid];
								if (val5 == null || !val5.Enabled)
								{
									result = false;
								}
							}
							else
							{
								_context.Error.SendTraceTag(25236249u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Could not open PWA web to validate workflow.");
							}
						}
						finally
						{
							((IDisposable)val4)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		return result;
	}

	private void CancelWorkflow(WorkflowDataSet.WorkflowInstanceRow existingInstanceRow)
	{
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (existingInstanceRow.IsWORKFLOW_INSTANCE_UIDNull())
		{
			return;
		}
		Guid workflowInstanceUid = existingInstanceRow.WORKFLOW_INSTANCE_UID;
		_context.Error.SendTraceTag(25236250u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Starting to cancel workflow. ProjectUid = {0}, Workflow InstanceUid: {1}", existingInstanceRow.PROJ_UID, workflowInstanceUid);
		if (IsWorkflow4Instance(existingInstanceRow))
		{
			WorkflowInstanceService spwfInstanceProvider;
			WorkflowInstance workflow4Instance = GetWorkflow4Instance(workflowInstanceUid, out spwfInstanceProvider);
			if (workflow4Instance != null && spwfInstanceProvider != null)
			{
				_context.Error.SendTraceTag(25236251u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Canceling workflow instance using the {0} host. Workflow InstanceUid: {1}", EngineVersion.MTW, workflowInstanceUid);
				spwfInstanceProvider.CancelWorkflow(workflow4Instance);
			}
			else
			{
				_context.Error.SendTraceTag(25236252u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Canceled workflow instance not found using the {0} host, skipping cancelation. Workflow InstanceUid: {1}", EngineVersion.MTW, workflowInstanceUid);
			}
		}
		else
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0020: Unknown result type (might be due to invalid IL or missing references)
					//IL_0025: Unknown result type (might be due to invalid IL or missing references)
					//IL_002b: Expected O, but got Unknown
					//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
					//IL_00b2: Expected O, but got Unknown
					SPSite val2 = new SPSite(_context.Site.ID, _context.UrlZone);
					try
					{
						bool flag = false;
						SPWeb val3 = val2.OpenWeb(_context.PWAWebId);
						try
						{
							if (val3 != null)
							{
								try
								{
									if (!val3.AllowUnsafeUpdates)
									{
										UpdateAllowUnsafeUpdates(val2, val3, set: true);
										flag = true;
									}
									_context.Error.SendTraceTag(25236253u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Canceling workflow instance using the {0} host. Workflow InstanceUid: {1}", EngineVersion.Legacy, workflowInstanceUid);
									SPWorkflow instance = new SPWorkflow(val3, workflowInstanceUid);
									CancelSPWorkflowNoThrow(instance);
									return;
								}
								finally
								{
									if (flag)
									{
										UpdateAllowUnsafeUpdates(val2, val3, set: false);
									}
								}
							}
							_context.Error.SendTraceTag(25236254u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Could not open PWA web to cancel workflow instance {0}.", workflowInstanceUid);
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		_context.Error.SendTraceTag(25236255u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, " End cancel workflow. ProjectUid = {0}, WorkflowInstanceuid: {1} ", existingInstanceRow.PROJ_UID, workflowInstanceUid);
	}

	private bool CleanUpWorkflowInstanceData(Guid projectUid)
	{
		try
		{
			_context.Dal.BeginTransaction();
			_context.Dal.Operational.Workflow.CleanupWorkflowInstanceForProject(projectUid);
			_context.Dal.CommitTransaction();
		}
		catch (SqlException)
		{
			_context.Error.SendTraceTag(1731211371u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Could not clean up workflow instance data for projectUid: {0} ", projectUid);
			_context.Dal.RollbackTransaction();
			return false;
		}
		return true;
	}

	public string ReadProjectListByEnterpriseProjectTypeJSON(Guid enterpriseProjectTypeUid, string[] sortColumnNames, bool[] sortColumnOrders)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected O, but got Unknown
		_context.Error.SendTraceTag(930772528u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering WorkflowReadProjectListByEnterpriseProjectType");
		GridSerializer val2;
		try
		{
			ProjectDataSet projectDataSet = _context.Dal.Working.Workflow.ReadProjectListByEnterpriseProjectType(enterpriseProjectTypeUid);
			for (int num = projectDataSet.Project.Count - 1; num >= 0; num--)
			{
				if (!projectDataSet.Project[num].IsPROJ_CHECKOUTBYNull() && projectDataSet.Project[num].PROJ_CHECKOUTBY != _context.ResId)
				{
					projectDataSet.Project[num].Delete();
				}
			}
			projectDataSet.Project.AcceptChanges();
			FieldOrderCollection val = new FieldOrderCollection((IEnumerable<string>)sortColumnNames, (IEnumerable<bool>)sortColumnOrders);
			val2 = new GridSerializer((SerializeMode)0, (DataTable)projectDataSet.Project, "PROJ_UID", val, (IEnumerable<GridField>)GetGridFieldsForChangeSkipWorkflow(projectDataSet), (IEnumerable<GridColumn>)GetGridColumnsForChangeSkipWorkflow(projectDataSet));
		}
		finally
		{
			_context.Error.SendTraceTag(930772529u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving WorkflowReadProjectListByEnterpriseProjectType");
		}
		return Serializer.Shared.SerializeToJson((object)val2);
	}

	private static IList<GridColumn> GetGridColumnsForChangeSkipWorkflow(ProjectDataSet dsProject)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected O, but got Unknown
		List<GridColumn> list = new List<GridColumn>(3);
		GridColumn val = new GridColumn();
		val.FieldKey = "PROJ_NAME";
		((BaseGridColumn)val).Name = string.Format(PSResourceManager.PSI.GetString("WORKFLOW_CHANGE_SKIP_WORKFLOW_PROJECT_NAME_COLUMN_TITLE"));
		((BaseGridColumn)val).Width = 100;
		val.IsVisible = true;
		val.IsResizable = true;
		val.IsHidable = false;
		list.Add(val);
		if (dsProject.Project.PHASE_NAMEColumn != null)
		{
			val = new GridColumn();
			val.FieldKey = "PHASE_NAME";
			((BaseGridColumn)val).Name = string.Format(PSResourceManager.PSI.GetString("WORKFLOW_CHANGE_SKIP_WORKFLOW_PHASE_NAME_COLUMN_TITLE"));
			((BaseGridColumn)val).Width = 100;
			val.IsVisible = true;
			val.IsResizable = true;
			val.IsHidable = false;
			list.Add(val);
		}
		if (dsProject.Project.STAGE_NAMEColumn != null)
		{
			val = new GridColumn();
			val.FieldKey = "STAGE_NAME";
			((BaseGridColumn)val).Name = string.Format(PSResourceManager.PSI.GetString("WORKFLOW_CHANGE_SKIP_WORKFLOW_STAGE_NAME_COLUMN_TITLE"));
			((BaseGridColumn)val).Width = 100;
			val.IsVisible = true;
			val.IsResizable = true;
			val.IsHidable = false;
			list.Add(val);
		}
		return list;
	}

	private IList<GridField> GetGridFieldsForChangeSkipWorkflow(ProjectDataSet dsProject)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Expected O, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected O, but got Unknown
		ValueLocalizer val = null;
		ValueLocalizer val2 = null;
		List<GridField> list = new List<GridField>();
		TextConverter tc = new TextConverter(_context);
		GridField val3 = new GridField();
		val3.FieldKey = dsProject.Project.PROJ_UIDColumn.ColumnName;
		val3.SerializeDataValue = true;
		val3.PropertyTypeId = "String";
		list.Add(val3);
		val3 = new GridField();
		val3.FieldKey = dsProject.Project.PROJ_NAMEColumn.ColumnName;
		val3.SerializeDataValue = false;
		val3.SerializeLocalizedValue = true;
		val3.PropertyTypeId = "String";
		val3.Localizer = (ValueLocalizer)((DataRow row, object toConvert) => tc.ToString(ConvTypeMapChangeSkipWorkflow[dsProject.Project.PROJ_NAMEColumn.DataType], toConvert));
		list.Add(val3);
		if (dsProject.Project.PHASE_NAMEColumn != null)
		{
			val3 = new GridField();
			val3.FieldKey = dsProject.Project.PHASE_NAMEColumn.ColumnName;
			val3.SerializeDataValue = false;
			val3.SerializeLocalizedValue = true;
			val3.PropertyTypeId = "String";
			GridField obj = val3;
			if (val == null)
			{
				val = (ValueLocalizer)((DataRow row, object toConvert) => tc.ToString(ConvTypeMapChangeSkipWorkflow[dsProject.Project.PHASE_NAMEColumn.DataType], toConvert));
			}
			obj.Localizer = val;
			list.Add(val3);
		}
		if (dsProject.Project.STAGE_NAMEColumn != null)
		{
			val3 = new GridField();
			val3.FieldKey = dsProject.Project.STAGE_NAMEColumn.ColumnName;
			val3.SerializeDataValue = false;
			val3.SerializeLocalizedValue = true;
			val3.PropertyTypeId = "String";
			GridField obj2 = val3;
			if (val2 == null)
			{
				val2 = (ValueLocalizer)((DataRow row, object toConvert) => tc.ToString(ConvTypeMapChangeSkipWorkflow[dsProject.Project.STAGE_NAMEColumn.DataType], toConvert));
			}
			obj2.Localizer = val2;
			list.Add(val3);
		}
		return list;
	}

	public void ResetProjectWorkflowInstance(Guid projectUid, bool deleteInstance)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		CodeToRunElevated val = null;
		WorkflowDataSet workflowInstanceForProject = _context.Dal.Operational.Workflow.GetWorkflowInstanceForProject(projectUid);
		Guid workflowInstanceUid = Guid.Empty;
		Guid guid = Guid.Empty;
		if (workflowInstanceForProject.WorkflowInstance.Count > 0)
		{
			if (!workflowInstanceForProject.WorkflowInstance[0].IsWORKFLOW_INSTANCE_UIDNull())
			{
				workflowInstanceUid = workflowInstanceForProject.WorkflowInstance[0].WORKFLOW_INSTANCE_UID;
			}
			guid = workflowInstanceForProject.WorkflowInstance[0].ENTERPRISE_PROJECT_TYPE_UID;
		}
		if (workflowInstanceUid != Guid.Empty)
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0020: Unknown result type (might be due to invalid IL or missing references)
					//IL_0025: Unknown result type (might be due to invalid IL or missing references)
					//IL_002b: Expected O, but got Unknown
					//IL_0060: Unknown result type (might be due to invalid IL or missing references)
					//IL_0066: Expected O, but got Unknown
					SPSite val2 = new SPSite(_context.Site.ID, _context.UrlZone);
					try
					{
						bool flag = false;
						SPWeb val3 = val2.OpenWeb(_context.PWAWebId);
						try
						{
							if (val3 != null)
							{
								try
								{
									if (!val3.AllowUnsafeUpdates)
									{
										UpdateAllowUnsafeUpdates(val2, val3, set: true);
										flag = true;
									}
									SPWorkflow instance = new SPWorkflow(val3, workflowInstanceUid);
									CancelSPWorkflowNoThrow(instance);
									return;
								}
								finally
								{
									if (flag)
									{
										UpdateAllowUnsafeUpdates(val2, val3, set: false);
									}
								}
							}
							_context.Error.SendTraceTag(1589536u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "ResetProjectWorkflowInstance could not open PWA web to cancel workflow instance {0}.", workflowInstanceUid);
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		if (!CleanUpWorkflowInstanceData(projectUid))
		{
			return;
		}
		if (!deleteInstance)
		{
			WorkflowDataSet workflowDataSet = ReadEnterpriseProjectTypeList();
			WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow = workflowDataSet.EnterpriseProjectType.FindByENTERPRISE_PROJECT_TYPE_UID(guid);
			if (enterpriseProjectTypeRow == null)
			{
				foreach (WorkflowDataSet.EnterpriseProjectTypeRow item in workflowDataSet.EnterpriseProjectType)
				{
					if (item.IS_DEFAULT_PROJECT_TYPE)
					{
						StartWorkflow(projectUid, item.ENTERPRISE_PROJECT_TYPE_UID, isNewProject: false, guid, skipStage: false, Guid.Empty);
						break;
					}
				}
				return;
			}
			StartWorkflow(projectUid, enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_UID, isNewProject: false, enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_UID, skipStage: false, Guid.Empty);
		}
		else
		{
			_context.Dal.Operational.Workflow.CleanupProjectPlanTemplateForProject(projectUid);
		}
	}

	public string ReadCurrentWorkflowStage(Guid projectUid)
	{
		_context.Error.SendTraceTag(897082473u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering ReadCurrentWorkflowStage");
		if (!CheckProjectPermissions(projectUid, new Guid[1] { PSSecurityCategoryPermission.OpenProject }))
		{
			return string.Empty;
		}
		CurrentWorkflowStage instance = CurrentWorkflowStage.GetInstance(_context.Dal.Operational.Workflow, projectUid);
		_context.Error.SendTraceTag(897082475u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving ReadCurrentWorkflowStage");
		return instance.StageName;
	}

	private bool CancelSPWorkflowNoThrow(SPWorkflow instance)
	{
		if (instance == null)
		{
			return false;
		}
		try
		{
			SPWorkflowManager.CancelWorkflow(instance);
			return true;
		}
		catch (Exception ex)
		{
			if (!(ex is ArgumentException) && !(ex is InvalidOperationException))
			{
				GeneralExceptionHandler.SendTraceTag(4580104u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, ex, "Unexpected exception canceling sharepoint workflow {0}.", instance.InstanceId);
				throw;
			}
			GeneralExceptionHandler.SendTraceTag(4580103u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, ex, "Exception while canceling workflow {0}", instance.InstanceId);
		}
		return false;
	}

	public int ReadStrategicImpactBehaviorForCurrentWorkflowStage(Guid projectUid)
	{
		_context.Error.SendTraceTag(963080045u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering ReadStrategicImpactBehaviorForCurrentWorkflowStage");
		int result = 255;
		if (CheckProjectPermissions(projectUid, new Guid[1] { PSSecurityCategoryPermission.OpenProject }))
		{
			CurrentWorkflowStage instance = CurrentWorkflowStage.GetInstance(_context.Dal.Operational.Workflow, projectUid);
			WorkflowDataSet workflowDataSet = _context.Dal.Operational.Workflow.ReadWorkflowStage(instance.StageUid);
			if (workflowDataSet.WorkflowStageStrategicImpact.Count == 1)
			{
				result = workflowDataSet.WorkflowStageStrategicImpact[0].BEHAVIOR;
			}
		}
		_context.Error.SendTraceTag(963080046u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving ReadStrategicImpactBehaviorForCurrentWorkflowStage");
		return result;
	}

	private void TriggerEptSyncToReporting(Dictionary<Guid, bool> eptsList)
	{
		foreach (KeyValuePair<Guid, bool> epts in eptsList)
		{
			if (epts.Value)
			{
				QueueSystem.SendReportingEptSync(epts.Key, EnterpriseProjectTypeSyncAction.AddOrUpdateEpt, _context, Guid.Empty);
			}
			else
			{
				QueueSystem.SendReportingEptSync(epts.Key, EnterpriseProjectTypeSyncAction.DeleteEpt, _context, Guid.Empty);
			}
		}
	}

	public WorkflowDataSet ReadAvailableEnterpriseProjectTypes()
	{
		_context.Error.SendTraceTag(1698051194u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering ReadAvailableEnterpriseProjectTypes");
		ISqlBatchRequest sqlBatchRequest = _context.Dal.GetSqlBatchRequest("ReadAvailableEnterpriseProjectTypes");
		BatchResultForQuery<DepartmentsDataSet> batchResultForQuery = _context.Dal.Operational.Admin.ReadDepartmentsByEntity(sqlBatchRequest, _context.ResId, new Guid(EntityCollection.Entities.ResourceEntity.UniqueId), _context.LCID);
		BatchResultForQuery<WorkflowDataSet> batchResultForQuery2 = _context.Dal.Operational.Workflow.ReadWorkflowEnterpriseProjectTypes(sqlBatchRequest, PsSharePointUtils.GetWssLayoutsFolder(_context.Site));
		sqlBatchRequest.ProcessRequests();
		WorkflowDataSet result = DepartmentalEPTFiltering.FilterDataSet(batchResultForQuery2.DataSet, batchResultForQuery.DataSet);
		_context.Error.SendTraceTag(1698051376u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving ReadAvailableEnterpriseProjectTypes");
		return result;
	}

	public string ReadAvailableEnterpriseProjectTypesJsonString()
	{
		_context.Error.SendTraceTag(6150027u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering ReadAvailableEnterpriseProjectTypesJsonString");
		EptInfoCollection instance = EptInfoCollection.GetInstance(() => ReadAvailableEnterpriseProjectTypes(), _context);
		_context.Error.SendTraceTag(6150028u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Leaving ReadAvailableEnterpriseProjectTypesJsonString");
		return PSUtility.SerializeObjectToJson(instance, new Type[1] { typeof(EptInfo) });
	}

	internal void GetWorkflowState(Guid projectUid, ProjectDrillDownInfo info)
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Expected O, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Invalid comparison between Unknown and I4
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Invalid comparison between Unknown and I4
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Invalid comparison between Unknown and I4
		info.HasCurrentStage = false;
		bool bWorkflowFailed = false;
		WorkflowDataSet workflowDataSet = _context.Dal.Operational.Workflow.ReadWorkflowStatus(projectUid, readPhasesAndStages: false);
		if (workflowDataSet.WorkflowInstance.Count == 0)
		{
			info.WorkflowState = Microsoft.Office.Project.Server.Library.Workflow.WorkflowState.None;
			return;
		}
		if (workflowDataSet.WorkflowInstance[0].IsWORKFLOW_INSTANCE_UIDNull())
		{
			info.WorkflowState = Microsoft.Office.Project.Server.Library.Workflow.WorkflowState.NoWorkflow;
			return;
		}
		Guid workflowInstanceUid = workflowDataSet.WorkflowInstance[0].WORKFLOW_INSTANCE_UID;
		info.HasCurrentStage = workflowDataSet.WorkflowStatus.OfType<WorkflowDataSet.WorkflowStatusRow>().Any((WorkflowDataSet.WorkflowStatusRow row) => Microsoft.Office.Project.Server.Library.Workflow.IsInStage((Microsoft.Office.Project.Server.Library.Workflow.StageStatus)row.STAGE_STATUS));
		if (info.HasCurrentStage)
		{
			CodeToRunElevated val = null;
			SPWorkflowState terminatedState = (SPWorkflowState)136;
			using (new ServiceScope(this, null))
			{
				if (IsWorkflow4Instance(workflowInstanceUid))
				{
					WorkflowInstanceService spwfInstanceProvider;
					WorkflowInstance workflow4Instance = GetWorkflow4Instance(workflowInstanceUid, out spwfInstanceProvider);
					if (workflow4Instance == null || (int)workflow4Instance.Status == 5 || (int)workflow4Instance.Status == 4 || (int)workflow4Instance.Status == 2)
					{
						bWorkflowFailed = true;
						string debugInfo = spwfInstanceProvider.GetDebugInfo(workflow4Instance);
						if (!string.IsNullOrEmpty(debugInfo))
						{
							_context.Error.SendTraceTag(24663519u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "GetWorkflowState Wf instance with id {0} failed with err: {1}", workflowInstanceUid, debugInfo);
						}
					}
				}
				else
				{
					if (val == null)
					{
						val = (CodeToRunElevated)delegate
						{
							//IL_003f: Unknown result type (might be due to invalid IL or missing references)
							//IL_0045: Expected O, but got Unknown
							//IL_0046: Unknown result type (might be due to invalid IL or missing references)
							//IL_004c: Unknown result type (might be due to invalid IL or missing references)
							//IL_0051: Unknown result type (might be due to invalid IL or missing references)
							try
							{
								SPWeb val2 = _context.Site.OpenWeb(_context.PWAWebId);
								try
								{
									if (val2 != null)
									{
										SPWorkflow val3 = new SPWorkflow(val2, workflowInstanceUid);
										if ((val3.InternalState & terminatedState) != 0)
										{
											bWorkflowFailed = true;
										}
									}
									else
									{
										_context.Error.SendTraceTag(1589537u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "GetWorkflowState could not open PWA web to get workflow instance {0} state.", workflowInstanceUid);
									}
								}
								finally
								{
									((IDisposable)val2)?.Dispose();
								}
							}
							catch (ArgumentNullException)
							{
								_context.Error.SendTraceTag(1714973306u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Cannot read current workflow information for projectUid: {0}, instanceUid: {1}", projectUid, workflowInstanceUid);
								bWorkflowFailed = true;
							}
						};
					}
					SPSecurity.RunWithElevatedPrivileges(val);
				}
			}
		}
		if (bWorkflowFailed)
		{
			info.WorkflowState = Microsoft.Office.Project.Server.Library.Workflow.WorkflowState.Failed;
		}
		else
		{
			info.WorkflowState = Microsoft.Office.Project.Server.Library.Workflow.WorkflowState.Running;
		}
	}

	public ProjectFieldInfo GetProjectFieldPartInformation(Guid projectUid, Guid[] fieldUids, Guid pdpUid, Guid storageKey, int pageLCID)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("GetProjectFieldPartInformation", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			if (projectUid != Guid.Empty && !CheckProjectPermissions(projectUid, new Guid[1] { PSSecurityCategoryPermission.OpenProject }))
			{
				return null;
			}
			ProjectFieldInfo projectFieldInfo = new ProjectFieldInfo();
			View view = new View(_context);
			projectFieldInfo.ViewDS = view.GetAllPortfolioFieldsAndTypesTyped2();
			if (projectFieldInfo.ViewDS == null || _context.Error.HasErrors)
			{
				_context.Error.SendTraceTag(1115402u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "GetProjectFieldPartInformation: GetAllPortfolioFieldsAndTypesTyped failed.");
				return null;
			}
			ISet<Guid> fieldUidSet = fieldUids.ToSet();
			ISet<Guid> set = (from item in projectFieldInfo.ViewDS
				where item.FieldType == ViewConstants.FieldType.EnterpriseCustomField && fieldUidSet.Contains(item.Uid)
				select item.Uid).ToSet();
			if (projectUid == Guid.Empty)
			{
				CustomFields customFields = new CustomFields(_context);
				projectFieldInfo.CustomFieldDS = customFields.ReadCustomFieldsByMdPropUids(set.ToArray(), autoCheckOut: false);
				if (projectFieldInfo.CustomFieldDS == null || _context.Error.HasErrors)
				{
					_context.Error.SendTraceTag(1651222u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "GetProjectFieldPartInformation: ReadCustomFieldsByMdPropUids failed.");
					return null;
				}
				ISet<Guid> ltUids = (from row in projectFieldInfo.CustomFieldDS.CustomFields.OfType<CustomFieldDataSet.CustomFieldsRow>()
					where !row.IsMD_LOOKUP_TABLE_UIDNull()
					select row.MD_LOOKUP_TABLE_UID).ToSet();
				if (ReadLookupDataByQueryDatabaseUpgrade.IsInstalled(_context.Dal))
				{
					projectFieldInfo.LookupTableDS = _context.Dal.LookupTable.ReadLookupTablesSimpleByUids(pageLCID, ltUids, null);
				}
				else
				{
					projectFieldInfo.LookupTableDS = _context.Dal.LookupTable.ReadLookupTablesSimpleByUids_Obsolete(pageLCID, ltUids, null);
				}
			}
			else
			{
				PDPDataProvider pDPDataProvider = new PDPDataProvider(_context, projectUid);
				CustomFieldDataSet customFieldDataSet = new CustomFieldDataSet();
				foreach (CustomFieldDataSet.CustomFieldsRow customField in pDPDataProvider.CustomFieldDS.CustomFields)
				{
					if (set.Contains(customField.MD_PROP_UID))
					{
						customFieldDataSet.CustomFields.ImportRow(customField);
					}
				}
				projectFieldInfo.CustomFieldDS = customFieldDataSet;
				if (projectFieldInfo.CustomFieldDS.CustomFields.Rows.Count != set.Count)
				{
					_context.Error.SendTraceTag(6115552u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "GetProjectFieldPartInformation: Failed to read custom fields.");
					return null;
				}
				ISet<Guid> set2 = (from row in projectFieldInfo.CustomFieldDS.CustomFields.OfType<CustomFieldDataSet.CustomFieldsRow>()
					where !row.IsMD_LOOKUP_TABLE_UIDNull()
					select row.MD_LOOKUP_TABLE_UID).ToSet();
				Project project = new Project(_context);
				if (!project.ValidateBeforeReadPDPIntrinsicAndCustomFieldsForProject(projectUid, pdpUid, storageKey, out var dalStore, out var isCheckedOutByYouInThisSession) || _context.Error.HasErrors)
				{
					projectFieldInfo.SummaryDS = null;
					_context.Error.SendTraceTag(1651224u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "GetProjectFieldPartInformation: ReadPDPIntrinsicAndCustomFieldsForProject failed.");
					return null;
				}
				int projectEntityType = 1;
				ISqlBatchRequest sqlBatchRequest = _context.Dal.GetSqlBatchRequest("GetProjectFieldPartInfo");
				BatchResultForQuery<ProjectCenterDataSet> batchResultForQuery = dalStore.Project.ReadPDPIntrinsicAndCustomFieldValues(sqlBatchRequest, projectUid, set);
				BatchResultForQuery<PDPQueueJobDataSet> batchResultForQuery2 = _context.Dal.Working.Project.ReadPDPQueueJobUid(sqlBatchRequest, projectUid, pdpUid, storageKey);
				BatchResultForQuery<LookupTableDataSet> batchResultForQuery3 = null;
				batchResultForQuery3 = ((!ReadLookupDataByQueryDatabaseUpgrade.IsInstalled(_context.Dal)) ? _context.Dal.LookupTable.ReadLookupTablesSimpleByUids_Obsolete(sqlBatchRequest, pageLCID, set2, null) : _context.Dal.LookupTable.ReadLookupTablesSimpleByUids(sqlBatchRequest, pageLCID, set2, null));
				sqlBatchRequest.ProcessRequests();
				if (batchResultForQuery3.DataSet.LookupTables == null || batchResultForQuery3.DataSet.LookupTables.Count != set2.Count)
				{
					_context.Error.SendTraceTag(6067040u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "GetProjectFieldPartInformation: ReadLookupTablesSimpleByUids failed.");
					return null;
				}
				projectFieldInfo.LookupTableDS = batchResultForQuery3.DataSet;
				if (!IsProjectTypeValid(pDPDataProvider.ProjectType))
				{
					_context.Error.AddGeneralErrorTag(1714973489u, ULSCat.msoulscat_PS_PWAWorkflow, "GetProjectFieldPartInformation", PSErrorID.WorkflowOnlyProjectsHaveWorkflow);
					return null;
				}
				projectFieldInfo.SummaryDS = project.AfterBatchReadPDPIntrinsicAndCustomFieldsForProject(projectUid, pdpUid, storageKey, isCheckedOutByYouInThisSession, batchResultForQuery2.DataSet.GetPendingJobId(), batchResultForQuery.DataSet);
				ProjectDataSet projectDataSet = null;
				if (project.ValidateProjectForRead(projectUid, projectEntityType, DataStoreEnum.WorkingStore, pDPDataProvider.ProjectDS, pDPDataProvider.ProjectHasWriteLock))
				{
					projectDataSet = project.UpdateProjectDataSetAfterRead(pDPDataProvider.ProjectDS);
				}
				projectFieldInfo.WorkflowDS = pDPDataProvider.WorkflowDS;
				if (projectDataSet == null || _context.Error.HasErrors)
				{
					_context.Error.SendTraceTag(1651225u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "GetProjectFieldPartInformation: ReadProjectEntities failed.");
					return null;
				}
				if (projectFieldInfo.WorkflowDS == null || _context.Error.HasErrors)
				{
					_context.Error.SendTraceTag(1651226u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "GetProjectFieldPartInformation: ReadWorkflowStatus failed.");
					return null;
				}
				FixupStartDate(projectFieldInfo, projectDataSet);
				projectFieldInfo.ProjectCurrency = pDPDataProvider.ProjectCurrency;
				projectFieldInfo.ActiveUserListDS = pDPDataProvider.ActiveUserListDS;
			}
			return projectFieldInfo;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void FixupStartDate(ProjectFieldInfo info, ProjectDataSet projDS)
	{
		if (projDS != null && projDS.Project.Rows.Count > 0 && !projDS.Project[0].IsPROJ_INFO_START_DATENull() && info.SummaryDS != null && info.SummaryDS.ProjectSummaries.Count > 0)
		{
			info.SummaryDS.ProjectSummaries.Columns["TASK_START_DATE"].ReadOnly = false;
			info.SummaryDS.ProjectSummaries[0].TASK_START_DATE = projDS.Project[0].PROJ_INFO_START_DATE;
			info.SummaryDS.ProjectSummaries.AcceptChanges();
		}
	}

	public PDPFeatureInfo GetPDPFeatureInformation(Guid projectUid)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("GetPDPFeatureInformation", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			if (projectUid == Guid.Empty)
			{
				return null;
			}
			PDPFeatureInfo pDPFeatureInfo = new PDPFeatureInfo();
			if (!PDPFeatureInfoSecurityCheck(projectUid, out var hasOpenProjectPermissions))
			{
				_context.Error.SendTraceTag(6385813u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "GetPDPFeatureInformation: User does not have permissions on this project");
				return null;
			}
			pDPFeatureInfo.HasOpenProjectPermission = hasOpenProjectPermissions;
			Project project = new Project(_context);
			int projectEntityType = 1;
			PDPDataProvider pDPDataProvider = new PDPDataProvider(_context, projectUid);
			if (!IsProjectTypeValid(pDPDataProvider.ProjectType))
			{
				_context.Error.SendTraceTag(1714973492u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "GetProjectFieldPartInformation: Not a valid project Type : {0}", new object[1] { pDPDataProvider.ProjectType }));
				return null;
			}
			if (project.ValidateProjectForRead(projectUid, projectEntityType, DataStoreEnum.WorkingStore, pDPDataProvider.ProjectDS, pDPDataProvider.ProjectHasWriteLock))
			{
				pDPFeatureInfo.ProjectDS = project.UpdateProjectDataSetAfterRead(pDPDataProvider.ProjectDS);
			}
			else
			{
				pDPFeatureInfo.ProjectDS = null;
			}
			pDPFeatureInfo.WorkflowDS = pDPDataProvider.WorkflowDS;
			ReadWorkflowCurrentStageStatusInfo(projectUid, pDPFeatureInfo);
			return pDPFeatureInfo;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private bool PDPFeatureInfoSecurityCheck(Guid projectUid, out bool hasOpenProjectPermissions)
	{
		PermissionBitmask projectPermissions = _context.Security.GetProjectPermissions(projectUid);
		hasOpenProjectPermissions = projectPermissions.Any((Guid permission) => permission == PSSecurityCategoryPermission.OpenProject);
		if (hasOpenProjectPermissions)
		{
			return true;
		}
		PermissionBitmask globalPermissions = _context.Security.GetGlobalPermissions();
		bool flag = globalPermissions.Any((Guid permission) => permission == PSSecurityGlobalPermission.ViewProjectView);
		bool result = projectPermissions.Any((Guid permission) => permission == PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter);
		if (flag)
		{
			return result;
		}
		return false;
	}

	private void ReadWorkflowCurrentStageStatusInfo(Guid projUid, PDPFeatureInfo info)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ReadWorkflowCurrentStageStatusInfo", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			Guid currentStageUid = Guid.Empty;
			foreach (WorkflowDataSet.WorkflowStatusRow item in info.WorkflowDS.WorkflowStatus)
			{
				if (Microsoft.Office.Project.Server.Library.Workflow.IsInStage((Microsoft.Office.Project.Server.Library.Workflow.StageStatus)item.STAGE_STATUS) || Microsoft.Office.Project.Server.Library.Workflow.IsWorkflowCompleted((Microsoft.Office.Project.Server.Library.Workflow.StageStatus)item.STAGE_STATUS))
				{
					currentStageUid = item.STAGE_UID;
					break;
				}
			}
			Guid g = Guid.Empty;
			foreach (WorkflowDataSet.WorkflowStageRow item2 in info.WorkflowDS.WorkflowStage)
			{
				if (item2.STAGE_UID == currentStageUid)
				{
					g = item2.STATUS_PDP_UID;
					break;
				}
			}
			WorkflowDataSet.WorkflowStageRow workflowStageRow2 = info.WorkflowDS.WorkflowStage.FindBySTAGE_UID(currentStageUid);
			if (workflowStageRow2 == null)
			{
				return;
			}
			foreach (WorkflowDataSet.WorkflowStagePDPsRow workflowStagePDP in info.WorkflowDS.WorkflowStagePDPs)
			{
				if (workflowStagePDP.STAGE_UID.Equals(currentStageUid) && !workflowStagePDP.PDP_UID.Equals(g))
				{
					PDPFeatureInformationDataSet.PDPInformationRow pDPInformationRow = info.PDPFeatureDS.PDPInformation.NewPDPInformationRow();
					pDPInformationRow.PDP_UID = workflowStagePDP.PDP_UID;
					pDPInformationRow.PDP_URL = string.Empty;
					pDPInformationRow.PAGE_ORDER = workflowStagePDP.PDP_POSITION;
					pDPInformationRow.REQUIRES_ATTENTION = (workflowStagePDP.PDP_REQUIRES_ATTENTION ? 1 : 0);
					pDPInformationRow.PAGE_NAME = workflowStagePDP.PDP_NAME;
					pDPInformationRow.STATUS = string.Empty;
					pDPInformationRow.DESCRIPTION = (workflowStagePDP.IsPDP_STAGE_DESCRIPTIONNull() ? string.Empty : workflowStagePDP.PDP_STAGE_DESCRIPTION);
					info.PDPFeatureDS.PDPInformation.AddPDPInformationRow(pDPInformationRow);
				}
			}
			PDPFeatureInformationDataSet.StageInformationRow stageInformationRow = info.PDPFeatureDS.StageInformation.NewStageInformationRow();
			stageInformationRow.STAGE_UID = workflowStageRow2.STAGE_UID;
			stageInformationRow.STAGE_NAME = workflowStageRow2.STAGE_NAME;
			stageInformationRow.STAGE_DESCRIPTION = (workflowStageRow2.IsSTAGE_DESCRIPTIONNull() ? string.Empty : workflowStageRow2.STAGE_DESCRIPTION);
			WorkflowDataSet.WorkflowStageStrategicImpactRow workflowStageStrategicImpactRow = info.WorkflowDS.WorkflowStageStrategicImpact.FindBySTAGE_UID(currentStageUid);
			if (workflowStageStrategicImpactRow == null)
			{
				stageInformationRow.SetSTRATEGIC_IMPACT_BEHAVIORNull();
			}
			else
			{
				stageInformationRow.STRATEGIC_IMPACT_BEHAVIOR = workflowStageStrategicImpactRow.BEHAVIOR;
			}
			info.PDPFeatureDS.StageInformation.AddStageInformationRow(stageInformationRow);
			IEnumerable<Guid> enumerable = from row in info.WorkflowDS.WorkflowStageCustomFields.OfType<WorkflowDataSet.WorkflowStageCustomFieldsRow>()
				where row.STAGE_UID == currentStageUid && row.REQUIRED
				select row.MD_PROP_UID;
			foreach (Guid item3 in enumerable)
			{
				PDPFeatureInformationDataSet.StageRequiredCustomFieldsRow stageRequiredCustomFieldsRow = info.PDPFeatureDS.StageRequiredCustomFields.NewStageRequiredCustomFieldsRow();
				stageRequiredCustomFieldsRow.STAGE_UID = currentStageUid;
				stageRequiredCustomFieldsRow.MD_PROP_UID = item3;
				info.PDPFeatureDS.StageRequiredCustomFields.AddStageRequiredCustomFieldsRow(stageRequiredCustomFieldsRow);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public ProjectDataSet ReadProjectEntitiesForEPT(Guid entepriseProjectTypeUid)
	{
		Project project = new Project(_context);
		if (LookupDefaultProjectForEPT(project, entepriseProjectTypeUid, out var projectUid, out var datastore))
		{
			return project.ReadProjectEntities(projectUid, 1, datastore);
		}
		return null;
	}

	public string ReadProjectSiteLocation(Guid eptUid)
	{
		ProjectSiteCollectionDefaultSettings projectSiteCollectionDefaultSettings = new ProjectSiteCollectionDefaultSettings(_context.Dal, eptUid);
		SharePointWrapper sharePointWrapper = new SharePointWrapper(_context);
		string text = sharePointWrapper.GetWssServerRootUrlFromWssServerUid(projectSiteCollectionDefaultSettings.GetSiteCollectionGuid()) + "/" + projectSiteCollectionDefaultSettings.GetSiteCollectionUrl();
		if (!text.EndsWith("/", StringComparison.Ordinal))
		{
			text += "/";
		}
		return text;
	}

	public virtual ProjectSiteCollectionDefaultSettings ReadProjectSiteCollectionDefaultSettings(Guid eptUid)
	{
		return new ProjectSiteCollectionDefaultSettings(_context.Dal, eptUid);
	}

	private bool LookupDefaultProjectForEPT(Project projectBusinessObject, Guid entepriseProjectTypeUid, out Guid projectUid, out DataStoreEnum datastore)
	{
		WorkflowDataSet workflowDataSet = ReadEnterpriseProjectType(entepriseProjectTypeUid);
		if (workflowDataSet.EnterpriseProjectType.Count > 0 && !workflowDataSet.EnterpriseProjectType[0].IsENTERPRISE_PROJECT_PLAN_TEMPLATE_UIDNull() && Guid.Empty != workflowDataSet.EnterpriseProjectType[0].ENTERPRISE_PROJECT_PLAN_TEMPLATE_UID)
		{
			projectUid = workflowDataSet.EnterpriseProjectType[0].ENTERPRISE_PROJECT_PLAN_TEMPLATE_UID;
			datastore = DataStoreEnum.WorkingStore;
			return true;
		}
		projectUid = projectBusinessObject.GetEnterpriseGlobalProjectUID();
		datastore = DataStoreEnum.PublishedStore;
		return projectUid != Guid.Empty;
	}

	public static void WarmUp(IPlatformContext context)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		try
		{
			if (!SPFarm.IsSPO)
			{
				ULS.SendTraceTag(21345499u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "SPFarm.IsSPO == false, skipping Workflow.WarmUp()");
				return;
			}
			ULS.SendTraceTag(21345500u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Warming up the workflow related dependencies");
			SPServiceContext context2 = SPServiceContext.GetContext(context.Site);
			SPServiceContextScope val = new SPServiceContextScope(context2);
			try
			{
				Workflow workflow = new Workflow(context);
				using (new ServiceScope(workflow, null))
				{
					try
					{
						ULS.SendTraceTag(21587036u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Try getting workflow subscription provider.");
						if (workflow.TryGetWorkflowServicesSubscriptionProvider(out var spwfSubscriptionProvider))
						{
							ULS.SendTraceTag(21587037u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Try getting workflow which does not exist.");
							spwfSubscriptionProvider.GetSubscription(PSUtility.NewSequentialUid());
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(21345503u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "(Ignorable) Exception while trying to warm up the workflow subscription provider.Exception:{0}", ex);
					}
					try
					{
						ULS.SendTraceTag(21587038u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Trying serialize/deserialize of the user token.");
						SPIdentityContext val2 = SPIdentityContext.Create(context.Site.Owner.UserToken);
						SPIdentityContextSerializer val3 = new SPIdentityContextSerializer((IIdentityClaimsResolver)(object)new UserProfileIdentityClaimsResolver());
						byte[] bytes = val3.GetBytes(val2);
						using (new ServiceScope(workflow, bytes))
						{
							ULS.SendTraceTag(21345501u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Workflow.ServiceScope warmed up.");
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(21587039u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "(Ignorable) Exception while serialize/deserialize the user token. Exception:{0}", ex2);
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(21345504u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Exception while warming up the workflow related dependencies. (expected for devbox). Exception:{0}", ex3);
		}
	}

	internal Guid CreateWorkflowWithRetry(WorkflowInstanceService spwfInstanceProvider, WorkflowSubscription wfs, Dictionary<string, object> payload)
	{
		if (SPKillSwitch.IsActivated(WorkflowRetryKillSwitch, WorkflowRetryKillSwitchDate, WorkflowRetryKillSwitchDescription))
		{
			return spwfInstanceProvider.StartWorkflow(wfs, (IDictionary<string, object>)payload);
		}
		return WorkflowPostWithRetry(() => spwfInstanceProvider.StartWorkflow(wfs, (IDictionary<string, object>)payload), tryCountCreateWorkflow, tryStartInterval, "StartWorkflow");
	}

	private T WorkflowPostWithRetry<T>(Func<T> InvokeWorkflowPost, int tryCount, int tryInterval, string PostMethod)
	{
		int num = 0;
		while (true)
		{
			try
			{
				return InvokeWorkflowPost();
			}
			catch (Exception exception)
			{
				if (++num < tryCount)
				{
					_context.Error.SendExceptionTag(22894337u, ULSCat.msoulscat_PS_PWAWorkflow, exception, "Workflow invoking {0} failed on try number [{1}] of total {2} tries", PostMethod, num, tryCount);
					Thread.Sleep(Math.Min(tryInterval * IntPower(tryIntervalPowerBase, num), tryIntervalCap));
					continue;
				}
				_context.Error.SendExceptionTag(22894338u, ULSCat.msoulscat_PS_PWAWorkflow, exception, "Workflow invoking {0} failed after total {1} tries", PostMethod, tryCount);
				throw;
			}
		}
	}

	private int IntPower(int x, int y)
	{
		int num = 1;
		for (int i = 0; i < y; i++)
		{
			num *= x;
		}
		return num;
	}
}
