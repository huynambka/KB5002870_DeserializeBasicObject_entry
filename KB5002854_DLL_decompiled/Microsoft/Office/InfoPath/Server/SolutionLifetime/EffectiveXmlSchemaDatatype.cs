using System;
using System.Xml.Schema;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal abstract class EffectiveXmlSchemaDatatype : EffectiveXmlSchemaType
{
	private sealed class EmptyEffectiveXmlSchemaDatatype : EffectiveXmlSchemaDatatype
	{
		internal override XmlSchemaDatatypeVariety Variety
		{
			get
			{
				ULS.ShipAssertTag(1831955312u, ULSCat.msoulscat_formservices_runtime, false, "The \"empty\" datatype does not have a variety.");
				throw new NotSupportedException();
			}
		}

		internal override ClientSideDatatype ClientSideDatatype => ClientSideDatatype.AssumedValidDatatype;

		internal override string DatatypeName
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		public EmptyEffectiveXmlSchemaDatatype()
		{
			base.IsNillable = false;
		}
	}

	internal class PersistedEffectiveXmlSchemaDatatype : IBinarySerializable
	{
		private bool _isNillable;

		private XmlSchemaBuiltInDatatype _effectiveType;

		internal XmlSchemaBuiltInDatatype EffectiveType => _effectiveType;

		internal bool IsNillable => _isNillable;

		internal PersistedEffectiveXmlSchemaDatatype(XmlSchemaBuiltInDatatype effectiveType, bool isNillable)
		{
			_effectiveType = effectiveType;
			_isNillable = isNillable;
		}

		internal PersistedEffectiveXmlSchemaDatatype()
		{
			_effectiveType = XmlSchemaBuiltInDatatype.AnySimpleType;
		}

		public virtual void Serialize(EnhancedBinaryWriter writer)
		{
			writer.WriteCompressedInt((int)EffectiveType);
			writer.WriteCompressedInt(IsNillable ? 1 : 0);
		}

		public virtual void Deserialize(EnhancedBinaryReader reader)
		{
			_effectiveType = (XmlSchemaBuiltInDatatype)reader.ReadCompressedInt();
			_isNillable = reader.ReadCompressedInt() == 1;
		}
	}

	private static readonly string[] ClientSideDatatypes = CreateClientSideDatatypes();

	protected static readonly string[] DatatypeNames = CreateDatatypeNames();

	private bool _nillable;

	private string _defaultValue;

	private EffectiveXmlSchemaFacets _facets;

	internal abstract XmlSchemaDatatypeVariety Variety { get; }

	internal bool IsNillable
	{
		get
		{
			return _nillable;
		}
		set
		{
			_nillable = value;
		}
	}

	internal string DefaultValue
	{
		get
		{
			return _defaultValue;
		}
		set
		{
			_defaultValue = value;
		}
	}

	internal EffectiveXmlSchemaFacets Facets => _facets;

	internal virtual bool UsesFunctionalityNotSupportedClientSide => Facets.UsesFunctionalityNotSupportedClientSide;

	internal abstract ClientSideDatatype ClientSideDatatype { get; }

	internal string ClientSideDatatypeAsString => ClientSideDatatypes[(int)ClientSideDatatype];

	internal abstract string DatatypeName { get; }

	internal PersistedEffectiveXmlSchemaDatatype CreatePersistedEffectiveXmlSchemaDatatype()
	{
		AtomicEffectiveXmlSchemaDatatype atomicEffectiveXmlSchemaDatatype = this as AtomicEffectiveXmlSchemaDatatype;
		XmlSchemaBuiltInDatatype effectiveType = XmlSchemaBuiltInDatatype.AnySimpleType;
		if (atomicEffectiveXmlSchemaDatatype != null)
		{
			effectiveType = atomicEffectiveXmlSchemaDatatype.UnderlyingDatatype;
		}
		return new PersistedEffectiveXmlSchemaDatatype(effectiveType, IsNillable);
	}

	private static string[] CreateClientSideDatatypes()
	{
		string[] array = new string[9];
		array[0] = "AssumedValidDatatype";
		array[1] = "StringXsdDatatype";
		array[5] = "BooleanXsdDatatype";
		array[4] = "DecimalXsdDatatype";
		array[3] = "DoubleXsdDatatype";
		array[8] = "DateTimeXsdDatatype";
		array[7] = "TimeXsdDatatype";
		array[6] = "DateXsdDatatype";
		array[2] = "IntegerXsdDatatype";
		return array;
	}

	protected static string[] CreateDatatypeNames()
	{
		string[] array = new string[49];
		array[4] = "AnySimpleType";
		array[3] = "AnyType";
		array[21] = "AnyUri";
		array[20] = "Base64Binary";
		array[6] = "Boolean";
		array[42] = "Byte";
		array[13] = "Date";
		array[11] = "DateTime";
		array[7] = "Decimal";
		array[9] = "Double";
		array[10] = "Duration";
		array[35] = "Entities";
		array[34] = "Entity";
		array[8] = "Float";
		array[17] = "GDay";
		array[18] = "GMonth";
		array[16] = "GMonthDay";
		array[15] = "GYear";
		array[14] = "GYearMonth";
		array[19] = "HexBinary";
		array[31] = "Id";
		array[32] = "IdRef";
		array[33] = "IdRefs";
		array[40] = "Int";
		array[36] = "Integer";
		array[1] = null;
		array[26] = "Language";
		array[39] = "Long";
		array[30] = "NCName";
		array[29] = "Name";
		array[38] = "NegativeInteger";
		array[27] = "NmToken";
		array[28] = "NmTokens";
		array[43] = "NonNegativeInteger";
		array[37] = "NonPositiveInteger";
		array[24] = "NormalizedString";
		array[23] = "Notation";
		array[48] = "PositiveInteger";
		array[22] = "QName";
		array[41] = "Short";
		array[5] = "String";
		array[12] = "Time";
		array[25] = "Token";
		array[0] = null;
		array[47] = "UnsignedByte";
		array[45] = "UnsignedInt";
		array[44] = "UnsignedLong";
		array[46] = "UnsignedShort";
		array[2] = null;
		return array;
	}

	protected EffectiveXmlSchemaDatatype()
	{
		_facets = new EffectiveXmlSchemaFacets();
	}

	internal static void RenderEmptyDatatypeAsClientSnippet(ScriptWriter writer)
	{
		new EmptyEffectiveXmlSchemaDatatype().RenderAsClientSnippet(writer);
	}

	internal void RenderAsClientSnippet(ScriptWriter writer)
	{
		writer.WriteStartArray();
		writer.WriteValue(UsesFunctionalityNotSupportedClientSide);
		writer.WriteStartArray();
		writer.WriteVariableReference(ClientSideDatatypeAsString);
		writer.WriteStartArray();
		if (ClientSideDatatype != ClientSideDatatype.AssumedValidDatatype)
		{
			writer.WriteValue(IsNillable);
			writer.WriteValue(DatatypeName);
			writer.WriteValue(DefaultValue);
		}
		else
		{
			writer.WriteValue(value: false);
			writer.WriteValue(string.Empty);
			writer.WriteValue(string.Empty);
		}
		writer.WriteEndArray();
		writer.WriteEndArray();
		Facets.RenderAsClientSnippet(writer, this is ListEffectiveXmlSchemaDatatype);
		writer.WriteEndArray();
	}
}
