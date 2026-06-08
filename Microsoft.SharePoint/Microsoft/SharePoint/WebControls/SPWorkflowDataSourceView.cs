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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023E9 RID: 9193
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPWorkflowDataSourceView : DataSourceView, IDisposable
	{
		// Token: 0x06016949 RID: 92489 RVA: 0x008A1D70 File Offset: 0x0089FF70
		public SPWorkflowDataSourceView(SPWorkflowDataSource owner)
			: base(owner, "DefaultView")
		{
			this._owner = owner;
		}

		// Token: 0x17006C43 RID: 27715
		// (get) Token: 0x0601694A RID: 92490 RVA: 0x008A1D85 File Offset: 0x0089FF85
		public override bool CanInsert
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return !this._hasInserted;
			}
		}

		// Token: 0x0601694B RID: 92491 RVA: 0x008A1D90 File Offset: 0x0089FF90
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IDisposable.Dispose()
		{
			if (this._disposeOfWeb)
			{
				this._currentWeb.Dispose();
				this._currentWeb = null;
			}
		}

		// Token: 0x0601694C RID: 92492 RVA: 0x008A1DAC File Offset: 0x0089FFAC
		internal void Dispose()
		{
			((IDisposable)this).Dispose();
		}

		// Token: 0x17006C44 RID: 27716
		// (get) Token: 0x0601694D RID: 92493 RVA: 0x008A1DB4 File Offset: 0x0089FFB4
		public override bool CanUpdate
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return true;
			}
		}

		// Token: 0x17006C45 RID: 27717
		// (get) Token: 0x0601694E RID: 92494 RVA: 0x008A1DB7 File Offset: 0x0089FFB7
		public override bool CanDelete
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return false;
			}
		}

		// Token: 0x17006C46 RID: 27718
		// (get) Token: 0x0601694F RID: 92495 RVA: 0x008A1DBA File Offset: 0x0089FFBA
		public override bool CanPage
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return false;
			}
		}

		// Token: 0x17006C47 RID: 27719
		// (get) Token: 0x06016950 RID: 92496 RVA: 0x008A1DBD File Offset: 0x0089FFBD
		public override bool CanSort
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return false;
			}
		}

		// Token: 0x17006C48 RID: 27720
		// (get) Token: 0x06016951 RID: 92497 RVA: 0x008A1DC0 File Offset: 0x0089FFC0
		// (set) Token: 0x06016952 RID: 92498 RVA: 0x008A1DC8 File Offset: 0x0089FFC8
		public string BaseTemplateId
		{
			get
			{
				return this._baseTemplateID;
			}
			set
			{
				this._baseTemplateID = value;
			}
		}

		// Token: 0x17006C49 RID: 27721
		// (get) Token: 0x06016953 RID: 92499 RVA: 0x008A1DD1 File Offset: 0x0089FFD1
		// (set) Token: 0x06016954 RID: 92500 RVA: 0x008A1DD9 File Offset: 0x0089FFD9
		public string AssociatedTemplateId
		{
			get
			{
				return this._associatedTemplateID;
			}
			set
			{
				this._associatedTemplateID = value;
			}
		}

		// Token: 0x17006C4A RID: 27722
		// (get) Token: 0x06016955 RID: 92501 RVA: 0x008A1DE2 File Offset: 0x0089FFE2
		// (set) Token: 0x06016956 RID: 92502 RVA: 0x008A1DEA File Offset: 0x0089FFEA
		public string ListId
		{
			get
			{
				return this._listID;
			}
			set
			{
				this._listID = value;
			}
		}

		// Token: 0x17006C4B RID: 27723
		// (get) Token: 0x06016957 RID: 92503 RVA: 0x008A1DF3 File Offset: 0x0089FFF3
		// (set) Token: 0x06016958 RID: 92504 RVA: 0x008A1DFB File Offset: 0x0089FFFB
		public int ItemId
		{
			get
			{
				return this._itemID;
			}
			set
			{
				this._itemID = value;
			}
		}

		// Token: 0x17006C4C RID: 27724
		// (get) Token: 0x06016959 RID: 92505 RVA: 0x008A1E04 File Offset: 0x008A0004
		// (set) Token: 0x0601695A RID: 92506 RVA: 0x008A1E0C File Offset: 0x008A000C
		public string FieldXml
		{
			get
			{
				return this._fieldXml;
			}
			set
			{
				this._fieldXml = value;
			}
		}

		// Token: 0x17006C4D RID: 27725
		// (get) Token: 0x0601695B RID: 92507 RVA: 0x008A1E15 File Offset: 0x008A0015
		public ParameterCollection SelectParameters
		{
			get
			{
				if (this._selectParameters == null)
				{
					this._selectParameters = new ParameterCollection();
				}
				return this._selectParameters;
			}
		}

		// Token: 0x17006C4E RID: 27726
		// (get) Token: 0x0601695C RID: 92508 RVA: 0x008A1E30 File Offset: 0x008A0030
		public ParameterCollection InsertParameters
		{
			get
			{
				if (this._insertParameters == null)
				{
					this._insertParameters = new ParameterCollection();
				}
				return this._insertParameters;
			}
		}

		// Token: 0x0601695D RID: 92509 RVA: 0x008A1E4B File Offset: 0x008A004B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Select(DataSourceSelectArguments arguments, DataSourceViewSelectCallback callback)
		{
			callback(this.ExecuteSelect(arguments));
		}

		// Token: 0x0601695E RID: 92510 RVA: 0x008A1E5C File Offset: 0x008A005C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
		{
			string associatedTemplateId = this.AssociatedTemplateId;
			string baseTemplateId = this.BaseTemplateId;
			string listId = this.ListId;
			int itemId = this.ItemId;
			string empty = string.Empty;
			this.EvaluateParameters(this.SelectParameters, ref baseTemplateId, ref associatedTemplateId, ref listId, ref itemId, ref empty);
			this.SetWeb(empty);
			SPWorkflowTemplate workflowTemplate = this.GetWorkflowTemplate(associatedTemplateId, baseTemplateId, listId, itemId);
			if (workflowTemplate != null)
			{
				ArrayList arrayList = new ArrayList();
				InitiationParametersDescriptor initialValues = this.GetInitialValues(workflowTemplate);
				arrayList.Add(initialValues);
				return arrayList;
			}
			return null;
		}

		// Token: 0x0601695F RID: 92511 RVA: 0x008A1EDC File Offset: 0x008A00DC
		private string StringLocalTZFromDateTimeUtc(SPWeb web, DateTime dtUtc)
		{
			DateTime dateTime = dtUtc;
			if (web != null)
			{
				SPRegionalSettings spregionalSettings = web.RegionalSettings;
				if (SPContext.Current != null)
				{
					spregionalSettings = SPContext.Current.RegionalSettings;
				}
				dateTime = spregionalSettings.TimeZone.UTCToLocalTime(dtUtc).ToUniversalTime();
			}
			return dateTime.ToString("u", CultureInfo.InvariantCulture);
		}

		// Token: 0x06016960 RID: 92512 RVA: 0x008A1F30 File Offset: 0x008A0130
		private string StringUtcFromDateTimeWebLocalTZ(SPWeb web, DateTime dtWebLocalTz)
		{
			DateTime dateTime = dtWebLocalTz;
			if (web != null)
			{
				SPRegionalSettings spregionalSettings = web.RegionalSettings;
				if (SPContext.Current != null)
				{
					spregionalSettings = SPContext.Current.RegionalSettings;
				}
				dateTime = spregionalSettings.TimeZone.LocalTimeToUTC(dtWebLocalTz);
			}
			return dateTime.ToString("u", CultureInfo.InvariantCulture);
		}

		// Token: 0x06016961 RID: 92513 RVA: 0x008A1F7C File Offset: 0x008A017C
		private InitiationParametersDescriptor GetInitialValues(SPWorkflowTemplate particular)
		{
			string text = (string)particular["Instantiation_FieldML"];
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/Fields/Field");
			IEnumerator enumerator = xmlNodeList.GetEnumerator();
			InitiationParametersDescriptor initiationParametersDescriptor = new InitiationParametersDescriptor();
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				XmlNode xmlNode = (XmlNode)obj;
				XmlElement xmlElement = xmlNode as XmlElement;
				if (xmlElement != null)
				{
					string attribute = xmlElement.GetAttribute("Name");
					string attribute2 = xmlElement.GetAttribute("Type");
					XmlNode xmlNode2 = xmlElement.SelectSingleNode("Default");
					string text2;
					if (xmlNode2 != null)
					{
						text2 = XmlUtil.XmlValueDecode(xmlNode2.InnerText);
						if (string.Compare(attribute2, "DateTime", true, CultureInfo.InvariantCulture) == 0)
						{
							DateTime dateTime = DateTime.MinValue;
							if (string.Compare(text2, "[today]", true, CultureInfo.InvariantCulture) == 0)
							{
								dateTime = DateTime.UtcNow;
							}
							else
							{
								dateTime = ((DateTime)TypeDescriptor.GetConverter(typeof(DateTime)).ConvertFromString(null, CultureInfo.InvariantCulture, text2)).ToUniversalTime();
							}
							if (SPContext.Current != null)
							{
								text2 = this.StringLocalTZFromDateTimeUtc(this.CurrentWeb, dateTime);
							}
							else
							{
								text2 = dateTime.ToString("u", CultureInfo.InvariantCulture);
							}
						}
					}
					else
					{
						text2 = string.Empty;
					}
					initiationParametersDescriptor.Add(attribute, attribute2, text2);
				}
			}
			return initiationParametersDescriptor;
		}

		// Token: 0x06016962 RID: 92514 RVA: 0x008A210C File Offset: 0x008A030C
		private SPWorkflowTemplate GetWorkflowTemplate(string associatedTemplateId, string baseTemplateId, string listId, int itemId)
		{
			SPWorkflowAssociation spworkflowAssociation = null;
			SPWorkflowTemplate spworkflowTemplate = null;
			if (!string.IsNullOrEmpty(associatedTemplateId) || !string.IsNullOrEmpty(baseTemplateId))
			{
				SPListItem splistItem;
				spworkflowAssociation = this.GetWorkflowAssociation(associatedTemplateId, baseTemplateId, listId, itemId, out splistItem);
			}
			if (spworkflowAssociation != null)
			{
				return spworkflowAssociation.BaseTemplate;
			}
			if (this.CurrentWeb == null)
			{
				return null;
			}
			try
			{
				Guid guid = new Guid(baseTemplateId);
				spworkflowTemplate = this.CurrentWeb.WorkflowTemplates[guid];
			}
			catch (FormatException)
			{
			}
			return spworkflowTemplate;
		}

		// Token: 0x06016963 RID: 92515 RVA: 0x008A2180 File Offset: 0x008A0380
		private SPWorkflowAssociation GetWorkflowAssociation(string associatedTemplateId, string baseTemplateId, string listId, int itemId, out SPListItem item)
		{
			item = null;
			SPWeb currentWeb = this.CurrentWeb;
			if (currentWeb == null)
			{
				return null;
			}
			SPList splist = null;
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
					splist = currentWeb.Lists[new Guid(listId)];
				}
				catch (FormatException)
				{
					splist = currentWeb.Lists[listId];
				}
				catch (SPException)
				{
				}
				catch (ArgumentException)
				{
				}
			}
			if (splist != null && itemId > 0)
			{
				try
				{
					item = splist.GetItemById(itemId);
				}
				catch (SPException)
				{
				}
				catch (ArgumentException)
				{
				}
			}
			ArrayList arrayList = new ArrayList();
			if (splist != null)
			{
				arrayList.Add(splist.WorkflowAssociations);
			}
			else
			{
				arrayList.Add(currentWeb.WorkflowAssociations);
			}
			if (item != null && item.ContentType != null)
			{
				arrayList.Add(item.ContentType.WorkflowAssociations);
			}
			else if (splist != null)
			{
				foreach (object obj in splist.ContentTypes)
				{
					SPContentType spcontentType = (SPContentType)obj;
					arrayList.Add(spcontentType.WorkflowAssociations);
				}
			}
			foreach (object obj2 in arrayList)
			{
				SPWorkflowAssociationCollection spworkflowAssociationCollection = (SPWorkflowAssociationCollection)obj2;
				SPWorkflowAssociation spworkflowAssociation = null;
				if (guid != Guid.Empty)
				{
					spworkflowAssociation = spworkflowAssociationCollection[guid];
				}
				if (spworkflowAssociation != null)
				{
					return spworkflowAssociation;
				}
				if (guid2 != Guid.Empty)
				{
					spworkflowAssociation = spworkflowAssociationCollection.GetAssociationByBaseID(guid2);
				}
				if (spworkflowAssociation != null)
				{
					return spworkflowAssociation;
				}
			}
			return null;
		}

		// Token: 0x06016964 RID: 92516 RVA: 0x008A23B0 File Offset: 0x008A05B0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Insert(IDictionary values, DataSourceViewOperationCallback callback)
		{
			int num = 0;
			Exception ex = null;
			try
			{
				num = this.Insert(values);
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
			finally
			{
				this._hasInserted = true;
				callback(num, ex);
			}
		}

		// Token: 0x06016965 RID: 92517 RVA: 0x008A2400 File Offset: 0x008A0600
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Update(IDictionary keys, IDictionary values, IDictionary oldValues, DataSourceViewOperationCallback callback)
		{
			int num = 0;
			Exception ex = null;
			try
			{
				num = this.Insert(values);
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
			finally
			{
				callback(num, ex);
			}
		}

		// Token: 0x06016966 RID: 92518 RVA: 0x008A244C File Offset: 0x008A064C
		private int Insert(IDictionary values)
		{
			string associatedTemplateId = this.AssociatedTemplateId;
			string baseTemplateId = this.BaseTemplateId;
			string listId = this.ListId;
			int itemId = this.ItemId;
			string empty = string.Empty;
			this.EvaluateParameters(this.InsertParameters, ref baseTemplateId, ref associatedTemplateId, ref listId, ref itemId, ref empty);
			this.SetWeb(empty);
			SPListItem splistItem;
			SPWorkflowAssociation workflowAssociation = this.GetWorkflowAssociation(associatedTemplateId, baseTemplateId, listId, itemId, out splistItem);
			InitiationParametersDescriptor initialValues = this.GetInitialValues(workflowAssociation.BaseTemplate);
			Hashtable hashtable = new Hashtable();
			if (!string.IsNullOrEmpty(workflowAssociation.AssociationData))
			{
				Hashtable hashtable2 = XmlUtil.XmlToHashtableDoDecode(workflowAssociation.AssociationData);
				foreach (object obj in hashtable2)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					hashtable[dictionaryEntry.Key.ToString()] = dictionaryEntry.Value.ToString();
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
				IEnumerator enumerator2 = xmlNodeList.GetEnumerator();
				TypeConverter typeConverter = new StringConverter();
				while (enumerator2.MoveNext())
				{
					object obj2 = enumerator2.Current;
					XmlNode xmlNode = (XmlNode)obj2;
					XmlElement xmlElement = xmlNode as XmlElement;
					if (xmlElement != null)
					{
						string attribute = xmlElement.GetAttribute("Name");
						string attribute2 = xmlElement.GetAttribute("Type");
						Type type = Type.GetType(attribute2);
						string text2 = null;
						if (attribute == "SiteID")
						{
							hashtable[attribute] = workflowAssociation.ParentWeb.Site.ID;
						}
						else if (attribute == "WebID")
						{
							hashtable[attribute] = workflowAssociation.ParentWeb.ID;
						}
						else if (attribute == "ListID" && workflowAssociation.ParentList != null)
						{
							hashtable[attribute] = workflowAssociation.ParentList.ID.ToString();
						}
						else if (attribute == "ListItem")
						{
							hashtable[attribute] = itemId;
						}
						else
						{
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
							if (text2 != null)
							{
								if (typeConverter != null && typeConverter.CanConvertFrom(typeof(string)))
								{
									if (type == typeof(double))
									{
										double num = 0.0;
										if (double.TryParse(text2, NumberStyles.Any, workflowAssociation.ParentWeb.Locale, out num))
										{
											hashtable[attribute] = num.ToString(CultureInfo.InvariantCulture);
										}
										else
										{
											hashtable[attribute] = 0.0.ToString(CultureInfo.InvariantCulture);
										}
									}
									else if (type == typeof(DateTime))
									{
										DateTime dateTime = (DateTime)TypeDescriptor.GetConverter(type).ConvertFromString(null, workflowAssociation.ParentWeb.Locale, text2);
										hashtable[attribute] = this.StringUtcFromDateTimeWebLocalTZ(workflowAssociation.ParentWeb, dateTime);
									}
									else
									{
										if (!SPUtility.IsAllowConvertType(type))
										{
											ULS.SendTraceTag(593840015U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Type " + type + " is not allowed to be converted");
											throw new InvalidOperationException("Type " + type + " is not allowed.");
										}
										hashtable[attribute] = TypeDescriptor.GetConverter(type).ConvertFromString(null, workflowAssociation.ParentWeb.Locale, text2);
									}
								}
								else
								{
									hashtable[attribute] = text2;
								}
							}
						}
					}
				}
			}
			SPWorkflowManager workflowManager = this.CurrentWeb.Site.WorkflowManager;
			if (workflowAssociation.ParentList == null)
			{
				workflowManager.StartWorkflow(null, workflowAssociation, XmlUtil.HashtableToXmlDoEncode(hashtable), SPWorkflowRunOptions.Synchronous);
			}
			else
			{
				workflowManager.StartWorkflow(splistItem, workflowAssociation, XmlUtil.HashtableToXmlDoEncode(hashtable));
			}
			return 1;
		}

		// Token: 0x06016967 RID: 92519 RVA: 0x008A28C0 File Offset: 0x008A0AC0
		private void EvaluateParameters(ParameterCollection parameters, ref string baseTemplateId, ref string associatedTemplateId, ref string listId, ref int itemId, ref string webId)
		{
			IOrderedDictionary values = parameters.GetValues(HttpContext.Current, this._owner);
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

		// Token: 0x06016968 RID: 92520 RVA: 0x008A2974 File Offset: 0x008A0B74
		internal string GetSchema()
		{
			XsdWriter xsdWriter = new XsdWriter();
			string associatedTemplateId = this.AssociatedTemplateId;
			string baseTemplateId = this.BaseTemplateId;
			string listId = this.ListId;
			string empty = string.Empty;
			int itemId = this.ItemId;
			this.EvaluateParameters(this.SelectParameters, ref baseTemplateId, ref associatedTemplateId, ref listId, ref itemId, ref empty);
			this.SetWeb(empty);
			string text = this.FieldXml;
			if (string.IsNullOrEmpty(text))
			{
				SPWorkflowTemplate workflowTemplate = this.GetWorkflowTemplate(associatedTemplateId, baseTemplateId, listId, itemId);
				text = ((workflowTemplate == null) ? null : ((string)workflowTemplate["Instantiation_FieldML"]));
			}
			if (string.IsNullOrEmpty(text))
			{
				text = "<Fields/>";
			}
			text = this.ExcludeUnsupportedTypeFromParams(text);
			SPFieldCollection spfieldCollection = new SPFieldCollection(this.CurrentWeb, text);
			xsdWriter.SetTargetList(null);
			xsdWriter.CurrentWeb = this.CurrentWeb;
			xsdWriter.RequiresRootTag = false;
			return xsdWriter.WriteXsd(spfieldCollection);
		}

		// Token: 0x06016969 RID: 92521 RVA: 0x008A2A4C File Offset: 0x008A0C4C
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
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlNode parentNode = xmlNode.ParentNode;
				parentNode.RemoveChild(xmlNode);
			}
			return xmlDocument.OuterXml;
		}

		// Token: 0x0601696A RID: 92522 RVA: 0x008A2AEC File Offset: 0x008A0CEC
		private void SetWeb(string webId)
		{
			if (!string.IsNullOrEmpty(webId))
			{
				try
				{
					Guid guid = new Guid(webId);
					if (!object.Equals(guid, SPContext.Current.Web.ID))
					{
						this._currentWeb = SPContext.Current.Site.OpenWeb(guid);
						SPContext.Current.UpdateContextFromTarget(this._currentWeb);
						this._disposeOfWeb = true;
					}
				}
				catch (FormatException)
				{
				}
			}
			if (this._currentWeb == null)
			{
				this._currentWeb = SPContext.Current.Web;
			}
		}

		// Token: 0x17006C4F RID: 27727
		// (get) Token: 0x0601696B RID: 92523 RVA: 0x008A2B84 File Offset: 0x008A0D84
		private SPWeb CurrentWeb
		{
			get
			{
				return this._currentWeb;
			}
		}

		// Token: 0x0400E6D0 RID: 59088
		private SPWorkflowDataSource _owner;

		// Token: 0x0400E6D1 RID: 59089
		private string _baseTemplateID;

		// Token: 0x0400E6D2 RID: 59090
		private string _listID;

		// Token: 0x0400E6D3 RID: 59091
		private string _associatedTemplateID;

		// Token: 0x0400E6D4 RID: 59092
		private int _itemID;

		// Token: 0x0400E6D5 RID: 59093
		private string _fieldXml;

		// Token: 0x0400E6D6 RID: 59094
		private ParameterCollection _insertParameters;

		// Token: 0x0400E6D7 RID: 59095
		private ParameterCollection _selectParameters;

		// Token: 0x0400E6D8 RID: 59096
		private bool _hasInserted;

		// Token: 0x0400E6D9 RID: 59097
		private SPWeb _currentWeb;

		// Token: 0x0400E6DA RID: 59098
		private bool _disposeOfWeb;
	}
}
