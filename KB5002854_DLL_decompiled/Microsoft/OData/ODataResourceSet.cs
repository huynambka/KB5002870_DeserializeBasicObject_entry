using System.Collections.Generic;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

public sealed class ODataResourceSet : ODataResourceSetBase
{
	private List<ODataAction> actions = new List<ODataAction>();

	private List<ODataFunction> functions = new List<ODataFunction>();

	private ODataResourceSerializationInfo serializationInfo;

	private string typeName;

	public IEnumerable<ODataAction> Actions => actions;

	public IEnumerable<ODataFunction> Functions => functions;

	public string TypeName
	{
		get
		{
			if (typeName == null && SerializationInfo != null && SerializationInfo.ExpectedTypeName != null)
			{
				typeName = EdmLibraryExtensions.GetCollectionTypeName(serializationInfo.ExpectedTypeName);
			}
			return typeName;
		}
		set
		{
			typeName = value;
		}
	}

	internal ODataResourceSerializationInfo SerializationInfo
	{
		get
		{
			return serializationInfo;
		}
		set
		{
			serializationInfo = ODataResourceSerializationInfo.Validate(value);
		}
	}

	public void AddAction(ODataAction action)
	{
		ExceptionUtils.CheckArgumentNotNull(action, "action");
		if (!actions.Contains(action))
		{
			actions.Add(action);
		}
	}

	public void AddFunction(ODataFunction function)
	{
		ExceptionUtils.CheckArgumentNotNull(function, "function");
		if (!functions.Contains(function))
		{
			functions.Add(function);
		}
	}
}
