using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class EffectiveXmlSchemaFacets
{
	private LengthEffectiveXmlSchemaFacet _length;

	private MinLengthEffectiveXmlSchemaFacet _minLength;

	private MaxLengthEffectiveXmlSchemaFacet _maxLength;

	private PatternEffectiveXmlSchemaFacet _pattern;

	private EnumerationEffectiveXmlSchemaFacet _enumeration;

	private WhiteSpaceEffectiveXmlSchemaFacet _whiteSpace;

	private MaxInclusiveEffectiveXmlSchemaFacet _maxInclusive;

	private MaxExclusiveEffectiveXmlSchemaFacet _maxExclusive;

	private MinExclusiveEffectiveXmlSchemaFacet _minExclusive;

	private MinInclusiveEffectiveXmlSchemaFacet _minInclusive;

	private TotalDigitsEffectiveXmlSchemaFacet _totalDigits;

	private FractionDigitsEffectiveXmlSchemaFacet _fractionDigits;

	internal LengthEffectiveXmlSchemaFacet Length
	{
		get
		{
			return _length;
		}
		set
		{
			_length = value;
		}
	}

	internal MinLengthEffectiveXmlSchemaFacet MinLength
	{
		get
		{
			return _minLength;
		}
		set
		{
			_minLength = value;
		}
	}

	internal MaxLengthEffectiveXmlSchemaFacet MaxLength
	{
		get
		{
			return _maxLength;
		}
		set
		{
			_maxLength = value;
		}
	}

	internal PatternEffectiveXmlSchemaFacet Pattern
	{
		get
		{
			return _pattern;
		}
		set
		{
			_pattern = value;
		}
	}

	internal EnumerationEffectiveXmlSchemaFacet Enumeration
	{
		get
		{
			return _enumeration;
		}
		set
		{
			_enumeration = value;
		}
	}

	internal WhiteSpaceEffectiveXmlSchemaFacet WhiteSpace
	{
		get
		{
			return _whiteSpace;
		}
		set
		{
			_whiteSpace = value;
		}
	}

	internal MaxInclusiveEffectiveXmlSchemaFacet MaxInclusive
	{
		get
		{
			return _maxInclusive;
		}
		set
		{
			_maxInclusive = value;
		}
	}

	internal MaxExclusiveEffectiveXmlSchemaFacet MaxExclusive
	{
		get
		{
			return _maxExclusive;
		}
		set
		{
			_maxExclusive = value;
		}
	}

	internal MinExclusiveEffectiveXmlSchemaFacet MinExclusive
	{
		get
		{
			return _minExclusive;
		}
		set
		{
			_minExclusive = value;
		}
	}

	internal MinInclusiveEffectiveXmlSchemaFacet MinInclusive
	{
		get
		{
			return _minInclusive;
		}
		set
		{
			_minInclusive = value;
		}
	}

	internal TotalDigitsEffectiveXmlSchemaFacet TotalDigits
	{
		get
		{
			return _totalDigits;
		}
		set
		{
			_totalDigits = value;
		}
	}

	internal FractionDigitsEffectiveXmlSchemaFacet FractionDigits
	{
		get
		{
			return _fractionDigits;
		}
		set
		{
			_fractionDigits = value;
		}
	}

	internal bool UsesFunctionalityNotSupportedClientSide
	{
		get
		{
			if ((Length == null || !Length.UsesFunctionalityNotSupportedClientSide) && (MinLength == null || !MinLength.UsesFunctionalityNotSupportedClientSide) && (MaxLength == null || !MaxLength.UsesFunctionalityNotSupportedClientSide) && (Pattern == null || !Pattern.UsesFunctionalityNotSupportedClientSide) && (Enumeration == null || !Enumeration.UsesFunctionalityNotSupportedClientSide) && (WhiteSpace == null || !WhiteSpace.UsesFunctionalityNotSupportedClientSide) && (MaxInclusive == null || !MaxInclusive.UsesFunctionalityNotSupportedClientSide) && (MaxExclusive == null || !MaxExclusive.UsesFunctionalityNotSupportedClientSide) && (MinExclusive == null || !MinExclusive.UsesFunctionalityNotSupportedClientSide) && (MinInclusive == null || !MinInclusive.UsesFunctionalityNotSupportedClientSide) && (TotalDigits == null || !TotalDigits.UsesFunctionalityNotSupportedClientSide))
			{
				if (FractionDigits != null)
				{
					return FractionDigits.UsesFunctionalityNotSupportedClientSide;
				}
				return false;
			}
			return true;
		}
	}

	internal EffectiveXmlSchemaFacets()
	{
	}

	internal void Add(EffectiveXmlSchemaFacets facets)
	{
		if (facets.Length != null)
		{
			Length = facets.Length;
		}
		if (facets.MinLength != null)
		{
			MinLength = facets.MinLength;
		}
		if (facets.MaxLength != null)
		{
			MaxLength = facets.MaxLength;
		}
		if (facets.Pattern != null)
		{
			if (Pattern == null)
			{
				Pattern = new PatternEffectiveXmlSchemaFacet();
			}
			foreach (PatternEffectiveXmlSchemaFacet.OredItems<string> value in facets.Pattern.Values)
			{
				Pattern.Values.Insert(0, value);
			}
		}
		if (facets.Enumeration != null)
		{
			Enumeration = facets.Enumeration;
		}
		if (facets.WhiteSpace != null)
		{
			WhiteSpace = facets.WhiteSpace;
		}
		if (facets.MaxInclusive != null)
		{
			MaxInclusive = facets.MaxInclusive;
		}
		if (facets.MaxExclusive != null)
		{
			MaxExclusive = facets.MaxExclusive;
		}
		if (facets.MinExclusive != null)
		{
			MinExclusive = facets.MinExclusive;
		}
		if (facets.MinInclusive != null)
		{
			MinInclusive = facets.MinInclusive;
		}
		if (facets.TotalDigits != null)
		{
			TotalDigits = facets.TotalDigits;
		}
		if (facets.FractionDigits != null)
		{
			FractionDigits = facets.FractionDigits;
		}
	}

	internal void RenderAsClientSnippet(ScriptWriter writer, bool isListDatatype)
	{
		writer.WriteStartArray();
		if (Length != null)
		{
			Length.RenderAsClientSnippet(writer, isListDatatype);
		}
		if (MinLength != null)
		{
			MinLength.RenderAsClientSnippet(writer, isListDatatype);
		}
		if (MaxLength != null)
		{
			MaxLength.RenderAsClientSnippet(writer, isListDatatype);
		}
		if (Pattern != null)
		{
			Pattern.RenderAsClientSnippet(writer, isListDatatype);
		}
		if (Enumeration != null)
		{
			Enumeration.RenderAsClientSnippet(writer, isListDatatype);
		}
		if (WhiteSpace != null)
		{
			WhiteSpace.RenderAsClientSnippet(writer, isListDatatype);
		}
		if (MaxInclusive != null)
		{
			MaxInclusive.RenderAsClientSnippet(writer, isListDatatype);
		}
		if (MaxExclusive != null)
		{
			MaxExclusive.RenderAsClientSnippet(writer, isListDatatype);
		}
		if (MinExclusive != null)
		{
			MinExclusive.RenderAsClientSnippet(writer, isListDatatype);
		}
		if (MinInclusive != null)
		{
			MinInclusive.RenderAsClientSnippet(writer, isListDatatype);
		}
		if (TotalDigits != null)
		{
			TotalDigits.RenderAsClientSnippet(writer, isListDatatype);
		}
		if (FractionDigits != null)
		{
			FractionDigits.RenderAsClientSnippet(writer, isListDatatype);
		}
		writer.WriteEndArray();
	}
}
