using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.Ims.DataModel.Fields;

public abstract class AbstractResultTableCollectionDescriptor : FieldImplDescriptorBase<ResultTableCollectionType>
{
	protected AbstractResultTableCollectionDescriptor(ResultTableCollectionType type)
		: base(type)
	{
	}
}
