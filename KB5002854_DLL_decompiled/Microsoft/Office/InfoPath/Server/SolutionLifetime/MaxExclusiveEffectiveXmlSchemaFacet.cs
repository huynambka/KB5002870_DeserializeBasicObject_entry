using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class MaxExclusiveEffectiveXmlSchemaFacet : EffectiveXmlSchemaFacet
{
	private string _value;

	internal string Value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = value;
		}
	}

	internal override bool UsesFunctionalityNotSupportedClientSide => false;

	internal override ClientSideFacet ClientSideFacet => ClientSideFacet.MaxExclusiveXsdFacet;

	internal MaxExclusiveEffectiveXmlSchemaFacet()
	{
	}

	protected override void RenderConfigurationForClientSnippet(ScriptWriter writer)
	{
		writer.WriteValue(Value);
	}
}
