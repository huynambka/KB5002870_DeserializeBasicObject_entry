using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class AspxDocument : AspxControl
{
	private CssStyleSheet _cssStyleSheet;

	private List<RuleSet> _bodyRuleSets;

	internal CssStyleSheet CssStyleSheet
	{
		get
		{
			return _cssStyleSheet;
		}
		set
		{
			_cssStyleSheet = value;
		}
	}

	internal List<RuleSet> BodyRuleSets
	{
		get
		{
			return _bodyRuleSets;
		}
		set
		{
			_bodyRuleSets = value;
		}
	}

	internal AspxDocument(ConverterLogLocation logLocation)
		: base(null, AspxControlType.Document, string.Empty, logLocation)
	{
	}

	internal AspxDocument Clone(Browser browser)
	{
		AspxDocument aspxDocument = new AspxDocument(base.LogLocation);
		aspxDocument.CssStyleSheet = CssStyleSheet.Clone();
		CopyControlStateTo(aspxDocument, aspxDocument, browser);
		return aspxDocument;
	}

	internal override AspxControl Clone(AspxControl parentControl, AspxDocument ownerDocument, Browser browser)
	{
		return null;
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
	}

	internal override void Deserialize(EnhancedBinaryReader reader, Solution solution, View view)
	{
		base.Deserialize(reader, solution, view);
	}
}
