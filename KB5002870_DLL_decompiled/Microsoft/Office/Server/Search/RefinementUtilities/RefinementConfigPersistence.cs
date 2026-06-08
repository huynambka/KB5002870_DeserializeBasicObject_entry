using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.RefinementUtilities;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class RefinementConfigPersistence : IRefinementConfigPersistence
{
	private const string PropertyKey_TermRefinementConfig = "_Sys_Facet_TermRefinementConfig";

	private const string PropertyKey_FullRefinementString = "_Sys_Facet_FullRefinementString";

	private const string PropertyKeyPrefix_RefinerConfig = "_Sys_Facet_RefinerConfig";

	private const string PropertyKey_RefinementConfig = "_Sys_Facet_RefinementConfig";

	private const string ClassLogPrefix = "RefinementConfigPersistence::";

	public TermRefinementConfig GetTermRefinementConfig(Term term)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		ValidateTermNotNull("RefinementConfigPersistence::GetTermRefinementConfig: ", term);
		SPMonitoredScope val = new SPMonitoredScope("RefinementConfigPersistence::GetTermRefinementConfig");
		try
		{
			ULS.SendTraceTag(1406537u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "RefinementConfigPersistence::GetTermRefinementConfig: called with parameters TermStore.Id={0}, TermSet.Id={1}, Term.Id={2}", term.TermStore.Id, term.TermSet.Id, term.Id);
			TermRefinementConfig termRefinementConfigInternal = GetTermRefinementConfigInternal(term);
			TermRefinementConfig termRefinementConfig = termRefinementConfigInternal;
			if (termRefinementConfig == null)
			{
				TermRefinementConfig termRefinementConfig2 = new TermRefinementConfig();
				termRefinementConfig2.InheritanceMode = (term.IsRoot ? InheritanceMode.Custom : InheritanceMode.Inherit);
				termRefinementConfig2.RefinementConfiguration = new RefinementConfiguration(new RefinerConfiguration[0]);
				termRefinementConfig2.ConfigurationSource = (term.IsRoot ? term : term.Parent);
				termRefinementConfig = termRefinementConfig2;
			}
			return termRefinementConfig;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void SaveTermRefinementConfig(Term term, RefinementConfiguration refinementConfiguration)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		ValidateTermNotNull("RefinementConfigPersistence::SaveTermRefinementConfig: ", term);
		SearchFeaturesUtility.ConfirmNotNull(refinementConfiguration, "refinementConfiguration");
		SPMonitoredScope val = new SPMonitoredScope("RefinementConfigPersistence::SaveTermRefinementConfig");
		try
		{
			ULS.SendTraceTag(1406538u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "RefinementConfigPersistence::SaveTermRefinementConfig: called with parameters TermStore.Id={0}, TermSet.Id={1}, Term.Id={2}", term.TermStore.Id, term.TermSet.Id, term.Id);
			SaveRefinementConfigOnTerm(term, refinementConfiguration);
			term.TermStore.CommitAll();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private int CountSubtreeRootedAt(Term term)
	{
		int num = 1;
		foreach (Term term2 in term.Terms)
		{
			num += CountSubtreeRootedAt(term2);
		}
		return num;
	}

	private void CollectDescendantsInfo(Term currentTerm, TermDescendantsInfo result, List<Term> descendantsStoppingInheritance)
	{
		TermRefinementConfig termRefinementConfigInternal = GetTermRefinementConfigInternal(currentTerm);
		if ((termRefinementConfigInternal != null && termRefinementConfigInternal.InheritanceMode == InheritanceMode.Custom) || currentTerm.IsPinnedRoot)
		{
			descendantsStoppingInheritance.Add(currentTerm);
			result.TotalNumberOfDescendants += CountSubtreeRootedAt(currentTerm);
			return;
		}
		result.TotalNumberOfDescendants++;
		result.TotalNumberOfInheritingDescendants++;
		foreach (Term term in currentTerm.Terms)
		{
			CollectDescendantsInfo(term, result, descendantsStoppingInheritance);
		}
	}

	public TermDescendantsInfo GetDescendantsInfo(Term term)
	{
		if (term == null)
		{
			throw new ArgumentNullException("term");
		}
		ULS.SendTraceTag(1954500u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "RefinementConfigPersistence::GetDescendantsInfo: called with parameters TermStore.Id={0}, TermSet.Id={1}, Term.Id={2}", term.TermStore.Id, term.TermSet.Id, term.Id);
		TermDescendantsInfo termDescendantsInfo = new TermDescendantsInfo();
		List<Term> list = new List<Term>();
		TermSet targetTermSet = null;
		if (term.IsPinned)
		{
			Term pinSource = GetPinSource(term);
			if (pinSource == null)
			{
				return null;
			}
			targetTermSet = term.TermSet;
			term = pinSource;
		}
		foreach (Term term2 in term.Terms)
		{
			CollectDescendantsInfo(term2, termDescendantsInfo, list);
		}
		if (targetTermSet != null)
		{
			list = new List<Term>(from sourceTerm in list
				select GetTermFromTermSet(targetTermSet, new TermReference(sourceTerm.Id), "RefinementConfigPersistence::GetDescendantsInfo: ") into targetTerm
				where targetTerm != null
				select targetTerm);
		}
		termDescendantsInfo.DescendantsStoppingInheritance.AddRange(list.Select((Term descTerm) => new TermInfo(descTerm)));
		return termDescendantsInfo;
	}

	private static void SaveRefinementConfigOnTerm(Term term, RefinementConfiguration refinementConfiguration)
	{
		ULS.SendTraceTag(1406548u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "RefinementConfigPersistence::SaveRefinementConfigOnTermAndChildren: Saving RefinementConfig on term of term. Term Name: {0} Term Id: {1}", term.Name, term.Id);
		foreach (KeyValuePair<string, string> customProperty in term.CustomProperties)
		{
			if (customProperty.Key.StartsWith("_Sys_Facet_RefinerConfig"))
			{
				DeleteCustomPropertyForTerm(term, customProperty.Key, "RefinementConfigPersistence::SaveRefinementConfigOnTermAndChildren: ");
			}
		}
		string[] array = new string[refinementConfiguration.refinerConfigurations.Length];
		for (int i = 0; i < refinementConfiguration.refinerConfigurations.Length; i++)
		{
			string key = (array[i] = "_Sys_Facet_RefinerConfig" + i.ToString("G"));
			RefinerConfiguration data = refinementConfiguration.refinerConfigurations[i];
			SetCustomPropertyForTerm(term, key, data.ToJson(), "RefinementConfigPersistence::SaveRefinementConfigOnTermAndChildren: ");
		}
		SetCustomPropertyForTerm(term, "_Sys_Facet_RefinementConfig", array.ToJson(), "RefinementConfigPersistence::SaveRefinementConfigOnTermAndChildren: ");
		string value = CreateFullRefinementStringAsFql(refinementConfiguration.refinerConfigurations);
		SetCustomPropertyForTerm(term, "_Sys_Facet_FullRefinementString", value, "RefinementConfigPersistence::SaveRefinementConfigOnTermAndChildren: ");
	}

	internal static RefinementConfiguration GetRefinementConfigurationForTerm(Term term)
	{
		ULS.SendTraceTag(1406550u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "RefinementConfigPersistence::GetRefinementConfigurationForTerm: Getting refinement config for term. Term Name: {0} Term Id: {1}", term.Name, term.Id);
		TermRefinementConfig termRefinementConfigInternal = GetTermRefinementConfigInternal(term);
		if (termRefinementConfigInternal != null)
		{
			return termRefinementConfigInternal.RefinementConfiguration;
		}
		return new RefinementConfiguration(new RefinerConfiguration[0]);
	}

	private static TermRefinementConfig GetTermRefinementConfigInternal(Term term)
	{
		if (term.IsPinned)
		{
			Term pinSource = GetPinSource(term);
			if (pinSource == null)
			{
				return null;
			}
			TermRefinementConfig termRefinementConfigInternal = GetTermRefinementConfigInternal(pinSource);
			if (termRefinementConfigInternal != null)
			{
				termRefinementConfigInternal.InheritanceMode = InheritanceMode.Inherit;
				return termRefinementConfigInternal;
			}
		}
		TermRefinementConfig termRefinementConfig = null;
		RefinementConfiguration refinementConfiguration = null;
		try
		{
			refinementConfiguration = GetRefinementConfigurationFromTerm(term);
		}
		catch (RefinerConfigurationException ex)
		{
			ULS.SendTraceTag(2363654u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "RefinementConfigPersistence::GetTermRefinementConfigInternal: Getting refinement config for term failed with exception. Term Name: {0} Term Id: {1} Exception: {2}", "<PII term.Name>", term.Id, ex.GetType());
		}
		if (refinementConfiguration != null)
		{
			TermRefinementConfig termRefinementConfig2 = new TermRefinementConfig();
			termRefinementConfig2.InheritanceMode = InheritanceMode.Custom;
			termRefinementConfig2.RefinementConfiguration = refinementConfiguration;
			termRefinementConfig2.ConfigurationSource = term;
			termRefinementConfig = termRefinementConfig2;
		}
		if (termRefinementConfig == null && term.Parent != null)
		{
			TermRefinementConfig termRefinementConfigInternal2 = GetTermRefinementConfigInternal(term.Parent);
			if (termRefinementConfigInternal2 != null)
			{
				termRefinementConfigInternal2.InheritanceMode = InheritanceMode.Inherit;
				return termRefinementConfigInternal2;
			}
		}
		return termRefinementConfig;
	}

	private static RefinementConfiguration GetRefinementConfigurationFromTerm(Term term)
	{
		if (term.CustomProperties.TryGetValue("_Sys_Facet_RefinementConfig", out var value))
		{
			string[] array = JsonSerializer.FromJson<string[]>(value);
			RefinerConfiguration[] array2 = new RefinerConfiguration[array.Length];
			bool flag = true;
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i];
				if (term.CustomProperties.TryGetValue(text, out value))
				{
					array2[i] = JsonSerializer.FromJson<RefinerConfiguration>(value);
					continue;
				}
				ULS.SendTraceTag(2363655u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "RefinementConfigPersistence::TryGetRefinementConfigurationJSON: No refiner configuration found in custom property {2}. Failed to deserialize refinement configuration. Term Name: {0} Term Id: {1}", term.Name, term.Id, text);
				flag = false;
			}
			return flag ? new RefinementConfiguration(array2) : null;
		}
		if (term.CustomProperties.TryGetValue("_Sys_Facet_TermRefinementConfig", out value))
		{
			return JsonSerializer.FromJson<RefinementConfiguration>(value);
		}
		return null;
	}

	internal static Term GetPinSource(Term term)
	{
		string text = "RefinementConfigPersistence::GetPinSource:";
		Term termFromTermSet = GetTermFromTermSet(term.PinSourceTermSet, new TermReference(term.Id), text);
		if (termFromTermSet == null)
		{
			ULS.SendTraceTag(1869795u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, text + "Term {0} is pinned but unable to fetch it from the source termset {1} ({2}).", term.Name, term.PinSourceTermSet.Name, term.PinSourceTermSetId);
		}
		return termFromTermSet;
	}

	private static void SetCustomPropertyForTerm(Term term, string key, string value, string logPrefix)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			DeleteCustomPropertyForTerm(term, key, logPrefix);
			return;
		}
		try
		{
			term.SetCustomProperty(key, value);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1406554u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, logPrefix + "Custom property value for key {0} exceeded maximum length (value length: {1}), or the key is invalid, cannot store it on term with id {2}. Ex: {3}", key, value.Length, term.Id, ex);
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1406555u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, logPrefix + "Saving custom property for key {0} failed on term with id {1}. The exception was: {2}", key, term.Id, ex2);
			throw;
		}
	}

	private static void DeleteCustomPropertyForTerm(Term term, string key, string logPrefix)
	{
		try
		{
			if (term.CustomProperties.ContainsKey(key))
			{
				term.DeleteCustomProperty(key);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1406556u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, logPrefix + "Unable to delete key {0} for term with id {1}. Ex: {2}", key, term.Id, ex);
			throw;
		}
	}

	private static Term GetTermFromTermSet(TermSet termSet, TermReference termReference, string logPrefix)
	{
		Term term = termSet.GetTerm(termReference.Id);
		if (term == null)
		{
			ULS.SendTraceTag(1406558u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, logPrefix + "Term with id {0} was not found in term set {1}", termReference.Id, termSet.Id);
		}
		return term;
	}

	internal static string CreateFullRefinementStringAsFql(IEnumerable<RefinerConfiguration> refinableProperties)
	{
		if (refinableProperties == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (RefinerConfiguration refinableProperty in refinableProperties)
		{
			stringBuilder.Append(refinableProperty.RefinerString());
			stringBuilder.Append(",");
		}
		if (stringBuilder.Length <= 0)
		{
			return string.Empty;
		}
		return stringBuilder.ToString(0, stringBuilder.Length - 1);
	}

	private static void ValidateTermNotNull(string logPrefix, Term term)
	{
		if (term == null)
		{
			ULS.SendTraceTag(1673109u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, logPrefix + " called with null term");
			throw new ArgumentNullException("term");
		}
	}
}
