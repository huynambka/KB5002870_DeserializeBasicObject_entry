using System;
using System.Collections.Generic;
using System.Xml.Schema;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class UnionEffectiveXmlSchemaDatatype : EffectiveXmlSchemaDatatype
{
	private List<EffectiveXmlSchemaDatatype> _datatypes;

	internal override XmlSchemaDatatypeVariety Variety => XmlSchemaDatatypeVariety.Union;

	internal List<EffectiveXmlSchemaDatatype> Datatypes => _datatypes;

	internal override bool UsesFunctionalityNotSupportedClientSide => true;

	internal override ClientSideDatatype ClientSideDatatype => ClientSideDatatype.AssumedValidDatatype;

	internal override string DatatypeName
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	internal UnionEffectiveXmlSchemaDatatype()
	{
		_datatypes = new List<EffectiveXmlSchemaDatatype>();
	}
}
