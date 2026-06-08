using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class MaxLengthEffectiveXmlSchemaFacet : EffectiveXmlSchemaFacet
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

	internal override ClientSideFacet ClientSideFacet => ClientSideFacet.MaxLengthXsdFacet;

	internal MaxLengthEffectiveXmlSchemaFacet()
	{
	}

	protected override void RenderConfigurationForClientSnippet(ScriptWriter writer, bool isListDatatype)
	{
		base.RenderConfigurationForClientSnippet(writer, isListDatatype);
		writer.WriteValue(isListDatatype ? "1" : "0");
	}

	protected override void RenderConfigurationForClientSnippet(ScriptWriter writer)
	{
		writer.WriteValue(Value);
	}
}
