using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class PatternEffectiveXmlSchemaFacet : EffectiveXmlSchemaFacet
{
	internal sealed class AndedItems<ItemType> : List<ItemType>
	{
	}

	internal sealed class OredItems<ItemType> : List<ItemType>
	{
	}

	private AndedItems<OredItems<string>> _values;

	internal AndedItems<OredItems<string>> Values => _values;

	internal override bool UsesFunctionalityNotSupportedClientSide
	{
		get
		{
			bool flag = true;
			foreach (OredItems<string> value in Values)
			{
				foreach (string item in value)
				{
					flag &= PatternCondition.IsSupportedOnClient(item);
				}
			}
			return !flag;
		}
	}

	internal override ClientSideFacet ClientSideFacet
	{
		get
		{
			if (!IsAnyExpressionSupportedClientSide)
			{
				return ClientSideFacet.None;
			}
			return ClientSideFacet.PatternXsdFacet;
		}
	}

	private bool IsAnyExpressionSupportedClientSide
	{
		get
		{
			bool flag = false;
			foreach (OredItems<string> value in Values)
			{
				foreach (string item in value)
				{
					flag |= PatternCondition.IsSupportedOnClient(item);
				}
			}
			return flag;
		}
	}

	internal PatternEffectiveXmlSchemaFacet()
	{
		_values = new AndedItems<OredItems<string>>();
	}

	protected override void RenderConfigurationForClientSnippet(ScriptWriter writer)
	{
		if (ClientSideFacet == ClientSideFacet.None)
		{
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "This facet, {0}, is not supported client-side.", new object[1] { GetType().Name }));
		}
		foreach (OredItems<string> value in Values)
		{
			bool flag = true;
			foreach (string item in value)
			{
				flag &= PatternCondition.IsSupportedOnClient(item);
			}
			if (!flag)
			{
				continue;
			}
			writer.WriteStartArray();
			foreach (string item2 in value)
			{
				writer.WriteValue(item2);
			}
			writer.WriteEndArray();
		}
	}
}
