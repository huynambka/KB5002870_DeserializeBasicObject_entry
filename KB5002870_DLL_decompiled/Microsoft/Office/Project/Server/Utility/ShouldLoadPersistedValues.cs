using System.Data;

namespace Microsoft.Office.Project.Server.Utility;

internal delegate bool ShouldLoadPersistedValues(IPropertyGroup grp, DataSet persistedValues);
