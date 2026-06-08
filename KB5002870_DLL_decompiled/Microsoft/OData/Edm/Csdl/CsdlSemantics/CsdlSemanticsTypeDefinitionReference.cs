using System;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsTypeDefinitionReference : CsdlSemanticsNamedTypeReference, IEdmTypeDefinitionReference, IEdmTypeReference, IEdmElement
{
	private static readonly Func<CsdlSemanticsTypeDefinitionReference, bool> ComputeIsUnboundedFunc = (CsdlSemanticsTypeDefinitionReference me) => me.ComputeIsUnbounded();

	private static readonly Func<CsdlSemanticsTypeDefinitionReference, int?> ComputeMaxLengthFunc = (CsdlSemanticsTypeDefinitionReference me) => me.ComputeMaxLength();

	private static readonly Func<CsdlSemanticsTypeDefinitionReference, bool?> ComputeIsUnicodeFunc = (CsdlSemanticsTypeDefinitionReference me) => me.ComputeIsUnicode();

	private static readonly Func<CsdlSemanticsTypeDefinitionReference, int?> ComputePrecisionFunc = (CsdlSemanticsTypeDefinitionReference me) => me.ComputePrecision();

	private static readonly Func<CsdlSemanticsTypeDefinitionReference, int?> ComputeScaleFunc = (CsdlSemanticsTypeDefinitionReference me) => me.ComputeScale();

	private static readonly Func<CsdlSemanticsTypeDefinitionReference, int?> ComputeSridFunc = (CsdlSemanticsTypeDefinitionReference me) => me.ComputeSrid();

	private readonly Cache<CsdlSemanticsTypeDefinitionReference, bool> isUnboundedCache = new Cache<CsdlSemanticsTypeDefinitionReference, bool>();

	private readonly Cache<CsdlSemanticsTypeDefinitionReference, int?> maxLengthCache = new Cache<CsdlSemanticsTypeDefinitionReference, int?>();

	private readonly Cache<CsdlSemanticsTypeDefinitionReference, bool?> isUnicodeCache = new Cache<CsdlSemanticsTypeDefinitionReference, bool?>();

	private readonly Cache<CsdlSemanticsTypeDefinitionReference, int?> precisionCache = new Cache<CsdlSemanticsTypeDefinitionReference, int?>();

	private readonly Cache<CsdlSemanticsTypeDefinitionReference, int?> scaleCache = new Cache<CsdlSemanticsTypeDefinitionReference, int?>();

	private readonly Cache<CsdlSemanticsTypeDefinitionReference, int?> sridCache = new Cache<CsdlSemanticsTypeDefinitionReference, int?>();

	public bool IsUnbounded => isUnboundedCache.GetValue(this, ComputeIsUnboundedFunc, null);

	public int? MaxLength => maxLengthCache.GetValue(this, ComputeMaxLengthFunc, null);

	public bool? IsUnicode => isUnicodeCache.GetValue(this, ComputeIsUnicodeFunc, null);

	public int? Precision => precisionCache.GetValue(this, ComputePrecisionFunc, null);

	public int? Scale => scaleCache.GetValue(this, ComputeScaleFunc, null);

	public int? SpatialReferenceIdentifier => sridCache.GetValue(this, ComputeSridFunc, null);

	private CsdlNamedTypeReference Reference => (CsdlNamedTypeReference)Element;

	public CsdlSemanticsTypeDefinitionReference(CsdlSemanticsSchema schema, CsdlNamedTypeReference reference)
		: base(schema, reference)
	{
	}

	private bool ComputeIsUnbounded()
	{
		if (this.UnderlyingType().CanSpecifyMaxLength())
		{
			return Reference.IsUnbounded;
		}
		return false;
	}

	private int? ComputeMaxLength()
	{
		if (!this.UnderlyingType().CanSpecifyMaxLength())
		{
			return null;
		}
		return Reference.MaxLength;
	}

	private bool? ComputeIsUnicode()
	{
		if (!this.UnderlyingType().IsString())
		{
			return null;
		}
		return Reference.IsUnicode;
	}

	private int? ComputePrecision()
	{
		if (this.UnderlyingType().IsDecimal())
		{
			return Reference.Precision;
		}
		if (this.UnderlyingType().IsTemporal())
		{
			return Reference.Precision ?? 0;
		}
		return null;
	}

	private int? ComputeScale()
	{
		if (!this.UnderlyingType().IsDecimal())
		{
			return null;
		}
		return Reference.Scale;
	}

	private int? ComputeSrid()
	{
		if (this.UnderlyingType().IsGeography())
		{
			return DefaultSridIfUnspecified(4326);
		}
		if (this.UnderlyingType().IsGeometry())
		{
			return DefaultSridIfUnspecified(0);
		}
		return null;
	}

	private int? DefaultSridIfUnspecified(int defaultSrid)
	{
		if (Reference.SpatialReferenceIdentifier != int.MinValue)
		{
			return Reference.SpatialReferenceIdentifier;
		}
		return defaultSrid;
	}
}
