using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001735 RID: 5941
	[SubsetCallableType]
	[ClientCallableType(Name = "WebTemplateCollection", ServerTypeId = "{15c2ecda-d49e-4fda-97c8-c538a203dfb5}", CollectionChildItemType = typeof(SPWebTemplate), CollectionIndexerMethodClientName = "GetByName", SampleUrl = "{apiroot}/web/GetAvailableWebTemplates({languageid},{includecrosslanguage})")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPWebTemplateCollection : SPBaseCollection
	{
		// Token: 0x0600F5B6 RID: 62902 RVA: 0x005FFD97 File Offset: 0x005FDF97
		internal SPWebTemplateCollection()
		{
			this.m_Templates = new ArrayList();
			this.m_TemplateNameToIndex = new Dictionary<string, int>();
		}

		// Token: 0x0600F5B7 RID: 62903 RVA: 0x005FFDB8 File Offset: 0x005FDFB8
		internal SPWebTemplateCollection(ArrayList webTemplatesArray)
			: this()
		{
			foreach (object obj in webTemplatesArray)
			{
				SPWebTemplate spwebTemplate = (SPWebTemplate)obj;
				this.Add(spwebTemplate);
			}
			this.m_isDirty = false;
		}

		// Token: 0x0600F5B8 RID: 62904 RVA: 0x005FFE1C File Offset: 0x005FE01C
		internal SPWebTemplateCollection(string xmlWebTemplates, uint LCID)
			: this()
		{
			this.GetWebTemplatesFromXml(null, xmlWebTemplates, LCID);
			this.m_isDirty = false;
		}

		// Token: 0x0600F5B9 RID: 62905 RVA: 0x005FFE34 File Offset: 0x005FE034
		internal SPWebTemplateCollection(SPSite site, uint localeId, int compatibilityLevel)
			: this()
		{
			if (site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1668167030U, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentNullException));
			}
			int num = site.CompatibilityLevel;
			if (num != compatibilityLevel)
			{
				num = compatibilityLevel;
			}
			using (SPRequest requestNoAuth = SPFarm.RequestNoAuth)
			{
				string webTemplates = requestNoAuth.GetWebTemplates(localeId, num);
				this.GetWebTemplatesFromXml(site, webTemplates, localeId);
			}
			this.GetFeatureWebTemplates(site, localeId, num);
			SPWebService contentService = SPWebService.ContentService;
			if (contentService == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.InvariantCulture, "DoesNotSupportWebTemplate", new object[0]));
			}
			foreach (SPPersistedCustomWebTemplate sppersistedCustomWebTemplate in contentService.GalleryCustomTemplates)
			{
				if (sppersistedCustomWebTemplate.LocaleId == localeId)
				{
					this.Add(new SPCustomWebTemplate(sppersistedCustomWebTemplate));
				}
			}
			this.m_isDirty = false;
		}

		// Token: 0x0600F5BA RID: 62906 RVA: 0x005FFF38 File Offset: 0x005FE138
		internal SPWebTemplateCollection(SPWeb web, uint localeId)
			: this()
		{
			if (web == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(864911U, ULSCat.msoulscat_WSS_General, "web", typeof(ArgumentNullException));
			}
			this.GetFeatureWebTemplatesFromWebSolutions(web, localeId);
			this.m_isDirty = false;
		}

		// Token: 0x0600F5BB RID: 62907 RVA: 0x005FFF70 File Offset: 0x005FE170
		internal SPWebTemplateCollection(SPListItemCollection customTemplates, int itemCount, uint LCID)
			: this()
		{
			SPWebTemplateCollection spwebTemplateCollection = null;
			if (itemCount > 0)
			{
				spwebTemplateCollection = customTemplates.List.ParentWeb.Site.GetWebTemplates(LCID);
			}
			if (spwebTemplateCollection == null)
			{
				return;
			}
			for (int i = 0; i < itemCount; i++)
			{
				try
				{
					SPListItem splistItem = customTemplates[i];
					int num = 2;
					object value = splistItem.GetValue("MajorVersion");
					if (value != null)
					{
						try
						{
							num = Convert.ToInt32(value, CultureInfo.InvariantCulture);
						}
						catch (InvalidCastException)
						{
						}
					}
					if (num >= 3)
					{
						int num2 = Convert.ToInt32(splistItem.GetValue("TemplateId"), CultureInfo.InvariantCulture);
						bool flag;
						bool flag2;
						string text;
						string text2;
						string text3;
						if (LCID > 0U)
						{
							int num3 = 0;
							try
							{
								num3 = Convert.ToInt32(splistItem.GetValue("Configuration"), CultureInfo.InvariantCulture);
							}
							catch
							{
							}
							SPWebTemplate webTemplateByIdConfiguration = spwebTemplateCollection.GetWebTemplateByIdConfiguration(num2, num3);
							if (webTemplateByIdConfiguration == null)
							{
								goto IL_018A;
							}
							flag = webTemplateByIdConfiguration.IsRootWebOnly;
							flag2 = webTemplateByIdConfiguration.IsSubWebOnly;
							text = webTemplateByIdConfiguration.DisplayCategory;
							text2 = webTemplateByIdConfiguration.FilterCategories;
							text3 = webTemplateByIdConfiguration.ImageUrl;
						}
						else
						{
							flag = false;
							flag2 = false;
							text = null;
							text2 = null;
							text3 = "/" + SPUtility.ContextLayoutsFolder + "/images/custprev.png";
						}
						if (LCID == 0U || LCID == Convert.ToUInt32(splistItem.GetValue("Language"), CultureInfo.InvariantCulture))
						{
							SPCustomWebTemplate spcustomWebTemplate = new SPCustomWebTemplate(i, num2, (string)splistItem.GetValue("FileLeafRef"), (string)splistItem.GetValue("TemplateTitle"), (string)splistItem.GetValue("TemplateDescription"), text3, false, Convert.ToBoolean(splistItem.GetValue("Hidden"), CultureInfo.InvariantCulture), LCID, null, null, null, flag, flag2, text, text2);
							this.Add(spcustomWebTemplate);
						}
					}
				}
				catch
				{
				}
				IL_018A:;
			}
			this.m_isDirty = false;
		}

		// Token: 0x0600F5BC RID: 62908 RVA: 0x00600168 File Offset: 0x005FE368
		private void GetFeatureWebTemplates(SPSite site, uint localeId, int compatibilityLevel)
		{
			SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
			CultureInfo cultureInfo = CultureInfo.GetCultureInfo((int)localeId);
			List<SPWebTemplateElement> list = availableProvider.QueryForWebTemplates(site, cultureInfo);
			if (list != null)
			{
				foreach (SPWebTemplateElement spwebTemplateElement in list)
				{
					SPFeatureWebTemplate spfeatureWebTemplate = SPWebTemplateElement.CreateFeatureWebTemplateFromFeatureWebTemplateElement(spwebTemplateElement, localeId);
					if (compatibilityLevel == spfeatureWebTemplate.CompatibilityLevel)
					{
						this.Add(spfeatureWebTemplate);
					}
				}
			}
		}

		// Token: 0x0600F5BD RID: 62909 RVA: 0x006001E8 File Offset: 0x005FE3E8
		private void GetFeatureWebTemplatesFromWebSolutions(SPWeb web, uint localeId)
		{
			SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
			CultureInfo cultureInfo = CultureInfo.GetCultureInfo((int)localeId);
			List<SPWebTemplateElement> list = availableProvider.QueryWebSolutionsForWebTemplates(web, cultureInfo);
			if (list != null)
			{
				foreach (SPWebTemplateElement spwebTemplateElement in list)
				{
					SPFeatureWebTemplate spfeatureWebTemplate = SPWebTemplateElement.CreateFeatureWebTemplateFromFeatureWebTemplateElement(spwebTemplateElement, localeId);
					this.Add(spfeatureWebTemplate);
				}
			}
		}

		// Token: 0x0600F5BE RID: 62910 RVA: 0x0060025C File Offset: 0x005FE45C
		private void GetWebTemplatesFromXml(SPSite site, string xmlWebTemplates, uint localeId)
		{
			if (site == null && SPContext.Current != null)
			{
				site = SPContext.Current.Site;
			}
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xmlWebTemplates)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlElement documentElement = xmlDocument.DocumentElement;
			foreach (object obj in documentElement.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				int num = SPUtility.XmlAttrAsInt32(xmlNode, "Version", 0);
				string text = null;
				if (num >= 15)
				{
					text = SPUtility.XmlGetAttrVal(xmlNode, "UserLicensingId");
					if (!string.IsNullOrEmpty(text) && site != null && !site.WebApplication.IsUserLicensedForEntity(text))
					{
						continue;
					}
				}
				string text2 = SPUtility.XmlGetAttrVal(xmlNode, "Name");
				string text3 = SPUtility.XmlGetAttrVal(xmlNode, "Title");
				string text4 = SPUtility.XmlGetAttrVal(xmlNode, "Description");
				string text5 = SPUtility.XmlGetAttrVal(xmlNode, "ImageUrl");
				int num2 = SPUtility.XmlAttrAsInt32(xmlNode, "ID", 0);
				string text6 = SPUtility.XmlGetAttrVal(xmlNode, "SetupPath");
				bool flag = SPUtility.XmlIsAttrTrue(xmlNode, "Unique");
				bool flag2 = SPUtility.XmlIsAttrTrue(xmlNode, "Hidden");
				string text7 = null;
				string text8 = null;
				string text9 = null;
				string text10 = null;
				string text11 = null;
				bool flag3 = true;
				bool flag4 = true;
				Guid empty = Guid.Empty;
				if (num >= 3)
				{
					text7 = SPUtility.XmlGetAttrVal(xmlNode, "ProvisionAssembly");
					text8 = SPUtility.XmlGetAttrVal(xmlNode, "ProvisionClass");
					text9 = SPUtility.XmlGetAttrVal(xmlNode, "ProvisionData");
					text10 = SPUtility.XmlGetAttrVal(xmlNode, "FilterCategories");
					text11 = SPUtility.XmlGetAttrVal(xmlNode, "DisplayCategory");
					flag3 = !SPUtility.XmlIsAttrFalse(xmlNode, "AllowGlobalFeatureAssociations");
					string text12 = SPUtility.XmlGetAttrVal(xmlNode, "VisibilityFeatureDependency");
					if (!string.IsNullOrEmpty(text12))
					{
						empty = new Guid(text12);
					}
					flag4 = !SPUtility.XmlIsAttrFalse(xmlNode, "SupportsMultilingualUI");
				}
				bool flag5 = SPUtility.XmlIsAttrTrue(xmlNode, "HideInSelfServiceCreation");
				string text13 = SPUtility.XmlGetAttrVal(xmlNode, "DarkDeploymentFeatureId");
				bool flag6 = SPUtility.XmlIsAttrTrue(xmlNode, "RootWebOnly");
				bool flag7 = SPUtility.XmlIsAttrTrue(xmlNode, "SubWebOnly");
				SPWebTemplate spwebTemplate = new SPWebTemplate(num2, text2, text3, text4, text5, num, flag, flag2, localeId, text7, text8, text9, flag6, flag7, text10, text11, text6, flag3, empty, flag4, flag5, text, text13);
				this.Add(spwebTemplate);
			}
		}

		// Token: 0x0600F5BF RID: 62911 RVA: 0x006004E8 File Offset: 0x005FE6E8
		internal override object ItemAtIndex(int i)
		{
			if (this.m_isDirty)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(1668167031U, ULSCat.msoulscat_WSS_General, "DirtyCollection", new object[0]);
			}
			return this[i];
		}

		// Token: 0x0600F5C0 RID: 62912 RVA: 0x00600514 File Offset: 0x005FE714
		internal void Add(SPWebTemplate wt)
		{
			string text = wt.ID.ToString(CultureInfo.InvariantCulture) + wt.Name + wt.Title + wt.Lcid.ToString(CultureInfo.InvariantCulture);
			if (!this.m_TemplateNameToIndex.ContainsKey(text))
			{
				this.m_TemplateNameToIndex.Add(text, this.m_Templates.Count);
				this.m_Templates.Add(wt);
				return;
			}
			throw new ArgumentException(SPResource.GetString("InvalidArgsToWebTemplate", new object[0]));
		}

		// Token: 0x0600F5C1 RID: 62913 RVA: 0x006005A4 File Offset: 0x005FE7A4
		private SPWebTemplate GetWebTemplateByIdConfiguration(int templateId, int config)
		{
			foreach (object obj in this.m_Templates)
			{
				SPWebTemplate spwebTemplate = (SPWebTemplate)obj;
				if (spwebTemplate.ID == templateId && spwebTemplate.Configuration == config)
				{
					return spwebTemplate;
				}
			}
			return null;
		}

		// Token: 0x0600F5C2 RID: 62914 RVA: 0x00600610 File Offset: 0x005FE810
		internal override void Undirty()
		{
		}

		// Token: 0x0600F5C3 RID: 62915 RVA: 0x00600612 File Offset: 0x005FE812
		internal void Dirty()
		{
			this.m_isDirty = true;
		}

		// Token: 0x17004BE4 RID: 19428
		// (get) Token: 0x0600F5C4 RID: 62916 RVA: 0x0060061B File Offset: 0x005FE81B
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.m_isDirty)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(1668167032U, ULSCat.msoulscat_WSS_General, "DirtyCollection", new object[0]);
				}
				return this.m_Templates.Count;
			}
		}

		// Token: 0x17004BE5 RID: 19429
		// (get) Token: 0x0600F5C5 RID: 62917 RVA: 0x0060064A File Offset: 0x005FE84A
		internal override bool IsDirty
		{
			get
			{
				return this.m_isDirty;
			}
		}

		// Token: 0x17004BE6 RID: 19430
		public SPWebTemplate this[int index]
		{
			get
			{
				if (this.m_isDirty)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(1668167033U, ULSCat.msoulscat_WSS_General, "DirtyCollection", new object[0]);
				}
				return (SPWebTemplate)this.m_Templates[index];
			}
		}

		// Token: 0x17004BE7 RID: 19431
		public SPWebTemplate this[[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableParameter(Name = "name")] string strKey]
		{
			[ClientCallableExceptionConstraint(FixedId = "System.ArgumentException$0", ErrorType = typeof(ArgumentException), Condition = "The web template specified by strKey does not exist.")]
			[ClientCallableMethod(Name = "GetByName", CacheReturnValue = true, CaseInsensitiveCache = true, OperationType = OperationType.Read)]
			get
			{
				SPWebTemplate spwebTemplate = this.TryGetByKey(strKey);
				if (spwebTemplate == null)
				{
					throw new ArgumentException(SPResource.GetString("InvalidArgsToWebTemplate", new object[] { strKey }), "WebTemplate");
				}
				return spwebTemplate;
			}
		}

		// Token: 0x0600F5C8 RID: 62920 RVA: 0x006006C4 File Offset: 0x005FE8C4
		internal SPWebTemplate TryGetByKey(string key)
		{
			if (this.m_isDirty)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(1668167034U, ULSCat.msoulscat_WSS_General, "DirtyCollection", new object[0]);
			}
			string text = key + "#0";
			string text2 = key;
			if (!text2.EndsWith(".stp", StringComparison.OrdinalIgnoreCase))
			{
				text2 += ".stp";
			}
			foreach (object obj in this.m_Templates)
			{
				SPWebTemplate spwebTemplate = (SPWebTemplate)obj;
				if (SPUtility.StsCompareStrings(spwebTemplate.Name, key) || SPUtility.StsCompareStrings(spwebTemplate.BaseName, key) || SPUtility.StsCompareStrings(spwebTemplate.Name, text))
				{
					return spwebTemplate;
				}
				SPCustomWebTemplate spcustomWebTemplate = spwebTemplate as SPCustomWebTemplate;
				if (spcustomWebTemplate != null && (SPUtility.StsCompareStrings(spcustomWebTemplate.FileName, key) || SPUtility.StsCompareStrings(spcustomWebTemplate.FileName, text2) || SPUtility.StsCompareStrings(spcustomWebTemplate.Title, key)))
				{
					return spwebTemplate;
				}
			}
			return null;
		}

		// Token: 0x0600F5C9 RID: 62921 RVA: 0x006007D4 File Offset: 0x005FE9D4
		internal static Dictionary<int, string> GetWebTemplateNameDict()
		{
			Dictionary<int, string> dictionary = null;
			if (SPWebTemplateCollection.s_dictWebTemplates == null)
			{
				dictionary = new Dictionary<int, string>();
				using (SPSite centralAdminSite = SPWebTemplateCollection.GetCentralAdminSite())
				{
					if (centralAdminSite != null)
					{
						for (int i = 15; i >= 14; i--)
						{
							foreach (object obj in SPLanguageSettings.GetGlobalInstalledLanguages(i))
							{
								SPLanguage splanguage = (SPLanguage)obj;
								uint lcid = (uint)splanguage.LCID;
								SPWebTemplateCollection webTemplates = centralAdminSite.GetWebTemplates(lcid, i);
								foreach (object obj2 in webTemplates)
								{
									SPWebTemplate spwebTemplate = (SPWebTemplate)obj2;
									dictionary[spwebTemplate.ID] = spwebTemplate.BaseName;
								}
							}
						}
					}
				}
				Interlocked.CompareExchange<Dictionary<int, string>>(ref SPWebTemplateCollection.s_dictWebTemplates, dictionary, null);
			}
			else
			{
				dictionary = SPWebTemplateCollection.s_dictWebTemplates;
			}
			return dictionary;
		}

		// Token: 0x0600F5CA RID: 62922 RVA: 0x006008FC File Offset: 0x005FEAFC
		private static SPSite GetCentralAdminSite()
		{
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			if (local == null)
			{
				return null;
			}
			SPSite spsite = null;
			Uri responseUri = local.GetResponseUri(SPUrlZone.Default);
			if (responseUri != null)
			{
				spsite = local.Sites[responseUri.AbsoluteUri];
			}
			return spsite;
		}

		// Token: 0x040098C6 RID: 39110
		private Dictionary<string, int> m_TemplateNameToIndex;

		// Token: 0x040098C7 RID: 39111
		private ArrayList m_Templates;

		// Token: 0x040098C8 RID: 39112
		private bool m_isDirty;

		// Token: 0x040098C9 RID: 39113
		private static Dictionary<int, string> s_dictWebTemplates;
	}
}
