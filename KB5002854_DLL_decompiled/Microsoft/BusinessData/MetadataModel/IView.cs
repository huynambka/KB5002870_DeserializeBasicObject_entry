using System;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.BusinessData.MetadataModel;

public interface IView
{
	string Name { get; }

	IFieldCollection Fields { get; }

	string RelatedSpecificFinderName { get; }

	IEntity Entity { get; }

	IFieldValueDictionary GetDefaultValues();

	string GetXmlSchema();

	ITypeDescriptor GetTypeDescriptor(string fieldDotNotation);

	Type GetType(string fieldDotNotation);

	bool Verify(string fieldDotNotation);
}
