using System.Collections.ObjectModel;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class EnumerationEffectiveXmlSchemaFacet : EffectiveXmlSchemaFacet
{
	private Collection<string> _values;

	internal Collection<string> Values => _values;

	internal override bool UsesFunctionalityNotSupportedClientSide => false;

	internal override ClientSideFacet ClientSideFacet => ClientSideFacet.EnumerationXsdFacet;

	internal EnumerationEffectiveXmlSchemaFacet()
	{
		_values = new Collection<string>();
	}

	protected override void RenderConfigurationForClientSnippet(ScriptWriter writer)
	{
		foreach (string value in Values)
		{
			writer.WriteValue(value);
		}
	}
}
