using Microsoft.Ceres.Evaluation.DataModel.Types;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal delegate void DelegateXmlToFieldValue(IUpdateableField field, object value, string label, bool annotate, XmlToFieldMappingDescriptor mappingDescriptor, string delimiter);
