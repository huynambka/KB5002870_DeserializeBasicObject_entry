using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.PerformancePoint.Scorecards.Script;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.PerformancePoint.Scorecards.Store;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

[CLSCompliant(false)]
public class ServerConnectionManager : Control
{
	private enum ApplyButtonType
	{
		None,
		PpsOnly,
		Mixed
	}

	protected internal class StackPartControlDescriptor : ScriptControlDescriptor
	{
		private readonly string _clientId;

		private readonly string _key;

		private readonly string _pickerItems;

		public StackPartControlDescriptor(string clientId, string key, string pickerItems, string type, string elementId)
			: base(type, elementId)
		{
			_clientId = clientId;
			_key = key;
			_pickerItems = pickerItems;
		}

		protected override string GetScript()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}; PPSMA.StackWebPartManager.registerStackedZone(\"{1}\", \"{2}\", {3});", base.GetScript(), _clientId, _key, _pickerItems);
		}

		public string GetCreateScript()
		{
			return GetScript();
		}
	}

	private readonly List<string> _stackWebPartZoneIds = new List<string>();

	private static readonly string _serverConnectionManagerId = "_ServerConnectionManager_";

	private IWebPartManagerInteraction _webPartManagerInteraction;

	private List<ClientParameterRecord> _postBackClientParameterRecords;

	private Dictionary<string, Dictionary<string, string>> _postBackClientViewState;

	private bool _isPostBackDataLoaded;

	private ConditionalVisibilityAction _conditionalVisibilityAction;

	private Dictionary<string, IClientConnectable> _registeredClientConnectableHashtable = new Dictionary<string, IClientConnectable>();

	private Dictionary<string, ClientParameterRecord> _parameterHashtable = new Dictionary<string, ClientParameterRecord>();

	private ClientConnectionManagerRecord _clientConnectionManagerRecord;

	public override string ID => _serverConnectionManagerId;

	protected string ParameterSelectionsElementId => ID + "ParameterSelections";

	protected string ViewStateElementId => ID + "ViewState";

	public static ServerConnectionManager EnsureServerConnectionManager(SPWebPartManager manager)
	{
		if (manager == null)
		{
			throw new ArgumentNullException("manager");
		}
		if (((Control)(object)manager).Page == null)
		{
			throw new ArgumentNullException("manager.Page");
		}
		if (((Control)(object)manager).Page.Form == null)
		{
			throw new ArgumentNullException("manager.Page.Form");
		}
		IDictionary items = ((Control)(object)manager).Page.Items;
		ServerConnectionManager serverConnectionManager = null;
		try
		{
			serverConnectionManager = items[typeof(ServerConnectionManager)] as ServerConnectionManager;
		}
		catch
		{
		}
		if (serverConnectionManager == null)
		{
			serverConnectionManager = new ServerConnectionManager(new WebPartManagerInteraction(manager));
			items[typeof(ServerConnectionManager)] = serverConnectionManager;
			((Control)(object)manager).Page.Form.Controls.Add(serverConnectionManager);
		}
		return serverConnectionManager;
	}

	public static void RegisterClientConnectable(SPWebPartManager manager, IClientConnectable client, ClientConnectionManagerRecord clientConnectionManagerRecord)
	{
		ServerConnectionManager serverConnectionManager = EnsureServerConnectionManager(manager);
		serverConnectionManager.LoadClientConnectionManagerRecord(clientConnectionManagerRecord);
		serverConnectionManager.LoadPostBackData();
		serverConnectionManager.RegisterClientConnectable(client);
	}

	public static void RegisterStackedZone(SPWebPartManager manager, string zoneId)
	{
		EnsureServerConnectionManager(manager).RegisterZoneAsStacked(zoneId);
	}

	public static void SetThreadCultures()
	{
		ServerUtils.SetThreadCultures();
	}

	private void RegisterZoneAsStacked(string zoneId)
	{
		if (!_stackWebPartZoneIds.Contains(zoneId))
		{
			_stackWebPartZoneIds.Add(zoneId);
		}
	}

	public ServerConnectionManager(IWebPartManagerInteraction webPartManagerInteraction)
	{
		_webPartManagerInteraction = webPartManagerInteraction;
		ServerUtils.SetThreadCultures();
	}

	private void LoadPostBackData()
	{
		if (!Page.IsPostBack || _isPostBackDataLoaded)
		{
			return;
		}
		string text = Page.Request.Form[ParameterSelectionsElementId];
		string text2 = Page.Request.Form[ViewStateElementId];
		if (text != null || text2 != null)
		{
			_isPostBackDataLoaded = true;
			if (text == null)
			{
				throw new ArgumentNullException("The client parameters selected-values state is missing.");
			}
			text = text.TrimEnd(',');
			if (text2 == null)
			{
				throw new ArgumentNullException("The client view-state is missing.");
			}
			text2 = text2.TrimEnd(',');
			DeserializePostBackData(text, text2);
		}
	}

	protected void DeserializePostBackData(string parameterSelectionsJavascript, string viewStateJavascript)
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		try
		{
			if (string.IsNullOrEmpty(parameterSelectionsJavascript))
			{
				_postBackClientParameterRecords = new List<ClientParameterRecord>();
			}
			else
			{
				_postBackClientParameterRecords = javaScriptSerializer.Deserialize<List<ClientParameterRecord>>(parameterSelectionsJavascript);
			}
		}
		catch (Exception exception)
		{
			throw WebPartException.BadClientParameterSelectionsSerialization(exception);
		}
		if (_postBackClientParameterRecords == null)
		{
			throw WebPartException.BadClientParameterSelectionsSerialization();
		}
		try
		{
			if (string.IsNullOrEmpty(viewStateJavascript))
			{
				_postBackClientViewState = new Dictionary<string, Dictionary<string, string>>();
			}
			else
			{
				_postBackClientViewState = javaScriptSerializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(viewStateJavascript);
			}
		}
		catch (Exception exception2)
		{
			throw WebPartException.BadClientViewStateSerialization(exception2);
		}
		if (_postBackClientViewState == null)
		{
			throw WebPartException.BadClientViewStateSerialization();
		}
	}

	protected void LoadPostBackProviderParameterSelections(IClientConnectable client)
	{
		if (_postBackClientParameterRecords == null)
		{
			return;
		}
		Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
		foreach (ClientParameterRecord postBackClientParameterRecord in _postBackClientParameterRecords)
		{
			if (postBackClientParameterRecord.ProviderId == client.ID)
			{
				dictionary.Add(postBackClientParameterRecord.Name, postBackClientParameterRecord.Selections);
			}
		}
		if (dictionary.Count > 0)
		{
			client.LoadProviderSelections(dictionary);
		}
	}

	protected void LoadPostBackViewState(IClientConnectable client)
	{
		if (_postBackClientViewState != null && _postBackClientViewState.TryGetValue(client.ID, out var value) && value.Count > 0)
		{
			client.LoadClientViewState(value);
		}
	}

	protected void RegisterClientConnectable(IClientConnectable client)
	{
		if (!_registeredClientConnectableHashtable.ContainsKey(client.ID))
		{
			_registeredClientConnectableHashtable.Add(client.ID, client);
			LoadPostBackProviderParameterSelections(client);
			LoadPostBackViewState(client);
		}
	}

	protected IClientConnectable FindRegisteredClientConnectable(string webPartId)
	{
		if (_registeredClientConnectableHashtable.TryGetValue(webPartId, out var value))
		{
			return value;
		}
		return null;
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		Page.PreRenderComplete += Page_PreRenderComplete;
		if (ServerUrl.CompatibilityLevel == 14)
		{
			InternalHelper.AddScript(Page, "Microsoft.PerformancePoint.Scorecards.Script.Resources.DashboardFramework.js", typeof(ScriptDependency).Assembly.FullName);
		}
		InternalHelper.AddScript(Page, "Microsoft.PerformancePoint.Scorecards.Script.Resources.ScriptResources.js", typeof(ScriptDependency).Assembly.FullName);
	}

	private void Page_PreRenderComplete(object sender, EventArgs e)
	{
		_conditionalVisibilityAction = new ConditionalVisibilityAction(_webPartManagerInteraction.WebParts, _webPartManagerInteraction.WebPartConnections);
		_conditionalVisibilityAction.Execute();
		foreach (string stackWebPartZoneId in _stackWebPartZoneIds)
		{
			new StackedZoneAction(_webPartManagerInteraction, stackWebPartZoneId).Execute();
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		SetThreadCultures();
		base.Render(writer);
		string parameterSelectionsElementId = ParameterSelectionsElementId;
		writer.AddAttribute(HtmlTextWriterAttribute.Type, "hidden");
		writer.AddAttribute(HtmlTextWriterAttribute.Id, parameterSelectionsElementId);
		writer.AddAttribute(HtmlTextWriterAttribute.Name, parameterSelectionsElementId);
		writer.AddAttribute(HtmlTextWriterAttribute.Value, "");
		writer.RenderBeginTag(HtmlTextWriterTag.Input);
		writer.RenderEndTag();
		parameterSelectionsElementId = ViewStateElementId;
		writer.AddAttribute(HtmlTextWriterAttribute.Type, "hidden");
		writer.AddAttribute(HtmlTextWriterAttribute.Id, parameterSelectionsElementId);
		writer.AddAttribute(HtmlTextWriterAttribute.Name, parameterSelectionsElementId);
		writer.AddAttribute(HtmlTextWriterAttribute.Value, "");
		writer.RenderBeginTag(HtmlTextWriterTag.Input);
		writer.RenderEndTag();
		ApplyButtonType applyButtonType = GetApplyButtonType();
		if (applyButtonType == ApplyButtonType.PpsOnly)
		{
			RegisterMOSSApplyFiltersClientSideScript();
		}
		SPPageContentManager.RegisterStartupScript(Page, GetType(), ID, ClientConnectionManagerJavascript(applyButtonType != ApplyButtonType.None));
		if (SQMRecorder.CheckForSQM())
		{
			ReportToSQM();
		}
	}

	private void RegisterMOSSApplyFiltersClientSideScript()
	{
		SPPageContentManager.RegisterStartupScript(Page, GetType(), ID + "_MOSSApplyButtonHook", "function " + ApplyFiltersWebPart.ApplyFiltersClientSideScriptName + "(personalizeChoices)\r\n                {\r\n                    if (personalizeChoices) \r\n                    { \r\n                        return false;   \r\n                    } \r\n                    PPSMA.ClientConnectionManager.get_instance().applyRegisteredFilterChanges(); \r\n                    return true;\r\n                }");
	}

	private string ClientConnectionManagerJavascript(bool applyButtonPresent)
	{
		StringBuilder stringBuilder = new StringBuilder();
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		javaScriptSerializer.MaxJsonLength = int.MaxValue;
		stringBuilder.AppendLine("if (document.images) {");
		stringBuilder.AppendLine("if(!window.imageCache) { window.imageCache = []; }");
		stringBuilder.AppendLine("window.imageCache[\"loading\"] = new Image(24,24);");
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "window.imageCache[\"loading\"].src = \"/_layouts/{0}/images/progress-circle-24.gif\";", new object[1] { ServerUrl.CompatibilityLevel });
		stringBuilder.AppendLine("window.imageCache[\"loading2\"] = new Image(24,24);");
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "window.imageCache[\"loading2\"].src = \"{0}\";", new object[1] { ServerUrl.ImagesItem("progress-circle-24.gif") });
		stringBuilder.AppendLine("}");
		if (ServerUrl.CompatibilityLevel == 14)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "PPSMA.ClientConnectionManager.get_instance().initialize({0});", new object[1] { javaScriptSerializer.Serialize(CreateClientConnectionManagerRecord(applyButtonPresent)) });
		}
		else
		{
			stringBuilder.Append("ExecuteOrDelayUntilScriptLoaded(function() {");
			foreach (ClientWebPart.PartScriptControlDescriptor partDescriptor in GetPartDescriptors())
			{
				stringBuilder.Append(partDescriptor.GetCreateScript());
			}
			stringBuilder.Append("NotifyEventAndExecuteWaitingJobs('_ppsClientWebPartsLoaded');");
			foreach (StackPartControlDescriptor stackPartDescriptor in GetStackPartDescriptors())
			{
				stringBuilder.Append(stackPartDescriptor.GetCreateScript());
			}
			stringBuilder.Append("NotifyEventAndExecuteWaitingJobs('_ppsStackWebPartsLoaded');");
			stringBuilder.Append("}, 'dashboardframework.js');");
			stringBuilder.Append("EnsureScript('dashboardframework.js', typeof(PPSMA.ClientWebPart));");
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "ExecuteOrDelayUntilEventNotified(function() {{PPSMA.ClientConnectionManager.get_instance().initialize({0});}}, '_ppsClientWebPartsLoaded');", new object[1] { javaScriptSerializer.Serialize(CreateClientConnectionManagerRecord(applyButtonPresent)) });
		}
		return stringBuilder.ToString();
	}

	protected ClientConnectionManagerRecord CreateClientConnectionManagerRecord(bool applyButtonPresent)
	{
		ClientConnectionManagerRecord clientConnectionManagerRecord;
		if (_clientConnectionManagerRecord != null)
		{
			clientConnectionManagerRecord = _clientConnectionManagerRecord;
		}
		else
		{
			clientConnectionManagerRecord = new ClientConnectionManagerRecord();
			CreateClientWebPartRecords(clientConnectionManagerRecord);
			CreateConnectionRecords(clientConnectionManagerRecord, FindClientProviderConnections());
			CreateConditionalVisibilityRecord(clientConnectionManagerRecord);
			clientConnectionManagerRecord.RenderWebPartContentUri = ServerUrl.RenderingWebServiceApi("RenderWebPartContent");
			clientConnectionManagerRecord.SaveParameterSelectionUri = ServerUrl.RenderingWebServiceApi("UpdateProviderSelections");
			clientConnectionManagerRecord.ParameterSelectionsElementId = ParameterSelectionsElementId;
			clientConnectionManagerRecord.ViewStateElementId = ViewStateElementId;
			if (applyButtonPresent)
			{
				clientConnectionManagerRecord.AutoApplyFilterUpdates = false;
				clientConnectionManagerRecord.SaveUserFilterChoices = false;
				clientConnectionManagerRecord.ActivateApplyButtonFunction = ApplyFiltersWebPart.SetApplyFiltersActiveScriptName;
			}
			else
			{
				clientConnectionManagerRecord.AutoApplyFilterUpdates = true;
				clientConnectionManagerRecord.SaveUserFilterChoices = true;
			}
		}
		return clientConnectionManagerRecord;
	}

	private ApplyButtonType GetApplyButtonType()
	{
		bool flag = false;
		bool flag2 = false;
		if (_webPartManagerInteraction != null)
		{
			foreach (WebPart webPart in _webPartManagerInteraction.WebParts)
			{
				if (webPart is ApplyFiltersWebPart)
				{
					if (!flag)
					{
						ApplyFiltersWebPart applyFiltersWebPart = (ApplyFiltersWebPart)(object)webPart;
						if (applyFiltersWebPart.ShowApplyFiltersButton)
						{
							flag = true;
						}
					}
				}
				else if (webPart is UserInputFilterWebPart && !flag2)
				{
					UserInputFilterWebPart userInputFilterWebPart = (UserInputFilterWebPart)(object)webPart;
					if (userInputFilterWebPart.FilterConfigured && userInputFilterWebPart.FilterConnected)
					{
						flag2 = true;
					}
				}
			}
		}
		if (!flag)
		{
			return ApplyButtonType.None;
		}
		if (!flag2)
		{
			return ApplyButtonType.PpsOnly;
		}
		return ApplyButtonType.Mixed;
	}

	protected void CreateClientWebPartRecords(ClientConnectionManagerRecord connectionManagerRecord)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		foreach (KeyValuePair<string, IClientConnectable> item in _registeredClientConnectableHashtable)
		{
			IClientConnectable value = item.Value;
			connectionManagerRecord.WebPartRecords.Add(new ClientWebPartRecord(value));
			if (!value.IsProviderSelectionsViewState)
			{
				continue;
			}
			foreach (KeyValuePair<string, List<string>> item2 in value.SaveProviderParameterSelections())
			{
				CreateProviderParameterRecord(connectionManagerRecord, value, item2.Key);
			}
		}
	}

	protected void CreateConnectionRecords(ClientConnectionManagerRecord connectionManagerRecord, List<ClientConnection> clientConnections)
	{
		foreach (ClientConnection clientConnection in clientConnections)
		{
			connectionManagerRecord.ConnectionRecords.Add(clientConnection.Record);
			IClientConnectable provider = clientConnection.Provider;
			ClientParameterRecord val = CreateProviderParameterRecord(connectionManagerRecord, provider, clientConnection.ProviderParameterName);
			if (!clientConnection.IsConsumerClientConnectable)
			{
				val.UpdateAction = (ClientParameterUpdateAction)1;
			}
			if (clientConnection.IsConsumerClientConnectable)
			{
				CreateConnectionTransformerRecord(connectionManagerRecord, clientConnection.Transformer);
			}
		}
	}

	protected ClientParameterRecord CreateProviderParameterRecord(ClientConnectionManagerRecord connectionManagerRecord, IClientConnectable provider, string parameterName)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		string key = provider.ID + parameterName;
		if (_parameterHashtable.TryGetValue(key, out var value))
		{
			return value;
		}
		Dictionary<string, List<string>> dictionary = provider.SaveProviderParameterSelections();
		if (dictionary.TryGetValue(parameterName, out var value2))
		{
			value = new ClientParameterRecord(provider.ID, parameterName, value2);
			_parameterHashtable.Add(key, value);
			connectionManagerRecord.ParameterRecords.Add(value);
		}
		return value;
	}

	protected void CreateConnectionTransformerRecord(ClientConnectionManagerRecord clientConnectionManagerRecord, IClientConnectableTransformer transformer)
	{
		List<ClientTransformerRecord> transformerRecords = clientConnectionManagerRecord.TransformerRecords;
		ClientTransformerRecord clientTransformerRecord = transformerRecords.Find((ClientTransformerRecord record) => record.Id == transformer.ID);
		if (clientTransformerRecord == null)
		{
			transformerRecords.Add(new ClientTransformerRecord(transformer));
		}
	}

	protected void CreateConditionalVisibilityRecord(ClientConnectionManagerRecord record)
	{
		record.ConditionalVisibilityRecord = _conditionalVisibilityAction.ConditionalVisibilityRecord;
		List<ClientVisibilityConnectionRecord> visibilityConnectionRecords = record.ConditionalVisibilityRecord.VisibilityConnectionRecords;
		foreach (ClientVisibilityConnectionRecord item in visibilityConnectionRecords)
		{
			IClientConnectable val = FindRegisteredClientConnectable(item.ProviderId);
			if (val != null)
			{
				ClientParameterRecord val2 = CreateProviderParameterRecord(record, val, item.ProviderParameterName);
				if (!item.IsClientConnectable)
				{
					val2.UpdateAction = (ClientParameterUpdateAction)1;
				}
			}
		}
	}

	protected List<ClientConnection> FindClientProviderConnections()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		List<ClientConnection> list = new List<ClientConnection>();
		foreach (SPWebPartConnection item in (CollectionBase)(object)_webPartManagerInteraction.WebPartConnections)
		{
			SPWebPartConnection val = item;
			if (!_registeredClientConnectableHashtable.ContainsKey(val.ProviderID))
			{
				continue;
			}
			if (!(val.Transformer is IClientConnectableTransformer clientConnectableTransformer))
			{
				throw WebPartException.MissingClientConnectableTransformer(val.Provider.DisplayTitle, val.Consumer.DisplayTitle);
			}
			foreach (string inUseParameterName in clientConnectableTransformer.InUseParameterNames)
			{
				list.Add(new ClientConnection(val, inUseParameterName));
			}
		}
		return list;
	}

	private void LoadClientConnectionManagerRecord(ClientConnectionManagerRecord clientConnectionManagerRecord)
	{
		_clientConnectionManagerRecord = clientConnectionManagerRecord;
	}

	private void ReportToSQM()
	{
		try
		{
			SQMRecorder.RecordSQMDashboardData((SqmEvent)2);
			ApplyButtonType applyButtonType = GetApplyButtonType();
			ClientConnectionManagerRecord clientConnectionManagerRecord = CreateClientConnectionManagerRecord(applyButtonType != ApplyButtonType.None);
			if (clientConnectionManagerRecord == null)
			{
				return;
			}
			uint[] sqmValues = new uint[7];
			foreach (ClientWebPartRecord webPartRecord in clientConnectionManagerRecord.WebPartRecords)
			{
				BuildSQMValues(webPartRecord, ref sqmValues);
			}
			sqmValues[5] = (uint)clientConnectionManagerRecord.ConnectionRecords.Count;
			SQMRecorder.RecordSQMDashboardData((SqmEvent)4, sqmValues);
		}
		catch
		{
		}
	}

	private void BuildSQMValues(ClientWebPartRecord webpart, ref uint[] sqmValues)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		if (webpart.AssemblyQualifiedName.Contains("FilterWebPart"))
		{
			sqmValues[0] = sqmValues[0] + 1;
		}
		else if (webpart.AssemblyQualifiedName.Contains("ScorecardWebPart"))
		{
			sqmValues[1] = sqmValues[1] + 1;
		}
		else
		{
			if (!webpart.AssemblyQualifiedName.Contains("ReportViewWebPart"))
			{
				return;
			}
			RepositoryLocation val = new RepositoryLocation(webpart.Configuration.ToString());
			ReportView reportView = SPDataStore.GlobalDataStore.GetReportView(val);
			if (reportView != null)
			{
				switch (reportView.SubTypeId)
				{
				case "AnalyticChart":
					sqmValues[2] = sqmValues[2] + 1;
					break;
				case "OLAPGrid":
					sqmValues[3] = sqmValues[3] + 1;
					break;
				default:
					sqmValues[4] = sqmValues[4] + 1;
					break;
				}
			}
		}
	}

	internal static void RegisterScriptDescriptor(ClientWebPart.PartScriptControlDescriptor descriptor)
	{
		List<ClientWebPart.PartScriptControlDescriptor> partDescriptors = GetPartDescriptors();
		partDescriptors.Add(descriptor);
	}

	private static List<ClientWebPart.PartScriptControlDescriptor> GetPartDescriptors()
	{
		List<ClientWebPart.PartScriptControlDescriptor> list = (List<ClientWebPart.PartScriptControlDescriptor>)HttpContext.Current.Items["_ppsPartDescriptors"];
		if (list == null)
		{
			list = new List<ClientWebPart.PartScriptControlDescriptor>();
			HttpContext.Current.Items["_ppsPartDescriptors"] = list;
		}
		return list;
	}

	internal static void RegisterStackPartDescriptor(StackPartControlDescriptor descriptor)
	{
		List<StackPartControlDescriptor> stackPartDescriptors = GetStackPartDescriptors();
		stackPartDescriptors.Add(descriptor);
	}

	private static List<StackPartControlDescriptor> GetStackPartDescriptors()
	{
		List<StackPartControlDescriptor> list = (List<StackPartControlDescriptor>)HttpContext.Current.Items["_ppsStackPartDescriptors"];
		if (list == null)
		{
			list = new List<StackPartControlDescriptor>();
			HttpContext.Current.Items["_ppsStackPartDescriptors"] = list;
		}
		return list;
	}
}
