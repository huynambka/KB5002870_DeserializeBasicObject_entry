using System;
using Microsoft.Ceres.Evaluation.Operators;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Operator("DictionaryLookup", MinInputCount = 1, MaxInputCount = 2, MinOutputCount = 1, MaxOutputCount = 1, Description = "Perform a dictionary lookup on a given text. If annotation ranges are given, their start and end points restrict the positions where dictionary matches can start and end.")]
[Serializable]
public class DictionaryLookupOperator : DictionaryLookupOperatorBase<DictionaryLookupOperator>
{
}
