using System.Globalization;
using System.Linq;
using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing;

public static class ODataParameterHelper
{
	public static bool TryGetParameterValue(this OperationSegment segment, string parameterName, out object parameterValue)
	{
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		if (string.IsNullOrEmpty(parameterName))
		{
			throw Error.ArgumentNullOrEmpty("parameterName");
		}
		parameterValue = null;
		OperationSegmentParameter val = segment.Parameters.FirstOrDefault((OperationSegmentParameter p) => p.Name == parameterName);
		if (val == null)
		{
			return false;
		}
		parameterValue = TranslateNode(val.Value);
		return true;
	}

	public static object GetParameterValue(this OperationSegment segment, string parameterName)
	{
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		if (string.IsNullOrEmpty(parameterName))
		{
			throw Error.ArgumentNullOrEmpty("parameterName");
		}
		if (!segment.Operations.Any() || !ExtensionMethods.IsFunction(segment.Operations.First()))
		{
			throw Error.Argument("segment", SRResources.OperationSegmentMustBeFunction);
		}
		OperationSegmentParameter val = segment.Parameters.FirstOrDefault((OperationSegmentParameter p) => p.Name == parameterName);
		if (val == null)
		{
			throw Error.Argument("parameterName", SRResources.FunctionParameterNotFound, parameterName);
		}
		object obj = TranslateNode(val.Value);
		if (obj == null || obj is ODataNullValue)
		{
			IEdmOperation val2 = segment.Operations.First();
			IEdmOperationParameter val3 = val2.Parameters.First((IEdmOperationParameter p) => ((IEdmNamedElement)p).Name == parameterName);
			if (!val3.Type.IsNullable)
			{
				throw new ODataException(string.Format(CultureInfo.InvariantCulture, SRResources.NullOnNonNullableFunctionParameter, new object[1] { ExtensionMethods.FullName(val3.Type) }));
			}
		}
		return obj;
	}

	public static bool TryGetParameterValue(this OperationImportSegment segment, string parameterName, out object parameterValue)
	{
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		if (string.IsNullOrEmpty(parameterName))
		{
			throw Error.ArgumentNullOrEmpty("parameterName");
		}
		parameterValue = null;
		OperationSegmentParameter val = segment.Parameters.FirstOrDefault((OperationSegmentParameter p) => p.Name == parameterName);
		if (val == null)
		{
			return false;
		}
		parameterValue = TranslateNode(val.Value);
		return true;
	}

	public static object GetParameterValue(this OperationImportSegment segment, string parameterName)
	{
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		if (string.IsNullOrEmpty(parameterName))
		{
			throw Error.ArgumentNullOrEmpty("parameterName");
		}
		if (!segment.OperationImports.Any() || !ExtensionMethods.IsFunctionImport(segment.OperationImports.First()))
		{
			throw Error.Argument("segment", SRResources.OperationImportSegmentMustBeFunction);
		}
		OperationSegmentParameter val = segment.Parameters.FirstOrDefault((OperationSegmentParameter p) => p.Name == parameterName);
		if (val == null)
		{
			throw Error.Argument("parameterName", SRResources.FunctionParameterNotFound, parameterName);
		}
		object obj = TranslateNode(val.Value);
		if (obj == null || obj is ODataNullValue)
		{
			IEdmOperationImport val2 = segment.OperationImports.First();
			IEdmOperationParameter val3 = val2.Operation.Parameters.First((IEdmOperationParameter p) => ((IEdmNamedElement)p).Name == parameterName);
			if (!val3.Type.IsNullable)
			{
				throw new ODataException(string.Format(CultureInfo.InvariantCulture, SRResources.NullOnNonNullableFunctionParameter, new object[1] { ExtensionMethods.FullName(val3.Type) }));
			}
		}
		return obj;
	}

	internal static object TranslateNode(object value)
	{
		if (value == null)
		{
			return null;
		}
		ConstantNode val = (ConstantNode)((value is ConstantNode) ? value : null);
		if (val != null)
		{
			return val.Value;
		}
		ConvertNode val2 = (ConvertNode)((value is ConvertNode) ? value : null);
		if (val2 != null)
		{
			return TranslateNode(val2.Source);
		}
		ParameterAliasNode val3 = (ParameterAliasNode)((value is ParameterAliasNode) ? value : null);
		if (val3 != null)
		{
			return val3.Alias;
		}
		throw Error.NotSupported(SRResources.CannotRecognizeNodeType, typeof(ODataParameterHelper), value.GetType().FullName);
	}
}
