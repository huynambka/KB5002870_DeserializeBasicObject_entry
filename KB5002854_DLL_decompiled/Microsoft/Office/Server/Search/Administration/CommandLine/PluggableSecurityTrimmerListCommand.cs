using System;
using System.Collections.Generic;
using Microsoft.Search.Administration.CommandLine;

namespace Microsoft.Office.Server.Search.Administration.CommandLine;

internal class PluggableSecurityTrimmerListCommand : CommandBase
{
	internal override string HelpMessage => "\r\n    -ssp <search application name>";

	internal override void MakeDefaultParameters()
	{
		base.Parameters.Add("ssp", new Parameter("ssp", new Field(null, required: true), new ExistingSearchAppValidator()));
	}

	internal override void Execute()
	{
		m_Outcome = Result.Success;
		try
		{
			Parameter parameter = base.Parameters["ssp"];
			string value = parameter.GetValue();
			SearchServiceApplication applicationByName = SearchServiceApplication.GetApplicationByName(value);
			Content content = new Content(applicationByName);
			new List<CrawlRule>();
			for (int i = 0; i < applicationByName.PluggableSecurityTrimmerIds.Count; i++)
			{
				int num = applicationByName.PluggableSecurityTrimmerIds[i];
				string text = applicationByName.PluggableSecurityTrimmerTypeNames[i];
				string text2 = applicationByName.PluggableSecurityTrimmerProperties[i];
				bool flag = applicationByName.PluggableSecurityTrimmerIsPrePhase[i];
				CrawlRule crawlRule = null;
				foreach (CrawlRule crawlRule2 in content.CrawlRules)
				{
					if (crawlRule2.PluggableSecurityTrimmerId == Convert.ToInt32(num))
					{
						crawlRule = crawlRule2;
						break;
					}
				}
				m_OutputBuilder.Append("\tId: " + num);
				m_OutputBuilder.Append(Environment.NewLine);
				m_OutputBuilder.Append("\tTypeName: " + text);
				m_OutputBuilder.Append(Environment.NewLine);
				m_OutputBuilder.Append("\tConfigProps: " + text2);
				m_OutputBuilder.Append(Environment.NewLine);
				m_OutputBuilder.Append("\tRulePath: " + ((crawlRule != null) ? crawlRule.Path : ""));
				m_OutputBuilder.Append(Environment.NewLine);
				m_OutputBuilder.Append("\tTrimmerPhase: " + (flag ? "Pre" : "Post"));
				m_OutputBuilder.Append(Environment.NewLine);
				m_OutputBuilder.Append(Environment.NewLine);
			}
			m_OutputBuilder.Append(Environment.NewLine);
		}
		catch (Exception ex)
		{
			m_OutputBuilder.Append(ex.Message);
			m_Outcome = Result.Error;
		}
	}
}
