using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020016A5 RID: 5797
	[SubsetCallableType]
	[ClientCallableType(Name = "Alert", ServerTypeId = "{004daa6c-acc5-48fc-877a-2604a2cb3358}", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPAlert
	{
		// Token: 0x0600EB8C RID: 60300 RVA: 0x005C4008 File Offset: 0x005C2208
		internal SPAlert(SPAlertCollection alerts, object[,] arrAlertsData, int iRow)
		{
			this.m_Alerts = alerts;
			this.m_newAlert = iRow == -1;
			if (this.m_newAlert)
			{
				uint num = 18U;
				this.m_arrAlertsData = new object[(int)((UIntPtr)num), 1];
				this.m_iRow = 0U;
				return;
			}
			this.m_arrAlertsData = arrAlertsData;
			this.m_iRow = (uint)iRow;
		}

		// Token: 0x170047F5 RID: 18421
		// (get) Token: 0x0600EB8D RID: 60301 RVA: 0x005C405B File Offset: 0x005C225B
		internal SPAlertCollection Alerts
		{
			get
			{
				return this.m_Alerts;
			}
		}

		// Token: 0x170047F6 RID: 18422
		// (get) Token: 0x0600EB8E RID: 60302 RVA: 0x005C4063 File Offset: 0x005C2263
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetAlertCanonicalId(this);
			}
		}

		// Token: 0x170047F7 RID: 18423
		// (get) Token: 0x0600EB8F RID: 60303 RVA: 0x005C406C File Offset: 0x005C226C
		// (set) Token: 0x0600EB90 RID: 60304 RVA: 0x005C40A8 File Offset: 0x005C22A8
		[ClientCallable]
		public string Title
		{
			get
			{
				string text = (string)this.m_arrAlertsData[(int)((UIntPtr)11), (int)((UIntPtr)this.m_iRow)];
				if (text == null || text.Length == 0)
				{
					text = this.DefaultTitle;
				}
				return text;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				string text = value;
				if (value != null && value.Length > SPGlobal.MAX_DIRNAME_LENGTH)
				{
					text = value.Substring(0, SPGlobal.MAX_DIRNAME_LENGTH);
				}
				if (text == null || text.Length == 0)
				{
					text = this.DefaultTitle;
				}
				this.m_arrAlertsData[(int)((UIntPtr)11), (int)((UIntPtr)this.m_iRow)] = text;
			}
		}

		// Token: 0x170047F8 RID: 18424
		// (get) Token: 0x0600EB91 RID: 60305 RVA: 0x005C40FC File Offset: 0x005C22FC
		// (set) Token: 0x0600EB92 RID: 60306 RVA: 0x005C4125 File Offset: 0x005C2325
		[ClientCallableProperty(SetProperty = false)]
		public string AlertTemplateName
		{
			get
			{
				return (string)this.m_arrAlertsData[(int)((UIntPtr)13), (int)((UIntPtr)this.m_iRow)];
			}
			internal set
			{
				this.m_arrAlertsData[(int)((UIntPtr)13), (int)((UIntPtr)this.m_iRow)] = value;
			}
		}

		// Token: 0x170047F9 RID: 18425
		// (get) Token: 0x0600EB93 RID: 60307 RVA: 0x005C4140 File Offset: 0x005C2340
		// (set) Token: 0x0600EB94 RID: 60308 RVA: 0x005C419C File Offset: 0x005C239C
		public SPAlertTemplate AlertTemplate
		{
			get
			{
				string text = (string)this.m_arrAlertsData[(int)((UIntPtr)13), (int)((UIntPtr)this.m_iRow)];
				if (string.IsNullOrEmpty(text))
				{
					return null;
				}
				return new SPAlertTemplateCollection((SPWebService)this.m_Alerts.Web.Site.WebApplication.Parent)[text];
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				string text = ((value == null) ? string.Empty : value.Name);
				this.m_arrAlertsData[(int)((UIntPtr)13), (int)((UIntPtr)this.m_iRow)] = text;
			}
		}

		// Token: 0x170047FA RID: 18426
		// (get) Token: 0x0600EB95 RID: 60309 RVA: 0x005C41D6 File Offset: 0x005C23D6
		// (set) Token: 0x0600EB96 RID: 60310 RVA: 0x005C41F2 File Offset: 0x005C23F2
		[ClientCallable]
		public string Filter
		{
			get
			{
				return (string)this.m_arrAlertsData[(int)((UIntPtr)14), (int)((UIntPtr)this.m_iRow)];
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_arrAlertsData[(int)((UIntPtr)14), (int)((UIntPtr)this.m_iRow)] = value;
			}
		}

		// Token: 0x170047FB RID: 18427
		// (get) Token: 0x0600EB97 RID: 60311 RVA: 0x005C420A File Offset: 0x005C240A
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPPropertyBag Properties
		{
			get
			{
				if (this.m_PropertyBag == null || this.m_PropertyBag.Count == 0)
				{
					this.m_PropertyBag = new SPPropertyBag(new SPPropertyBag.GetProperties(this.GetProperties), new SPPropertyBag.UpdateProperties(this.UpdateProperties));
				}
				return this.m_PropertyBag;
			}
		}

		// Token: 0x170047FC RID: 18428
		// (get) Token: 0x0600EB98 RID: 60312 RVA: 0x005C424C File Offset: 0x005C244C
		[ClientCallable(Name = "Properties")]
		internal Dictionary<string, string> PropertiesDictionary
		{
			get
			{
				if (this.m_PropertyBag == null || this.m_PropertyBag.Count == 0)
				{
					this.m_PropertyBag = new SPPropertyBag(new SPPropertyBag.GetProperties(this.GetProperties), new SPPropertyBag.UpdateProperties(this.UpdateProperties));
				}
				return this.ToDictionary(this.m_PropertyBag);
			}
		}

		// Token: 0x170047FD RID: 18429
		// (get) Token: 0x0600EB99 RID: 60313 RVA: 0x005C429D File Offset: 0x005C249D
		[ClientCallable]
		internal SPPropertyValues AllProperties
		{
			get
			{
				if (this.m_allProps == null)
				{
					this.m_allProps = new SPAlertPropertyValues(this);
				}
				return this.m_allProps;
			}
		}

		// Token: 0x0600EB9A RID: 60314 RVA: 0x005C42D8 File Offset: 0x005C24D8
		internal Dictionary<string, string> ToDictionary(SPPropertyBag properties)
		{
			return properties.Cast<DictionaryEntry>().ToDictionary<DictionaryEntry, string, string>((DictionaryEntry property) => property.Key.ToString(), (DictionaryEntry property) => property.Value.ToString());
		}

		// Token: 0x170047FE RID: 18430
		// (get) Token: 0x0600EB9B RID: 60315 RVA: 0x005C432A File Offset: 0x005C252A
		// (set) Token: 0x0600EB9C RID: 60316 RVA: 0x005C4346 File Offset: 0x005C2546
		internal string RawProperties
		{
			get
			{
				return (string)this.m_arrAlertsData[(int)((UIntPtr)16), (int)((UIntPtr)this.m_iRow)];
			}
			set
			{
				this.m_PropertyBag = null;
				this.m_arrAlertsData[(int)((UIntPtr)16), (int)((UIntPtr)this.m_iRow)] = value;
			}
		}

		// Token: 0x0600EB9D RID: 60317 RVA: 0x005C4368 File Offset: 0x005C2568
		internal static string ToMiscXml(StringDictionary data)
		{
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder));
			xmlTextWriter.WriteStartElement("miscellaneous");
			IDictionaryEnumerator dictionaryEnumerator = (IDictionaryEnumerator)data.GetEnumerator();
			while (dictionaryEnumerator.MoveNext())
			{
				if (dictionaryEnumerator.Value != null)
				{
					xmlTextWriter.WriteStartElement("property");
					xmlTextWriter.WriteAttributeString("name", dictionaryEnumerator.Key.ToString());
					xmlTextWriter.WriteAttributeString("value", dictionaryEnumerator.Value.ToString());
					xmlTextWriter.WriteEndElement();
				}
			}
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.Close();
			return stringBuilder.ToString();
		}

		// Token: 0x0600EB9E RID: 60318 RVA: 0x005C4400 File Offset: 0x005C2600
		internal static string ToMiscXml(Dictionary<string, string> data)
		{
			if (data == null)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder));
			xmlTextWriter.WriteStartElement("miscellaneous");
			foreach (KeyValuePair<string, string> keyValuePair in data)
			{
				if (keyValuePair.Value != null)
				{
					xmlTextWriter.WriteStartElement("property");
					xmlTextWriter.WriteAttributeString("name", keyValuePair.Key);
					xmlTextWriter.WriteAttributeString("value", keyValuePair.Value);
					xmlTextWriter.WriteEndElement();
				}
			}
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.Close();
			return stringBuilder.ToString();
		}

		// Token: 0x0600EB9F RID: 60319 RVA: 0x005C44BC File Offset: 0x005C26BC
		internal static StringDictionary ParseMiscXml(string strContent)
		{
			StringDictionary stringDictionary = new StringDictionary();
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(strContent)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			foreach (object obj in xmlDocument.DocumentElement)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.Name == "property")
				{
					string value = xmlNode.Attributes["name"].Value;
					string value2 = xmlNode.Attributes["value"].Value;
					stringDictionary.Add(value, value2);
				}
			}
			return stringDictionary;
		}

		// Token: 0x0600EBA0 RID: 60320 RVA: 0x005C45A0 File Offset: 0x005C27A0
		private StringDictionary GetProperties()
		{
			string text = (string)this.m_arrAlertsData[(int)((UIntPtr)16), (int)((UIntPtr)this.m_iRow)];
			if (text != null && text != string.Empty)
			{
				try
				{
					this.m_Properties = SPAlert.ParseMiscXml(text);
				}
				catch (XmlException)
				{
				}
			}
			if (this.m_Properties == null)
			{
				this.m_Properties = new StringDictionary();
			}
			return this.m_Properties;
		}

		// Token: 0x0600EBA1 RID: 60321 RVA: 0x005C4614 File Offset: 0x005C2814
		private void UpdateProperties(StringDictionary data)
		{
			string text = null;
			if (data != null)
			{
				text = SPAlert.ToMiscXml(data);
			}
			this.RawProperties = text;
		}

		// Token: 0x170047FF RID: 18431
		// (get) Token: 0x0600EBA2 RID: 60322 RVA: 0x005C4634 File Offset: 0x005C2834
		// (set) Token: 0x0600EBA3 RID: 60323 RVA: 0x005C4685 File Offset: 0x005C2885
		[ClientCallableProperty(SetProperty = false)]
		public Guid ID
		{
			get
			{
				if (this.m_newAlert && this.m_Alerts != null)
				{
					throw new SPException(SPResource.GetString("AlertsPropertyNotAvailableOnPendingAlert", new object[0]));
				}
				return new Guid((byte[])this.m_arrAlertsData[(int)((UIntPtr)0), (int)((UIntPtr)this.m_iRow)]);
			}
			internal set
			{
				this.m_arrAlertsData[(int)((UIntPtr)0), (int)((UIntPtr)this.m_iRow)] = value.ToByteArray();
			}
		}

		// Token: 0x17004800 RID: 18432
		// (get) Token: 0x0600EBA4 RID: 60324 RVA: 0x005C46A4 File Offset: 0x005C28A4
		// (set) Token: 0x0600EBA5 RID: 60325 RVA: 0x005C46F6 File Offset: 0x005C28F6
		[ClientCallableProperty(SetProperty = false, ExcludeFromDefaultRetrieve = true)]
		public Guid ListID
		{
			get
			{
				if (this.AlertType != SPAlertType.List && this.AlertType != SPAlertType.Item)
				{
					throw new SPException(SPResource.GetString("AlertsListNotAvailable", new object[0]));
				}
				return new Guid((byte[])this.m_arrAlertsData[(int)((UIntPtr)1), (int)((UIntPtr)this.m_iRow)]);
			}
			internal set
			{
				this.m_arrAlertsData[(int)((UIntPtr)1), (int)((UIntPtr)this.m_iRow)] = value.ToByteArray();
			}
		}

		// Token: 0x17004801 RID: 18433
		// (get) Token: 0x0600EBA6 RID: 60326 RVA: 0x005C4713 File Offset: 0x005C2913
		// (set) Token: 0x0600EBA7 RID: 60327 RVA: 0x005C4754 File Offset: 0x005C2954
		public Guid MatchId
		{
			get
			{
				if (this.AlertType != SPAlertType.Custom)
				{
					throw new SPException(SPResource.GetString("AlertsMatchIdNotAvailable", new object[0]));
				}
				return new Guid((byte[])this.m_arrAlertsData[(int)((UIntPtr)1), (int)((UIntPtr)this.m_iRow)]);
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				if (this.AlertType != SPAlertType.Custom)
				{
					throw new SPException(SPResource.GetString("AlertsMatchIdNotAvailable", new object[0]));
				}
				if (!this.m_newAlert)
				{
					throw new SPException(SPResource.GetString("AlertsPropertyCannotBeChanged", new object[0]));
				}
				this.m_arrAlertsData[(int)((UIntPtr)1), (int)((UIntPtr)this.m_iRow)] = value.ToByteArray();
			}
		}

		// Token: 0x17004802 RID: 18434
		// (get) Token: 0x0600EBA8 RID: 60328 RVA: 0x005C47B9 File Offset: 0x005C29B9
		// (set) Token: 0x0600EBA9 RID: 60329 RVA: 0x005C47F3 File Offset: 0x005C29F3
		[ClientCallableProperty(SetProperty = false, ExcludeFromDefaultRetrieve = true)]
		public int ItemID
		{
			get
			{
				if (this.AlertType == SPAlertType.Item)
				{
					return (int)this.m_arrAlertsData[(int)((UIntPtr)2), (int)((UIntPtr)this.m_iRow)];
				}
				throw new SPException(SPResource.GetString("AlertsNotItem", new object[0]));
			}
			internal set
			{
				this.m_arrAlertsData[(int)((UIntPtr)2), (int)((UIntPtr)this.m_iRow)] = value;
			}
		}

		// Token: 0x17004803 RID: 18435
		// (get) Token: 0x0600EBAA RID: 60330 RVA: 0x005C4810 File Offset: 0x005C2A10
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public string ListUrl
		{
			get
			{
				if (this.AlertType != SPAlertType.List && this.AlertType != SPAlertType.Item)
				{
					throw new SPException(SPResource.GetString("AlertsListNotAvailable", new object[0]));
				}
				return (string)this.m_arrAlertsData[(int)((UIntPtr)8), (int)((UIntPtr)this.m_iRow)];
			}
		}

		// Token: 0x17004804 RID: 18436
		// (get) Token: 0x0600EBAB RID: 60331 RVA: 0x005C4860 File Offset: 0x005C2A60
		// (set) Token: 0x0600EBAC RID: 60332 RVA: 0x005C48CC File Offset: 0x005C2ACC
		[ClientCallableProperty(SetProperty = false, ExcludeFromDefaultRetrieve = true)]
		public SPList List
		{
			get
			{
				if (this.AlertType != SPAlertType.List && this.AlertType != SPAlertType.Item)
				{
					throw new SPException(SPResource.GetString("AlertsListNotAvailable", new object[0]));
				}
				Guid guid = new Guid((byte[])this.m_arrAlertsData[(int)((UIntPtr)1), (int)((UIntPtr)this.m_iRow)]);
				return this.m_Alerts.Web.Lists[guid];
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				if (!this.m_newAlert)
				{
					throw new SPException(SPResource.GetString("AlertsPropertyCannotBeChanged", new object[0]));
				}
				try
				{
					if (this.AlertType != SPAlertType.List && this.AlertType != SPAlertType.Item)
					{
						throw new SPException(SPResource.GetString("AlertsListNotAvailable", new object[0]));
					}
				}
				catch (NullReferenceException)
				{
					throw new SPException(SPResource.GetString("AlertsAlertTypeRequired", new object[0]));
				}
				if (this.AlertType == SPAlertType.Item)
				{
					throw new SPException(SPResource.GetString("AlertsAlertListNotSettableOnItemAlerts", new object[0]));
				}
				this.SetListFields(value);
			}
		}

		// Token: 0x0600EBAD RID: 60333 RVA: 0x005C4970 File Offset: 0x005C2B70
		internal void SetListFields(SPList list)
		{
			this.m_arrAlertsData[(int)((UIntPtr)1), (int)((UIntPtr)this.m_iRow)] = list.ID.ToByteArray();
			this.m_arrAlertsData[(int)((UIntPtr)9), (int)((UIntPtr)this.m_iRow)] = list.Title;
			this.m_arrAlertsData[(int)((UIntPtr)8), (int)((UIntPtr)this.m_iRow)] = list.RootFolderUrl;
		}

		// Token: 0x17004805 RID: 18437
		// (get) Token: 0x0600EBAE RID: 60334 RVA: 0x005C49D4 File Offset: 0x005C2BD4
		// (set) Token: 0x0600EBAF RID: 60335 RVA: 0x005C4A14 File Offset: 0x005C2C14
		[ClientCallableProperty(SetProperty = false)]
		public SPListItem Item
		{
			get
			{
				SPListItem splistItem = null;
				if (this.AlertType == SPAlertType.Item)
				{
					splistItem = this.List.GetItemById((int)this.m_arrAlertsData[(int)((UIntPtr)2), (int)((UIntPtr)this.m_iRow)]);
				}
				return splistItem;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				if (value == null)
				{
					throw new ArgumentException();
				}
				if (!this.m_newAlert)
				{
					throw new SPException(SPResource.GetString("AlertsPropertyCannotBeChanged", new object[0]));
				}
				if (this.AlertType != SPAlertType.Item)
				{
					throw new SPException(SPResource.GetString("AlertsItemNotAvailable", new object[0]));
				}
				this.m_arrAlertsData[(int)((UIntPtr)2), (int)((UIntPtr)this.m_iRow)] = value.ID;
				string text = null;
				if (value.ParentList != null && value.ParentList.BaseType == SPBaseType.DocumentLibrary)
				{
					string text2 = value["FileRef"] as string;
					if (text2 != null)
					{
						text = this.m_Alerts.Web.GetServerRelativeUrlFromUrl(text2);
					}
				}
				this.SetListFields(value.ParentList);
				this.m_arrAlertsData[(int)((UIntPtr)10), (int)((UIntPtr)this.m_iRow)] = text;
			}
		}

		// Token: 0x17004806 RID: 18438
		// (get) Token: 0x0600EBB0 RID: 60336 RVA: 0x005C4AE8 File Offset: 0x005C2CE8
		// (set) Token: 0x0600EBB1 RID: 60337 RVA: 0x005C4B16 File Offset: 0x005C2D16
		internal int AlertTypeAndScopeBits
		{
			get
			{
				object obj = this.m_arrAlertsData[(int)((UIntPtr)12), (int)((UIntPtr)this.m_iRow)];
				if (obj != null)
				{
					return (int)obj;
				}
				return 0;
			}
			set
			{
				this.m_arrAlertsData[(int)((UIntPtr)12), (int)((UIntPtr)this.m_iRow)] = value;
			}
		}

		// Token: 0x17004807 RID: 18439
		// (get) Token: 0x0600EBB2 RID: 60338 RVA: 0x005C4B34 File Offset: 0x005C2D34
		// (set) Token: 0x0600EBB3 RID: 60339 RVA: 0x005C4B70 File Offset: 0x005C2D70
		[ClientCallableProperty]
		public bool AlwaysNotify
		{
			get
			{
				object obj = this.m_arrAlertsData[(int)((UIntPtr)12), (int)((UIntPtr)this.m_iRow)];
				return obj != null && 0 != (1073741824 & (int)obj);
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				object obj = this.m_arrAlertsData[(int)((UIntPtr)12), (int)((UIntPtr)this.m_iRow)];
				int num = ((obj == null) ? 0 : ((int)obj));
				num &= -1073741825;
				if (value)
				{
					num |= 1073741824;
				}
				this.m_arrAlertsData[(int)((UIntPtr)12), (int)((UIntPtr)this.m_iRow)] = num;
			}
		}

		// Token: 0x17004808 RID: 18440
		// (get) Token: 0x0600EBB4 RID: 60340 RVA: 0x005C4BCE File Offset: 0x005C2DCE
		// (set) Token: 0x0600EBB5 RID: 60341 RVA: 0x005C4BEA File Offset: 0x005C2DEA
		[ClientCallable]
		public SPAlertDeliveryChannels DeliveryChannels
		{
			get
			{
				return (SPAlertDeliveryChannels)this.m_arrAlertsData[(int)((UIntPtr)17), (int)((UIntPtr)this.m_iRow)];
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_arrAlertsData[(int)((UIntPtr)17), (int)((UIntPtr)this.m_iRow)] = value;
			}
		}

		// Token: 0x17004809 RID: 18441
		// (get) Token: 0x0600EBB6 RID: 60342 RVA: 0x005C4C08 File Offset: 0x005C2E08
		// (set) Token: 0x0600EBB7 RID: 60343 RVA: 0x005C4C54 File Offset: 0x005C2E54
		[ClientCallableProperty(SetProperty = false)]
		public SPAlertType AlertType
		{
			get
			{
				object obj = this.m_arrAlertsData[(int)((UIntPtr)12), (int)((UIntPtr)this.m_iRow)];
				if (obj == null)
				{
					throw new SPException(SPResource.GetString("AlertsAlertTypeRequired", new object[0]));
				}
				int num = (int)obj;
				return (SPAlertType)(num & 255);
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				if (!this.m_newAlert)
				{
					throw new SPException(SPResource.GetString("AlertsPropertyCannotBeChanged", new object[0]));
				}
				object obj = this.m_arrAlertsData[(int)((UIntPtr)12), (int)((UIntPtr)this.m_iRow)];
				int num = ((obj == null) ? 0 : ((int)obj));
				num &= -256;
				num |= (int)(value & (SPAlertType)255);
				this.m_arrAlertsData[(int)((UIntPtr)12), (int)((UIntPtr)this.m_iRow)] = num;
			}
		}

		// Token: 0x1700480A RID: 18442
		// (get) Token: 0x0600EBB8 RID: 60344 RVA: 0x005C4CD0 File Offset: 0x005C2ED0
		// (set) Token: 0x0600EBB9 RID: 60345 RVA: 0x005C4D0E File Offset: 0x005C2F0E
		[ClientCallable]
		public SPEventType EventType
		{
			get
			{
				int num = (int)this.m_arrAlertsData[(int)((UIntPtr)3), (int)((UIntPtr)this.m_iRow)];
				if ((num & 4095) == 4095)
				{
					return SPEventType.All;
				}
				return (SPEventType)(num & 4095);
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_arrAlertsData[(int)((UIntPtr)3), (int)((UIntPtr)this.m_iRow)] = (int)value;
			}
		}

		// Token: 0x1700480B RID: 18443
		// (get) Token: 0x0600EBBA RID: 60346 RVA: 0x005C4D2A File Offset: 0x005C2F2A
		// (set) Token: 0x0600EBBB RID: 60347 RVA: 0x005C4D45 File Offset: 0x005C2F45
		public int EventTypeBitmask
		{
			get
			{
				return (int)this.m_arrAlertsData[(int)((UIntPtr)3), (int)((UIntPtr)this.m_iRow)];
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_arrAlertsData[(int)((UIntPtr)3), (int)((UIntPtr)this.m_iRow)] = value;
			}
		}

		// Token: 0x1700480C RID: 18444
		// (get) Token: 0x0600EBBC RID: 60348 RVA: 0x005C4D61 File Offset: 0x005C2F61
		// (set) Token: 0x0600EBBD RID: 60349 RVA: 0x005C4D7C File Offset: 0x005C2F7C
		[ClientCallable]
		public SPAlertFrequency AlertFrequency
		{
			get
			{
				return (SPAlertFrequency)this.m_arrAlertsData[(int)((UIntPtr)4), (int)((UIntPtr)this.m_iRow)];
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_arrAlertsData[(int)((UIntPtr)4), (int)((UIntPtr)this.m_iRow)] = (int)value;
			}
		}

		// Token: 0x1700480D RID: 18445
		// (get) Token: 0x0600EBBE RID: 60350 RVA: 0x005C4D98 File Offset: 0x005C2F98
		// (set) Token: 0x0600EBBF RID: 60351 RVA: 0x005C4E70 File Offset: 0x005C3070
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public DateTime AlertTime
		{
			get
			{
				if (this.AlertFrequency == SPAlertFrequency.Immediate)
				{
					throw new SPException(SPResource.GetString("AlertsAlertTimeNotAvailable", new object[0]));
				}
				object obj = this.m_arrAlertsData[(int)((UIntPtr)5), (int)((UIntPtr)this.m_iRow)];
				DateTime dateTime;
				if (obj != null)
				{
					try
					{
						if (obj is string)
						{
							string text = obj.ToString();
							string text2 = text.Substring(0, 4);
							string text3 = text.Substring(4, 2);
							string text4 = text.Substring(6);
							dateTime = Convert.ToDateTime(string.Concat(new string[] { text2, "/", text3, "/", text4 }), DateTimeFormatInfo.InvariantInfo);
						}
						else
						{
							dateTime = (DateTime)obj;
						}
						return dateTime;
					}
					catch (Exception)
					{
						return DateTime.Now;
					}
				}
				dateTime = DateTime.Now;
				return dateTime;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				if (this.AlertFrequency == SPAlertFrequency.Immediate)
				{
					throw new SPException(SPResource.GetString("AlertsAlertTimeNotAvailable", new object[0]));
				}
				this.m_arrAlertsData[(int)((UIntPtr)5), (int)((UIntPtr)this.m_iRow)] = value;
			}
		}

		// Token: 0x1700480E RID: 18446
		// (get) Token: 0x0600EBC0 RID: 60352 RVA: 0x005C4EAC File Offset: 0x005C30AC
		// (set) Token: 0x0600EBC1 RID: 60353 RVA: 0x005C4ED9 File Offset: 0x005C30D9
		[ClientCallable]
		public SPAlertStatus Status
		{
			get
			{
				object obj = this.m_arrAlertsData[(int)((UIntPtr)6), (int)((UIntPtr)this.m_iRow)];
				if (obj != null)
				{
					return (SPAlertStatus)((byte)obj);
				}
				return SPAlertStatus.On;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_arrAlertsData[(int)((UIntPtr)6), (int)((UIntPtr)this.m_iRow)] = (byte)value;
			}
		}

		// Token: 0x1700480F RID: 18447
		// (get) Token: 0x0600EBC2 RID: 60354 RVA: 0x005C4EF8 File Offset: 0x005C30F8
		// (set) Token: 0x0600EBC3 RID: 60355 RVA: 0x005C4F3A File Offset: 0x005C313A
		[ClientCallableProperty(SetProperty = false)]
		public SPUser User
		{
			get
			{
				int num = (int)this.m_arrAlertsData[(int)((UIntPtr)7), (int)((UIntPtr)this.m_iRow)];
				if (num != 0)
				{
					return this.m_Alerts.Web.SiteUsers.GetByID(num);
				}
				return null;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_arrAlertsData[(int)((UIntPtr)7), (int)((UIntPtr)this.m_iRow)] = ((value == null) ? 0 : value.ID);
			}
		}

		// Token: 0x17004810 RID: 18448
		// (get) Token: 0x0600EBC4 RID: 60356 RVA: 0x005C4F61 File Offset: 0x005C3161
		// (set) Token: 0x0600EBC5 RID: 60357 RVA: 0x005C4F7C File Offset: 0x005C317C
		[ClientCallableProperty(SetProperty = false)]
		public int UserId
		{
			get
			{
				return (int)this.m_arrAlertsData[(int)((UIntPtr)7), (int)((UIntPtr)this.m_iRow)];
			}
			internal set
			{
				this.m_arrAlertsData[(int)((UIntPtr)7), (int)((UIntPtr)this.m_iRow)] = value;
			}
		}

		// Token: 0x17004811 RID: 18449
		// (get) Token: 0x0600EBC6 RID: 60358 RVA: 0x005C4F98 File Offset: 0x005C3198
		// (set) Token: 0x0600EBC7 RID: 60359 RVA: 0x005C4FAA File Offset: 0x005C31AA
		public string DynamicRecipient
		{
			get
			{
				return this.Properties["DynamicRecipient"];
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.Properties["DynamicRecipient"] = value;
			}
		}

		// Token: 0x17004812 RID: 18450
		// (get) Token: 0x0600EBC8 RID: 60360 RVA: 0x005C4FC0 File Offset: 0x005C31C0
		internal string DefaultTitle
		{
			get
			{
				string text = (string)this.m_arrAlertsData[(int)((UIntPtr)9), (int)((UIntPtr)this.m_iRow)] + ": ";
				if (this.AlertType == SPAlertType.List)
				{
					text += SPResource.GetString("AlertsAllItems", new object[0]);
				}
				else if (this.AlertType == SPAlertType.Item)
				{
					string text2 = (string)this.m_arrAlertsData[(int)((UIntPtr)10), (int)((UIntPtr)this.m_iRow)];
					if (text2 != null)
					{
						text += text2;
					}
					else
					{
						text = text + SPResource.GetString("AlertItem", new object[0]) + " ID" + Convert.ToString((int)this.m_arrAlertsData[(int)((UIntPtr)2), (int)((UIntPtr)this.m_iRow)], CultureInfo.InvariantCulture);
					}
				}
				return text;
			}
		}

		// Token: 0x0600EBC9 RID: 60361 RVA: 0x005C5084 File Offset: 0x005C3284
		[ClientCallableMethod(Name = "UpdateAlert")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void Update()
		{
			this.Update(this.m_newAlert);
		}

		// Token: 0x0600EBCA RID: 60362 RVA: 0x005C5094 File Offset: 0x005C3294
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void Update(bool bSendMail)
		{
			SPWeb web = this.m_Alerts.Web;
			SPAlert.SanityCheck(this.AlertFrequency, this.DeliveryChannels);
			bool flag;
			int num;
			this.m_Alerts.GetUser(out flag, out num);
			num = ((this.User == null) ? 0 : this.User.ID);
			List<Tuple<IAlertUpdateHandler, string>> list = new List<Tuple<IAlertUpdateHandler, string>>();
			string text = null;
			Tuple<IAlertUpdateHandler, string> tuple;
			if (this.AlertTemplate != null)
			{
				try
				{
					string localizedXml = this.AlertTemplate.GetLocalizedXml(web.Language);
					XmlDocument xmlDocument = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(localizedXml)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					if (xmlDocument.SelectSingleNode("AlertTemplate/Properties/UpdateHandlerAssembly") != null)
					{
						string innerText = xmlDocument.SelectSingleNode("AlertTemplate/Properties/UpdateHandlerAssembly").InnerText;
						string innerText2 = xmlDocument.SelectSingleNode("AlertTemplate/Properties/UpdateHandlerClassName").InnerText;
						if (xmlDocument.SelectSingleNode("AlertTemplate/Properties/UpdateHandlerProperties") != null)
						{
							text = xmlDocument.SelectSingleNode("AlertTemplate/Properties/UpdateHandlerProperties").InnerText;
						}
						Assembly assembly = SPAssemblyLoader.Load(innerText);
						Type type = assembly.GetType(innerText2, true, false);
						object obj = Activator.CreateInstance(type);
						tuple = Tuple.Create<IAlertUpdateHandler, string>((IAlertUpdateHandler)obj, text);
						list.Add(tuple);
					}
				}
				catch (FileNotFoundException ex)
				{
					ULS.SendTraceTag(913586288U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Unexpected, "{0}", new object[] { ex.Message });
				}
			}
			tuple = this.GetInbuiltUpdateHandler();
			if (tuple != null)
			{
				list.Add(tuple);
			}
			if (this.m_PropertyBag != null)
			{
				this.m_PropertyBag.Update();
			}
			try
			{
				foreach (Tuple<IAlertUpdateHandler, string> tuple2 in list)
				{
					if (tuple2 != null && tuple2.Item1 != null && !tuple2.Item1.PreUpdate(this, this.m_Alerts.Web, this.m_newAlert, tuple2.Item2))
					{
						return;
					}
				}
			}
			catch (FileNotFoundException)
			{
			}
			string text2 = (string)this.m_arrAlertsData[(int)((UIntPtr)16), (int)((UIntPtr)this.m_iRow)];
			bool newAlert = this.m_newAlert;
			if (this.m_newAlert)
			{
				try
				{
					int num2 = ((this.AlertType == SPAlertType.Item) ? this.ItemID : 0);
					Guid guid = Guid.Empty;
					if (this.AlertType == SPAlertType.List || this.AlertType == SPAlertType.Item)
					{
						guid = this.ListID;
					}
					else if (this.AlertType == SPAlertType.Custom)
					{
						guid = this.MatchId;
					}
					string text3 = null;
					if (this.AlertType == SPAlertType.Item && this.List.BaseType == SPBaseType.DocumentLibrary)
					{
						text3 = this.m_Alerts.Web.GetServerRelativeUrlFromUrl(this.Item["FileRef"].ToString());
					}
					Guid guid2 = this.m_Alerts.Add(this.Title, guid, (uint)num2, this.EventTypeBitmask, this.AlertFrequency, (this.AlertFrequency == SPAlertFrequency.Immediate) ? DateTime.Now : this.AlertTime, this.Status, this.User, text3, this.AlertTypeAndScopeBits, this.AlertTemplateName, this.Filter, text2, bSendMail, this.DeliveryChannels, Guid.Empty);
					this.m_arrAlertsData[(int)((UIntPtr)0), (int)((UIntPtr)this.m_iRow)] = guid2.ToByteArray();
					this.m_newAlert = false;
					goto IL_0442;
				}
				catch (NullReferenceException)
				{
					throw new SPException(SPResource.GetString("AlertsPropertyNotSet", new object[0]));
				}
				catch (ArgumentNullException)
				{
					throw new SPException(SPResource.GetString("AlertsPropertyNotSet", new object[0]));
				}
			}
			int num3 = ((this.AlertType == SPAlertType.Item) ? this.ItemID : 0);
			int num4 = 1;
			try
			{
				web.Request.ModifySubscription(web.Url, (this.AlertType == SPAlertType.Custom) ? null : this.List.InternalName, this.ID.ToString(), this.AlertType == SPAlertType.Item, (uint)num3, this.EventTypeBitmask, (int)this.AlertFrequency, (this.AlertFrequency == SPAlertFrequency.Immediate) ? DateTime.Now : this.AlertTime, (int)this.Status, flag, this.Title, this.AlertTypeAndScopeBits, this.AlertTemplateName, this.Filter, text2, bSendMail, num, (int)this.DeliveryChannels, out num4);
			}
			catch (SPException ex2)
			{
				if (ex2.ErrorCode != -2130575217)
				{
					throw;
				}
				SPAlertFilterEncodeResult spalertFilterEncodeResult = (SPAlertFilterEncodeResult)num4;
				SPAlert.HandleFilterEncodingrror(spalertFilterEncodeResult, this.Filter, true);
			}
			IL_0442:
			this.ExecutePostUpdateHandlers(list, newAlert);
		}

		// Token: 0x0600EBCB RID: 60363 RVA: 0x005C559C File Offset: 0x005C379C
		private bool ExecutePostUpdateHandlers(List<Tuple<IAlertUpdateHandler, string>> updateHandlers, bool newAlert)
		{
			try
			{
				foreach (Tuple<IAlertUpdateHandler, string> tuple in updateHandlers)
				{
					try
					{
						if (tuple != null && tuple.Item1 != null && !tuple.Item1.PostUpdate(this, this.m_Alerts.Web, this.m_newAlert, tuple.Item2) && newAlert)
						{
							this.m_Alerts.Delete(this.ID);
							return false;
						}
					}
					catch (SPAlertUpdateException ex)
					{
						ULS.SendTraceTag(1069976U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "{0}", new object[] { ex.Message });
						this.m_Alerts.Delete(this.ID);
						throw;
					}
				}
			}
			catch (FileNotFoundException ex2)
			{
				ULS.SendTraceTag(913586289U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Unexpected, "{0}", new object[] { ex2.Message });
			}
			return true;
		}

		// Token: 0x0600EBCC RID: 60364 RVA: 0x005C56C0 File Offset: 0x005C38C0
		private Tuple<IAlertUpdateHandler, string> GetInbuiltUpdateHandler()
		{
			Tuple<IAlertUpdateHandler, string> tuple = null;
			if (this.AlertType != SPAlertType.Custom && this.List != null && this.List.HasExternalDataSource)
			{
				tuple = Tuple.Create<IAlertUpdateHandler, string>(new SPExternalListAlertUpdateHandler(), null);
			}
			return tuple;
		}

		// Token: 0x0600EBCD RID: 60365 RVA: 0x005C56FA File Offset: 0x005C38FA
		internal static void SanityCheck(SPAlertFrequency alertFreq, SPAlertDeliveryChannels deliveryChannel)
		{
			if (alertFreq != SPAlertFrequency.Immediate && deliveryChannel == SPAlertDeliveryChannels.Sms)
			{
				throw new ArgumentException(SPResource.GetString("AlertsSmsOnlySupportImmediateAlert", new object[0]));
			}
		}

		// Token: 0x0600EBCE RID: 60366 RVA: 0x005C571C File Offset: 0x005C391C
		internal static void SanityCheck(SPAlertCreationInformation alertCreationInformation, SPWeb web)
		{
			SPAlert.SanityCheck(alertCreationInformation.AlertFrequency, alertCreationInformation.DeliveryChannels);
			if (!SPAlert.UserIsAllowedToCreateAlerts(alertCreationInformation.User, web))
			{
				ULS.SendTraceTag(20834191U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "User is not allowed to create alerts.");
				throw new ArgumentException(SPResource.GetString("AlertsDisabled", new object[0]));
			}
			if (alertCreationInformation.AlertType == SPAlertType.List && alertCreationInformation.List == null)
			{
				ULS.SendTraceTag(20834192U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "List AlertType requires a List object.");
				throw new ArgumentException(SPResource.GetString("AlertsListCannotBeNull", new object[0]));
			}
			if (alertCreationInformation.AlertType == SPAlertType.Item && (alertCreationInformation.Item == null || alertCreationInformation.Item.ParentList == null))
			{
				ULS.SendTraceTag(20834193U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Item AlertType requires an Item object.");
				throw new ArgumentException(SPResource.GetString("AlertsItemAndParentListCannotBeNull", new object[0]));
			}
		}

		// Token: 0x0600EBCF RID: 60367 RVA: 0x005C57FC File Offset: 0x005C39FC
		internal static bool UserIsAllowedToCreateAlerts(SPUser user, SPWeb web)
		{
			string loginName = user.LoginName;
			if (web.DoesUserHavePermissions(web.CurrentUser.LoginName, SPBasePermissions.ManageAlerts))
			{
				return true;
			}
			if (user.UserId.NameId == web.CurrentUser.UserId.NameId)
			{
				return web.DoesUserHavePermissions(loginName, SPBasePermissions.CreateAlerts);
			}
			ULS.SendTraceTag(20834194U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "User does not have permissions to create an alert for another user.");
			return false;
		}

		// Token: 0x0600EBD0 RID: 60368 RVA: 0x005C5878 File Offset: 0x005C3A78
		internal static void HandleFilterEncodingrror(SPAlertFilterEncodeResult encRes, string filter, bool throwException)
		{
			string text = "Cannot use filter {0}.";
			string text2 = "";
			if (encRes <= SPAlertFilterEncodeResult.StringCompError)
			{
				if (encRes != SPAlertFilterEncodeResult.TodayTokenOffsetDaysError)
				{
					if (encRes != SPAlertFilterEncodeResult.UnknownOperatorError)
					{
						if (encRes == SPAlertFilterEncodeResult.StringCompError)
						{
							text = "Cannot use filter {0}. String comparison of type greater than or less than comparison is not supported.";
							text2 = SPResource.GetString("AlertsStringCompError", new object[0]);
						}
					}
					else
					{
						text = "Cannot use filter {0}. Unknown operator present in the filter.";
						text2 = SPResource.GetString("AlertsUnknownOperatorError", new object[0]);
					}
				}
				else
				{
					text = "Cannot use filter {0}. Today token with offset days is not supported by alerts filters.";
					text2 = SPResource.GetString("AlertsTodayTokenOffsetDaysError", new object[0]);
				}
			}
			else if (encRes != SPAlertFilterEncodeResult.QueryTagMoreThanOnceError)
			{
				if (encRes != SPAlertFilterEncodeResult.TooLongFilterError)
				{
					if (encRes == SPAlertFilterEncodeResult.UnknownError)
					{
						text = "Cannot use filter {0}. Unknown error while encoding the filter.";
						text2 = SPResource.GetString("AlertsUnknownError", new object[0]);
					}
				}
				else
				{
					text = "Cannot use filter {0}. The filter is too long.";
					text2 = SPResource.GetString("AlertsTooLongFilterError", new object[0]);
				}
			}
			else
			{
				text = "Cannot use filter {0}. Query tag occurs more than once.";
				text2 = SPResource.GetString("AlertsQueryTagMoreThanOnceError", new object[0]);
			}
			ULS.SendTraceTag(1442573U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, text, new object[] { filter });
			if (throwException)
			{
				throw new SPException(text2);
			}
		}

		// Token: 0x04009413 RID: 37907
		private const string TAG_Property = "property";

		// Token: 0x04009414 RID: 37908
		private const string ATTR_Name = "name";

		// Token: 0x04009415 RID: 37909
		private const string ATTR_Value = "value";

		// Token: 0x04009416 RID: 37910
		internal const string TAG_Miscellaneous = "miscellaneous";

		// Token: 0x04009417 RID: 37911
		internal const int alertTypeBits = 255;

		// Token: 0x04009418 RID: 37912
		internal const int alwaysNotifyBit = 1073741824;

		// Token: 0x04009419 RID: 37913
		private SPAlertCollection m_Alerts;

		// Token: 0x0400941A RID: 37914
		private object[,] m_arrAlertsData;

		// Token: 0x0400941B RID: 37915
		private uint m_iRow;

		// Token: 0x0400941C RID: 37916
		internal bool m_newAlert;

		// Token: 0x0400941D RID: 37917
		private SPAlertPropertyValues m_allProps;

		// Token: 0x0400941E RID: 37918
		private StringDictionary m_Properties;

		// Token: 0x0400941F RID: 37919
		private SPPropertyBag m_PropertyBag;
	}
}
