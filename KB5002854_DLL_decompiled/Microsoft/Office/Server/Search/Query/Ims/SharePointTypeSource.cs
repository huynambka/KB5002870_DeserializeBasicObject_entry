using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.Processing.RecordSerializer.Binary;
using Microsoft.Ceres.Evaluation.Processing.RecordSerializer.Binary.Handlers;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Fields;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.Ims;

[DynamicComponent]
public class SharePointTypeSource : AbstractContainerManaged
{
	[Exposed]
	public ITypeRegistration ResultTableCollectionRegistration => (ITypeRegistration)(object)SharePointFields.ResultTableCollectionReg;

	[Exposed]
	public IBinarySerializationHandler ResultTableCollectionSerializationHandler => (IBinarySerializationHandler)(object)new GenericFieldHandler<ResultTableCollectionType>();
}
