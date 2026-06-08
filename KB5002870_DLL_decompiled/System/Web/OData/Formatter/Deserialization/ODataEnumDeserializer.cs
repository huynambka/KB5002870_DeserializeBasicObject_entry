using System.Web.Http;
using Microsoft.OData;
using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter.Deserialization;

public class ODataEnumDeserializer : ODataEdmTypeDeserializer
{
	public ODataEnumDeserializer()
		: base((ODataPayloadKind)2)
	{
	}

	public override object Read(ODataMessageReader messageReader, Type type, ODataDeserializerContext readContext)
	{
		if (messageReader == null)
		{
			throw Error.ArgumentNull("messageReader");
		}
		if (type == null)
		{
			throw Error.ArgumentNull("type");
		}
		if (readContext == null)
		{
			throw Error.ArgumentNull("readContext");
		}
		IEdmTypeReference edmType = readContext.GetEdmType(type);
		ODataProperty item = messageReader.ReadProperty();
		return ReadInline(item, edmType, readContext);
	}

	public override object ReadInline(object item, IEdmTypeReference edmType, ODataDeserializerContext readContext)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		if (item == null)
		{
			return null;
		}
		ODataProperty val = (ODataProperty)((item is ODataProperty) ? item : null);
		if (val != null)
		{
			item = val.Value;
		}
		if (readContext.IsUntyped)
		{
			return new EdmEnumObject((IEdmEnumTypeReference)edmType, ((ODataEnumValue)item).Value);
		}
		Type clrType = EdmLibHelpers.GetClrType(edmType, readContext.Model);
		return EnumDeserializationHelpers.ConvertEnumValue(item, clrType);
	}
}
