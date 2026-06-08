using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query;

[KnownType(typeof(AndConstraintCollection))]
[KnownType(typeof(ContainsConstraint))]
[KnownType(typeof(ContainsConstraint))]
[KnownType(typeof(EqualsConstraint))]
[KnownType(typeof(GreaterThanConstraint))]
[KnownType(typeof(GreaterThanEqualsConstraint))]
[KnownType(typeof(LessThanConstraint))]
[KnownType(typeof(LessThanEqualsConstraint))]
[KnownType(typeof(NotConstraint))]
[KnownType(typeof(NotEqualsConstraint))]
[KnownType(typeof(OrConstraintCollection))]
[KnownType(typeof(ValueConstraint))]
[Serializable]
internal abstract class Constraint
{
}
