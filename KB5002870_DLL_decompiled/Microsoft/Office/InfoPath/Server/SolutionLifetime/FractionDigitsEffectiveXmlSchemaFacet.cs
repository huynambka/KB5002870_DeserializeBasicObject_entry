using System;
using System.Globalization;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class FractionDigitsEffectiveXmlSchemaFacet : EffectiveXmlSchemaFacet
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

	internal override bool UsesFunctionalityNotSupportedClientSide => true;

	internal override ClientSideFacet ClientSideFacet => ClientSideFacet.None;

	internal FractionDigitsEffectiveXmlSchemaFacet()
	{
	}

	protected override void RenderConfigurationForClientSnippet(ScriptWriter writer)
	{
		throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "This facet, {0}, is not supported client-side.", new object[1] { GetType().Name }));
	}
}
