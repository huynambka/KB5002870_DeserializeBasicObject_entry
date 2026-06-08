using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class RulesActionQueryListItem : RuleAction, IBinarySerializable
{
	internal RulesActionQueryListItem(ParsedXPath condition, RulesRuleSet rulesSet, string ruleCaption)
		: base(condition, RulesType.RulesAssignmentAction, rulesSet, ruleCaption)
	{
		_type = RulesType.RulesActionQueryListItem;
	}

	internal RulesActionQueryListItem(EnhancedBinaryReader reader, Solution solution, RulesRuleSet rulesSet)
	{
		_type = RulesType.RulesActionQueryListItem;
		_rulesSet = rulesSet;
		_condition = ParsedXPath.SerializationHelper.Deserialize(reader, solution.XPathManager);
		_ruleCaption = reader.ReadStringOrNull();
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write((int)_type);
		ParsedXPath.SerializationHelper.Serialize(writer, _condition);
		writer.WriteStringOrNull(base.RuleCaption);
	}

	internal static void ExecuteRule(Document document)
	{
		if (document.HostInformation.IsListItemPage)
		{
			if (!(document.DataAdapters[document.Solution.DataAdapters.MainQueryAdapter.Name] is Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapterListDataProvider dataAdapterListDataProvider))
			{
				ULS.SendTraceTag(1831953464u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Unexpected main data adapter in list item form. Name = {0}; Type={1}", document.Solution.DataAdapters.MainQueryAdapter.Name, document.DataAdapters[document.Solution.DataAdapters.MainQueryAdapter.Name].GetType().FullName);
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
			}
			dataAdapterListDataProvider.QueryContextItem();
		}
	}
}
