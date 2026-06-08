using System.Collections;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public interface IDataModelingPerspective : IDataModelingObject, IEnumerable<IDataModelingObjectReference>, IEnumerable, ITranslatableObject
{
}
