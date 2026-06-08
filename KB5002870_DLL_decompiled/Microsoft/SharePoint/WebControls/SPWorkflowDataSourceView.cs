using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;
using Microsoft.SharePoint.WorkflowUtil;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPWorkflowDataSourceView : DataSourceView, IDisposable
{
	private SPWorkflowDataSource _owner;

	private string _baseTemplateID;

	private string _listID;

	private string _associatedTemplateID;

	private int _itemID;

	private string _fieldXml;

	private ParameterCollection _insertParameters;

	private ParameterCollection _selectParameters;

	private bool _hasInserted;

	private SPWeb _currentWeb;

	private bool _disposeOfWeb;

	public override bool CanInsert
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return !_hasInserted;
		}
	}

	public override bool CanUpdate
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return true;
		}
	}

	public override bool CanDelete
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	public override bool CanPage
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	public override bool CanSort
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	public string BaseTemplateId
	{
		get
		{
			return _baseTemplateID;
		}
		set
		{
			_baseTemplateID = value;
		}
	}

	public string AssociatedTemplateId
	{
		get
		{
			return _associatedTemplateID;
		}
		set
		{
			_associatedTemplateID = value;
		}
	}

	public string ListId
	{
		get
		{
			return _listID;
		}
		set
		{
			_listID = value;
		}
	}

	public int ItemId
	{
		get
		{
			return _itemID;
		}
		set
		{
			_itemID = value;
		}
	}

	public string FieldXml
	{
		get
		{
			return _fieldXml;
		}
		set
		{
			_fieldXml = value;
		}
	}

	public ParameterCollection SelectParameters
	{
		get
		{
			if (_selectParameters == null)
			{
				_selectParameters = new ParameterCollection();
			}
			return _selectParameters;
		}
	}

	public ParameterCollection InsertParameters
	{
		get
		{
			if (_insertParameters == null)
			{
				_insertParameters = new ParameterCollection();
			}
			return _insertParameters;
		}
	}

	private SPWeb CurrentWeb => _currentWeb;

	public SPWorkflowDataSourceView(SPWorkflowDataSource owner)
		: base(owner, "DefaultView")
	{
		_owner = owner;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDisposable.Dispose()
	{
		if (_disposeOfWeb)
		{
			_currentWeb.Dispose();
			_currentWeb = null;
		}
	}

	internal void Dispose()
	{
		((IDisposable)this).Dispose();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Select(DataSourceSelectArguments arguments, DataSourceViewSelectCallback callback)
	{
		callback(ExecuteSelect(arguments));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
	{
		string associatedTemplateId = AssociatedTemplateId;
		string baseTemplateId = BaseTemplateId;
		string listId = ListId;
		int itemId = ItemId;
		string webId = string.Empty;
		EvaluateParameters(SelectParameters, ref baseTemplateId, ref associatedTemplateId, ref listId, ref itemId, ref webId);
		SetWeb(webId);
		SPWorkflowTemplate workflowTemplate = GetWorkflowTemplate(associatedTemplateId, baseTemplateId, listId, itemId);
		if (workflowTemplate != null)
		{
			ArrayList arrayList = new ArrayList();
			InitiationParametersDescriptor initialValues = GetInitialValues(workflowTemplate);
			arrayList.Add(initialValues);
			return arrayList;
		}
		return null;
	}

	private string StringLocalTZFromDateTimeUtc(SPWeb web, DateTime dtUtc)
	{
		DateTime dateTime = dtUtc;
		if (web != null)
		{
			SPRegionalSettings regionalSettings = web.RegionalSettings;
			if (SPContext.Current != null)
			{
				regionalSettings = SPContext.Current.RegionalSettings;
			}
			dateTime = regionalSettings.TimeZone.UTCToLocalTime(dtUtc).ToUniversalTime();
		}
		return dateTime.ToString("u", CultureInfo.InvariantCulture);
	}

	private string StringUtcFromDateTimeWebLocalTZ(SPWeb web, DateTime dtWebLocalTz)
	{
		DateTime dateTime = dtWebLocalTz;
		if (web != null)
		{
			SPRegionalSettings regionalSettings = web.RegionalSettings;
			if (SPContext.Current != null)
			{
				regionalSettings = SPContext.Current.RegionalSettings;
			}
			dateTime = regionalSettings.TimeZone.LocalTimeToUTC(dtWebLocalTz);
		}
		return dateTime.ToString("u", CultureInfo.InvariantCulture);
	}

	private InitiationParametersDescriptor GetInitialValues(SPWorkflowTemplate particular)
	{
		string s = (string)particular["Instantiation_FieldML"];
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/Fields/Field");
		IEnumerator enumerator = xmlNodeList.GetEnumerator();
		InitiationParametersDescriptor initiationParametersDescriptor = new InitiationParametersDescriptor();
		while (enumerator.MoveNext())
		{
			XmlNode xmlNode = (XmlNode)enumerator.Current;
			if (!(xmlNode is XmlElement xmlElement))
			{
				continue;
			}
			string attribute = xmlElement.GetAttribute("Name");
			string attribute2 = xmlElement.GetAttribute("Type");
			XmlNode xmlNode2 = xmlElement.SelectSingleNode("Default");
			string text;
			if (xmlNode2 != null)
			{
				text = XmlUtil.XmlValueDecode(xmlNode2.InnerText);
				if (string.Compare(attribute2, "DateTime", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					DateTime minValue = DateTime.MinValue;
					minValue = ((string.Compare(text, "[today]", ignoreCase: true, CultureInfo.InvariantCulture) != 0) ? ((DateTime)TypeDescriptor.GetConverter(typeof(DateTime)).ConvertFromString(null, CultureInfo.InvariantCulture, text)).ToUniversalTime() : DateTime.UtcNow);
					text = ((SPContext.Current == null) ? minValue.ToString("u", CultureInfo.InvariantCulture) : StringLocalTZFromDateTimeUtc(CurrentWeb, minValue));
				}
			}
			else
			{
				text = string.Empty;
			}
			initiationParametersDescriptor.Add(attribute, attribute2, text);
		}
		return initiationParametersDescriptor;
	}

	private SPWorkflowTemplate GetWorkflowTemplate(string associatedTemplateId, string baseTemplateId, string listId, int itemId)
	{
		SPWorkflowAssociation sPWorkflowAssociation = null;
		SPWorkflowTemplate result = null;
		if (!string.IsNullOrEmpty(associatedTemplateId) || !string.IsNullOrEmpty(baseTemplateId))
		{
			sPWorkflowAssociation = GetWorkflowAssociation(associatedTemplateId, baseTemplateId, listId, itemId, out var _);
		}
		if (sPWorkflowAssociation != null)
		{
			return sPWorkflowAssociation.BaseTemplate;
		}
		if (CurrentWeb == null)
		{
			return null;
		}
		try
		{
			Guid templateId = new Guid(baseTemplateId);
			result = CurrentWeb.WorkflowTemplates[templateId];
		}
		catch (FormatException)
		{
		}
		return result;
	}

	private SPWorkflowAssociation GetWorkflowAssociation(string associatedTemplateId, string baseTemplateId, string listId, int itemId, out SPListItem item)
	{
		item = null;
		SPWeb currentWeb = CurrentWeb;
		if (currentWeb == null)
		{
			return null;
		}
		SPList sPList = null;
		Guid guid = Guid.Empty;
		Guid guid2 = Guid.Empty;
		try
		{
			if (!string.IsNullOrEmpty(associatedTemplateId))
			{
				guid = new Guid(associatedTemplateId);
			}
		}
		catch (FormatException)
		{
		}
		try
		{
			if (!string.IsNullOrEmpty(baseTemplateId))
			{
				guid2 = new Guid(baseTemplateId);
			}
		}
		catch (FormatException)
		{
		}
		if (!string.IsNullOrEmpty(listId))
		{
			try
			{
				sPList = currentWeb.Lists[new Guid(listId)];
			}
			catch (FormatException)
			{
				sPList = currentWeb.Lists[listId];
			}
			catch (SPException)
			{
			}
			catch (ArgumentException)
			{
			}
		}
		if (sPList != null && itemId > 0)
		{
			try
			{
				item = sPList.GetItemById(itemId);
			}
			catch (SPException)
			{
			}
			catch (ArgumentException)
			{
			}
		}
		ArrayList arrayList = new ArrayList();
		if (sPList != null)
		{
			arrayList.Add(sPList.WorkflowAssociations);
		}
		else
		{
			arrayList.Add(currentWeb.WorkflowAssociations);
		}
		if (item != null && item.ContentType != null)
		{
			arrayList.Add(item.ContentType.WorkflowAssociations);
		}
		else if (sPList != null)
		{
			foreach (SPContentType contentType in sPList.ContentTypes)
			{
				arrayList.Add(contentType.WorkflowAssociations);
			}
		}
		foreach (SPWorkflowAssociationCollection item2 in arrayList)
		{
			SPWorkflowAssociation sPWorkflowAssociation = null;
			if (guid != Guid.Empty)
			{
				sPWorkflowAssociation = item2[guid];
			}
			if (sPWorkflowAssociation != null)
			{
				return sPWorkflowAssociation;
			}
			if (guid2 != Guid.Empty)
			{
				sPWorkflowAssociation = item2.GetAssociationByBaseID(guid2);
			}
			if (sPWorkflowAssociation != null)
			{
				return sPWorkflowAssociation;
			}
		}
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Insert(IDictionary values, DataSourceViewOperationCallback callback)
	{
		int affectedRecords = 0;
		Exception ex = null;
		try
		{
			affectedRecords = Insert(values);
		}
		catch (Exception ex2)
		{
			ex = ex2;
		}
		finally
		{
			_hasInserted = true;
			callback(affectedRecords, ex);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Update(IDictionary keys, IDictionary values, IDictionary oldValues, DataSourceViewOperationCallback callback)
	{
		int affectedRecords = 0;
		Exception ex = null;
		try
		{
			affectedRecords = Insert(values);
		}
		catch (Exception ex2)
		{
			ex = ex2;
		}
		finally
		{
			callback(affectedRecords, ex);
		}
	}

	private int Insert(IDictionary values)
	{
		string associatedTemplateId = AssociatedTemplateId;
		string baseTemplateId = BaseTemplateId;
		string listId = ListId;
		int itemId = ItemId;
		string webId = string.Empty;
		EvaluateParameters(InsertParameters, ref baseTemplateId, ref associatedTemplateId, ref listId, ref itemId, ref webId);
		SetWeb(webId);
		SPListItem item;
		SPWorkflowAssociation workflowAssociation = GetWorkflowAssociation(associatedTemplateId, baseTemplateId, listId, itemId, out item);
		InitiationParametersDescriptor initialValues = GetInitialValues(workflowAssociation.BaseTemplate);
		Hashtable hashtable = new Hashtable();
		if (!string.IsNullOrEmpty(workflowAssociation.AssociationData))
		{
			Hashtable hashtable2 = XmlUtil.XmlToHashtableDoDecode(workflowAssociation.AssociationData);
			foreach (DictionaryEntry item2 in hashtable2)
			{
				hashtable[item2.Key.ToString()] = item2.Value.ToString();
			}
		}
		string text = (string)workflowAssociation["Initiation_Parameters"];
		if (!string.IsNullOrEmpty(text))
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/Parameters/Parameter");
			IEnumerator enumerator = xmlNodeList.GetEnumerator();
			TypeConverter typeConverter = new StringConverter();
			while (enumerator.MoveNext())
			{
				XmlNode xmlNode = (XmlNode)enumerator.Current;
				if (!(xmlNode is XmlElement xmlElement))
				{
					continue;
				}
				string attribute = xmlElement.GetAttribute("Name");
				string attribute2 = xmlElement.GetAttribute("Type");
				Type type = Type.GetType(attribute2);
				string text2 = null;
				switch (attribute)
				{
				case "SiteID":
					hashtable[attribute] = workflowAssociation.ParentWeb.Site.ID;
					continue;
				case "WebID":
					hashtable[attribute] = workflowAssociation.ParentWeb.ID;
					continue;
				case "ListID":
					if (workflowAssociation.ParentList != null)
					{
						hashtable[attribute] = workflowAssociation.ParentList.ID.ToString();
						continue;
					}
					break;
				}
				if (attribute == "ListItem")
				{
					hashtable[attribute] = itemId;
					continue;
				}
				if (values.Contains(attribute))
				{
					if (values[attribute] != null)
					{
						text2 = values[attribute].ToString();
					}
				}
				else if (initialValues.Contains(attribute))
				{
					text2 = initialValues.GetValue(attribute);
				}
				typeConverter = TypeDescriptor.GetConverter(type);
				if (text2 == null)
				{
					continue;
				}
				if (typeConverter != null && typeConverter.CanConvertFrom(typeof(string)))
				{
					if (type == typeof(double))
					{
						double result = 0.0;
						if (double.TryParse(text2, NumberStyles.Any, workflowAssociation.ParentWeb.Locale, out result))
						{
							hashtable[attribute] = result.ToString(CultureInfo.InvariantCulture);
						}
						else
						{
							hashtable[attribute] = 0.0.ToString(CultureInfo.InvariantCulture);
						}
						continue;
					}
					if (type == typeof(DateTime))
					{
						DateTime dtWebLocalTz = (DateTime)TypeDescriptor.GetConverter(type).ConvertFromString(null, workflowAssociation.ParentWeb.Locale, text2);
						hashtable[attribute] = StringUtcFromDateTimeWebLocalTZ(workflowAssociation.ParentWeb, dtWebLocalTz);
						continue;
					}
					if (!SPUtility.IsAllowConvertType(type))
					{
						ULS.SendTraceTag(593840015u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, string.Concat("Type ", type, " is not allowed to be converted"));
						throw new InvalidOperationException(string.Concat("Type ", type, " is not allowed."));
					}
					hashtable[attribute] = TypeDescriptor.GetConverter(type).ConvertFromString(null, workflowAssociation.ParentWeb.Locale, text2);
				}
				else
				{
					hashtable[attribute] = text2;
				}
			}
		}
		SPWorkflowManager workflowManager = CurrentWeb.Site.WorkflowManager;
		if (workflowAssociation.ParentList == null)
		{
			workflowManager.StartWorkflow(null, workflowAssociation, XmlUtil.HashtableToXmlDoEncode(hashtable), SPWorkflowRunOptions.Synchronous);
		}
		else
		{
			workflowManager.StartWorkflow(item, workflowAssociation, XmlUtil.HashtableToXmlDoEncode(hashtable));
		}
		return 1;
	}

	private void EvaluateParameters(ParameterCollection parameters, ref string baseTemplateId, ref string associatedTemplateId, ref string listId, ref int itemId, ref string webId)
	{
		IOrderedDictionary values = parameters.GetValues(HttpContext.Current, _owner);
		string text = (string)values["ListID"];
		if (text != null)
		{
			listId = text;
		}
		text = (string)values["BaseTemplateID"];
		if (text != null)
		{
			baseTemplateId = text;
		}
		text = (string)values["AssociatedTemplateID"];
		if (text != null)
		{
			associatedTemplateId = text;
		}
		text = (string)values["ItemID"];
		if (text != null)
		{
			try
			{
				itemId = int.Parse(text, CultureInfo.InvariantCulture);
			}
			catch (FormatException)
			{
			}
		}
		text = (string)values["WebID"];
		if (text != null)
		{
			webId = text;
		}
	}

	internal string GetSchema()
	{
		XsdWriter xsdWriter = new XsdWriter();
		string associatedTemplateId = AssociatedTemplateId;
		string baseTemplateId = BaseTemplateId;
		string listId = ListId;
		string webId = string.Empty;
		int itemId = ItemId;
		EvaluateParameters(SelectParameters, ref baseTemplateId, ref associatedTemplateId, ref listId, ref itemId, ref webId);
		SetWeb(webId);
		string text = FieldXml;
		if (string.IsNullOrEmpty(text))
		{
			SPWorkflowTemplate workflowTemplate = GetWorkflowTemplate(associatedTemplateId, baseTemplateId, listId, itemId);
			text = ((workflowTemplate == null) ? null : ((string)workflowTemplate["Instantiation_FieldML"]));
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "<Fields/>";
		}
		text = ExcludeUnsupportedTypeFromParams(text);
		SPFieldCollection targetFields = new SPFieldCollection(CurrentWeb, text);
		xsdWriter.SetTargetList(null);
		xsdWriter.CurrentWeb = CurrentWeb;
		xsdWriter.RequiresRootTag = false;
		return xsdWriter.WriteXsd(targetFields);
	}

	internal string ExcludeUnsupportedTypeFromParams(string initiationParams)
	{
		if (string.IsNullOrEmpty(initiationParams))
		{
			return initiationParams;
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(initiationParams)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/Fields/Field[@Type=\"HybridUser\"]");
		if (xmlNodeList.Count == 0)
		{
			return initiationParams;
		}
		IEnumerator enumerator = xmlNodeList.GetEnumerator();
		while (enumerator.MoveNext())
		{
			XmlNode xmlNode = (XmlNode)enumerator.Current;
			XmlNode parentNode = xmlNode.ParentNode;
			parentNode.RemoveChild(xmlNode);
		}
		return xmlDocument.OuterXml;
	}

	private void SetWeb(string webId)
	{
		if (!string.IsNullOrEmpty(webId))
		{
			try
			{
				Guid guid = new Guid(webId);
				if (!object.Equals(guid, SPContext.Current.Web.ID))
				{
					_currentWeb = SPContext.Current.Site.OpenWeb(guid);
					SPContext.Current.UpdateContextFromTarget(_currentWeb);
					_disposeOfWeb = true;
				}
			}
			catch (FormatException)
			{
			}
		}
		if (_currentWeb == null)
		{
			_currentWeb = SPContext.Current.Web;
		}
	}
}
