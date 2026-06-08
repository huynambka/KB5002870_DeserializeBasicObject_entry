using System;
using System.Activities;
using System.Activities.XamlIntegration;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using System.Xaml;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Workflow;
using Microsoft.SharePoint.WorkflowServices;
using Microsoft.SharePoint.WorkflowUtil;

namespace Microsoft.Office.Workflow;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class IniWrkflIPPage : LayoutsPageBase
{
	protected XmlFormView XmlFormControl;

	protected SPList List;

	protected SPListItem m_listItem;

	protected string m_listItemName;

	protected string m_listItemUrl;

	protected string m_workflowName;

	protected string m_formData;

	protected bool m_isSubmitted;

	protected bool m_isAutogenForm;

	protected bool m_disableCalculationsOnInit;

	protected bool m_isWorkflowOnSharePoint;

	protected SPWorkflowAssociation m_assocTemplate;

	protected SPWorkflowTemplate m_baseTemplate;

	protected WorkflowServicesManager m_workflowManager;

	protected WorkflowDeploymentService m_workflowDeploymentService;

	protected WorkflowDefinition m_workflowDefinition;

	protected WorkflowSubscription m_workflowSubscription;

	protected override void OnInit(EventArgs e)
	{
		try
		{
			((UnsecuredLayoutsPageBase)this).OnInit(e);
		}
		catch
		{
		}
		XmlFormControl.Initialize += XmlFormControl_Initialize;
		XmlFormControl.SubmitToHost += XmlFormControl_OnSubmitToHost;
		XmlFormControl.Close += XmlFormControl_OnClose;
	}

