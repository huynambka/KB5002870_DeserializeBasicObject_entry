using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.Ims.DataModel.Fields;

public class SharePointFields
{
	private static readonly ResultTableCollectionType resultTableCollectionType = SharePointTypes.ResultTableCollectionType;

	private static readonly TypeRegistration resultTableCollectionReg = new TypeRegistration((ITypeDescriptor)(object)resultTableCollectionType, (IFieldImplDescriptor)(object)new ResultTableCollectionDescriptor(resultTableCollectionType), (IFieldImplDescriptor)null);

	public static TypeRegistration ResultTableCollectionReg => resultTableCollectionReg;

	public static AbstractResultTableCollectionDescriptor StandardResultTableCollectionDescriptor => (AbstractResultTableCollectionDescriptor)(object)resultTableCollectionReg.StandardImplementation;

	public static IUpdateableResultTableCollectionField GetStandardResultTableCollectionField(ResultTableCollection value)
	{
		IUpdateableResultTableCollectionField updateableResultTableCollectionField = (IUpdateableResultTableCollectionField)((FieldImplDescriptorBase<ResultTableCollectionType>)StandardResultTableCollectionDescriptor).CreateField();
		((IUpdateableField)updateableResultTableCollectionField).Value = value;
		return updateableResultTableCollectionField;
	}
}
