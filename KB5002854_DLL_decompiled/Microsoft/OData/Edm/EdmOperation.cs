using System.Collections.Generic;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public abstract class EdmOperation : EdmNamedElement, IEdmOperation, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private readonly List<IEdmOperationParameter> parameters = new List<IEdmOperationParameter>();

	public bool IsBound { get; private set; }

	public IEdmPathExpression EntitySetPath { get; private set; }

	public abstract EdmSchemaElementKind SchemaElementKind { get; }

	public string Namespace { get; private set; }

	public IEdmTypeReference ReturnType { get; private set; }

	public IEnumerable<IEdmOperationParameter> Parameters => parameters;

	protected EdmOperation(string namespaceName, string name, IEdmTypeReference returnType, bool isBound, IEdmPathExpression entitySetPathExpression)
		: base(name)
	{
		EdmUtil.CheckArgumentNull(namespaceName, "namespaceName");
		ReturnType = returnType;
		Namespace = namespaceName;
		IsBound = isBound;
		EntitySetPath = entitySetPathExpression;
	}

	protected EdmOperation(string namespaceName, string name, IEdmTypeReference returnType)
		: this(namespaceName, name, returnType, isBound: false, null)
	{
	}

	public IEdmOperationParameter FindParameter(string name)
	{
		foreach (IEdmOperationParameter parameter in Parameters)
		{
			if (parameter.Name == name)
			{
				return parameter;
			}
		}
		return null;
	}

	public EdmOperationParameter AddParameter(string name, IEdmTypeReference type)
	{
		EdmOperationParameter edmOperationParameter = new EdmOperationParameter(this, name, type);
		parameters.Add(edmOperationParameter);
		return edmOperationParameter;
	}

	public void AddParameter(IEdmOperationParameter parameter)
	{
		EdmUtil.CheckArgumentNull(parameter, "parameter");
		parameters.Add(parameter);
	}
}
