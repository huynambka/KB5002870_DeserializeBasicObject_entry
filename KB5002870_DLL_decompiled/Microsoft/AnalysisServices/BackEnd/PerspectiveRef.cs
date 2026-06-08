using System;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class PerspectiveRef : IDataModelingObjectReference<DataModelingPerspective>, IDataModelingObjectReference, IEquatable<PerspectiveRef>
{
	private readonly string perspectiveName;

	public string LastKnownName => perspectiveName;

	public ObjectPath ObjectPath => new ObjectPath(new string[2] { "Perspectives", perspectiveName });

	public PerspectiveRef(DataModelingPerspective perspective)
	{
		perspectiveName = perspective.Name;
	}

	public DataModelingPerspective Resolve(DataModelingSandbox sandbox)
	{
		return sandbox.Perspectives[perspectiveName];
	}

	public bool TryResolve(DataModelingSandbox sandbox, out DataModelingPerspective result)
	{
		if (!sandbox.Perspectives.Contains(perspectiveName))
		{
			result = null;
			return false;
		}
		result = sandbox.Perspectives[perspectiveName];
		return true;
	}

	public bool IsValid(DataModelingSandbox sandbox)
	{
		return sandbox.Perspectives.Contains(perspectiveName);
	}

	public override bool Equals(object obj)
	{
		PerspectiveRef perspectiveRef = obj as PerspectiveRef;
		if (perspectiveRef == null)
		{
			return false;
		}
		return Equals(perspectiveRef);
	}

	public override int GetHashCode()
	{
		return perspectiveName.GetHashCode();
	}

	public override string ToString()
	{
		return perspectiveName;
	}

	public bool Equals(PerspectiveRef other)
	{
		if (other == null)
		{
			return false;
		}
		return string.CompareOrdinal(perspectiveName, other.perspectiveName) == 0;
	}

	public static bool operator ==(PerspectiveRef a, PerspectiveRef b)
	{
		if (object.ReferenceEquals(a, b))
		{
			return true;
		}
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		return a.Equals(b);
	}

	public static bool operator !=(PerspectiveRef a, PerspectiveRef b)
	{
		return !(a == b);
	}
}