	private SPWorkflowAssociation GetWorkflowAssociation(Guid associationId)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		SPWeb web = ((UnsecuredLayoutsPageBase)this).Web;
		if (web == null)
		{
			return null;
		}
		ArrayList arrayList = new ArrayList();
		arrayList.Add(web.WorkflowAssociations);
		foreach (SPWorkflowAssociationCollection item in arrayList)
		{
			SPWorkflowAssociationCollection val = item;
			SPWorkflowAssociation val2 = null;
			if (associationId != Guid.Empty)
			{
				val2 = val[associationId];
			}
			if (val2 != null)
			{
				return val2;
			}
		}
		return null;
	}

	protected override void OnLoad(EventArgs ea)
	{
		((LayoutsPageBase)this).OnLoad(ea);
		XmlFormControl.ShowHeader = false;
		XmlFormControl.ShowFooter = false;
		m_isWorkflowOnSharePoint = ((Page)this).Request.Params["WF4"] == null || ((Page)this).Request.Params["WF4"] == "0";
		if (m_isWorkflowOnSharePoint)
		{
			LoadFromWorkflowAssociation();
		}
		else
		{
			LoadFromWorkflowSubscription();
		}
	}

	protected void LoadFromWorkflowAssociation()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Invalid comparison between Unknown and I4
		List = SPContext.Current.List;
		Guid guid = new Guid(((Page)this).Request.Params["TemplateID"]);
		if (List != null)
		{
			m_listItem = List.GetItemById(Convert.ToInt32(((Page)this).Request.Params["ID"], CultureInfo.InvariantCulture));
			if (m_listItem != null)
			{
				m_assocTemplate = SPWorkflowAssociationCollection.GetAssociationForListItemById(m_listItem, guid);
				((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)m_listItem;
			}
		}
		else
		{
			m_assocTemplate = GetWorkflowAssociation(guid);
		}
		if (m_assocTemplate == null)
		{
			throw new SPException(GetLocString("IniWrkfl_MissingAssociationError"));
		}
		m_baseTemplate = m_assocTemplate.BaseTemplate;
		m_workflowName = m_assocTemplate.Name;
		m_formData = m_assocTemplate.AssociationData;
		string text = m_assocTemplate["Visibility"] as string;
		if (!string.IsNullOrEmpty(text) && (string.Compare(text, "public", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(text, "rootpublic", StringComparison.OrdinalIgnoreCase) == 0))
		{
			m_disableCalculationsOnInit = true;
		}
		if (List != null)
		{
			if (m_listItem.File == null)
			{
				m_listItemUrl = m_listItem.ParentList.Forms[(PAGETYPE)4].ServerRelativeUrl + "?ID=" + ((SPItem)m_listItem).ID.ToString(CultureInfo.InvariantCulture);
			}
			else
			{
				m_listItemUrl = ((UnsecuredLayoutsPageBase)this).Web.Url + "/" + m_listItem.File.Url;
			}
		}
		string text2 = (string)m_baseTemplate["Instantiation_FormURI"];
		if (!string.IsNullOrEmpty(text2))
		{
			if (text2.EndsWith(".xsn", StringComparison.OrdinalIgnoreCase))
			{
				if (text2.StartsWith("~", StringComparison.OrdinalIgnoreCase))
				{
					XmlFormControl.XsnLocation = SPUtility.GetServerRelativeUrlFromPrefixedUrl(text2);
				}
				else if (!text2.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					XmlFormControl.XsnLocation = ((UnsecuredLayoutsPageBase)this).Web.Url + "/" + text2;
				}
				else
				{
					XmlFormControl.XsnLocation = ((UnsecuredLayoutsPageBase)this).Web.Site.Url + text2;
				}
				m_isAutogenForm = true;
			}
			else
			{
				XmlFormControl.XsnLocation = IPPage.GetLocalizedFormUrn(text2, ((UnsecuredLayoutsPageBase)this).Web);
			}
		}
		else
		{
			string text3 = (string)m_baseTemplate["Instantiation_FormURN"];
			if (string.IsNullOrEmpty(text3))
			{
				throw new SPException(GetLocString("MultiPages_NoFormURNError"));
			}
			XmlFormControl.XsnLocation = IPPage.GetLocalizedFormUrn(text3, ((UnsecuredLayoutsPageBase)this).Web);
		}
		XmlFormControl.DataConnectionBaseUrl = new Uri(((UnsecuredLayoutsPageBase)this).Web.Url);
		if (List != null)
		{
			if ((int)List.BaseType == 1)
			{
				m_listItemName = m_listItem.Name;
				int num = m_listItemName.LastIndexOf('.');
				if (num > 0)
				{
					m_listItemName = m_listItemName.Substring(0, num);
				}
			}
			else
			{
				m_listItemName = m_listItem.Title;
			}
		}
		m_isSubmitted = false;
		((Control)(object)this).DataBind(raiseOnDataBinding: true);
	}

	protected void LoadFromWorkflowSubscription()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		SPWeb web = ((UnsecuredLayoutsPageBase)this).Web;
		if (web == null)
		{
			return;
		}
		m_workflowManager = new WorkflowServicesManager(web);
		if (!m_workflowManager.IsConnected)
		{
			return;
		}
		List = SPContext.Current.List;
		string text = ((Page)this).Request.Params["TemplateID"];
		Guid result = Guid.Empty;
		if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out result))
		{
			WorkflowSubscriptionService workflowSubscriptionService = m_workflowManager.GetWorkflowSubscriptionService();
			if (workflowSubscriptionService == null)
			{
				throw new NotConnectedException();
			}
			m_workflowSubscription = workflowSubscriptionService.GetSubscription(result);
		}
		if (m_workflowSubscription == null)
		{
			return;
		}
		m_workflowDeploymentService = m_workflowManager.GetWorkflowDeploymentService();
		if (m_workflowDeploymentService == null)
		{
			throw new NotConnectedException();
		}
		m_workflowDefinition = m_workflowDeploymentService.GetDefinition(m_workflowSubscription.DefinitionId);
		if (m_workflowDefinition == null)
		{
			return;
		}
		m_workflowName = m_workflowDefinition.DisplayName;
		if (m_workflowSubscription.PropertyDefinitions.ContainsKey("FormData"))
		{
			m_formData = m_workflowSubscription.PropertyDefinitions["FormData"];
		}
		if (string.IsNullOrEmpty(m_formData) && m_workflowDefinition.Properties.ContainsKey("FormData"))
		{
			m_formData = m_workflowDefinition.Properties["FormData"];
		}
		if (string.IsNullOrEmpty(m_formData))
		{
			m_formData = null;
		}
		string text2 = null;
		if (m_workflowDefinition.Properties.ContainsKey("Visibility"))
		{
			text2 = m_workflowDefinition.Properties["Visibility"];
		}
		if (!string.IsNullOrEmpty(text2) && string.Compare(text2, "public", StringComparison.OrdinalIgnoreCase) == 0)
		{
			m_disableCalculationsOnInit = true;
		}
		string text3 = null;
		if (m_workflowDefinition.Properties.ContainsKey("InstantiationFormUrl"))
		{
			text3 = m_workflowDefinition.Properties["InstantiationFormUrl"];
		}
		if (!string.IsNullOrEmpty(text3) && text3.EndsWith(".xsn", StringComparison.OrdinalIgnoreCase))
		{
			if (text3.StartsWith("~", StringComparison.OrdinalIgnoreCase))
			{
				XmlFormControl.XsnLocation = SPUtility.GetServerRelativeUrlFromPrefixedUrl(text3);
			}
			else if (!text3.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				XmlFormControl.XsnLocation = ((UnsecuredLayoutsPageBase)this).Web.Url + "/" + text3;
			}
			else
			{
				XmlFormControl.XsnLocation = ((UnsecuredLayoutsPageBase)this).Web.Site.Url + text3;
			}
			m_isAutogenForm = true;
			XmlFormControl.DataConnectionBaseUrl = new Uri(((UnsecuredLayoutsPageBase)this).Web.Url);
			m_isSubmitted = false;
			((Control)(object)this).DataBind(raiseOnDataBinding: true);
		}
	}

	protected void XmlFormControl_Initialize(object sender, InitializeEventArgs ea)
	{
		if (m_isAutogenForm && m_disableCalculationsOnInit)
		{
			XmlFormControl.DisableOnInitCalculations();
		}
		if (m_formData != null)
		{
			IPPage.PopulateDataObject(XmlFormControl.XmlForm.DataSources[""], m_formData);
		}
		DataSource val = IPPage.FindDataObject(XmlFormControl.XmlForm.DataSources, "Context");
		if (val != null)
		{
			List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
			list.Add(new KeyValuePair<string, string>("isRunAtServer", "true"));
			list.Add(new KeyValuePair<string, string>("isStartWorkflow", "true"));
			list.Add(new KeyValuePair<string, string>("provideAllFields", "true"));
			list.Add(new KeyValuePair<string, string>("siteUrl", ((UnsecuredLayoutsPageBase)this).Web.Url));
			IPPage.PopulateDataObject(val, "Context", list);
		}
	}

	protected void XmlFormControl_OnSubmitToHost(object sender, SubmitToHostEventArgs e)
	{
		XPathNavigator xPathNavigator = XmlFormControl.XmlForm.DataSources[""].CreateNavigator();
		xPathNavigator.MoveToChild(XPathNodeType.Element);
		SPContext context = SPContext.GetContext(((Control)(object)this).Context);
		m_formData = Microsoft.Office.Workflow.FormUtil.NormalizeDateTime(context, xPathNavigator.OuterXml);
		m_isSubmitted = true;
	}

	protected void XmlFormControl_OnClose(object sender, EventArgs e)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		string text = ((List != null) ? List.DefaultViewUrl : ((UnsecuredLayoutsPageBase)this).Web.Url);
		if (!m_isSubmitted)
		{
			SPUtility.Redirect(text, (SPRedirectFlags)16, ((Control)(object)this).Context);
		}
		string text2 = null;
		if (!SPUtility.DetermineRedirectUrl(text, (SPRedirectFlags)80, ((Control)(object)this).Context, (string)null, ref text2))
		{
			text2 = text;
		}
		if (string.IsNullOrEmpty(text2) && List == null)
		{
			text2 = ((UnsecuredLayoutsPageBase)this).Web.Url + "/" + SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web) + "/Workflow.aspx";
		}
		SPLongOperation val = new SPLongOperation((Page)(object)this);
		try
		{
			val.LeadingHTML = (string)((TemplateControl)this).GetGlobalResourceObject("wss", "IniWrkfl_PreGears");
			val.Begin();
			try
			{
				if (m_isWorkflowOnSharePoint)
				{
					StartWorkflowWithAssociation();
				}
				else
				{
					StartWorkflowWithSubscription();
				}
			}
			catch (Exception ex)
			{
				if (ex is UnauthorizedAccessException)
				{
					SPUtility.HandleAccessDenied(ex);
				}
				SPException ex2 = (SPException)(object)((ex is SPException) ? ex : null);
				string text3 = ((ex2 != null && ex2.ErrorCode == -2130575205) ? SPResource.GetString("WorkflowFailedAlreadyRunningMessage", new object[0]) : ((ex2 != null && ex2.ErrorCode == -2130575339) ? SPResource.GetString("ListVersionMismatch", new object[0]) : ((ex2 == null || (ex2.ErrorCode != -2130575338 && ex2.ErrorCode != -2130575306 && ex2.ErrorCode != -2130575282 && ex2.ErrorCode != -2130575258 && ex2.ErrorCode != -2130575223)) ? SPResource.GetString("WorkflowFailedStartMessage", new object[0]) : ((Exception)(object)ex2).Message)));
				SPUtility.TransferToErrorPage(text3);
			}
			if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
			{
				((LayoutsPageBase)this).SendResponseForPopUI();
			}
			else
			{
				val.End(text2, (SPRedirectFlags)1, ((Control)(object)this).Context, (string)null);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected void StartWorkflowWithAssociation()
	{
		if (m_listItem != null)
		{
			((UnsecuredLayoutsPageBase)this).Web.Site.WorkflowManager.StartWorkflow(m_listItem, m_assocTemplate, m_formData);
		}
		else
		{
			((UnsecuredLayoutsPageBase)this).Web.Site.WorkflowManager.StartWorkflow((object)null, m_assocTemplate, m_formData, (SPWorkflowRunOptions)1);
		}
	}

	protected void StartWorkflowWithSubscription()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		IDictionary<string, object> dictionary = GenerateParametersFromForm();
		WorkflowInstanceService workflowInstanceService = m_workflowManager.GetWorkflowInstanceService();
		if (workflowInstanceService == null)
		{
			throw new NotConnectedException();
		}
		workflowInstanceService.StartWorkflow(m_workflowSubscription, dictionary);
	}

	protected string GetLocString(string strName)
	{
		return (string)((TemplateControl)this).GetGlobalResourceObject("dlc", strName);
	}

	protected string getEventSource()
	{
		string text = ((UnsecuredLayoutsPageBase)this).Web.Site.ID.ToString() + "/" + ((UnsecuredLayoutsPageBase)this).Web.ID.ToString();
		if (List != null)
		{
			text = text + "/" + List.ID.ToString();
		}
		return text;
	}

	private IDictionary<string, object> GenerateParametersFromForm()
	{
		Hashtable hashtable = XmlUtil.InitXmlToHashtable(m_formData);
		IDictionary<string, object> dictionary = new Dictionary<string, object>();
		ActivityBuilder activityBuilder = null;
		string value = m_workflowDeploymentService.ValidateActivity(m_workflowDefinition.Xaml);
		if (string.IsNullOrEmpty(value))
		{
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlReader reader = XmlReader.Create(new StringReader(m_workflowDefinition.Xaml)))
				{
					xmlDocument.Load(reader);
				}
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
				xmlNamespaceManager.AddNamespace("def", "http://schemas.microsoft.com/netfx/2009/xaml/activities");
				xmlNamespaceManager.AddNamespace("x", "http://schemas.microsoft.com/winfx/2006/xaml");
				XmlNode decendantNode = xmlDocument.SelectSingleNode("/def:Activity/x:Members", xmlNamespaceManager);
				RemoveAllButSingleDecendantNode(xmlDocument, decendantNode);
				string outerXml = xmlDocument.OuterXml;
				activityBuilder = XamlServices.Load(ActivityXamlServices.CreateBuilderReader(new XamlXmlReader(new StringReader(outerXml)))) as ActivityBuilder;
			}
			catch
			{
				activityBuilder = null;
			}
		}
		if (activityBuilder == null || activityBuilder.Properties == null || activityBuilder.Properties.Count == 0 || hashtable.Count == 0)
		{
			return dictionary;
		}
		foreach (DynamicActivityProperty property in activityBuilder.Properties)
		{
			Type type = property.Type.GetGenericArguments()[0];
			if (!hashtable.Contains(property.Name))
			{
				continue;
			}
			string name = property.Name;
			object obj2;
			try
			{
				if (!AllowedTypes.IsAllowed(type))
				{
					return dictionary;
				}
				obj2 = TypeDescriptor.GetConverter(type).ConvertFromString(hashtable[name].ToString());
			}
			catch
			{
				obj2 = null;
			}
			if (obj2 == null)
			{
				obj2 = GetDefaultValueOfType(type);
			}
			if (type.Equals(typeof(DateTime)))
			{
				bool bToday = false;
				if (hashtable[name].ToString().Equals("[today]", StringComparison.OrdinalIgnoreCase))
				{
					bToday = true;
				}
				if (obj2 == null)
				{
					obj2 = DateTime.MinValue;
				}
				obj2 = FilterDateTime((DateTime)obj2, bToday);
			}
			dictionary[name] = obj2;
		}
		return dictionary;
	}

	private object GetDefaultValueOfType(Type type)
	{
		object obj = null;
		if (type.Equals(typeof(double)))
		{
			return 0;
		}
		if (type.Equals(typeof(DateTime)))
		{
			return DateTime.MinValue;
		}
		try
		{
			return TypeDescriptor.GetConverter(type).ConvertFrom(null);
		}
		catch
		{
			return null;
		}
	}

	private DateTime FilterDateTime(DateTime dt, bool bToday)
	{
		if (bToday)
		{
			return ConvertDateTimeToLocal(((UnsecuredLayoutsPageBase)this).Web, DateTime.UtcNow);
		}
		dt = ConvertDateTimeToUtc(null, dt);
		dt = ConvertDateTimeToLocal(((UnsecuredLayoutsPageBase)this).Web, dt);
		return DateTime.SpecifyKind(dt, DateTimeKind.Local);
	}

	private DateTime ConvertDateTimeToLocal(SPWeb web, DateTime dtOrig)
	{
		if (dtOrig.Kind == DateTimeKind.Local || dtOrig == DateTime.MinValue)
		{
			return dtOrig;
		}
		if (web == null)
		{
			return dtOrig.ToLocalTime();
		}
		DateTime value = web.RegionalSettings.TimeZone.UTCToLocalTime(dtOrig);
		return DateTime.SpecifyKind(value, DateTimeKind.Local);
	}

	private DateTime ConvertDateTimeToUtc(SPWeb web, DateTime dtOrig)
	{
		if (dtOrig.Kind != DateTimeKind.Local || dtOrig == DateTime.MinValue)
		{
			return dtOrig;
		}
		if (web == null)
		{
			return dtOrig.ToUniversalTime();
		}
		DateTime value = web.RegionalSettings.TimeZone.LocalTimeToUTC(dtOrig);
		return DateTime.SpecifyKind(value, DateTimeKind.Utc);
	}

	private static void RemoveAllButSingleDecendantNode(XmlNode ancestorNode, XmlNode decendantNode)
	{
		if (ancestorNode == null)
		{
			return;
		}
		XmlNode xmlNode = decendantNode;
		while (xmlNode != null && !xmlNode.ParentNode.Equals(ancestorNode))
		{
			xmlNode = xmlNode.ParentNode;
		}
		if (xmlNode == null)
		{
			return;
		}
		List<XmlNode> list = new List<XmlNode>();
		foreach (XmlNode childNode in ancestorNode.ChildNodes)
		{
			if (!childNode.Equals(xmlNode))
			{
				list.Add(childNode);
			}
		}
		foreach (XmlNode item in list)
		{
			ancestorNode.RemoveChild(item);
		}
		if (!xmlNode.Equals(decendantNode))
		{
			RemoveAllButSingleDecendantNode(xmlNode, decendantNode);
		}
	}
}
