using System;
using System.Xml.Schema;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ListEffectiveXmlSchemaDatatype : EffectiveXmlSchemaDatatype
{
	private EffectiveXmlSchemaDatatype _itemDatatype;

	internal override XmlSchemaDatatypeVariety Variety => XmlSchemaDatatypeVariety.List;

	internal EffectiveXmlSchemaDatatype ItemDatatype
	{
		get
		{
			return _itemDatatype;
		}
		set
		{
			_itemDatatype = value;
		}
	}

	internal override bool UsesFunctionalityNotSupportedClientSide => true;

	internal override ClientSideDatatype ClientSideDatatype => ClientSideDatatype.AssumedValidDatatype;

	internal override string DatatypeName
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	internal ListEffectiveXmlSchemaDatatype()
	{
	}
}
