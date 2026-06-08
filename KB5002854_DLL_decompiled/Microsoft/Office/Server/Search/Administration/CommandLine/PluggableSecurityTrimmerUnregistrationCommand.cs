using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration.Security;
using Microsoft.Search.Administration.CommandLine;

namespace Microsoft.Office.Server.Search.Administration.CommandLine;

internal class PluggableSecurityTrimmerUnregistrationCommand : CommandBase
{
	internal override string HelpMessage => "\r\n    -ssp <search application name>\r\n    -id <0 - 2147483647>";

	internal override void MakeDefaultParameters()
	{
		base.Parameters.Add("ssp", new Parameter("ssp", new Field(null, required: true), new ExistingSearchAppValidator()));
		base.Parameters.Add("id", new Parameter("id", new Field(null, required: true), new TrimmerIdValidator()));
	}

	internal override void Execute()
	{
		m_Outcome = Result.Success;
		try
		{
			Parameter parameter = base.Parameters["ssp"];
			string value = parameter.GetValue();
			SearchServiceApplication applicationByName = SearchServiceApplication.GetApplicationByName(value);
			PluggableSecurityTrimmerManager.Instance.SetSearchApplicationToUse(applicationByName);
			Parameter parameter2 = base.Parameters["id"];
			uint num = uint.Parse(parameter2.GetValue());
			PluggableSecurityTrimmerManager.Instance.UnregisterPluggableSecurityTrimmer(Convert.ToInt32(num));
			Content content = new Content(applicationByName);
			IList<CrawlRule> list = new List<CrawlRule>();
			foreach (CrawlRule crawlRule in content.CrawlRules)
			{
				if (crawlRule.PluggableSecurityTrimmerId == Convert.ToInt32(num))
				{
					crawlRule.PluggableSecurityTrimmerId = -1;
					crawlRule.Update();
					list.Add(crawlRule);
				}
			}
			m_OutputBuilder.Append(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.stsadm_UnregisteredTrimmerSuccess), new object[1] { num }));
			m_OutputBuilder.Append(Environment.NewLine);
			foreach (CrawlRule item in list)
			{
				m_OutputBuilder.Append(item.Path);
				m_OutputBuilder.Append(Environment.NewLine);
			}
		}
		catch (Exception ex)
		{
			m_OutputBuilder.Append(ex.Message);
			m_Outcome = Result.Error;
		}
	}
}
