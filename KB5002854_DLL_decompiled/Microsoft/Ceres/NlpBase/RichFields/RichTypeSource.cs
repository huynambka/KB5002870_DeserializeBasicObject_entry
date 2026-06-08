using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.Processing.RecordSerializer.Binary;
using Microsoft.Ceres.Evaluation.Processing.RecordSerializer.Binary.Handlers;
using Microsoft.Ceres.NlpBase.RichFields.Serialization;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.NlpBase.RichFields;

[DynamicComponent]
public class RichTypeSource
{
	[Exposed]
	public ITypeRegistration TextualTypeRegistration
	{
		get
		{
			TextualTypeRegistration textualTypeRegistration = new TextualTypeRegistration();
			TextualDescriptor standardImplementation = (TextualDescriptor)(object)(textualTypeRegistration.PrimitiveImplementation = (IFieldImplDescriptor)(object)new TextualDescriptor(TextualType.Singleton));
			textualTypeRegistration.StandardImplementation = (IFieldImplDescriptor)(object)standardImplementation;
			return (ITypeRegistration)(object)textualTypeRegistration;
		}
	}

	[Exposed]
	public IBinarySerializationHandler TextualBinarySerializationHandler => (IBinarySerializationHandler)(object)new TextualFieldSerializationMethods();

	[Exposed]
	public ITypeRegistration TreeNodeTypeRegistration => (ITypeRegistration)(object)RichFields.TreeNodeReg;

	[Exposed]
	public IBinarySerializationHandler TreeNodeTypeSerializationHandler => (IBinarySerializationHandler)(object)new GenericFieldHandler<TreeNodeType>();
}
