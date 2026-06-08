using System;
using System.Globalization;
using System.Xml.Schema;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class AtomicEffectiveXmlSchemaDatatype : EffectiveXmlSchemaDatatype
{
	private XmlSchemaBuiltInDatatype _underlyingDatatype;

	internal override XmlSchemaDatatypeVariety Variety => XmlSchemaDatatypeVariety.Atomic;

	internal XmlSchemaBuiltInDatatype UnderlyingDatatype
	{
		get
		{
			return _underlyingDatatype;
		}
		set
		{
			_underlyingDatatype = value;
		}
	}

	internal override bool UsesFunctionalityNotSupportedClientSide
	{
		get
		{
			if (IsUnderlyingDatatypeFullySupportedClientSide)
			{
				return base.UsesFunctionalityNotSupportedClientSide;
			}
			return true;
		}
	}

	private bool IsUnderlyingDatatypeFullySupportedClientSide
	{
		get
		{
			switch (UnderlyingDatatype)
			{
			case XmlSchemaBuiltInDatatype.String:
			case XmlSchemaBuiltInDatatype.Boolean:
			case XmlSchemaBuiltInDatatype.Decimal:
			case XmlSchemaBuiltInDatatype.Double:
			case XmlSchemaBuiltInDatatype.DateTime:
			case XmlSchemaBuiltInDatatype.Time:
			case XmlSchemaBuiltInDatatype.Date:
			case XmlSchemaBuiltInDatatype.Integer:
				return true;
			default:
				return false;
			}
		}
	}

	internal override ClientSideDatatype ClientSideDatatype
	{
		get
		{
			switch (UnderlyingDatatype)
			{
			case XmlSchemaBuiltInDatatype.String:
			case XmlSchemaBuiltInDatatype.NormalizedString:
			case XmlSchemaBuiltInDatatype.Token:
			case XmlSchemaBuiltInDatatype.Language:
			case XmlSchemaBuiltInDatatype.NmToken:
			case XmlSchemaBuiltInDatatype.Name:
			case XmlSchemaBuiltInDatatype.NCName:
			case XmlSchemaBuiltInDatatype.Id:
			case XmlSchemaBuiltInDatatype.IdRef:
			case XmlSchemaBuiltInDatatype.Entity:
				return ClientSideDatatype.StringXsdDatatype;
			case XmlSchemaBuiltInDatatype.Integer:
			case XmlSchemaBuiltInDatatype.NonPositiveInteger:
			case XmlSchemaBuiltInDatatype.NegativeInteger:
			case XmlSchemaBuiltInDatatype.Long:
			case XmlSchemaBuiltInDatatype.Int:
			case XmlSchemaBuiltInDatatype.Short:
			case XmlSchemaBuiltInDatatype.Byte:
			case XmlSchemaBuiltInDatatype.NonNegativeInteger:
			case XmlSchemaBuiltInDatatype.UnsignedLong:
			case XmlSchemaBuiltInDatatype.UnsignedInt:
			case XmlSchemaBuiltInDatatype.UnsignedShort:
			case XmlSchemaBuiltInDatatype.UnsignedByte:
			case XmlSchemaBuiltInDatatype.PositiveInteger:
				return ClientSideDatatype.IntegerXsdDatatype;
			case XmlSchemaBuiltInDatatype.Date:
				return ClientSideDatatype.DateXsdDatatype;
			case XmlSchemaBuiltInDatatype.DateTime:
				return ClientSideDatatype.DateTimeXsdDatatype;
			case XmlSchemaBuiltInDatatype.Time:
				return ClientSideDatatype.TimeXsdDatatype;
			case XmlSchemaBuiltInDatatype.Boolean:
				return ClientSideDatatype.BooleanXsdDatatype;
			case XmlSchemaBuiltInDatatype.Float:
			case XmlSchemaBuiltInDatatype.Double:
				return ClientSideDatatype.DoubleXsdDatatype;
			case XmlSchemaBuiltInDatatype.Decimal:
				return ClientSideDatatype.DecimalXsdDatatype;
			case XmlSchemaBuiltInDatatype.AnySimpleType:
			case XmlSchemaBuiltInDatatype.Duration:
			case XmlSchemaBuiltInDatatype.GYearMonth:
			case XmlSchemaBuiltInDatatype.GYear:
			case XmlSchemaBuiltInDatatype.GMonthDay:
			case XmlSchemaBuiltInDatatype.GDay:
			case XmlSchemaBuiltInDatatype.GMonth:
			case XmlSchemaBuiltInDatatype.HexBinary:
			case XmlSchemaBuiltInDatatype.Base64Binary:
			case XmlSchemaBuiltInDatatype.AnyUri:
			case XmlSchemaBuiltInDatatype.QName:
			case XmlSchemaBuiltInDatatype.Notation:
				return ClientSideDatatype.AssumedValidDatatype;
			default:
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Unexpected underlying datatype, {0}, for a datatype with a variety of atomic.", new object[1] { UnderlyingDatatype }));
			}
		}
	}

	internal override string DatatypeName
	{
		get
		{
			if (ClientSideDatatype == ClientSideDatatype.AssumedValidDatatype)
			{
				throw new InvalidOperationException();
			}
			return EffectiveXmlSchemaDatatype.DatatypeNames[(int)UnderlyingDatatype];
		}
	}

	internal AtomicEffectiveXmlSchemaDatatype()
	{
		_underlyingDatatype = XmlSchemaBuiltInDatatype.Uninitialized;
	}
}
