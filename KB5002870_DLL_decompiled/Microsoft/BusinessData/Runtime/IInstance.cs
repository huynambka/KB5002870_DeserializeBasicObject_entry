using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.BusinessData.Runtime;

public interface IInstance : IFieldValueDictionary
{
	IDataClass DataClass { get; }

	ITypeDescriptor TypeDescriptor { get; }

	object AdapterObject { get; }

	object Execute(IMethodInstance methodToExecute);

	object Execute(IMethodInstance methodToExecute, ref object[] overrideArgs);

	IStreamableField GetStreamableField(string fieldName);

	IStreamableFieldDescriptorCollection GetStreamableFields();

	string GetActionUrl(IAction action);
}
