using System.Collections.Generic;
using System.Xml;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm.Csdl.Parsing;

internal class CsdlParser
{
	private readonly List<EdmError> errorsList = new List<EdmError>();

	private readonly CsdlModel result = new CsdlModel();

	private bool success = true;

	public static bool TryParse(IEnumerable<XmlReader> csdlReaders, out CsdlModel entityModel, out IEnumerable<EdmError> errors)
	{
		EdmUtil.CheckArgumentNull(csdlReaders, "csdlReaders");
		CsdlParser csdlParser = new CsdlParser();
		int num = 0;
		foreach (XmlReader csdlReader in csdlReaders)
		{
			if (csdlReader != null)
			{
				try
				{
					csdlParser.AddReader(csdlReader);
				}
				catch (XmlException ex)
				{
					entityModel = null;
					errors = new EdmError[1]
					{
						new EdmError(new CsdlLocation(ex.LineNumber, ex.LinePosition), EdmErrorCode.XmlError, ex.Message)
					};
					return false;
				}
				num++;
				continue;
			}
			entityModel = null;
			errors = new EdmError[1]
			{
				new EdmError(null, EdmErrorCode.NullXmlReader, Strings.CsdlParser_NullXmlReader)
			};
			return false;
		}
		if (num == 0)
		{
			entityModel = null;
			errors = new EdmError[1]
			{
				new EdmError(null, EdmErrorCode.NoReadersProvided, Strings.CsdlParser_NoReadersProvided)
			};
			return false;
		}
		bool flag = csdlParser.GetResult(out entityModel, out errors);
		if (!flag)
		{
			entityModel = null;
		}
		return flag;
	}

	public bool AddReader(XmlReader csdlReader, string source = null)
	{
		string documentPath = source ?? csdlReader.BaseURI;
		CsdlDocumentParser csdlDocumentParser = new CsdlDocumentParser(documentPath, csdlReader);
		csdlDocumentParser.ParseDocumentElement();
		success &= !csdlDocumentParser.HasErrors;
		errorsList.AddRange(csdlDocumentParser.Errors);
		if (csdlDocumentParser.Result != null)
		{
			result.AddSchema(csdlDocumentParser.Result.Value);
		}
		return success;
	}

	public bool GetResult(out CsdlModel model, out IEnumerable<EdmError> errors)
	{
		model = result;
		errors = errorsList;
		return success;
	}
}
