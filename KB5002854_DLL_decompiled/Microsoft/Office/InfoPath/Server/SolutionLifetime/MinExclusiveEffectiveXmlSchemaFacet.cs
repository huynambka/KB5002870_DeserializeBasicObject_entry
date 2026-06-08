using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class MinExclusiveEffectiveXmlSchemaFacet : EffectiveXmlSchemaFacet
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

	internal override ClientSideFacet ClientSideFacet => ClientSideFacet.MinExclusiveXsdFacet;

	internal MinExclusiveEffectiveXmlSchemaFacet()
	{
	}

	protected override void RenderConfigurationForClientSnippet(ScriptWriter writer)
	{
		writer.WriteValue(Value);
	}
}
