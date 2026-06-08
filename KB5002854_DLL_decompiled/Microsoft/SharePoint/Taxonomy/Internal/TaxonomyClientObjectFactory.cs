using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Taxonomy.Internal;

[ClientCallableObjectFactory(ServerTypeId = "FEC14C62-7C3B-481b-851B-C80D7802B224")]
internal sealed class TaxonomyClientObjectFactory : ClientCallableObjectFactory
{
	private static class ClassTags
	{
		internal const int TagLength = 3;

		internal const string TaxonomySession = "ss:";

		internal const string TermStore = "st:";

		internal const string Group = "gr:";

		internal const string TermSet = "se:";

		internal const string Term = "te:";

		internal const string Label = "la:";
	}

	internal const string ServerTypeId = "FEC14C62-7C3B-481b-851B-C80D7802B224";

	internal const string TaxonomySessionCanonicalId = "ss:";

	private TaxonomySession cachedSession;

	private static Regex labelRegex = new Regex("^;([0-9]+);([^;]*);(.*)$", RegexOptions.Compiled);

	public TaxonomySession GetTaxonomySession()
	{
		if (cachedSession == null)
		{
			SPSite site = SPContext.Current.Site;
			CommonUtilities.ConfirmNotNull(site, "SPContext.Current.Site");
			if (!Security.GetIsCurrentUserAuthenticated())
			{
				throw new UnauthorizedAccessException(Resources.GetString("ErrorInsufficientPermissions"));
			}
			cachedSession = new TaxonomySession(site);
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.LogTaxonomyAppUsage) && SPAppRequestContext.Current != null)
			{
				SPUserEngagement.WriteLog("TaxonomyAppAccessed", (Dictionary<string, object>)null);
				bool flag = false;
				try
				{
					flag = cachedSession != null && !cachedSession.AppPermission.CanAccessTermStore;
				}
				catch (UnauthorizedAccessException)
				{
					SPUserEngagement.WriteLog("TaxonomyAppUnauthorized", (Dictionary<string, object>)null);
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TaxonomyAppSecurityCheck))
					{
						throw;
					}
					flag = false;
				}
				if (flag)
				{
					SPUserEngagement.WriteLog("TaxonomyAppUnauthorized", (Dictionary<string, object>)null);
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TaxonomyAppSecurityCheck))
					{
						throw new UnauthorizedAccessException(Resources.GetString("ErrorInsufficientPermissions"));
					}
				}
			}
		}
		return cachedSession;
	}

	internal static TaxonomySession GetTaxonomySessionCsom()
	{
		TaxonomySession taxonomySession = (TaxonomySession)ClientServiceOperationContext.Current.GetObjectFromObjectIdentity("FEC14C62-7C3B-481b-851B-C80D7802B224:ss:");
		CommonUtilities.ConfirmNotNull(taxonomySession, "TaxonomySession");
		return taxonomySession;
	}

	public override object GetObjectById(string objectId)
	{
		CommonUtilities.ConfirmNotNull(objectId, "objectId");
		object obj = null;
		if (objectId.Length >= 3)
		{
			string text = objectId.Substring(0, 3);
			string text2 = objectId.Substring(3);
			TaxonomySession taxonomySession = GetTaxonomySession();
			if (text == "ss:")
			{
				return taxonomySession;
			}
			Match match = null;
			string @base;
			if (text == "la:")
			{
				match = labelRegex.Match(text2);
				@base = match.Groups[3].Value;
			}
			else
			{
				@base = text2;
			}
			switch (text)
			{
			case "st:":
				obj = TraverseObjects(@base, 1, taxonomySession);
				break;
			case "gr:":
				obj = TraverseObjects(@base, 2, taxonomySession);
				break;
			case "se:":
				obj = TraverseObjects(@base, 3, taxonomySession);
				break;
			case "te:":
				obj = TraverseObjects(@base, 4, taxonomySession);
				break;
			case "la:":
			{
				Term term = (Term)TraverseObjects(@base, 4, taxonomySession);
				int labelLanguage = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
				string labelValue = match.Groups[2].Value;
				Label label = term.Labels.FirstOrDefault((Label l) => l.Language == labelLanguage && string.Compare(l.Value, labelValue, StringComparison.OrdinalIgnoreCase) == 0);
				obj = label;
				break;
			}
			}
		}
		if (obj == null)
		{
			ULS.SendTraceTag(124688u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Failed to instantiate client OM object. Invalid client object ID:" + objectId);
			throw new TermStoreOperationException(Resources.GetFormattedString("InvalidClientObjectFactoryID", objectId));
		}
		return obj;
	}

	private static object TraverseObjects(string base64, int numberOfGuids, TaxonomySession taxonomySession)
	{
		Guid[] array = DecodeBase64Guids(base64);
		if (array.Length != numberOfGuids)
		{
			return null;
		}
		TermStore termStore = taxonomySession.TermStores[array[0]];
		if (numberOfGuids == 1)
		{
			return termStore;
		}
		TermSet termSet;
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TaxonomyCsomGetGroupsPerf))
		{
			Group obj = termStore.GetGroup(array[1]);
			if (numberOfGuids == 2)
			{
				return obj;
			}
			termSet = obj.GetTermSet(array[2]);
			if (numberOfGuids == 3)
			{
				return termSet;
			}
		}
		else
		{
			Group obj2 = termStore.Groups[array[1]];
			if (numberOfGuids == 2)
			{
				return obj2;
			}
			termSet = obj2.TermSets[array[2]];
			if (numberOfGuids == 3)
			{
				return termSet;
			}
		}
		return termSet.GetTerm(array[3]);
	}

	public static string GetCanonicalId(TermStore termStore)
	{
		CommonUtilities.ConfirmNotNull(termStore, "termStore");
		return GetCanonicalIdForTermStore(termStore.Id);
	}

	private static string GetCanonicalIdForTermStore(Guid termStoreId)
	{
		return "st:" + EncodeBase64Guids(termStoreId);
	}

	internal static string GetCanonicalId(Group group)
	{
		CommonUtilities.ConfirmNotNull(group, "group");
		return "gr:" + EncodeBase64Guids(group.TermStore.Id, group.Id);
	}

	internal static string GetCanonicalId(TermSet termSet)
	{
		CommonUtilities.ConfirmNotNull(termSet, "termSet");
		return GetCanonicalIdForTermSet(termSet.TermStore.Id, termSet.Group.Id, termSet.Id);
	}

	internal static string GetCanonicalIdForTermSet(Guid termStoreId, Guid groupId, Guid termSetId)
	{
		return "se:" + EncodeBase64Guids(termStoreId, groupId, termSetId);
	}

	internal static string GetCanonicalId(Term term)
	{
		CommonUtilities.ConfirmNotNull(term, "term");
		return GetCanoncialIdForTerm(term.TermStore.Id, term.TermSet.Group.Id, term.TermSet.Id, term.Id);
	}

	internal static string GetCanoncialIdForTerm(Guid termStoreId, Guid groupId, Guid termSetId, Guid termId)
	{
		return "te:" + EncodeBase64Guids(termStoreId, groupId, termSetId, termId);
	}

	internal static string GetCanonicalId(Label label)
	{
		CommonUtilities.ConfirmNotNull(label, "label");
		Term term = label.Term;
		return "la:;" + label.Language + ";" + label.Value + ";" + EncodeBase64Guids(term.TermStore.Id, term.TermSet.Group.Id, term.TermSet.Id, term.Id);
	}

	internal static string EncodeBase64Guids(params Guid[] guids)
	{
		List<byte> list = new List<byte>(checked(guids.Length * 16));
		foreach (Guid guid in guids)
		{
			list.AddRange(guid.ToByteArray());
		}
		return Convert.ToBase64String(list.ToArray());
	}

	internal static Guid[] DecodeBase64Guids(string base64)
	{
		byte[] array = Convert.FromBase64String(base64);
		Guid[] array2 = new Guid[array.Length / 16];
		checked
		{
			for (int i = 0; i < array2.Length; i++)
			{
				byte[] array3 = new byte[16];
				Array.Copy(array, i * 16, array3, 0, 16);
				ref Guid reference = ref array2[i];
				reference = new Guid(array3);
			}
			return array2;
		}
	}
}
