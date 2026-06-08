using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Cmdlet;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SecurityTrimmer
{
	public SearchServiceApplication SearchApp { get; private set; }

	public int Id { get; private set; }

	public string TypeName { get; private set; }

	public string Properties { get; private set; }

	public bool IsPrePhase { get; private set; }

	public string CrawlRulePath { get; private set; }

	internal SecurityTrimmer(SearchServiceApplication searchApplication, int id, string typeName, string properties, bool isPrePhase, CrawlRule crawlRule)
	{
		Id = id;
		TypeName = typeName;
		Properties = properties;
		IsPrePhase = isPrePhase;
		SearchApp = searchApplication;
		if (crawlRule == null)
		{
			CrawlRulePath = "{0}{}";
		}
		else
		{
			CrawlRulePath = "{1}{" + crawlRule.Path + "}";
		}
	}

	internal SecurityTrimmer(Content content, SearchServiceApplication searchApplication, int index)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		SearchApp = searchApplication;
		Id = SearchApp.PluggableSecurityTrimmerIds[index];
		TypeName = SearchApp.PluggableSecurityTrimmerTypeNames[index];
		Properties = SearchApp.PluggableSecurityTrimmerProperties[index];
		IsPrePhase = SearchApp.PluggableSecurityTrimmerIsPrePhase[index];
		int num = 0;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{");
		foreach (CrawlRule crawlRule in content.CrawlRules)
		{
			CrawlRule val = crawlRule;
			if (val.PluggableSecurityTrimmerId == Id && !string.IsNullOrEmpty(val.Path))
			{
				if (num > 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(val.Path);
				num++;
			}
		}
		stringBuilder.Append("}");
		CrawlRulePath = "{" + num.ToString(CultureInfo.InvariantCulture) + "}" + stringBuilder;
	}
}
