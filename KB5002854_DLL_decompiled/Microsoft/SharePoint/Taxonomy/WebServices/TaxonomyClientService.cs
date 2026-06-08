using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Taxonomy.WebServices;

[ScriptService]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[WebService(Namespace = "http://schemas.microsoft.com/sharepoint/taxonomy/soap/", Name = "Taxonomy web service", Description = "This web service is designed for Office client applications to use")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public sealed class TaxonomyClientService : WebService
{
	private IContainer components;

	public TaxonomyClientService()
	{
		InitializeComponent();
	}

	private void InitializeComponent()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[WebMethod]
	public string GetTermSets(string sharedServiceIds, string termSetIds, int lcid, string clientTimeStamps, string clientVersions, out string serverTermSetTimeStampXml)
	{
		ULS.SendTraceTag(1714829173u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "TaxonomyClientService: Get term sets started");
		try
		{
			SPSite val = SPContext.Current.Site;
			SPUtility.EnsureAuthentication(val.RootWeb);
			Guid[] guidsFromXml = CommonUtilities.GetGuidsFromXml(sharedServiceIds);
			Guid[] guidsFromXml2 = CommonUtilities.GetGuidsFromXml(termSetIds);
			DateTime[] dateTimesFromXmlTicks = CommonUtilities.GetDateTimesFromXmlTicks(clientTimeStamps);
			int[] intsFromXml = CommonUtilities.GetIntsFromXml(clientVersions);
			if (guidsFromXml.Length == guidsFromXml2.Length && guidsFromXml.Length == dateTimesFromXmlTicks.Length && guidsFromXml.Length == intsFromXml.Length)
			{
				TaxonomySession taxonomySession = new TaxonomySession(val);
				return taxonomySession.GetTermSetsWithAllTerms(guidsFromXml, guidsFromXml2, lcid, dateTimesFromXmlTicks, intsFromXml, out serverTermSetTimeStampXml);
			}
			ULS.SendTraceTag(1714829175u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "TaxonomyClientService: Get term sets did not finish with client time stamps and termset id counts matching");
			serverTermSetTimeStampXml = string.Empty;
			return string.Empty;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1714829176u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "TaxonomyClientService: Get term sets failed: {0}", ex);
			throw;
		}
		finally
		{
			ULS.SendTraceTag(1714829174u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "TaxonomyClientService: Get term sets finished");
		}
	}

	[WebMethod]
	public string GetTermsByLabel(string label, int lcid, StringMatchOption matchOption, int resultCollectionSize, string termIds, bool addIfNotFound)
	{
		ULS.SendTraceTag(1714829177u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "TaxonomyClientService: Get terms by label started");
		CommonUtilities.ConfirmNotNullOrEmpty(label, "label");
		try
		{
			if (matchOption == StringMatchOption.StartsWith)
			{
				string result = null;
				SuggestionsReturnObject suggestionsInternal = TaxonomyInternalService.GetSuggestionsInternal(label, lcid, Guid.Empty.ToString(), Guid.Empty.ToString(), Guid.Empty, isSpanTermStores: true, isSpanTermSets: true, isIncludeUnavailable: false, isIncludeDeprecated: false, isAddTerms: false, isIncludePathData: false, excludeKeyword: false, Guid.Empty);
				StringBuilder stringBuilder = new StringBuilder();
				XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
				xmlWriterSettings.OmitXmlDeclaration = false;
				using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, xmlWriterSettings))
				{
					xmlWriter.WriteStartDocument();
					xmlWriter.WriteStartElement("TermStore");
					foreach (SuggestionGroupReturnObject group in suggestionsInternal.Groups)
					{
						foreach (SuggestionReturnObject suggestion in group.Suggestions)
						{
							SharedTerm.SerializeToExternalFormat(xmlWriter, suggestion);
						}
					}
					if (!string.IsNullOrEmpty(termIds))
					{
						TaxonomySession session = new TaxonomySession(SPContext.Current.Site);
						List<TermStore> termStores = new List<TermStore>();
						new List<Guid>();
						List<SharedTerm> sharedTerms = new List<SharedTerm>();
						List<Guid> list = null;
						List<Guid> list2 = null;
						list = new List<Guid>();
						list2 = new List<Guid>();
						CommonUtilities.GetValidatedTermIds(session, termStores, sharedTerms, termIds, list, list2);
						if (list != null && list.Count > 0)
						{
							foreach (Guid item in list)
							{
								xmlWriter.WriteStartElement("VI");
								xmlWriter.WriteAttributeString("a9", XmlConvert.ToString(item));
								xmlWriter.WriteEndElement();
							}
						}
						if (list2 != null && list2.Count > 0)
						{
							foreach (Guid item2 in list2)
							{
								xmlWriter.WriteStartElement("II");
								xmlWriter.WriteAttributeString("a9", XmlConvert.ToString(item2));
								xmlWriter.WriteEndElement();
							}
						}
					}
					xmlWriter.WriteEndElement();
					xmlWriter.Flush();
					result = stringBuilder.ToString();
				}
				return result;
			}
			SPSite val = SPContext.Current.Site;
			SPUtility.EnsureAuthentication(val.RootWeb);
			TaxonomySession taxonomySession = new TaxonomySession(val);
			List<TermStore> list3 = new List<TermStore>();
			List<Guid> list4 = new List<Guid>();
			List<SharedTerm> list5 = new List<SharedTerm>();
			int num = 0;
			bool flag = false;
			string[] array = label.Split(';');
			string[] array2 = array;
			foreach (string text in array2)
			{
				foreach (TermStore termStore in taxonomySession.TermStores)
				{
					if (!termStore.Languages.Contains(lcid))
					{
						lcid = termStore.DefaultLanguage;
					}
					List<SharedTerm> list6 = termStore.ObjectManager.SearchTermByLabel(null, null, text, lcid, defaultLabelOnly: false, includeIdPath: false, matchOption, resultCollectionSize, getFullPath: true, termStore.DefaultLanguage, trimUnavailable: true);
					foreach (SharedTerm item3 in list6)
					{
						list5.Add(item3);
						list4.Add(item3.UniqueId);
						list3.Add(termStore);
					}
				}
				if (list5.Count == num && addIfNotFound && taxonomySession.DefaultKeywordsTermStore != null)
				{
					Term term = taxonomySession.DefaultKeywordsTermStore.KeywordsTermSet.CreateTerm(text, lcid);
					list5.Add(term.SharedTerm);
					list4.Add(term.Id);
					list3.Add(taxonomySession.DefaultKeywordsTermStore);
					flag = true;
				}
				num = list5.Count;
			}
			if (flag)
			{
				taxonomySession.DefaultKeywordsTermStore.CommitAll();
				list5.Clear();
				List<TermStore>.Enumerator enumerator7 = list3.GetEnumerator();
				List<Guid>.Enumerator enumerator8 = list4.GetEnumerator();
				while (enumerator8.MoveNext() && enumerator7.MoveNext())
				{
					list5.Add(enumerator7.Current.GetTerm(enumerator8.Current).SharedTerm);
				}
			}
			List<Guid> validatedGuids = null;
			List<Guid> invalidGuids = null;
			if (!string.IsNullOrEmpty(termIds))
			{
				validatedGuids = new List<Guid>();
				invalidGuids = new List<Guid>();
				CommonUtilities.GetValidatedTermIds(taxonomySession, list3, list5, termIds, validatedGuids, invalidGuids);
			}
			return CommonUtilities.SerializeToExternalFormat(list3, list5, lcid, 0, validatedGuids, invalidGuids);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1714829360u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "TaxonomyClientService: Get terms by label failed: {0}", ex);
			throw;
		}
		finally
		{
			ULS.SendTraceTag(1714829178u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "TaxonomyClientService: Get terms by label finished");
		}
	}

	[WebMethod]
	public string AddTerms(Guid sharedServiceId, Guid termSetId, int lcid, string newTerms)
	{
		ULS.SendTraceTag(1714829361u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "TaxonomyClientService: Add terms started");
		checked
		{
			try
			{
				SPSite val = SPContext.Current.Site;
				SPUtility.EnsureAuthentication(val.RootWeb);
				IIdentity identity = HttpContext.Current.User.Identity;
				if (!identity.IsAuthenticated)
				{
					return string.Empty;
				}
				TaxonomySession taxonomySession = new TaxonomySession(val, updateCache: true);
				TermStore termStore = ((!(termSetId == Guid.Empty)) ? taxonomySession.TermStores[sharedServiceId] : taxonomySession.DefaultKeywordsTermStore);
				List<SharedTerm> list = new List<SharedTerm>();
				List<TermStore> list2 = new List<TermStore>();
				if (termStore != null)
				{
					if (termSetId == Guid.Empty)
					{
						termSetId = termStore.KeywordsTermSet.Id;
					}
					TermSet termSet = termStore.GetTermSet(termSetId);
					if (!termSet.IsOpenForTermCreation)
					{
						return string.Empty;
					}
					using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(newTerms));
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					List<Term> list3 = new List<Term>();
					List<int> list4 = new List<int>();
					List<Term> list5 = new List<Term>();
					if (!termStore.Languages.Contains(lcid))
					{
						lcid = termStore.DefaultLanguage;
					}
					if (xmlTextReader.Read() && xmlTextReader.IsStartElement() && xmlTextReader.Name == "newTerms")
					{
						Term term = null;
						int num = 0;
						while (xmlTextReader.Read() && xmlTextReader.Name == "newTerm")
						{
							bool flag = false;
							while (!xmlTextReader.IsStartElement())
							{
								if (!xmlTextReader.Read())
								{
									flag = true;
									break;
								}
							}
							if (flag)
							{
								break;
							}
							if (xmlTextReader.Depth < num)
							{
								for (int i = 0; i < num - xmlTextReader.Depth; i++)
								{
									list5.RemoveAt(list5.Count - 1);
								}
							}
							string attribute = xmlTextReader.GetAttribute("label");
							int item = int.Parse(xmlTextReader.GetAttribute("clientId"), CultureInfo.InvariantCulture);
							if (term != null && xmlTextReader.Depth > num)
							{
								if (termSetId == Guid.Empty)
								{
									throw new ArgumentOutOfRangeException(Resources.GetString("ErrorKeywordTermSetNoHierarchy"));
								}
								list5.Add(term);
								term = term.CreateTerm(attribute, lcid);
							}
							else if (list5.Count > 0)
							{
								term = list5[list5.Count - 1].CreateTerm(attribute, lcid);
							}
							else
							{
								Guid guid = new Guid(xmlTextReader.GetAttribute("parentTermId"));
								if (termSetId == Guid.Empty && guid != Guid.Empty)
								{
									throw new ArgumentOutOfRangeException(Resources.GetString("ErrorKeywordTermSetNoHierarchy"));
								}
								TermSetItem termSetItem = null;
								Term term2 = null;
								if (guid != Guid.Empty)
								{
									term2 = termStore.GetTerm(termSetId, guid);
									termSetItem = term2;
								}
								else
								{
									termSetItem = termSet;
								}
								if (termSetItem == null)
								{
									throw new ArgumentException(Resources.GetString("ErrorParentNotFound"));
								}
								term = termSetItem.CreateTerm(attribute, lcid);
							}
							list3.Add(term);
							list4.Add(item);
							list2.Add(termStore);
							num = xmlTextReader.Depth;
						}
					}
					termStore.CommitAll();
					for (int j = 0; j < list3.Count; j++)
					{
						list3[j].ClientId = list4[j];
						list.Add(list3[j].SharedTerm);
					}
				}
				return CommonUtilities.SerializeToExternalFormat(list2, list, lcid, 0, null, null);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1714829363u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "TaxonomyClientService: Add terms failed: {0}", ex);
				throw;
			}
			finally
			{
				ULS.SendTraceTag(1714829362u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "TaxonomyClientService: Add terms finished");
			}
		}
	}

	[WebMethod]
	public string GetKeywordTermsByGuids(string termIds, int lcid)
	{
		ULS.SendTraceTag(1714829364u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "TaxonomyClientService: Get keyword terms by guids started");
		try
		{
			SPSite val = SPContext.Current.Site;
			SPUtility.EnsureAuthentication(val.RootWeb);
			Guid[] guidsFromXml = CommonUtilities.GetGuidsFromXml(termIds);
			if (guidsFromXml.Length != 0)
			{
				TaxonomySession taxonomySession = new TaxonomySession(val);
				List<TermStore> list = new List<TermStore>();
				List<SharedTerm> list2 = new List<SharedTerm>();
				foreach (TermStore termStore in taxonomySession.TermStores)
				{
					TermCollection terms = termStore.GetTerms(guidsFromXml);
					if (!termStore.Languages.Contains(lcid))
					{
						lcid = termStore.DefaultLanguage;
					}
					if (taxonomySession.OfflineTermStoreNames.Count > 0 && (terms == null || terms.Count != guidsFromXml.Length))
					{
						throw new TermStoreOperationException();
					}
					foreach (Term item in terms)
					{
						if (item != null && !item.IsDeprecated && termStore.ObjectManager.IsTermAvailableInAtLeastOneTermSet(item.SharedTerm))
						{
							list2.Add(item.SharedTerm);
							list.Add(termStore);
						}
					}
				}
				return CommonUtilities.SerializeToExternalFormat(list, list2, lcid, 0, null, null);
			}
			ULS.SendTraceTag(1107541u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "No Ids passed in to GetKeywordTermsByGuids");
			throw new ArgumentException(Resources.GetString("ErrorKeywordTermSetNoHierarchy"));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1714829366u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "TaxonomyClientService: Get keyword terms by guids failed: {0}", ex);
			throw;
		}
		finally
		{
			ULS.SendTraceTag(1714829365u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "TaxonomyClientService: Get keyword terms by guids finished");
		}
	}

	[WebMethod]
	public string GetChildTermsInTermSet(Guid sspId, int lcid, Guid termSetId)
	{
		ULS.SendTraceTag(1107542u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "TaxonomyClientService: GetChildTermsInTermSet started");
		try
		{
			using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = TaxonomyInternalService.GetTaxonomySession(SPContext.Current.Site, Guid.Empty, Guid.Empty, resetCache: true);
			TaxonomySession session = disposableTaxonomySessionWrapper.Session;
			TermStore termStore = session.TermStores[sspId];
			if (!termStore.Languages.Contains(lcid))
			{
				lcid = termStore.DefaultLanguage;
			}
			termStore.WorkingLanguage = lcid;
			TermSet termSet = termStore.GetTermSet(termSetId);
			bool hasMoreItemsBefore;
			bool hasMoreItemsAfter;
			TermCollection terms = termSet.GetTerms(Guid.Empty, int.MaxValue, includingCurrentNode: true, pagingforward: true, out hasMoreItemsBefore, out hasMoreItemsAfter);
			List<SharedTerm> list = new List<SharedTerm>();
			List<TermStore> list2 = new List<TermStore>();
			List<string> list3 = new List<string>();
			if (terms.Count > 0)
			{
				Term term = terms[0];
				TaxonomyField.GetWssIdsOfTerm(SPContext.Current.Site, termStore.Id, termSetId, term.Id, includeDescendants: true, 1);
				foreach (Term item in terms)
				{
					if (item != null && !item.IsDeprecated)
					{
						list.Add(item.SharedTerm);
						list2.Add(termStore);
						int[] wssIdsOfTerm = TaxonomyField.GetWssIdsOfTerm(SPContext.Current.Site, item.TermSet.TermStore.Id, item.TermSet.Id, item.Id, includeDescendants: false, 500);
						list3.Add(WssIdArrayToString(wssIdsOfTerm));
					}
				}
			}
			return CommonUtilities.SerializeToExternalFormat(list2, list, lcid, termSet.SharedTermSet.Id, null, null, list3);
		}
		finally
		{
			ULS.SendTraceTag(1107543u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "TaxonomyClientService: GetChildTermsInTermSet finished");
		}
	}

	[WebMethod]
	public string GetChildTermsInTerm(Guid sspId, int lcid, Guid termId, Guid termSetId)
	{
		ULS.SendTraceTag(1107544u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "TaxonomyClientService: GetChildTermsInTerm started");
		try
		{
			using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = TaxonomyInternalService.GetTaxonomySession(SPContext.Current.Site, Guid.Empty, Guid.Empty, resetCache: true);
			TaxonomySession session = disposableTaxonomySessionWrapper.Session;
			TermStore termStore = session.TermStores[sspId];
			if (!termStore.Languages.Contains(lcid))
			{
				lcid = termStore.DefaultLanguage;
			}
			termStore.WorkingLanguage = lcid;
			Term term = termStore.GetTerm(termSetId, termId);
			bool hasMoreItemsBefore;
			bool hasMoreItemsAfter;
			TermCollection terms = term.GetTerms(Guid.Empty, int.MaxValue, includingCurrentNode: true, pagingforward: true, out hasMoreItemsBefore, out hasMoreItemsAfter);
			List<SharedTerm> list = new List<SharedTerm>();
			List<TermStore> list2 = new List<TermStore>();
			List<string> list3 = new List<string>();
			TaxonomyField.GetWssIdsOfTerm(SPContext.Current.Site, termStore.Id, termSetId, termId, includeDescendants: true, 1);
			foreach (Term item in terms)
			{
				if (item != null && !item.IsDeprecated)
				{
					list.Add(item.SharedTerm);
					list2.Add(termStore);
					int[] wssIdsOfTerm = TaxonomyField.GetWssIdsOfTerm(SPContext.Current.Site, item.TermSet.TermStore.Id, item.TermSet.Id, item.Id, includeDescendants: false, 500);
					list3.Add(WssIdArrayToString(wssIdsOfTerm));
				}
			}
			return CommonUtilities.SerializeToExternalFormat(list2, list, lcid, term.TermSet.SharedTermSet.Id, null, null, list3);
		}
		finally
		{
			ULS.SendTraceTag(1107545u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "TaxonomyClientService: GetChildTermsInTerm finished");
		}
	}

	private static string WssIdArrayToString(int[] ids)
	{
		if (ids == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < ids.Length; i = checked(i + 1))
		{
			if (i != 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append(ids[i]);
		}
		return stringBuilder.ToString();
	}
}
