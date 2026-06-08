using System;
using System.Collections.Generic;
using Microsoft.Ceres.Common.Utils;

namespace Microsoft.Ceres.Evaluation.Operators.PlugIns;

public interface INamedPlugInRegistration<TPlugIn> where TPlugIn : NamedPlugIn
{
	IEnumerable<Pair<Type, Func<TPlugIn>>> PlugIns { get; }
}
