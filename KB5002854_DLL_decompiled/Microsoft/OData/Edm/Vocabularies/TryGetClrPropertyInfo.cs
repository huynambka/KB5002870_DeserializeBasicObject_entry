using System;
using System.Reflection;

namespace Microsoft.OData.Edm.Vocabularies;

public delegate bool TryGetClrPropertyInfo(Type clrType, string edmName, out PropertyInfo propertyInfo);
